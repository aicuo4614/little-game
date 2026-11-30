# 角色绑点与 MCP 验收

2026-11-30，Unity 2022.3.62f3c1，工程 E:/Project/little-game。

## 查看结果

总览为 binding-review.png。四名角色分别有 Ranger-review.png、Knight-review.png、Mage-review.png 和 Skeleton_Minion-review.png，每张依次为待机正面、攻击正面、攻击侧面、行走斜面。左右手按角色自身左右定义。

图中黄色为头部、绿色为身体中心、橙色为脊柱、青色为左手、红色为右手、紫色为施法点 Custom1、白色为脚底。标记依据 Unity 相机投影 JSON 生成，原始渲染 PNG 和对应 JSON 同目录保存。引线终点表示三维点投影，身体内部点也会显示。

## 本次配置

| 角色 | 手部绑定 | Custom1 施法点 |
| --- | --- | --- |
| Ranger 游侠 | 左右 handslot 骨骼 | 左手持弓握点前方 0.08 本地单位 |
| Knight 骑士 | 左右 handslot 骨骼 | 右手握点前方 0.08 本地单位 |
| Mage 法师 | 左右 handslot 骨骼 | 右手掌前方 0.08 本地单位 |
| Skeleton_Minion 骷髅弩手 | 左右 handslot 骨骼 | EquippedCrossbow 局部 (0, 0.08, 1.10)，靠近模型前端 |

七个原有节点保留对象身份，重新挂接父骨骼。Root 挂在 root 骨骼上，局部高度 0.02。BodyCenter 随胸部，Spine 随脊柱，Head 随头骨。此前左右手和施法点均位于角色根下的固定估算位置，现在会随动作变化。

Ranger 当前预制体没有弓，Knight 没有剑盾，Mage 没有法杖，所以这些角色按实际手部设点。Skeleton_Minion 已有弩，发射点按当前弩前端设定。原有弩安装方向使其横向持握，武器朝向与完整技能释放时序仍需专门调校。

## MCP

扩展 little-game.character-editor，版本 1.0.0。通过 unity_extension_catalog 查询契约，通过 unity_extension_call 调用。

- catalog 查询角色和实体节点类型。
- open 打开同一个角色窗口和 Prefab Stage。
- read 返回 revision、绑定、骨架分页、网格与动画。
- edit 支持 bind、create、move、remove、auto。与窗口共用 CharacterBindingOperations。move 的 position 和 euler 为父骨骼局部变换。
- save 写入预制体及同目录 _Node_Data.json。
- undo 撤销最近一步。每次修改显式分组，并刷新 Inspector。
- capture 隔离克隆当前角色缓冲区，采样动画并导出 PNG 和节点投影 JSON。采样不会写回姿势。

写操作要求 allowWrite=true，edit、save、undo 必须提供 prefabPath 和最近一次 read 返回的 revision。其他客户端或窗口修改后，旧 revision 会被拒绝。

## 验证

- Unity 编译成功。
- 四名角色均通过 MCP 修改、保存、切换并重新打开，七个绑定路径保持在骨架内。
- 过期 revision、未启用 allowWrite、缺失父骨骼、重复节点创建均被拒绝。
- 创建 Custom3 后撤销会移除临时节点，原有七个绑定保持不变。复测 Console Error 为零。
- 每个角色采样待机 0 秒、攻击正面与侧面、行走 0.25 秒。法师攻击采样 0.40 秒，其他角色 0.55 秒。正面 yaw=0，侧面 yaw=90，行走 yaw=35。采样前后 revision 相同。
- 删除隔离副本里的所有 Node_ 节点后，绑点 JSON 可以重建挂点层级和变换，保存回读及技能预览 JSON 兼容检查通过。
- 正常 Play 使用种子 173 招募骑士、骷髅弩手和法师，部署并完成第一波，收到 wave_cleared。实战三名角色均有 UnitMono 的七个绑定，模型和动画正常加载。Console Error 为零，已退出 Play。
- 此次为编辑器与 Unity 验证。未构建手机包，也未完成全部技能逐帧发射时序验收。
