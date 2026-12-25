// Written with Claude; edited by Ramin: speed bump trigger
using UnfitExpress.Cargo;
using UnityEngine;

namespace UnfitExpress.World
{
    /// <summary>A bump in the road. Crossing it faster than the safe speed damages the cargo.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class SpeedBump : MonoBehaviour
    {
        [SerializeField] private float safeSpeedKmh = 30f;

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.rigidbody == null || !collision.rigidbody.TryGetComponent(out VanCargo cargo))
            {
                return;
            }

            // The speed the van arrived with, before the bump slowed or lifted it.
            Vector3 arrival = collision.relativeVelocity;
            arrival.y = 0f;
            cargo.CrossBump(arrival.magnitude, safeSpeedKmh / 3.6f);
        }
    }
}
