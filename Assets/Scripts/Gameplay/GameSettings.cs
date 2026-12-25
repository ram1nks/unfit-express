// Written with Claude; edited by Ahmet: player settings saved with PlayerPrefs
using UnityEngine;

namespace UnfitExpress.Gameplay
{
    public enum GraphicsLevel
    {
        Low,
        Medium,
        High
    }

    /// <summary>Player settings, saved with PlayerPrefs.</summary>
    public static class GameSettings
    {
        public const int DefaultVolume = 100;
        public const int DefaultMouse = 50;
        private const float SilenceDecibels = -80f;

        private static readonly string[] QualityNames = { "PC Low", "PC", "PC High" };

        public static int Music
        {
            get => PlayerPrefs.GetInt("settings.music", DefaultVolume);
            set => PlayerPrefs.SetInt("settings.music", value);
        }

        public static int Sfx
        {
            get => PlayerPrefs.GetInt("settings.sfx", DefaultVolume);
            set => PlayerPrefs.SetInt("settings.sfx", value);
        }

        public static int Ambience
        {
            get => PlayerPrefs.GetInt("settings.ambience", DefaultVolume);
            set => PlayerPrefs.SetInt("settings.ambience", value);
        }

        public static int Mouse
        {
            get => PlayerPrefs.GetInt("settings.mouse", DefaultMouse);
            set => PlayerPrefs.SetInt("settings.mouse", value);
        }

        /// <summary>1 at the default of 50, 2 at 100, and never fully zero.</summary>
        public static float MouseScale => Mathf.Max(0.05f, Mouse / (float)DefaultMouse);

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt("settings.fullscreen", 1) == 1;
            set => PlayerPrefs.SetInt("settings.fullscreen", value ? 1 : 0);
        }

        public static GraphicsLevel Graphics
        {
            get => (GraphicsLevel)PlayerPrefs.GetInt("settings.graphics", (int)GraphicsLevel.Medium);
            set => PlayerPrefs.SetInt("settings.graphics", (int)value);
        }

        public static float ToDecibels(int volume)
        {
            return volume <= 0 ? SilenceDecibels : Mathf.Max(SilenceDecibels, 20f * Mathf.Log10(volume / 100f));
        }

        public static void ApplyDisplay()
        {
            if (Fullscreen)
            {
                Resolution native = Screen.currentResolution;
                Screen.SetResolution(native.width, native.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            }
        }

        public static void ApplyGraphics()
        {
            int index = System.Array.IndexOf(QualitySettings.names, QualityNames[(int)Graphics]);
            if (index >= 0 && index != QualitySettings.GetQualityLevel())
            {
                QualitySettings.SetQualityLevel(index, true);
            }
        }

        public static void ResetToDefaults()
        {
            Music = DefaultVolume;
            Sfx = DefaultVolume;
            Ambience = DefaultVolume;
            Mouse = DefaultMouse;
            Fullscreen = true;
            Graphics = GraphicsLevel.Medium;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ApplySavedOnLaunch()
        {
            ApplyGraphics();
        }
    }
}
