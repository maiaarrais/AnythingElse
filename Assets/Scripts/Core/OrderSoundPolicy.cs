namespace AnythingElse
{
    public enum OrderSoundCue { None, Print, Cancel }

    // Sound follows confirmed ticket state; spoken keywords never trigger a sale.
    public sealed class OrderSoundPolicy
    {
        string printedOrder = "";
        bool cancelled;
        public void Reset() { printedOrder = ""; cancelled = false; }
        public OrderSoundCue Next(OrderTicket ticket)
        {
            if (ticket.Served) return OrderSoundCue.None;
            if (ticket.Outcome == "left")
            {
                if (cancelled) return OrderSoundCue.None;
                cancelled = true;
                return OrderSoundCue.Cancel;
            }
            if (ticket.Outcome != "accepted" || ticket.Drink == "" || ticket.Size == "")
                return OrderSoundCue.None;
            string order = ticket.Drink + ":" + ticket.Size;
            if (order == printedOrder) return OrderSoundCue.None;
            printedOrder = order;
            return OrderSoundCue.Print;
        }
    }
}
