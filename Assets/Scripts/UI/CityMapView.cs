// Written with Claude; edited by Ahmet: minimap and manifest map
using System;
using System.Collections.Generic;
using UnfitExpress.Cargo;
using UnfitExpress.World;
using UnityEngine;
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>The flat map, used by the minimap (follows the mover) and by the manifest (whole city).</summary>
    public sealed class CityMapView : MonoBehaviour
    {
        [Serializable]
        private struct Pin
        {
            public DeliveryZone zone;
            public RectTransform root;
            public Image disc;
        }

        private const float RouteInterval = 0.25f;

        [SerializeField] private RoadMap map;
        [SerializeField] private DeliveryRoute route;
        [SerializeField] private RawImage image;
        [SerializeField] private RouteLine line;
        [SerializeField] private RectTransform arrow;
        [SerializeField] private Pin[] pins;
        [SerializeField] private bool followMover = true;
        [SerializeField] private float metresAcross = 110f;
        [SerializeField] private float edgeMargin = 20f;

        private readonly List<Vector2> path = new List<Vector2>();
        private readonly List<Vector2> localPath = new List<Vector2>();
        private float nextRouteTime;
        private CargoItem routedItem;
        private Vector2 viewCenter;
        private float pixelsPerMetre;

        private void OnEnable()
        {
            nextRouteTime = 0f;
        }

        private void LateUpdate()
        {
            Rect rect = image.rectTransform.rect;
            Transform mover = route.Mover;
            Vector2 position = Flat(mover.position);
            pixelsPerMetre = rect.width / metresAcross;
            viewCenter = followMover ? position : map.Center;

            Vector2 span = new Vector2(metresAcross, rect.height / pixelsPerMetre) / map.Size;
            Vector2 middle = (viewCenter - map.Center) / map.Size + Vector2.one * 0.5f;
            image.uvRect = new Rect(middle - span * 0.5f, span);

            foreach (Pin pin in pins)
            {
                pin.root.anchoredPosition = ToEdge(ToLocal(Flat(pin.zone.DropPoint)), rect);
                pin.disc.color = pin.zone.Completed ? UiTheme.MapPinDone : UiTheme.Orange;
            }

            arrow.anchoredPosition = ToLocal(position);
            arrow.localRotation = Quaternion.Euler(0f, 0f, -mover.eulerAngles.y);
            UpdateRoute(position);
        }

        private void UpdateRoute(Vector2 position)
        {
            CargoItem next = route.Next;
            if (next == null)
            {
                path.Clear();
            }
            else if (next != routedItem || Time.unscaledTime >= nextRouteTime)
            {
                nextRouteTime = Time.unscaledTime + RouteInterval;
                map.FindPath(position, Flat(next.Destination.DropPoint), path);
            }

            routedItem = next;
            localPath.Clear();
            for (int i = 0; i < path.Count; i++)
            {
                localPath.Add(ToLocal(i == 0 ? position : path[i]));
            }

            line.SetPoints(localPath);
        }

        private Vector2 ToLocal(Vector2 world)
        {
            return (world - viewCenter) * pixelsPerMetre;
        }

        private Vector2 ToEdge(Vector2 local, Rect rect)
        {
            float x = rect.width * 0.5f - edgeMargin;
            float y = rect.height * 0.5f - edgeMargin;
            return new Vector2(Mathf.Clamp(local.x, -x, x), Mathf.Clamp(local.y, -y, y));
        }

        private static Vector2 Flat(Vector3 world)
        {
            return new Vector2(world.x, world.z);
        }
    }
}
