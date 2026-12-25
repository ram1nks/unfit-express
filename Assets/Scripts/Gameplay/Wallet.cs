// Written with Claude; edited by Ramin: money carried from day one to day two
namespace UnfitExpress.Gameplay
{
    /// <summary>The money taken from one level into the next. It can be negative, which is a debt.</summary>
    public static class Wallet
    {
        public static int Balance { get; private set; }

        public static void Keep(int money)
        {
            Balance = money;
        }

        public static void Reset()
        {
            Balance = 0;
        }
    }
}
