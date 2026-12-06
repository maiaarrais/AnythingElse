using UnityEngine;
namespace AnythingElse
{
    // Audio-reactive stylized mouth, for the supplied static FBX without blendshapes.
    public sealed class CafeSpeechAnimation : MonoBehaviour
    {
        CustomerVoiceBridge voice;
        CafeCustomerPresence presence;
        Renderer smile, lowerLip, openingRenderer;
        Transform opening;
        Vector3 mouthPoint;
        float width, amount;
        bool smileVisible, lipVisible;
        Material mouthMaterial;
        public float Openness => amount;
        void Start()
        {
            var boot = FindAnyObjectByType<CafeBootstrap>();
            voice = boot == null ? null : boot.GetComponent<CustomerVoiceBridge>();
            presence = GetComponent<CafeCustomerPresence>();
            foreach (var r in GetComponentsInChildren<Renderer>())
            {
                if (r.name == "CRV_Mouth_Smile") smile = r;
                if (r.name == "CRV_Mouth_Lower_Lip") lowerLip = r;
            }
            if (smile == null) return;
            smileVisible = smile.enabled; lipVisible = lowerLip != null && lowerLip.enabled;
            var surface = smile.bounds.center;
            surface.z = smile.bounds.min.z - .004f;
            mouthPoint = transform.InverseTransformPoint(surface);
            width = Mathf.Clamp(smile.bounds.size.x, .025f, .065f);
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Speaking mouth opening"; Destroy(go.GetComponent<Collider>());
            opening = go.transform; opening.SetParent(transform, false);
            openingRenderer = go.GetComponent<Renderer>();
            mouthMaterial = new Material(Shader.Find("Standard"));
            mouthMaterial.color = new Color(.12f,.035f,.025f);
            mouthMaterial.SetFloat("_Glossiness", .05f);
            openingRenderer.sharedMaterial = mouthMaterial;
            openingRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            openingRenderer.enabled = false;
        }
        void LateUpdate()
        {
            float level = voice == null ? 0 : voice.CustomerAudioLevel;
            bool speaking = voice != null && voice.CustomerIsSpeaking;
            Animate(level, speaking);
        }
        // Also used by the local scene check without opening a voice session.
        public void Animate(float level, bool speaking)
        {
            if (opening == null) return;
            bool hidden = presence != null && presence.Departed;
            float target = !hidden && speaking && level > .0005f ? Mathf.Clamp01(Mathf.Sqrt(level) * 4f) : 0;
            amount = Mathf.MoveTowards(amount, target, Time.deltaTime * (target > amount ? 14f : 9f));
            bool open = !hidden && amount > .025f;
            openingRenderer.enabled = open;
            smile.enabled = !hidden && smileVisible && !open;
            if (lowerLip != null) lowerLip.enabled = !hidden && lipVisible && !open;
            opening.position = transform.TransformPoint(mouthPoint) - transform.up * (.003f * amount);
            opening.rotation = transform.rotation;
            Vector3 worldSize = new Vector3(width * Mathf.Lerp(.95f,.78f,amount), .004f + .018f * amount, .006f);
            Vector3 scale = transform.lossyScale;
            opening.localScale = new Vector3(worldSize.x / scale.x, worldSize.y / scale.y, worldSize.z / scale.z);
        }
        void OnDestroy() { if (mouthMaterial != null) Destroy(mouthMaterial); }
    }
}
