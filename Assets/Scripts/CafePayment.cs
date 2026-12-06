using UnityEngine;
namespace AnythingElse
{
    // In-game exact-cash exchange. No external payment provider is involved.
    public sealed class CafePayment : MonoBehaviour
    {
        public Transform drawer;
        public Transform cashTarget;
        CafeEncounter encounter;
        CafeCustomerPresence customer;
        Transform cash;
        TextMesh amountLabel;
        Material cashMaterial;
        AudioSource effects;
        AudioClip drawerSound;
        Vector3 drawerClosed, cashStart;
        float started;
        int amount;
        string paidDescription;
        bool refunding;
        public bool Busy { get; private set; }
        public bool CanCollect => encounter != null && encounter.Ticket.CanPay && !Busy;
        public bool CanRefund => encounter != null && encounter.Ticket.RefundDueCents > 0 && !Busy;
        public float DrawerOpen { get; private set; }
        void Start()
        {
            encounter=GetComponent<CafeBootstrap>().encounter;
            customer=FindAnyObjectByType<CafeCustomerPresence>();
            if(drawer!=null)drawerClosed=drawer.localPosition;
            effects=gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;
            BuildCash();BuildSound();encounter.Restarted+=ResetPayment;
        }
        void BuildCash()
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="Simulated cash payment";Destroy(go.GetComponent<Collider>());
            cash=go.transform;cash.localScale=new Vector3(.13f,.002f,.065f);
            cashMaterial=new Material(Shader.Find("Standard"));cashMaterial.color=new Color(.39f,.60f,.39f);cashMaterial.SetFloat("_Glossiness",0);
            go.GetComponent<Renderer>().sharedMaterial=cashMaterial;
            var label=new GameObject("Exact cash amount",typeof(TextMesh));label.transform.SetParent(cash,false);
            label.transform.localPosition=new Vector3(0,.6f,0);label.transform.localRotation=Quaternion.Euler(90,0,0);
            label.transform.localScale=new Vector3(1/.13f,1/.065f,1/.002f);
            amountLabel=label.GetComponent<TextMesh>();amountLabel.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");amountLabel.fontSize=64;amountLabel.characterSize=.003f;amountLabel.anchor=TextAnchor.MiddleCenter;amountLabel.color=new Color(.94f,.97f,.81f);
            label.GetComponent<MeshRenderer>().sharedMaterial=amountLabel.font.material;go.SetActive(false);
        }
        void BuildSound()
        {
            const int rate=44100;var samples=new float[7938];var noise=new System.Random(498);
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate;
                samples[i]=(float)((noise.NextDouble()*2-1)*.3+System.Math.Sin(t*2*System.Math.PI*115)*.12)*Mathf.Exp(-t*22)*Mathf.Clamp01(t*800);
            }
            drawerSound=AudioClip.Create("Local register mechanism",samples.Length,1,rate,false);drawerSound.SetData(samples,0);
        }
        Vector3 CustomerPoint => customer==null?new Vector3(0,1.16f,1.4f):customer.transform.position+Vector3.up*1.16f+customer.transform.forward*.28f;
        Vector3 RegisterPoint => cashTarget==null?new Vector3(-.63f,1.09f,.4f):cashTarget.position+Vector3.up*.035f;
        public void CollectPayment()
        {
            if(!CanCollect)return;
            amount=encounter.Ticket.TotalCents;
            paidDescription=encounter.Ticket.Size+" "+encounter.Ticket.Drink;
            if(!encounter.Ticket.TryPay(out string error)){encounter.Status=error;return;}
            Begin(false);
        }
        public void RefundPayment()
        {
            if(!CanRefund)return;
            if(!encounter.Ticket.TryRefund(out int returned,out string error)){encounter.Status=error;return;}
            amount=returned;Begin(true);
        }
        void Begin(bool refund)
        {
            refunding=refund;started=Time.time;Busy=true;
            cashStart=refund?RegisterPoint:CustomerPoint;
            cash.position=cashStart;cash.gameObject.SetActive(true);amountLabel.text=OrderTicket.Money(amount);
            encounter.Status=refund?"Returning "+OrderTicket.Money(amount)+"…":"Collecting "+OrderTicket.Money(amount)+"…";
            effects.PlayOneShot(drawerSound,.4f);
        }
        void Update()
        {
            if(Cursor.lockState!=CursorLockMode.Locked && !GetComponent<CafeBootstrap>().VoiceSettingsOpen)
            {
                if(Input.GetKeyDown(KeyCode.P))CollectPayment();
                if(Input.GetKeyDown(KeyCode.R))RefundPayment();
            }
            if(!Busy)return;
            float elapsed=Time.time-started;
            DrawerOpen=elapsed<.25f?Mathf.SmoothStep(0,1,elapsed/.25f):elapsed<1.1f?1:1-Mathf.SmoothStep(0,1,(elapsed-1.1f)/.45f);
            if(drawer!=null)drawer.localPosition=drawerClosed+Vector3.back*(.23f*DrawerOpen);
            float t=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-.15f)/.8f));
            cash.position=Vector3.Lerp(cashStart,refunding?CustomerPoint:RegisterPoint,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.13f);
            if(elapsed>=1.05f)cash.gameObject.SetActive(false);
            if(elapsed<1.55f)return;
            Busy=false;DrawerOpen=0;if(drawer!=null)drawer.localPosition=drawerClosed;
            effects.PlayOneShot(drawerSound,.25f);
            GetComponent<CustomerVoiceBridge>()?.NotifyPayment(refunding,amount,paidDescription);
            encounter.Status=encounter.Ticket.RefundDueCents>0?"Order changed. Return "+OrderTicket.Money(encounter.Ticket.RefundDueCents)+" with R."
                :refunding?"Payment returned. Continue the order or let the customer leave.":"Payment received. Serve the coffee with E.";
        }
        void ResetPayment()
        {
            Busy=false;DrawerOpen=0;if(drawer!=null)drawer.localPosition=drawerClosed;
            if(cash!=null)cash.gameObject.SetActive(false);if(effects!=null)effects.Stop();
        }
        void OnDestroy()
        {
            if(encounter!=null)encounter.Restarted-=ResetPayment;
            if(cash!=null)Destroy(cash.gameObject);if(cashMaterial!=null)Destroy(cashMaterial);if(drawerSound!=null)Destroy(drawerSound);
        }
    }
}
