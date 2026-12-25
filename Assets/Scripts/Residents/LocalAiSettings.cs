// Written with Claude; edited by Ahmet: model and server settings
// Edited with Claude and Ramin: reply timeout is now 10-15 seconds
using UnityEngine;

namespace UnfitExpress.Residents
{
    /// <summary>Which local model the residents run on. Ollama must be installed and hold this model.</summary>
    [CreateAssetMenu(menuName = "Unfit Express/Local AI Settings")]
    public sealed class LocalAiSettings : ScriptableObject
    {
        [SerializeField] private string address = "http://127.0.0.1:11434";
        [SerializeField] private string model = "qwen3.5:4b";
        [Tooltip("Larger remembers more but uses more graphics memory.")]
        [SerializeField] private int contextTokens = 4096;
        [SerializeField] private int maxReplyTokens = 320;
        [SerializeField, Range(0f, 1.5f)] private float temperature = 0.8f;
        [Tooltip("How many of the latest messages a resident still remembers.")]
        [SerializeField] private int rememberedMessages = 16;
        [Tooltip("How long the model stays in graphics memory after the last message.")]
        [SerializeField] private string keepLoaded = "10m";
        [SerializeField] private float timeoutSeconds = 12f;

        public string Address => address.TrimEnd('/');
        public string Model => model;
        public int ContextTokens => contextTokens;
        public int MaxReplyTokens => maxReplyTokens;
        public float Temperature => temperature;
        public int RememberedMessages => rememberedMessages;
        public string KeepLoaded => keepLoaded;
        public float TimeoutSeconds => Mathf.Clamp(timeoutSeconds, 10f, 15f);
    }
}
