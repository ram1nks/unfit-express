// Written with Claude; edited by Ahmet: UI colours
using UnityEngine;

namespace UnfitExpress.UI
{
    /// <summary>Colors from UI_Handoff/tokens.json.</summary>
    public static class UiTheme
    {
        public static readonly Color Ink = Hex(0x141414);
        public static readonly Color Paper = Hex(0xFBFBF9);
        public static readonly Color Orange = Hex(0xFF5A1F);
        public static readonly Color StampRed = Hex(0xB3230F);
        public static readonly Color MarkerBlue = Hex(0x1B3FB0);
        public static readonly Color TrackGrey = Hex(0xD3D3CC);
        public static readonly Color Hairline = Hex(0xC9C9C2);
        public static readonly Color StruckGrey = Hex(0x5B5B58);
        public static readonly Color MapGround = Hex(0xE9E9E3);
        public static readonly Color MapRoad = Hex(0xFFFFFF);
        public static readonly Color MapBuilding = Hex(0xBDBDB4);
        public static readonly Color MapPinDone = Hex(0xB9B9B2);

        public const float LowCondition = 0.7f;
        public const float LastSeconds = 30f;

        private static Color Hex(int rgb)
        {
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }
    }
}
