// Edited with Claude and Ramin: added the structured NPC reply with JSON parsing and validation
using System;
using UnityEngine;

namespace UnfitExpress.Residents
{
    public enum Mood
    {
        Happy,
        Neutral,
        Angry
    }

    /// <summary>What a resident says and how they feel about it. Only validated values get in here.</summary>
    public sealed class ResidentReply
    {
        public ResidentReply(string text, Mood mood, int damagePenalty = 0, bool profanity = false)
        {
            Text = text;
            Mood = mood;
            DamagePenalty = damagePenalty;
            Profanity = profanity;
        }

        public string Text { get; }
        public Mood Mood { get; }

        /// <summary>The model's suggestion, 0 to 50. The game decides what is really charged.</summary>
        public int DamagePenalty { get; }

        public bool Profanity { get; }

        public static bool TryParse(string raw, out ResidentReply reply)
        {
            reply = null;
            if (string.IsNullOrEmpty(raw))
            {
                return false;
            }

            // Anything around the object, such as code fences or thinking, is dropped.
            int start = raw.IndexOf('{');
            int end = raw.LastIndexOf('}');
            if (start < 0 || end <= start)
            {
                return false;
            }

            Data data;
            try
            {
                data = JsonUtility.FromJson<Data>(raw.Substring(start, end - start + 1));
            }
            catch (ArgumentException)
            {
                return false;
            }

            string text = ReplyText.Limit(ReplyText.Clean(data.reply ?? string.Empty));
            if (text.Length == 0)
            {
                return false;
            }

            int penalty = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(data.damage_penalty)), 0, ResidentRules.MaxDamagePenalty);
            reply = new ResidentReply(text, ParseMood(data.mood), penalty, data.profanity_detected);
            return true;
        }

        /// <summary>The same shape the model is asked for, so its memory of its own lines matches.</summary>
        public string ToJson()
        {
            return JsonUtility.ToJson(new Data
            {
                reply = Text,
                mood = Mood.ToString().ToLowerInvariant(),
                damage_penalty = -DamagePenalty,
                profanity_detected = Profanity
            });
        }

        private static Mood ParseMood(string mood)
        {
            switch (mood?.Trim().ToLowerInvariant())
            {
                case "happy":
                    return Mood.Happy;
                case "angry":
                    return Mood.Angry;
                default:
                    return Mood.Neutral;
            }
        }

        [Serializable]
        private sealed class Data
        {
            public string reply;
            public string mood;
            public float damage_penalty;
            public bool profanity_detected;
        }
    }
}
