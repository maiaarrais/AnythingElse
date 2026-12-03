using System;
namespace AnythingElse
{
    public sealed class TicketUpdate
    {
        public string drink = "";
        public string size = "";
        public string outcome = "open";
        public string evidence = "";
    }

    // Pure C#: suggestions and barista transcripts never write into this state.
    public sealed class OrderTicket
    {
        public string Drink { get; private set; } = "";
        public string Size { get; private set; } = "";
        public string Outcome { get; private set; } = "open";
        public string Evidence { get; private set; } = "";
        // An order can be amended after confirmation or an agreement to wait.
        // Only leaving closes this encounter.
        public bool Finished => Outcome == "left";
        public event Action Changed;
        public void Reset()
        {
            Drink = Size = Evidence = "";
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
            string outcome = (update.outcome ?? "").Trim().ToLowerInvariant();
            string evidence = (update.evidence ?? "").Trim();
            if (evidence.Length == 0 || evidence.Length > 500) { error = "Supply the customer's confirming words (1–500 characters)"; return false; }
            if (drink != "" && drink != "latte" && drink != "drip") { error = "Drink must be latte, drip, or empty"; return false; }
            if (size != "" && size != "small" && size != "medium" && size != "large") { error = "Unsupported size"; return false; }
            if (outcome != "open" && outcome != "accepted" && outcome != "waiting" && outcome != "left") { error = "Unsupported outcome"; return false; }
            if (drink == "" && size != "") { error = "A size needs a confirmed drink"; return false; }
            if (outcome == "accepted" && (drink == "" || size == "")) { error = "Ask for the missing drink or size before completing the ticket"; return false; }
            if (outcome == "waiting" && drink == "") { error = "Confirm a drink before agreeing to wait"; return false; }
            // A cancellation keeps the already confirmed order for the no-sale receipt.
            if (outcome == "left" && drink == "") { drink = Drink; size = Size; }
            // Complete snapshots replace prior details, including clearing an old size.
            if (Drink == drink && Size == size && Outcome == outcome && Evidence == evidence) return true;
            Drink = drink; Size = size; Outcome = outcome; Evidence = evidence;
            Changed?.Invoke();
            return true;
        }
        public string Display => (Drink == "" ? "____" : Drink.ToUpperInvariant() + (Drink == "drip" ? " COFFEE" : ""))
            + "\n\nSIZE: " + (Size == "" ? "____" : Size.ToUpperInvariant())
            + "\n\n" + (Outcome == "open" ? "ORDER IN PROGRESS" : Outcome == "accepted" ? "ORDER CONFIRMED" : Outcome == "waiting" ? "AGREED TO WAIT" : "CUSTOMER LEFT • NO SALE");
    }
}
