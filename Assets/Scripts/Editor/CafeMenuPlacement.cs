using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AnythingElse.Editor
{
    public static class CafeMenuPlacement
    {
        const string Request="Library/AnythingElse/move-menu.request";
        [InitializeOnLoadMethod] static void Watch(){EditorApplication.update+=Tick;}
        static void Tick()
        {
            if(!File.Exists(Request)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            File.Delete(Request);Apply();
        }
        public static void Place()
        {
            // The imported rear wall can move as the source asset changes. Mount on its room face.
            var wall=GameObject.Find("GEO_Back_Wall_Assembly")?.GetComponent<Renderer>();
            float face=wall!=null?wall.bounds.max.z:-2.38f;
            Set("Menu frame",new Vector3(2.65f,2.08f,face+.06f),0);
            Set("Menu chalkboard",new Vector3(2.65f,2.08f,face+.115f),0);
            Set("Menu title",new Vector3(2.65f,2.52f,face+.15f),180);
            Set("Coffee menu",new Vector3(2.65f,1.90f,face+.15f),180);
            var menu=GameObject.Find("Coffee menu").GetComponent<TextMesh>();
            menu.text=CafeMenu.BoardText;menu.characterSize=.0115f;EditorUtility.SetDirty(menu);
        }
        static void Set(string name,Vector3 position,float yaw)
        {
            var go=GameObject.Find(name);if(go==null)throw new InvalidOperationException("Missing "+name);
            go.transform.position=position;go.transform.rotation=Quaternion.Euler(0,yaw,0);EditorUtility.SetDirty(go.transform);
        }
        [MenuItem("Anything Else/Move menu behind barista")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var scene=EditorSceneManager.GetActiveScene();
            if(scene.path!="Assets/Scenes/CafeEncounter.unity")throw new InvalidOperationException("Open CafeEncounter first.");
            Place();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Directory.CreateDirectory("Library/AnythingElse");
            var boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();
            Render(boot.baristaCamera,"Library/AnythingElse/menu-barista-view.png");
            var go=new GameObject("Temporary customer menu view",typeof(Camera));
            try
            {
                var camera=go.GetComponent<Camera>();camera.enabled=false;camera.fieldOfView=70;camera.nearClipPlane=.06f;
                go.transform.position=new Vector3(.05f,1.58f,1.25f);
                go.transform.LookAt(new Vector3(.5f,1.9f,GameObject.Find("Menu frame").transform.position.z));
                Render(camera,"Library/AnythingElse/menu-customer-view.png");
            }
            finally{UnityEngine.Object.DestroyImmediate(go);}
            File.WriteAllText("Library/AnythingElse/menu-placement.txt","Saved menu behind barista at "+GameObject.Find("Menu frame").transform.position+"; text faces the customer.\n");
            Debug.Log("Menu board saved on rear wall behind barista, facing customers.");
        }
        static void Render(Camera camera,string path)
        {
            var target=camera.targetTexture;var previous=RenderTexture.active;var rt=new RenderTexture(1600,900,24);var png=new Texture2D(1600,900,TextureFormat.RGB24,false);
            try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;png.ReadPixels(new Rect(0,0,1600,900),0,0);png.Apply();File.WriteAllBytes(path,png.EncodeToPNG());}
            finally{camera.targetTexture=target;RenderTexture.active=previous;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(png);}
        }
    }
}
