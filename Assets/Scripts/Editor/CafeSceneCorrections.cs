using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AnythingElse.Editor
{
    public static class CafeSceneCorrections
    {
        const string Request="Library/AnythingElse/fix-scene.request";
        [InitializeOnLoadMethod] static void Watch(){EditorApplication.update+=Tick;}
        static void Tick()
        {
            if(!File.Exists(Request)||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;
            File.Delete(Request);Apply();
        }
        [MenuItem("Anything Else/Fix Little Café scene")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var scene=EditorSceneManager.GetActiveScene();
            if(scene.path!="Assets/Scenes/CafeEncounter.unity")throw new System.InvalidOperationException("Open the café scene first.");
            foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))
                if(t.name=="GEO_Mug" || t.name=="GEO_Coffee_Surface") {t.gameObject.SetActive(false);EditorUtility.SetDirty(t.gameObject);}
            CafeSceneAuthoring.RepairCustomerUpperBody();
            CafeServiceAuthoring.Build();
            foreach(var text in Object.FindObjectsByType<TextMesh>())
            {
                text.text=text.text.Replace("CAFÉ DU COIN","LITTLE CAFÉ").Replace("CAFE DU COIN","LITTLE CAFÉ");
                EditorUtility.SetDirty(text);
            }
            EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
            Debug.Log("Little Café scene corrected: mug hidden, register moved closer, customer torso pose repaired and branding updated.");
        }
    }
}
