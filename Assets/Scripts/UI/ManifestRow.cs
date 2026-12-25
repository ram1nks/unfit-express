// Written with Claude; edited by Ahmet: manifest row
using UnfitExpress.Cargo;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class ManifestRow : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Text stopText;
        [SerializeField] private Text parcelText;
        [SerializeField] private Text percentText;
        [SerializeField] private RectTransform percentSign;
        [SerializeField] private RectTransform bar;
        [SerializeField] private Text paysText;
        [SerializeField] private Text statusText;
        [SerializeField] private GameObject deliveredMark;

        public void Show(CargoItem item, bool isNext, float distance)
        {
            bool delivered = item.State == CargoState.Delivered;
            background.color = isNext ? UiTheme.Orange : UiTheme.Paper;
            stopText.text = item.Destination.DoorstepName;
            parcelText.text = item.DisplayName;
            percentText.text = UiFormat.Percent(item).ToString();
            percentSign.anchoredPosition = new Vector2(percentText.rectTransform.anchoredPosition.x + percentText.preferredWidth + 2f, percentSign.anchoredPosition.y);
            bar.anchorMax = new Vector2(item.HealthFraction, 1f);
            paysText.text = UiFormat.Money(item.Payout);
            deliveredMark.SetActive(delivered);
            statusText.text = delivered ? string.Empty : Status(item, isNext, distance);
        }

        private static string Status(CargoItem item, bool isNext, float distance)
        {
            if (item.State == CargoState.Carried)
            {
                return "In your hands";
            }

            if (isNext && item.State == CargoState.InVan)
            {
                return $"Next, {UiFormat.Distance(distance)}";
            }

            return item.State == CargoState.InVan ? "In the van" : "Not loaded";
        }
    }
}
