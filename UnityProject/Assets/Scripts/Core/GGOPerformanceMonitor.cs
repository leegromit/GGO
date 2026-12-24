using System;

namespace GGO
{
    /// <summary>V0.5 阶段6：轻量性能采样（帧时间环形缓冲/平均/最大/GC 增量/内存峰值）。</summary>
    public class GGOPerformanceMonitor
    {
        readonly float[] samples;
        int count, next;
        float sum, max;
        int gcBase;
        bool hasGcBase;
        public long peakMemoryBytes { get; private set; }
        public int gcDelta { get; private set; }
        public int sampleCount { get { return count; } }
        public float averageMs { get { return count > 0 ? sum / count : 0f; } }
        public float maxMs { get { return max; } }
        public GGOPerformanceMonitor(int capacity = 600) { samples = new float[Math.Max(1, capacity)]; }
        public void Sample(float frameMs, int gcCount, long memoryBytes)
        {
            if (frameMs < 0f) frameMs = 0f;
            if (count == samples.Length) sum -= samples[next];
            samples[next] = frameMs; next = (next + 1) % samples.Length;
            if (count < samples.Length) count++;
            sum += frameMs; if (frameMs > max) max = frameMs;
            if (!hasGcBase) { gcBase = gcCount; hasGcBase = true; }
            gcDelta = Math.Max(0, gcCount - gcBase);
            if (memoryBytes > peakMemoryBytes) peakMemoryBytes = memoryBytes;
        }
        public void Reset()
        {
            count = 0; next = 0; sum = 0f; max = 0f; gcBase = 0; hasGcBase = false; gcDelta = 0; peakMemoryBytes = 0;
            Array.Clear(samples, 0, samples.Length);
        }
    }
}
