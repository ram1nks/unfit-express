// Written with Claude; edited by Ahmet: key hint
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>A key cap with its action.</summary>
    public sealed class KeyHint : MonoBehaviour
    {
        [SerializeField] private Text keyText;
        [SerializeField] private Text actionText;

        public void Show(string key, string action)
        {
            gameObject.SetActive(true);
            keyText.text = key;
            actionText.text = action;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
