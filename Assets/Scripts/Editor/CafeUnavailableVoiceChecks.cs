#if ANYTHING_ELSE_ELEVENLABS
using System;
using System.IO;
using System.Reflection;
using ElevenLabs.Agents;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    // Explicit live smoke test: synthetic barista text, real customer choices and tool calls.
    [InitializeOnLoad] internal static class CafeUnavailableVoiceChecks
    {
        const string Request="Library/AnythingElse/check-unavailable-voice.request";
        const string Result="Library/AnythingElse/unavailable-voice-checks.txt";
        static int phase,turns,offers;
        static bool heard;
        static double deadline;
        static CafeBootstrap boot;
        static CustomerVoiceBridge voice;
        static CafeUnavailableVoiceChecks(){EditorApplication.update+=Tick;}
        [MenuItem("Anything Else/Check unavailable order live (uses ElevenLabs credits)")]
        static void RequestCheck(){Directory.CreateDirectory("Library/AnythingElse");File.WriteAllText(Request,"");}
        static void Tick()
        {
            try
            {
                if(phase==0)
                {
                    if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
                    File.Delete(Request);File.WriteAllText(Result,"Live unavailable-order check — synthetic barista, real agent decisions\n");
                    boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();voice=boot.GetComponent<CustomerVoiceBridge>();
                    if(!boot.Shift.InPractice || voice.SessionActive || voice.TestingMicrophone){File.AppendAllText(Result,"SKIPPED: active shift or microphone session\n");return;}
                    boot.ChooseCustomer(CustomerProfiles.All.Count-1);voice.StartVoice("agent_6501m7vj3ccbfnxa8wyvkvpvw0b5");
                    phase=1;offers=0;deadline=EditorApplication.timeSinceStartup+35;return;
                }
                if(!EditorApplication.isPlaying){phase=0;return;}
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timed out at phase "+phase+": "+boot.encounter.Status+" / "+voice.TicketToolStatus);
                var session=(Conversation)typeof(CustomerVoiceBridge).GetField("conversation",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(voice);
                if(session==null)return;
                if(phase==1){Send(session,"Hello, welcome to Little Café. What can I get for you?",2);return;}
                if(voice.InputPausedForCustomer || voice.CustomerAudioLevel>.001f)heard=true;
                if(!heard || voice.InputPausedForCustomer || voice.CustomerAudioLevel>.001f || voice.CustomerTurns<=turns)return;
                var ticket=boot.encounter.Ticket;
                if(phase==2)
                {
                    Check(boot.encounter.LastCustomer.IndexOf("matcha",StringComparison.OrdinalIgnoreCase)>=0,"Customer actually requests matcha: "+boot.encounter.LastCustomer);
                    Check(ticket.Drink=="" && !ticket.CanPay && voice.TicketUpdates==0,"Unavailable request leaves ticket blank and payment locked");
                    Send(session,"Sorry, we cannot make a matcha. We can make a small latte for $4.50, medium for $5.00 or large for $5.50: espresso and steamed milk, or small drip coffee for $2.75, medium for $3.25 or large for $3.75. Would you like either one?",3);return;
                }
                if(ticket.Outcome=="left")
                {
                    Check(!ticket.CanPay && !ticket.Served,"Customer may decline and leave without a purchase");Finish();return;
                }
                if(ticket.HasConfirmedOrder)
                {
                    Check((ticket.Drink=="latte" || ticket.Drink=="drip") && ticket.CanPay,"Customer chose a valid payable alternative: "+ticket.Drink+" / "+ticket.Size);
                    Check(voice.TicketUpdates>0,"Alternative recorded by actual client tool");Finish();return;
                }
                if(ticket.Drink!="")
                {Send(session,"What size, temperature and milk would you like? Sizes are small, medium or large; latte can be hot or iced, with regular or nonfat milk.",4);return;}
                if(offers++<1)
                {Send(session,"Latte is milky coffee and costs $4.50 small, $5 medium or $5.50 large. Drip is brewed coffee at $2.75 small, $3.25 medium or $3.75 large. Both are available now. Would one suit you, or would you prefer to leave?",3);return;}
                throw new Exception("No recorded decision after two offers: "+boot.encounter.LastCustomer+" / "+voice.TicketToolStatus);
            }
            catch(Exception ex){File.AppendAllText(Result,"ERROR "+ex+"\n");voice?.StopVoice();phase=0;Debug.LogError("Unavailable-order check failed: "+ex);}
        }
        static void Send(Conversation session,string text,int next)
        {heard=false;turns=voice.CustomerTurns;session.SendUserMessage(text);phase=next;deadline=EditorApplication.timeSinceStartup+35;}
        static void Check(bool ok,string label){File.AppendAllText(Result,(ok?"PASS ":"FAIL ")+label+"\n");if(!ok)throw new Exception(label);}
        static void Finish(){voice.StopVoice();File.AppendAllText(Result,"COMPLETE\n");phase=0;Debug.Log("Unavailable-order live check passed.");}
    }
}
#endif
