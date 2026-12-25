// Written with Claude; edited by Ahmet: one line of a conversation
namespace UnfitExpress.Residents
{
    public sealed class SpokenLine
    {
        public SpokenLine(bool fromPlayer, string text)
        {
            FromPlayer = fromPlayer;
            Text = text;
        }

        public bool FromPlayer { get; }
        public string Text { get; set; }
    }
}
