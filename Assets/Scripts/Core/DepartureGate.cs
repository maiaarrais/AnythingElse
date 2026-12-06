namespace AnythingElse
{
    // A terminal encounter waits briefly for a farewell, never forever for a stale voice mode.
    public sealed class DepartureGate
    {
        float readyAt = -1, quietAt = -1;
        public bool Leaving { get; private set; }
        public void Reset() { readyAt = quietAt = -1; Leaving = false; }
        public bool ShouldLeave(float now, bool ready, bool speaking)
        {
            if (!ready) { readyAt = quietAt = -1; Leaving = false; return false; }
            if (Leaving) return true;
            if (readyAt < 0) readyAt = now;
            if (speaking) quietAt = -1;
            else if (quietAt < 0) quietAt = now;
            Leaving = now - readyAt >= 6f || (now - readyAt >= 1.25f && quietAt >= 0 && now - quietAt >= .35f);
            return Leaving;
        }
    }
}
