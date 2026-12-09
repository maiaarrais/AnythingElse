using System;
using System.Collections.Generic;
namespace AnythingElse
{
    public sealed class CustomerProfile
    {
        public string Id { get; }
        public string Name { get; }
        public string Label { get; }
        public string Personality { get; }
        public string Situation { get; }
        public string Drink { get; }
        public string Size { get; }
        public string Budget { get; }
        public string Temperature { get; }
        public string Milk { get; }
        public string Shirt { get; }
        public string Hair { get; }
        public CustomerProfile(string id,string name,string label,string personality,string situation,string drink,string size,string budget,string shirt,string hair,string temperature="hot",string milk="regular")
        { Id=id;Name=name;Label=label;Personality=personality;Situation=situation;Drink=drink;Size=size;Budget=budget;Shirt=shirt;Hair=hair;Temperature=temperature;Milk=milk; }
        public IReadOnlyDictionary<string,object> Variables() => new Dictionary<string,object>
        {
            ["customer_name"]=Name,["customer_personality"]=Personality,["customer_situation"]=Situation,
            ["preferred_drink"]=Drink,["preferred_size"]=Size,["customer_budget"]=Budget,["preferred_temperature"]=Temperature,["preferred_milk"]=Milk,["cafe_menu"]=CafeMenu.AgentMenu
        };
    }
    public static class CustomerProfiles
    {
        public static IReadOnlyList<CustomerProfile> All { get; } = Array.AsReadOnly(new[]
        {
            new CustomerProfile("rushed","Rae","Rushed commuter",
                "You are tired, impatient and embarrassed about being late. Be direct without being abusive. Speed matters, but you still make your own decisions.",
                "Work starts in about five minutes. You want caffeine and are weighing the stated wait against reaching work on time. Mention the deadline naturally.",
                "latte","small","You can spend up to $5.00.","6D8990","513B32","iced","nonfat"),
            new CustomerProfile("regular","Camille","Friendly regular",
                "You are warm, relaxed and familiar with the cafe. Brief friendly small talk is welcome. You are usually patient, but can still refuse an unsuitable offer.",
                "You have a quiet morning and want your usual coffee before sitting down to read. You are not late for work.",
                "drip","medium","You can spend up to $5.00.","9B6D52","342A27","hot","none"),
            new CustomerProfile("indecisive","Jules","Indecisive customer",
                "You are polite, unsure and careful with money. Ask a useful question before settling on a choice. You may change your mind when given relevant information, but do not loop endlessly.",
                "You are taking a study break. You like the idea of a latte but are comparing price and taste with drip coffee. There is no urgent deadline.",
                "latte","small","You have only $3.00 available; do not agree to buy a drink that costs more.","697C58","8B5839"),
            new CustomerProfile("particular","Noor","Particular customer",
                "You are composed, concise and particular about what you drink. Ask clear questions and prefer your original choice. A respectful explanation may persuade you, but agreeing to an alternative is never required.",
                "You want a cappuccino as a treat before a meeting in about fifteen minutes. You care more about the right drink than saving a little time.",
                "cappuccino","large","You can spend up to $6.00.","886B8A","29262C","hot","nonfat"),
            new CustomerProfile("unavailable","Alex","Wants matcha",
                "You are polite but particular about wanting matcha's grassy taste. Begin by requesting matcha, and let the barista explain availability before you consider another drink. A useful explanation of the available drinks and their prices may persuade you, but you may refuse it and leave. Do not always agree or wait for a magic phrase. After discussing one or two relevant offers, make a clear decision instead of looping.",
                "You came for matcha, which this cafe cannot make. Ask for it naturally and give the barista a chance to offer latte or drip coffee. Do not replace your request yourself before hearing their explanation. Only an alternative you actually accept can go on the ticket. If nothing suits you, cancel politely and leave without buying.",
                "matcha","medium","You can spend up to $5.00.","A17C4C","46392F","iced","regular")
        });
    }
}
