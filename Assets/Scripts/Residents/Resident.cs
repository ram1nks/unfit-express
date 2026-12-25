// Written with Claude; edited by Ahmet: resident with memory of the conversation
using System.Collections.Generic;
using UnfitExpress.Cargo;
using UnfitExpress.World;
using UnityEngine;

namespace UnfitExpress.Residents
{
    /// <summary>A person at a delivery stop. Remembers the conversation until the run is restarted.</summary>
    public sealed class Resident : MonoBehaviour
    {
        private static readonly int GreetingHash = Animator.StringToHash("Greeting");

        [SerializeField] private ResidentProfile profile;
        [SerializeField] private DeliveryZone zone;

        private Animator animator;

        public ResidentProfile Profile => profile;
        public DeliveryZone Zone => zone;
        public List<ChatMessage> History { get; } = new List<ChatMessage>();

        /// <summary>What the player sees of the conversation, without the game's own notes to the model.</summary>
        public List<SpokenLine> Lines { get; } = new List<SpokenLine>();

        public CargoItem Parcel
        {
            get
            {
                foreach (CargoItem item in CargoItem.All)
                {
                    if (item.Destination == zone)
                    {
                        return item;
                    }
                }

                return null;
            }
        }

        private void Awake()
        {
            // The world stands still during a conversation, but the person in it should not.
            animator = GetComponentInChildren<Animator>();
            animator.applyRootMotion = false;
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        }

        public void Wave()
        {
            animator.SetTrigger(GreetingHash);
        }
    }
}
