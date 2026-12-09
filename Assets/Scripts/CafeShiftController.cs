using UnityEngine;
namespace AnythingElse
{
    public sealed class CafeShiftController : MonoBehaviour
    {
        public readonly CafeDay Day=new CafeDay();
        public int dailyGoal=5;
        public float minArrivalDelay=5f,maxArrivalDelay=15f;
        // Also supports offline scene checks and manual connection during development.
        public bool AutoConnectVoice {get;set;}=true;
        public int CustomerNumber {get;private set;}
        CafeBootstrap boot;
        CafeCustomerPresence customer;
        CustomerVoiceBridge voice;
        CustomerQueue queue;
        bool voiceAttempted;
        public bool Running=>Day.Running;
        public bool InPractice=>Day.Phase==CafeDayPhase.Practice;
        public bool CanTalk=>customer!=null && !customer.Leaving && (InPractice || (Day.Phase==CafeDayPhase.Serving && !customer.Arriving && !customer.Departed));
        void Awake()
        {
            boot=GetComponent<CafeBootstrap>();voice=GetComponent<CustomerVoiceBridge>();
            customer=Object.FindAnyObjectByType<CafeCustomerPresence>(FindObjectsInactive.Include);
        }
        public void StartDay()
        {
            if(Running || (voice!=null && (voice.SessionActive || voice.TestingMicrophone)))return;
            if(customer==null){boot.encounter.Status="No customer is available in the scene.";return;}
            Day.Start(dailyGoal);CustomerNumber=0;
            queue=new CustomerQueue(CustomerProfiles.All.Count,new System.Random());
            SpawnCustomer();
        }
        void SpawnCustomer()
        {
            CustomerNumber++;voiceAttempted=false;
            boot.SelectShiftCustomer(queue.Next());customer.BeginArrival();
            boot.encounter.Status=boot.SelectedCustomer.Name+" is approaching the counter.";
        }
        void Update()
        {
            if(!Running || customer==null)return;
            if(Day.Phase==CafeDayPhase.BetweenCustomers)
            {
                if(Day.Arrive(Time.unscaledTime))SpawnCustomer();
                else boot.encounter.Status="Next customer in "+Mathf.CeilToInt(Mathf.Max(0,Day.NextArrivalAt-Time.unscaledTime))+" seconds.";
                return;
            }
            if(customer.Departed)
            {
                // Presence waits for refunds and handoff; keep accounting guarded independently.
                var payment=GetComponent<CafePayment>();var service=GetComponent<CafeServiceStation>();
                if(boot.encounter.Ticket.RefundDueCents!=0 || (payment!=null && payment.Busy) || (boot.encounter.Ticket.Served && service!=null && !service.HandoffComplete))return;
                if(voice!=null && voice.SessionActive)return;
                float lower=Mathf.Max(0,minArrivalDelay);
                float delay=Random.Range(lower,Mathf.Max(lower,maxArrivalDelay));
                if(!Day.FinishVisit(Time.unscaledTime,boot.encounter.Ticket.Served,delay))return;
                customer.HideForBreak();
                boot.encounter.Status=Day.GoalReached?"Shift complete — daily target reached!":"Customer finished. The next customer will arrive shortly.";
                return;
            }
            if(customer.Arriving)return;
            if(!voiceAttempted)
            {
                voiceAttempted=true;
                if(AutoConnectVoice)boot.ConnectCustomerVoice(false);
                else boot.encounter.Status=boot.SelectedCustomer.Name+" is ready at the counter.";
            }
        }
        public void RestartCustomer()
        {
            if(Day.Phase!=CafeDayPhase.Serving || customer==null || customer.Arriving)return;
            boot.encounter.RestartEncounter();voiceAttempted=false;
        }
        public void EndDay()
        {
            if(!Running)return;
            voice?.StopVoice();Day.End();customer?.HideForBreak();
            boot.encounter.Status="Shift ended. Served "+Day.Served+" of "+Day.Goal+"; "+Day.Left+" left without buying.";
        }
        public void EnterPractice()
        {
            if(Running)return;
            Day.Practice();CustomerNumber=0;boot.SelectShiftCustomer(0);customer?.ShowForPractice();
        }
    }
}
