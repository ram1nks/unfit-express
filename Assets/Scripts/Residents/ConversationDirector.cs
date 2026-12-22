using System;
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
    /// Starts a conversation after a delivery or when the player presses T beside a resident, and passes what is
    /// said to the model and back. The run stands still while someone is talking.
    /// </summary>
    public sealed class ConversationDirector : MonoBehaviour
    {
        [SerializeField] private LocalAiSettings ai;
        [SerializeField] private PlayerController player;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private Resident[] residents;
        [SerializeField] private float talkRange = 3.5f;

        private readonly List<Renderer> hiddenRenderers = new List<Renderer>();
        private CancellationTokenSource reply;

        /// <summary>The resident being talked to, or null.</summary>
        public Resident Current { get; private set; }

        /// <summary>The resident close enough to talk to, or null.</summary>
        public Resident Nearby { get; private set; }

        public bool IsWaiting => reply != null;
        public LocalAiProblem? Problem { get; private set; }
        public string ModelName => ai.Model;

        public event Action Opened;
        public event Action Closed;
        public event Action Changed;

        /// <summary>The message could not be answered. The view gives the text back to the player.</summary>
        public event Action<string> Returned;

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
            if (Current == null || IsWaiting || text.Length == 0)
            {
                return;
            }

            var said = new SpokenLine(true, text);
            Current.Lines.Add(said);
            _ = AnswerAsync(Current, text, null, said);
        }

        public void Leave()
        {
            if (Current == null)
            {
                return;
            }

            StopReply();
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
            string scripted = ResidentPrompt.IsDamaged(parcel) ? resident.Profile.ThanksForDamaged : resident.Profile.Thanks;
            Open(resident);
            _ = AnswerAsync(resident, ResidentPrompt.Delivered(parcel), scripted, null);
        }

        private void Talk(Resident resident)
        {
            Open(resident);
            if (resident.Lines.Count == 0)
            {
                bool delivered = resident.Zone.Completed;
                _ = AnswerAsync(resident, ResidentPrompt.WalkedUp(delivered), resident.Profile.Hello, null);
            }
        }

        private void Open(Resident resident)
        {
            Current = resident;
            Nearby = null;
            Problem = null;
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

        /// <summary>
        /// Asks the model for the resident's next line. Without the AI the resident says the scripted line, if there
        /// is one, and otherwise the player's message is taken back.
        /// </summary>
        private async Task AnswerAsync(Resident resident, string message, string scripted, SpokenLine said)
        {
            using var source = new CancellationTokenSource();
            reply = source;
            Problem = null;
            var asked = ChatMessage.Courier(message);
            var line = new SpokenLine(false, string.Empty);
            resident.History.Add(asked);
            resident.Lines.Add(line);
            Changed?.Invoke();
            try
            {
                line.Text = await LocalAiClient.ReplyAsync(ai, BuildMessages(resident, said != null), text =>
                {
                    if (!source.IsCancellationRequested)
                    {
                        line.Text = text;
                        Changed?.Invoke();
                    }
                }, source.Token);
            }
            catch (OperationCanceledException)
            {
                // The player walked away. What was already said stays said.
            }
            catch (LocalAiException problem)
            {
                Debug.LogWarning($"{resident.Profile.ShortName} could not answer ({problem.Problem}): {problem.Message}");
                Problem = problem.Problem;
                line.Text = scripted ?? string.Empty;
            }

            if (line.Text.Length > 0)
            {
                resident.History.Add(ChatMessage.Resident(line.Text));
            }
            else
            {
                resident.History.Remove(asked);
                resident.Lines.Remove(line);
                resident.Lines.Remove(said);
            }

            if (reply != source)
            {
                return;
            }

            reply = null;
            Changed?.Invoke();
            if (said != null && line.Text.Length == 0)
            {
                Returned?.Invoke(said.Text);
            }
        }

        private List<ChatMessage> BuildMessages(Resident resident, bool fromPlayer)
        {
            var messages = new List<ChatMessage>
            {
                ChatMessage.System(ResidentPrompt.Character(resident.Profile, resident.Zone.DoorstepName, resident.Parcel, GameSession.Instance))
            };
            int first = Mathf.Max(0, resident.History.Count - ai.RememberedMessages);
            messages.AddRange(resident.History.GetRange(first, resident.History.Count - first));
            if (fromPlayer)
            {
                int last = messages.Count - 1;
                messages[last] = ChatMessage.Courier(ResidentPrompt.WithLengthReminder(messages[last].content));
            }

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
