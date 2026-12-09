#if ANYTHING_ELSE_ELEVENLABS
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using ElevenLabs.Agents;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    // Real agent, synthetic barista text, real payment/handoff. Does not suppress duplicate audio.
    [InitializeOnLoad] internal static class CafeConversationFixChecks
    {
        const string Request="Library/AnythingElse/check-conversation-fixes.request";
        const string Result="Library/AnythingElse/conversation-fixes-checks.txt";
        static readonly int[] Profiles={3,0};
        static readonly List<string> replies=new List<string>();
        static CafeBootstrap boot;static CustomerVoiceBridge voice;static Conversation session;
        static int phase,run,questions;static bool leavingChecked;
        static double deadline,lastOutput;
        static CafeConversationFixChecks(){EditorApplication.update+=Tick;}
        static void Check(bool value,string label){File.AppendAllText(Result,(value?"PASS ":"FAIL ")+label+"\n");if(!value)throw new Exception(label);}
        static void Begin()
        {
            boot.ChooseCustomer(Profiles[run]);questions=0;session=null;leavingChecked=false;
            voice.StartVoice("agent_6501m7vj3ccbfnxa8wyvkvpvw0b5");phase=1;deadline=EditorApplication.timeSinceStartup+35;
        }
        static void Send(string line,int next)
        {
            replies.Clear();lastOutput=EditorApplication.timeSinceStartup;
            File.AppendAllText(Result,"BARISTA: "+line+"\n");session.SendUserMessage(line);phase=next;deadline=EditorApplication.timeSinceStartup+35;
        }
        static bool Quiet=>EditorApplication.timeSinceStartup-lastOutput>2 && voice.CustomerAudioLevel<.001f && !voice.InputPausedForCustomer;
        static void CheckReplies(string label)
        {
            // Realtime can split a reply into different transcript segments. Check repeated content,
            // not event count: an added sentence about a deadline is not a repeated order.
            int sizes=0;foreach(var reply in replies)sizes+=Regex.Matches(reply,@"\b(small|medium|large)\b",RegexOptions.IgnoreCase).Count;
            Check(sizes<=1,label+" has no repeated size confirmation ("+replies.Count+" transcript segments)");
            var seen=new HashSet<string>();foreach(var reply in replies)
            {var normalized=Regex.Replace(Regex.Replace(reply,@"\[[^\]]*\]",""),@"[^\p{L}\p{N}]","").ToLowerInvariant();Check(seen.Add(normalized),"No repeated transcript around the ticket tool");}
        }
        static void Tick()
        {
            try
            {
                if(phase==0)
                {
                    if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
                    File.Delete(Request);boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();voice=boot.GetComponent<CustomerVoiceBridge>();
                    if(!boot.Shift.InPractice || voice.SessionActive || voice.TestingMicrophone){File.WriteAllText(Result,"SKIPPED: active conversation, shift or microphone test\n");return;}
                    File.WriteAllText(Result,"Live repetition and farewell checks — synthetic barista, real agent and scene\n");run=0;Begin();return;
                }
                if(!EditorApplication.isPlaying){phase=0;return;}
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timed out in phase "+phase+": "+voice.TicketToolStatus+" / "+boot.encounter.Status+" / "+voice.MicrophoneDiagnostic);
                if(phase==1)
                {
                    if(!voice.SessionActive)throw new Exception("Connection did not start: "+boot.encounter.Status+" / "+voice.MicrophoneDiagnostic);
                    session=(Conversation)typeof(CustomerVoiceBridge).GetField("conversation",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(voice);
                    if(session==null)return;int thisRun=run;
                    session.AudioReceived+=a=>{if(thisRun==run)lastOutput=EditorApplication.timeSinceStartup;};
                    session.AgentResponded+=a=>{if(thisRun!=run)return;replies.Add(a.AgentResponse);lastOutput=EditorApplication.timeSinceStartup;File.AppendAllText(Result,"CUSTOMER: "+a.AgentResponse+"\n");};
                    Send("Hello, welcome to Little Café. What can I get for you?",2);return;
                }
                var ticket=boot.encounter.Ticket;
                if(phase==2 && replies.Count>0 && Quiet)
                {
                    CheckReplies(boot.SelectedCustomer.Name+" order turn");
                    if(questions==0)
                    {
                        Check(ticket.Size=="" && !ticket.CanPay,"Size remains blank and payment locked before the barista asks");
                        Check(replies.TrueForAll(reply=>!Regex.IsMatch(reply,@"\b(small|medium|large|petit|petite|moyen|moyenne|grand|grande)\b",RegexOptions.IgnoreCase)),"Customer does not volunteer a size in the opening order");
                        Check(ticket.Drink!="" && voice.TicketUpdates>0,"Opening drink reaches Unity through the real tool without a size");
                    }
                    if(!ticket.HasConfirmedOrder)
                    {
                        if(questions++>=1)throw new Exception("Order did not become complete after clarification");
                        var missing=new List<string>();if(ticket.Drink=="")missing.Add("which menu drink");if(ticket.Size=="")missing.Add("what size");if(ticket.Temperature=="")missing.Add("hot or iced where available");if(ticket.Milk=="")missing.Add("regular, nonfat or no milk where available");
                        Send("Could you confirm "+string.Join(", ",missing)+"?",2);return;
                    }
                    Check(!boot.GetComponent<CafeServiceStation>().Cup.gameObject.activeSelf,"No ready coffee appears while ordering");
                    Check(ticket.CanPay && voice.TicketUpdates>1,"Actual agent tool populated all choices and unlocked payment");
                    boot.GetComponent<CafePayment>().CollectPayment();phase=3;deadline=EditorApplication.timeSinceStartup+25;return;
                }
                if(phase==3 && !boot.GetComponent<CafePayment>().Busy && Quiet)
                {
                    Check(ticket.Paid && !boot.GetComponent<CafeServiceStation>().Cup.gameObject.activeSelf,"Payment alone does not create a ready coffee");boot.GetComponent<CafeServiceStation>().PrepareCoffee();phase=6;return;
                }
                if(phase==6 && boot.GetComponent<CafeServiceStation>().CoffeeReady)
                {boot.GetComponent<CafeServiceStation>().ServeCoffee();phase=4;return;}
                if(phase==4 && boot.GetComponent<CafeServiceStation>().HandoffComplete)
                {Send("Here is your coffee. Have a good day!",5);return;}
                if(phase==5)
                {
                    var customer=UnityEngine.Object.FindAnyObjectByType<CafeCustomerPresence>();
                    if(customer.Leaving && !leavingChecked){Check(!voice.SessionActive,"Voice closes when the customer starts walking away");leavingChecked=true;}
                    if(!customer.Departed)return;
                    CheckReplies(boot.SelectedCustomer.Name+" farewell");
                    Check(ticket.Served && boot.LearningReview.LastReview!=null && boot.LearningReview.LastReview.Name==boot.SelectedCustomer.Name,"Handoff, departure and matching reflection completed");
                    File.AppendAllText(Result,"PROFILE COMPLETE: "+boot.SelectedCustomer.Name+"\n");
                    if(++run<Profiles.Length){Begin();return;}
                    voice.StopVoice();boot.ChooseCustomer(0);phase=0;File.AppendAllText(Result,"COMPLETE\n");
                }
            }
            catch(Exception ex){File.AppendAllText(Result,"ERROR "+ex+"\n");voice?.StopVoice();phase=0;Debug.LogError("Conversation fix checks failed: "+ex);}
        }
    }
}
#endif
