// Written with Claude; edited by Ahmet: route line on the maps
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>A thick line that is clipped to its own rectangle.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RouteLine : MaskableGraphic
    {
        [SerializeField] private float width = 10f;

        private readonly List<Vector2> points = new List<Vector2>();

        public void SetPoints(List<Vector2> localPoints)
        {
            points.Clear();
            points.AddRange(localPoints);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = rectTransform.rect;
            for (int i = 1; i < points.Count; i++)
            {
                Vector2 a = points[i - 1];
                Vector2 b = points[i];
                if (Clip(rect, ref a, ref b))
                {
                    AddSegment(vh, a, b);
                }
            }
        }

        private void AddSegment(VertexHelper vh, Vector2 a, Vector2 b)
        {
            Vector2 along = (b - a).normalized * (width * 0.5f);
            if (along == Vector2.zero)
            {
                return;
            }

            // Extending both ends by half the width closes the corners.
            a -= along;
            b += along;
            Vector2 side = new Vector2(-along.y, along.x);
            UiMesh.AddRectangle(vh, (a + b) * 0.5f, (b - a) * 0.5f, side, color);
        }

        private bool Clip(Rect outer, ref Vector2 a, ref Vector2 b)
        {
            float half = width * 0.5f;
            Rect rect = Rect.MinMaxRect(outer.xMin + half, outer.yMin + half, outer.xMax - half, outer.yMax - half);
            Vector2 d = b - a;
            float t0 = 0f;
            float t1 = 1f;
            if (!ClipEdge(-d.x, a.x - rect.xMin, ref t0, ref t1) || !ClipEdge(d.x, rect.xMax - a.x, ref t0, ref t1)
                || !ClipEdge(-d.y, a.y - rect.yMin, ref t0, ref t1) || !ClipEdge(d.y, rect.yMax - a.y, ref t0, ref t1))
            {
                return false;
            }

            Vector2 origin = a;
            a = origin + d * t0;
            b = origin + d * t1;
            return true;
        }

        private static bool ClipEdge(float p, float q, ref float t0, ref float t1)
        {
            if (Mathf.Approximately(p, 0f))
            {
                return q >= 0f;
            }

            float r = q / p;
            if (p < 0f)
            {
                t0 = Mathf.Max(t0, r);
            }
            else
            {
                t1 = Mathf.Min(t1, r);
            }

            return t0 <= t1;
        }
    }
}
