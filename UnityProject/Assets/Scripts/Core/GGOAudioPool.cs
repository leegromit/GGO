using UnityEngine;

namespace GGO
{
    /// <summary>V0.5 阶段6：音效并发声部上限（防止连续释放/叠加导致无限声部）。</summary>
    public class GGOAudioPool
    {
        public readonly int maxVoices;
        public int activeVoices { get; private set; }
        public int rejectedCount { get; private set; }
        public GGOAudioPool(int maxVoices = 16) { this.maxVoices = Mathf.Max(1, maxVoices); }
        public bool TryAcquire()
        {
            if (activeVoices >= maxVoices) { rejectedCount++; return false; }
            activeVoices++; return true;
        }
        public void Release() { activeVoices = Mathf.Max(0, activeVoices - 1); }
        public void Reset() { activeVoices = 0; rejectedCount = 0; }
    }
}
