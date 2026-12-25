// Written with Claude; edited by Ahmet: parcel condition tag
using UnfitExpress.Cargo;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>Condition tag for one parcel that is not delivered yet.</summary>
    public sealed class CargoTag : MonoBehaviour
    {
        [SerializeField] private Text typeText;
        [SerializeField] private Text percentText;
        [SerializeField] private RectTransform percentSign;
        [SerializeField] private Text destinationText;
        [SerializeField] private Image topEdge;
        [SerializeField] private Image bar;

        public void Show(CargoItem item)
        {
            gameObject.SetActive(true);
            typeText.text = UiFormat.ParcelType(item);
            destinationText.text = item.Destination.DoorstepName;
            percentText.text = UiFormat.Percent(item).ToString();
            percentSign.anchoredPosition = new Vector2(percentText.rectTransform.anchoredPosition.x + percentText.preferredWidth + 4f, percentSign.anchoredPosition.y);
            bar.rectTransform.anchorMax = new Vector2(item.HealthFraction, 1f);

            bool warn = item.HealthFraction < UiTheme.LowCondition || item.State == CargoState.Carried;
            topEdge.color = warn ? UiTheme.Orange : UiTheme.Ink;
            bar.color = topEdge.color;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
