// Written with Claude; edited by Ramin: fixed markers on the minimap
using UnfitExpress.World;
using UnityEngine;

namespace UnfitExpress.Minimap
{
    public sealed class MinimapMarker : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private DeliveryZone zone;
        [SerializeField] private Renderer markerRenderer;
        [SerializeField] private Color activeColor = Color.green;
        [SerializeField] private Color dimmedColor = Color.gray;

        private void Start()
        {
            Paint(activeColor);
            if (zone != null)
            {
                zone.DeliveryCompleted += HandleCompleted;
            }
        }

        private void OnDestroy()
        {
            if (zone != null)
            {
                zone.DeliveryCompleted -= HandleCompleted;
            }
        }

        private void HandleCompleted(DeliveryZone completed)
        {
            Paint(dimmedColor);
        }

        private void Paint(Color color)
        {
            var block = new MaterialPropertyBlock();
            markerRenderer.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            markerRenderer.SetPropertyBlock(block);
        }
    }
}
