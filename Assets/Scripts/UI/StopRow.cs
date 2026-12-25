// Written with Claude; edited by Ahmet: address line on the next-stop label
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>One address line on the next-stop label.</summary>
    public sealed class StopRow : MonoBehaviour
    {
        [SerializeField] private Text nameText;
        [SerializeField] private Text statusText;
        [SerializeField] private RectTransform strike;
        [SerializeField] private GameObject doneMark;
        [SerializeField] private GameObject rule;

        public void Show(string stop, string status, bool done, bool isLast)
        {
            gameObject.SetActive(true);
            nameText.text = stop;
            nameText.color = done ? UiTheme.StruckGrey : UiTheme.Ink;
            statusText.text = done ? string.Empty : status;
            strike.gameObject.SetActive(done);
            strike.sizeDelta = new Vector2(nameText.preferredWidth, strike.sizeDelta.y);
            doneMark.SetActive(done);
            rule.SetActive(!isLast);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
