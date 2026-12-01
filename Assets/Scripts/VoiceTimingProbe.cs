using System;
using System.Globalization;
using System.IO;
using UnityEngine;
namespace AnythingElse
{
 public sealed class VoiceTimingProbe : MonoBehaviour
 {
  [Range(0.001f, .2f)] public float inputThreshold = .025f;
  [Range(0.001f, .2f)] public float outputThreshold = .01f;
  public string Latest { get; private set; } = "No timing sample yet";
  double lastInput=-1; bool awaitingOutput; bool outputWasActive;
  string csvPath;
  public void ResetProbe() {lastInput=-1;awaitingOutput=false;outputWasActive=false;Latest="No timing sample yet";}
  public void Observe(float input, float output)
  {
   double now=Time.realtimeSinceStartupAsDouble;
   bool outputActive=output>outputThreshold;
   // Suppress likely echo while the customer is speaking. Real interruptions need waveform review.
   if(input>inputThreshold && !outputActive) {lastInput=now;awaitingOutput=true;}
   if(outputActive && !outputWasActive && awaitingOutput && lastInput>=0)
   {
    double ms=(now-lastInput)*1000;awaitingOutput=false;
    Latest="Estimated reply gap: "+ms.ToString("F0",CultureInfo.InvariantCulture)+" ms";
    Debug.Log(Latest+" (level-based; verify with recording)");
    if(csvPath!=null) File.AppendAllText(csvPath,DateTime.UtcNow.ToString("o")+","+ms.ToString("F1",CultureInfo.InvariantCulture)+"\n");
   }
   outputWasActive=outputActive;
  }
  // Recording is opt-in; no transcripts or microphone recordings are written.
  public void BeginCsv()
  {
   csvPath=Path.Combine(Application.persistentDataPath,"voice-timing-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".csv");
   File.WriteAllText(csvPath,"utc,estimated_gap_ms\n");Debug.Log("Timing CSV: "+csvPath);
  }
 }
}
