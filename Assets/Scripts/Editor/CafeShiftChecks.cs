#if ANYTHING_ELSE_ELEVENLABS
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    // Offline integration of real arrival, refund hold, handoff, departure and day lifecycle.
    [InitializeOnLoad] internal static class CafeShiftChecks
    {
        const string Request="Library/AnythingElse/check-shift.request";
        const string Result="Library/AnythingElse/shift-checks.txt";
        static int phase;
        static double deadline,next;
        static CafeBootstrap boot;
        static CafeShiftController shift;
        static CafeCustomerPresence customer;
        static int previous=-1;
        static CafeShiftChecks(){EditorApplication.update+=Tick;}
        static void Check(bool ok,string label){File.AppendAllText(Result,(ok?"PASS ":"FAIL ")+label+"\n");if(!ok)throw new Exception(label);}
        static void Tick()
        {
            try
            {
                if(phase==0)
                {
                    if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
                    File.Delete(Request);File.WriteAllText(Result,"Daily shift scene checks — no network or microphone opened\n");
                    boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();shift=boot.Shift;
                    Check(shift!=null && shift.InPractice && !boot.GetComponent<CustomerVoiceBridge>().SessionActive,"Practice scene ready; no active conversation interrupted");
                    customer=UnityEngine.Object.FindAnyObjectByType<CafeCustomerPresence>();
                    shift.AutoConnectVoice=false;shift.dailyGoal=2;shift.minArrivalDelay=shift.maxArrivalDelay=.05f;
                    shift.StartDay();Check(customer.Arriving && shift.CustomerNumber==1,"Starting shift starts physical arrival");
                    deadline=EditorApplication.timeSinceStartup+80;phase=1;return;
                }
                if(!EditorApplication.isPlaying){phase=0;return;}
                var service=boot.GetComponent<CafeServiceStation>();
                if(service.CanServe)service.ServeCoffee();
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timed out at phase "+phase+": "+shift.Day.Phase+" / "+boot.encounter.Status);
                if(phase==1 && !customer.Arriving)
                {
                    Check(shift.CanTalk && !customer.Departed,"Customer reaches the counter before conversation");
                    previous=Index();
                    boot.encounter.ConfirmCustomerChoice(new TicketUpdate{temperature="hot",milk="regular",drink="latte",size="small",outcome="accepted",evidence="A small latte."});
                    boot.encounter.Ticket.TryPay(out _);
                    boot.encounter.ConfirmCustomerChoice(new TicketUpdate{temperature="hot",milk="regular",drink="latte",size="small",outcome="left",evidence="I need to leave."});
                    next=EditorApplication.timeSinceStartup+2;phase=2;return;
                }
                if(phase==2 && EditorApplication.timeSinceStartup>=next)
                {
                    Check(boot.encounter.Ticket.RefundDueCents==450 && !customer.Departed && shift.Day.CompletedVisits==0,"Refund due holds departure and daily accounting");
                    Check(boot.encounter.Ticket.TryRefund(out _,out _),"Refund settles before cancellation departure");phase=3;return;
                }
                if(phase==3 && shift.Day.Left==1)
                {
                    Check(shift.Day.Served==0 && !customer.gameObject.activeSelf,"Cancellation counts separately and customer hides during break");phase=4;return;
                }
                if(phase==4 && shift.CustomerNumber==2 && !customer.Arriving)
                {
                    Check(Index()!=previous,"Next visitor has a different personality");previous=Index();
                    Check(boot.encounter.Ticket.Drink=="" && boot.encounter.Ticket.PaidCents==0,"Automatic arrival starts a clean order and payment");
                    Serve("drip","medium");phase=5;return;
                }
                if(phase==5 && shift.Day.Served==1)
                {Check(shift.Day.Left==1 && !shift.Day.GoalReached,"First served visitor advances target; cancellation remains separate");phase=6;return;}
                if(phase==6 && shift.CustomerNumber==3 && !customer.Arriving)
                {Check(Index()!=previous,"No immediate repeat on another arrival");Serve("latte","small");phase=7;return;}
                if(phase==7 && shift.Day.GoalReached)
                {
                    Check(shift.Day.Phase==CafeDayPhase.Complete && shift.Day.Served==2 && shift.Day.Left==1 && !customer.gameObject.activeSelf,"Quota finishes only after last handoff and departure");
                    Check(!boot.GetComponent<CustomerVoiceBridge>().SessionActive,"No voice remains after completed shift");
                    shift.EnterPractice();Check(shift.InPractice && customer.gameObject.activeSelf && !customer.Departed && !customer.Arriving,"Practice restores customer and clears run");
                    Restore();File.AppendAllText(Result,"COMPLETE\n");Debug.Log("Daily shift scene checks passed.");phase=0;
                }
            }
            catch(Exception ex){if(shift!=null){shift.EndDay();shift.EnterPractice();Restore();}File.AppendAllText(Result,"ERROR "+ex+"\n");Debug.LogError("Shift check failed: "+ex);phase=0;}
        }
        static int Index(){for(int i=0;i<CustomerProfiles.All.Count;i++)if(CustomerProfiles.All[i]==boot.SelectedCustomer)return i;return -1;}
        static void Serve(string drink,string size)
        {
            boot.encounter.ConfirmCustomerChoice(new TicketUpdate{temperature="hot",milk="regular",drink=drink,size=size,outcome="accepted",evidence="A "+size+" "+drink+", please."});
            Check(boot.encounter.Ticket.TryPay(out _),"Visitor payment accepted");boot.GetComponent<CafeServiceStation>().PrepareCoffee();
        }
        static void Restore(){shift.dailyGoal=5;shift.minArrivalDelay=5;shift.maxArrivalDelay=15;shift.AutoConnectVoice=true;}
    }
}
#endif
