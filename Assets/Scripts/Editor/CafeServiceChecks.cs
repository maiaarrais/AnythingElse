using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    // Offline integration check: never connects to ElevenLabs or opens the microphone.
    [InitializeOnLoad] internal static class CafeServiceChecks
    {
        const string Request="Library/AnythingElse/check-service.request";
        const string Result="Library/AnythingElse/service-checks.txt";
        static int phase=-1;
        static double next;
        static CafeBootstrap boot;
        static CafeServiceStation service;
        static CafeCustomerPresence customer;
        static Vector3 cupStart;
        static CafeServiceChecks(){EditorApplication.update+=Tick;}
        [MenuItem("Anything Else/Check speech animation and service (Play mode)")]
        static void RequestCheck(){Directory.CreateDirectory("Library/AnythingElse");File.WriteAllText(Request,"");}
        static void Check(bool ok,string label){File.AppendAllText(Result,(ok?"PASS ":"FAIL ")+label+"\n");if(!ok)throw new InvalidOperationException(label);}
        static void Tick()
        {
            try
            {
                if(phase<0)
                {
                    if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
                    File.Delete(Request);File.WriteAllText(Result,"Speech animation and service checks\n");
                    boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();
                    Check(boot!=null && !boot.GetComponent<CustomerVoiceBridge>().SessionActive,"No live conversation interrupted");
                    service=boot.GetComponent<CafeServiceStation>();customer=UnityEngine.Object.FindAnyObjectByType<CafeCustomerPresence>();
                    Check(service!=null && service.Cup!=null && service.registerDisplay!=null,"Register, serving controller and cup exist");
                    boot.encounter.RestartEncounter();
                    Check(!service.CanServe && !service.Cup.gameObject.activeSelf,"No cup or serving action for blank ticket");
                    service.ServeCoffee();Check(!boot.encounter.Ticket.Served,"Blank order cannot be handed over");
                    var speech=customer.GetComponent<CafeSpeechAnimation>();
                    Check(speech!=null,"Customer speech animator exists");
                    for(int i=0;i<60;i++)speech.Animate(.12f,true);
                    Check(speech.Openness>.5f,"Mouth opens from customer audio level");
                    Render("Library/AnythingElse/customer-speaking.png");
                    for(int i=0;i<60;i++)speech.Animate(0,false);
                    Check(speech.Openness<.025f,"Mouth closes in silence");
                    boot.encounter.ConfirmCustomerChoice(new TicketUpdate{temperature="iced",milk="nonfat",drink="latte",size="medium",outcome="accepted",evidence="A medium iced nonfat latte, please."});
                    Check(!service.CanServe && !service.Cup.gameObject.activeSelf,"Confirmed unpaid order does not display a ready coffee");
                    Check(boot.encounter.Ticket.TryPay(out string paymentError),"Payment recorded for offline handoff check");
                    Check(service.CanPrepare && !service.CanServe && !service.Cup.gameObject.activeSelf,"Payment waits for barista preparation with no ready cup");
                    Check(service.registerDisplay.text.Contains("MEDIUM LATTE"),"Register shows matching confirmed drink and size");
                    Check(boot.encounter.Ticket.TotalCents==500,"Medium iced nonfat latte costs $5.00");
                    service.PrepareCoffee();Check(service.Preparing,"Paid order can begin preparation");
                    boot.encounter.ConfirmCustomerChoice(new TicketUpdate{temperature="iced",milk="regular",drink="latte",size="medium",outcome="accepted",evidence="Regular milk instead, please."});
                    Check(boot.encounter.Ticket.RefundDueCents==500 && !service.Preparing && !service.CoffeeReady && !service.CanServe && !service.Cup.gameObject.activeSelf,"Paid milk amendment hides coffee until refund and repayment");
                    Check(boot.encounter.Ticket.TryRefund(out int refundedCents,out string refundError),"Previous option payment refunded");
                    Check(boot.encounter.Ticket.TryPay(out paymentError),"Revised options paid at correct size price");
                    service.ServeCoffee();Check(!boot.encounter.Ticket.Served,"Paid but unprepared coffee cannot be handed over");
                    service.PrepareCoffee();
                    Check(service.Preparing && !service.CanServe && !service.Cup.gameObject.activeSelf,"Barista starts preparation; cup stays hidden while brewing");
                    next=EditorApplication.timeSinceStartup+3.4;phase=2;return;
                }
                if(!EditorApplication.isPlaying){phase=-1;return;}
                if(EditorApplication.timeSinceStartup<next)return;
                if(phase==2)
                {
                    Check(service.CoffeeReady && service.CanServe && service.Cup.gameObject.activeSelf,"Coffee appears after preparation completes");
                    Check(service.Cup.Find("Iced drink straw").gameObject.activeSelf,"Iced order displays straw");
                    Check(!service.Cup.Find("Coffee lid").gameObject.activeSelf,"Iced order hides hot lid");
                    Render("Library/AnythingElse/iced-order-ready.png");
                    cupStart=service.Cup.position;service.ServeCoffee();
                    Check(boot.encounter.Ticket.Served && !service.CanServe,"Handoff marks served and disables duplicate service");
                    next=EditorApplication.timeSinceStartup+1.8;phase=0;return;
                }
                if(phase==0)
                {
                    Check(service.HandoffComplete,"Coffee handoff animation completes");
                    Check(Vector3.Distance(cupStart,service.Cup.position)>.15f,"Cup moves from pickup mat to the hand");
                    Check(service.Cup.parent==customer.transform,"Customer carries the received cup");
                    Check(service.registerDisplay.text.Contains("ORDER SERVED"),"Register confirms service");
                    Render("Library/AnythingElse/customer-served.png");
                    next=EditorApplication.timeSinceStartup+9;phase=1;return;
                }
                Check(customer.Departed && !service.Cup.gameObject.activeSelf,"Customer leaves with coffee and cup hides outside scene");
                Check(boot.LearningReview.LastReview!=null && boot.LearningReview.LastReview.Result=="Served and paid","Completed visit creates an optional learning reflection");
                boot.encounter.RestartEncounter();
                Check(boot.LearningReview.LastReview!=null,"Reflection survives a clean encounter restart");
                Check(!customer.Departed && !boot.encounter.Ticket.Served && !service.CanServe && !service.Cup.gameObject.activeSelf,"Restart restores customer and clears delivered coffee");
                Render("Library/AnythingElse/register-ready.png");
                File.AppendAllText(Result,"COMPLETE\n");Debug.Log("Speech animation and coffee service checks passed.");phase=-1;
            }
            catch(Exception ex){phase=-1;Debug.LogError("Service check failed: "+ex);}
        }
        static void Render(string path)
        {
            var camera=boot.baristaCamera;var rt=new RenderTexture(1600,900,24);var previous=RenderTexture.active;var target=camera.targetTexture;
            camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
            var png=new Texture2D(1600,900,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,1600,900),0,0);png.Apply();File.WriteAllBytes(path,png.EncodeToPNG());
            camera.targetTexture=target;RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(png);
        }
    }
}
