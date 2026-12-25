// Written with Claude; edited by Ahmet: chat bubble
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    public sealed class ChatBubble : MonoBehaviour
    {
        [SerializeField] private Text words;

        public void Show(string text)
        {
            words.text = text;
            gameObject.SetActive(true);
        }
    }
}
