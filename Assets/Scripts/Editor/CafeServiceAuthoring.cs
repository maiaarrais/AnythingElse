using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AnythingElse.Editor
{
    public static class CafeServiceAuthoring
    {
        const string Request="Library/AnythingElse/build-service.request";
        [InitializeOnLoadMethod] static void Watch() { EditorApplication.update += Requested; }
        static void Requested()
        {
            if(!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)return;
            File.Delete(Request);Build();
        }
        [MenuItem("Anything Else/Add register and coffee service")]
        public static void Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var scene=EditorSceneManager.GetActiveScene();
            if(scene.path!="Assets/Scenes/CafeEncounter.unity")scene=EditorSceneManager.OpenScene("Assets/Scenes/CafeEncounter.unity");
            var boot=Object.FindAnyObjectByType<CafeBootstrap>();var customer=Object.FindAnyObjectByType<CafeCustomerPresence>();
            if(boot==null || customer==null)throw new System.InvalidOperationException("Open the authored café first.");
            if(customer.GetComponent<CafeSpeechAnimation>()==null)customer.gameObject.AddComponent<CafeSpeechAnimation>();
            var station=boot.GetComponent<CafeServiceStation>();if(station==null)station=boot.gameObject.AddComponent<CafeServiceStation>();
            var payment=boot.GetComponent<CafePayment>();if(payment==null)payment=boot.gameObject.AddComponent<CafePayment>();
            var old=GameObject.Find("Cash register and service props");if(old!=null)Object.DestroyImmediate(old);
            var root=new GameObject("Cash register and service props").transform;
            root.SetParent(GameObject.Find("Café — authored environment").transform,false);
            var ivory=Mat("Register ivory","D9D1BB");var dark=Mat("Register charcoal","26372F");var sage=Mat("Register sage","60796B");var brass=Mat("Register brass","AD915B");
            Box(root,"Cash drawer",new Vector3(-.93f,1.09f,.68f),new Vector3(.54f,.13f,.42f),ivory);
            Box(root,"Drawer front",new Vector3(-.93f,1.09f,.462f),new Vector3(.49f,.085f,.018f),sage);
            Box(root,"Drawer handle",new Vector3(-.93f,1.09f,.442f),new Vector3(.15f,.018f,.024f),brass);
            Box(root,"Cash register body",new Vector3(-.93f,1.205f,.73f),new Vector3(.43f,.11f,.30f),sage);
            Box(root,"Register display housing",new Vector3(-.93f,1.37f,.82f),new Vector3(.43f,.24f,.065f),dark);
            Box(root,"Register display glass",new Vector3(-.93f,1.37f,.781f),new Vector3(.37f,.175f,.012f),Mat("Register screen","152D25"));
            for(int row=0;row<3;row++)for(int col=0;col<4;col++)
                Box(root,"Register key",new Vector3(-1.055f+col*.073f,1.267f,.62f+row*.055f),new Vector3(.054f,.018f,.039f),ivory);
            var go=new GameObject("Register order display",typeof(TextMesh));go.transform.SetParent(root,false);go.transform.position=new Vector3(-.93f,1.37f,.770f);
            var text=go.GetComponent<TextMesh>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=64;text.characterSize=.005f;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=new Color(.78f,.92f,.71f);text.text="LITTLE CAFÉ\nREADY";
            go.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;station.registerDisplay=text;
            var label=new GameObject("Coffee pickup label",typeof(TextMesh));label.transform.SetParent(root,false);label.transform.position=new Vector3(.55f,1.03f,.455f);label.transform.rotation=Quaternion.Euler(90,0,0);
            var pickup=label.GetComponent<TextMesh>();pickup.font=text.font;pickup.fontSize=64;pickup.characterSize=.006f;pickup.anchor=TextAnchor.MiddleCenter;pickup.text="PICKUP";pickup.color=new Color(.87f,.84f,.71f);label.GetComponent<MeshRenderer>().sharedMaterial=pickup.font.material;
            Box(root,"Cash drawer tray",new Vector3(-.93f,1.045f,.64f),new Vector3(.46f,.025f,.34f),dark);
            var drawer=new GameObject("Sliding cash drawer").transform;drawer.SetParent(root,false);
            var moving=new System.Collections.Generic.List<Transform>();
            foreach(Transform part in root)if(part.name=="Drawer front" || part.name=="Drawer handle" || part.name=="Cash drawer tray")moving.Add(part);
            foreach(var part in moving)part.SetParent(drawer,true);
            payment.drawer=drawer;payment.cashTarget=drawer.Find("Cash drawer tray");
            foreach(Transform part in root) if(part.name!="Coffee pickup label")part.position+=new Vector3(.30f,0,0);
            EditorUtility.SetDirty(payment);
            EditorUtility.SetDirty(station);EditorUtility.SetDirty(customer);EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
            Debug.Log("Added cash register, customer speech animation and coffee handoff to the scene.");
        }
        static Material Mat(string name,string hex)
        {
            const string dir="Assets/Art/SceneGenerated/Materials/";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(dir+name+".mat");
            if(mat==null){mat=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(mat,dir+name+".mat");}
            ColorUtility.TryParseHtmlString("#"+hex,out var color);mat.color=color;mat.SetFloat("_Glossiness",.25f);EditorUtility.SetDirty(mat);return mat;
        }
        static void Box(Transform parent,string name,Vector3 position,Vector3 scale,Material mat)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent,false);go.transform.position=position;go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(go.GetComponent<Collider>());
        }
    }
}
