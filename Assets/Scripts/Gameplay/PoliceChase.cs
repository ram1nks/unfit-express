// Written with Claude; edited by Ramin: police chase, officer and ticket
using System.Collections.Generic;
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.Gameplay
{
    /// <summary>
    /// Too much suspicion brings a police car. It follows the trail the van left, so it needs no path finding,
    /// is faster than the van, pulls it over and sends an officer to write the ticket while the run goes on.
    /// </summary>
    public sealed class PoliceChase : MonoBehaviour
    {
        private enum Phase
        {
            None,
            Chasing,
            Stopping,
            Walking,
            Writing,
            Returning,
            Leaving
        }

        private const float TrailSpacing = 1.5f;
        private const int TrailPoints = 200;
        private const float LeaveSeconds = 4f;

        [SerializeField] private SuspicionMeter meter;
        [SerializeField] private VanController van;
        [SerializeField] private GameObject policeCarPrefab;
        [SerializeField] private GameObject officerPrefab;
        [SerializeField] private RuntimeAnimatorController officerAnimator;
        [SerializeField] private int chaseAbove = 60;
        [SerializeField] private float policeSpeed = 19f;
        [SerializeField] private float spawnDistance = 35f;
        [SerializeField] private float catchDistance = 10f;
        [SerializeField] private float stopGap = 6.5f;
        [SerializeField] private float officerSpeed = 2.2f;
        [SerializeField] private float ticketSeconds = 15f;

        private readonly List<Vector3> trail = new List<Vector3>();
        private readonly List<Vector3> route = new List<Vector3>();
        private readonly List<Vector3> driven = new List<Vector3>();
        private Phase phase;
        private Transform car;
        private Transform officer;
        private Animator animator;
        private float timer;

        /// <summary>What the police are doing, ready to show. Null while nobody is after the van.</summary>
        public string Status
        {
            get
            {
                switch (phase)
                {
                    case Phase.Chasing:
                        return "Police behind you!";
                    case Phase.Stopping:
                    case Phase.Walking:
                        return "Pulled over!";
                    case Phase.Writing:
                        return $"Writing your ticket: {Mathf.CeilToInt(timer)} s";
                    case Phase.Returning:
                        return "Ticket done.";
                    default:
                        return null;
                }
            }
        }

        /// <summary>The siren sounds until the officer is standing beside the van.</summary>
        public bool SirenOn => phase == Phase.Chasing || phase == Phase.Stopping || phase == Phase.Walking;

        private Vector3 VanPosition => Flat(van.transform.position);
        private Vector3 CarSide => car.position - car.right * 1.9f;
        private Vector3 VanSide => Flat(van.transform.position - van.transform.right * 2f);

        private void Start()
        {
            trail.Add(VanPosition);
        }

        private void Update()
        {
            GameSession session = GameSession.Instance;
            if (session == null || session.IsEnded || Time.deltaTime <= 0f)
            {
                return;
            }

            RecordTrail();
            switch (phase)
            {
                case Phase.None:
                    if (meter.Value > chaseAbove)
                    {
                        StartChase();
                    }

                    break;
                case Phase.Chasing:
                    TickChasing(session);
                    break;
                case Phase.Stopping:
                    TickStopping();
                    break;
                case Phase.Walking:
                    if (WalkTo(VanSide))
                    {
                        StartWriting();
                    }

                    break;
                case Phase.Writing:
                    timer -= Time.deltaTime;
                    if (timer <= 0f)
                    {
                        phase = Phase.Returning;
                    }

                    break;
                case Phase.Returning:
                    if (WalkTo(CarSide))
                    {
                        Release();
                    }

                    break;
                case Phase.Leaving:
                    TickLeaving();
                    break;
            }
        }

        private void RecordTrail()
        {
            Vector3 position = VanPosition;
            if (Vector3.Distance(position, trail[trail.Count - 1]) < TrailSpacing)
            {
                return;
            }

            trail.Add(position);
            if (trail.Count > TrailPoints)
            {
                trail.RemoveAt(0);
            }

            if (phase == Phase.Chasing || phase == Phase.Stopping)
            {
                route.Add(position);
            }
        }

        private void StartChase()
        {
            // Back along the trail until the car is far enough to come in from out of sight.
            int index = trail.Count - 1;
            float length = Vector3.Distance(VanPosition, trail[index]);
            while (index > 0 && length < spawnDistance)
            {
                length += Vector3.Distance(trail[index], trail[index - 1]);
                index--;
            }

            route.Clear();
            driven.Clear();
            Vector3 start;
            if (length < stopGap * 2f)
            {
                start = Flat(van.transform.position - van.transform.forward * 20f);
            }
            else
            {
                start = trail[index];
                route.AddRange(trail.GetRange(index + 1, trail.Count - index - 1));
            }

            Vector3 ahead = (route.Count > 0 ? route[0] : VanPosition) - start;
            Quaternion facing = ahead.sqrMagnitude > 0.01f ? Quaternion.LookRotation(ahead) : van.transform.rotation;
            car = Instantiate(policeCarPrefab, start, facing).transform;
            driven.Add(start);
            phase = Phase.Chasing;
        }

        private void TickChasing(GameSession session)
        {
            float remaining = Drive();
            if (remaining <= catchDistance || Vector3.Distance(car.position, VanPosition) <= stopGap + 1.5f)
            {
                van.SetLocked(true);
                session.ReportInfraction(Infraction.PoliceTicket);
                timer = 6f;
                phase = Phase.Stopping;
            }
        }

        private void TickStopping()
        {
            float remaining = Drive();
            timer -= Time.deltaTime;
            bool arrived = remaining <= stopGap + 0.5f || Vector3.Distance(car.position, VanPosition) <= stopGap + 0.5f;
            if ((arrived && Mathf.Abs(van.ForwardSpeed) < 0.3f) || timer <= 0f)
            {
                officer = Instantiate(officerPrefab, CarSide, car.rotation).transform;
                animator = officer.GetComponentInChildren<Animator>();
                if (animator != null)
                {
                    animator.runtimeAnimatorController = officerAnimator;
                    animator.applyRootMotion = false;
                }

                phase = Phase.Walking;
            }
        }

        /// <summary>Moves the car along the route and returns how much road was left before this step.</summary>
        private float Drive()
        {
            Vector3 from = car.position;
            float remaining = 0f;
            foreach (Vector3 point in route)
            {
                remaining += Vector3.Distance(from, point);
                from = point;
            }

            remaining += Vector3.Distance(from, VanPosition);
            if (Vector3.Distance(car.position, VanPosition) <= stopGap)
            {
                return remaining;
            }

            float step = Mathf.Min(policeSpeed * Time.deltaTime, remaining - stopGap);
            Vector3 before = car.position;
            while (step > 0f)
            {
                Vector3 next = route.Count > 0 ? route[0] : VanPosition;
                float distance = Vector3.Distance(car.position, next);
                if (distance > step)
                {
                    car.position = Vector3.MoveTowards(car.position, next, step);
                    break;
                }

                car.position = next;
                step -= distance;
                if (route.Count == 0)
                {
                    break;
                }

                driven.Add(route[0]);
                route.RemoveAt(0);
            }

            Face(car, car.position - before, 12f);
            return remaining;
        }

        private bool WalkTo(Vector3 destination)
        {
            Vector3 offset = destination - officer.position;
            offset.y = 0f;
            bool arrived = offset.magnitude < 0.15f;
            if (!arrived)
            {
                officer.position = Vector3.MoveTowards(officer.position, destination, officerSpeed * Time.deltaTime);
                Face(officer, offset, 10f);
            }

            SetWalking(!arrived);
            return arrived;
        }

        private void StartWriting()
        {
            officer.rotation = Quaternion.LookRotation(Flat(VanPosition - officer.position));
            if (animator != null)
            {
                animator.SetTrigger("Greeting");
            }

            timer = ticketSeconds;
            phase = Phase.Writing;
        }

        private void Release()
        {
            Destroy(officer.gameObject);
            officer = null;
            van.SetLocked(false);
            meter.Clear();
            timer = LeaveSeconds;
            phase = Phase.Leaving;
        }

        /// <summary>The car goes back the way it came and disappears.</summary>
        private void TickLeaving()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f || driven.Count == 0)
            {
                Destroy(car.gameObject);
                car = null;
                phase = Phase.None;
                return;
            }

            Vector3 next = driven[driven.Count - 1];
            Vector3 before = car.position;
            car.position = Vector3.MoveTowards(car.position, next, policeSpeed * 0.6f * Time.deltaTime);
            Face(car, car.position - before, 6f);
            if (Vector3.Distance(car.position, next) < 0.1f)
            {
                driven.RemoveAt(driven.Count - 1);
            }
        }

        private void SetWalking(bool walking)
        {
            if (animator != null)
            {
                animator.SetBool("Walking", walking);
            }
        }

        private static void Face(Transform subject, Vector3 direction, float sharpness)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion look = Quaternion.LookRotation(direction);
                subject.rotation = Quaternion.Slerp(subject.rotation, look, 1f - Mathf.Exp(-sharpness * Time.deltaTime));
            }
        }

        private static Vector3 Flat(Vector3 point)
        {
            point.y = 0f;
            return point;
        }
    }
}
