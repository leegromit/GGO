using System;

namespace GGO
{
    /// <summary>V0.5 阶段6：轻量性能采样（帧时间环形缓冲/平均/最大/GC 增量/内存峰值）。</summary>
    public class GGOPerformanceMonitor
    {
        readonly float[] samples;
        int count, next;
        float sum, max;
        // V0.7.9：稳态指标——自上次 Reset 起仅统计 <=100ms 的帧（剔除启动/首帧加载等长帧），并单独计数长帧（hitch）。
        float steadySum, steadyMax;
        int steadyCount, hitchFrames;
        int gcBase;
        bool hasGcBase;
        public long peakMemoryBytes { get; private set; }
        public int gcDelta { get; private set; }
        public int sampleCount { get { return count; } }
        public float averageMs { get { return count > 0 ? sum / count : 0f; } }
        public float maxMs { get { return max; } }
        public float steadyAverageMs { get { return steadyCount > 0 ? steadySum / steadyCount : 0f; } }
        public float steadyMaxMs { get { return steadyMax; } }
        public int steadySamples { get { return steadyCount; } }
        public int hitchCount { get { return hitchFrames; } }
        public GGOPerformanceMonitor(int capacity = 600) { samples = new float[Math.Max(1, capacity)]; }
        public void Sample(float frameMs, int gcCount, long memoryBytes)
        {
            if (frameMs < 0f) frameMs = 0f;
            if (count == samples.Length) sum -= samples[next];
            samples[next] = frameMs; next = (next + 1) % samples.Length;
            if (count < samples.Length) count++;
            sum += frameMs; if (frameMs > max) max = frameMs;
            if (frameMs <= 100f) { steadySum += frameMs; steadyCount++; if (frameMs > steadyMax) steadyMax = frameMs; } else hitchFrames++;
            if (!hasGcBase) { gcBase = gcCount; hasGcBase = true; }
            gcDelta = Math.Max(0, gcCount - gcBase);
            if (memoryBytes > peakMemoryBytes) peakMemoryBytes = memoryBytes;
        }
        public void Reset()
        {
            count = 0; next = 0; sum = 0f; max = 0f; steadySum = 0f; steadyMax = 0f; steadyCount = 0; hitchFrames = 0; gcBase = 0; hasGcBase = false; gcDelta = 0; peakMemoryBytes = 0;
            Array.Clear(samples, 0, samples.Length);
        }
    }
}
