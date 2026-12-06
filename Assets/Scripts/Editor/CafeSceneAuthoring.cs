using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace AnythingElse.Editor
{
    public static class CafeSceneAuthoring
    {
        const string Generated = "Assets/Art/SceneGenerated";
        const string Request = "Library/AnythingElse/build-visual-scene.request";
        static Transform root;
        static readonly Dictionary<string,Material> materials = new Dictionary<string,Material>();
        [InitializeOnLoadMethod] static void Schedule()
        {
            EditorApplication.delayCall += Requested;
            EditorApplication.playModeStateChanged += state => { if(state==PlayModeStateChange.EnteredEditMode) Requested(); };
        }
        static void Requested()
        {
            if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            File.Delete(Request); Build();
        }
        [MenuItem("Anything Else/Build café visual scene")]
        public static void Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("Stop Play mode before authoring the café.");return; }
            Directory.CreateDirectory("Library/AnythingElse");
            if(!File.Exists("Library/AnythingElse/CafeEncounter.before-visual.unity"))
                File.Copy("Assets/Scenes/CafeEncounter.unity","Library/AnythingElse/CafeEncounter.before-visual.unity");
            var scene = EditorSceneManager.GetActiveScene();
            if(scene.path!="Assets/Scenes/CafeEncounter.unity") scene=EditorSceneManager.OpenScene("Assets/Scenes/CafeEncounter.unity");
            Directory.CreateDirectory(Generated+"/Materials");Directory.CreateDirectory(Generated+"/Meshes");AssetDatabase.Refresh();materials.Clear();
            var previous=GameObject.Find("Café — authored environment"); if(previous!=null) Object.DestroyImmediate(previous);
            root=new GameObject("Café — authored environment").transform;
            var boot=Object.FindAnyObjectByType<CafeBootstrap>();
            if(boot==null) throw new InvalidOperationException("The encounter bootstrap is missing.");
            var cafePrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/TinyCafe/Tiny_Cafe_Scene_v006.blend");
            var character=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Barista_Character_Model.fbx");
            if(cafePrefab==null || character==null) throw new InvalidOperationException("Import the café and character models first.");
            boot.cafePrefab=cafePrefab;
            var cafe=Object.Instantiate(cafePrefab,root);cafe.name="Tiny Café — original Blender furnishings";
            StripStudio(cafe);
            foreach(var t in cafe.GetComponentsInChildren<Transform>(true)) if(t.name=="GEO_Mug" || t.name=="GEO_Coffee_Surface")t.gameObject.SetActive(false);
            // Move the existing seating into the public side of the counter.
            Move(cafe,"GEO_Nook_Table",new Vector3(.1f,0,5.3f));
            Move(cafe,"GEO_Chair_L",new Vector3(.1f,0,5.3f));Move(cafe,"GEO_Chair_R",new Vector3(.1f,0,5.3f));
            Move(cafe,"GEO_Floor_Plant",new Vector3(-.3f,0,6.8f));
            BuildRoom();
            var customer=Character(character,"Customer — late for work",new Vector3(.05f,0,1.75f),180,true);
            var barista=Character(character,"Player barista — first-person body",new Vector3(0,0,-.45f),0,false,true);
            customer.AddComponent<CafeCustomerPresence>();
            var mouth=new GameObject("Customer voice — mouth");mouth.transform.SetParent(customer.transform);mouth.transform.position=customer.transform.position+Vector3.up*1.48f;
            boot.customerVoice=mouth.AddComponent<AudioSource>();
            boot.customerVoice.playOnAwake=false;boot.customerVoice.spatialBlend=1;boot.customerVoice.minDistance=3;boot.customerVoice.maxDistance=12;
            var cameraGo=new GameObject("Barista POV",typeof(Camera),typeof(AudioListener),typeof(CafeLook));cameraGo.transform.SetParent(root);
            cameraGo.tag="MainCamera";cameraGo.transform.position=new Vector3(0,1.51f,-.45f);cameraGo.transform.rotation=Quaternion.Euler(8,0,0);
            var camera=cameraGo.GetComponent<Camera>();camera.fieldOfView=62;camera.cullingMask=~(1<<8);camera.nearClipPlane=.06f;camera.farClipPlane=70;
            camera.allowHDR=true;camera.allowMSAA=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Hex("BBC8C7");
            boot.baristaCamera=camera;

            Lighting();

            CafeServiceAuthoring.Build();
            EditorUtility.SetDirty(boot);EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
            Render(camera,"Library/AnythingElse/cafe-player-view.png");
            var overviewGo=new GameObject("Café overview — editor reference",typeof(Camera));overviewGo.transform.SetParent(root);
            var overview=overviewGo.GetComponent<Camera>();overview.enabled=false;overview.fieldOfView=62;overview.cullingMask=~(1<<2);overview.nearClipPlane=.1f;overview.farClipPlane=80;overview.clearFlags=CameraClearFlags.SolidColor;overview.backgroundColor=Hex("DED9CC");
            overviewGo.transform.position=new Vector3(4.25f,4.1f,6.2f);overviewGo.transform.LookAt(new Vector3(0,1.05f,.65f));
            Render(overview,"Library/AnythingElse/cafe-overview.png");
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            if(SceneView.lastActiveSceneView!=null) SceneView.lastActiveSceneView.LookAt(new Vector3(0,1.1f,1.7f),Quaternion.Euler(28,-145,0),8);
            Selection.activeGameObject=root.gameObject;
            Debug.Log("Café visual scene saved: posed customer, barista, counter, street windows, props, lighting and first-person view.");
        }
        static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var c);return c; }
        static Material Mat(string name,string hex,float smooth=.15f,float metal=0)
        {
            if(materials.TryGetValue(name,out var result)) return result;
            var path=Generated+"/Materials/"+name+".mat";
            result=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(result==null){result=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(result,path);}
            result.color=Hex(hex);result.SetFloat("_Glossiness",smooth);result.SetFloat("_Metallic",metal);EditorUtility.SetDirty(result);materials[name]=result;return result;
        }
        static GameObject Shape(string name,PrimitiveType type,Vector3 position,Vector3 scale,Material material,Transform parent=null)
        {
            var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(parent==null?root:parent,false);go.transform.localPosition=position;go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=material;
            var collider=go.GetComponent<Collider>();if(collider!=null) Object.DestroyImmediate(collider);return go;
        }
        static GameObject Box(string name,Vector3 p,Vector3 s,Material m) => Shape(name,PrimitiveType.Cube,p,s,m);
        static void Text(string name,string content,Vector3 p,float size,Color color,float yaw=0,TextAnchor anchor=TextAnchor.MiddleCenter)
        {
            var go=new GameObject(name,typeof(TextMesh));go.transform.SetParent(root);go.transform.position=p;go.transform.rotation=Quaternion.Euler(0,yaw,0);
            var text=go.GetComponent<TextMesh>();text.text=content;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=72;text.characterSize=size*.28f;text.anchor=anchor;text.alignment=TextAlignment.Center;text.color=color;
            go.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;
        }
        static void StripStudio(GameObject instance)
        {
            foreach(var camera in instance.GetComponentsInChildren<Camera>(true)) Object.DestroyImmediate(camera.gameObject);
            foreach(var light in instance.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(light.gameObject);
            foreach(var listener in instance.GetComponentsInChildren<AudioListener>(true)) Object.DestroyImmediate(listener);
        }
        static void Move(GameObject parent,string name,Vector3 delta)
        {
            foreach(var t in parent.GetComponentsInChildren<Transform>(true)) if(t.name==name){t.position+=delta;return;}
        }
        static void BuildRoom()
        {
            var cream=Mat("Warm plaster","DFD6BE");var sage=Mat("Sage wainscot","52675A");var dark=Mat("Deep olive trim","283D35");var wood=Mat("Honey oak","9D7048");var brass=Mat("Brushed brass","B79658",.55f,.65f);
            var ceiling=Box("Café ceiling",new Vector3(0,3.58f,2.05f),new Vector3(9.5f,.14f,9.25f),cream);ceiling.layer=2;
            Box("Public café floor",new Vector3(0,-.06f,4.7f),new Vector3(9.5f,.1f,4.4f),wood);
            for(int i=0;i<40;i++) Box("Oak floorboard",new Vector3(-4.63f+i*.237f,-.002f,4.68f),new Vector3(.227f,.012f,4.34f),Mat("Oak variation "+i%4,new[]{"A47C55","9D754E","AC845C","A27C57"}[i%4]));
            // Window wall facing the barista. Low panels leave a bright street view above.
            Box("Street wall base",new Vector3(0,.43f,6.65f),new Vector3(9.5f,.86f,.18f),sage);
            Box("Street wall crown",new Vector3(0,3.12f,6.65f),new Vector3(9.5f,.78f,.2f),cream);
            Box("Street baseboard",new Vector3(0,.09f,6.53f),new Vector3(9.5f,.14f,.06f),dark);
            Box("Window sill",new Vector3(0,.89f,6.48f),new Vector3(9.5f,.1f,.35f),wood);
            foreach(float x in new[]{-4.7f,-1.55f,1.6f,4.7f}) Box("Window timber upright",new Vector3(x,1.83f,6.57f),new Vector3(.13f,1.94f,.2f),dark);
            Box("Window header",new Vector3(0,2.78f,6.55f),new Vector3(9.5f,.12f,.22f),dark);
            Box("Window transom",new Vector3(0,2.35f,6.55f),new Vector3(9.5f,.055f,.13f),dark);
            foreach(float x in new[]{-3.12f,.02f,3.14f}) Box("Window vertical glazing bar",new Vector3(x,1.8f,6.58f),new Vector3(.045f,1.82f,.12f),wood);
            // Exterior geometry sits beyond the open glazing rather than using a flat sky texture.
            var sky=Mat("Soft Montréal daylight","B6C8CC");sky.EnableKeyword("_EMISSION");sky.SetColor("_EmissionColor",Hex("B6C8CC")*.25f);
            Box("Overcast sky",new Vector3(0,4,12),new Vector3(35,13,.2f),sky);
            Box("Sidewalk",new Vector3(0,-.06f,8.2f),new Vector3(20,.12f,3),Mat("Sidewalk stone","A7AAA3"));
            for(int i=0;i<7;i++)
            {
                float x=-9+i*3;
                Box("Montréal street façade",new Vector3(x,2.8f,10.6f),new Vector3(2.92f,5.6f,.6f),Mat("Street plaster "+i%3,new[]{"AB8270","B4A492","899A94"}[i%3]));
                for(int j=0;j<2;j++) for(int k=0;k<2;k++)
                    Box("Street sash window",new Vector3(x-.65f+j*1.3f,1.75f+k*1.9f,10.27f),new Vector3(.73f,1.15f,.06f),Mat("Street window","53696B",.45f));
            }
            Box("Awning valance",new Vector3(0,2.85f,7.25f),new Vector3(9.4f,.18f,.8f),dark);
            // Continuous side walls close the original open diorama.
            foreach(float x in new[]{-4.7f,4.7f})
            {
                Box("Side plaster wall",new Vector3(x,1.75f,2.35f),new Vector3(.16f,3.5f,8.6f),cream);
                Box("Side sage paneling",new Vector3(x+(x<0?.09f:-.09f),.55f,2.35f),new Vector3(.04f,1.1f,8.6f),sage);
                Box("Side chair rail",new Vector3(x+(x<0?.12f:-.12f),1.12f,2.35f),new Vector3(.08f,.065f,8.6f),wood);
            }
            Box("Entry rug",new Vector3(-2.9f,.014f,4.9f),new Vector3(1.8f,.024f,1.22f),Mat("Woven terracotta rug","976451"));
            Box("Entry rug inset",new Vector3(-2.9f,.028f,4.9f),new Vector3(1.61f,.006f,1.04f),Mat("Rug cream inset","B19475"));
            // Wall menu reads naturally behind the customer, clear of their head.
            Box("Menu frame",new Vector3(-2.65f,2.08f,6.42f),new Vector3(1.56f,1.44f,.08f),wood);
            Box("Menu chalkboard",new Vector3(-2.65f,2.08f,6.365f),new Vector3(1.43f,1.31f,.04f),dark);
            Text("Menu title","LITTLE CAFÉ",new Vector3(-2.65f,2.52f,6.33f),.09f,Hex("EFE5CA"));
            Text("Coffee menu","ESPRESSO     3.00\nLATTE              4.50\nFILTRE             2.75\n\nFAIT AVEC AMOUR",new Vector3(-2.65f,2.02f,6.33f),.065f,Hex("DFD8C3"));

            // Pendants create a ceiling line without hiding the room in the overview.
            for(int i=0;i<3;i++)
            {
                float x=-2.5f+i*2.5f;
                Shape("Pendant cord",PrimitiveType.Cylinder,new Vector3(x,3.03f,1.6f),new Vector3(.015f,.5f,.015f),dark);
                Shape("Pendant shade",PrimitiveType.Sphere,new Vector3(x,2.56f,1.6f),new Vector3(.5f,.16f,.5f),Mat("Pendant enamel","304C41",.4f));
                Shape("Warm pendant diffuser",PrimitiveType.Cylinder,new Vector3(x,2.51f,1.6f),new Vector3(.32f,.015f,.32f),Mat("Warm lamp glass","F5D49B"));
                var lamp=new GameObject("Pendant warm light",typeof(Light));lamp.transform.SetParent(root);lamp.transform.position=new Vector3(x,2.43f,1.6f);
                var l=lamp.GetComponent<Light>();l.type=LightType.Point;l.color=Hex("FFD7A0");l.intensity=.7f;l.range=4;l.shadows=LightShadows.None;
            }
            // Equipment visible at the counter, leaving the conversation opening unobstructed.
            Box("Card terminal foot",new Vector3(1.3f,1.065f,.65f),new Vector3(.21f,.1f,.24f),dark);
            var terminal=Box("Card terminal",new Vector3(1.3f,1.17f,.64f),new Vector3(.21f,.045f,.3f),Mat("Terminal body","263638",.3f));terminal.transform.rotation=Quaternion.Euler(-25,0,0);
            Box("Ticket printer",new Vector3(1.86f,1.12f,.44f),new Vector3(.3f,.2f,.28f),Mat("Printer ivory","E9E1CF",.4f));
            Box("Printed ticket",new Vector3(1.85f,1.226f,.5f),new Vector3(.15f,.006f,.26f),Mat("Receipt paper","F7F1DF"));

            Box("Pick-up mat",new Vector3(.55f,1.016f,.7f),new Vector3(.58f,.012f,.43f),Mat("Counter rubber mat","34473B"));
        }
        static GameObject Character(GameObject prefab,string name,Vector3 position,float yaw,bool customer,bool player=false)
        {
            var wrapper=new GameObject(name);wrapper.transform.SetParent(root);
            var model=Object.Instantiate(prefab,wrapper.transform);model.name=customer?"Customer model — adapted from supplied character":"Player barista model";
            StripStudio(model);
            foreach(var t in model.GetComponentsInChildren<Transform>(true)) if(t.name.StartsWith("REF_")) t.gameObject.SetActive(false);
            foreach(var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if(r.name.Contains("Bracelet") || r.name.Contains("Shirt_Cuff")){r.enabled=false;continue;}
                // Hide only the player's head from their own camera; it remains visible in the Editor overview.
                if(player && r.bounds.max.y>135f) r.gameObject.layer=8;
                if(customer && r.name.Contains("Apron")){r.enabled=false;continue;}
                if(customer)
                {
                    var ms=r.sharedMaterials;
                    for(int i=0;i<ms.Length;i++)
                    {
                        if(ms[i]==null)continue;
                        if(ms[i].name.Contains("Shirt"))ms[i]=Mat("Customer dusty blue shirt","6D8990");
                        if(ms[i].name.Contains("Hair_espresso"))ms[i]=Mat("Customer chestnut hair","513B32");
                    }
                    r.sharedMaterials=ms;
                }
            }
            PoseArms(model,customer?"Customer":"Barista",customer?73:8,player);
            Bounds bounds=BoundsOf(model);float scale=1.76f/bounds.size.y;
            wrapper.transform.localScale=Vector3.one*scale;
            model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,0)*scale;
            wrapper.transform.position=position;wrapper.transform.rotation=Quaternion.Euler(0,yaw,0);
            return wrapper;
        }
        public static void RepairCustomerUpperBody()
        {
            var customer=Object.FindAnyObjectByType<CafeCustomerPresence>();
            if(customer==null)throw new InvalidOperationException("Customer is missing.");
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Barista_Character_Model.fbx");
            var source=Object.Instantiate(prefab);source.name="Temporary original character pose";
            try
            {
                PoseArms(source,"Customer",73,false);
                var byName=new Dictionary<string,Mesh>();
                foreach(var f in source.GetComponentsInChildren<MeshFilter>(true))
                    if(f.name.StartsWith("GEO_Shirt_Main"))byName[f.name]=f.sharedMesh;
                foreach(var f in customer.GetComponentsInChildren<MeshFilter>(true))
                    if(byName.TryGetValue(f.name,out var mesh)){f.sharedMesh=mesh;f.GetComponent<Renderer>().ResetBounds();EditorUtility.SetDirty(f);}
                var sleeves=new List<GameObject>();
                foreach(var t in customer.GetComponentsInChildren<Transform>(true))if(t.name.StartsWith("Fitted sleeve") || t.name.StartsWith("Fitted shoulder"))sleeves.Add(t.gameObject);
                foreach(var sleeve in sleeves)Object.DestroyImmediate(sleeve);
                var target=customer.transform.Find("Customer model — adapted from supplied character");
                foreach(var t in source.GetComponentsInChildren<Transform>(true))
                    if(t.name.StartsWith("Fitted sleeve") || t.name.StartsWith("Fitted shoulder"))Object.Instantiate(t.gameObject,target,false).name=t.name;
                EditorUtility.SetDirty(customer);
            }
            finally {Object.DestroyImmediate(source);}
        }
        static Bounds BoundsOf(GameObject go)
        {
            var bounds=new Bounds();bool first=true;
            foreach(var r in go.GetComponentsInChildren<Renderer>())if(r.enabled){if(first){bounds=r.bounds;first=false;}else bounds.Encapsulate(r.bounds);}return bounds;
        }
        static Quaternion ArmRotation(float side,float angle,bool player)
        {
            return player?Quaternion.Euler(0,-side*78,0)*Quaternion.Euler(0,0,-side*angle):Quaternion.Euler(0,0,-side*angle);
        }
        static Mesh SaveMesh(Mesh mesh,string name)
        {
            mesh.name=name;
            string path=Generated+"/Meshes/"+name+".asset";
            var saved=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(saved==null){AssetDatabase.CreateAsset(mesh,path);saved=mesh;}
            else
            {
                // Refresh native vertex buffers as well as serialized data when rebuilding an existing pose.
                saved.Clear();saved.indexFormat=mesh.indexFormat;saved.vertices=mesh.vertices;
                saved.normals=mesh.normals;saved.uv=mesh.uv;saved.subMeshCount=mesh.subMeshCount;
                for(int i=0;i<mesh.subMeshCount;i++)saved.SetTriangles(mesh.GetTriangles(i),i);
                saved.RecalculateBounds();Object.DestroyImmediate(mesh);
            }
            EditorUtility.SetDirty(saved);return saved;
        }
        static void PoseArms(GameObject model,string role,float angle,bool player)
        {
            // Preserve the connected torso and fit clean sleeve openings over the rigid arm pose.
            // All poses use mesh copies so the source FBX remains untouched.
            foreach(var filter in model.GetComponentsInChildren<MeshFilter>(true))
            {
                var r=filter.GetComponent<Renderer>();if(r==null || !r.enabled)continue;
                string n=filter.name;
                bool shirt=n.StartsWith("GEO_Shirt_Main");
                bool limb=n.Contains("Arm_Hand") || n.Contains("Nail_Finger") || n.Contains("Tattoo");
                if(!shirt && !limb)continue;
                var source=filter.sharedMesh;if(source==null)continue;
                var posed=shirt && !player?TrimCustomerShirt(source,filter.transform):Object.Instantiate(source);
                var vertices=posed.vertices;
                for(int i=0;i<vertices.Length;i++)
                {
                    Vector3 p=filter.transform.TransformPoint(vertices[i]);float side=p.x<0?-1:1;
                    float weight=shirt?Mathf.SmoothStep(0,1,Mathf.InverseLerp(player?12.5f:17f,player?20f:25f,Mathf.Abs(p.x))):1;
                    if(shirt && !player && p.y<115f)weight=0;
                    var pivot=new Vector3(side*16,124.5f,0);
                    Vector3 bent=pivot+ArmRotation(side,angle,player)*(p-pivot);
                    if(player) { float reach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(16,65,Mathf.Abs(p.x)));bent.y-=5f*reach;bent.z+=30f*reach; }
                    vertices[i]=filter.transform.InverseTransformPoint(Vector3.Lerp(p,bent,weight));
                }
                posed.vertices=vertices;
                posed.RecalculateNormals();posed.RecalculateBounds();
                filter.sharedMesh=SaveMesh(posed,role+"_"+n);
                r.ResetBounds();
            }
            foreach(float side in new[]{-1f,1f})
                Sleeve(model,role,side,angle,player);
        }
        struct ShirtVertex
        {
            public Vector3 p,n; public Vector2 uv;
            public static ShirtVertex Lerp(ShirtVertex a,ShirtVertex b,float t) => new ShirtVertex {p=Vector3.Lerp(a.p,b.p,t),n=Vector3.Lerp(a.n,b.n,t).normalized,uv=Vector2.Lerp(a.uv,b.uv,t)};
        }
        // Retain the original torso; replace only the T-pose sleeve extensions.
        static Mesh TrimCustomerShirt(Mesh source,Transform space)
        {
            var positions=source.vertices;var normals=source.normals;var uvs=source.uv;
            var vertices=new List<Vector3>();var outputNormals=new List<Vector3>();var outputUV=new List<Vector2>();
            var lookup=new Dictionary<(Vector3,Vector3,Vector2),int>();
            var mesh=new Mesh { name=source.name, indexFormat=IndexFormat.UInt32 };
            var submeshes=new List<int[]>();
            for(int sub=0;sub<source.subMeshCount;sub++)
            {
                var triangles=source.GetTriangles(sub);var result=new List<int>();
                for(int t=0;t<triangles.Length;t+=3)
                {
                    var polygon=new List<ShirtVertex>();
                    for(int j=0;j<3;j++){int i=triangles[t+j];polygon.Add(new ShirtVertex{p=positions[i],n=normals[i],uv=uvs.Length>i?uvs[i]:Vector2.zero});}
                    foreach(float side in new[]{-1f,1f})
                    {
                        if(polygon.Count==0)break;
                        var clipped=new List<ShirtVertex>();var previous=polygon[polygon.Count-1];
                        float before=12.8f-side*space.TransformPoint(previous.p).x;
                        foreach(var current in polygon)
                        {
                            float distance=12.8f-side*space.TransformPoint(current.p).x;
                            if((distance>=0)!=(before>=0))clipped.Add(ShirtVertex.Lerp(previous,current,before/(before-distance)));
                            if(distance>=0)clipped.Add(current);
                            previous=current;before=distance;
                        }
                        polygon=clipped;
                    }
                    if(polygon.Count<3)continue;
                    var indices=new List<int>();
                    foreach(var v in polygon)
                    {
                        var key=(v.p,v.n,v.uv);
                        if(!lookup.TryGetValue(key,out int index)){index=vertices.Count;lookup.Add(key,index);vertices.Add(v.p);outputNormals.Add(v.n);outputUV.Add(v.uv);}
                        indices.Add(index);
                    }
                    for(int j=1;j<indices.Count-1;j++){result.Add(indices[0]);result.Add(indices[j]);result.Add(indices[j+1]);}
                }
                submeshes.Add(result.ToArray());
            }
            mesh.SetVertices(vertices);mesh.SetNormals(outputNormals);mesh.SetUVs(0,outputUV);mesh.subMeshCount=submeshes.Count;
            for(int sub=0;sub<submeshes.Count;sub++)mesh.SetTriangles(submeshes[sub],sub);
            mesh.RecalculateBounds();return mesh;
        }
        static void Sleeve(GameObject model,string role,float side,float angle,bool player)
        {
            Vector3 a=new Vector3(side*14f,124.5f,0);
            Vector3 pivot=new Vector3(side*16,124.5f,0);
            Vector3 b=pivot+ArmRotation(side,angle,player)*new Vector3(side*12.5f,0,0);
            Vector3 axis=(b-a).normalized;
            Vector3 u=Vector3.Cross(axis,Vector3.forward).normalized;
            Vector3 v=Vector3.Cross(axis,u).normalized;
            const int segments=24;
            float[] lengths={0,.25f,.85f,1};float[] radii=player?new[]{7.3f,7.3f,6.1f,6.0f}:new[]{5.5f,5.5f,5.1f,5.0f};
            var vertices=new List<Vector3>();var triangles=new List<int>();
            for(int ring=0;ring<lengths.Length;ring++)
                for(int i=0;i<=segments;i++)
                {
                    float theta=2*Mathf.PI*i/segments;
                    Vector3 p=Vector3.Lerp(a,b,lengths[ring])+(u*Mathf.Cos(theta)+v*Mathf.Sin(theta))*radii[ring];
                    vertices.Add(model.transform.InverseTransformPoint(p));
                }
            for(int ring=0;ring<lengths.Length-1;ring++)for(int i=0;i<segments;i++)
            {
                int x=ring*(segments+1)+i;int y=x+segments+1;
                triangles.Add(x);triangles.Add(x+1);triangles.Add(y);
                triangles.Add(x+1);triangles.Add(y+1);triangles.Add(y);
            }
            var mesh=new Mesh();mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            var go=new GameObject("Fitted sleeve "+(side<0?"left":"right"),typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(model.transform,false);
            go.GetComponent<MeshFilter>().sharedMesh=SaveMesh(mesh,role+"_FittedSleeve_"+(side<0?"L":"R"));
            go.GetComponent<MeshRenderer>().sharedMaterial=player?Mat("Player ivory sleeves","E3DFC7"):Mat("Customer dusty blue shirt","6D8990");
            if(!player)
            {
                var shoulder=GameObject.CreatePrimitive(PrimitiveType.Sphere);shoulder.name="Fitted shoulder "+(side<0?"left":"right");
                shoulder.transform.SetParent(model.transform,false);shoulder.transform.position=new Vector3(side*14,124.5f,.5f);
                var scale=model.transform.lossyScale;shoulder.transform.localScale=new Vector3(12f/scale.x,10f/scale.y,9f/scale.z);
                shoulder.GetComponent<Renderer>().sharedMaterial=go.GetComponent<Renderer>().sharedMaterial;
                Object.DestroyImmediate(shoulder.GetComponent<Collider>());
            }
        }
        static void Lighting()
        {
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=Hex("C7D1CB");RenderSettings.ambientEquatorColor=Hex("9E9C86");RenderSettings.ambientGroundColor=Hex("67604B");RenderSettings.ambientIntensity=1;
            RenderSettings.skybox=null;RenderSettings.fog=false;QualitySettings.shadowDistance=24;QualitySettings.antiAliasing=4;
            var sun=new GameObject("Soft afternoon daylight",typeof(Light));sun.transform.SetParent(root);sun.transform.rotation=Quaternion.Euler(42,-155,0);
            var l=sun.GetComponent<Light>();l.type=LightType.Directional;l.color=Hex("FFF0D4");l.intensity=1.1f;l.shadows=LightShadows.Soft;l.shadowStrength=.55f;RenderSettings.sun=l;
            var key=new GameObject("Counter conversation fill",typeof(Light));key.transform.SetParent(root);key.transform.position=new Vector3(.1f,2.3f,.15f);key.transform.LookAt(new Vector3(0,1.3f,1.75f));
            var k=key.GetComponent<Light>();k.type=LightType.Spot;k.color=Hex("FFF0D5");k.intensity=1.8f;k.range=5;k.spotAngle=95;k.shadows=LightShadows.None;
            var fill=new GameObject("Window fill",typeof(Light));fill.transform.SetParent(root);fill.transform.position=new Vector3(0,2.7f,5);fill.transform.rotation=Quaternion.Euler(25,180,0);
            var f=fill.GetComponent<Light>();f.type=LightType.Point;f.color=Hex("E5F0F2");f.intensity=1.1f;f.range=9;
        }
        static void Render(Camera camera,string path)
        {
            var rt=new RenderTexture(1600,900,24);camera.targetTexture=rt;camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;
            var image=new Texture2D(1600,900,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
            camera.targetTexture=null;RenderTexture.active=previous;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(image);
        }
    }
}
