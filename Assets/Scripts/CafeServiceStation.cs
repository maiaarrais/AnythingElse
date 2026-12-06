using System.Collections.Generic;
using UnityEngine;
namespace AnythingElse
{
    public sealed class CafeServiceStation : MonoBehaviour
    {
        public TextMesh registerDisplay;
        CafeEncounter encounter;
        CafeCustomerPresence customer;
        Transform cup, grip, armPivot;
        TextMesh cupLabel;
        Vector3 pickup = new Vector3(.55f,1.035f,.70f);
        Vector3 startPoint;
        float handoffStarted;
        bool handingOver;
        string shownOrder = "";
        readonly List<Material> materials = new List<Material>();
        readonly List<Mesh> meshes = new List<Mesh>();
        public bool CanServe => encounter != null && encounter.Ticket.CanServe && !handingOver && (GetComponent<CafePayment>() == null || !GetComponent<CafePayment>().Busy);
        public Transform Cup => cup;
        public bool HandoffComplete { get; private set; }
        void Start()
        {
            encounter = GetComponent<CafeBootstrap>().encounter;
            customer = FindAnyObjectByType<CafeCustomerPresence>();
            BuildCup(); PrepareReceivingArm();
            encounter.Ticket.Changed += Refresh;
            encounter.Restarted += ResetStation;
            Refresh();
        }
        Material Mat(string name, Color color)
        {
            var mat = new Material(Shader.Find("Standard")); mat.name = name; mat.color = color;
            mat.SetFloat("_Glossiness", .2f); materials.Add(mat); return mat;
        }
        Transform Part(string name, PrimitiveType shape, Vector3 p, Vector3 s, Material mat)
        {
            var go = GameObject.CreatePrimitive(shape); go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(cup,false); go.transform.localPosition = p; go.transform.localScale = s;
            go.GetComponent<Renderer>().sharedMaterial = mat; return go.transform;
        }
        void BuildCup()
        {
            cup = new GameObject("Customer takeaway coffee").transform; cup.position = pickup;
            var paper = Mat("Takeaway warm ivory",new Color(.94f,.90f,.78f));
            var sleeve = Mat("Takeaway sage sleeve",new Color(.24f,.36f,.29f));
            var lid = Mat("Takeaway charcoal lid",new Color(.15f,.19f,.17f));
            const int sides = 40;
            var vertices = new Vector3[(sides+1)*2]; var triangles = new int[sides*6];
            for (int i=0;i<=sides;i++)
            {
                float a=i*Mathf.PI*2/sides;
                vertices[i]=new Vector3(Mathf.Cos(a)*.033f,0,Mathf.Sin(a)*.033f);
                vertices[i+sides+1]=new Vector3(Mathf.Cos(a)*.046f,.125f,Mathf.Sin(a)*.046f);
                if(i==sides)continue;
                int j=i*6; triangles[j]=i;triangles[j+1]=i+sides+1;triangles[j+2]=i+1;
                triangles[j+3]=i+1;triangles[j+4]=i+sides+1;triangles[j+5]=i+sides+2;
            }
            var mesh=new Mesh { name="Tapered takeaway cup" };mesh.vertices=vertices;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();meshes.Add(mesh);
            var body=new GameObject("Paper cup",typeof(MeshFilter),typeof(MeshRenderer));body.transform.SetParent(cup,false);
            body.GetComponent<MeshFilter>().sharedMesh=mesh;body.GetComponent<MeshRenderer>().sharedMaterial=paper;
            Part("Paper base",PrimitiveType.Cylinder,new Vector3(0,.003f,0),new Vector3(.066f,.003f,.066f),paper);
            Part("Sage sleeve",PrimitiveType.Cylinder,new Vector3(0,.063f,0),new Vector3(.083f,.026f,.083f),sleeve);
            Part("Coffee lid",PrimitiveType.Cylinder,new Vector3(0,.128f,0),new Vector3(.098f,.006f,.098f),lid);
            Part("Lid top",PrimitiveType.Cylinder,new Vector3(0,.137f,0),new Vector3(.085f,.005f,.085f),lid);
            var label=new GameObject("Drink and size label",typeof(TextMesh));label.transform.SetParent(cup,false);
            label.transform.localPosition=new Vector3(0,.067f,-.043f);
            cupLabel=label.GetComponent<TextMesh>();cupLabel.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            cupLabel.fontSize=64;cupLabel.characterSize=.002f;cupLabel.anchor=TextAnchor.MiddleCenter;cupLabel.alignment=TextAlignment.Center;
            cupLabel.color=new Color(.98f,.95f,.84f);label.GetComponent<MeshRenderer>().sharedMaterial=cupLabel.font.material;
            cup.gameObject.SetActive(false);
        }
        void PrepareReceivingArm()
        {
            if (customer == null) return;
            Renderer arm=null; Vector3 fingers=Vector3.zero;int fingerCount=0;
            foreach(var r in customer.GetComponentsInChildren<Renderer>())
            {
                if(r.name=="GEO_Arm_Hand_R") arm=r;
                if(r.name.Contains("Nail_Finger") && r.name.EndsWith("_R")){fingers+=r.bounds.center;fingerCount++;}
            }
            if(arm==null)return;
            float side=Mathf.Sign(Vector3.Dot(arm.bounds.center-customer.transform.position,customer.transform.right));
            armPivot=new GameObject("Receiving arm pivot").transform;
            armPivot.SetParent(customer.transform,false);
            armPivot.position=customer.transform.position+Vector3.up*1.245f+customer.transform.right*(side*.16f);
            armPivot.rotation=customer.transform.rotation;
            var parts=new List<Transform>();
            foreach(var r in customer.GetComponentsInChildren<Renderer>())
                if(r.name=="GEO_Arm_Hand_R" || (r.name.Contains("Nail_Finger") && r.name.EndsWith("_R"))
                    || (r.name.StartsWith("Fitted sleeve") && Mathf.Sign(Vector3.Dot(r.bounds.center-customer.transform.position,customer.transform.right))==side))parts.Add(r.transform);
            foreach(var t in parts)t.SetParent(armPivot,true);
            grip=new GameObject("Coffee receiving hand").transform;grip.SetParent(armPivot,false);
            grip.position=fingerCount>0?fingers/fingerCount:arm.bounds.center-Vector3.up*.15f;
        }
        void Refresh()
        {
            var t=encounter.Ticket;
            if(registerDisplay!=null)
                registerDisplay.text=t.RefundDueCents>0?"REFUND "+OrderTicket.Money(t.RefundDueCents)+"\nRETURN PAYMENT"
                    :t.Served?"ORDER SERVED\nPAID "+OrderTicket.Money(t.PaidCents)
                    :t.Outcome=="left"?"NO SALE\nORDER CANCELLED"
                    :t.Drink==""?"LITTLE CAFÉ\nREADY"
                    :t.Size.ToUpperInvariant()+" "+t.Drink.ToUpperInvariant()+"\n"+OrderTicket.Money(t.TotalCents)+(t.Paid?" • PAID":" • UNPAID");
            if(t.Served)return;
            bool ready=t.HasConfirmedOrder;
            cup.gameObject.SetActive(ready);
            if(!ready)return;
            string order=t.Drink+":"+t.Size;
            if(shownOrder!=order)
            {
                shownOrder=order;cupLabel.text=t.Drink.ToUpperInvariant()+"\n"+t.Size.ToUpperInvariant();
                cup.localScale=Vector3.one*(t.Size=="large"?1.28f:t.Size=="medium"?1.13f:1f);
            }
        }
        public void ServeCoffee()
        {
            if(!CanServe || customer==null || grip==null)return;
            if(!encounter.ServeCoffee())return;
            startPoint=cup.position;handoffStarted=Time.time;handingOver=true;HandoffComplete=false;
        }
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.E) && Cursor.lockState!=CursorLockMode.Locked && !GetComponent<CafeBootstrap>().VoiceSettingsOpen)ServeCoffee();
            if(!handingOver)return;
            float t=Mathf.Clamp01((Time.time-handoffStarted)/1.2f);
            float smooth=Mathf.SmoothStep(0,1,t);
            armPivot.localRotation=Quaternion.Euler(-80f*smooth,0,0);
            Vector3 destination=grip.position-Vector3.up*.06f+customer.transform.forward*.025f;
            cup.position=Vector3.Lerp(startPoint,destination,smooth)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.15f);
            if(t<1)return;
            handingOver=false;HandoffComplete=true;cup.SetParent(customer.transform,true);
            encounter.GetComponent<CustomerVoiceBridge>()?.NotifyCoffeeServed();
        }
        void ResetStation()
        {
            handingOver=false;HandoffComplete=false;shownOrder="";
            if(armPivot!=null)armPivot.localRotation=Quaternion.identity;
            if(cup!=null){cup.SetParent(null,true);cup.position=pickup;cup.rotation=Quaternion.identity;cup.gameObject.SetActive(false);}
        }
        void LateUpdate()
        {
            if(customer!=null && customer.Departed && cup!=null)cup.gameObject.SetActive(false);
        }
        void OnDestroy()
        {
            if(encounter!=null){encounter.Ticket.Changed-=Refresh;encounter.Restarted-=ResetStation;}
            if(cup!=null)Destroy(cup.gameObject);
            foreach(var mat in materials)Destroy(mat);foreach(var mesh in meshes)Destroy(mesh);
        }
    }
}
