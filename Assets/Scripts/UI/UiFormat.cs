// Written with Claude; edited by Ahmet: text formatting for the UI
using UnfitExpress.Cargo;
using UnityEngine;

namespace UnfitExpress.UI
{
    public static class UiFormat
    {
        private static readonly string[] CountWords = { "no", "one", "two", "three", "four", "five", "six" };

        public static string Clock(float seconds)
        {
            int whole = Mathf.CeilToInt(seconds);
            return $"{whole / 60}:{whole % 60:00}";
        }

        public static string Money(int amount)
        {
            return amount < 0 ? $"-${-amount}" : $"${amount}";
        }

        /// <summary>Rounded to 5 m so the label does not flicker.</summary>
        public static string Distance(float metres)
        {
            return $"{Mathf.RoundToInt(metres / 5f) * 5} m";
        }

        public static int Percent(CargoItem item)
        {
            return Mathf.RoundToInt(item.HealthFraction * 100f);
        }

        /// <summary>"Heavy parcel" becomes "Heavy".</summary>
        public static string ParcelType(CargoItem item)
        {
            return item.DisplayName.Replace(" parcel", string.Empty);
        }

        public static string Count(int value)
        {
            return value >= 0 && value < CountWords.Length ? CountWords[value] : value.ToString();
        }
    }
}
