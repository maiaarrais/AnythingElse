using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    [InitializeOnLoad] internal static class CafePaymentChecks
    {
        const string Request="Library/AnythingElse/check-payment.request";
        const string Result="Library/AnythingElse/payment-checks.txt";
        static int phase=-1;
        static double next;
        static CafeBootstrap boot;
        static CafePayment payment;
        static CafeServiceStation service;
        static CafeCustomerPresence customer;
        static CafePaymentChecks(){EditorApplication.update+=Tick;}
        [MenuItem("Anything Else/Check payment and refunds (Play mode)")]
        static void RequestCheck(){Directory.CreateDirectory("Library/AnythingElse");File.WriteAllText(Request,"");}
        static void Check(bool ok,string label){File.AppendAllText(Result,(ok?"PASS ":"FAIL ")+label+"\n");if(!ok)throw new InvalidOperationException(label);}
        static void Confirm(string drink,string outcome="accepted")=>boot.encounter.ConfirmCustomerChoice(new TicketUpdate{temperature="hot",milk="regular",drink=drink,size="small",outcome=outcome,evidence="Payment scene check"});
        static void Later(int step,double seconds){phase=step;next=EditorApplication.timeSinceStartup+seconds;}
        static void Tick()
        {
            try
            {
                if(phase<0)
                {
                    if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
                    File.Delete(Request);File.WriteAllText(Result,"In-game payment and refund checks\n");
                    boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();
                    Check(boot!=null && !boot.GetComponent<CustomerVoiceBridge>().SessionActive,"No live conversation interrupted");
                    payment=boot.GetComponent<CafePayment>();service=boot.GetComponent<CafeServiceStation>();customer=UnityEngine.Object.FindAnyObjectByType<CafeCustomerPresence>();
                    Check(payment!=null && payment.drawer!=null && payment.cashTarget!=null,"Animated drawer and cash target are assigned");
                    boot.encounter.RestartEncounter();
                    Check(!payment.CanCollect && !service.CanServe,"Blank order cannot be charged or served");
                    Confirm("latte");Check(payment.CanCollect && !service.CanServe,"Confirmed order requires payment");
                    payment.CollectPayment();Check(payment.Busy && !payment.CanCollect && !service.CanServe,"Payment animation blocks repeat charging and handoff");
                    Later(0,.55);return;
                }
                if(!EditorApplication.isPlaying){phase=-1;return;}
                if(EditorApplication.timeSinceStartup<next)return;
                var ticket=boot.encounter.Ticket;
                switch(phase)
                {
                    case 0:
                        Check(payment.DrawerOpen>.9f,"Drawer opens during collection");Render("Library/AnythingElse/payment-drawer.png");Later(1,1.15);break;
                    case 1:
                        Check(!payment.Busy && payment.DrawerOpen==0 && ticket.PaidCents==450 && service.CanPrepare && !service.CanServe && !service.Cup.gameObject.activeSelf,"Drawer closes and paid order awaits preparation");
                        Confirm("drip");Check(ticket.RefundDueCents==450 && !service.CanServe && !payment.CanCollect,"Changing paid drink requires refund before recollection");
                        payment.RefundPayment();Later(2,.55);break;
                    case 2:
                        Check(payment.Busy && payment.DrawerOpen>.9f && !payment.CanCollect,"Refund animation opens drawer and blocks new charge");Render("Library/AnythingElse/payment-refund.png");Later(3,1.15);break;
                    case 3:
                        Check(!payment.Busy && ticket.RefundDueCents==0 && !ticket.Paid && payment.CanCollect,"Refund settles before replacement payment");payment.CollectPayment();Later(4,1.7);break;
                    case 4:
                        Check(ticket.PaidCents==275 && !payment.Busy,"Replacement drip charged at menu price");Confirm("drip","left");Later(5,1);break;
                    case 5:
                        Check(ticket.RefundDueCents==275 && !customer.Departed,"Cancelling customer remains for refund");payment.RefundPayment();Later(6,1.7);break;
                    case 6:
                        Check(ticket.RefundDueCents==0 && !ticket.Paid && !payment.Busy,"Cancellation payment returned exactly once");
                        boot.encounter.RestartEncounter();Confirm("latte");payment.CollectPayment();boot.encounter.RestartEncounter();
                        Check(!payment.Busy && payment.DrawerOpen==0 && ticket.PaidCents==0 && ticket.RefundDueCents==0,"Restart clears an interrupted payment and closes drawer");
                        Render("Library/AnythingElse/payment-ready.png");File.AppendAllText(Result,"COMPLETE\n");Debug.Log("Payment and refund scene checks passed.");phase=-1;break;
                }
            }
            catch(Exception ex){phase=-1;Debug.LogError("Payment scene check failed: "+ex);}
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
