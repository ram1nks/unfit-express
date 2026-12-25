// Written with Claude; edited by Ahmet: settings screen
using System;
using UnfitExpress.Audio;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class SettingsView : MonoBehaviour
    {
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Text musicText;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Text sfxText;
        [SerializeField] private Slider ambienceSlider;
        [SerializeField] private Text ambienceText;
        [SerializeField] private Slider mouseSlider;
        [SerializeField] private Text mouseText;
        [SerializeField] private SegmentedControl display;
        [SerializeField] private SegmentedControl graphics;
        [SerializeField] private Button resetButton;

        private void Awake()
        {
            Bind(musicSlider, musicText, value => GameSettings.Music = value);
            Bind(sfxSlider, sfxText, value => GameSettings.Sfx = value);
            Bind(ambienceSlider, ambienceText, value => GameSettings.Ambience = value);
            Bind(mouseSlider, mouseText, value => GameSettings.Mouse = value);
            display.Chosen += index =>
            {
                GameSettings.Fullscreen = index == 0;
                GameSettings.ApplyDisplay();
            };
            graphics.Chosen += index =>
            {
                GameSettings.Graphics = (GraphicsLevel)index;
                GameSettings.ApplyGraphics();
            };
            resetButton.onClick.AddListener(ResetAll);
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void OnDisable()
        {
            PlayerPrefs.Save();
        }

        private static void Bind(Slider slider, Text label, Action<int> save)
        {
            slider.onValueChanged.AddListener(raw =>
            {
                int value = Mathf.RoundToInt(raw);
                label.text = value.ToString();
                save(value);
                ApplyVolumes();
            });
        }

        private void ResetAll()
        {
            bool wasFullscreen = GameSettings.Fullscreen;
            GameSettings.ResetToDefaults();
            if (!wasFullscreen)
            {
                GameSettings.ApplyDisplay();
            }

            GameSettings.ApplyGraphics();
            ApplyVolumes();
            Refresh();
        }

        private void Refresh()
        {
            SetSlider(musicSlider, musicText, GameSettings.Music);
            SetSlider(sfxSlider, sfxText, GameSettings.Sfx);
            SetSlider(ambienceSlider, ambienceText, GameSettings.Ambience);
            SetSlider(mouseSlider, mouseText, GameSettings.Mouse);
            display.Select(GameSettings.Fullscreen ? 0 : 1);
            graphics.Select((int)GameSettings.Graphics);
        }

        private static void SetSlider(Slider slider, Text label, int value)
        {
            slider.SetValueWithoutNotify(value);
            label.text = value.ToString();
        }

        private static void ApplyVolumes()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ApplyVolumes();
            }
        }
    }
}
