using UnityEngine;
namespace AnythingElse
{
    // Optional, local reflection using actual customer words, without grading the player or inventing emotions.
    public sealed class CafeLearningReview : MonoBehaviour
    {
        CafeBootstrap boot;
        string before="",after="";
        bool completed;
        public CustomerReflection LastReview {get;private set;}
        void Awake(){boot=GetComponent<CafeBootstrap>();boot.encounter.Restarted+=ResetCurrent;}
        void ResetCurrent(){before=after="";completed=false;}
        public void ObserveReply(string reply)
        {
            if(completed || string.IsNullOrWhiteSpace(reply))return;
            if(boot.encounter.Ticket.Served || boot.encounter.Ticket.Outcome=="left")after=reply;
            else if(before=="")before=reply;
        }
        public void Complete()
        {
            if(completed)return;
            LastReview=CustomerReflection.Capture(boot.SelectedCustomer,boot.encounter.Ticket,before,after);completed=true;
        }
        void OnDestroy(){if(boot!=null && boot.encounter!=null)boot.encounter.Restarted-=ResetCurrent;}
    }
}
