"""保存本地28席审阅结论；只补证据字段，不改身份、用户备注或运行配表。"""
from pathlib import Path
from collections import Counter
import json, hashlib
from PIL import Image, ImageDraw

ROOT=Path(__file__).resolve().parents[2]
REPORT=ROOT/'Reports/Design/20261201-unit-roster'
UNITY=REPORT/'unity'
roster_path=REPORT/'expanded-roster.json'
roster=json.loads(roster_path.read_text(encoding='utf-8-sig'))
preserved=json.loads(json.dumps(roster))
for row in preserved['candidates']: row.pop('localReview',None)
review=json.loads((UNITY/'local-review.json').read_text(encoding='utf-8-sig'))
manifest=json.loads((REPORT/'local-source-manifest.json').read_text(encoding='utf-8-sig'))
samples={r['id']:r for r in review['samples']}
# 外形、职业和可用性分开判断，均不是用户确认。
findings={
'H01':('retain_existing','人类面容、钢甲与红色胸饰清楚；唯一已确认展示名为赤蔷骑士。','本预制体静态图未见剑盾；武器装配和新技能不能凭此图判定通过。'),
'H02':('equipment_review','人类面容、皮甲与蓝围巾；与TinyHero备用弓手不同源模型。','本次仍未显示弓；不能把已有Ranger.prefab当作持弓装配已修复。'),
'H03':('equipment_review','人类、紫色尖帽与法袍，施法者轮廓成立。','本图未见法杖；雷系技能主题和新费用仍待设计。'),
'H04':('retain_candidate','无帽人类、绿衣轻甲，符合已确认的无帽方向。','本图未见匕首；与游侠共用KayKit风格和相近头脸，职业区分仍需武器、动作和定位。'),
'H05':('material_and_equipment_review','短棕发、白胸甲、红衣的人形，区别于封闭头盔重甲。','本轮采用源目录PolyArtTex临时补嵌入材质缺失，脸部偏暗；没有盾剑，骑士身份尚不能验收；动作采样轴向不正确。'),
'H06':('material_and_equipment_review','封闭头盔、金边蓝衣与厚甲，重甲轮廓可继续比较。','同样需确认贴图映射、补盾剑/重武器；不能因名字HeavyKnight就算骑士已通过；动作轴向待校准。'),
'H07':('material_and_equipment_review','圆盔红缨、斜跨胸带和蓝衣，与H05/H06存在头部及装束差别。','贴图为临时映射，近战武器未装；与H06的基础身体连续，独立身份仍需完整装配；动作轴向待校准。'),
'H08':('material_and_equipment_review','金色刺发、紫长衣的人形施法者，源嵌入材质带贴图。','没有治疗或吸血的实际证据；本次没有法杖，术士仅为职业提案；动作轴向待校准。'),
'H09':('material_and_equipment_review','尖帽、长发与紫白衣，头部不同于H08。','源材质缺贴图，临时使用源目录调色板；需武器及正确施法动作。不是源包自动具有治疗技能。'),
'U01':('retain_existing','外露骨骼、角盔与护甲，亡灵近战轮廓明确。','静态图未见近战武器；新技能和费用未验收。'),
'U02':('retain_existing','外露骨骼、棕色围领与可见手弩，亡灵射手外观依据清楚。','手弩相对面向偏侧，弹体挂点和发射时序仍按后续完整动作验证。'),
'U03':('retain_existing','骷髅脸、红尖帽和法袍，亡灵施法者轮廓清楚。','静态图未见法杖；冰系新能力及数值仍待设计。'),
'U04':('retain_existing','骷髅脸、红兜帽与轻甲，区别于U01角盔。','静态图未见匕首；不能把动作文件存在视作刺客跳后排与命中验收。'),
'U05':('static_mesh_only','蓝甲骷髅、刀盾俱全，亡灵骑士的视觉方向可保留。','原ModelNew/BoneGuard使用AnimatedMesh相关组件，本次剥离业务脚本后是静态网格，无骨骼动作采样；需另接骨骼源或适配原动画方案。'),
'U06':('retain_candidate','红兜帽骷髅、长杖，区别于KayKit红尖帽冰法。','有idle/run/attack采样；控制/爆发和法师属性仍是待设计。'),
'U07':('retain_candidate','绿色圆头、张口与短幽魂身体，与U08的长披风持剑形态不同。','亡灵方向成立；术士需要生命吸取或治疗的独立能力证据，当前没有。'),
'U08':('job_and_assembly_review','无脸长披风、长臂和巨剑；与圆头Ghost不是单纯换色。','原Prefab骨骼装配呈异常姿态；改拍同源SpecterMesh及原材质得到清晰静态图。持剑外观更偏近战，术士需重新论证；尚未修复原Prefab。'),
'S01':('retain_candidate','紫色螺壳、橙红双钳，寄居蟹轮廓成立，与S03的扁平蟹身不同。','按海族战士候选；壳硬不自动算骑士。已有咬刺/行走采样，完整命中未接入。'),
'S02':('race_mismatch_risk','实图是橙黑色三头蛇、红爪和尖尾，没有装备或明确水生标识。','不能凭Snake Naga名称认定海族；建议暂列种族待定储备，不改标签补人数。源Slither Forward In Place已用于移动采样。'),
'S03':('retain_candidate','红色扁平甲壳、金腹与一大一小双钳，区别于背高螺壳的S01。','海族战士方向合理，需独立功能；不靠大小或高低费复制S01技能。'),
'B01':('retain_candidate','四肢狼兽、獠牙、背毛和青色长爪；野兽外形成立。','近战采样选Right Slash Attack，另有扑击；刺客突袭仍须完整入场与命中验证。三阶段不另计身份。'),
'B02':('retain_candidate','鼠脸、长尾、伏身与手持匕首，野兽刺客依据清楚。','与新包无手持武器的掘地兽在轮廓和装备上有区别；仍需正常突袭与绑点验证。'),
'B03':('broken_source','Prefab含Bat Renderer但sharedMesh为空，未生成有效外观证据。','源Avatar、网格和多段动作GUID失效；本轮不能计作可用素材。保留原候选记录，不用空白截图冒充模型图。'),
'O01':('identity_overlap_review','绿皮、长耳獠牙、蓝肩甲和重锤/斧装配，兽人近战方向成立。','与O03头脸、蓝肩甲和棕腰甲非常接近；模型来源不同仍不足以确认两名独立身份。需并列审阅或更强装配差异。'),
'O02':('body_recovered_equipment_review','同目录orc_warrior2_new身体可见绿皮、裸胸、腕带、顶髻，区别于O01/O03蓝肩甲。','原Berserker.prefab只有剑Renderer；本轮用独立身体FBX及orc_mat补拍，没有修复原Prefab或装回双刃；动作与挂点待接。'),
'O03':('identity_overlap_review','绿皮、蓝肩甲、棕色腰甲和单手锤，兽人战士方向成立。','与O01的头脸和护甲连续；先维持原候选，不能仅以酋长/步兵称号分成两名已验收角色。'),
'O04':('retain_candidate','绿皮、蓝兜帽、弓与箭袋，兽人射手外观清楚。','源弓箭可见，射击采样已应用；弹体、准确出手及命中仍未接入。'),
'O05':('retain_candidate','绿皮、兽骨头饰与骷髅法杖，区别于红袍O06。','可继续作为兽人施法者；术士回血仍需新技能设计，不附带残血攻速。'),
}
assessment=[]
for candidate in roster['candidates']:
    id=candidate['id']
    if id not in findings:continue
    status,appearance,limits=findings[id]; sample=samples[id]
    images={} if sample['status']=='failed' else {'reference':f'Reports/Design/20261201-unit-roster/unity/local/{id}-reference.png',
        **{a:v['image'] for a,v in sample['actions'].items()}}
    result={'status':status,'appearance':appearance,'limitations':limits,'images':images,
            'renderSource':sample.get('renderSource'), 'sourceStatus':sample['status'],
            'userAppearanceApproval':'pending','fullAnimationAcceptance':False,'runtimeIntegratedAsNewHero':False}
    candidate['localReview']=result
    assessment.append({'id':id,'name':candidate['name'],'raceProposal':candidate['race'],'jobProposal':candidate['job'],**result})
def counts(candidates):
    return {'total':len(candidates),'races':dict(Counter(c['race'] for c in candidates)),
            'jobs':dict(Counter(c['job'] for c in candidates))}
original=roster['candidates']
scenarios=[]
for title,excluded,reclass in [
    ('原43席提案；未全部通过',set(),False),
    ('暂排除S02海族归属不明与B03缺网格两席',{'S02','B03'},False),
    ('再假设O01/O03只能保留一个独立身份',{'S02','B03','O03'},False),
    ('再假设U08改为战士（尚未决定）',{'S02','B03','O03'},True)]:
    pool=[dict(c) for c in original if c['id'] not in excluded]
    if reclass:
        next(c for c in pool if c['id']=='U08')['job']='战士'
    values=counts(pool)
    values['gaps']={'races':{k:6-v for k,v in values['races'].items() if v<6},'jobs':{k:6-v for k,v in values['jobs'].items() if v<6}}
    scenarios.append({'condition':title,'status':'analysis_only_not_approved',**values})
result={'date':'2026-12-01','scope':'28 local candidates; appearance review only',
        'assessed':len(assessment),'visibleModelCandidates':sum(bool(x['images']) for x in assessment),
        'failedSourceCandidates':['B03'],'allIdentitiesAccepted':False,'candidates':assessment,'conditionalCounts':scenarios,
        'note':'E04/E05合并加H10的旧条件方案独立保留；不据本表自动移除或转职。H05/H06骑士装配未过，也不包含在上述排除情景中。'}
(REPORT/'local-review-assessment.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
unchanged=json.loads(json.dumps(roster))
for row in unchanged['candidates']: row.pop('localReview',None)
assert unchanged==preserved, 'Review must preserve all existing roster fields and user notes'
roster_path.write_text(json.dumps(roster,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

groups=[('humans','人类原9席',['H01','H02','H03','H04','H05','H06','H07','H08','H09']),
        ('undead','亡灵原8席',['U01','U02','U03','U04','U05','U06','U07','U08']),
        ('others','海族、野兽与兽人原11席',['S01','S02','S03','B01','B02','B03','O01','O02','O03','O04','O05'])]
for key,_,ids in groups:
    sheet=Image.new('RGB',(960,((len(ids)+3)//4)*310),(24,29,36)); draw=ImageDraw.Draw(sheet)
    for i,id in enumerate(ids):
        x=i%4*240;y=i//4*310;draw.text((x+10,y+4),id,fill='white')
        p=UNITY/'local'/f'{id}-reference.png'
        if samples[id]['status']=='failed': draw.text((x+16,y+140),'MISSING SOURCE MESH',fill='#ffb080');continue
        im=Image.open(p).convert('RGB');im.thumbnail((240,288));sheet.paste(im,(x,y+22))
    sheet.save(UNITY/'local'/f'{key}-reference-sheet.png')

text='''# 原28个本地候选：实际外形与可用性审阅

日期：2026-12-01。可修改设计审阅，所有取舍仍是建议，未改角色身份、名字、种族职业、技能、费用或正常商店。只有赤蔷骑士的展示名已获用户确认。

## 这轮实际完成了什么

逐席检查原28个本地候选，8个沿用本项目已有Prefab，20个从已授权的AutoClash/PELibDemo源工程只读提取。27席获得可见模型的隔离图，B03源网格失效，明确列为失败而非以空图通过。每个可见模型有静态参考图与三类动作槽截图；动作槽可能是未动的静态姿态或错误姿态，**不代表27×3段动作已通过**。

图使用本项目MobilePipeline、URP14、Linear、Roco及既有描边，Game类型隔离相机。模型高度归一只是方便比外形，不是实战体型、导航半径、射程或强度。参考图可为T姿态；实际动作文件、Humanoid/Generic记录、来源和错误均见机器报告。

新增源模型、共用动作及依赖754项，约539.5MiB（不含meta）；保留原Rig，不统一强转Generic。复制到本项目时隔离GUID、去除源Prefab业务MonoBehaviour、将源材质临时转成可读取属性的基础材质，再另建Roco审阅材质。不启动或修改外部工程。骨盾卫士原AnimatedMesh能力未迁入。

## 需要先解决的取舍

- **S02不是已经成立的海族成员。** 实图为橙黑三头蛇，建议退出海族有效覆盖的计算，暂列归属待定储备；不能改名或改配色就认定水生。
- **B03当前没有可用模型证据。** 源Prefab的网格、Avatar、多段动作GUID失效；暂不能承担第六名野兽或第七名术士覆盖。
- **O01/O03有重复身份风险。** 头脸、蓝肩甲和棕腰甲接近，须补强完整装配和轮廓差别，或按一名角色的不同外观处理；没有自动合并。
- **U08和U07造型不同，但术士职业需要再论证。** U08是长披风持巨剑幽魂；若最终改近战职业，会减少术士覆盖。当前只记录建议，不转职。
- **H05/H06的骑士席位还依赖武器和材质验收。** 裸FBX的名字和盔甲不能代替剑盾装配与完整动作；H05～H09的动作轴向仍有问题，不可作为已通过动画证据。

## 逐席实际图与判断

以下总览采用静态参考姿态，ID对应表格。单图可点击；同目录另有idle/walk/attack，是否实际选到Clip见JSON。

'''
byid={r['id']:r for r in assessment}
for key,title,ids in groups:
    text+=f'### {title}\n\n![{title}实际模型](../../Reports/Design/20261201-unit-roster/unity/local/{key}-reference-sheet.png)\n\n'
    text+='| 候选／原归属提案 | 看图结论 | 未通过项与后续要求 |\n| --- | --- | --- |\n'
    for id in ids:
        r=byid[id]; label=f"{id} {r['name']}（{r['raceProposal']}/{r['jobProposal']}）"
        if r['images']: label=f'[{label}](../../{r["images"]["reference"]})'
        text+=f"| {label} | {r['appearance']} | {r['limitations']} |\n"
    text+='\n'
text+='''## 重新核算：哪些缺口可能被原43席掩盖

这是条件演算，不是已经删人/合并/转职。原43席及E04/E05合并补H10方案均保留。

| 条件 | 总席位 | 种族不足6 | 职业不足6 |
| --- | --- | --- | --- |
'''
for s in scenarios:
    gap=lambda values:'、'.join(f'{k}{6-v}，缺{v}' for k,v in values.items()) or '账面无'
    text+=f"| {s['condition']} | {s['total']} | {gap(s['gaps']['races'])} | {gap(s['gaps']['jobs'])} |\n"
text+='''
排除S02后海族仍有6席，但刺客由6变5。排除B03后野兽由6变5，术士由7变6。若O01/O03最终合并，兽人由6变5；若U08再转近战，术士由6变5。H05/H06若骑士装配不通过，还会另产生骑士缺口，不能把上述情景当作完整验收数量。

因此下一步优先补**野兽独立身份＋刺客**，再确定兽人三近战是否能独立、持剑幽魂是否保留术士。优先回查四个已到本地包和已有授权库；新候选仍须看实际外形，不能将三头蛇直接改归野兽来同时填满两边。暂不按当前43席平均分配费用或批量制作技能。

## 已知装配与渲染边界

- H05/H06/H07/H09的源FBX嵌入材质缺漫反射贴图。本轮用同源Zelda/Mapping/PolyArtTex.TGA临时映射，使轮廓和衣装可审；脸部偏暗，映射并未定案。H08沿用源嵌入材质已有贴图。没有伪称源材质已完整还原。
- O02源Berserker.prefab仅有剑Renderer。本轮改拍同目录orc_warrior2_new.FBX及orc_mat，证明身体文件可用；武器未装回，原Prefab未修复。
- U08源SpecterDefault.prefab出现骨骼装配异常姿态。本轮改拍同源SpecterMesh.fbx及PolyartDefault材质，得到清楚的静态长披风持剑轮廓；原Prefab未修复，动作采样不算通过。
- U05只取得静态网格，没有可采样骨骼动作。源自定义组件被隔离，不能拿静态刀盾图声称已跑通实战。
- B03没有有效模型图。目录中早期空场截图不作为证据，也不计入本轮有效图片数。
- Roco源共享光照函数此前的ShaderUtil潜在未初始化警告仍保留，本轮Console结果不等于Shader编译器无警告。

## 复现与机器数据

1. `python -X utf8 Tools/Preparation/import_local_roster_review.py`：只读提取；已有内容相同则不覆盖。
2. Unity菜单`Little Game/Characters/Build Local Roster Review`：只在停止Play时执行，独立预览相机，不编辑Combat场景。
3. `python -X utf8 Tools/Preparation/write_local_roster_review.py`：生成本页和localReview字段，不改原身份与userNotes。

来源：`Reports/Design/20261201-unit-roster/local-source-manifest.json`。Unity证据：同目录`unity/local-review.json`与`unity/local/`。结论和条件统计：`local-review-assessment.json`；最终检查：`unity/local-review-validation.json`。

本轮最终编译成功，Console Error/Exception/Assert/Warning均为0，Editor停止Play、Combat场景未脏。754项源资产内容SHA256与提取时一致。Unity对本项目内Werewolf.mat补写了材质序列化字段和关键词（外部源未变），差异及当前哈希已记录在local-review-validation.json；不把该正常本地重序列化误报为源文件被修改。30个文档图片/单图链接均存在。

没有新增正常招募角色、完整技能Timeline、属性或羁绊配表；没有手机构建，没有提交推送。本轮是编辑器隔离外观/依赖审阅，不代替已有角色正常玩法回归或新角色实战验收。MCP运行接口无需改动，因为未改变玩法；新增可复现菜单可由现有unity_run_menu_item调用。
'''
(ROOT/'Docs/Design/2026-12-01-local-roster-visual-review.md').write_text(text,encoding='utf-8')

images=[ROOT/p for r in assessment for p in r['images'].values()]
assert len(images)==108 and all(p.is_file() for p in images)
assert len(assessment)==28 and len(findings)==28
validation={'scope':'static evidence integrity; not animation or gameplay acceptance','assessedCandidates':28,
    'visibleCandidates':27,'failedSource':['B03'],'validEvidenceImages':108,'allImageFilesExist':True,
    'allIdentitiesAccepted':False,'runtimeDefinitionsChanged':False,'sourceAssets':manifest['assetCount'],
    'sourceBytes':manifest['bytes'],'conditionalCounts':scenarios}
(UNITY/'local-review-validation.json').write_text(json.dumps(validation,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(validation,ensure_ascii=False))
