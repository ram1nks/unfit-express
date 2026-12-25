// Written with Claude; edited by Ramin: one place that plays every sound through the mixer
using System;
using System.Collections.Generic;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.Audio;

namespace UnfitExpress.Audio
{
    public sealed class AudioManager : MonoBehaviour
    {
        private const int OneShotPoolSize = 16;
        private const float SpatialMaxDistance = 40f;

        [Serializable]
        private struct ClipEntry
        {
            public SoundId id;
            public AudioClip clip;
        }

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup ambienceGroup;
        [SerializeField] private List<ClipEntry> clips = new List<ClipEntry>();
        [SerializeField] private bool playMusicOnStart = true;

        private readonly Dictionary<SoundId, AudioClip> clipLookup = new Dictionary<SoundId, AudioClip>();
        private readonly HashSet<SoundId> reportedMissing = new HashSet<SoundId>();
        private readonly List<AudioSource> oneShotPool = new List<AudioSource>();
        private AudioSource musicSource;
        private AudioSource ambienceSource;
        private int nextPooled;

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildLookup();
            BuildSources();
        }

        private void Start()
        {
            ApplyVolumes();
            if (playMusicOnStart)
            {
                PlayMusic(SoundId.BackgroundMusic);
            }

            SetAmbience(SoundId.CityAmbience);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Reset()
        {
            EnsureAllEntries();
        }

        private void OnValidate()
        {
            EnsureAllEntries();
        }

        /// <summary>Sends the saved volume settings to the mixer groups.</summary>
        public void ApplyVolumes()
        {
            mixer.SetFloat("MusicVolume", GameSettings.ToDecibels(GameSettings.Music));
            mixer.SetFloat("SfxVolume", GameSettings.ToDecibels(GameSettings.Sfx));
            mixer.SetFloat("AmbienceVolume", GameSettings.ToDecibels(GameSettings.Ambience));
        }

        public void Play2D(SoundId id)
        {
            if (!TryGetClip(id, out AudioClip clip))
            {
                return;
            }

            SoundProfile profile = SoundProfiles.Get(id);
            AudioSource source = NextPooledSource();
            ConfigureSource(source, profile, clip);
            source.spatialBlend = 0f;
            source.transform.position = Vector3.zero;
            source.Play();
        }

        public void PlayAt(SoundId id, Vector3 position)
        {
            if (!TryGetClip(id, out AudioClip clip))
            {
                return;
            }

            SoundProfile profile = SoundProfiles.Get(id);
            AudioSource source = NextPooledSource();
            ConfigureSource(source, profile, clip);
            source.spatialBlend = profile.Is3D ? 1f : 0f;
            source.transform.position = position;
            source.Play();
        }

        public LoopingSound CreateLoop(SoundId id, Transform parent)
        {
            if (!TryGetClip(id, out AudioClip clip))
            {
                return new LoopingSound(null, 0f);
            }

            SoundProfile profile = SoundProfiles.Get(id);
            var holder = new GameObject($"Loop_{id}");
            holder.transform.SetParent(parent, false);
            AudioSource source = holder.AddComponent<AudioSource>();
            ConfigureSource(source, profile, clip);
            source.loop = true;
            source.spatialBlend = profile.Is3D ? 1f : 0f;
            return new LoopingSound(source, profile.BaseVolume);
        }

        public void PlayMusic(SoundId id)
        {
            PlayOnDedicatedSource(musicSource, id);
        }

        public void SetAmbience(SoundId id)
        {
            PlayOnDedicatedSource(ambienceSource, id);
        }

        private void PlayOnDedicatedSource(AudioSource source, SoundId id)
        {
            if (!TryGetClip(id, out AudioClip clip))
            {
                return;
            }

            if (source.clip == clip && source.isPlaying)
            {
                return;
            }

            SoundProfile profile = SoundProfiles.Get(id);
            ConfigureSource(source, profile, clip);
            source.loop = true;
            source.spatialBlend = 0f;
            source.Play();
        }

        private void ConfigureSource(AudioSource source, SoundProfile profile, AudioClip clip)
        {
            source.clip = clip;
            source.outputAudioMixerGroup = GroupFor(profile.Channel);
            source.loop = profile.Loop;
            source.playOnAwake = false;
            source.volume = Mathf.Clamp01(profile.BaseVolume + UnityEngine.Random.Range(-profile.VolumeJitter, profile.VolumeJitter));
            source.pitch = 1f + UnityEngine.Random.Range(-profile.PitchJitter, profile.PitchJitter);
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 2f;
            source.maxDistance = SpatialMaxDistance;
            source.dopplerLevel = 0f;
        }

        private AudioMixerGroup GroupFor(MixerChannel channel)
        {
            switch (channel)
            {
                case MixerChannel.Music:
                    return musicGroup;
                case MixerChannel.Ambience:
                    return ambienceGroup;
                default:
                    return sfxGroup;
            }
        }

        private bool TryGetClip(SoundId id, out AudioClip clip)
        {
            if (clipLookup.TryGetValue(id, out clip) && clip != null)
            {
                return true;
            }

            if (reportedMissing.Add(id))
            {
                Debug.LogWarning($"AudioManager: no AudioClip assigned for {id}.", this);
            }

            clip = null;
            return false;
        }

        private AudioSource NextPooledSource()
        {
            AudioSource source = oneShotPool[nextPooled];
            nextPooled = (nextPooled + 1) % oneShotPool.Count;
            return source;
        }

        private void BuildLookup()
        {
            clipLookup.Clear();
            foreach (ClipEntry entry in clips)
            {
                clipLookup[entry.id] = entry.clip;
            }
        }

        private void BuildSources()
        {
            for (int i = 0; i < OneShotPoolSize; i++)
            {
                oneShotPool.Add(CreateChildSource($"OneShot_{i}"));
            }

            musicSource = CreateChildSource("Music");
            ambienceSource = CreateChildSource("Ambience");
        }

        private AudioSource CreateChildSource(string sourceName)
        {
            var holder = new GameObject(sourceName);
            holder.transform.SetParent(transform, false);
            return holder.AddComponent<AudioSource>();
        }

        private void EnsureAllEntries()
        {
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                if (!clips.Exists(entry => entry.id == id))
                {
                    clips.Add(new ClipEntry { id = id });
                }
            }
        }
    }
}
