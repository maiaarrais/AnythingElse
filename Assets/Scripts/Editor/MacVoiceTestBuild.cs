#if UNITY_EDITOR_OSX
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace AnythingElse.Editor
{
    internal static class MacVoiceTestBuild
    {
        [MenuItem("Anything Else/Build presentation app")]
        static void BuildPresentation()
        {
            if (EditorApplication.isPlaying || EditorApplication.isCompiling)
            {
                Debug.LogError("Stop Play mode and wait for compilation before building the presentation app.");
                return;
            }
            string folder = Path.GetFullPath("Builds/Presentation");
            Directory.CreateDirectory(folder);
            string target = Path.Combine(folder, "Anything Else.app");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { "Assets/Scenes/CafeEncounter.unity" },
                locationPathName = target,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            });
            string summary = "Result: " + report.summary.result + "\nErrors: " + report.summary.totalErrors + "\nWarnings: " + report.summary.totalWarnings + "\nSize: " + report.summary.totalSize + " bytes\nDuration: " + report.summary.totalTime + "\nApp: " + target + "\n";
            File.WriteAllText(Path.Combine(folder, "build-result.txt"), summary);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException("Presentation build failed: " + summary);
            File.WriteAllText(Path.Combine(folder, "READ ME.txt"),
                "ANYTHING ELSE? — LITTLE CAFÉ\n\nOpen Anything Else.app. Internet is required for ElevenLabs conversation.\n\nFirst launch: allow microphone access when asked. In Audio, use Calibrate room and stay quiet for five seconds, then Test mic while speaking normally. Calibration is local; no recording is saved.\n\nPractice: choose a guest, click Talk, then greet them. Start shift begins a five-service day with automatic arrivals.\n\nP: collect payment. B: start coffee preparation when you are ready. E: hand over the prepared coffee. R: refund when due. The register and pickup area also offer the available actions.\n\nCustomers wait for you to ask the size; their answer updates the ticket. Payment leaves the coffee waiting for you to prepare it. Press B or Prepare coffee to start a short preparation, then E hands it over.\n\nThe ellipsis menu includes restart, audio settings, Reflect on last guest and Quit app. Prices are under little café. Command-Q also quits.\n\nRehearse with the presentation microphone and internet connection. Keep a short recorded demo as backup.\n");
            Debug.Log("Presentation app built: " + target);
            EditorUtility.RevealInFinder(target);
        }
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
