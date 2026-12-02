using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using System;
namespace AnythingElse.Editor
{
    public static class CafeSetup
    {
        [MenuItem("Anything Else/Open first encounter")]
        public static void OpenScene() => EditorSceneManager.OpenScene("Assets/Scenes/CafeEncounter.unity");
        [MenuItem("Anything Else/Attach imported café")]
        public static void AttachCafe()
        {
            var boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>();
            if(boot==null) { OpenScene();boot=UnityEngine.Object.FindAnyObjectByType<CafeBootstrap>(); }
            boot.cafePrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/TinyCafe/Tiny_Cafe_Scene_v006.blend");
            if(boot.cafePrefab==null) throw new InvalidOperationException("Blender import has not completed. Check the Console and Docs/SETUP.md.");
            boot.gameObject.name="Anything Else - First Encounter";
            EditorUtility.SetDirty(boot);EditorSceneManager.MarkSceneDirty(boot.gameObject.scene);EditorSceneManager.SaveOpenScenes();
            Debug.Log("Café linked to first encounter.");
        }
        static AddRequest install;
        [MenuItem("Anything Else/Install ElevenAgents (Unity 6.3+)")]
        public static void InstallSdk()
        {
            string[] numbers=Application.unityVersion.Split('.');
            if(int.Parse(numbers[0])<6000 || (int.Parse(numbers[0])==6000 && int.Parse(numbers[1])<3))
            { EditorUtility.DisplayDialog("Unity 6.3 required","Open this project in Unity 6000.3.0f1 or later before installing ElevenAgents.","OK");return; }
            install=Client.Add("https://github.com/elevenlabs/unity.git#v0.1.0");
            EditorApplication.update+=CheckInstall;
        }
        static void CheckInstall()
        {
            if(install==null || !install.IsCompleted) return;
            EditorApplication.update-=CheckInstall;
            if(install.Status==StatusCode.Success) EnableBridge();
            else Debug.LogError("ElevenAgents installation failed: "+install.Error.message);
        }
        [MenuItem("Anything Else/Enable installed ElevenAgents bridge")]
        public static void EnableBridge()
        {
            bool found=false;
            foreach(var package in UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages()) if(package.name=="io.elevenlabs.agents") found=true;
            if(!found) { Debug.LogError("Install ElevenAgents first.");return; }
            var target=UnityEditor.Build.NamedBuildTarget.Standalone;
            var symbols=PlayerSettings.GetScriptingDefineSymbols(target);
            if(!symbols.Contains("ANYTHING_ELSE_ELEVENLABS")) PlayerSettings.SetScriptingDefineSymbols(target,symbols+";ANYTHING_ELSE_ELEVENLABS");
            PlayerSettings.SetApiCompatibilityLevel(target,ApiCompatibilityLevel.NET_Standard);
            Debug.Log("Set the macOS Microphone Usage Description in Player Settings before building.");
        }
    }
}
