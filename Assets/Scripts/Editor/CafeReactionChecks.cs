using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    // Local scene integration checks. Does not connect to ElevenLabs or record a microphone.
    [InitializeOnLoad]
    internal static class CafeReactionChecks
    {
        const string Request = "Library/AnythingElse/check-reactions.request";
        const string Result = "Library/AnythingElse/reaction-checks.txt";
        static CafeEncounter encounter;
        static CafeCustomerPresence customer;
        static Renderer[] renderers;
        static bool[] enabledBefore;
        static Vector3 origin;
        static int phase = -1;
        static double next;
        static CafeReactionChecks() { EditorApplication.update += Tick; }
        [MenuItem("Anything Else/Check customer scene reactions (Play mode)")]
        static void RequestCheck()
        {
            if (!EditorApplication.isPlaying) { Debug.LogWarning("Enter Play mode to check customer scene reactions."); return; }
            Directory.CreateDirectory("Library/AnythingElse");File.WriteAllText(Request, "");
        }
        static void Confirm(string drink, string size, string outcome)
        {
            string result = encounter.ConfirmCustomerChoice(new TicketUpdate {temperature="hot",milk="regular",drink=drink,size=size,outcome=outcome,evidence="Local scene check"});
            Check(!result.StartsWith("Rejected:"), "Tool update accepted: " + outcome);
        }
        static void Check(bool pass, string label)
        {
            File.AppendAllText(Result, (pass ? "PASS " : "FAIL ") + label + "\n");
            if (!pass) throw new InvalidOperationException(label);
        }
        static void Tick()
        {
            try
            {
                if (phase < 0)
                {
                    if (!File.Exists(Request) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
                    File.Delete(Request);File.WriteAllText(Result, "Customer scene reaction checks\n");
                    var boot = UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();
                    customer = UnityEngine.Object.FindAnyObjectByType<CafeCustomerPresence>();
                    Check(boot != null && boot.encounter != null && customer != null, "Authored scene is available");
                    Check(!boot.GetComponent<CustomerVoiceBridge>().SessionActive, "No live conversation is interrupted");
                    encounter=boot.encounter;encounter.RestartEncounter();origin=customer.transform.position;
                    renderers=customer.GetComponentsInChildren<Renderer>();enabledBefore=Array.ConvertAll(renderers,r=>r.enabled);
                    Confirm("latte","small","accepted");phase=0;next=EditorApplication.timeSinceStartup+.5;return;
                }
                if (!EditorApplication.isPlaying || customer == null) {phase=-1;return;}
                if (EditorApplication.timeSinceStartup < next) return;
                switch(phase)
                {
                    case 0:
                        Check(customer.Reaction == "Order confirmed at the counter", "Accepted order drives the customer reaction");
                        Confirm("drip","","open");
                        Check(encounter.Ticket.Size == "", "Changing a confirmed drink clears the old size");
                        Confirm("drip","small","waiting");next=EditorApplication.timeSinceStartup+1.8;phase=1;break;
                    case 1:
                        Check(Vector3.Distance(origin,customer.transform.position)>.9f, "Customer moves aside after agreeing to wait");
                        ScreenCapture.CaptureScreenshot("Library/AnythingElse/reaction-waiting.png");
                        Confirm("drip","small","left");next=EditorApplication.timeSinceStartup+6;phase=2;break;
                    case 2:
                        Check(encounter.Ticket.Finished && encounter.Ticket.Display.Contains("NO SALE"), "Leaving after waiting cancels the ticket");
                        Check(Array.TrueForAll(renderers,r=>!r.enabled), "Customer departs from the scene");
                        ScreenCapture.CaptureScreenshot("Library/AnythingElse/reaction-left.png");
                        next=EditorApplication.timeSinceStartup+.3;phase=3;break;
                    case 3:
                        encounter.RestartEncounter();
                        Check(Vector3.Distance(origin,customer.transform.position)<.01f, "Restart restores customer position");
                        for(int i=0;i<renderers.Length;i++)Check(renderers[i].enabled==enabledBefore[i], "Restart preserves original visibility: "+renderers[i].name);
                        Check(encounter.Ticket.Drink=="" && encounter.Ticket.Size=="" && !encounter.Ticket.Finished, "Restart clears the cancelled ticket");
                        File.AppendAllText(Result,"COMPLETE\n");Debug.Log("Customer scene reaction checks passed. See " + Result);phase=-1;break;
                }
            }
            catch(Exception ex) {phase=-1;Debug.LogError("Customer scene checks failed: "+ex.Message);}
        }
    }
}
