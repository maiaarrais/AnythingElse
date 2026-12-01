using System;
using UnityEngine;
namespace AnythingElse
{
    public sealed class CafeEncounter : MonoBehaviour
    {
        public OrderTicket Ticket { get; } = new OrderTicket();
        public string Status { get; set; } = "Ready at the counter";
        public string LastCustomer { get; set; } = "";
        public string LastBarista { get; set; } = "";
        public AudioClip doorbell;
        public AudioClip printer;
        AudioSource effects;
        public event Action Restarted;
        void Awake()
        {
            effects = gameObject.AddComponent<AudioSource>();
            Ticket.Changed += () => { if (printer != null) effects.PlayOneShot(printer, .5f); };
        }
        public void RestartEncounter()
        {
            Restarted?.Invoke();
            Ticket.Reset();
            LastCustomer = LastBarista = "";
            Status = "Say Bonjour, hi! when the voice session is ready.";
            if (doorbell != null) effects.PlayOneShot(doorbell, .4f);
        }
        public string ConfirmCustomerChoice(TicketUpdate update)
        {
            if (!Ticket.Apply(update, out string error)) return "Rejected: " + error;
            return Ticket.Display;
        }
    }
}
