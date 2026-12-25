// Written with Claude; edited by Ramin: run timer, money, fines and end of run
// Edited with Claude and Ramin: added customer penalties to the score
using System;
using System.Collections.Generic;
using UnfitExpress.Audio;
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

        [Header("Progression")]
        [Tooltip("The scene that follows once every parcel is delivered. Empty on the last level.")]
        [SerializeField] private string nextScene = string.Empty;
        [Tooltip("Starts with the money kept from the level before.")]
        [SerializeField] private bool carriesMoney;

        private readonly List<CargoItem> delivered = new List<CargoItem>();
        private readonly List<Infraction> infractions = new List<Infraction>();
        private readonly List<CustomerPenalty> customerPenalties = new List<CustomerPenalty>();
        private int totalDeliveries;
        private float nextFineSoundTime;

        /// <summary>Fines that land together make one sound.</summary>
        private const float FineSoundCooldown = 0.6f;

        public static GameSession Instance { get; private set; }

        public string NextScene => nextScene;
        public bool CarriesMoney => carriesMoney;
        public int CarriedMoney { get; private set; }
        public float TimeRemaining { get; private set; }
        public int Fines { get; private set; }
        public int CustomerPenaltyTotal { get; private set; }
        public IReadOnlyList<CustomerPenalty> CustomerPenalties => customerPenalties;
        public bool IsEnded { get; private set; }
        public int DeliveredCount => delivered.Count;
        public int TotalDeliveries => totalDeliveries;
        public float RunDuration => runDuration;
        public bool IsPaused { get; private set; }
        public bool IsTalking { get; private set; }
        public bool AcceptsInput => !IsEnded && !IsPaused && !IsTalking;

        /// <summary>The frame a conversation ended, so the Esc that ended it does not also pause the game.</summary>
        public int ConversationEndedFrame { get; private set; } = -1;

        public IReadOnlyList<CargoItem> DeliveredItems => delivered;
        public IReadOnlyList<Infraction> Infractions => infractions;

        /// <summary>Delivered payouts minus their damage minus fines. The time bonus is only known at the end.</summary>
        public int NetSoFar
        {
            get
            {
                int net = CarriedMoney - Fines - CustomerPenaltyTotal;
                foreach (CargoItem item in delivered)
                {
                    net += item.Payout - DamageCost(item);
                }

                return net;
            }
        }

        public SuspicionMeter Suspicion => suspicion;

        public event Action Changed;
        public event Action<Infraction> InfractionReported;
        public event Action<RunSummary> RunEnded;

        private void Awake()
        {
            Instance = this;
            CarriedMoney = carriesMoney ? Wallet.Balance : 0;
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

        public static int DamageCost(CargoItem item)
        {
            return Mathf.RoundToInt(item.Payout * (1f - item.HealthFraction));
        }

        public void SetPaused(bool paused)
        {
            if (IsEnded || IsPaused == paused)
            {
                return;
            }

            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
        }

        /// <summary>Holds the clock and the world while the player talks to a resident.</summary>
        public void BeginConversation()
        {
            IsTalking = true;
            Time.timeScale = 0f;
        }

        public void EndConversation()
        {
            IsTalking = false;
            ConversationEndedFrame = Time.frameCount;
            Time.timeScale = 1f;
            EndIfAllDelivered();
        }

        public void ReportInfraction(Infraction infraction)
        {
            if (IsEnded)
            {
                return;
            }

            Fines += infraction.Fine;
            infractions.Add(infraction);
            suspicion.Add(infraction.Suspicion);
            if (infraction.Fine > 0)
            {
                PlayFineSound();
            }

            InfractionReported?.Invoke(infraction);
            Changed?.Invoke();
        }

        /// <summary>Money a resident takes off the pay. It does not raise police suspicion.</summary>
        public void RegisterCustomerPenalty(string label, int amount)
        {
            if (IsEnded || amount <= 0)
            {
                return;
            }

            CustomerPenaltyTotal += amount;
            customerPenalties.Add(new CustomerPenalty(label, amount));
            PlayFineSound();
            Changed?.Invoke();
        }

        private void PlayFineSound()
        {
            // Unscaled: the world is stopped during a conversation.
            if (Time.unscaledTime < nextFineSoundTime || AudioManager.Instance == null)
            {
                return;
            }

            nextFineSoundTime = Time.unscaledTime + FineSoundCooldown;
            AudioManager.Instance.Play2D(SoundId.FineOrDamageAlert);
        }

        public void RegisterDelivery(CargoItem item)
        {
            if (IsEnded || delivered.Contains(item))
            {
                return;
            }

            delivered.Add(item);
            Changed?.Invoke();
            EndIfAllDelivered();
        }

        /// <summary>The last customer gets to say thank you before the receipt comes out.</summary>
        private void EndIfAllDelivered()
        {
            if (!IsTalking && totalDeliveries > 0 && delivered.Count >= totalDeliveries)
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
                damage += DamageCost(item);
            }

            bool allDelivered = totalDeliveries > 0 && delivered.Count >= totalDeliveries;
            int timeBonus = allDelivered ? Mathf.FloorToInt(TimeRemaining) * timeBonusPerSecond : 0;
            return new RunSummary(delivered.Count, totalDeliveries, basePayout, timeBonus, damage, Fines, CustomerPenaltyTotal, CarriedMoney);
        }
    }
}
