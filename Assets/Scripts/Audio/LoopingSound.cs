// Written with Claude; edited by Ramin: looping sounds with pitch and volume control
using UnityEngine;

namespace UnfitExpress.Audio
{
    public sealed class LoopingSound
    {
        private readonly AudioSource source;
        private readonly float baseVolume;

        public bool IsValid => source != null;

        public LoopingSound(AudioSource source, float baseVolume)
        {
            this.source = source;
            this.baseVolume = baseVolume;
        }

        public void SetPlaying(bool playing)
        {
            if (!IsValid || source.isPlaying == playing)
            {
                return;
            }

            if (playing)
            {
                source.Play();
            }
            else
            {
                source.Stop();
            }
        }

        public void SetPitch(float pitch)
        {
            if (IsValid)
            {
                source.pitch = pitch;
            }
        }

        public void SetVolumeScale(float scale)
        {
            if (IsValid)
            {
                source.volume = baseVolume * scale;
            }
        }
    }
}
