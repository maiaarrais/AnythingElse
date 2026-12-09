#if ANYTHING_ELSE_ELEVENLABS
using System;
using System.IO;
using System.Reflection;
using ElevenLabs.Agents;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    // Explicit opt-in live smoke test. Sends synthetic barista text through the real agent;
    // no parsing of speech, mocked ticket update, or forced customer choice.
    [InitializeOnLoad] internal static class CafeVoiceTicketChecks
    {
        const string Request="Library/AnythingElse/check-voice-ticket.request";
        const string Result="Library/AnythingElse/voice-ticket-checks.txt";
        static int phase;
        static bool heardInitialAudio;
        static double deadline;
        static CafeBootstrap boot;
        static CustomerVoiceBridge voice;
        static CafeVoiceTicketChecks(){EditorApplication.update+=Tick;}
        [MenuItem("Anything Else/Check live voice ticket (uses ElevenLabs credits)")]
        static void RequestCheck(){Directory.CreateDirectory("Library/AnythingElse");File.WriteAllText(Request,"");}
        static void Tick()
        {
            try
            {
                if(phase==0)
                {
                    if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
                    File.Delete(Request);
                    boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();voice=boot.GetComponent<CustomerVoiceBridge>();
                    if(voice.SessionActive){File.WriteAllText(Result,"SKIPPED: live conversation already active\n");return;}
                    File.WriteAllText(Result,"Live agent ticket check — synthetic barista text, real customer tools\n");
                    heardInitialAudio=false;boot.ChooseCustomer(0);voice.StartVoice("agent_6501m7vj3ccbfnxa8wyvkvpvw0b5");phase=1;deadline=EditorApplication.timeSinceStartup+35;return;
                }
                if(!EditorApplication.isPlaying){phase=0;return;}
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timed out at phase "+phase+": "+boot.encounter.Status+" / "+voice.TicketToolStatus);
                var session=(Conversation)typeof(CustomerVoiceBridge).GetField("conversation",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(voice);
                if(session==null)return;
                if(phase==1)
                {File.AppendAllText(Result,"PASS Connected\n");session.SendUserMessage("Hello, welcome to Little Café. What can I get for you?");phase=2;deadline=EditorApplication.timeSinceStartup+30;return;}
                if(phase==2 && voice.InputPausedForCustomer)heardInitialAudio=true;
                if(phase==2 && heardInitialAudio && boot.encounter.Ticket.Drink!="" && !voice.InputPausedForCustomer && voice.CustomerAudioLevel<.001f)
                {
                    File.AppendAllText(Result,"PASS Initial drink received via real client tool: "+boot.encounter.Ticket.Drink+" / updates="+voice.TicketUpdates+"\n");
                    session.SendUserMessage("What size would you like, hot or iced, and what milk? You can choose regular or nonfat, or no milk for drip coffee.");phase=3;deadline=EditorApplication.timeSinceStartup+30;return;
                }
                if(phase==3 && boot.encounter.Ticket.HasConfirmedOrder)
                {
                    File.AppendAllText(Result,"PASS Confirmed drink and size received: "+boot.encounter.Ticket.Drink+" / "+boot.encounter.Ticket.Size+" / "+boot.encounter.Ticket.Outcome+" / updates="+voice.TicketUpdates+"\n");
                    if(!boot.GetComponent<CafePayment>().CanCollect)throw new Exception("Confirmed ticket did not unlock payment");
                    File.AppendAllText(Result,"PASS Payment action unlocked\nCOMPLETE\n");
                    voice.StopVoice();phase=0;Debug.Log("Live ticket smoke test passed; synthetic greeting and size question produced actual agent tool updates.");
                }
            }
            catch(Exception ex){File.AppendAllText(Result,"FAIL "+ex.Message+"\n");voice?.StopVoice();phase=0;Debug.LogError("Voice ticket check failed: "+ex);}
        }
    }
}

#endif
