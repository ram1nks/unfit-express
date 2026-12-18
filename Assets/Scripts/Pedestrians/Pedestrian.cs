using System.Collections;
using UnfitExpress.Audio;
using UnfitExpress.Gameplay;
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.Pedestrians
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class Pedestrian : MonoBehaviour
    {
        private static readonly int WalkingHash = Animator.StringToHash("Walking");
        private static readonly int RunningHash = Animator.StringToHash("Running");

        private enum State
        {
            Patrol,
            Flee,
            Hit
        }

        [SerializeField] private Vector3 pointA;
        [SerializeField] private Vector3 pointB;
        [SerializeField] private GameObject model;
        [SerializeField] private float walkSpeed = 1.4f;
        [SerializeField] private float runSpeed = 4.6f;
        [SerializeField] private float fleeRadius = 9f;
        [SerializeField] private float honkRadius = 22f;
        [SerializeField] private float pauseSeconds = 1f;
        [SerializeField] private float respawnSeconds = 2f;
        [SerializeField] private float hitMinVanSpeed = 1.5f;

        private Animator animator;
        private CapsuleCollider hitbox;
        private VanController van;
        private State state;
        private Vector3 target;
        private float pauseUntil;
        private float nextShoutTime;

        private void Awake()
        {
            animator = model.GetComponentInChildren<Animator>();
            animator.applyRootMotion = false;
            hitbox = GetComponent<CapsuleCollider>();
            hitbox.isTrigger = true;
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        private void Start()
        {
            van = FindFirstObjectByType<VanController>();
            transform.position = pointA;
            target = pointB;
        }

        private void OnEnable()
        {
            VanAudio.Honked += HandleHonk;
        }

        private void OnDisable()
        {
            VanAudio.Honked -= HandleHonk;
        }

        private void Update()
        {
            switch (state)
            {
                case State.Patrol:
                    TickPatrol();
                    break;
                case State.Flee:
                    TickFlee();
                    break;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (state == State.Hit || other.attachedRigidbody == null)
            {
                return;
            }

            VanController hitVan = other.attachedRigidbody.GetComponent<VanController>();
            if (hitVan != null && hitVan.IsDriven && Mathf.Abs(hitVan.ForwardSpeed) > hitMinVanSpeed)
            {
                StartCoroutine(HitRoutine());
            }
        }

        private void TickPatrol()
        {
            if (van != null && van.IsDriven && Mathf.Abs(van.ForwardSpeed) > 2f && HorizontalDistance(van.transform.position) < fleeRadius)
            {
                StartFlee();
                return;
            }

            if (Time.time < pauseUntil)
            {
                SetAnimation(false, false);
                return;
            }

            if (MoveTowards(target, walkSpeed))
            {
                target = target == pointB ? pointA : pointB;
                pauseUntil = Time.time + pauseSeconds;
            }

            SetAnimation(true, false);
        }

        private void TickFlee()
        {
            SetAnimation(false, true);
            if (MoveTowards(target, runSpeed))
            {
                state = State.Patrol;
                target = Vector3.Distance(transform.position, pointA) < Vector3.Distance(transform.position, pointB) ? pointB : pointA;
                pauseUntil = Time.time + pauseSeconds;
            }
        }

        private void HandleHonk(Vector3 position)
        {
            if (state == State.Patrol && HorizontalDistance(position) < honkRadius)
            {
                StartFlee();
            }
        }

        private void StartFlee()
        {
            Vector3 threat = van != null ? van.transform.position : transform.position;
            bool awayIsB = Vector3.Distance(pointB, threat) > Vector3.Distance(pointA, threat);
            target = awayIsB ? pointB : pointA;
            state = State.Flee;
            if (Time.time >= nextShoutTime && AudioManager.Instance != null)
            {
                nextShoutTime = Time.time + 4f;
                AudioManager.Instance.PlayAt(SoundId.PedestrianShout, transform.position);
            }
        }

        private IEnumerator HitRoutine()
        {
            state = State.Hit;
            hitbox.enabled = false;
            model.SetActive(false);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAt(SoundId.PedestrianShout, transform.position);
            }

            if (GameSession.Instance != null)
            {
                GameSession.Instance.ReportInfraction(Infraction.PedestrianHit);
            }

            yield return new WaitForSeconds(respawnSeconds);

            transform.position = pointA;
            target = pointB;
            model.SetActive(true);
            hitbox.enabled = true;
            state = State.Patrol;
        }

        private bool MoveTowards(Vector3 destination, float speed)
        {
            Vector3 offset = destination - transform.position;
            offset.y = 0f;
            if (offset.magnitude < 0.2f)
            {
                return true;
            }

            transform.position += offset.normalized * (speed * Time.deltaTime);
            Quaternion look = Quaternion.LookRotation(offset.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-10f * Time.deltaTime));
            return false;
        }

        private float HorizontalDistance(Vector3 point)
        {
            Vector3 offset = point - transform.position;
            offset.y = 0f;
            return offset.magnitude;
        }

        private void SetAnimation(bool walking, bool running)
        {
            animator.SetBool(WalkingHash, walking);
            animator.SetBool(RunningHash, running);
        }
    }
}
