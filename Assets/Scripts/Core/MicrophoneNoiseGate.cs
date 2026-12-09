using System;
namespace AnythingElse
{
    // Level-based soft gate, not a speech classifier or acoustic echo canceller.
    // Processes each captured mono block before PCM encoding/network transmission.
    public sealed class MicrophoneNoiseGate
    {
        public bool Enabled { get; set; } = true;
        public float ThresholdDb { get; set; } = -48f;
        public bool IsOpen { get; private set; }
        public float InputDb { get; private set; } = -100f;
        public float OutputDb { get; private set; } = -100f;
        float gain, hold;
        public void Reset(){gain=hold=0;IsOpen=false;InputDb=OutputDb=-100f;}
        public void Process(float[] samples,int count,int sampleRate)
        {
            if(samples==null || count<0 || count>samples.Length || sampleRate<=0)throw new ArgumentException("Invalid microphone block");
            if(count==0)return;
            double energy=0;
            for(int i=0;i<count;i++)energy+=samples[i]*samples[i];
            InputDb=Decibels(energy/count);
            if(!Enabled){gain=1;hold=0;IsOpen=true;OutputDb=InputDb;return;}
            float threshold=Math.Max(-65f,Math.Min(-20f,ThresholdDb));
            // A lower closing threshold prevents chatter around the opening level.
            if(InputDb>=threshold){IsOpen=true;hold=.18f;}
            else if(IsOpen && InputDb>=threshold-6f)hold=.18f;
            else if(IsOpen){hold-=count/(float)sampleRate;if(hold<=0)IsOpen=false;}
            float target=IsOpen?1f:0f;
            float smoothing=(float)Math.Exp(-1.0/(sampleRate*(IsOpen?.003:.09)));
            double outputEnergy=0;
            for(int i=0;i<count;i++)
            {
                gain=target+(gain-target)*smoothing;
                if(gain<.00001f)gain=0;
                samples[i]*=gain;
                outputEnergy+=samples[i]*samples[i];
            }
            OutputDb=Decibels(outputEnergy/count);
        }
        static float Decibels(double meanSquare)=>(float)(10*Math.Log10(Math.Max(meanSquare,1e-10)));
    }
}
