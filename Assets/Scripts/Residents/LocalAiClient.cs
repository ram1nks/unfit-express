using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace UnfitExpress.Residents
{
    /// <summary>Talks to Ollama on this computer. Nothing the player types leaves the machine.</summary>
    public static class LocalAiClient
    {
        // No proxy: the server is on this computer. The timeout is handled per request.
        private static readonly HttpClient Http = new HttpClient(new HttpClientHandler { UseProxy = false })
        {
            Timeout = Timeout.InfiniteTimeSpan
        };

        /// <summary>Loads the model and has it write one word. The first words after loading are by far the slowest.</summary>
        public static async Task WarmUpAsync(LocalAiSettings settings, CancellationToken cancel)
        {
            await SendAsync(settings, new List<ChatMessage> { ChatMessage.Courier("Hello") }, 1, null, cancel);
        }

        /// <summary>Streams a reply. onText gets the whole reply so far, on the calling thread.</summary>
        public static async Task<string> ReplyAsync(LocalAiSettings settings, List<ChatMessage> messages, Action<string> onText, CancellationToken cancel)
        {
            string raw = await SendAsync(settings, messages, settings.MaxReplyTokens, onText, cancel);
            string reply = ReplyText.Clean(raw);
            return reply.Length > 0 ? reply : throw new LocalAiException(LocalAiProblem.Failed, "The model returned an empty reply.");
        }

        private static async Task<string> SendAsync(LocalAiSettings settings, List<ChatMessage> messages, int maxTokens, Action<string> onText, CancellationToken cancel)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancel);
            timeout.CancelAfter(TimeSpan.FromSeconds(settings.TimeoutSeconds));
            try
            {
                using HttpRequestMessage request = BuildRequest(settings, messages, maxTokens);
                using HttpResponseMessage response = await Http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
                if (!response.IsSuccessStatusCode)
                {
                    string body = await response.Content.ReadAsStringAsync();
                    LocalAiProblem problem = response.StatusCode == HttpStatusCode.NotFound ? LocalAiProblem.ModelMissing : LocalAiProblem.Failed;
                    throw new LocalAiException(problem, $"Ollama answered {(int)response.StatusCode}: {body}");
                }

                // Reading a line cannot be cancelled, but closing the response ends it.
                using CancellationTokenRegistration closer = timeout.Token.Register(response.Dispose);
                using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(), Encoding.UTF8);
                return await ReadReplyAsync(reader, onText);
            }
            catch (Exception error) when (!(error is LocalAiException))
            {
                cancel.ThrowIfCancellationRequested();
                if (timeout.IsCancellationRequested)
                {
                    throw new LocalAiException(LocalAiProblem.TooSlow, "The model took too long to answer.", error);
                }

                LocalAiProblem problem = error is HttpRequestException ? LocalAiProblem.NotRunning : LocalAiProblem.Failed;
                throw new LocalAiException(problem, error.Message, error);
            }
        }

        private static HttpRequestMessage BuildRequest(LocalAiSettings settings, List<ChatMessage> messages, int maxTokens)
        {
            var body = new ChatRequest
            {
                model = settings.Model,
                messages = messages,
                stream = true,
                think = false,
                keep_alive = settings.KeepLoaded,
                options = new ChatOptions
                {
                    temperature = settings.Temperature,
                    num_ctx = settings.ContextTokens,
                    num_predict = maxTokens
                }
            };
            return new HttpRequestMessage(HttpMethod.Post, $"{settings.Address}/api/chat")
            {
                Content = new StringContent(JsonUtility.ToJson(body), Encoding.UTF8, "application/json")
            };
        }

        private static async Task<string> ReadReplyAsync(StreamReader reader, Action<string> onText)
        {
            var reply = new StringBuilder();
            string line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (line.Length == 0)
                {
                    continue;
                }

                ChatChunk chunk = JsonUtility.FromJson<ChatChunk>(line);
                if (!string.IsNullOrEmpty(chunk.error))
                {
                    throw new LocalAiException(LocalAiProblem.Failed, chunk.error);
                }

                if (!string.IsNullOrEmpty(chunk.message?.content))
                {
                    reply.Append(chunk.message.content);
                    onText?.Invoke(ReplyText.Clean(reply.ToString()));
                }

                if (chunk.done)
                {
                    return chunk.done_reason == "length" ? ReplyText.EndAtSentence(reply.ToString()) : reply.ToString();
                }
            }

            throw new LocalAiException(LocalAiProblem.Failed, "The connection closed before the reply was complete.");
        }

        // Field names are Ollama's.
        [Serializable]
        private sealed class ChatRequest
        {
            public string model;
            public List<ChatMessage> messages;
            public bool stream;
            public bool think;
            public string keep_alive;
            public ChatOptions options;
        }

        [Serializable]
        private sealed class ChatOptions
        {
            public float temperature;
            public int num_ctx;
            public int num_predict;
        }

        [Serializable]
        private sealed class ChatChunk
        {
            public ChatMessage message;
            public bool done;
            public string done_reason;
            public string error;
        }
    }
}
