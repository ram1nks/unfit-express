// Written with Claude; edited by Ahmet: prompt beside a point in the world
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>Label that stays beside a point in the world.</summary>
    [DefaultExecutionOrder(200)]
    public sealed class InteractPrompt : MonoBehaviour
    {
        [SerializeField] private RectTransform label;
        [SerializeField] private Text keyText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text detailText;
        [SerializeField] private float textLeft = 114f;
        [SerializeField] private float textRight = 27f;
        [SerializeField] private float sideOffset = 90f;
        [SerializeField] private float screenMargin = 30f;

        private Camera view;
        private RectTransform area;
        private Vector3 worldPoint;

        private void Awake()
        {
            view = Camera.main;
            area = (RectTransform)transform;
            label.gameObject.SetActive(false);
        }

        public void Show(string key, string title, string detail, Vector3 point)
        {
            worldPoint = point;
            keyText.text = key;
            titleText.text = title;
            detailText.text = detail;
            float width = textLeft + Mathf.Max(titleText.preferredWidth, detailText.preferredWidth) + textRight;
            label.sizeDelta = new Vector2(width, label.sizeDelta.y);
            label.gameObject.SetActive(true);
        }

        public void Hide()
        {
            label.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (!label.gameObject.activeSelf)
            {
                return;
            }

            Vector3 screen = view.WorldToViewportPoint(worldPoint);
            Vector2 size = area.rect.size;
            Vector2 half = label.sizeDelta * 0.5f;
            Vector2 point = screen.z > 0f
                ? new Vector2((screen.x - 0.5f) * size.x + sideOffset + half.x, (screen.y - 0.5f) * size.y)
                : new Vector2(sideOffset + half.x, 0f);

            // Keep clear of the corner labels as well as the screen edge.
            float x = size.x * 0.5f - half.x - screenMargin;
            float y = size.y * 0.5f - half.y;
            point.x = Mathf.Clamp(point.x, -x, x);
            point.y = Mathf.Clamp(point.y, -y + 280f, y - 430f);
            label.anchoredPosition = point;
        }
    }
}
