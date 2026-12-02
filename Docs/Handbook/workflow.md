# 文档工作流

::: info 状态
项目维护约定
:::

VitePress用于本地预览与静态构建。源页面在Docs/Handbook，配置在Docs/.vitepress，原始历史文档与Reports证据保留。

## 启动

在项目根目录执行：

```powershell
npm ci
npm run docs:dev
```

打开终端打印的本地地址。修改Markdown后自动刷新。修改CSV或原始截图后执行`npm run docs:sync`刷新生成内容。

## 交付检查

```powershell
npm run docs:build
npm run docs:preview
```

构建先同步配表/图片，再检查链接、图片和概率合法性，最后生成Docs/.vitepress/dist。预览默认4173端口。

## 更新模块

先核对AGENTS最新决定与运行配表。一个独立规则一页，装备和宠物各维护完整模块。新页面登记到Tools/Docs/catalog.mjs。

设计讨论先核对[讨论决定与待确认](./decisions)及原始记录。用户明确的结论同时更新该索引和对应模块。疑点按一问一答确认。助手建议保留为待定项，已经确定的方向需完整呈现。

五份generated数据页由脚本生成，直接修改对应运行CSV。每页状态可用当前实现、已确认方向、讨论中，并写明原始来源。

## 图文并排

```md
<FigurePair src="/media/recruit.png" caption="Unity 实战截图，日期和验证场景。">

这里写规则与观察。

</FigurePair>
```

图片加入Tools/Docs/prepare.mjs中的media映射。图注注明实战、编辑器试样或概念图。原报告放Reports，手册放摘要与原文下载链接。
