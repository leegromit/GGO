# GGO Match Balance Test Plan（阶段1）

- 矩阵 Runner：`GGO.EditorTools.GGOV041MatrixRunner.RunMatrix`；4 队两两对阵（12 有序主客/攻守方向）× 3 种子（20260714/15/16）= 36 场；2×30s；`applyGrowth=false`；`autoSkills=true`；领队高迅；默认阵型。
- 统计：胜平负/胜率、场均进球/失球、射门/射正、扑救、传球成功率、抢断/拦截、绝招、战阵、短传/直塞/长传/盘带/反击。
- 结果：赤足 44.4%、柏亚斯 16.7%、森巴 50.0%、三狮 27.8%；详见 `artifacts/unity-v041-matrix.json` 与 `docs/UNITY_V041_AI_OPTIMIZATION.md`。
- 后续：扩展 2×45s/2×90s、不同领队/阵型/战术、更多种子；区分自动演示/夹具/自然比赛/人工操作。
