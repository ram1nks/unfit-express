// Written with Claude; edited by Ramin: result of a run for the receipt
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
        public int Carried { get; }
        public int Net => Carried + BasePayout + TimeBonus - DamageDeduction - Fines - CustomerPenalties;

        public RunSummary(int delivered, int total, int basePayout, int timeBonus, int damageDeduction, int fines, int customerPenalties, int carried = 0)
        {
            Delivered = delivered;
            Total = total;
            BasePayout = basePayout;
            TimeBonus = timeBonus;
            DamageDeduction = damageDeduction;
            Fines = fines;
            CustomerPenalties = customerPenalties;
            Carried = carried;
        }
    }
}
