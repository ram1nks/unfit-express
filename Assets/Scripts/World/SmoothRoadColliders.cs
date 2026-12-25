// Written with Claude; edited by Ramin: smooth road collision so the van does not snag
using System.Collections.Generic;
using UnityEngine;

namespace UnfitExpress.World
{
    /// <summary>
    /// The city is built from 9 m tiles, each with its own box colliders. A box sliding over the joint between two
    /// of them can catch on the hidden side face and stop dead. When the scene starts, the flat tiles are replaced
    /// by one ground collider and the pieces of each curb by one long box. What the player sees does not change.
    /// </summary>
    public sealed class SmoothRoadColliders : MonoBehaviour
    {
        private const float Tolerance = 0.02f;

        [SerializeField] private Transform[] groundGroups;
        [SerializeField] private Transform curbGroup;

        private void Awake()
        {
            MergeGround();
            MergeCurbs();
        }

        private void MergeGround()
        {
            var tiles = new List<BoxCollider>();
            foreach (Transform group in groundGroups)
            {
                tiles.AddRange(group.GetComponentsInChildren<BoxCollider>());
            }

            if (tiles.Count == 0)
            {
                return;
            }

            // All tiles share one top height, so their outer bounds make the same surface.
            Bounds ground = tiles[0].bounds;
            foreach (BoxCollider tile in tiles)
            {
                ground.Encapsulate(tile.bounds);
                tile.enabled = false;
            }

            AddBox("Ground Collider", ground);
        }

        private void MergeCurbs()
        {
            var boxes = new List<Bounds>();
            foreach (BoxCollider curb in curbGroup.GetComponentsInChildren<BoxCollider>())
            {
                boxes.Add(curb.bounds);
                curb.enabled = false;
            }

            bool merged = true;
            while (merged)
            {
                merged = false;
                for (int i = 0; i < boxes.Count; i++)
                {
                    for (int j = boxes.Count - 1; j > i; j--)
                    {
                        if (!FormsOneBox(boxes[i], boxes[j]))
                        {
                            continue;
                        }

                        Bounds joined = boxes[i];
                        joined.Encapsulate(boxes[j]);
                        boxes[i] = joined;
                        boxes.RemoveAt(j);
                        merged = true;
                    }
                }
            }

            foreach (Bounds box in boxes)
            {
                AddBox("Curb Collider", box);
            }
        }

        /// <summary>True when the two together cover exactly their shared outline, so nothing new gets blocked.</summary>
        private static bool FormsOneBox(Bounds a, Bounds b)
        {
            if (!Same(a.min.y, b.min.y) || !Same(a.max.y, b.max.y))
            {
                return false;
            }

            if (Contains(a, b) || Contains(b, a))
            {
                return true;
            }

            bool alongZ = Same(a.min.x, b.min.x) && Same(a.max.x, b.max.x) && Touch(a.min.z, a.max.z, b.min.z, b.max.z);
            bool alongX = Same(a.min.z, b.min.z) && Same(a.max.z, b.max.z) && Touch(a.min.x, a.max.x, b.min.x, b.max.x);
            return alongZ || alongX;
        }

        private static bool Contains(Bounds outer, Bounds inner)
        {
            return inner.min.x >= outer.min.x - Tolerance && inner.max.x <= outer.max.x + Tolerance
                && inner.min.z >= outer.min.z - Tolerance && inner.max.z <= outer.max.z + Tolerance;
        }

        private static bool Touch(float minA, float maxA, float minB, float maxB)
        {
            return minB <= maxA + Tolerance && maxB >= minA - Tolerance;
        }

        private static bool Same(float a, float b)
        {
            return Mathf.Abs(a - b) < Tolerance;
        }

        private void AddBox(string boxName, Bounds bounds)
        {
            var holder = new GameObject(boxName);
            holder.transform.SetParent(transform, false);
            holder.transform.position = bounds.center;
            holder.AddComponent<BoxCollider>().size = bounds.size;
        }
    }
}
