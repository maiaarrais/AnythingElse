#if ANYTHING_ELSE_ELEVENLABS
using System;
using System.IO;
using System.Reflection;
using ElevenLabs.Agents;
using UnityEditor;
using UnityEngine;
namespace AnythingElse.Editor
{
    // Offline check of actual native capture -> processor -> encoded network chunk.
    [InitializeOnLoad] internal static class CafeNoiseGateChecks
    {
        const string Request="Library/AnythingElse/check-noise-gate.request";
        const string Result="Library/AnythingElse/noise-gate-checks.txt";
        static bool running;
        static CafeNoiseGateChecks(){EditorApplication.update+=Tick;}
        [MenuItem("Anything Else/Check microphone noise gate (offline)")]
        static void RequestCheck(){Directory.CreateDirectory("Library/AnythingElse");File.WriteAllText(Request,"");}
        static void Check(bool ok,string label){File.AppendAllText(Result,(ok?"PASS ":"FAIL ")+label+"\n");if(!ok)throw new Exception(label);}
        static void Tick()
        {
            if(running || !File.Exists(Request) || EditorApplication.isCompiling)return;
            File.Delete(Request);Run();
        }
        static async void Run()
        {
            running=true;object input=null;Type type=null;
            File.WriteAllText(Result,"Native noise-gate encoding checks — no microphone or network opened\n");
            try
            {
                foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())
                {type=assembly.GetType("ElevenLabs.Native.UnityMicrophoneInput");if(type!=null)break;}
                Check(type!=null,"Native microphone controller loaded");
                var gate=new MicrophoneNoiseGate();int processed=0;
                Action<float[],int,int> processor=(samples,count,rate)=>{processed++;gate.Process(samples,count,rate);};
                input=Activator.CreateInstance(type,BindingFlags.Instance|BindingFlags.NonPublic,null,new object[]{new FormatConfig("pcm",16000),null,processor},null);
                byte[] encoded=null;
                Action<byte[]> receive=bytes=>encoded=bytes;
                type.GetEvent("AudioChunkAvailable").AddEventHandler(input,receive);
                var stage=type.GetMethod("TestSeam_StageFloatBuffer",BindingFlags.Instance|BindingFlags.NonPublic);
                var emit=type.GetMethod("EmitChunkFromFloatBuffer",BindingFlags.Instance|BindingFlags.NonPublic);
                var samples=new float[400];Array.Fill(samples,.0002f);
                stage.Invoke(input,new object[]{samples});emit.Invoke(input,null);
                Check(processed==1 && encoded!=null && Array.TrueForAll(encoded,b=>b==0),"Quiet room produces silent encoded PCM before transmission");
                Array.Fill(samples,.1f);
                for(int i=0;i<4;i++){stage.Invoke(input,new object[]{samples});emit.Invoke(input,null);}
                Check(Array.Exists(encoded,b=>b!=0) && gate.IsOpen,"Speech-level samples pass into encoded PCM");
                var raw=(float[])type.GetField("_floatBuffer",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(input);
                Check(Math.Abs(raw[0]-.1f)<.000001,"Raw input remains available for metering");
                gate.Enabled=false;Array.Fill(samples,.0002f);stage.Invoke(input,new object[]{samples});emit.Invoke(input,null);
                Check(Array.Exists(encoded,b=>b!=0),"Bypass sends low-level samples without gating");
                await (Awaitable)type.GetMethod("SetMuted").Invoke(input,new object[]{true});
                Array.Fill(samples,.1f);stage.Invoke(input,new object[]{samples});emit.Invoke(input,null);
                Check(Array.TrueForAll(encoded,b=>b==0),"Speaker-echo mute wins even with bypass or loud samples");
                File.AppendAllText(Result,"COMPLETE\n");Debug.Log("Native microphone noise-gate checks passed.");
            }
            catch(Exception ex){File.AppendAllText(Result,"ERROR "+ex+"\n");Debug.LogError("Noise gate check failed: "+ex);}
            finally
            {
                if(input!=null && type!=null)await (Awaitable)type.GetMethod("Close").Invoke(input,null);
                running=false;
            }
        }
    }
}
#endif
