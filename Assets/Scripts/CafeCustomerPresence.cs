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
        bool departed;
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
            string next = encounter.Ticket.Outcome;
            if (next == outcome) return;
            outcome = next;
            changedAt = Time.time;
            Reaction = outcome == "left" ? "Leaving without a purchase"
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
            outcome = "open";
            Reaction = "At the counter";
        }
        void Update()
        {
            if (encounter == null || departed) return;
            float elapsed = Time.time - changedAt;
            if (outcome == "left")
            {
                // Let the farewell finish before moving the spatial voice away.
                if (elapsed < .75f || (voice != null && voice.CustomerIsSpeaking)) return;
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
                    encounter.Status = "Customer left without a purchase. Restart to meet another customer.";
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
