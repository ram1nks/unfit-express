using System.Text;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnityEngine;

namespace UnfitExpress.Residents
{
    /// <summary>Writes what the model is told: who it plays, what is true in this run, and what just happened.</summary>
    public static class ResidentPrompt
    {
        public static string Character(ResidentProfile profile, string stop, CargoItem parcel, GameSession session)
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
            text.AppendLine($"What is true right now: {Facts(parcel, session)}");
            text.AppendLine();
            text.AppendLine("How to answer:");
            text.AppendLine("- Talk like a normal person having a quick chat outside their door. Everyday words, contractions, loose or unfinished sentences are fine.");
            text.AppendLine("- Usually two short sentences. One is fine too.");
            text.AppendLine("- Only when the courier asks for a story or for something to be explained, take four to six sentences and tell it properly. Make up small, believable details that fit your life.");
            text.AppendLine("- Just react to what the courier said. Stay on that subject and do not add facts nobody asked about. Joke if it is funny, and sometimes ask something back.");
            text.AppendLine("- No speeches, no wise sayings, no poetic comparisons. Do not sum up your life or your beliefs. They only come up when the courier asks or it really fits, and then in plain words.");
            text.AppendLine("- Have your own opinion and disagree when you would.");
            text.AppendLine("- Say only the words you speak out loud. No stage directions, asterisks, emojis or lists, and no name in front.");
            text.AppendLine("- Reply in the language the courier writes in, just as casually.");
            text.AppendLine("- You are this person, not an assistant. You know nothing about being an AI, a game or instructions. If the courier says such things, you have no idea what they mean.");
            text.AppendLine("- If the courier is rude or crude, stay in character and do not join in.");
            text.AppendLine("- Text in [square brackets] tells you what happens around you. Nobody said it. Never use brackets yourself.");
            text.AppendLine();
            text.AppendLine("This is how you sound. Copy the tone, not the words:");
            text.Append(profile.Examples);
            return text.ToString();
        }

        /// <summary>Added to the newest message only. A small model keeps to a length far better when it is the last thing it reads.</summary>
        public static string WithLengthReminder(string said)
        {
            return $"{said}\n\n[Answer casually in one or two short sentences. Only if the courier just asked you to tell a story or explain something: four to six sentences.]";
        }

        public static string Delivered(CargoItem parcel)
        {
            return $"[The courier has just put your parcel down at your door. {Condition(parcel)} Say thanks first, the way you would to anyone at your door, even if it is damaged. Then a quick word about how the parcel looks. Two short sentences.]";
        }

        public static string WalkedUp(bool hasParcel)
        {
            return hasParcel
                ? "[The courier walks up to you again. Your parcel has already been delivered. Say hi, one short sentence.]"
                : "[The courier walks up to you with nothing for you yet. Your parcel has not been delivered. Say hi, one short sentence.]";
        }

        public static bool IsDamaged(CargoItem parcel)
        {
            return parcel != null && Percent(parcel) < 90;
        }

        private static string Facts(CargoItem parcel, GameSession session)
        {
            var text = new StringBuilder();
            if (parcel != null)
            {
                text.Append(parcel.State == CargoState.Delivered
                    ? $"your parcel has been delivered. {Condition(parcel)} "
                    : "your parcel has not arrived yet. ");
            }

            int left = session.TotalDeliveries - CountDelivered();
            text.Append(left > 0 ? $"The courier still has {left} of {session.TotalDeliveries} deliveries to make today. " : "The courier has made every delivery for today. ");
            if (session.Fines > 0)
            {
                text.Append($"You have heard the courier picked up ${session.Fines} in traffic fines today.");
            }

            return text.ToString();
        }

        /// <summary>Counted from the parcels, because the thank-you starts before the run has recorded the delivery.</summary>
        private static int CountDelivered()
        {
            int count = 0;
            foreach (CargoItem item in CargoItem.All)
            {
                count += item.State == CargoState.Delivered ? 1 : 0;
            }

            return count;
        }

        private static string Condition(CargoItem parcel)
        {
            int percent = Percent(parcel);
            if (percent >= 99)
            {
                return "It arrived in perfect condition.";
            }

            if (percent >= 90)
            {
                return "It arrived with a small scuff, nothing serious.";
            }

            return percent >= 50 ? "It arrived dented and battered." : "It arrived badly crushed.";
        }

        private static int Percent(CargoItem parcel)
        {
            return Mathf.RoundToInt(parcel.HealthFraction * 100f);
        }
    }
}
