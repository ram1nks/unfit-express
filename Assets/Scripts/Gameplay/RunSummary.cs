// Edited with Claude and Ramin: added customer penalties to the Net Payout
namespace UnfitExpress.Gameplay
{
    public readonly struct RunSummary
    {
        public int Delivered { get; }
        public int Total { get; }
        public int BasePayout { get; }
        public int TimeBonus { get; }
        public int DamageDeduction { get; }
        public int Fines { get; }
        public int CustomerPenalties { get; }
        public int Net => BasePayout + TimeBonus - DamageDeduction - Fines - CustomerPenalties;

        public RunSummary(int delivered, int total, int basePayout, int timeBonus, int damageDeduction, int fines, int customerPenalties)
        {
            Delivered = delivered;
            Total = total;
            BasePayout = basePayout;
            TimeBonus = timeBonus;
            DamageDeduction = damageDeduction;
            Fines = fines;
            CustomerPenalties = customerPenalties;
        }
    }
}
