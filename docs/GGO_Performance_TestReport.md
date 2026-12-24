# GGO Performance Test Report（阶段6，正式汇总）

## 环境
- Unity 2022.3.62f3c1；Windows x64；内置前向管线；自研确定性物理。
- 构建：V0.5.35，Succeeded，0 errors，71,076,008 bytes。

## 实测数据
| 场景 | 结果 |
|---|---|
| 多场连续（-perfdemo，3 场 2×5s） | match_1 avgMs=16.79/gcDelta=36/peakMemMB=12.0；match_2 avgMs=16.68/gcDelta=60/peakMemMB=16.9；match_3 avgMs=16.70/gcDelta=91/peakMemMB=16.9；maxMs=3672.77 首帧启动；内存峰值 match_2 后稳定 |
| 镜头频繁切换（-camerademo，12 次/0.5s） | avgMs=25.20、maxMs=3499.95（首帧启动）、samples=424、gcDelta=19、peakMemMB=11.2；无异常 |
| 音效声部池 | 上限 16；达到上限拒绝新声部并记录 rejectedCount；播放后按 clip.length 释放 |
| 特效光源池 | Flare 池 8；AddFlare 复用、到期隐藏回池，不再每次 Destroy/New；粒子池 140/圆环池 18 |
| 音频混音 | GGOAudioMix 主/音乐/音效/静音/钳制；程序化 8 秒循环 BGM；menu/match/report pitch 切换 |

## 结论
- 多场连续平均帧时间约 16.7ms（约 60fps），内存峰值在第二场后稳定。
- 镜头频繁切换平均约 25.2ms（约 40fps），无异常；首帧启动开销需在正式发布说明中注明。
- 新增 -longperfdemo 单场 2×45s 长时测试：avgMs=16.72、maxMs=3510.66（首帧启动）、samples=600、gcDelta=207、peakMemMB=11.3；long_perf_complete => ok。新增 -longperfdemo90 单场 2×90s 长时测试：avgMs=16.75、maxMs=3473.65（首帧启动）、samples=600、gcDelta=387、peakMemMB=11.3；long_perf90_complete => ok。尚未完成：更多球队/赛事组合性能、正式发布性能验收。
