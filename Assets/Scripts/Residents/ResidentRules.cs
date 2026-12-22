// Edited with Claude and Ramin: added penalty rules, local profanity filter and offline preset lines
using System.Text.RegularExpressions;
using UnityEngine;

namespace UnfitExpress.Residents
{
    /// <summary>What the game decides by itself, with or without the model.</summary>
    public static class ResidentRules
    {
        public const int HeavyDamagePercent = 30;
        public const int MinDamagePenalty = 15;
        public const int MaxDamagePenalty = 50;
        public const int ProfanityFine = 100;
        private const int ScratchedPercent = 10;

        private static readonly Regex Profanity = new Regex(
            @"\b(f+u+c+k\w*|motherf\w*|shit\w*|bullshit|bitch\w*|asshole\w*|arsehole\w*|bastard\w*|cunt\w*|dick(head)?s?|wanker\w*|prick|piss off|idiot\w*|moron\w*"
            + @"|amk|aq|amına\w*|siktir\w*|sikeyim|sikik|orospu\w*|piç|yarrak\w*|göt|salak|aptal|gerizekalı)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static bool HasProfanity(string text)
        {
            return Profanity.IsMatch(text);
        }

        /// <summary>Only a heavily damaged parcel costs extra. The model may ask for more, never for less.</summary>
        public static int DamagePenalty(int damagePercent, int suggested)
        {
            if (damagePercent < HeavyDamagePercent)
            {
                return 0;
            }

            return Mathf.Clamp(Mathf.Max(suggested, damagePercent / 2), MinDamagePenalty, MaxDamagePenalty);
        }

        public static ResidentReply DeliveryFallback(ResidentProfile profile, int damagePercent)
        {
            string text = damagePercent > ScratchedPercent ? profile.ThanksForDamaged : profile.Thanks;
            return new ResidentReply(text, MoodFor(damagePercent));
        }

        public static ResidentReply GreetingFallback(ResidentProfile profile)
        {
            return new ResidentReply(profile.Hello, Mood.Neutral);
        }

        public static ResidentReply ChatFallback(bool delivered, int damagePercent, bool profane)
        {
            if (profane)
            {
                return new ResidentReply("Hey, watch your mouth! I'm reporting that.", Mood.Angry, profanity: true);
            }

            if (!delivered)
            {
                return new ResidentReply("Mm, sure. Have you got my parcel, though?", Mood.Neutral);
            }

            if (damagePercent >= HeavyDamagePercent)
            {
                return new ResidentReply("Honestly, I'm still looking at the state of this box.", Mood.Angry);
            }

            return damagePercent > ScratchedPercent
                ? new ResidentReply("Right. It's a bit knocked about, but it'll do.", Mood.Neutral)
                : new ResidentReply("Yeah. Anyway, thanks again, it got here nicely.", Mood.Happy);
        }

        private static Mood MoodFor(int damagePercent)
        {
            if (damagePercent >= HeavyDamagePercent)
            {
                return Mood.Angry;
            }

            return damagePercent > ScratchedPercent ? Mood.Neutral : Mood.Happy;
        }
    }
}
