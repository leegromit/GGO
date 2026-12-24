using System;
using UnityEngine;

namespace GGO
{
    [Serializable]
    public struct V2
    {
        public float x, z;
        public V2(float x, float z) { this.x = x; this.z = z; }
        public static V2 operator +(V2 a, V2 b) => new V2(a.x + b.x, a.z + b.z);
        public static V2 operator -(V2 a, V2 b) => new V2(a.x - b.x, a.z - b.z);
        public static V2 operator *(V2 a, float s) => new V2(a.x * s, a.z * s);
        public float Length => Mathf.Sqrt(x * x + z * z);
        public V2 Normalized { get { float l = Length; return l > 1e-6f ? new V2(x / l, z / l) : new V2(0, 0); } }
        public static float Dist(V2 a, V2 b) => Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z));
        public static float Dot(V2 a, V2 b) => a.x * b.x + a.z * b.z;
        public static V2 Lerp(V2 a, V2 b, float t) => new V2(Mathf.Lerp(a.x, b.x, t), Mathf.Lerp(a.z, b.z, t));
        public static V2 Perp(V2 a) => new V2(-a.z, a.x);
    }

    [Serializable]
    public struct V3
    {
        public float x, y, z;
        public V3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static V3 operator +(V3 a, V3 b) => new V3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static V3 operator *(V3 a, float s) => new V3(a.x * s, a.y * s, a.z * s);
    }

    public static class M
    {
        public static float Clamp(float v, float lo, float hi) => v < lo ? lo : v > hi ? hi : v;
        public static float Clamp01(float v) => Clamp(v, 0f, 1f);
        public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);
        public static float Damp(float current, float target, float lambda, float dt) => target + (current - target) * Mathf.Exp(-lambda * dt);
        public static float Sigmoid(float x) => 1f / (1f + Mathf.Exp(-x));
        public static float AngleTo(V2 from, V2 to) => Mathf.Atan2(to.z - from.z, to.x - from.x);
        public static V2 DirFromAngle(float a) => new V2(Mathf.Cos(a), Mathf.Sin(a));
        public static float TurnToward(float current, float target, float maxDelta)
        {
            float diff = Mathf.DeltaAngle(current * Mathf.Rad2Deg, target * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            if (Mathf.Abs(diff) <= maxDelta) return target;
            return current + Mathf.Sign(diff) * maxDelta;
        }
    }

    /// <summary>确定性伪随机（mulberry32），同种子同输入 → 同结果。</summary>
    public class GGORng
    {
        uint a;
        public GGORng(int seed) { a = (uint)seed; }
        public float Next()
        {
            a += 0x6D2B79F5u;
            uint t = a;
            t = (t ^ (t >> 15)) * (t | 1u);
            t ^= t + (t ^ (t >> 7)) * (t | 61u);
            return ((t ^ (t >> 14)) & 0xFFFFFFFFu) / 4294967296f;
        }
        public float Range(float lo, float hi) => lo + (hi - lo) * Next();
        public float Gaussian() => (Next() + Next() + Next() + Next() - 2f) * 0.7f;
    }
}
