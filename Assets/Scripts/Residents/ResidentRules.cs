// Written with Claude; edited by Ramin: penalty, profanity, language and offline line rules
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
        public const float HangUpSeconds = 2.5f;
        private const int ScratchedPercent = 10;

        private static readonly Regex Profanity = new Regex(
            @"\b(f+u+c+k\w*|motherf\w*|shit\w*|bullshit|bitch\w*|asshole\w*|arsehole\w*|bastard\w*|cunt\w*|dick(head)?s?|wanker\w*|prick|piss off|idiot\w*|moron\w*)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        // Turkish letters, or common Turkish words and swear words, mostly as typed without them.
        // Words that are also everyday English (he, al, git, gel, got) are left out on purpose.
        private static readonly Regex Turkish = new Regex(
            @"[çÇğĞıİöÖşŞüÜ]|\b("
            + @"merhaba|selam\w*|naber\w*|nasil\w*|tesekkur\w*|sagol\w*|saol|evet|hayir|tamam\w*|lutfen|gunaydin|iyi|gunler|degil\w*|misin\w*|musun\w*"
            + @"|bir|bu|su|ben|sen|biz|siz|seni|beni|sana|bana|senin|benim|var|yok|ne|niye|neden|nerede|nerde|kim|kac|hangi|cok|guzel|kotu"
            + @"|kanka|abi|abla|lan|ulan|olum|oglum|hocam|kardes\w*|yav|paket|paketin\w*|kargom|kargon\w*|getirdim|geldim|istiyorum|bilmiyorum|anlamadim|napiyon|napiyorsun"
            + @"|amk|aq|amq|amina\w*|amcik\w*|sik|sik(er|eyim|erim|tir|ik|im|tim|ecem|ecegim|icem|iyim)\w*|orospu\w*|yarrak\w*|yarak|anan|anani\w*|anana|got(un|veren)\w*"
            + @"|ibne\w*|kahpe\w*|pezevenk\w*|serefsiz\w*|mal|salak\w*|aptal\w*|gerizekali\w*)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>English swearing only. Turkish is never fined.</summary>
        public static bool HasProfanity(string text)
        {
            return Profanity.IsMatch(text);
        }

        public static bool IsTurkish(string text)
        {
            return Turkish.IsMatch(text);
        }

        /// <summary>Residents only speak English. A reply in Turkish is swapped for a line that does.</summary>
        public static ResidentReply InEnglish(ResidentReply reply)
        {
            return IsTurkish(reply.Text)
                ? new ResidentReply("Sorry, love, English only on this doorstep. Come again?", reply.Mood, reply.DamagePenalty, reply.Profanity)
                : reply;
        }

        public static ResidentReply ProfanityHangUp()
        {
            return new ResidentReply("Excuse me?! I don't have to listen to that. Goodbye!", Mood.Angry, profanity: true);
        }

        public static ResidentReply TurkishHangUp()
        {
            return new ResidentReply("What are you even saying? I'm done here.", Mood.Angry);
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

        public static ResidentReply ChatFallback(bool delivered, int damagePercent)
        {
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
