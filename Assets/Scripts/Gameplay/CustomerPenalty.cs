// Edited with Claude and Ramin: added customer penalties for the Net Payout
namespace UnfitExpress.Gameplay
{
    public readonly struct CustomerPenalty
    {
        public CustomerPenalty(string label, int amount)
        {
            Label = label;
            Amount = amount;
        }

        public string Label { get; }
        public int Amount { get; }
    }
}
