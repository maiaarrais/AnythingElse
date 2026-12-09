using System;
using System.Collections.Generic;
using System.Text;
namespace AnythingElse
{
    public sealed class CafeDrink
    {
        public string Id {get;}
        public string Name {get;}
        public int Small {get;}
        public bool Iced {get;}
        public bool MilkBased {get;}
        public CafeDrink(string id,string name,int small,bool iced,bool milkBased)
        {Id=id;Name=name;Small=small;Iced=iced;MilkBased=milkBased;}
    }
    // Single price/availability source for the ticket, menu board and agent session.
    public static class CafeMenu
    {
        public static IReadOnlyList<CafeDrink> Drinks {get;}=Array.AsReadOnly(new[]{
            new CafeDrink("latte","Latte",450,true,true),
            new CafeDrink("cappuccino","Cappuccino",425,false,true),
            new CafeDrink("americano","Americano",300,true,false),
            new CafeDrink("drip","Drip coffee",275,true,false),
            new CafeDrink("hot_chocolate","Hot chocolate",375,false,true)
        });
        public static CafeDrink Find(string id){foreach(var d in Drinks)if(d.Id==id)return d;return null;}
        public static string Name(string id)=>Find(id)?.Name??"";
        public static int Price(string drink,string size)
        {
            var d=Find(drink);if(d==null)return 0;
            return size=="small"?d.Small:size=="medium"?d.Small+50:size=="large"?d.Small+100:0;
        }
        public static bool ValidTemperature(string drink,string temperature)
        {var d=Find(drink);return d!=null && (temperature=="hot" || (temperature=="iced" && d.Iced));}
        public static bool ValidMilk(string drink,string milk)
        {var d=Find(drink);return d!=null && (milk=="regular" || milk=="nonfat" || (milk=="none" && !d.MilkBased));}
        public static bool Complete(string drink,string size,string temperature,string milk)=>Price(drink,size)>0 && ValidTemperature(drink,temperature) && ValidMilk(drink,milk);
        public static string MilkName(string milk)=>milk=="nonfat"?"Nonfat milk":milk=="regular"?"Regular milk":milk=="none"?"No milk":"Milk?";
        public static string TemperatureName(string temperature)=>temperature=="iced"?"Iced":temperature=="hot"?"Hot":"Hot or iced?";
        public static string AgentMenu
        {
            get
            {
                var s=new StringBuilder("Little Café menu. Prices are CAD; columns are small / medium / large.\n");
                foreach(var d in Drinks)s.Append(d.Id).Append(" (").Append(d.Name).Append("): ").Append(OrderTicket.Money(d.Small)).Append(" / ").Append(OrderTicket.Money(d.Small+50)).Append(" / ").Append(OrderTicket.Money(d.Small+100)).Append("; ").Append(d.Iced?"hot or iced":"hot only").Append("; ").Append(d.MilkBased?"regular or nonfat milk":"no milk, regular milk or nonfat milk").Append(".\n");
                s.Append("All drinks have small, medium and large sizes. Milk and iced options have no surcharge. No tax or tips are added. Matcha, tea, syrups, plant milks and other drinks are unavailable. Regular and nonfat are dairy milk; never call them dairy-free. A cappuccino has more foam than a latte; an americano is espresso with water; drip coffee is brewed coffee. Hot chocolate contains no coffee.");
                return s.ToString();
            }
        }
        public static string BoardText
        {
            get
            {
                var s=new StringBuilder("                  S       M       L\n");
                foreach(var d in Drinks)s.Append(d.Id=="hot_chocolate"?"HOT CHOC.":d.Name.ToUpperInvariant()).Append("   ").Append((d.Small/100m).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)).Append("   ").Append(((d.Small+50)/100m).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)).Append("   ").Append(((d.Small+100)/100m).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
                s.Append("\nREGULAR / NONFAT MILK\nICED: LATTE · AMERICANO · DRIP");return s.ToString();
            }
        }
    }
}
