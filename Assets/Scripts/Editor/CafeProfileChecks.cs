using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    [InitializeOnLoad] internal static class CafeProfileChecks
    {
        const string Request="Library/AnythingElse/check-profiles.request";
        const string Result="Library/AnythingElse/profile-checks.txt";
        static CafeProfileChecks(){EditorApplication.update+=Tick;}
        static void Check(bool ok,string label){File.AppendAllText(Result,(ok?"PASS ":"FAIL ")+label+"\n");if(!ok)throw new InvalidOperationException(label);}
        static void Tick()
        {
            if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
            File.Delete(Request);File.WriteAllText(Result,"Customer profile integration checks\n");
            try
            {
                var boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();
                Check(boot!=null&&!boot.GetComponent<CustomerVoiceBridge>().SessionActive,"No live conversation interrupted");
                var customer=UnityEngine.Object.FindAnyObjectByType<CafeCustomerPresence>();
                Check(customer.GetComponent<CafeCustomerStyle>()!=null,"Customer palette controller attached");
                for(int i=0;i<CustomerProfiles.All.Count;i++)
                {
                    boot.encounter.ConfirmCustomerChoice(new TicketUpdate{temperature="hot",milk="regular",drink="latte",size="small",outcome="accepted",evidence="A small latte."});
                    boot.encounter.Ticket.TryPay(out _);
                    boot.ChooseCustomer(i);
                    var profile=CustomerProfiles.All[i];
                    Check(boot.SelectedCustomer==profile,profile.Name+" selection reaches conversation profile");
                    Check(boot.encounter.Ticket.Drink==""&&boot.encounter.Ticket.PaidCents==0&&!customer.Departed,profile.Name+" starts with clean encounter");
                    bool shirt=false,hair=false;
                    ColorUtility.TryParseHtmlString("#"+profile.Shirt,out var shirtColor);
                    ColorUtility.TryParseHtmlString("#"+profile.Hair,out var hairColor);
                    foreach(var r in customer.GetComponentsInChildren<Renderer>())
                    {
                        if(r.name.Contains("Shirt"))foreach(var m in r.sharedMaterials)shirt|=m!=null&&Same(m.color,shirtColor);
                        if(r.name.Contains("Hair"))foreach(var m in r.sharedMaterials)hair|=m!=null&&Same(m.color,hairColor);
                    }
                    Check(shirt&&hair,profile.Name+" clothing and hair palette applied");
                }
                boot.ChooseCustomer(0);File.AppendAllText(Result,"COMPLETE\n");Debug.Log("Customer profile checks passed.");
            }
            catch(Exception ex){Debug.LogError("Profile check failed: "+ex);}
        }
        static bool Same(Color a,Color b)=>Mathf.Abs(a.r-b.r)<.01f&&Mathf.Abs(a.g-b.g)<.01f&&Mathf.Abs(a.b-b.b)<.01f;
    }
}
