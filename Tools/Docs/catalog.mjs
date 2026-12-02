// 目录与页面路径共用一份清单，新增模块时在这里登记。
export const groups = [
  ['整体与关卡', [['战斗流程','overview/loop'],['开局规则','overview/start'],['主线章节','campaign/chapters'],['波次与出怪','campaign/waves'],['敌人与首领','campaign/enemies'],['过波与强化','campaign/rewards'],['胜负结算','campaign/results'],['副本','dungeons']]],
  ['招募与部署', [['招募操作','recruitment/shop'],['招募概率','generated/probabilities'],['英雄价格','generated/prices'],['金币收支','generated/economy'],['人口与经验','generated/population'],['候补','recruitment/bench'],['部署与布阵','recruitment/deploy'],['升星','recruitment/merge']]],
  ['英雄与羁绊', [['羁绊','heroes/synergy-design'],['羁绊计数与交互','heroes/synergy-rules'],['旧运行羁绊配表','generated/synergies'],['英雄范围','heroes/roster'],['赤蔷骑士','heroes/knight']]],
  ['战斗规则', [['属性与伤害','combat/properties'],['技能与法力','combat/skills'],['增益与状态','combat/status'],['索敌与导航','combat/navigation'],['伤亡与恢复','combat/recovery']]],
  ['装备与宠物', [['装备','equipment'],['宠物','pets']]],
  ['界面与维护', [['讨论决定与待确认','decisions'],['战斗界面','ui/hud'],['交互与适配','ui/input'],['付费模式','monetization'],['存档','save'],['验证与技术索引','verification'],['文档工作流','workflow']]]
];
