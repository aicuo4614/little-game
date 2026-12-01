"""基于实图提出替补方案；保留原43席、旧方案和用户修改。"""
from pathlib import Path
from collections import Counter
import json,hashlib
from PIL import Image,ImageDraw

ROOT=Path(__file__).resolve().parents[2]
REPORT=ROOT/'Reports/Design/20261201-unit-roster'; UNITY=REPORT/'unity'
path=REPORT/'expanded-roster.json'; roster=json.loads(path.read_text(encoding='utf-8-sig'))
preserved=json.loads(json.dumps(roster['candidates']))
package=json.loads((UNITY/'supplement-package-trials.json').read_text(encoding='utf-8-sig'))
local=json.loads((UNITY/'supplement-local-trials.json').read_text(encoding='utf-8-sig'))
samples={s['id']:s for s in package['samples']+local['samples']}
assert samples['B07']['status']!='failed'
definitions=[
 ('B07','织毒猎手','野兽','刺客','B07','多足、钳爪、尖牙的蜘蛛兽形，和狼兽、持匕首鼠、掘地兽无同模型关系。','优先替补；可做单体毒伤与突袭，具体技能仍待设计。野兽包括此节肢兽形的归类仍待用户审阅。'),
 ('U09','幽焰咒师','亡灵','术士','SkeletonMageReserve','角冠兜帽、外露骷髅脸和浮空袍身，区别于KayKit尖帽骨法、圆头Ghost和持剑Specter。','替代U08术士席的提案；已有施法/投射动作，生命吸取或治疗需本项目新设计，不是源素材自带能力。'),
 ('O07','铁颚盾卫','兽人','骑士','OrcHeavyReserve','獠牙绿皮、角盔厚肩甲、圆盾和长斧，区别于AutoClash蓝肩甲近战。','替代O03近似身份的优先提案；盾与重甲支持骑士方向，保留O01一名旧蓝肩甲兽人。'),
]
supplements=[]
for id,name,race,job,trial,look,work in definitions:
 s=samples[trial]
 images={a:(s['actions'][a]['image'] if trial=='B07' else f'Reports/Design/20261201-unit-roster/unity/{trial}-{a}.png') for a in ['idle','walk','attack']}
 for f in images.values(): assert (ROOT/f).is_file()
 result={'id':id,'name':name,'race':race,'job':job,'source':s['source'],'look':look,'work':work,
         'availability':'local_source_visual_review','decision':'reserve_proposal','starAppearance':'same_model_allowed',
         'userNotes':'','visualReview':{'trialId':trial,'status':'isolated_editor_pose_review', 'trialPrefab':s['prefab'],
            'images':images,'sampledActions':{a:(s['actions'][a]['clip'] if trial=='B07' else s['sampledActions'][a]) for a in images},
            'runtimeIntegrated':False,'fullAnimationAcceptance':False,'userAppearanceApproval':'pending'}}
 if id=='O07':result['starAppearanceOptions']={'status':'proposed_not_approved','familyCount':1,
        'forms':['OrcLightReserve','OrcHeavyReserve'],'notes':'轻装和重装按一名可选外观家族处理，不各计一名；未指定星级映射。'}
 # 重跑只更新本轮证据，用户改过的称号/归属/备注继续保留。
 existing=next((r for r in roster['reserveCandidates'] if r['id']==id),None)
 if existing:
  for key in ['name','race','job','userNotes','decision','starAppearance','look','work']:result[key]=existing.get(key,result[key])
  if 'starAppearanceOptions' in existing:result['starAppearanceOptions']=existing['starAppearanceOptions']
  existing.update(result)
 else:roster['reserveCandidates'].append(result)
 supplements.append(result)

excluded=['E05','S02','B03','O03','U08']; included=['H10','B07','U09','O07']
reserves={r['id']:r for r in roster['reserveCandidates']}
pool=[r for r in roster['candidates'] if r['id'] not in excluded]+[reserves[id] for id in included]
race_counts=dict(Counter(r['race'] for r in pool)); job_counts=dict(Counter(r['job'] for r in pool))
numerically_valid=all(v>=6 for v in race_counts.values()) and all(v>=6 for v in job_counts.values())
plan={'id':'visual_review_optimized_42','status':'proposed_not_approved',
 'description':'E04/E05按一名升星外观并补H10；S02归属待定、B03源失效暂不纳入；B07补野兽刺客；U09替U08术士位；O07替O03并列入兽人骑士；轻重装只计一名。',
 'excludedPrimaryIds':excluded,'includedReserveIds':included,'candidateCount':len(pool),
 'raceCounts':race_counts,'jobCounts':job_counts,'minimumSatisfiedNumerically':numerically_valid,'allIdentitiesAccepted':False,
 'pendingRisks':['H05/H06已补隔离武器、材质和短段Animator检查；身份/实战/完整技能/星级未验收','H01～H04武器已补且Editor前三波通过；完整技能与星级仍待验收','B07野兽归类仍为提案',
                 'U09术士能力未设计','O02身体与武器未完整装配','所有新增角色未正常商店/技能/实战验收'],
 'editableCandidates':[{'id':r['id'],'name':r['name'],'race':r['race'],'job':r['job']} for r in pool]}
options=roster.setdefault('identityPlanOptions',[])
existing=next((p for p in options if p['id']==plan['id']),None)
summary={k:v for k,v in plan.items() if k!='editableCandidates'}
if existing:existing.update(summary)
else:options.append(summary)
assert roster['candidates']==preserved, 'Primary roster and user edits must remain unchanged'
path.write_text(json.dumps(roster,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
(REPORT/'roster-optimization-proposal.json').write_text(json.dumps({'plan':plan,'newReserves':supplements,
 'appearanceOnlyForms':[{'trialId':'OrcLightReserve','identityFamily':'O07','independentCount':False}],
 'runtimeChanged':False,'allIdentitiesAccepted':False},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

def sheet(filename,entries):
 output=Image.new('RGB',(320*len(entries),410),(24,29,36));draw=ImageDraw.Draw(output)
 for i,(label,file) in enumerate(entries):
  im=Image.open(ROOT/file).convert('RGB');im.thumbnail((320,384));output.paste(im,(i*320,25));draw.text((i*320+10,7),label,fill='white')
 output.save(UNITY/filename)
sheet('supplement-candidates.png',[(s['id'],s['visualReview']['images']['idle']) for s in supplements])
sheet('orc-identity-options.png',[
 ('O01','Reports/Design/20261201-unit-roster/unity/local/O01-reference.png'),
 ('O03','Reports/Design/20261201-unit-roster/unity/local/O03-reference.png'),
 ('O07 light','Reports/Design/20261201-unit-roster/unity/OrcLightReserve-idle.png'),
 ('O07 heavy','Reports/Design/20261201-unit-roster/unity/OrcHeavyReserve-idle.png')])
sheet('undead-caster-options.png',[
 ('U03','Reports/Design/20261201-unit-roster/unity/local/U03-reference.png'),
 ('U07','Reports/Design/20261201-unit-roster/unity/local/U07-reference.png'),
 ('U08','Reports/Design/20261201-unit-roster/unity/local/U08-reference.png'),
 ('U09','Reports/Design/20261201-unit-roster/unity/SkeletonMageReserve-idle.png')])

text='''# 角色池优化：补位、独立身份与42席条件提案

日期：2026-12-01。所有新增称号、种族职业及替换仍是可修改提案。没有改原43席记录，也没有实施合并、淘汰或运行配表。

## 本轮推荐

![B07蜘蛛王、U09角冠骨咒师、O07兽人重盾](../../Reports/Design/20261201-unit-roster/unity/supplement-candidates.png)

从左到右：B07「织毒猎手」、U09「幽焰咒师」、O07「铁颚盾卫」，称号均暂定。图片由本工程Unity、MobilePipeline/URP14/Linear、Roco及既有描边隔离渲染；不是商品页或手机截图。每格单独取景，只比轮廓，不代表实际战场体型。

| 候选 | 种族／职业提案 | 外形和独立身份依据 | 尚需设计／验证 |
| --- | --- | --- | --- |
| B07 织毒猎手 | 野兽／刺客 | 紫色多足蛛兽、钳爪和尖牙；不与狼兽、持匕首鼠或掘地兽共用身体身份 | 蜘蛛归野兽仍须审阅；有咬击、爪击与爬行动作，突袭/毒伤/命中需另做，不因爪多而自动更强 |
| U09 幽焰咒师 | 亡灵／术士 | 角冠兜帽、外露骷髅脸与浮空袍身，区别于KayKit红尖帽骨法和两套幽魂 | 无需强装法杖，可用手部施法；吸取生命/治疗是待设计能力，不是源模型自带功能 |
| O07 铁颚盾卫 | 兽人／骑士 | 獠牙绿皮、角盔、厚肩甲、圆盾与长斧，区别于旧蓝肩甲兽人 | 格挡、护甲、防护定位及费用待设计；斧盾挂点、实际Timeline还未验收 |

三名均可同模型覆盖一至三星。未用源Skeleton/Skeleton Mage/Skeleton Giant或蜘蛛的进化、配色另凑人数。

## 兽人：一组近似旧角色换成一组新身份

![旧蓝肩甲两席与新兽人轻重装](../../Reports/Design/20261201-unit-roster/unity/orc-identity-options.png)

左起O01、O03、新包轻装、新包重装。建议保留O01作为原有蓝肩甲近战方向，O03暂不进入优化方案，以O07圆盾重甲角色替补；原候选记录不删除。

轻装与重装的绿皮脸、发式、盾斧主题连续，**本轮按同一名O07的两套可选外观处理**。可以以后用作升星装束，但未指定哪套是一星或三星；也不因为源Prefab不同再多算一名兽人。此处并未决定把O01/O03合并升星，两者只是先保留一席的条件提案。

## 亡灵术士：保留清楚的施法轮廓

![U03骨法、U07圆头幽魂、U08持剑幽魂、U09角冠骨咒师](../../Reports/Design/20261201-unit-roster/unity/undead-caster-options.png)

U09与U03在源模型、头脸、角冠/尖帽、身体轮廓和手部施法上有区别，并非将红帽骨法换色。U07圆头Ghost继续保留原术士提案；U08长披风持剑形态先退回储备，保留以后讨论亡灵近战的可能，不强行把巨剑普攻写成回血证明。

这一取舍能让当前术士候选的施法轮廓更明确，但具体治疗或吸血能力尚未做，也不能说亡灵复活机制已经接入。

## 42席优化方案的准确计算

原43席保持不动；另列本条件方案：

1. E04/E05按同一名弓手的步行／骑射外观考虑，E05不另计，加入H10补射手（沿用旧条件提案，未确认）。
2. S02三头蛇海族依据不足，B03蝙蝠源失效，两席暂不纳入；加入B07补野兽刺客。
3. U09替U08的亡灵术士席；U08仅回储备，不自动转职。
4. O07替O03，按兽人骑士计算；O07轻重装合计一名。

'''
text+=f'43 − 5席（{", ".join(excluded)}）＋4席（{", ".join(included)}）＝**{len(pool)}席候选**。用户要求的是每族每职至少6名，未要求总数必须43。\n\n'
text+='| 种族 | 候选数 | 职业 | 候选数 |\n| --- | --- | --- | --- |\n'
for race,job in zip(['人类','亡灵','精灵','海族','野兽','兽人'],['骑士','战士','射手','法师','刺客','术士']):
 text+=f'| {race} | {race_counts.get(race,0)} | {job} | {job_counts.get(job,0)} |\n'
text+='''
**只是账面覆盖，不是42名独立身份、美术和动作均已验收。** H05/H06骑士装配未过、H01～H04虽已补武器但完整技能尚待验收、O02仍缺完整武器装配，B07野兽归类也是提案。若后续淘汰或修改归属，必须再次重算；各档羁绊和数值尚未决定，人口仍按当前上限7考虑。

### 可修改的42席清单

| ID | 暂名（仅赤蔷骑士已确认） | 种族提案 | 职业提案 |
| --- | --- | --- | --- |
'''
for r in pool:text+=f"| {r['id']} | {r['name']} | {r['race']} | {r['job']} |\n"
text+='''
## 验证与复现边界

新增三个新包形态（角冠骨咒师、兽人轻装、兽人重装），共9张待机/攻击/移动采样；另有Spider King四张参考/动作图。蜘蛛使用原Generic Rig，新包兽人使用包内步兵对应动作，没有统一强改Rig或让Root Motion驱动导航。骷髅施法者用Fly Forward In Place，蜘蛛用Crawl Forward Slow In Place；只修正采样工具的动作名称识别，不把漂浮/爬行改为新的战斗移动规则。

第一次补拍骷髅时工具缺少fly识别而中断，异常留档于unity/supplement-first-pass-exception.json；修正后重新生成。蜘蛛第一次在AssetDatabase尚未刷新时记录加载失败，刷新后生成成功；最终状态看supplement-local-trials.json。不把历史失败删除后称为从未出错。

包内依赖清单为supplement-package-manifest.json（27项，其中一部分复用既有提取资产），Spider King为supplement-local-manifest.json（20项，约14.6MiB，无未解析GUID）。源包和外部源工程保持只读。原22形态报告、原28席报告和原43席清单继续保留，不把历史报告重写为本轮数量。

复现：import_expansion_trials.py --supplement、import_local_roster_review.py --supplement；随后Unity菜单Little Game/Characters/Build Supplement Package Trials与Build Supplement Local Trials。两菜单通过现有unity_run_menu_item调用，不变更运行MCP接口。最终编译、Console、场景和文件检查见unity/roster-optimization-validation.json。

机器可编辑方案：roster-optimization-proposal.json；expanded-roster.json新增B07/U09/O07储备与visual_review_optimized_42条件方案，原candidates、用户备注和旧条件方案均保留。

未新增正常招募角色、技能Timeline、费用、属性或羁绊，没有手机构建或提交推送。下一步优先修正原人类骑士及弓手武器装配，完成竖屏动作和逐星级挂点验证；身份稳定后再写普攻与三个技能。
'''
(ROOT/'Docs/Design/2026-12-01-roster-optimization-proposal.md').write_text(text,encoding='utf-8')
validation={'scope':'evidence integrity and conditional counts only','primaryCandidatesUnchanged':roster['candidates']==preserved,
 'primaryCandidates':len(roster['candidates']),'proposedCandidates':len(pool),'raceCounts':race_counts,'jobCounts':job_counts,
 'minimumSatisfiedNumerically':numerically_valid,'allIdentitiesAccepted':False,'newPackageForms':3,'newPackageActionImages':9,
 'spiderImages':4,'allSampledActionsHaveClips':all(samples['B07']['actions'][a]['sampled'] for a in ['idle','walk','attack']),
 'distinctActionImages':{r['id']:len({hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in r['visualReview']['images'].values()}) for r in supplements},
 'runtimeChanged':False}
(UNITY/'roster-optimization-validation.json').write_text(json.dumps(validation,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(validation,ensure_ascii=False))
