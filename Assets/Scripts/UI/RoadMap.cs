// Written with Claude; edited by Ahmet: flat city map and road grid
using System.Collections.Generic;
using UnityEngine;

namespace UnfitExpress.UI
{
    /// <summary>Flat city map and road grid, baked from the scene by Tools > Unfit Express > Build UI.</summary>
    public sealed class RoadMap : ScriptableObject
    {
        [SerializeField] private Texture2D texture;
        [SerializeField] private Vector2 center;
        [SerializeField] private float size = 230f;
        [SerializeField] private float cellSize = 9f;
        [SerializeField] private Vector2[] roadCells = new Vector2[0];

        private static readonly Vector2Int[] Steps = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        private Dictionary<Vector2Int, Vector2> lookup;

        public Texture2D Texture => texture;
        public Vector2 Center => center;
        public float Size => size;

        public void Set(Texture2D mapTexture, Vector2 mapCenter, float mapSize, float roadCellSize, Vector2[] cells)
        {
            texture = mapTexture;
            center = mapCenter;
            size = mapSize;
            cellSize = roadCellSize;
            roadCells = cells;
            lookup = null;
        }

        /// <summary>Fills <paramref name="path"/> with the shortest way along the roads.</summary>
        public void FindPath(Vector2 from, Vector2 to, List<Vector2> path)
        {
            path.Clear();
            BuildLookup();
            if (lookup.Count == 0)
            {
                return;
            }

            Vector2Int start = NearestCell(from);
            Vector2Int goal = NearestCell(to);
            var cameFrom = new Dictionary<Vector2Int, Vector2Int> { { goal, goal } };
            var open = new Queue<Vector2Int>();
            open.Enqueue(goal);
            while (open.Count > 0 && !cameFrom.ContainsKey(start))
            {
                Vector2Int cell = open.Dequeue();
                foreach (Vector2Int step in Steps)
                {
                    Vector2Int next = cell + step;
                    if (lookup.ContainsKey(next) && !cameFrom.ContainsKey(next))
                    {
                        cameFrom[next] = cell;
                        open.Enqueue(next);
                    }
                }
            }

            if (!cameFrom.ContainsKey(start))
            {
                return;
            }

            path.Add(from);
            for (Vector2Int cell = start; cell != goal; cell = cameFrom[cell])
            {
                path.Add(lookup[cameFrom[cell]]);
            }

            path.Add(to);
        }

        private Vector2Int NearestCell(Vector2 point)
        {
            Vector2Int best = default;
            float bestDistance = float.MaxValue;
            foreach (KeyValuePair<Vector2Int, Vector2> pair in lookup)
            {
                float distance = (pair.Value - point).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = pair.Key;
                }
            }

            return best;
        }

        private void BuildLookup()
        {
            if (lookup != null)
            {
                return;
            }

            lookup = new Dictionary<Vector2Int, Vector2>();
            foreach (Vector2 cell in roadCells)
            {
                Vector2 offset = (cell - roadCells[0]) / cellSize;
                lookup[new Vector2Int(Mathf.RoundToInt(offset.x), Mathf.RoundToInt(offset.y))] = cell;
            }
        }
    }
}
