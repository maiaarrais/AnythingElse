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
        bool showCaptions;
        void Start()
        {
            if (encounter == null) encounter = gameObject.AddComponent<CafeEncounter>();
            if (baristaCamera == null) BuildScene();
            encounter.RestartEncounter();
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
            float factor = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero,Quaternion.identity,Vector3.one * factor);
            GUI.skin.label.wordWrap = true;
            var title = new GUIStyle(GUI.skin.label) {fontSize=32,fontStyle=FontStyle.Bold};
            var small = new GUIStyle(GUI.skin.label) {fontSize=16};
            GUI.Label(new Rect(32,24,700,50),"Anything Else?",title);
            GUI.Label(new Rect(34,75,800,32),"MONTRÉAL · YOU ARE THE BARISTA",small);
            GUILayout.BeginArea(new Rect(920,30,325,365), GUI.skin.box);
            GUILayout.Space(15); GUILayout.Label("   CAFÉ / ORDER 001",small);GUILayout.Space(20);
            GUILayout.Label(encounter.Ticket.Display,new GUIStyle(small){fontSize=23});
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Restart encounter",GUILayout.Height(40))) encounter.RestartEncounter();
            GUILayout.Space(10);GUILayout.EndArea();
            GUILayout.BeginArea(new Rect(32,415,820,280),GUI.skin.box);
            GUILayout.Label(encounter.Status,small);
            var voice = GetComponent<CustomerVoiceBridge>();
            if (voice != null)
            {
                GUILayout.Label("Microphone " + Meter(voice.MicrophoneMeterLevel,1f) + "    Customer audio " + Meter(voice.CustomerAudioLevel),small);
                GUILayout.BeginHorizontal();
                GUI.enabled = !voice.SessionActive && !voice.TestingMicrophone;
                if (GUILayout.Button("Input: " + voice.MicrophoneName,GUILayout.Width(430))) voice.NextMicrophone();
                if (GUILayout.Button("Refresh inputs",GUILayout.Width(115))) voice.RefreshMicrophones();
                if (GUILayout.Button("Test mic",GUILayout.Width(90))) voice.TestMicrophone();
                GUI.enabled = true;
                GUILayout.EndHorizontal();
                GUILayout.Label(MacMicrophonePermission.Status + " · " + voice.MicrophoneDiagnostic);
                GUILayout.BeginHorizontal();
                showCaptions = GUILayout.Toggle(showCaptions,"Show captions",GUILayout.Width(150));
                if (GUILayout.Button("Test speakers",GUILayout.Width(130))) voice.PlaySpeakerTest();
                if (voice.IsConnected)
                    GUILayout.Label("Recognized turns: " + voice.RecognizedTurns + " · Voice received: " + (voice.HeardCustomerAudio ? "yes" : "not yet"));
                GUILayout.EndHorizontal();
            }
            if (showCaptions)
            {
                transcriptScroll = GUILayout.BeginScrollView(transcriptScroll,GUILayout.Height(65));
                GUILayout.Label("You: " + encounter.LastBarista,small);
                GUILayout.Label("Customer: " + encounter.LastCustomer,small);
                GUILayout.EndScrollView();
            }
            else GUILayout.Space(20);
            if (voice != null)
            {
                GUILayout.BeginHorizontal(); GUILayout.Label("Agent ID",GUILayout.Width(70));
                agentId = GUILayout.TextField(agentId);
                if (GUILayout.Button(voice.SessionActive ? "Disconnect" : "Start voice",GUILayout.Width(130)))
                { if (voice.SessionActive) voice.StopVoice(); else voice.StartVoice(agentId); }
                GUILayout.EndHorizontal();
            }
            GUILayout.Label(CustomerVoiceBridge.Availability,small);
            GUILayout.EndArea();
            if (showDevelopmentChecks)
            {
                GUILayout.BeginArea(new Rect(920,420,325,240),GUI.skin.box);
                GUILayout.Label("DEVELOPMENT ONLY · scripted ticket checks");
                if (GUILayout.Button("Opening: latte, unknown size")) Apply("latte","","open","A latte, please. I start work in five minutes.");
                if (GUILayout.Button("Customer confirms small latte")) Apply("latte","small","accepted","A small latte, please.");
                if (GUILayout.Button("Customer accepts small drip")) Apply("drip","small","accepted","Okay, a small drip coffee is fine.");
                if (GUILayout.Button("Customer leaves")) Apply("","","left","I can't wait. I'll leave it, thanks.");
                GUILayout.EndArea();
            }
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
