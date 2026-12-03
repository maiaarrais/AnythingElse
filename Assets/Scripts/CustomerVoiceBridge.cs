using UnityEngine;
#if ANYTHING_ELSE_ELEVENLABS
using ElevenLabs.Agents;
using System;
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
        AudioClip speakerTestClip;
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
        public const string Availability = "Speak to the customer · headphones recommended";
        void Start()
        {
            Encounter.Restarted += StopVoice;
            timing = gameObject.AddComponent<VoiceTimingProbe>();
            Application.runInBackground = true;
        }
        void Update()
        {
            if (conversation == null) { MicrophoneLevel = CustomerAudioLevel = 0; return; }
            MicrophoneLevel = conversation.GetInputVolume();
            CustomerAudioLevel = conversation.GetOutputVolume();
            if (CustomerAudioLevel > .001f) HeardCustomerAudio = true;
            timing.Observe(MicrophoneLevel, CustomerAudioLevel);
        }
        public async void StartVoice(string agentId)
        {
            if (SessionActive) return;
            if (string.IsNullOrWhiteSpace(agentId)) { Encounter.Status = "Enter a customer agent ID."; return; }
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
                if (attempt != generation || this == null) return;
                EnablePlayback();
                Encounter.Status = "Connecting to customer…";
                // The server's published prompt, first message and voice are used unchanged.
                var started = await Conversation.StartSessionAsync(new ConversationOptions
                { AgentId = agentId.Trim(), OutputAudioSource = VoiceSource });
                if (attempt != generation || this == null) { await started.EndSession(); return; }
                conversation = started;
                conversation.SetVolume(1f);
                conversation.RegisterTool<TicketUpdate, string>("confirm_customer_choice", update => Encounter.ConfirmCustomerChoice(update));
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
                        Encounter.Status = mode == Mode.Speaking ? "Customer speaking…" : "Listening — your turn.";
                };
                conversation.ErrorOccurred += message =>
                { if (attempt == generation) Encounter.Status = "Voice error: " + message; };
                conversation.Disconnected += details =>
                {
                    if (attempt != generation) return;
                    conversation = null;
                    Encounter.Status = "Voice disconnected: " + details.Reason;
                };
                Encounter.Status = conversation.Mode == Mode.Speaking ? "Customer speaking…" : "Connected — speak to the customer.";
            }
            catch (Exception ex)
            { if (attempt == generation && this != null) Encounter.Status = "Could not connect: " + ex.Message; }
            finally { if (attempt == generation) connecting = false; }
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
        public const string Availability = "Voice setup required";
        public void StartVoice(string agentId) { Encounter.Status = Availability; }
        public void StopVoice() { }
#endif
        void OnDestroy()
        {
            StopVoice();
            if (speakerTestClip != null) Destroy(speakerTestClip);
        }
    }
}
