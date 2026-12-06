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
        public AudioClip cancellation;
        AudioSource effects;
        readonly OrderSoundPolicy soundPolicy = new OrderSoundPolicy();
        public event Action Restarted;
        void Awake()
        {
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            effects.spatialBlend = 0;
            if (doorbell == null) doorbell = Resources.Load<AudioClip>("CafeAudio/Doorbell");
            if (printer == null) printer = Resources.Load<AudioClip>("CafeAudio/PrinterConfirmed");
            if (cancellation == null) cancellation = Resources.Load<AudioClip>("CafeAudio/OrderCancelled");
            Ticket.Changed += OnTicketChanged;
        }
        public void RestartEncounter()
        {
            Restarted?.Invoke();
            effects.Stop();
            soundPolicy.Reset();
            Ticket.Reset();
            LastCustomer = LastBarista = "";
            Status = "Start voice to meet the customer.";
            if (doorbell != null) effects.PlayOneShot(doorbell, .4f);
        }
        void OnTicketChanged()
        {
            var cue = soundPolicy.Next(Ticket);
            if (cue == OrderSoundCue.Print && printer != null)
                effects.PlayOneShot(printer, .35f);
            else if (cue == OrderSoundCue.Cancel)
            {
                effects.Stop();
                if (cancellation != null) effects.PlayOneShot(cancellation, .3f);
            }
        }
        void OnDestroy() => Ticket.Changed -= OnTicketChanged;
        public bool ServeCoffee()
        {
            if (!Ticket.TryServe(out string error)) { Status = error; return false; }
            Status = "Handing over the " + Ticket.Size + " " + Ticket.Drink + "…";
            return true;
        }
        public string ConfirmCustomerChoice(TicketUpdate update)
        {
            if (!Ticket.Apply(update, out string error)) return "Rejected: " + error;
            return Ticket.Display;
        }
    }
}
