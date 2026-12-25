// Written with Claude; edited by Ramin: police siren state
using UnfitExpress.Audio;
using UnityEngine;

namespace UnfitExpress.Gameplay
{
    public sealed class PoliceAlert : MonoBehaviour
    {
        private LoopingSound siren;
        private PoliceChase chase;

        private void Start()
        {
            if (AudioManager.Instance != null && Camera.main != null)
            {
                siren = AudioManager.Instance.CreateLoop(SoundId.PoliceSiren, Camera.main.transform);
            }

            chase = FindFirstObjectByType<PoliceChase>();
        }

        private void Update()
        {
            if (siren == null)
            {
                return;
            }

            GameSession session = GameSession.Instance;
            siren.SetPlaying(chase != null && chase.SirenOn && session != null && !session.IsEnded && !session.IsPaused);
        }
    }
}
