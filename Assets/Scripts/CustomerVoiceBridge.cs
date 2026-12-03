using UnityEngine;
#if ANYTHING_ELSE_ELEVENLABS
using ElevenLabs.Agents;
using ElevenLabs.Protocol;
using System;
#endif
namespace AnythingElse
{
    public sealed class CustomerVoiceBridge : MonoBehaviour
    {
#if ANYTHING_ELSE_ELEVENLABS
        Conversation conversation;
        bool connecting;
        int generation;
        VoiceTimingProbe timing;
        CafeEncounter Encounter => GetComponent<CafeBootstrap>().encounter;
        public bool SessionActive => connecting || conversation != null;
        public const string Availability = "Voice: ElevenAgents · headphones recommended";
        void Start() { Encounter.Restarted += StopVoice;timing=gameObject.AddComponent<VoiceTimingProbe>(); }
        void Update() { if(conversation!=null && timing!=null) timing.Observe(conversation.GetInputVolume(),conversation.GetOutputVolume()); }
        public async void StartVoice(string agentId)
        {
            if (SessionActive) return;
            if (string.IsNullOrWhiteSpace(agentId)) { Encounter.Status="Enter an existing public agent ID."; return; }
            connecting = true;timing?.ResetProbe();int attempt=++generation;
            try
            {
                // Unity's explicit microphone authorization API is for iOS players.
                // On macOS the native SDK opens Unity's Microphone input, which lets
                // the operating system request access. WebGL uses the SDK's browser prompt.
#if UNITY_IOS && !UNITY_EDITOR
                if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                    await Application.RequestUserAuthorization(UserAuthorization.Microphone);
                if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
                    throw new InvalidOperationException("Microphone permission was not granted. Enable it in the device's app settings.");
#endif
                if (attempt != generation || this == null) return;
                Encounter.Status="Connecting — allow microphone access if prompted.";
                var started = await Conversation.StartSessionAsync(new ConversationOptions
                { AgentId=agentId.Trim(), OutputAudioSource=GetComponent<CafeBootstrap>().customerVoice });
                if (attempt != generation || this == null) { await started.EndSession();return; }
                conversation=started;
                conversation.RegisterTool<TicketUpdate,string>("confirm_customer_choice", update => Encounter.ConfirmCustomerChoice(update));
                conversation.UserTranscriptReceived += args => Encounter.LastBarista=args.UserTranscript;
                conversation.AgentResponded += args => Encounter.LastCustomer=args.AgentResponse;
                conversation.ErrorOccurred += message => Encounter.Status="Voice error: " + message;
                conversation.Disconnected += details => { if (attempt==generation) { conversation=null;Encounter.Status="Voice disconnected: " + details.Reason; } };
                Encounter.Status="Listening — say Bonjour, hi!";
            }
            catch (Exception ex) { if (attempt==generation && this!=null) Encounter.Status="Could not connect: " + ex.Message; }
            finally { if (attempt==generation) connecting=false; }
        }
        public void StopVoice() { generation++;connecting=false;var old=conversation;conversation=null;if(old!=null) _=old.EndSession(); }
        void OnDestroy() { StopVoice(); }
#else
        public bool SessionActive => false;
        public const string Availability = "Scene preview · voice awaits Unity 6.3 and ElevenAgents setup";
        public void StartVoice(string agentId) { GetComponent<CafeBootstrap>().encounter.Status=Availability; }
        public void StopVoice() { }
#endif
    }
}
