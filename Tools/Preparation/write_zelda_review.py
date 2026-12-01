"""保存H05～H09隔离修复审阅，保留原身份、用户修改及旧图历史。"""
from pathlib import Path
import json,hashlib,re
from PIL import Image,ImageDraw
ROOT=Path(__file__).resolve().parents[2]
REPORT=ROOT/'Reports/Design/20261201-zelda-candidates';ROSTER=ROOT/'Reports/Design/20261201-unit-roster'
trials=json.loads((REPORT/'trials.json').read_text(encoding='utf-8-sig'))
playback=json.loads((REPORT/'playback-validation.json').read_text(encoding='utf-8-sig'))
selected={'H05':'FaceReadable','H06':'PolyArt','H07':'PolyArt','H08':'Ally','H09':'FaceReadable'}
descriptions={
'H05':('棕发裸头、红衣白胸甲、直刃剑和圆木盾','可继续作为较轻装的骑士候选，与H06头部和护甲轮廓不同；保留原称号草案。'),
'H06':('封闭深色面甲、金边蓝重甲、长剑与长方木盾','可继续作为重甲骑士候选，不因同Rig就自动并入H05，也不直接视为独立身份已批准。'),
'H07':('红缨圆盔、灰色面甲、斜跨胸带与双刃单手斧','战士方向更直观；源采用剑盾类单手动作，左手没有盾，不是双手斧动作或已完成斧击Timeline。'),
'H08':('金发、紫衣、白蓝杖头，与H09尖帽厚甲不同','施法者身份有外观依据；术士治疗/吸取生命仍需设计，不能从Wizard文件名推定。'),
'H09':('蓝尖帽、绿帽带、白蓝金边甲衣与深色杖','与H08的头部、衣装、武器有差别；暗色杖头仍可继续做竖屏可读性校准。'),
}
roster_path=ROSTER/'expanded-roster.json';roster=json.loads(roster_path.read_text(encoding='utf-8-sig'))
original=[{k:v for k,v in row.items() if k!='candidateAssemblyReview'} for row in roster['candidates']]
records=[]
for candidate in roster['candidates']:
 id=candidate['id']
 if id not in selected:continue
 palette=selected[id];trial=next(t for t in trials if t['id']==id and t['palette']==palette);p=next(p for p in playback if p['id']==id)
 images={a:f'Reports/Design/20261201-zelda-candidates/{id}-{palette}-{a}.png' for a in ['Idle','Walk','Attack']}
 result={'date':'2026-12-01','status':'isolated_material_equipment_and_short_animator_validation',
   'prefab':trial['prefab'],'palette':palette,'appearance':descriptions[id][0],'assessment':descriptions[id][1],
   'images':images,'missingClipBindings':trial['missingBindings'],'equipment':trial['equipment'],
   'derivedAvatarValid':p['derivedAvatarValid'],'derivedAvatarHuman':p['derivedAvatarHuman'],
   'shortPlaybackUpright':p['allUpright'],'outerRootStable':p['outerRootStable'],
   'faceTrianglesInOptionalMaterial':trial['faceMaterialTriangles'],
   'runtimeIntegrated':False,'fullAnimationAcceptance':False,'userAppearanceApproval':'pending',
   'sourceReport':'Docs/Design/2026-12-01-zelda-candidate-repair.md'}
 candidate['candidateAssemblyReview']=result;records.append({'id':id,'name':candidate['name'],'race':candidate['race'],'job':candidate['job'],**result})
assert [{k:v for k,v in row.items() if k!='candidateAssemblyReview'} for row in roster['candidates']]==original
new_risk='H05/H06已补隔离武器、材质和短段Animator检查；身份/实战/完整技能/星级未验收'
for plan in roster['identityPlanOptions']:
 if plan['id']=='visual_review_optimized_42':
  plan['pendingRisks']=[new_risk if 'H05/H06' in r else r for r in plan['pendingRisks']]
  plan['candidateAssemblyReviewUpdate']='Docs/Design/2026-12-01-zelda-candidate-repair.md'
roster_path.write_text(json.dumps(roster,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
proposal_path=ROSTER/'roster-optimization-proposal.json';proposal=json.loads(proposal_path.read_text(encoding='utf-8'))
proposal['plan']['pendingRisks']=[new_risk if 'H05/H06' in r else r for r in proposal['plan']['pendingRisks']]
proposal['candidateAssemblyReviewUpdate']='Docs/Design/2026-12-01-zelda-candidate-repair.md'
proposal_path.write_text(json.dumps(proposal,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
(REPORT/'assessment.json').write_text(json.dumps({'scope':'five existing candidates; no approved identity changes','candidates':records,'primaryRosterCount':len(roster['candidates']),'optimizedProposalCount':42,'allIdentitiesAccepted':False},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

def sheet(filename, entries, columns):
 out=Image.new('RGB',(columns*240,((len(entries)+columns-1)//columns)*310),(24,29,36));draw=ImageDraw.Draw(out)
 for i,(label,path) in enumerate(entries):
  im=Image.open(path).convert('RGB');im.thumbnail((240,288));x=i%columns*240;y=i//columns*310
  out.paste(im,(x,y+22));draw.text((x+8,y+4),label,fill='white')
 out.save(REPORT/filename)
sheet('recommended-models.png',[(id,REPORT/f'{id}-{palette}-Idle.png') for id,palette in selected.items()],5)
sheet('playback-examples.png',[(f'{id} {action} {frame/10}s',REPORT/f'{id}-playback-{action}-{frame}.png') for id,action in [('H05','Attack'),('H09','Walk')] for frame in [0,2,4,6]],4)
sheet('palette-comparison.png',[(f'{id} {palette}',REPORT/f'{id}-{palette}-Idle.png') for palette in ['Ally','PolyArt'] for id in selected],5)

text='''# H05～H09：轴向、材质与武器装配修复审阅

日期：2026-12-01。仅隔离审阅候选素材，不注册正常角色，不确认称号、种族职业、星级外观、费用或技能。

## 现在的实际外观

![H05到H09推荐审阅装配](../../Reports/Design/20261201-zelda-candidates/recommended-models.png)

左起H05、H06、H07、H08、H09。均由本项目MobilePipeline/URP14/Linear、Roco及既有描边以Game类型隔离相机渲染。每格单独取景，试样身体归一高度1.3用于审阅，不是实际战斗体型，更不是属性或强度。

| ID／原称号草案 | 当前外观依据 | 推荐判断与边界 |
| --- | --- | --- |
'''
for row in records:text+=f"| {row['id']} {row['name']} | {row['appearance']} | {row['assessment']} |\n"
text+='''
H05与H06可以继续作为两名骑士候选比较：裸头/封闭面甲、红白/蓝金甲衣、圆盾/长方盾与剑型均有区别。它们仍共享同系列骨架和基础身体，不把不同FBX或武器本身当作用户已确认独立身份；本轮建议保留两席继续设计，不自动合并或批准。

H08/H09作为两名术士还需要治疗/吸取生命等不同技能定位支撑；施法外形成立不等于职业机制已做完。

## 动作异常的实际原因

五个源模型均为Generic、NoAvatar。原模型外层GameObject已有X轴−90°转换，源动作又把内部root骨骼转−90°；旧预览直接叠加造成倒地。五人的待机Clip均有630条曲线绑定且找不到路径的数量为0，不是骨架路径不兼容。

修复只发生在新隔离试样：外层轴向设为identity，保留动作内部root原始转换；源FBX、源Importer Rig设置和源动作未改。为试样派生有效Generic Avatar并绑定独立AnimatorController，未统一强转Humanoid或修改其他角色Rig。

动作按明确文件选取：近战Idle/Walk/NormalAttack01_SwordShieldAnim，施法者Idle/Walk/Attack01_MagicWandAnim；不再用模糊名称误选WalkBack或JumpAttack。源Root Motion不接导航，试样Animator.applyRootMotion=false。

## 武器修复与碰撞壳

使用同源Zelda/Weapons的Sword01/02、Shield01/02、Axe01、Wand01/02，接到原动作驱动的weaponShield_r/l节点。源FBX同时包含可见武器与UCX碰撞代理，旧直接导入会显示黑方块；新试样剔除UCX/UBX代理显示，不改外部源文件，也不把碰撞壳当装备模型。

剑/斧/杖使用该试样插槽零位；盾增加局部X轴90°校准，避免平躺成托盘。已补待机、移动、攻击图及短段Animator推进画面，尚未逐帧验证手指抓握、挡格接触或完整Timeline命中。

## 材质按模型匹配，保留可修改选项

![同五人两种源色板对照](../../Reports/Design/20261201-zelda-candidates/palette-comparison.png)

上排统一Ally，下排统一PolyArt。统一Ally使H05/H06/H07/H09出现荧光杂色；统一PolyArt则使H08几乎灰黑。推荐H08沿用其源嵌入材质对应的Texture_Character_Ally，其余四人使用同源Zelda/Mapping/PolyArtTex；均复用Roco，不迁入旧渲染Shader，不改变全局曝光或Gamma。

H05/H09的原色板裸脸本身是深棕色格，不是贴图丢失。单纯提高明暗参数没有解决可读性，不将该对比方案作为推荐。保留原配色，另提供FaceReadable可选版本：

- 只选头骨权重>0.7且落在原裸脸UV色格的三角形，复制网格后分出面部材质槽。
- 材质仍用原色板，通过UV材质偏移取同色板较亮暖棕色（188/149/89），不重画贴图或增添五官，不改头发、眼睛、手套和封闭面甲。
- 几何顶点、UV、骨权重、bindpose和三角形索引集合均验证与原网格一致；只是派生材质槽分组。原FBX/贴图及原深棕版本保留，**不是源作者原配色已经被纠正**，也不是用户已选定肤色。

H06/H07封闭头盔不套裸脸改色；H08继续使用其原有匹配色板。原色板和比较变体不计作新身份或星级。

## 连续推进检查的实际范围

![Animator短段连续推进示例](../../Reports/Design/20261201-zelda-candidates/playback-examples.png)

五人分别在Walk、Attack状态以Animator.Update每次0.1秒推进0～0.6秒，每状态7个姿态，共70次检查，另渲染40帧证据。不是把同一静态图复制成动作，也不是进入正常游戏的新角色实战。

- 每人每状态均有7个不同骨骼姿态；全部head高于双脚，外层模型根位置不漂移。
- 五个派生Avatar均有效Generic（非Humanoid），三个动作的曲线路径均无缺失。
- 所选试样无可见UCX/UBX碰撞壳；H05/H09派生面部网格不改变顶点/UV/权重/bindpose/索引集合。
- 20项实际使用源模型、动作、武器和色板的外部源与本项目提取副本哈希均未变；此前记录的138份运行配表、绑点JSON和动画文件也未变。

**这只验证动作起始0.6秒，不能外推完整循环、脚滑、持续播放、技能释放/投射物/命中时序或逐星级效果。** 仍需后续接入阶段验收，不能将五人写作已正常可招募。

## 人数、数据与复现

原43席保留；42席条件提案人数不变，仍是人类10、亡灵8、精灵/海族/野兽/兽人各6；骑士7、战士10、射手6、法师7、刺客6、术士6。这是候选覆盖，不是全部身份已确认。原名字、种族职业、用户备注均未改变，仅新增candidateAssemblyReview字段。

派生资源在Assets/LittleGame/Art/ZeldaCandidateTrials，源仍为LocalRosterSources下此前只读提取的素材。报告和机器结果在Reports/Design/20261201-zelda-candidates：rig-probe.json、trials.json、playback-validation.json、assessment.json、source-validation.json、validation.json及final-editor-checks.json。

复现菜单：Little Game/Characters/Probe Zelda Candidate Rigs、Build Zelda Candidate Trials、Validate Zelda Candidate Playback，均可用现有unity_run_menu_item调用。旧Build Local Roster Review重现原28席历史，新菜单和本报告覆盖其中H05～H09的旧异常结论。首轮Animator组件判空异常、生成资产命名警告已修复，过程记录保留；最终Console状态以final-editor-checks.json为准。

未改运行角色Prefab、商店/属性/技能/羁绊或MCP运行接口，本轮不重复此前四人正常玩法回归；新增菜单直接由已有MCP支持。没有手机构建、提交或推送。O02装备、U05动画仍待处理。
'''
doc=ROOT/'Docs/Design/2026-12-01-zelda-candidate-repair.md';doc.write_text(text,encoding='utf-8')
images=[ROOT/p for row in records for p in row['images'].values()]+[REPORT/f'{id}-playback-{action}-{frame}.png' for id in selected for action in ['Walk','Attack'] for frame in [0,2,4,6]]
assert len(images)==55 and all(p.is_file() for p in images)
assert all(p['allUpright'] and p['outerRootStable'] and p['walkDistinctPoses']==7 and p['attackDistinctPoses']==7 for p in playback)
assert all(all(p[key] for key in ['vertexPositionsPreserved','uvPreserved','weightsPreserved','bindposesPreserved','triangleIndicesPreserved']) for p in playback)
missing=[link for link in re.findall(r'\]\(([^)]+)\)',text) if not (doc.parent/link).resolve().is_file()]
assert not missing
validation={'scope':'isolated candidate revision only','candidateCount':5,'selectedPoseImages':15,'playbackFrames':40,'playbackChecks':70,
 'allEvidenceImagesExist':True,'allShortPlaybackUpright':True,'allOuterRootsStable':True,'allGeometryAndRigDataPreserved':True,
 'missingMarkdownLinks':missing,'primaryRosterCount':len(roster['candidates']),'optimizedProposalCount':42,'namesRacesJobsAndUserEditsUnchanged':True,
 'allIdentitiesAccepted':False,'runtimeIntegrated':False,'fullAnimationAcceptance':False}
(REPORT/'validation.json').write_text(json.dumps(validation,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(validation,ensure_ascii=False))
