# 招募操作

::: info 状态
当前实现
:::

每排三张独立卡，点击购买具体英雄。售出槽不自动补卡，刷新重抽整排。

<FigurePair src="/media/combat-shop.png" caption="Unity 实战截图，2026-12-01，交战阶段打开招募。">

招募在交战、过波、奖励阶段均能打开并消费。开合不刷新、不扣钱，保留购买状态。

揭晓动画期间锁定相关操作。金币不足、售出等拒绝不扣钱。候补满时先评估本次购买能否合法合成腾位，再处理容量。

</FigurePair>

品质分布见[招募概率](../generated/probabilities)，费用见[英雄价格](../generated/prices)。

原始记录：[查看来源](/reference/Docs/Design/2026-12-01-wave-upgrade-recruit.md.txt)。

