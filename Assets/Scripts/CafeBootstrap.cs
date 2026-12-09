using UnityEngine;
namespace AnythingElse
{
    [DefaultExecutionOrder(-100)]
    public sealed partial class CafeBootstrap : MonoBehaviour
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
        public CafeShiftController Shift {get;private set;}
        public CafeLearningReview LearningReview {get;private set;}
        bool CanChooseCustomer => (Shift==null || Shift.InPractice) && CanChangeVoice;
        bool CanChangeVoice => GetComponent<CustomerVoiceBridge>() == null || !GetComponent<CustomerVoiceBridge>().SessionActive;
        public void ChooseCustomer(int index)
        {
            if(!CanChooseCustomer)return;
            SelectShiftCustomer(index);
        }
        public void SelectShiftCustomer(int index)
        {
            customerIndex=Mathf.Clamp(index,0,CustomerProfiles.All.Count-1);
            encounter.RestartEncounter();
            customerStyle?.Apply(SelectedCustomer);
            encounter.Status=SelectedCustomer.Name+" is ready. Start voice and greet the customer.";
            showCustomerPicker=false;
        }
        public void ConnectCustomerVoice(bool resetEncounter=true)
        {
            if(Shift!=null && !Shift.CanTalk)return;
            GetComponent<CustomerVoiceBridge>()?.StartVoice(agentId,resetEncounter);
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
            LearningReview=GetComponent<CafeLearningReview>();
            if(LearningReview==null)LearningReview=gameObject.AddComponent<CafeLearningReview>();
            Shift=GetComponent<CafeShiftController>();
            if(Shift==null)Shift=gameObject.AddComponent<CafeShiftController>();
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
        { encounter.LastCustomer=evidence;encounter.Status=encounter.ConfirmCustomerChoice(new TicketUpdate{drink=drink,size=size,temperature=drink==""?"":"hot",milk=drink==""?"":drink=="drip"?"none":"regular",outcome=outcome,evidence=evidence}); }
    }
}
