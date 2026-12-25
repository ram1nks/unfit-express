// Written with Claude; edited by Ramin: pedestrian walking, fleeing, being hit and shouting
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

        [Tooltip("Shouts with the woman's voice.")]
        [SerializeField] private bool female;

        [Header("Road crossing")]
        [SerializeField] private bool crossesRoad;
        [SerializeField] private float waitForVanSeconds = 1.5f;
        [SerializeField] private float waitForVanMinDistance = 12f;

        private Animator animator;
        private CapsuleCollider hitbox;
        private VanController van;
        private State state;
        private Vector3 target;
        private float pauseUntil;
        private float nextShoutTime;
        private bool crossing;
        private bool hurrying;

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
            if (crossesRoad)
            {
                TickCrossing();
                return;
            }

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

        /// <summary>Walks from one kerb to the other. Once on the road there is no turning back, only running.</summary>
        private void TickCrossing()
        {
            if (!crossing)
            {
                if (Time.time < pauseUntil || IsVanComing())
                {
                    SetAnimation(false, false);
                    return;
                }

                crossing = true;
            }

            if (!hurrying && van != null && van.IsDriven && Mathf.Abs(van.ForwardSpeed) > 2f && HorizontalDistance(van.transform.position) < fleeRadius)
            {
                Hurry();
            }

            bool arrived = MoveTowards(target, hurrying ? runSpeed : walkSpeed);

            // Up on the kerb at both ends, down on the tarmac in between.
            float fromKerb = Mathf.Min(HorizontalDistance(pointA), HorizontalDistance(pointB));
            Vector3 position = transform.position;
            position.y = Mathf.Lerp(pointA.y, 0f, (fromKerb - 0.4f) / 0.4f);
            transform.position = position;

            if (arrived)
            {
                crossing = false;
                hurrying = false;
                target = target == pointB ? pointA : pointB;
                pauseUntil = Time.time + pauseSeconds;
                SetAnimation(false, false);
                return;
            }

            SetAnimation(!hurrying, hurrying);
        }

        /// <summary>True while the van is too close, for its speed, to step out in front of.</summary>
        private bool IsVanComing()
        {
            if (van == null || !van.IsDriven || Mathf.Abs(van.ForwardSpeed) < 3f)
            {
                return false;
            }

            Vector3 toMe = transform.position - van.transform.position;
            bool approaching = Vector3.Dot(van.transform.forward * van.ForwardSpeed, toMe) > 0f;
            float tooClose = Mathf.Max(waitForVanMinDistance, Mathf.Abs(van.ForwardSpeed) * waitForVanSeconds);
            return approaching && HorizontalDistance(van.transform.position) < tooClose;
        }

        private void Hurry()
        {
            hurrying = true;
            Shout();
        }

        private SoundId ShoutSound => female ? SoundId.PedestrianShoutFemale : SoundId.PedestrianShout;

        private void Shout()
        {
            if (Time.time >= nextShoutTime && AudioManager.Instance != null)
            {
                nextShoutTime = Time.time + 4f;
                AudioManager.Instance.PlayAt(ShoutSound, transform.position);
            }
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
            if (state != State.Patrol || HorizontalDistance(position) >= honkRadius)
            {
                return;
            }

            // Someone still on the kerb just stays there; running would take them into the road.
            if (!crossesRoad)
            {
                StartFlee();
            }
            else if (crossing)
            {
                Hurry();
            }
        }

        private void StartFlee()
        {
            Vector3 threat = van != null ? van.transform.position : transform.position;
            bool awayIsB = Vector3.Distance(pointB, threat) > Vector3.Distance(pointA, threat);
            target = awayIsB ? pointB : pointA;
            state = State.Flee;
            Shout();
        }

        private IEnumerator HitRoutine()
        {
            state = State.Hit;
            hitbox.enabled = false;
            model.SetActive(false);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAt(ShoutSound, transform.position);
            }

            if (GameSession.Instance != null)
            {
                GameSession.Instance.ReportInfraction(Infraction.PedestrianHit);
            }

            yield return new WaitForSeconds(respawnSeconds);

            transform.position = pointA;
            target = pointB;
            crossing = false;
            hurrying = false;
            pauseUntil = Time.time + pauseSeconds;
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
