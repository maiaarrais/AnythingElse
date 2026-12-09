using UnityEngine;
namespace AnythingElse
{
    // The agent chooses; the scene follows confirmed tool updates, not spoken keywords.
    public sealed class CafeCustomerPresence : MonoBehaviour
    {
        Vector3 counterPosition;
        Quaternion counterRotation;
        CafeEncounter encounter;
        CustomerVoiceBridge voice;
        Renderer[] appearance;
        bool[] visibleAtStart;
        string outcome = "open";
        float changedAt;
        readonly DepartureGate departure = new DepartureGate();
        bool departed;
        public bool Arriving { get; private set; }
        public bool Departed => departed;
        public bool Leaving => departure.Leaving;
        public string Reaction { get; private set; } = "At the counter";
        void Start()
        {
            counterPosition = transform.position;
            counterRotation = transform.rotation;
            appearance = GetComponentsInChildren<Renderer>();
            visibleAtStart = new bool[appearance.Length];
            for (int i = 0; i < appearance.Length; i++) visibleAtStart[i] = appearance[i].enabled;
            var boot = Object.FindAnyObjectByType<CafeBootstrap>();
            if (boot == null || boot.encounter == null) return;
            encounter = boot.encounter;
            voice = boot.GetComponent<CustomerVoiceBridge>();
            encounter.Ticket.Changed += React;
            encounter.Restarted += ResetPresence;
            React();
        }
        void React()
        {
            string next = encounter.Ticket.Served ? "served" : encounter.Ticket.Outcome;
            if (next == outcome) return;
            outcome = next;
            changedAt = Time.time;
            departure.Reset();
            Reaction = outcome == "served" ? "Receiving the coffee" : outcome == "left" ? "Leaving without a purchase"
                : outcome == "waiting" ? "Waiting beside the counter"
                : outcome == "accepted" ? "Order confirmed at the counter" : "Discussing the order";
        }
        void ResetPresence()
        {
            transform.SetPositionAndRotation(counterPosition, counterRotation);
            if (departed)
                for (int i = 0; i < appearance.Length; i++)
                    if (appearance[i] != null) appearance[i].enabled = visibleAtStart[i];
            departed = false;
            Arriving = false;
            departure.Reset();
            outcome = "open";
            Reaction = "At the counter";
        }
        public void BeginArrival()
        {
            ResetPresence();gameObject.SetActive(true);
            transform.position=counterPosition+new Vector3(-3.5f,0,3.8f);
            Arriving=true;Reaction="Approaching the counter";
        }
        public void HideForBreak(){Arriving=false;gameObject.SetActive(false);}
        public void ShowForPractice(){ResetPresence();gameObject.SetActive(true);}
        void Update()
        {
            if (encounter == null || departed) return;
            if(Arriving)
            {
                var direction=counterPosition-transform.position;
                transform.position=Vector3.MoveTowards(transform.position,counterPosition,Time.deltaTime*1.45f);
                if(direction.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),Time.deltaTime*5);
                if((transform.position-counterPosition).sqrMagnitude<.01f){Arriving=false;transform.SetPositionAndRotation(counterPosition,counterRotation);Reaction="At the counter";}
                return;
            }
            float elapsed = Time.time - changedAt;
            if (outcome == "left" || outcome == "served")
            {
                var payment = encounter.GetComponent<CafePayment>();
                var service = encounter.GetComponent<CafeServiceStation>();
                bool ready = encounter.Ticket.RefundDueCents == 0 && (payment == null || !payment.Busy)
                    && (outcome != "served" || service == null || service.HandoffComplete);
                if (!departure.ShouldLeave(Time.unscaledTime, ready, voice != null && voice.CustomerIsSpeaking)) return;
                // A completed farewell is the end of the conversation, not another listening window on the walk out.
                encounter.GetComponent<CafeLearningReview>()?.Complete();
                if(voice!=null && voice.SessionActive)voice.StopVoice();
                encounter.Status=outcome=="served"?"Customer is leaving with the coffee.":"Customer is leaving without buying.";
                Reaction = outcome == "served" ? "Leaving with the coffee" : "Leaving without a purchase";
                var exit = counterPosition + new Vector3(-3.5f, 0, 3.8f);
                var direction = exit - transform.position;
                transform.position = Vector3.MoveTowards(transform.position, exit, Time.deltaTime * 1.45f);
                if (direction.sqrMagnitude > .01f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5);
                if ((transform.position - exit).sqrMagnitude < .01f)
                {
                    // Hide outside the playable counter view; restart restores the same customer.
                    foreach (var r in appearance) if (r != null && r.enabled) r.enabled = false;
                    departed = true;
                    if (voice != null) voice.StopVoice();
                    encounter.Status = outcome == "served" ? "Coffee served. Customer left with the order. Restart for another customer."
                        : "Customer left without a purchase. Restart to meet another customer.";
                }
                return;
            }
            var destination = outcome == "waiting" ? counterPosition + new Vector3(1.05f, 0, .6f) : counterPosition;
            transform.position = Vector3.MoveTowards(transform.position, destination, Time.deltaTime * 1.1f);
            float nod = outcome == "accepted" && elapsed < 1.2f ? Mathf.Sin(elapsed / 1.2f * Mathf.PI) * 4f : 0;
            transform.rotation = counterRotation * Quaternion.Euler(nod, Mathf.Sin(Time.time * .65f) * .8f, Mathf.Sin(Time.time * .8f) * .3f);
        }
        void OnDestroy()
        {
            if (encounter == null) return;
            encounter.Ticket.Changed -= React;
            encounter.Restarted -= ResetPresence;
        }
    }
}
