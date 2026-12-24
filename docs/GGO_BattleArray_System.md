
## V0.6.5 阶段3/4：新队独立战阵（8 队 16 套）与数据驱动 AI 站位
- 生成配置：BuildAll → cards=79 skills=96 leaders=6 formations=30 arrays=25 teams=15（赤足 9 套 + 新队 16 套）。
- 新增战阵（名称取自设定文档；站位/触发区域/效果参数为工程实现并标注待动画与实战核实）：
  - 三狮：弯月围城（lions_crescent_siege）、镜像弯月围城（lions_mirror_siege）
  - 探戈：探戈玫瑰阵（tango_rose_array）、花瓣绽放（tango_bloom_array）
  - 修罗门：幽灵战阵（shura_ghost_array）
  - 神盾：精密防守（shen_dun_precision_defense）、高空战术（shen_dun_high_ball_tactic）
  - 魔法幻影：掩眼法（phantom_veil）、闪闪攻击（phantom_spark_attack）、三人挡车（phantom_three_block）
  - 飞轮：沉角（wheel_sunken_corner）
  - 军狼：诺曼底战阵（wolf_normandy_array）、狙击轨迹战阵（wolf_sniper_array）
  - 大黄蜂：蜂群Z战阵（hornet_z_array）、蜂群三角攻击（hornet_triangle_attack）、蜂群三角阵（hornet_triangle_formation）
- 8 支队伍 TeamDef.battleArrayIds 已绑定各自独立战阵（不再为空）；柏亚斯/飞鸟/多哈哥/一清/恶魔之名仍无独立战阵（blockers 记录）。
- AI 站位：GGOBrain.ArrayHint 对非赤足队新增**数据驱动站位提示**（按战阵条件 zone 中心自动靠拢，先检查球权/球区前置条件；赤足 9 套保持原有专用分支不变）；防守相位允许新队战阵站位提示生效。
- 验证：新增 GGOV06NewArraysRunner 24/24 通过（8 队 battleArrayIds 可解析 + 16 套各自「站位满足→自动激活→扣能量→关键球员离开→解除」）；核心测试 302/302（新增 3 项 V0.6.5 测试）；端到端 6/6；多球队 8/8；正常启动无异常。
- 修复：战阵效果签名去重（hornet_triangle_formation passAccuracy=0.11、tango_rose_array passAccuracy=0.17）；phantom_spark_attack 的 Pair 距离范围放宽到 0.45–2.2（Scaled）使其可激活。
- 待完成：上述 5 队仍缺独立战阵；新队战阵名来自设定文档，具体站位/效果是否贴合原作动画待核实；柏亚斯/飞鸟等队领袖/控制者/替补同样待核实。
