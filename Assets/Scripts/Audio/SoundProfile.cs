// Written with Claude; edited by Ramin: channel, loop and volume settings per sound
using System.Collections.Generic;

namespace UnfitExpress.Audio
{
    public readonly struct SoundProfile
    {
        public MixerChannel Channel { get; }
        public bool Is3D { get; }
        public bool Loop { get; }
        public float BaseVolume { get; }
        public float PitchJitter { get; }
        public float VolumeJitter { get; }

        public SoundProfile(MixerChannel channel, bool is3D, bool loop = false, float baseVolume = 1f, float pitchJitter = 0f, float volumeJitter = 0f)
        {
            Channel = channel;
            Is3D = is3D;
            Loop = loop;
            BaseVolume = baseVolume;
            PitchJitter = pitchJitter;
            VolumeJitter = volumeJitter;
        }
    }

    public static class SoundProfiles
    {
        private static readonly Dictionary<SoundId, SoundProfile> Table = new Dictionary<SoundId, SoundProfile>
        {
            { SoundId.CityAmbience, new SoundProfile(MixerChannel.Ambience, false, loop: true, baseVolume: 0.6f) },
            { SoundId.WarehouseAmbience, new SoundProfile(MixerChannel.Ambience, false, loop: true, baseVolume: 0.6f) },
            { SoundId.BackgroundMusic, new SoundProfile(MixerChannel.Music, false, loop: true, baseVolume: 0.5f) },
            { SoundId.DeliverySuccessChime, new SoundProfile(MixerChannel.SFX, false) },
            { SoundId.FineOrDamageAlert, new SoundProfile(MixerChannel.SFX, false) },
            { SoundId.UIClick, new SoundProfile(MixerChannel.SFX, false) },
            { SoundId.VanEngineLoop, new SoundProfile(MixerChannel.SFX, true, loop: true, baseVolume: 1f) },
            { SoundId.VehicleHorn, new SoundProfile(MixerChannel.SFX, true) },
            { SoundId.TireScreech, new SoundProfile(MixerChannel.SFX, true, loop: true, baseVolume: 0.7f) },
            { SoundId.VehicleCrash, new SoundProfile(MixerChannel.SFX, true, pitchJitter: 0.08f) },
            { SoundId.VanDoor, new SoundProfile(MixerChannel.SFX, true) },
            { SoundId.BoxPickup, new SoundProfile(MixerChannel.SFX, true, pitchJitter: 0.1f, volumeJitter: 0.1f) },
            { SoundId.BoxDrop, new SoundProfile(MixerChannel.SFX, true, pitchJitter: 0.1f, volumeJitter: 0.1f) },
            { SoundId.CardboardScrape, new SoundProfile(MixerChannel.SFX, true) },
            { SoundId.Footstep, new SoundProfile(MixerChannel.SFX, true, baseVolume: 0.6f, pitchJitter: 0.12f, volumeJitter: 0.15f) },
            { SoundId.PoliceSiren, new SoundProfile(MixerChannel.SFX, true, loop: true) },
            { SoundId.PedestrianShout, new SoundProfile(MixerChannel.SFX, true, pitchJitter: 0.1f) },
            { SoundId.PedestrianShoutFemale, new SoundProfile(MixerChannel.SFX, true, pitchJitter: 0.1f) }
        };

        public static SoundProfile Get(SoundId id)
        {
            return Table[id];
        }
    }
}
