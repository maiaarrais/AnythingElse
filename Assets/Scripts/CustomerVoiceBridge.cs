using UnityEngine;
using System;
#if ANYTHING_ELSE_ELEVENLABS
using ElevenLabs.Agents;
#endif
namespace AnythingElse
{
    public sealed class CustomerVoiceBridge : MonoBehaviour
    {
        public float MicrophoneLevel { get; private set; }
        public float CustomerAudioLevel { get; private set; }
        public int RecognizedTurns { get; private set; }
        public int CustomerTurns { get; private set; }
        public bool HeardCustomerAudio { get; private set; }
        public int TicketUpdates { get; private set; }
        public string TicketToolStatus { get; private set; } = "No customer confirmation yet.";
        public string ReplyTiming => GetComponent<VoiceTimingProbe>()?.Latest ?? "No timing sample yet";
        AudioClip speakerTestClip;
        AudioClip microphoneTestClip;
        readonly float[] microphoneSamples = new float[256];
        string[] microphoneDevices = Array.Empty<string>();
        int microphoneIndex;
        float microphoneTestEnd;
        float meterPeak;
        bool requestingMicrophone;
        public bool TestingMicrophone => requestingMicrophone || microphoneTestClip != null;
        public string SelectedMicrophone => microphoneDevices.Length == 0 ? null : microphoneDevices[microphoneIndex];
        public string MicrophoneName => SelectedMicrophone ?? "No microphone found";
        public string MicrophoneDiagnostic { get; private set; } = "Test mic before starting voice.";
        public float MicrophoneMeterLevel => meterPeak;

        void Awake() { RefreshMicrophones(); }
        public void RefreshMicrophones()
        {
            if (SessionActive || TestingMicrophone) return;
            string previous = SelectedMicrophone;
            microphoneDevices = Microphone.devices;
            microphoneIndex = Mathf.Max(0, Array.IndexOf(microphoneDevices, previous));
        }
        public void NextMicrophone()
        {
            if (SessionActive || TestingMicrophone || microphoneDevices.Length == 0) return;
            microphoneIndex = (microphoneIndex + 1) % microphoneDevices.Length;
            MicrophoneDiagnostic = "Test mic before starting voice.";
        }
        public async void TestMicrophone()
        {
            if (SessionActive || TestingMicrophone) return;
            if (SelectedMicrophone == null) { MicrophoneDiagnostic = "No microphone found. Connect one, then Refresh inputs."; return; }
            try
            {
                requestingMicrophone = true;
                MicrophoneDiagnostic = "Allow microphone access in the macOS prompt…";
                await MacMicrophonePermission.EnsureAsync(destroyCancellationToken);
                if (this == null) return;
                Application.runInBackground = true;
                microphoneTestClip = Microphone.Start(SelectedMicrophone, true, 1, 16000);
                if (microphoneTestClip == null) throw new InvalidOperationException("Input could not open. Check microphone permission.");
                microphoneTestEnd = Time.unscaledTime + 10f;
                MicrophoneDiagnostic = "Speak now — local mic test (10 seconds).";
            }
            catch (Exception ex) { if (this != null) MicrophoneDiagnostic = ex.Message; }
            finally { requestingMicrophone = false; }
        }
        void StopMicrophoneTest()
        {
            if (microphoneTestClip == null) return;
            Microphone.End(SelectedMicrophone);
            Destroy(microphoneTestClip);
            microphoneTestClip = null;
            MicrophoneLevel = 0;
        }
        void Update()
        {
#if ANYTHING_ELSE_ELEVENLABS
            UpdateConversation();
#else
            MicrophoneLevel = CustomerAudioLevel = 0;
#endif
            if (microphoneTestClip != null)
            {
                int position = Microphone.GetPosition(SelectedMicrophone);
                if (position >= microphoneSamples.Length && microphoneTestClip.GetData(microphoneSamples, position - microphoneSamples.Length))
                {
                    double energy = 0;
                    foreach (float sample in microphoneSamples) energy += sample * sample;
                    MicrophoneLevel = (float)Math.Sqrt(energy / microphoneSamples.Length);
                    if (MicrophoneLevel > .001f) MicrophoneDiagnostic = "Input signal detected. You can start voice after the test.";
                }
                if (Time.unscaledTime >= microphoneTestEnd)
                {
                    if (MicrophoneDiagnostic.StartsWith("Speak now"))
                        MicrophoneDiagnostic = "No signal detected. Try another input or check macOS Sound input level.";
                    StopMicrophoneTest();
                }
            }
            // Hold quiet speech visibly; the raw RMS still feeds timing without display gain.
            float db = 20f * Mathf.Log10(Mathf.Max(MicrophoneLevel, .00001f));
            float displayed = MicrophoneLevel > .0001f ? Mathf.InverseLerp(-80f, -12f, db) : 0f;
            meterPeak = Mathf.Max(displayed, meterPeak - Time.unscaledDeltaTime * 1.5f);
        }
        CafeEncounter Encounter => GetComponent<CafeBootstrap>().encounter;
        AudioSource VoiceSource => GetComponent<CafeBootstrap>().customerVoice;

        public void EnablePlayback()
        {
            Application.runInBackground = true;
            AudioListener.pause = false;
            AudioListener.volume = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.audioMasterMute = false;
#endif
            if (VoiceSource != null)
            {
                VoiceSource.enabled = true;
                VoiceSource.mute = false;
                VoiceSource.volume = 1f;
                // Keep the customer positioned in the room, at full volume across the counter.
                VoiceSource.minDistance = 3f;
                VoiceSource.maxDistance = 12f;
                VoiceSource.dopplerLevel = 0f;
            }
        }
        public void PlaySpeakerTest()
        {
            EnablePlayback();
            if (VoiceSource == null) return;
            if (speakerTestClip == null)
            {
                const int rate = 24000;
                var samples = new float[rate / 4];
                for (int i = 0; i < samples.Length; i++)
                {
                    float fade = Mathf.Min(1f, i / 240f, (samples.Length - i) / 240f);
                    samples[i] = Mathf.Sin(2f * Mathf.PI * 660f * i / rate) * .18f * fade;
                }
                speakerTestClip = AudioClip.Create("Local speaker check", samples.Length, 1, rate, false);
                speakerTestClip.SetData(samples, 0);
            }
            VoiceSource.PlayOneShot(speakerTestClip);
        }
#if ANYTHING_ELSE_ELEVENLABS
        Conversation conversation;
        bool connecting;
        int generation;
        VoiceTimingProbe timing;
        public bool SessionActive => connecting || conversation != null;
        public bool IsConnected => conversation != null;
        public bool CustomerIsSpeaking => conversation != null && (conversation.Mode == Mode.Speaking || CustomerAudioLevel > .001f);
        public const string Availability = "Speak to the customer · headphones recommended";
        void Start()
        {
            Encounter.Restarted += StopVoice;
            timing = gameObject.AddComponent<VoiceTimingProbe>();
            Application.runInBackground = true;
        }
        void UpdateConversation()
        {
            if (conversation == null) { MicrophoneLevel = CustomerAudioLevel = 0; return; }
            MicrophoneLevel = conversation.GetInputVolume();
            CustomerAudioLevel = conversation.GetOutputVolume();
            if (CustomerAudioLevel > .001f) HeardCustomerAudio = true;
            timing.Observe(MicrophoneLevel, CustomerAudioLevel);
        }
        public async void StartVoice(string agentId)
        {
            if (SessionActive || requestingMicrophone) return;
            if (string.IsNullOrWhiteSpace(agentId)) { Encounter.Status = "Enter a customer agent ID."; return; }
            StopMicrophoneTest();
            Encounter.RestartEncounter();
            TicketUpdates = 0;
            TicketToolStatus = "Waiting for the customer’s ticket tool.";
            connecting = true;
            timing?.ResetProbe();
            RecognizedTurns = CustomerTurns = 0;
            HeardCustomerAudio = false;
            Encounter.LastCustomer = Encounter.LastBarista = "";
            int attempt = ++generation;
            try
            {
#if UNITY_IOS && !UNITY_EDITOR
                if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                    await Application.RequestUserAuthorization(UserAuthorization.Microphone);
                if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                    throw new InvalidOperationException("Microphone permission was not granted. Enable it in the device's app settings.");
#endif
                await MacMicrophonePermission.EnsureAsync(destroyCancellationToken);
                if (attempt != generation || this == null) return;
                EnablePlayback();
                Encounter.Status = "Connecting to customer…";
                // One published prompt is personalized with the selected customer at session start.
                var started = await Conversation.StartSessionAsync(new ConversationOptions
                { AgentId = agentId.Trim(), OutputAudioSource = VoiceSource, DynamicVariables = GetComponent<CafeBootstrap>().SelectedCustomer.Variables() });
                if (attempt != generation || this == null) { await started.EndSession(); return; }
                conversation = started;
                conversation.SetVolume(1f);
                conversation.RegisterTool<TicketUpdate, string>("confirm_customer_choice", update =>
                {
                    if (attempt != generation) return "Rejected: this encounter has restarted.";
                    string result = Encounter.ConfirmCustomerChoice(update);
                    bool rejected = result.StartsWith("Rejected:", StringComparison.Ordinal);
                    if (!rejected) TicketUpdates++;
                    TicketToolStatus = rejected ? result : "Customer confirmation received · " + TicketUpdates;
                    return result;
                });
                conversation.UserTranscriptReceived += args =>
                {
                    if (attempt != generation) return;
                    Encounter.LastBarista = args.UserTranscript;
                    RecognizedTurns++;
                };
                conversation.AgentResponded += args =>
                {
                    if (attempt != generation) return;
                    Encounter.LastCustomer = args.AgentResponse;
                    CustomerTurns++;
                };
                conversation.ModeChanged += mode =>
                {
                    if (attempt == generation)
                        Encounter.Status = Encounter.Ticket.Served ? "Coffee received — customer is saying goodbye." : mode == Mode.Speaking ? "Customer speaking…" : "Listening — your turn.";
                };
                conversation.ErrorOccurred += message =>
                { if (attempt == generation) Encounter.Status = "Voice error: " + message; };
                conversation.Disconnected += details =>
                {
                    if (attempt != generation) return;
                    conversation = null;
                    Encounter.Status = "Voice disconnected: " + details.Reason;
                };
                try
                {
                    if (SelectedMicrophone != null)
                        await started.ChangeInputDevice(new InputDeviceConfig(InputDeviceId: SelectedMicrophone));
                    await started.SetMicMuted(false);
                }
                catch { conversation = null; await started.EndSession(); throw; }
                if (attempt != generation || this == null || conversation != started) { await started.EndSession(); return; }
                Encounter.Status = started.Mode == Mode.Speaking ? "Customer speaking…" : "Connected — speak to the customer.";
            }
            catch (Exception ex)
            { if (attempt == generation && this != null) Encounter.Status = "Could not connect: " + ex.Message; }
            finally { if (attempt == generation) connecting = false; }
        }
        public void NotifyPayment(bool refunded, int cents, string paidDescription)
        {
            if (conversation == null) return;
            conversation.SendContextualUpdate(refunded
                ? "Game state: the barista has returned your previous " + OrderTicket.Money(cents) + " cash payment. You have been refunded. If you changed your order, the new order still needs its own payment. If you chose to leave, you can now leave without a purchase."
                : "Game state: you have paid exactly " + OrderTicket.Money(cents) + " in cash for the " + paidDescription + ". The barista has collected it. Current ticket and payment state: " + Encounter.Ticket.Display + ". If this order changed, its refund must be returned. You have not received the coffee yet. This is a world-state update, not a spoken barista message.");
        }
        public void NotifyCoffeeServed()
        {
            if (conversation == null) return;
            conversation.SendContextualUpdate("Game state: the barista has physically handed you your confirmed " + Encounter.Ticket.Size + " " + Encounter.Ticket.Drink + ". You have received the coffee. Give at most one short thank-you or farewell, then let this encounter end. Do not reconfirm the order or call confirm_customer_choice with left: that is for a cancelled sale. The paid order is served and cannot be changed. This is a world-state update, not a spoken barista message.");
        }
        public void StopVoice()
        {
            generation++; connecting = false;
            var old = conversation; conversation = null;
            MicrophoneLevel = CustomerAudioLevel = 0;
            if (old != null) _ = old.EndSession();
            var boot = GetComponent<CafeBootstrap>();
            if (boot != null && boot.encounter != null) boot.encounter.Status = "Disconnected — start voice for a new customer session.";
        }
#else
        public bool SessionActive => false;
        public bool IsConnected => false;
        public bool CustomerIsSpeaking => false;
        public const string Availability = "Voice setup required";
        public void StartVoice(string agentId) { Encounter.Status = Availability; }
        public void StopVoice() { }
        public void NotifyCoffeeServed() { }
        public void NotifyPayment(bool refunded, int cents, string paidDescription) { }
#endif
        void OnDestroy()
        {
            StopMicrophoneTest();
            StopVoice();
            if (speakerTestClip != null) Destroy(speakerTestClip);
        }
    }
}
