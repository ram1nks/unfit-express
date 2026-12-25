// Written with Claude; edited by Ahmet: soft edged image
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>An Image whose plain rectangles get a soft edge. With a sprite it behaves like any Image.</summary>
    public sealed class SoftImage : Image
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            if (overrideSprite != null)
            {
                base.OnPopulateMesh(vh);
                return;
            }

            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width > 0f && r.height > 0f)
            {
                UiMesh.AddRectangle(vh, r.center, new Vector2(r.width * 0.5f, 0f), new Vector2(0f, r.height * 0.5f), color);
            }
        }
    }
}
