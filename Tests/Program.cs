using System;
using AnythingElse;
class Program
{
 static int checks;
 static void Check(bool value,string label) {if(!value)throw new Exception(label);checks++;}
 static TicketUpdate U(string drink,string size,string outcome,string evidence="Customer confirmation") => new TicketUpdate {drink=drink,size=size,outcome=outcome,evidence=evidence};
 static void Main()
 {
  var t=new OrderTicket();string error;
  Check(t.Drink=="" && t.Size=="","Fresh ticket contains no invented order");
  Check(t.Apply(U("latte","","open"),out error) && t.Size=="","Opening omits size");
  Check(!t.Apply(U("latte","","accepted"),out error) && !t.Finished,"Cannot complete without size");
  Check(!t.Apply(U("drip","small","accepted",""),out error) && t.Drink=="latte","Reject unsupported confirmation atomically");
  Check(t.Apply(U("latte","small","accepted"),out error) && !t.Finished,"Order confirmation still allows a later decision");
  Check(t.Apply(U("drip","","open","Actually, drip is fine."),out error) && t.Drink=="drip" && t.Size=="","Confirmed order can change without carrying over its size");
  Check(t.Apply(U("drip","small","waiting","A small drip; I can wait."),out error) && !t.Finished,"Agreement to wait remains amendable");
  Check(t.Apply(U("","","left","I have to leave."),out error) && t.Finished && t.Drink=="drip" && t.Size=="small" && t.Display.Contains("NO SALE"),"Departure replaces an earlier agreement and cancels the sale");
  Check(!t.Apply(U("latte","large","accepted"),out error) && t.Outcome=="left","Departed customer cannot reopen the ticket");
  t.Reset();Check(t.Drink=="" && t.Size=="" && !t.Finished,"Restart clears all choices");
  t.Apply(U("latte","medium","open"),out error);
  Check(t.Apply(U("drip","","open"),out error) && t.Size=="","Changed order can clear unconfirmed size");
  Check(t.Apply(U("drip","small","accepted"),out error) && t.Drink=="drip","Alternative produces different outcome");
  t.Reset();t.Apply(U("latte","medium","open"),out error);
  Check(t.Apply(U("drip","","open","Okay, drip coffee works."),out error) && t.Display.Contains("DRIP COFFEE") && t.Display.Contains("SIZE: ____") && !t.Finished,"Accepted alternative clears prior latte size until confirmed");
  Check(!t.Apply(U("drip","","accepted","Drip works."),out error) && !t.Finished && t.Size=="","Incomplete alternative cannot end encounter");
  Check(t.Apply(U("drip","small","accepted","Small, please."),out error) && t.Outcome=="accepted" && t.Drink=="drip","Follow-up size confirms changed order");
  t.Reset();Check(t.Apply(U("latte","","waiting"),out error) && t.Display.Contains("SIZE: ____"),"Wait does not invent size");
  t.Reset();Check(t.Apply(U("","","left"),out error) && t.Finished,"Leaving needs no invented drink");
  t.Reset();Check(!t.Apply(U("mocha","small","accepted"),out error) && t.Drink=="","Unsupported drink rejected");
  Console.WriteLine($"PASS: {checks} ticket invariants");
 }
}
