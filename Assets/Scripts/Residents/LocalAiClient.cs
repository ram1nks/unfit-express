// Written with Claude; edited by Ahmet: client for the local model
// Edited with Claude and Ramin: added structured JSON output, validation, short timeout and latency logging
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace UnfitExpress.Residents
{
    /// <summary>Talks to Ollama on this computer. Nothing the player types leaves the machine.</summary>
    public static class LocalAiClient
    {
        // Loading the model into memory for the first time can take far longer than a reply may.
        private const float WarmUpSeconds = 120f;

        private const string ReplySchema =
            "{\"type\":\"object\",\"properties\":{"
            + "\"reply\":{\"type\":\"string\"},"
            + "\"mood\":{\"type\":\"string\",\"enum\":[\"happy\",\"neutral\",\"angry\"]},"
            + "\"damage_penalty\":{\"type\":\"integer\",\"minimum\":-50,\"maximum\":0},"
            + "\"profanity_detected\":{\"type\":\"boolean\"}},"
            + "\"required\":[\"reply\",\"mood\",\"damage_penalty\",\"profanity_detected\"]}";

        // No proxy: the server is on this computer. The timeout is handled per request.
        private static readonly HttpClient Http = new HttpClient(new HttpClientHandler { UseProxy = false })
        {
            Timeout = Timeout.InfiniteTimeSpan
        };

        /// <summary>Loads the model and has it write one word. The first words after loading are by far the slowest.</summary>
        public static async Task WarmUpAsync(LocalAiSettings settings, CancellationToken cancel)
        {
            var messages = new List<ChatMessage> { ChatMessage.Courier("Hello") };
            await SendAsync("warm-up", settings, messages, 1, null, WarmUpSeconds, cancel);
        }

        public static async Task<ResidentReply> ReplyAsync(LocalAiSettings settings, List<ChatMessage> messages, CancellationToken cancel)
        {
            string raw = await SendAsync("reply", settings, messages, settings.MaxReplyTokens, ReplySchema, settings.TimeoutSeconds, cancel);
            return ResidentReply.TryParse(raw, out ResidentReply reply)
                ? reply
                : throw new LocalAiException(LocalAiProblem.Failed, $"The model did not return a valid reply: {raw}");
        }

        private static async Task<string> SendAsync(string kind, LocalAiSettings settings, List<ChatMessage> messages, int maxTokens, string format,
            float timeoutSeconds, CancellationToken cancel)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancel);
            timeout.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
            var watch = Stopwatch.StartNew();
            string outcome = "failed";
            try
            {
                using HttpRequestMessage request = BuildRequest(settings, messages, maxTokens, format);
                using HttpResponseMessage response = await Http.SendAsync(request, timeout.Token);
                string body = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    LocalAiProblem problem = response.StatusCode == HttpStatusCode.NotFound ? LocalAiProblem.ModelMissing : LocalAiProblem.Failed;
                    throw new LocalAiException(problem, $"Ollama answered {(int)response.StatusCode}: {body}");
                }

                ChatResponse answer = JsonUtility.FromJson<ChatResponse>(body);
                if (!string.IsNullOrEmpty(answer.error))
                {
                    throw new LocalAiException(LocalAiProblem.Failed, answer.error);
                }

                outcome = "ok";
                return answer.message?.content ?? string.Empty;
            }
            catch (Exception error) when (!(error is LocalAiException))
            {
                if (cancel.IsCancellationRequested)
                {
                    outcome = "cancelled";
                    throw new OperationCanceledException(cancel);
                }

                if (timeout.IsCancellationRequested)
                {
                    outcome = "timed out";
                    throw new LocalAiException(LocalAiProblem.TooSlow, "The model took too long to answer.", error);
                }

                LocalAiProblem problem = error is HttpRequestException ? LocalAiProblem.NotRunning : LocalAiProblem.Failed;
                throw new LocalAiException(problem, error.Message, error);
            }
            finally
            {
                Debug.Log($"[Ollama] {kind} {outcome} in {watch.ElapsedMilliseconds} ms ({settings.Model})");
            }
        }

        private static HttpRequestMessage BuildRequest(LocalAiSettings settings, List<ChatMessage> messages, int maxTokens, string format)
        {
            var body = new ChatRequest
            {
                model = settings.Model,
                messages = messages,
                stream = false,
                think = false,
                keep_alive = settings.KeepLoaded,
                options = new ChatOptions
                {
                    temperature = settings.Temperature,
                    num_ctx = settings.ContextTokens,
                    num_predict = maxTokens
                }
            };
            string json = JsonUtility.ToJson(body);
            if (format != null)
            {
                // JsonUtility cannot write a schema, so it is added to the finished object.
                json = $"{json.Substring(0, json.Length - 1)},\"format\":{format}}}";
            }

            return new HttpRequestMessage(HttpMethod.Post, $"{settings.Address}/api/chat")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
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
        private sealed class ChatResponse
        {
            public ChatMessage message;
            public string error;
        }
    }
}
