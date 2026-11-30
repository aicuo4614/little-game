# 路肩地标过波残留

2026-11-30 用户报告第一波结束后 RoadsideLandmarks_Batch_2 残留。

## 定位

`CourtyardEnvironment.BuildRoadsideLandmarks` 创建7个路肩装饰实例，按材质合成4组网格。当前创建顺序为 stone / dark / pale / blue，Batch_2为pale（Carved capstone）组，对应右侧 x=5.62、z=3.22、高2.5的pillar。编号来自材质分组顺序，不能视为永久资源ID。该组不是怪物尸体、技能特效或对象池残留。

原实现中RoadsideLandmarks挂在环境根节点，但没有进入roadChunks/farChunks，也没有其他位置更新。BattleSceneControl在过波/奖励及准备阶段驱动道路滚动；Apply只更新道路块和远景块。因此路面继续移动而地标固定，显得留下了石柱或残片。不是第一波清敌漏删单位，也不是合批源模型没有销毁。

## 修复

保留路肩地标根节点，在Apply中使用与道路完全相同的roadMove向-X移动。起始地标随行军自然离场，不循环刷回，不在清波时突然删除。战斗/暂停时roadMove=0，保持与道路一致。

MCP get_view.presentation.environment增加roadsideLandmarks：mode、offsetX和各batch的名称/材质，便于区分具体合批物件和检查地面滚动同步。现有操作/参数不变，无新增资源来源。

## 验证边界

已检查源码、调用链及diff空白。初始MCP短暂断连，自动重连后编译成功。进入本项目Play，用正常buy_recruit(0)购买首名骑士、start_wave开战，无生成敌人/改数值/跳波；第一波自然结束进入WaveResult，骑士HP320。实际find_game_object确认Batch_2位于RoadsideLandmarks下、材质诊断为Carved capstone。get_view的地标offsetX=-32.1066628，与道路scrollOffset=32.11的差仅为诊断舍入，地标已随道路向左离场。01-wave-start.png与02-wave-result.png均已查看。Console Error/Exception各0条。

保留4个合批网格并移出视野，未声称销毁或回收，避免一次性地标重新刷回。没有重启服务、操作Demo工程、构建或安装手机包；Editor结果不代表手机验收。
