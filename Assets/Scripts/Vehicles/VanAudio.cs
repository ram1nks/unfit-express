// Written with Claude; edited by Ramin: engine, horn, tyre and crash sounds
using System;
using UnfitExpress.Audio;
using UnfitExpress.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnfitExpress.Vehicles
{
    [RequireComponent(typeof(VanController))]
    public sealed class VanAudio : MonoBehaviour
    {
        [SerializeField] private float idlePitch = 0.8f;
        [SerializeField] private float maxPitch = 2f;
        [Tooltip("Sideways slide in m/s that makes the tyres squeal. Full lock at top speed slides about 2.6.")]
        [SerializeField] private float screechLateralSpeed = 1.8f;
        [SerializeField] private float screechSpeedThreshold = 4f;
        [Tooltip("Braking above this speed, in m/s, makes the tyres squeal.")]
        [SerializeField] private float screechBrakeSpeed = 7f;
        [SerializeField] private float crashImpulseThreshold = 4f;
        [SerializeField] private float crashCooldown = 0.4f;

        public static event Action<Vector3> Honked;

        private VanController van;
        private LoopingSound engine;
        private LoopingSound screech;
        private float lastCrashTime = float.NegativeInfinity;

        private void Awake()
        {
            van = GetComponent<VanController>();
        }

        private void Start()
        {
            AudioManager manager = AudioManager.Instance;
            if (manager == null)
            {
                return;
            }

            engine = manager.CreateLoop(SoundId.VanEngineLoop, transform);
            screech = manager.CreateLoop(SoundId.TireScreech, transform);
        }

        private void Update()
        {
            UpdateEngine();
            UpdateScreech();
            UpdateHorn();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (AudioManager.Instance == null || Time.time - lastCrashTime < crashCooldown)
            {
                return;
            }

            float impactSpeed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, collision.GetContact(0).normal));
            if (impactSpeed < crashImpulseThreshold)
            {
                return;
            }

            lastCrashTime = Time.time;
            AudioManager.Instance.PlayAt(SoundId.VehicleCrash, collision.GetContact(0).point);
        }

        public void PlayDoor()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAt(SoundId.VanDoor, transform.position);
            }
        }

        private void UpdateEngine()
        {
            if (engine == null)
            {
                return;
            }

            engine.SetPlaying(van.IsDriven);
            float speedRatio = Mathf.Clamp01(Mathf.Abs(van.ForwardSpeed) / van.MaxForwardSpeed);
            engine.SetPitch(Mathf.Lerp(idlePitch, maxPitch, speedRatio));
            engine.SetVolumeScale(Mathf.Lerp(0.7f, 1f, Mathf.Abs(van.Throttle)));
        }

        private void UpdateScreech()
        {
            if (screech == null)
            {
                return;
            }

            float speed = Mathf.Abs(van.ForwardSpeed);
            bool braking = speed > screechBrakeSpeed && Mathf.Abs(van.Throttle) > 0.1f
                && Mathf.Sign(van.Throttle) != Mathf.Sign(van.ForwardSpeed);
            bool sliding = van.IsDriven && van.IsGrounded && speed > screechSpeedThreshold
                && (Mathf.Abs(van.LateralSpeed) > screechLateralSpeed || van.Handbrake || braking);
            screech.SetVolumeScale(sliding ? 1f : 0f);
            screech.SetPlaying(sliding);
        }

        private void UpdateHorn()
        {
            if (!van.IsDriven || (GameSession.Instance != null && !GameSession.Instance.AcceptsInput))
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            bool pressed = (keyboard != null && keyboard.hKey.wasPressedThisFrame)
                || (mouse != null && mouse.leftButton.wasPressedThisFrame);

            if (!pressed)
            {
                return;
            }

            Honked?.Invoke(transform.position);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAt(SoundId.VehicleHorn, transform.position);
            }
        }
    }
}
