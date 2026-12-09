using System.Collections.Generic;
using UnityEngine;
namespace AnythingElse
{
    public sealed class CafeServiceStation : MonoBehaviour
    {
        public TextMesh registerDisplay;
        CafeEncounter encounter;
        CafeCustomerPresence customer;
        Transform cup, grip, armPivot, hotLid, hotTop, icedLid, straw;
        Transform hotBody, coldBody;
        Material drinkMaterial;
        TextMesh cupLabel;
        Vector3 pickup = new Vector3(.55f,1.035f,.70f);
        Vector3 startPoint;
        float handoffStarted;
        bool handingOver;
        float preparationStarted;
        string preparationOrder="";
        public bool Preparing {get;private set;}
        public bool CoffeeReady {get;private set;}
        public bool CanPrepare => encounter!=null && encounter.Ticket.CanServe && !Preparing && !CoffeeReady && !handingOver && (GetComponent<CafePayment>()==null || !GetComponent<CafePayment>().Busy);
        string shownOrder = "";
        readonly List<Material> materials = new List<Material>();
        readonly List<Mesh> meshes = new List<Mesh>();
        public bool CanServe => encounter != null && encounter.Ticket.CanServe && CoffeeReady && !handingOver && (GetComponent<CafePayment>() == null || !GetComponent<CafePayment>().Busy);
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
        // Revolved profiles keep each sleeve, rim and lid fitted to the cup taper.
        Transform Turned(string name, Material material, params Vector2[] profile)
        {
            const int sides=64;
            var vertices=new Vector3[profile.Length*(sides+1)];
            var uv=new Vector2[vertices.Length];var triangles=new int[(profile.Length-1)*sides*6];
            for(int row=0;row<profile.Length;row++)for(int i=0;i<=sides;i++)
            {
                float angle=2*Mathf.PI*i/sides;int k=row*(sides+1)+i;
                vertices[k]=new Vector3(Mathf.Cos(angle)*profile[row].y,profile[row].x,Mathf.Sin(angle)*profile[row].y);
                uv[k]=new Vector2((float)i/sides,(float)row/(profile.Length-1));
                if(row==profile.Length-1 || i==sides)continue;
                int j=(row*sides+i)*6,n=k+sides+1;
                triangles[j]=k;triangles[j+1]=n;triangles[j+2]=k+1;
                triangles[j+3]=k+1;triangles[j+4]=n;triangles[j+5]=n+1;
            }
            var mesh=new Mesh{name=name};mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();meshes.Add(mesh);
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(cup,false);
            go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=material;
            return go.transform;
        }
        static Vector2 Ring(float height,float radius)=>new Vector2(height,radius);
        Material Clear(string name,Color color)
        {
            var mat=Mat(name,color);mat.SetFloat("_Mode",3);
            mat.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite",0);mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");mat.renderQueue=3000;
            mat.SetFloat("_Glossiness",.65f);return mat;
        }
        void BuildCup()
        {
            cup=new GameObject("Customer takeaway coffee").transform;cup.position=pickup;
            var paper=Mat("Warm cream paper",new Color(.96f,.91f,.81f));
            var sage=Mat("Little café sage",new Color(.30f,.43f,.34f));
            var lid=Mat("Cream molded lid",new Color(.91f,.85f,.72f));
            var glass=Clear("Clear iced cup",new Color(.86f,.96f,.96f,.18f));
            var ice=Clear("Frosted ice",new Color(.83f,.95f,.96f,.65f));
            hotBody=Turned("Paper cup",paper,Ring(0,0),Ring(0,.031f),Ring(.003f,.033f),Ring(.119f,.046f),Ring(.124f,.0465f),Ring(.126f,.045f),Ring(.126f,0));
            var sleeve=Turned("Sage sleeve",sage,Ring(.035f,.0378f),Ring(.037f,.0388f),Ring(.082f,.0438f),Ring(.085f,.0434f));sleeve.SetParent(hotBody,false);
            hotLid=Turned("Coffee lid",lid,Ring(.124f,0),Ring(.124f,.047f),Ring(.126f,.049f),Ring(.130f,.049f),Ring(.132f,.047f),Ring(.133f,.044f),Ring(.140f,.042f),Ring(.142f,.039f),Ring(.142f,0));
            hotTop=Part("Lid top",PrimitiveType.Cube,new Vector3(0,.1425f,-.029f),new Vector3(.015f,.001f,.004f),sage);
            coldBody=Turned("Clear iced cup",glass,Ring(0,0),Ring(0,.032f),Ring(.004f,.034f),Ring(.137f,.049f),Ring(.141f,.0495f),Ring(.143f,.048f));
            drinkMaterial=Mat("Iced drink",new Color(.68f,.43f,.24f));
            var liquid=Turned("Drink inside cup",drinkMaterial,Ring(.006f,0),Ring(.006f,.032f),Ring(.122f,.046f),Ring(.122f,0));liquid.SetParent(coldBody,false);
            for(int i=0;i<4;i++)
            {
                float angle=i*Mathf.PI*2/4;
                var cube=Part("Ice cube "+(i+1),PrimitiveType.Cube,new Vector3(Mathf.Cos(angle)*.025f,.126f+(i%2)*.005f,Mathf.Sin(angle)*.025f),new Vector3(.015f,.011f,.014f),ice);
                cube.localRotation=Quaternion.Euler(8+i*7,i*43,12);cube.SetParent(coldBody,false);
            }
            // A narrow fitted band leaves the iced drink visible above and below it.
            var band=Turned("Iced café band",sage,Ring(.044f,.0397f),Ring(.046f,.0402f),Ring(.078f,.0438f),Ring(.080f,.0436f));band.SetParent(coldBody,false);
            icedLid=Turned("Iced cup lid",glass,Ring(.140f,0),Ring(.140f,.049f),Ring(.142f,.051f),Ring(.146f,.051f),Ring(.148f,.048f),Ring(.148f,0));
            straw=Part("Iced drink straw",PrimitiveType.Cylinder,new Vector3(.018f,.155f,0),new Vector3(.005f,.055f,.005f),Mat("Paper straw",new Color(.91f,.72f,.55f)));
            straw.localRotation=Quaternion.Euler(0,0,-7);
            var label=new GameObject("Drink and size label",typeof(TextMesh));label.transform.SetParent(cup,false);
            label.transform.localPosition=new Vector3(0,.062f,-.0443f);
            cupLabel=label.GetComponent<TextMesh>();cupLabel.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            cupLabel.fontSize=96;cupLabel.characterSize=.0015f;cupLabel.anchor=TextAnchor.MiddleCenter;cupLabel.alignment=TextAlignment.Center;
            cupLabel.text="little\ncafé";cupLabel.lineSpacing=.8f;cupLabel.color=new Color(1f,.95f,.84f);
            label.GetComponent<MeshRenderer>().sharedMaterial=cupLabel.font.material;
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
            if(!t.Served && (!t.CanServe || preparationOrder!=t.OrderKey))
            {Preparing=false;CoffeeReady=false;preparationOrder="";}
            if(registerDisplay!=null)
                registerDisplay.text=t.RefundDueCents>0?"REFUND "+OrderTicket.Money(t.RefundDueCents)+"\nRETURN PAYMENT"
                    :t.Served?"ORDER SERVED\nPAID "+OrderTicket.Money(t.PaidCents)
                    :t.Outcome=="left"?"NO SALE\nORDER CANCELLED"
                    :t.Drink==""?"LITTLE CAFÉ\nREADY"
                    :t.Size.ToUpperInvariant()+" "+CafeMenu.Name(t.Drink).ToUpperInvariant()+"\n"+OrderTicket.Money(t.TotalCents)+(Preparing?" • PREPARING":CoffeeReady?" • READY":t.Paid?" • PAID":" • UNPAID");
            if(t.Served)return;
            bool ready=CoffeeReady && t.CanServe;
            cup.gameObject.SetActive(ready);
            if(!ready)return;
            string order=t.OrderKey;
            if(shownOrder!=order)
            {
                shownOrder=order;
                bool iced=t.Temperature=="iced";hotLid.gameObject.SetActive(!iced);hotTop.gameObject.SetActive(!iced);icedLid.gameObject.SetActive(iced);straw.gameObject.SetActive(iced);
                hotBody.gameObject.SetActive(!iced);coldBody.gameObject.SetActive(iced);
                drinkMaterial.color=t.Drink=="latte"?new Color(.70f,.48f,.29f):new Color(.24f,.105f,.045f);
                cup.localScale=Vector3.one*(t.Size=="large"?1.28f:t.Size=="medium"?1.13f:1f);
            }
        }
        public void PrepareCoffee()
        {
            if(!CanPrepare)return;
            preparationOrder=encounter.Ticket.OrderKey;preparationStarted=Time.unscaledTime;
            Preparing=true;CoffeeReady=false;Refresh();
            encounter.GetComponent<CustomerVoiceBridge>()?.NotifyCoffeePreparation(false);
        }
        public void ServeCoffee()
        {
            if(!CanServe || customer==null || grip==null)return;
            if(!encounter.ServeCoffee())return;
            startPoint=cup.position;handoffStarted=Time.time;handingOver=true;HandoffComplete=false;
        }
        void Update()
        {
            if(Preparing && Time.unscaledTime-preparationStarted>=3f)
            {
                Preparing=false;CoffeeReady=true;Refresh();
                if(CoffeeReady)encounter.GetComponent<CustomerVoiceBridge>()?.NotifyCoffeePreparation(true);
            }
            if(Input.GetKeyDown(KeyCode.B) && Cursor.lockState!=CursorLockMode.Locked && !GetComponent<CafeBootstrap>().VoiceSettingsOpen)PrepareCoffee();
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
            handingOver=false;Preparing=false;CoffeeReady=false;preparationOrder="";HandoffComplete=false;shownOrder="";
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
