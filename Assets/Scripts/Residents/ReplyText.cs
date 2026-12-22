using System.Text.RegularExpressions;

namespace UnfitExpress.Residents
{
    /// <summary>Small models add stage directions and markup. Only the spoken words belong on screen.</summary>
    public static class ReplyText
    {
        private static readonly Regex Thinking = new Regex(@"<think>.*?(</think>|$)", RegexOptions.Singleline);
        private static readonly Regex Bold = new Regex(@"\*\*(.+?)\*\*", RegexOptions.Singleline);
        private static readonly Regex Action = new Regex(@"\*[^*]*(\*|$)|\[[^\]]*(\]|$)");
        private static readonly Regex Spaces = new Regex(@"\s+");
        private static readonly char[] SentenceEnds = { '.', '!', '?', '…', '。', '！', '？' };

        public static string Clean(string raw)
        {
            string text = Thinking.Replace(raw, string.Empty);
            text = Bold.Replace(text, "$1");
            text = Action.Replace(text, " ");
            text = Spaces.Replace(text, " ").Trim();
            bool quoted = text.Length > 1 && text[0] == '"' && text.IndexOf('"', 1) == text.Length - 1;
            return quoted ? text.Substring(1, text.Length - 2) : text;
        }

        /// <summary>Drops the unfinished last sentence of a reply that hit the length limit.</summary>
        public static string EndAtSentence(string text)
        {
            int end = text.LastIndexOfAny(SentenceEnds);
            return end > 0 ? text.Substring(0, end + 1) : text;
        }

        /// <summary>Square brackets are the game's own voice in the conversation, so the player cannot use them.</summary>
        public static string FromPlayer(string typed)
        {
            return Spaces.Replace(typed.Replace('[', '(').Replace(']', ')'), " ").Trim();
        }
    }
}
