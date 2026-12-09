using System;
using System.Collections.Generic;
namespace AnythingElse
{
    // Calibrate a level gate from quiet-room samples, without retaining microphone audio.
    public sealed class QuietRoomCalibration
    {
        readonly List<float> levels=new List<float>();
        public int Count=>levels.Count;
        public void Reset()=>levels.Clear();
        public void Observe(float db){if(!float.IsNaN(db)&&!float.IsInfinity(db))levels.Add(Math.Max(-100f,Math.Min(0f,db)));}
        public bool TryThreshold(out float threshold,out float roomLevel)
        {
            threshold=-48f;roomLevel=-100f;if(levels.Count<20)return false;
            var sorted=levels.ToArray();Array.Sort(sorted);
            // An occasional transient should not set the entire room's threshold.
            roomLevel=sorted[(int)Math.Floor((sorted.Length-1)*.90)];
            threshold=Math.Max(-65f,Math.Min(-20f,roomLevel+8f));return true;
        }
    }
}
