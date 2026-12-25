// Written with Claude; edited by Ramin: traffic offences with fines and suspicion
namespace UnfitExpress.Gameplay
{
    public readonly struct Infraction
    {
        public static readonly Infraction RedLight = new Infraction("Red light", 15, 40);
        public static readonly Infraction Speeding = new Infraction("Speeding", 8, 25);
        public static readonly Infraction PedestrianHit = new Infraction("Hit a pedestrian", 50, 120);

        public static readonly Infraction PoliceTicket = new Infraction("Police ticket", 0, 80);

        public string Label { get; }
        public int Suspicion { get; }
        public int Fine { get; }

        public Infraction(string label, int suspicion, int fine)
        {
            Label = label;
            Suspicion = suspicion;
            Fine = fine;
        }
    }
}
