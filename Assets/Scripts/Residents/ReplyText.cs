// Written with Claude; edited by Ahmet: cleans the model's text
// Edited with Claude and Ramin: added code fence stripping and the reply length limit
using System.Text.RegularExpressions;

namespace UnfitExpress.Residents
{
    /// <summary>Small models add stage directions and markup. Only the spoken words belong on screen.</summary>
    public static class ReplyText
    {
        public const int MaxCharacters = 200;
        private const int MaxSentences = 2;

        private static readonly Regex Thinking = new Regex(@"<think>.*?(</think>|$)", RegexOptions.Singleline);
        private static readonly Regex Fences = new Regex(@"```\w*|`");
        private static readonly Regex Headings = new Regex(@"^\s*(#+|>|-)\s+", RegexOptions.Multiline);
        private static readonly Regex Bold = new Regex(@"(\*\*|__)(.+?)\1", RegexOptions.Singleline);
        private static readonly Regex Action = new Regex(@"\*[^*]*(\*|$)|\[[^\]]*(\]|$)");
        private static readonly Regex Spaces = new Regex(@"\s+");
        private static readonly Regex Sentence = new Regex(@"[.!?…]+[""']?(?=\s|$)|[。！？]");

        public static string Clean(string raw)
        {
            string text = Thinking.Replace(raw, string.Empty);
            text = Fences.Replace(text, string.Empty);
            text = Headings.Replace(text, string.Empty);
            text = Bold.Replace(text, "$2");
            text = Action.Replace(text, " ");
            text = Spaces.Replace(text, " ").Trim();
            bool quoted = text.Length > 1 && text[0] == '"' && text.IndexOf('"', 1) == text.Length - 1;
            return quoted ? text.Substring(1, text.Length - 2) : text;
        }

        /// <summary>At most two sentences and 200 characters, cut at a sentence or a word.</summary>
        public static string Limit(string text)
        {
            int sentences = 0;
            int end = 0;
            foreach (Match match in Sentence.Matches(text))
            {
                int after = match.Index + match.Length;
                if (after > MaxCharacters)
                {
                    break;
                }

                end = after;
                if (++sentences == MaxSentences)
                {
                    return text.Substring(0, end);
                }
            }

            if (text.Length <= MaxCharacters)
            {
                return text;
            }

            if (end > 0)
            {
                return text.Substring(0, end);
            }

            int space = text.LastIndexOf(' ', MaxCharacters - 1);
            return text.Substring(0, space > 0 ? space : MaxCharacters - 1).TrimEnd(',', ';', ':') + "…";
        }

        /// <summary>Square brackets are the game's own voice in the conversation, so the player cannot use them.</summary>
        public static string FromPlayer(string typed)
        {
            return Spaces.Replace(typed.Replace('[', '(').Replace(']', ')'), " ").Trim();
        }
    }
}
