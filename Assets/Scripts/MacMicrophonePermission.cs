using System;
using System.Threading;
using UnityEngine;
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
using System.Runtime.InteropServices;
#endif
namespace AnythingElse
{
    internal static class MacMicrophonePermission
    {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        [DllImport("AnythingElseMicrophone")] static extern int AEMicrophoneAuthorizationStatus();
        [DllImport("AnythingElseMicrophone")] static extern void AERequestMicrophoneAuthorization();
#endif
        public static string Status
        {
            get
            {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
                try
                {
                    switch (AEMicrophoneAuthorizationStatus())
                    {
                        case 0: return "macOS access: not requested/undecided";
                        case 1: return "macOS access: restricted";
                        case 2: return "macOS access: denied";
                        case 3: return "macOS access: allowed";
                        default: return "macOS access: missing usage description";
                    }
                }
                catch (Exception ex) { return "Permission helper: " + ex.GetType().Name; }
#else
                return "Microphone permission managed by this platform";
#endif
            }
        }
        public static async Awaitable EnsureAsync(CancellationToken cancellationToken)
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            int status = AEMicrophoneAuthorizationStatus();
            if (status == -1) throw new InvalidOperationException("The app is missing its microphone usage description.");
            if (status == 0)
            {
                AERequestMicrophoneAuthorization();
                float deadline = Time.realtimeSinceStartup + 45f;
                while ((status = AEMicrophoneAuthorizationStatus()) == 0)
                {
                    if (Time.realtimeSinceStartup >= deadline)
                        throw new InvalidOperationException("macOS did not finish the microphone request. Quit Unity and reopen with Tools/Open-Unity.command, then Test mic again.");
                    await Awaitable.NextFrameAsync(cancellationToken);
                }
            }
            if (status != 3)
                throw new InvalidOperationException("Microphone access denied or restricted. Enable Unity in System Settings → Privacy & Security → Microphone, then restart Unity.");
#else
            await Awaitable.MainThreadAsync();
#endif
        }
    }
}
