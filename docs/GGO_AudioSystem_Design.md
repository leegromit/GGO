# GGO Audio System Design（阶段6，部分）

- 统一混音：`GGOAudioMix`（Master/Music/Sfx），支持主音量、静音、音乐/音效独立音量、单次音效衰减、0..1 钳制、null 安全。
- 设置接入：`GGOSaveSettings` 的 masterVolume/musicVolume/sfxVolume/muted 保存到统一存档；`ApplyAudioSettings` 应用到 `AudioListener.volume`、`sfxSource.volume`、`musicSource.volume`；启动时读取 slot1 设置。
- 音效：现有 `PlaySfx` 使用 `GGOAudioMix.Sfx(audioSettings, vol)`，静音/0 音量不播放；HUD 静音按钮使用主音量。
- 已实现：程序化 8 秒循环 BGM（musicSource）、场景 pitch 切换（menu/match/report）、音量由 GGOAudioMix.Music 控制。已实现：GGOAudioPool 音效声部池（上限16，播放后释放，拒绝计数）；尚未完成：长时间泄漏曲线、赛事/剧情专属音频、正式性能报告。
