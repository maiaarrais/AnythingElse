using UnityEngine;
namespace AnythingElse
{
    // A restrained idle pose; live conversation still drives the existing voice source.
    public sealed class CafeCustomerPresence : MonoBehaviour
    {
        Quaternion rest;
        void Start() { rest=transform.localRotation; }
        void Update() { transform.localRotation=rest*Quaternion.Euler(0,Mathf.Sin(Time.time*.65f)*.8f,Mathf.Sin(Time.time*.8f)*.3f); }
    }
}
