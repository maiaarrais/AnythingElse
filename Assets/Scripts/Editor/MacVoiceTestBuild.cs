#if UNITY_EDITOR_OSX
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace AnythingElse.Editor
{
    internal static class MacVoiceTestBuild
    {
        [MenuItem("Anything Else/Build macOS voice test")]
        static void Build()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("Stop Play mode before building the voice test.");
                return;
            }
            string target = Path.GetFullPath("Builds/AnythingElseVoiceTest.app");
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { "Assets/Scenes/CafeEncounter.unity" },
                locationPathName = target,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException("macOS voice-test build failed: " + report.summary.result);
            Debug.Log("macOS voice test built: " + target);
            EditorUtility.RevealInFinder(target);
        }
    }
}
#endif
