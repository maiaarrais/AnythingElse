using System.IO;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    [InitializeOnLoad] internal static class CafeCupPreview
    {
        const string Request="Library/AnythingElse/preview-cups.request";
        static CafeCupPreview(){EditorApplication.update+=Tick;}
        static void Tick()
        {
            if(!File.Exists(Request)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
            File.Delete(Request);
            var boot=Object.FindAnyObjectByType<CafeBootstrap>();
            if(boot.GetComponent<CustomerVoiceBridge>().SessionActive || !boot.Shift.InPractice)return;
            var cup=boot.GetComponent<CafeServiceStation>().Cup;
            foreach(var temperature in new[]{"hot","iced"})
            {
                boot.encounter.RestartEncounter();
                boot.encounter.ConfirmCustomerChoice(new TicketUpdate{drink="latte",size="medium",temperature=temperature,milk="nonfat",outcome="accepted",evidence="Cup appearance preview."});
                var go=new GameObject("Temporary cup preview",typeof(Camera));
                try
                {
                    var camera=go.GetComponent<Camera>();camera.enabled=false;camera.fieldOfView=32;camera.nearClipPlane=.01f;
                    go.transform.position=cup.position+new Vector3(.14f,.20f,-.38f);
                    go.transform.LookAt(cup.position+Vector3.up*.10f);
                    Render(camera,"Library/AnythingElse/cup-"+temperature+"-detail.png",900,900);
                    Render(boot.baristaCamera,"Library/AnythingElse/cup-"+temperature+"-scene.png",1600,900);
                }
                finally{Object.DestroyImmediate(go);}
            }
            boot.encounter.RestartEncounter();
            File.WriteAllText("Library/AnythingElse/cup-preview.txt","COMPLETE: hot and iced medium latte detail and scene renders; practice restored.\n");
        }
        static void Render(Camera camera,string path,int width,int height)
        {
            var target=camera.targetTexture;var previous=RenderTexture.active;
            var rt=new RenderTexture(width,height,24);var png=new Texture2D(width,height,TextureFormat.RGB24,false);
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;png.ReadPixels(new Rect(0,0,width,height),0,0);png.Apply();File.WriteAllBytes(path,png.EncodeToPNG());}
            finally{camera.targetTexture=target;RenderTexture.active=previous;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(png);}
        }
    }
}
