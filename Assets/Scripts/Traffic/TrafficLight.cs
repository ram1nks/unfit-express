// Written with Claude; edited by Ramin: traffic light cycle
using UnityEngine;

namespace UnfitExpress.Traffic
{
    public sealed class TrafficLight : MonoBehaviour
    {
        [SerializeField] private float greenSeconds = 9f;
        [SerializeField] private float yellowSeconds = 2.5f;
        [SerializeField] private float redSeconds = 9f;
        [SerializeField] private float phaseOffset;
        [SerializeField] private Renderer[] redLamps;
        [SerializeField] private Renderer[] yellowLamps;
        [SerializeField] private Renderer[] greenLamps;
        [SerializeField] private Material redOn;
        [SerializeField] private Material redOff;
        [SerializeField] private Material yellowOn;
        [SerializeField] private Material yellowOff;
        [SerializeField] private Material greenOn;
        [SerializeField] private Material greenOff;

        private bool initialized;

        public SignalState State { get; private set; }
        public bool MainIsRed => State == SignalState.Red;
        public bool CrossIsRed => State != SignalState.Red;

        private void Update()
        {
            SignalState next = Evaluate(Time.time + phaseOffset);
            if (initialized && next == State)
            {
                return;
            }

            initialized = true;
            State = next;
            ApplyLamps();
        }

        private SignalState Evaluate(float time)
        {
            float cycle = greenSeconds + yellowSeconds + redSeconds;
            float t = time % cycle;
            if (t < greenSeconds)
            {
                return SignalState.Green;
            }

            return t < greenSeconds + yellowSeconds ? SignalState.Yellow : SignalState.Red;
        }

        private void ApplyLamps()
        {
            SetLamps(redLamps, State == SignalState.Red ? redOn : redOff);
            SetLamps(yellowLamps, State == SignalState.Yellow ? yellowOn : yellowOff);
            SetLamps(greenLamps, State == SignalState.Green ? greenOn : greenOff);
        }

        private static void SetLamps(Renderer[] lamps, Material material)
        {
            foreach (Renderer lamp in lamps)
            {
                lamp.sharedMaterial = material;
            }
        }
    }
}
