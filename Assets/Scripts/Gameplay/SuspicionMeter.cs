// Written with Claude; edited by Ramin: police suspicion that fades over time
using System;
using UnityEngine;

namespace UnfitExpress.Gameplay
{
    public sealed class SuspicionMeter : MonoBehaviour
    {
        [SerializeField] private int maxValue = 100;
        [SerializeField] private int policeAlertThreshold = 40;
        [SerializeField] private int alertClearThreshold = 30;
        [SerializeField] private float decayInterval = 3f;
        [SerializeField] private int[] starThresholds = { 15, 40, 70 };

        private float decayTimer;

        public int Value { get; private set; }
        public bool PoliceAlert { get; private set; }
        public int MaxValue => maxValue;
        public int PoliceAlertThreshold => policeAlertThreshold;
        public int StarCount => starThresholds.Length;

        public int Stars
        {
            get
            {
                int stars = 0;
                for (int i = 0; i < starThresholds.Length; i++)
                {
                    if (Value >= starThresholds[i])
                    {
                        stars = i + 1;
                    }
                }

                return stars;
            }
        }

        public event Action Changed;

        public void Add(int amount)
        {
            Value = Mathf.Clamp(Value + amount, 0, maxValue);
            decayTimer = decayInterval;
            Refresh();
        }

        /// <summary>The ticket is paid: the police lose interest at once.</summary>
        public void Clear()
        {
            Value = 0;
            PoliceAlert = false;
            Changed?.Invoke();
        }

        private void Update()
        {
            if (Value <= 0)
            {
                return;
            }

            decayTimer -= Time.deltaTime;
            if (decayTimer > 0f)
            {
                return;
            }

            decayTimer = decayInterval;
            Value--;
            Refresh();
        }

        private void Refresh()
        {
            if (!PoliceAlert && Value >= policeAlertThreshold)
            {
                PoliceAlert = true;
            }
            else if (PoliceAlert && Value < alertClearThreshold)
            {
                PoliceAlert = false;
            }

            Changed?.Invoke();
        }
    }
}
