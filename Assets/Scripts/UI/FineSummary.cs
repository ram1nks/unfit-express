// Written with Claude; edited by Ahmet: groups repeated fines
using System.Collections.Generic;
using UnfitExpress.Gameplay;

namespace UnfitExpress.UI
{
    /// <summary>Groups repeated fines: "Speeding x2".</summary>
    public static class FineSummary
    {
        public static List<KeyValuePair<string, int>> Build(IReadOnlyList<Infraction> infractions)
        {
            var order = new List<string>();
            var counts = new Dictionary<string, int>();
            var totals = new Dictionary<string, int>();
            foreach (Infraction infraction in infractions)
            {
                if (!counts.ContainsKey(infraction.Label))
                {
                    order.Add(infraction.Label);
                    counts[infraction.Label] = 0;
                    totals[infraction.Label] = 0;
                }

                counts[infraction.Label]++;
                totals[infraction.Label] += infraction.Fine;
            }

            var lines = new List<KeyValuePair<string, int>>();
            foreach (string label in order)
            {
                string text = counts[label] > 1 ? $"{label} x{counts[label]}" : label;
                lines.Add(new KeyValuePair<string, int>(text, totals[label]));
            }

            return lines;
        }
    }
}
