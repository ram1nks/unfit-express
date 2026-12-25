// Written with Claude; edited by Ahmet: choice buttons in settings
using System;
using UnityEngine;

namespace UnfitExpress.UI
{
    /// <summary>A row of buttons where one is chosen.</summary>
    public sealed class SegmentedControl : MonoBehaviour
    {
        [SerializeField] private LabelButton[] options;

        public event Action<int> Chosen;

        private void Awake()
        {
            for (int i = 0; i < options.Length; i++)
            {
                int index = i;
                options[i].onClick.AddListener(() =>
                {
                    Select(index);
                    Chosen?.Invoke(index);
                });
            }
        }

        public void Select(int index)
        {
            for (int i = 0; i < options.Length; i++)
            {
                options[i].SetColors(i == index ? UiTheme.Ink : UiTheme.Paper, i == index ? UiTheme.Paper : UiTheme.Ink);
            }
        }
    }
}
