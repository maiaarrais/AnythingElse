using System;
namespace AnythingElse
{
    public sealed class CustomerReflection
    {
        public string Name {get;private set;}
        public string Priority {get;private set;}
        public string Result {get;private set;}
        public string Order {get;private set;}
        public string Before {get;private set;}
        public string After {get;private set;}
        public static CustomerReflection Capture(CustomerProfile profile,OrderTicket ticket,string before,string after)
        {
            if(profile==null || ticket==null || !ticket.Finished || ticket.RefundDueCents!=0)throw new InvalidOperationException("Finish service or cancellation and resolve refunds before reflecting.");
            return new CustomerReflection{
                Name=profile.Name,Priority=Focus(profile.Id),Result=ticket.Served?"Served and paid":"Left without buying",Order=ticket.Description,
                Before=string.IsNullOrWhiteSpace(before)?ticket.Evidence:before,
                After=string.IsNullOrWhiteSpace(after)?"No closing reply captured.":after};
        }
        static string Focus(string id)=>id=="rushed"?"Time and clear expectations":id=="regular"?"Friendly, attentive service":id=="indecisive"?"Price and helpful clarification":id=="particular"?"Order accuracy and preferences":"Availability and suitable alternatives";
    }
}
