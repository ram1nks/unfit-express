// Written with Claude; edited by Ahmet: suspicion gauge
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class SuspicionGauge : MonoBehaviour
    {
        [SerializeField] private Text valueText;
        [SerializeField] private RectTransform fill;
        [SerializeField] private RectTransform tick;

        public void Show(SuspicionMeter meter)
        {
            float max = meter.MaxValue;
            valueText.text = meter.Value.ToString();
            fill.anchorMax = new Vector2(meter.Value / max, 1f);
            float threshold = meter.PoliceAlertThreshold / max;
            tick.anchorMin = new Vector2(threshold, tick.anchorMin.y);
            tick.anchorMax = new Vector2(threshold, tick.anchorMax.y);
        }
    }
}
