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
  Check(t.Apply(U("latte","small","accepted"),out error) && t.Finished,"Clarification produces latte outcome");
  Check(!t.Apply(U("drip","large","accepted"),out error) && t.Drink=="latte","Terminal ticket is stable");
  t.Reset();Check(t.Drink=="" && t.Size=="" && !t.Finished,"Restart clears all choices");
  t.Apply(U("latte","medium","open"),out error);
  Check(t.Apply(U("drip","","open"),out error) && t.Size=="","Changed order can clear unconfirmed size");
  Check(t.Apply(U("drip","small","accepted"),out error) && t.Drink=="drip","Alternative produces different outcome");
  t.Reset();Check(t.Apply(U("latte","","waiting"),out error) && t.Display.Contains("SIZE: ____"),"Wait does not invent size");
  t.Reset();Check(t.Apply(U("","","left"),out error) && t.Finished,"Leaving needs no invented drink");
  t.Reset();Check(!t.Apply(U("mocha","small","accepted"),out error) && t.Drink=="","Unsupported drink rejected");
  Console.WriteLine($"PASS: {checks} ticket invariants");
 }
}
