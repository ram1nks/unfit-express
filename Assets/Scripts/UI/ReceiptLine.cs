// Written with Claude; edited by Ahmet: receipt line
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class ReceiptLine : MonoBehaviour
    {
        [SerializeField] private Text labelText;
        [SerializeField] private Text amountText;

        public void Show(string label, string amount, bool failed = false)
        {
            labelText.text = label;
            amountText.text = amount;
            labelText.color = failed ? UiTheme.StampRed : UiTheme.Ink;
            amountText.color = labelText.color;
            gameObject.SetActive(true);
        }
    }
}
