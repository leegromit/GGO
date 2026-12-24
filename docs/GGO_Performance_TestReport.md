# GGO Performance Test Report（阶段6，部分）

- 音效声部池：`GGOAudioPool` 上限 16；达到上限拒绝新声部并记录 rejectedCount；播放后按 clip.length 释放；Reset 清空。
- 核心测试：255/255（新增 3 项音效声部池测试）。
- 构建：Succeeded，0 errors，71,065,256 bytes；正常启动 7 秒无异常；多球队演示 8/8。
- 尚未完成：长时间（多场连续）帧时间/GC/对象数量采样、内存/资源泄漏曲线、特效对象池、镜头频繁切换性能、正式性能报告。
