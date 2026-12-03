using UnityEngine;
namespace AnythingElse
{
    public sealed class CafeLook : MonoBehaviour
    {
        Quaternion home;
        float yaw,pitch;
        void Awake() { home=transform.localRotation; }
        void ReleasePointer() { Cursor.lockState=CursorLockMode.None;Cursor.visible=true; }
        void OnDisable() { ReleasePointer(); }
        void OnApplicationFocus(bool focused) { if(!focused)ReleasePointer(); }
        void Update()
        {
            if(Input.GetMouseButtonDown(1)) { Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false; }
            if(Input.GetMouseButtonUp(1)) ReleasePointer();
            if(!Input.GetMouseButton(1)) return;
            yaw=Mathf.Clamp(yaw+Input.GetAxisRaw("Mouse X")*1.8f,-140,140);
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*1.4f,-28,35);
            transform.localRotation=home*Quaternion.Euler(pitch,yaw,0);
        }
    }
}
