// Written with Claude; edited by Ahmet: message format sent to Ollama
using System;

namespace UnfitExpress.Residents
{
    /// <summary>One message as the model sees it. The field names are Ollama's.</summary>
    [Serializable]
    public sealed class ChatMessage
    {
        public string role;
        public string content;

        public static ChatMessage System(string content) => new ChatMessage { role = "system", content = content };
        public static ChatMessage Courier(string content) => new ChatMessage { role = "user", content = content };
        public static ChatMessage Resident(string content) => new ChatMessage { role = "assistant", content = content };
    }
}
