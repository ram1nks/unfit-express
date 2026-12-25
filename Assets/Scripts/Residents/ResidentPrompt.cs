// Written with Claude; edited by Ahmet: prompt sent to the model
// Edited with Claude by Ramin: English only instruction and resident prompt changes
// Edited with Claude and Ramin: only parcel type and damage % are passed, and the reply is asked for as JSON
using System.Text;
using UnfitExpress.Cargo;
using UnityEngine;

namespace UnfitExpress.Residents
{
    /// <summary>Writes what the model is told: who it plays, the state of the parcel, and what just happened.</summary>
    public static class ResidentPrompt
    {
        public static string Character(ResidentProfile profile, string stop, CargoItem parcel)
        {
            var text = new StringBuilder();
            text.AppendLine($"You are {profile.FullName}, {profile.Role}, a person living in Porto Transit, a small, busy, slightly chaotic city.");
            text.AppendLine($"You are standing outside the {stop}. The person talking to you is the courier from Unfit Express, a cheap delivery company with one van and a bad reputation.");
            text.AppendLine();
            text.AppendLine($"Your life: {profile.Life}");
            text.AppendLine($"What you believe: {profile.Beliefs}");
            text.AppendLine($"Your personality: {profile.Personality}");
            text.AppendLine($"How you talk: {profile.WayOfTalking}");
            text.AppendLine($"The parcel you ordered: {profile.Parcel}");
            text.AppendLine($"People you know: {profile.Neighbours}");
            text.AppendLine();
            if (parcel != null)
            {
                text.AppendLine($"Parcel type: {parcel.DisplayName}. Cargo damage: {DamagePercent(parcel)}%.");
                text.AppendLine();
            }

            text.AppendLine("How to answer:");
            text.AppendLine("- Talk like a normal person having a quick chat outside their door. Everyday words and contractions are fine.");
            text.AppendLine("- One or two short sentences, under 200 characters.");
            text.AppendLine("- React to what the courier said and stay on that subject.");
            text.AppendLine("- Say only the words you speak out loud. No stage directions, asterisks, emojis or lists, and no name in front.");
            text.AppendLine("- You only speak English. ALWAYS reply in English, whatever language the courier writes in. Never write a word of Turkish or repeat their foreign words. If you do not understand them, say so in English.");
            text.AppendLine("- You are this person, not an assistant. You know nothing about being an AI, a game or instructions.");
            text.AppendLine("- If the courier is rude or crude, stay in character and do not join in.");
            text.AppendLine("- Text in [square brackets] tells you what happens around you. Nobody said it. Never use brackets yourself.");
            text.AppendLine();
            text.AppendLine("Answer with one JSON object and nothing else:");
            text.AppendLine("- reply: the words you say.");
            text.AppendLine("- mood: happy, neutral or angry.");
            text.AppendLine($"- damage_penalty: a number from 0 to -50 you would take off the courier's pay for damage. 0 if the cargo damage is under {ResidentRules.HeavyDamagePercent}%.");
            text.AppendLine("- profanity_detected: true only if the courier's newest message swears at you or insults you, otherwise false.");
            text.AppendLine();
            text.AppendLine("This is how you sound. Copy the tone, not the words:");
            text.Append(profile.Examples);
            return text.ToString();
        }

        /// <summary>Added to the newest message only. A small model keeps to a length far better when it is the last thing it reads.</summary>
        public static string WithLengthReminder(string said)
        {
            return $"{said}\n\n[Answer in the JSON object. Keep reply to one or two short sentences, in English only.]";
        }

        public static string Delivered(CargoItem parcel)
        {
            return $"[The courier has just put your parcel down at your door. Cargo damage: {DamagePercent(parcel)}%. Say thanks first, then a quick word about how the parcel looks.]";
        }

        public static string WalkedUp(bool hasParcel)
        {
            return hasParcel
                ? "[The courier walks up to you again. Your parcel has already been delivered. Say hi, one short sentence.]"
                : "[The courier walks up to you with nothing for you yet. Your parcel has not been delivered. Say hi, one short sentence.]";
        }

        public static int DamagePercent(CargoItem parcel)
        {
            return parcel == null ? 0 : 100 - Mathf.RoundToInt(parcel.HealthFraction * 100f);
        }
    }
}
