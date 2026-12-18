using System;
using System.Collections.Generic;
using UnfitExpress.Cargo;
using UnfitExpress.Vehicles;
using UnityEngine;

namespace UnfitExpress.Gameplay
{
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] private float runDuration = 180f;
        [SerializeField] private int timeBonusPerSecond = 2;
        [SerializeField] private SuspicionMeter suspicion;

        private readonly List<CargoItem> delivered = new List<CargoItem>();
        private int totalDeliveries;

        public static GameSession Instance { get; private set; }

        public float TimeRemaining { get; private set; }
        public int Fines { get; private set; }
        public bool IsEnded { get; private set; }
        public int DeliveredCount => delivered.Count;
        public int TotalDeliveries => totalDeliveries;
        public SuspicionMeter Suspicion => suspicion;

        public event Action Changed;
        public event Action<Infraction> InfractionReported;
        public event Action<RunSummary> RunEnded;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
            TimeRemaining = runDuration;
            CursorLock.Reset();
        }

        private void Start()
        {
            totalDeliveries = CargoItem.All.Count;
            Changed?.Invoke();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (IsEnded)
            {
                return;
            }

            CursorLock.EnsureLocked();
            TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
            if (TimeRemaining <= 0f)
            {
                End();
            }
        }

        public void ReportInfraction(Infraction infraction)
        {
            if (IsEnded)
            {
                return;
            }

            Fines += infraction.Fine;
            suspicion.Add(infraction.Suspicion);
            InfractionReported?.Invoke(infraction);
            Changed?.Invoke();
        }

        public void RegisterDelivery(CargoItem item)
        {
            if (IsEnded || delivered.Contains(item))
            {
                return;
            }

            delivered.Add(item);
            Changed?.Invoke();
            if (delivered.Count >= totalDeliveries)
            {
                End();
            }
        }

        private void End()
        {
            if (IsEnded)
            {
                return;
            }

            IsEnded = true;
            RunSummary summary = BuildSummary();
            VanController van = FindFirstObjectByType<VanController>();
            if (van != null)
            {
                van.SetDriven(false);
            }

            Time.timeScale = 0f;
            RunEnded?.Invoke(summary);
        }

        private RunSummary BuildSummary()
        {
            int basePayout = 0;
            int damage = 0;
            foreach (CargoItem item in delivered)
            {
                basePayout += item.Payout;
                damage += Mathf.RoundToInt(item.Payout * (1f - item.HealthFraction));
            }

            bool allDelivered = totalDeliveries > 0 && delivered.Count >= totalDeliveries;
            int timeBonus = allDelivered ? Mathf.FloorToInt(TimeRemaining) * timeBonusPerSecond : 0;
            return new RunSummary(delivered.Count, totalDeliveries, basePayout, timeBonus, damage, Fines);
        }
    }
}
