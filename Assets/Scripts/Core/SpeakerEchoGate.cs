namespace AnythingElse
{
    // Turn-taking protection for native Unity capture, which has no acoustic echo cancellation.
    // Audio arrivals cover the lead-in; measured output covers queued playback and a short tail.
    public sealed class SpeakerEchoGate
    {
        float muteUntil = -1;
        public void Reset() => muteUntil = -1;
        public void AudioArrived(float now) => muteUntil = System.Math.Max(muteUntil, now + .45f);
        public bool ShouldMute(float now, float outputLevel, bool enabled)
        {
            if (!enabled) { Reset(); return false; }
            if (outputLevel > .001f) AudioArrived(now);
            return now < muteUntil;
        }
    }
}
