# 最新测试包手机交付

2026-11-30，按用户“打包到手机上”执行 `python -X utf8 Tools/Mobile/mobile_test.py`，重新构建最新热更程序集、内置资源和APK，使用ADB覆盖安装并自动启动，未卸载或清除应用数据。

- 构建ID：2741e52b74874607a1eb4b4211736416，succeeded，APK 89,369,715字节，`Builds/Android/little-game.apk`。
- 测试包：com.littlegame.teardown.dev，IL2CPP ARM64，手机BRA-AL00，序列号9CN0224806044434。
- 真机截图1216×2688，竖屏、中文、模型和招募卡正常。首次启动显示1金币、0/3上阵、0/6候补，招募弹窗自动打开，未恢复旧军团。
- ADB实际触屏tap购买首张1金币骑士，余额降至0、首名自动上场，弹窗收起；tap开始战斗，正常第一波结束，本波伤害138，过波6金币、人口经验2/4。底栏交战时常驻，无旧暂停/倍速入口。没有MCP调试刷兵、跳波或改数值。
- 路肩修复包含在最新包中，波后场景截图已查看；当前未在手机端读取合批网格坐标，精确offset验证见Editor报告 `Reports/Combat/20261130-roadside-landmarks.md`。
- 启动和触屏战斗期间日志未检测到E Unity、FATAL EXCEPTION、Fatal signal或E CRASH。result.json、touch-result.json保存前台Activity与PID证据。
- 结束后重新启动游戏，再次显示1金币空军团及招募弹窗，游戏留在手机前台供用户试玩，最终PID12709。

截图：screen.png（首屏）、02-first-purchase.png（购买）、03-fighting.png（交战）、04-wave-result.png（第一波完成）、05-ready-for-play.png（重新启动、交付状态），均已逐张查看。没有进行真机十波或性能专项测试，不能将Editor性能结论套用到手机。
