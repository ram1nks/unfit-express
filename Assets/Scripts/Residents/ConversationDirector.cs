// Written with Claude; edited by Ahmet: conversation flow with the residents
// Edited with Claude by Ramin: chat rules, English only replies and hang-ups
// Edited with Claude and Ramin: added damage and profanity penalties, moods and offline fallback
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnfitExpress.Cargo;
using UnfitExpress.Gameplay;
using UnfitExpress.Player;
using UnfitExpress.Vehicles;
using UnfitExpress.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnfitExpress.Residents
{
    /// <summary>
    /// Starts a conversation after a delivery or when the player presses T beside a resident, passes what is
    /// said to the model and back, and charges what the customer is owed. The run stands still while someone is talking.
    /// </summary>
    public sealed class ConversationDirector : MonoBehaviour
    {
        private const string DamageLabel = "Damaged Cargo";
        private const string ProfanityLabel = "Profanity Fine";

        [SerializeField] private LocalAiSettings ai;
        [SerializeField] private PlayerController player;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private Resident[] residents;
        [SerializeField] private float talkRange = 3.5f;

        private readonly List<Renderer> hiddenRenderers = new List<Renderer>();
        private readonly List<string> charges = new List<string>();
        private CancellationTokenSource reply;
        private Coroutine hangUp;
        private int turkishMessages;

        /// <summary>A delivery whose damage has not been charged yet.</summary>
        private Resident unsettled;

        /// <summary>The resident being talked to, or null.</summary>
        public Resident Current { get; private set; }

        /// <summary>The resident close enough to talk to, or null.</summary>
        public Resident Nearby { get; private set; }

        public bool IsWaiting => reply != null;

        /// <summary>The resident has had enough and is about to end the conversation.</summary>
        public bool IsHangingUp => hangUp != null;
        public LocalAiProblem? Problem { get; private set; }
        public Mood? CurrentMood { get; private set; }

        /// <summary>What this conversation has cost, ready to show.</summary>
        public IReadOnlyList<string> Charges => charges;

        public string ModelName => ai.Model;

        public event Action Opened;
        public event Action Closed;
        public event Action Changed;

        private void OnEnable()
        {
            foreach (Resident resident in residents)
            {
                resident.Zone.DeliveryCompleted += HandleDelivery;
            }
        }

        private void OnDisable()
        {
            foreach (Resident resident in residents)
            {
                if (resident != null)
                {
                    resident.Zone.DeliveryCompleted -= HandleDelivery;
                }
            }

            StopReply();
        }

        private async void Start()
        {
            try
            {
                await LocalAiClient.WarmUpAsync(ai, destroyCancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
            catch (LocalAiException problem)
            {
                Debug.LogWarning($"The residents cannot talk yet ({problem.Problem}): {problem.Message}");
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (Current != null)
            {
                if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                {
                    Leave();
                }

                return;
            }

            Nearby = FindNearby();
            if (Nearby != null && keyboard != null && keyboard.tKey.wasPressedThisFrame && GameSession.Instance.AcceptsInput)
            {
                Talk(Nearby);
            }
        }

        public void Say(string typed)
        {
            string text = ReplyText.FromPlayer(typed);
            if (Current == null || IsWaiting || IsHangingUp || text.Length == 0)
            {
                return;
            }

            Current.Lines.Add(new SpokenLine(true, text));

            // The local filter charges at once, so walking away or a silent model changes nothing.
            if (ResidentRules.HasProfanity(text))
            {
                FineProfanity();
                HangUp(text, ResidentRules.ProfanityHangUp());
                return;
            }

            bool turkish = ResidentRules.IsTurkish(text);
            if (turkish && ++turkishMessages > 1)
            {
                HangUp(text, ResidentRules.TurkishHangUp());
                return;
            }

            CargoItem parcel = Current.Parcel;
            bool delivered = Current.Zone.Completed;
            ResidentReply fallback = ResidentRules.ChatFallback(delivered, ResidentPrompt.DamagePercent(parcel));
            _ = AnswerAsync(Current, text, fallback, !turkish);
        }

        /// <summary>A last word without asking the model, a moment to read it, and the conversation ends.</summary>
        private void HangUp(string said, ResidentReply answer)
        {
            Current.History.Add(ChatMessage.Courier(said));
            Current.History.Add(ChatMessage.Resident(answer.ToJson()));
            Current.Lines.Add(new SpokenLine(false, answer.Text));
            CurrentMood = answer.Mood;
            hangUp = StartCoroutine(LeaveAfterPause());
            Changed?.Invoke();
        }

        private IEnumerator LeaveAfterPause()
        {
            // Real time, because the run stands still while someone is talking.
            yield return new WaitForSecondsRealtime(ResidentRules.HangUpSeconds);
            hangUp = null;
            Leave();
        }

        public void Leave()
        {
            if (Current == null)
            {
                return;
            }

            StopReply();
            if (hangUp != null)
            {
                StopCoroutine(hangUp);
                hangUp = null;
            }

            SettleDamage(0);
            Current = null;
            Problem = null;
            foreach (Renderer hidden in hiddenRenderers)
            {
                hidden.enabled = true;
            }

            hiddenRenderers.Clear();
            followCamera.SetCloseUp(null);
            player.InputEnabled = true;
            Closed?.Invoke();
            GameSession.Instance.EndConversation();
        }

        private void HandleDelivery(DeliveryZone zone)
        {
            Resident resident = Array.Find(residents, candidate => candidate.Zone == zone);
            CargoItem parcel = resident.Parcel;
            ResidentReply fallback = ResidentRules.DeliveryFallback(resident.Profile, ResidentPrompt.DamagePercent(parcel));
            unsettled = resident;
            Open(resident);
            _ = AnswerAsync(resident, ResidentPrompt.Delivered(parcel), fallback, false);
        }

        private void Talk(Resident resident)
        {
            Open(resident);
            if (resident.Lines.Count == 0)
            {
                bool delivered = resident.Zone.Completed;
                _ = AnswerAsync(resident, ResidentPrompt.WalkedUp(delivered), ResidentRules.GreetingFallback(resident.Profile), false);
            }
        }

        private void Open(Resident resident)
        {
            Current = resident;
            Nearby = null;
            Problem = null;
            CurrentMood = null;
            turkishMessages = 0;
            charges.Clear();
            GameSession.Instance.BeginConversation();
            player.InputEnabled = false;
            foreach (Renderer visible in player.GetComponentsInChildren<Renderer>())
            {
                if (visible.enabled)
                {
                    visible.enabled = false;
                    hiddenRenderers.Add(visible);
                }
            }

            followCamera.SetCloseUp(resident.transform);
            resident.Wave();
            Opened?.Invoke();
        }

        /// <summary>Asks the model for the resident's next line. Without the AI the resident says the preset one.</summary>
        private async Task AnswerAsync(Resident resident, string message, ResidentReply fallback, bool finable)
        {
            using var source = new CancellationTokenSource();
            reply = source;
            Problem = null;
            var asked = ChatMessage.Courier(message);
            var line = new SpokenLine(false, string.Empty);
            resident.History.Add(asked);
            resident.Lines.Add(line);
            Changed?.Invoke();
            ResidentReply answer;
            try
            {
                answer = await LocalAiClient.ReplyAsync(ai, BuildMessages(resident), source.Token);
                source.Token.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException)
            {
                // The player walked away before the answer came.
                resident.History.Remove(asked);
                resident.Lines.Remove(line);
                return;
            }
            catch (Exception error)
            {
                LocalAiProblem problem = error is LocalAiException known ? known.Problem : LocalAiProblem.Failed;
                Debug.LogWarning($"{resident.Profile.ShortName} uses a preset line ({problem}): {error.Message}");
                Problem = problem;
                answer = fallback;
            }

            answer = ResidentRules.InEnglish(answer);
            line.Text = answer.Text;
            resident.History.Add(ChatMessage.Resident(answer.ToJson()));
            reply = null;
            CurrentMood = answer.Mood;
            if (finable && answer.Profanity)
            {
                FineProfanity();
                CurrentMood = Mood.Angry;
            }

            SettleDamage(answer.DamagePenalty);
            Changed?.Invoke();
        }

        private void SettleDamage(int suggested)
        {
            if (unsettled == null)
            {
                return;
            }

            int amount = ResidentRules.DamagePenalty(ResidentPrompt.DamagePercent(unsettled.Parcel), suggested);
            unsettled = null;
            if (amount > 0)
            {
                Charge(DamageLabel, amount);
            }
        }

        private void FineProfanity()
        {
            Charge(ProfanityLabel, ResidentRules.ProfanityFine);
        }

        private void Charge(string label, int amount)
        {
            GameSession.Instance.RegisterCustomerPenalty(label, amount);
            charges.Add($"-{amount} {label}");
            Changed?.Invoke();
        }

        private List<ChatMessage> BuildMessages(Resident resident)
        {
            var messages = new List<ChatMessage>
            {
                ChatMessage.System(ResidentPrompt.Character(resident.Profile, resident.Zone.DoorstepName, resident.Parcel))
            };
            int first = Mathf.Max(0, resident.History.Count - ai.RememberedMessages);
            messages.AddRange(resident.History.GetRange(first, resident.History.Count - first));
            int last = messages.Count - 1;
            messages[last] = ChatMessage.Courier(ResidentPrompt.WithLengthReminder(messages[last].content));
            return messages;
        }

        private Resident FindNearby()
        {
            if (!player.gameObject.activeInHierarchy)
            {
                return null;
            }

            foreach (Resident resident in residents)
            {
                if (Vector3.Distance(resident.transform.position, player.transform.position) <= talkRange)
                {
                    return resident;
                }
            }

            return null;
        }

        private void StopReply()
        {
            CancellationTokenSource running = reply;
            reply = null;
            running?.Cancel();
        }
    }
}
