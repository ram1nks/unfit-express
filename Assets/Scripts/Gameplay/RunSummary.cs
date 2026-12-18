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
        public int Net => BasePayout + TimeBonus - DamageDeduction - Fines;

        public RunSummary(int delivered, int total, int basePayout, int timeBonus, int damageDeduction, int fines)
        {
            Delivered = delivered;
            Total = total;
            BasePayout = basePayout;
            TimeBonus = timeBonus;
            DamageDeduction = damageDeduction;
            Fines = fines;
        }
    }
}
