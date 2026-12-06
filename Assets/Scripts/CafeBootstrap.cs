using UnityEngine;
namespace AnythingElse
{
    [DefaultExecutionOrder(-100)]
    public sealed class CafeBootstrap : MonoBehaviour
    {
        public GameObject cafePrefab;
        public CafeEncounter encounter;
        public AudioSource customerVoice;
        public Camera baristaCamera;
        public bool showDevelopmentChecks;
        [SerializeField] private string agentId = "agent_6501m7vj3ccbfnxa8wyvkvpvw0b5";
        Vector2 transcriptScroll;
        [SerializeField] int customerIndex;
        bool showCustomerPicker;
        CafeCustomerStyle customerStyle;
        public CustomerProfile SelectedCustomer => CustomerProfiles.All[Mathf.Clamp(customerIndex,0,CustomerProfiles.All.Count-1)];
        bool CanChooseCustomer => GetComponent<CustomerVoiceBridge>() == null || !GetComponent<CustomerVoiceBridge>().SessionActive;
        public void ChooseCustomer(int index)
        {
            if(!CanChooseCustomer)return;
            customerIndex=Mathf.Clamp(index,0,CustomerProfiles.All.Count-1);
            encounter.RestartEncounter();
            customerStyle?.Apply(SelectedCustomer);
            encounter.Status=SelectedCustomer.Name+" is ready. Start voice and greet the customer.";
            showCustomerPicker=false;
        }
        bool showCaptions;
        bool showVoiceSettings;
        public bool VoiceSettingsOpen => showVoiceSettings;
        void Start()
        {
            if (encounter == null) encounter = gameObject.AddComponent<CafeEncounter>();
            if (baristaCamera == null) BuildScene();
            encounter.RestartEncounter();
            var customer=FindAnyObjectByType<CafeCustomerPresence>();
            if(customer!=null)
            {
                customerStyle=customer.GetComponent<CafeCustomerStyle>();
                if(customerStyle==null)customerStyle=customer.gameObject.AddComponent<CafeCustomerStyle>();
                customerStyle.Apply(SelectedCustomer);
            }
        }
        public void BuildScene()
        {
            if (cafePrefab != null)
            {
                var cafe = Instantiate(cafePrefab);
                cafe.name = "Tiny Cafe — imported Blender environment";
                foreach (var c in cafe.GetComponentsInChildren<Camera>(true)) c.enabled = false;
                foreach (var l in cafe.GetComponentsInChildren<AudioListener>(true)) DestroyImmediate(l);
            }
            else
            {
                Box("Counter placeholder", new Vector3(0,.5f,-1),new Vector3(4,1,.75f),new Color(.43f,.29f,.18f));
                Box("Floor", new Vector3(0,-.06f,0),new Vector3(10,.1f,9),new Color(.55f,.47f,.35f));
                Box("Café wall",new Vector3(0,1.7f,-4),new Vector3(10,3.5f,.15f),new Color(.81f,.78f,.66f));
            }
            var cameraGo = new GameObject("Barista POV", typeof(Camera), typeof(AudioListener));
            baristaCamera = cameraGo.GetComponent<Camera>();
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0,1.65f,.15f);
            cameraGo.transform.rotation = Quaternion.Euler(5,0,0);
            baristaCamera.fieldOfView = 65;
            baristaCamera.backgroundColor = new Color(.78f,.78f,.7f);
            baristaCamera.clearFlags = CameraClearFlags.SolidColor;
            var customer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            customer.name = "Customer placeholder — late for work";
            customer.transform.position = new Vector3(0,.95f,2.15f);
            customer.transform.localScale = new Vector3(.55f,.9f,.55f);
            customer.GetComponent<Renderer>().sharedMaterial = Material(new Color(.25f,.36f,.30f));
            customerVoice = customer.AddComponent<AudioSource>();
            customerVoice.spatialBlend = 1;
            customerVoice.minDistance = 1;
            customerVoice.maxDistance = 8;
            var sun = new GameObject("Warm daylight",typeof(Light));
            sun.GetComponent<Light>().type = LightType.Directional;
            sun.GetComponent<Light>().intensity = 1.1f;
            sun.transform.rotation = Quaternion.Euler(45,-30,0);
            RenderSettings.ambientLight = new Color(.58f,.56f,.50f);
        }
        static Material Material(Color color)
        {
            var m = new Material(Shader.Find("Standard")); m.color = color; return m;
        }
        static void Box(string name,Vector3 position,Vector3 scale,Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);box.name = name;
            box.transform.position = position;box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = Material(color);
        }
        void OnGUI()
        {
            if(encounter==null) return;
            float factor=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,Vector3.one*factor);
            var cream=new Color(.96f,.93f,.85f);
            var ink=new Color(.16f,.23f,.19f);
            var title=new GUIStyle(GUI.skin.label){fontSize=25,fontStyle=FontStyle.Bold,normal={textColor=cream}};
            var small=new GUIStyle(GUI.skin.label){fontSize=14,wordWrap=true,normal={textColor=cream}};
            var quiet=new GUIStyle(small){fontSize=12};
            Panel(new Rect(20,20,300,78),new Color(.12f,.2f,.16f,.85f));
            GUI.Label(new Rect(34,26,290,35),"ANYTHING ELSE?",title);
            GUI.Label(new Rect(35,62,280,25),"MONTRÉAL  /  YOU ARE THE BARISTA",quiet);
            Panel(new Rect(20,110,300,82),new Color(.12f,.2f,.16f,.9f));
            GUI.Label(new Rect(34,118,272,24),"CUSTOMER",quiet);
            GUI.enabled=CanChooseCustomer;
            if(GUI.Button(new Rect(34,146,272,30),SelectedCustomer.Name+" · "+SelectedCustomer.Label+"  ▾"))showCustomerPicker=!showCustomerPicker;
            GUI.enabled=true;
            if(showCustomerPicker && CanChooseCustomer)
            {
                Panel(new Rect(20,198,300,CustomerProfiles.All.Count*36+12),new Color(.12f,.2f,.16f,.98f));
                for(int i=0;i<CustomerProfiles.All.Count;i++)
                    if(GUI.Button(new Rect(28,204+i*36,284,30),CustomerProfiles.All[i].Name+" · "+CustomerProfiles.All[i].Label))ChooseCustomer(i);
            }
            Panel(new Rect(1010,24,246,288),cream);
            var ticketText=new GUIStyle(small){normal={textColor=ink}};
            GUI.Label(new Rect(1028,39,212,24),"LITTLE CAFÉ   /   001",new GUIStyle(ticketText){fontSize=13,fontStyle=FontStyle.Bold});
            Panel(new Rect(1028,73,210,1),new Color(.5f,.48f,.4f,.5f));
            GUI.Label(new Rect(1028,92,210,152),encounter.Ticket.Display,new GUIStyle(ticketText){fontSize=16});
            if(GUI.Button(new Rect(1028,265,210,30),"Restart encounter")) encounter.RestartEncounter();
            if(encounter.Ticket.Finished && CanChooseCustomer && GUI.Button(new Rect(1028,306,210,30),"Next customer →"))ChooseCustomer((customerIndex+1)%CustomerProfiles.All.Count);
            var payment=GetComponent<CafePayment>();
            if(payment!=null && payment.CanRefund && GUI.Button(new Rect(405,553,360,42),"Return "+OrderTicket.Money(encounter.Ticket.RefundDueCents)+"  [R]"))payment.RefundPayment();
            else if(payment!=null && payment.CanCollect && GUI.Button(new Rect(405,553,360,42),"Collect "+OrderTicket.Money(encounter.Ticket.TotalCents)+"  [P]"))payment.CollectPayment();
            var service=GetComponent<CafeServiceStation>();
            if(service!=null && service.CanServe && GUI.Button(new Rect(405,553,360,42),"Serve "+encounter.Ticket.Size+" "+(encounter.Ticket.Drink=="drip"?"drip coffee":"latte")+"  [E]"))service.ServeCoffee();
            var voice=GetComponent<CustomerVoiceBridge>();
            Panel(new Rect(24,620,960,76),new Color(.12f,.2f,.16f,.93f));
            GUILayout.BeginArea(new Rect(38,628,932,62));
            GUILayout.BeginHorizontal();
            GUILayout.Label(encounter.Status,small,GUILayout.Width(570));
            GUILayout.FlexibleSpace();
            if(voice!=null && GUILayout.Button(voice.SessionActive?"Disconnect":"Start voice",GUILayout.Width(140),GUILayout.Height(28)))
            { if(voice.SessionActive) voice.StopVoice();else voice.StartVoice(agentId); }
            if(GUILayout.Button(showVoiceSettings?"Close settings":"Voice settings",GUILayout.Width(120),GUILayout.Height(28)))showVoiceSettings=!showVoiceSettings;
            GUILayout.EndHorizontal();
            GUILayout.Label("Speak naturally   ·   Hold right mouse to look around"+(voice==null?"":"   ·   Mic "+Meter(voice.MicrophoneMeterLevel,1f)),quiet);
            GUILayout.EndArea();
            if(showVoiceSettings && voice!=null)
            {
                Panel(new Rect(24,318,960,292),new Color(.12f,.2f,.16f,.97f));
                GUILayout.BeginArea(new Rect(38,328,932,272));
                GUILayout.Label("VOICE SETTINGS",new GUIStyle(small){fontStyle=FontStyle.Bold});
                GUILayout.BeginHorizontal();GUI.enabled=!voice.SessionActive&&!voice.TestingMicrophone;
                if(GUILayout.Button("Input: "+voice.MicrophoneName,GUILayout.Width(460)))voice.NextMicrophone();
                if(GUILayout.Button("Refresh inputs",GUILayout.Width(120)))voice.RefreshMicrophones();
                if(GUILayout.Button("Test mic",GUILayout.Width(100)))voice.TestMicrophone();
                GUI.enabled=true;
                if(GUILayout.Button("Test speakers",GUILayout.Width(120)))voice.PlaySpeakerTest();
                GUILayout.EndHorizontal();
                GUILayout.Label(MacMicrophonePermission.Status+" · "+voice.MicrophoneDiagnostic,quiet);
                GUILayout.Label("Microphone "+Meter(voice.MicrophoneMeterLevel,1f)+"    Customer audio "+Meter(voice.CustomerAudioLevel)+"    Recognized turns: "+voice.RecognizedTurns,quiet);
                GUILayout.Label(voice.TicketToolStatus+" · "+voice.ReplyTiming,quiet);
                GUILayout.BeginHorizontal();GUILayout.Label("Agent ID",GUILayout.Width(70));agentId=GUILayout.TextField(agentId);GUILayout.EndHorizontal();
                showCaptions=GUILayout.Toggle(showCaptions,"Show conversation captions");
                if(showCaptions)
                {
                    transcriptScroll=GUILayout.BeginScrollView(transcriptScroll,GUILayout.Height(65));
                    GUILayout.Label("You: "+encounter.LastBarista,small);GUILayout.Label("Customer: "+encounter.LastCustomer,small);GUILayout.EndScrollView();
                }
                GUILayout.EndArea();
            }
            if(showDevelopmentChecks)
            {
                GUILayout.BeginArea(new Rect(1010,330,246,205),GUI.skin.box);
                GUILayout.Label("DEVELOPMENT ONLY");
                if(GUILayout.Button("Opening: latte, unknown size"))Apply("latte","","open","A latte, please. I start work in five minutes.");
                if(GUILayout.Button("Confirm small latte"))Apply("latte","small","accepted","A small latte, please.");
                if(GUILayout.Button("Accept small drip"))Apply("drip","small","accepted","Okay, a small drip coffee is fine.");
                if(GUILayout.Button("Customer leaves"))Apply("","","left","I can't wait. I'll leave it, thanks.");
                GUILayout.EndArea();
            }
        }
        static void Panel(Rect rect,Color color)
        {
            Color previous=GUI.color;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=previous;
        }
        static string Meter(float level,float gain = 15f)
        {
            int bars = Mathf.RoundToInt(Mathf.Clamp01(level * gain) * 10f);
            return "[" + new string('|',bars).PadRight(10,'.') + "]";
        }
        void Apply(string drink,string size,string outcome,string evidence)
        { encounter.LastCustomer=evidence;encounter.Status=encounter.ConfirmCustomerChoice(new TicketUpdate{drink=drink,size=size,outcome=outcome,evidence=evidence}); }
    }
}
