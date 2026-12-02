import { readFile, writeFile, mkdir, copyFile, readdir, rm } from 'node:fs/promises';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const handbook = path.join(root, 'Docs/Handbook');
const publicDir = path.join(handbook, 'public');
const tableDir = path.join(root, 'Assets/LittleGame/Resources/BattleTables');
async function put(file, text) {
  await mkdir(path.dirname(file), { recursive: true });
  await writeFile(file, text, 'utf8');
}
async function table(file) {
  const lines = (await readFile(path.join(tableDir, file), 'utf8')).trim().split(/\r?\n/);
  const keys = lines.shift().split(',');
  return lines.map(line => Object.fromEntries(line.split(',').map((value, index) => [keys[index], value])));
}
function mdTable(headers, rows) {
  return `| ${headers.join(' | ')} |\n| ${headers.map(() => '---').join(' | ')} |\n${rows.map(row => `| ${row.join(' | ')} |`).join('\n')}\n`;
}
function source(file) {
  return `\n数据来自运行配表 [${file}](/reference/tables/${file})。每次执行预览、检查或构建时重新生成。修改运行 CSV 后执行 \`npm run docs:sync\` 刷新当前预览。\n`;
}
const economy = Object.fromEntries((await table('economy.csv')).map(row => [row.key, row.value]));
const pop = await table('population.csv');
function populationState(level) {
  return +level < +economy.InitialPopulation ? '起始以下储备' : +level <= +economy.PopulationLimit ? '本关可达' : '上限以外储备';
}
await put(path.join(handbook, 'generated/probabilities.md'), `# 招募概率\n\n当前实现。先按人口对应概率抽品质，再在该品质的候选身份中等权抽取。品质不是一至三星的星级。\n\n当前关卡上限为 **${economy.PopulationLimit} 人口**。表中更高人口是配表储备。\n\n${mdTable(['人口等级', '1品质', '2品质', '3品质', '本关可达'], pop.map(r => [r.level, r.tier1 + '%', r.tier2 + '%', r.tier3 + '%', populationState(r.level)]))}\n\n## 怎样理解指定英雄概率\n\n人口4时，1品质占60%。若该档有4名候选，一张卡出现某个指定身份的概率为60%÷4＝15%。实际候选人数见[英雄价格](./prices)。卡位独立抽取，品质概率不等于三张里至少出现一次的概率。\n\n<FigurePair src="/media/recruit.png" caption="Unity 实战截图，2026-12-01，招募展开状态。截图余额与本页概率不是同一次取样。">\n\n升人口同时改变上阵容量与品质分布。4人口开始有3品质机会，是否花金币升级需要结合已有同名英雄和剩余波数判断。\n\n</FigurePair>\n${source('population.csv')}`);
const units = await table('units.csv');
const names = Object.fromEntries(units.map(r => [r.id, r.id === 'Knight' ? '赤蔷骑士（运行表名：骑士）' : r.name]));
const recruits = await table('recruitment.csv');
await put(path.join(handbook, 'generated/prices.md'), `# 英雄价格\n\n当前正常招募池共${recruits.length}名。42席是候选提案，尚未全部接入。Knight 的展示称号采用赤蔷骑士，运行表职业仍是 Warrior。\n\n${mdTable(['身份', '名字', '品质', '金币'], recruits.map(r => [r.heroId, names[r.heroId], r.tier, r.price]))}\n\n同品质中按身份等权抽取，买入一星英雄。三同升星见[升星](../recruitment/merge)。\n${source('recruitment.csv')}`);
await put(path.join(handbook, 'generated/economy.md'), `# 金币收支\n\n当前实现。局内金币用于英雄、刷新和人口经验，尚未接入充值。\n\n${mdTable(['配置项', '当前值'], Object.entries(economy))}\n\n第1～9波通过各获得 WaveGold，第5波额外获得 BossBonus。第10波胜利不再产生本局无法消费的金币。时长项的单位是毫秒。\n\n刷新消耗${economy.RefreshCost}金币，买${economy.ExperienceAmount}经验消耗${economy.ExperienceCost}金币。初始${economy.InitialGold}金币，首组免刷新费。\n${source('economy.csv')}`);
await put(path.join(handbook, 'generated/population.md'), `# 人口与经验\n\n当前实现。初始人口${economy.InitialPopulation}，本关上限${economy.PopulationLimit}。每波自然获得2经验，花${economy.ExperienceCost}金币购买${economy.ExperienceAmount}经验，溢出保留。\n\n${mdTable(['当前等级', '升下一级所需经验', '本关状态'], pop.map(r => [r.level, r.experience, +r.level < +economy.InitialPopulation ? '起始以下储备' : +r.level < +economy.PopulationLimit ? '可升级' : +r.level === +economy.PopulationLimit ? '本关封顶' : '上限以外储备']))}\n\n人口限制上阵人数，候补另有6格。招募概率与人口联动，参见[招募概率](./probabilities)。\n${source('population.csv')}`);
await put(path.join(handbook, 'generated/synergies.md'), `# 旧运行羁绊配表\n\n::: warning 这是旧运行数据\n我们讨论后的六种族、六职业方向请先看[羁绊](../heroes/synergy-design)。本页保留当前CSV作为实现对照，新方向的档位和数值尚未确定。\n:::\n\n当前实现。只计上阵的不同英雄身份，同名重复不增加人数。下表是运行基线，讨论中的六种族与六职业尚未全量落地。\n\n${mdTable(['种族', '职业', '人数', '属性', '数值', '持续时间'], (await table('synergies.csv')).map(r => [r.race || '—', r.job || '—', r.count, r.stat, r.amount, r.duration]))}\n\nAttack、Health、Speed、SkillDamage、LandingDamage 的小数表示比例，Armor为固定值。人类加法力、射手加距离等新版方向见[羁绊](../heroes/synergy-design)，不要用上表替代新方案。\n${source('synergies.csv')}`);
for (const name of await readdir(tableDir)) {
  if (!name.endsWith('.csv')) continue;
  const target = path.join(publicDir, 'reference/tables', name);
  await mkdir(path.dirname(target), { recursive: true });
  await copyFile(path.join(tableDir, name), target);
}
for (const dir of ['Docs', 'Docs/Design']) {
  for (const name of await readdir(path.join(root, dir))) {
    if (!name.endsWith('.md')) continue;
    const target = path.join(publicDir, 'reference', dir, name + '.txt');
    await mkdir(path.dirname(target), { recursive: true });
    await copyFile(path.join(root, dir, name), target);
    await rm(path.join(publicDir, 'reference', dir, name), { force: true });
  }
}
const media = {
  'recruit.png': 'Reports/Combat/20261201-hud-interactions/01-recruit-open.png',
  'synergy.png': 'Reports/Combat/20261201-hud-interactions/02-synergy-click.png',
  'victory.png': 'Reports/Combat/20261201-hud-interactions/04-victory-toast.png',
  'combat-shop.png': 'Reports/Combat/20261201-hud-interactions/05-combat-shop.png',
  'knight-basic.png': 'Reports/Skills/20261202-knight/knight_basic-0.18.png',
  'knight-strike.png': 'Reports/Skills/20261202-knight/knight_shield_strike-0.30.png',
  'knight-combat.png': 'Reports/Skills/20261202-knight/knight_shield_strike-combat.png',
  'hud-concept.png': 'Docs/Design/References/combat-hud-concept-v2.png'
};
for (const [name, sourcePath] of Object.entries(media)) {
  await mkdir(path.join(publicDir, 'media'), { recursive: true });
  await copyFile(path.join(root, sourcePath), path.join(publicDir, 'media', name));
}
console.log(`已同步5份数据页、${Object.keys(media).length}张图及源文档。`);
