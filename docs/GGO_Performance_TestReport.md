# GGO Performance Test Report（阶段6，部分）

- 音效声部池：`GGOAudioPool` 上限 16；达到上限拒绝新声部并记录 rejectedCount；播放后按 clip.length 释放；Reset 清空。
- 核心测试：258/258（新增 3 项音效声部池测试 + 3 项性能采样测试）。
- 构建：Succeeded，0 errors，71,066,792 bytes；正常启动 8 秒无异常；多球队演示 8/8。
- 新增 GGOPerformanceMonitor：600 样本环形缓冲、平均/最大帧时间、GC 增量、内存峰值；GGOApp 每帧采样并每 5 秒输出 GGO_PERF。实测多球队演示 28 秒：avgMs=22.99、maxMs=3477.26（首帧启动）、samples=587、gcDelta=58、peakMemMB=18.7。尚未完成：多场连续长时间泄漏曲线、特效对象池、镜头频繁切换专项性能、正式性能报告。
