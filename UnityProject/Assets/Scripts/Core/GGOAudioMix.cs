using UnityEngine;

namespace GGO
{
    /// <summary>V0.5 阶段6：统一音频混音计算（主音量/静音/音乐/音效/单次音效衰减）。</summary>
    public static class GGOAudioMix
    {
        public static float Master(GGOSaveSettings s) { return s == null || s.muted ? 0f : Mathf.Clamp01(s.masterVolume); }
        public static float Music(GGOSaveSettings s) { return s == null ? 0f : Master(s) * Mathf.Clamp01(s.musicVolume); }
        public static float Sfx(GGOSaveSettings s, float clipVolume = 1f) { return s == null ? 0f : Master(s) * Mathf.Clamp01(s.sfxVolume) * Mathf.Clamp01(clipVolume); }
    }
}
