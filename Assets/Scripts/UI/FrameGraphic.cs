// Written with Claude; edited by Ahmet: hollow rectangle graphic
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>A hollow rectangle: key caps, bars and stamps.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FrameGraphic : MaskableGraphic
    {
        [SerializeField] private float thickness = 3f;

        public float Thickness
        {
            get => thickness;
            set
            {
                thickness = value;
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            float t = Mathf.Min(thickness, r.width * 0.5f, r.height * 0.5f);
            Quad(vh, r.xMin, r.yMax - t, r.xMax, r.yMax);
            Quad(vh, r.xMin, r.yMin, r.xMax, r.yMin + t);
            Quad(vh, r.xMin, r.yMin, r.xMin + t, r.yMax);
            Quad(vh, r.xMax - t, r.yMin, r.xMax, r.yMax);
        }

        private void Quad(VertexHelper vh, float x0, float y0, float x1, float y1)
        {
            var center = new Vector2(x0 + x1, y0 + y1) * 0.5f;
            UiMesh.AddRectangle(vh, center, new Vector2((x1 - x0) * 0.5f, 0f), new Vector2(0f, (y1 - y0) * 0.5f), color);
        }
    }
}
