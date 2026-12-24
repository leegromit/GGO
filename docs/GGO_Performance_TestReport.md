# GGO Performance Test Report（阶段6，部分）

- 音效声部池：`GGOAudioPool` 上限 16；达到上限拒绝新声部并记录 rejectedCount；播放后按 clip.length 释放；Reset 清空。
- 核心测试：258/258（新增 3 项音效声部池测试 + 3 项性能采样测试）。
- 构建：Succeeded，0 errors，71,070,376 bytes；正常启动 7 秒无异常；多球队演示 8/8。
- 新增 GGOPerformanceMonitor：600 样本环形缓冲、平均/最大帧时间、GC 增量、内存峰值；GGOApp 每帧采样并每 5 秒输出 GGO_PERF。实测多球队演示 28 秒：avgMs=22.99、maxMs=3477.26（首帧启动）、samples=587、gcDelta=58、peakMemMB=18.7。新增 -perfdemo 多场连续性能采样：3 场 2×5s 连续比赛，match_1 avgMs=16.79/gcDelta=36/peakMemMB=12.0；match_2 avgMs=16.68/gcDelta=60/peakMemMB=16.9；match_3 avgMs=16.70/gcDelta=91/peakMemMB=16.9；maxMs=3672.77 为首帧启动开销；内存峰值在 match_2 后稳定。特效对象池：GGOView 新增 8 个 Flare 光源池（PoolFlare），AddFlare 复用、到期隐藏并回池，不再每次 Destroy/New；粒子池 140、圆环池 18 沿用。新增 -camerademo 镜头频繁切换专项：比赛中每 0.5s 切换战术/追球/场边镜头共 12 次；实测 avgMs=25.20、maxMs=3499.95（首帧启动）、samples=424、gcDelta=19、peakMemMB=11.2；camera_demo_complete => ok。尚未完成：更长时长（2×45/90s）多场、正式性能报告。
