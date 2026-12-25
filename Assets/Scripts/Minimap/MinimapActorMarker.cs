// Written with Claude; edited by Ramin: moving markers on the minimap
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.Minimap
{
    public sealed class MinimapActorMarker : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private VanController van;
        [SerializeField] private float height = 60f;

        private void LateUpdate()
        {
            Transform source = van.IsDriven ? van.transform : player;
            transform.SetPositionAndRotation(
                new Vector3(source.position.x, height, source.position.z),
                Quaternion.Euler(0f, source.eulerAngles.y, 0f));
        }
    }
}
