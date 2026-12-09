using System;
namespace AnythingElse
{
    public sealed class TicketUpdate
    {
        public string drink = "";
        public string size = "";
        public string temperature = "";
        public string milk = "";
        public string outcome = "open";
        public string evidence = "";
    }

    // Pure C#: suggestions and barista transcripts never write into this state.
    public sealed class OrderTicket
    {
        public string Drink { get; private set; } = "";
        public string Size { get; private set; } = "";
        public string Temperature { get; private set; } = "";
        public string Milk { get; private set; } = "";
        public string Outcome { get; private set; } = "open";
        public string Evidence { get; private set; } = "";
        // An order can be amended after confirmation or an agreement to wait.
        // Leaving or handing over the confirmed drink closes this encounter.
        public bool Served { get; private set; }
        public bool Finished => Outcome == "left" || Served;
        public int PaidCents { get; private set; }
        public int RefundDueCents { get; private set; }
        public bool Paid => PaidCents > 0;
        public int TotalCents => CafeMenu.Price(Drink,Size);
        public string OrderKey => Drink+":"+Size+":"+Temperature+":"+Milk;
        public bool DetailsComplete => CafeMenu.Complete(Drink,Size,Temperature,Milk);
        public string Description => (Size==""?"":Size+" ")+(Temperature==""?"":Temperature+" ")+CafeMenu.Name(Drink)+(Milk==""?"":" · "+CafeMenu.MilkName(Milk));
        public static string Money(int cents) => "$" + (cents / 100m).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        public bool HasConfirmedOrder => !Finished && (Outcome == "accepted" || Outcome == "waiting") && DetailsComplete;
        public bool CanPay => HasConfirmedOrder && !Paid && RefundDueCents == 0;
        public bool CanServe => HasConfirmedOrder && Paid && RefundDueCents == 0;
        public bool TryPay(out string error)
        {
            error = "";
            if (!CanPay) { error = "Confirm the order and resolve any refund before collecting payment. A paid order cannot be charged twice."; return false; }
            PaidCents = TotalCents; Changed?.Invoke(); return true;
        }
        public bool TryRefund(out int returnedCents, out string error)
        {
            returnedCents = 0; error = "";
            if (RefundDueCents == 0) { error = "No payment is awaiting a refund."; return false; }
            returnedCents = RefundDueCents; RefundDueCents = 0; Changed?.Invoke(); return true;
        }
        public bool TryServe(out string error)
        {
            error = "";
            if (!CanServe) { error = "Confirm a drink and size and collect payment before serving. Cancelled or served orders cannot be served."; return false; }
            Served = true;
            Changed?.Invoke();
            return true;
        }
        public event Action Changed;
        public void Reset()
        {
            PaidCents = RefundDueCents = 0;
            Served = false;
            Drink = Size = Temperature = Milk = Evidence = "";
            Outcome = "open";
            Changed?.Invoke();
        }
        public bool Apply(TicketUpdate update, out string error)
        {
            error = "";
            if (update == null) { error = "Missing update"; return false; }
            if (Finished) { error = "Encounter ended; restart first"; return false; }
            string drink = (update.drink ?? "").Trim().ToLowerInvariant();
            string size = (update.size ?? "").Trim().ToLowerInvariant();
            string temperature = (update.temperature ?? "").Trim().ToLowerInvariant();
            string milk = (update.milk ?? "").Trim().ToLowerInvariant();
            string outcome = (update.outcome ?? "").Trim().ToLowerInvariant();
            string evidence = (update.evidence ?? "").Trim();
            if (evidence.Length == 0 || evidence.Length > 500) { error = "Supply the customer's confirming words (1–500 characters)"; return false; }
            if (drink != "" && CafeMenu.Find(drink)==null) { error = "Unsupported drink; choose a menu drink or leave the ticket blank"; return false; }
            if (size != "" && size != "small" && size != "medium" && size != "large") { error = "Unsupported size"; return false; }
            if (outcome != "open" && outcome != "accepted" && outcome != "waiting" && outcome != "left") { error = "Unsupported outcome"; return false; }
            if (drink == "" && (size!="" || temperature!="" || milk!="")) { error = "Options need a chosen menu drink"; return false; }
            if (temperature!="" && !CafeMenu.ValidTemperature(drink,temperature)) { error = "Temperature unavailable for this drink"; return false; }
            if (milk!="" && !CafeMenu.ValidMilk(drink,milk)) { error = "Milk option unavailable for this drink"; return false; }
            if (outcome == "accepted" && !CafeMenu.Complete(drink,size,temperature,milk)) { error = "Confirm the missing drink, size, temperature or milk before payment; send unknown details as empty strings with outcome open"; return false; }
            if (outcome == "waiting" && drink == "") { error = "Confirm a drink before agreeing to wait"; return false; }
            // A cancellation keeps the already confirmed order for the no-sale receipt.
            if (outcome == "left" && drink == "") { drink = Drink; size = Size; temperature = Temperature; milk = Milk; }
            // Complete snapshots replace prior details, including clearing an old size.
            if (Drink == drink && Size == size && Temperature == temperature && Milk == milk && Outcome == outcome && Evidence == evidence) return true;
            // Keep customer choices amendable: return a paid order's cash before recharging.
            if (Paid && (Drink != drink || Size != size || Temperature != temperature || Milk != milk || outcome == "left"))
            {
                RefundDueCents += PaidCents;
                PaidCents = 0;
            }
            Drink = drink; Size = size; Temperature = temperature; Milk = milk; Outcome = outcome; Evidence = evidence;
            Changed?.Invoke();
            return true;
        }
        public string PaymentDisplay => RefundDueCents > 0 ? "REFUND DUE " + Money(RefundDueCents)
            : Paid ? "PAID " + Money(PaidCents) : Drink == "" ? "" : Outcome == "left" ? "NO PAYMENT COLLECTED" : "PAYMENT DUE";
        public string Display => (Drink==""?"____":CafeMenu.Name(Drink).ToUpperInvariant())
            + "\nSIZE: "+(Size==""?"____":Size.ToUpperInvariant())
            + "\n"+CafeMenu.TemperatureName(Temperature)+" · "+CafeMenu.MilkName(Milk)
            + "\nTOTAL: "+(TotalCents==0?"____":Money(TotalCents))
            + "\n\n"+(Served?"SERVED • THANK YOU":Outcome=="open"?"ORDER IN PROGRESS":Outcome=="accepted"?"ORDER CONFIRMED":Outcome=="waiting"?"AGREED TO WAIT":"CUSTOMER LEFT • NO SALE")
            + "\n"+PaymentDisplay;
    }
}
