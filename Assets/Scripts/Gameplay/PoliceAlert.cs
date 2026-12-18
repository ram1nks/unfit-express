using UnfitExpress.Audio;
using UnityEngine;

namespace UnfitExpress.Gameplay
{
    public sealed class PoliceAlert : MonoBehaviour
    {
        [SerializeField] private SuspicionMeter meter;

        private LoopingSound siren;

        private void Start()
        {
            if (AudioManager.Instance != null && Camera.main != null)
            {
                siren = AudioManager.Instance.CreateLoop(SoundId.PoliceSiren, Camera.main.transform);
            }

            meter.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (meter != null)
            {
                meter.Changed -= Refresh;
            }
        }

        private void Refresh()
        {
            if (siren != null)
            {
                siren.SetPlaying(meter.PoliceAlert);
            }
        }
    }
}
