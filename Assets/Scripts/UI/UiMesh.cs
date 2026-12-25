// Written with Claude; edited by Ahmet: mesh helper for soft edges
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    internal static class UiMesh
    {
        private const float Feather = 0.8f;

        /// <summary>Adds a rectangle with a thin soft edge outside it, because tilted overlay UI gets no anti-aliasing.</summary>
        /// <param name="along">Half the length, as a vector.</param>
        /// <param name="side">Half the thickness, as a vector at a right angle to <paramref name="along"/>.</param>
        public static void AddRectangle(VertexHelper vh, Vector2 center, Vector2 along, Vector2 side, Color32 color)
        {
            Vector2 a = along.normalized * Feather;
            Vector2 s = side.normalized * Feather;
            Color32 clear = color;
            clear.a = 0;
            int start = vh.currentVertCount;
            AddCorners(vh, center, along, side, color);
            AddCorners(vh, center, along + a, side + s, clear);
            vh.AddTriangle(start, start + 1, start + 2);
            vh.AddTriangle(start + 2, start + 3, start);
            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;
                vh.AddTriangle(start + i, start + 4 + i, start + 4 + next);
                vh.AddTriangle(start + 4 + next, start + next, start + i);
            }
        }

        private static void AddCorners(VertexHelper vh, Vector2 center, Vector2 along, Vector2 side, Color32 color)
        {
            vh.AddVert(center - along - side, color, Vector2.zero);
            vh.AddVert(center - along + side, color, Vector2.zero);
            vh.AddVert(center + along + side, color, Vector2.zero);
            vh.AddVert(center + along - side, color, Vector2.zero);
        }
    }
}
