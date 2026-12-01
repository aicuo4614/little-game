from pathlib import Path
from collections import Counter
import json

ROOT=Path('E:/Project/little-game')
OUT=ROOT/'Reports/Design/20261201-unit-roster'
AC=Path('E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets')
Z=AC/'Zelda/Model'
C=AC/'Characters'
P1=AC/'RPG Monster Wave Polyart/Prefabs/PolyartDefault'
P2=AC/'RPGMonsterWave02Polyart/Prefabs'
E='https://assetstore.unity.com/packages/3d/characters/toon-rts-units-elves-132685'
O='https://assetstore.unity.com/packages/3d/characters/toon-rts-units-orcs-78906'
SEA='https://www.meshtint.com/products/monsters-ultimate-pack-10-cute-series'
BEAST='https://www.meshtint.com/collections/ultimate-packs-cute-series/products/monsters-ultimate-pack-03-cute-series'
data=json.loads((OUT/'source-inventory.json').read_text(encoding='utf-8'))
rows=[]
def add(id,race,job,name,source,look,work,external=False):
    source=str(source)
    if not external and not Path(source).is_file(): raise ValueError(source)
    rows.append(dict(id=id,race=race,job=job,name=name,source=source,look=look,work=work,availability='external_candidate' if external else 'local_source',decision='proposed',starAppearance='same_model_allowed',userNotes=''))
def hero(i,race,job,name,src,look,work='已有实战模型；新版技能与职业另议'):
    add(i,race,job,name,ROOT/f'Assets/Package_Unit/Low/Base/{src}/{src}.prefab',look,work)
def chain(key): return data['chains'][key][-1]['prefab']
hero('H01','人类','骑士','赤蔷骑士','Knight','人类面容、重甲、头盔和红色胸饰')
hero('H02','人类','射手','游侠','Ranger','人类弓手、远程武器')
hero('H03','人类','法师','雷法师','Mage','人类施法者、法师服饰')
hero('H04','人类','刺客','无帽盗贼','Rogue','人类轻装近战')
add('H05','人类','骑士','圣殿卫士',Z/'TemplarSK.FBX','人类面容、圣殿甲胄','补盾牌和防御动作；与赤蔷骑士做轮廓区分')
add('H06','人类','骑士','重铠卫士',Z/'HeavyKnightSK.FBX','封闭头盔、厚重肩甲','本地预览确认重甲轮廓；补剑盾或重武器')
add('H07','人类','战士','铁锋战士',Z/'WarriorSK.FBX','人类战斗盔甲、近战装备方向','与两名骑士区分攻击姿态和武器')
add('H08','人类','术士','奥术医师',Z/'WizardSK.FBX','人类法袍施法者','需法杖与治疗表现；不是源包自带治疗技能')
add('H09','人类','术士','战地咒医',Z/'BattleMageSK.FBX','人类巫帽、异于Wizard的长袍与脸部','需治疗/吸取生命的表现，与H08做不同定位')
hero('U01','亡灵','战士','骷髅战士','Skeleton_Warrior','骷髅与近战装备')
hero('U02','亡灵','射手','骷髅弩手','Skeleton_Minion','骷髅远程单位')
hero('U03','亡灵','法师','骷髅冰法','Skeleton_Mage','骷髅施法者')
hero('U04','亡灵','刺客','骷髅盗贼','Skeleton_Rogue','骷髅轻装近战')
add('U05','亡灵','骑士','骨盾卫士',Path('E:/Project/AutoClash_20210125/AutoClash1/Assets/ModelNew/BoneGuard.prefab'),'骷髅盾卫；存在DropShield模型','ModelNew有装配prefab，须查依赖并剥离原游戏脚本')
add('U06','亡灵','法师','巫妖',C/'004_Undead_Lich/004_Undead_Lich.prefab','独立亡灵施法者','与U03区分控制和爆发主题')
add('U07','亡灵','术士','游魂',AC/'Ghost Cute Series/Prefabs/Ghost.prefab','幽灵轮廓；不按人类改色计数','可做生命吸取；漂浮仅作表现，不新增空军规则')
add('U08','亡灵','术士','怨灵',P2/'SpecterDefault.prefab','另一套幽魂模型','须与Ghost同机位比较；造型过近则保留其一并补替代')
for i,job,name,look,work in [
 ('E01','骑士','银盾守卫','蓝银甲、长盾和剑','步行盾卫，须检验头身比'),
 ('E02','骑士','金叶枪骑','金甲、坐骑、长枪和盾','用户图示候选；骑乘外观不等于替换现有骑士'),
 ('E03','战士','林锋枪卫','长枪、步兵甲胄','使用步兵/枪兵动作'),
 ('E04','射手','翠林长弓','尖耳人形、弓和箭袋','步行弓手'),
 ('E05','射手','逐风骑射','精灵弓手加坐骑','与E04须有独立轮廓和技能，不仅换配色'),
 ('E06','法师','星辉法师','冠饰、法袍、宝石法杖','法术输出主题'),
 ('E07','术士','林泉祭司','自然配饰、绿色法袍和法杖','从独立装配选型；治疗技能需本项目制作')]:
    add(i,'精灵',job,name,E,look,work+'；外部资源未获取，装备选型尚需核对',True)
add('S01','海族','战士','甲壳斗士',chain('shell'),'背壳、双钳的寄居蟹','由旧甲壳骑士候选改作战士；不要只因壳硬就归骑士')
add('S02','海族','刺客','潮汐蛇妖',chain('snake'),'蛇妖轮廓','需看实际图确认海族主题与突袭动作，普通陆蛇不能仅改名充数')
add('S03','海族','战士','深潮钳卫',P2/'CrabMonsterDefault.prefab','独立蟹怪','与S01比较轮廓，不能只做高低费同技能')
add('S04','海族','战士','礁甲巨龟',SEA,'海龟或Titan Turtle的明确龟类轮廓','优先挑非现代枪械装配；单形态也可',True)
add('S05','海族','射手','潮叉投手',SEA,'Fish Merman、三叉戟与投掷动作','射手以投掷为普攻，需三叉戟离手与返回表现；不拿持刀Fish Man充射手',True)
add('S06','海族','战士','鲨齿海盗',SEA,'鲨鱼头、鳍、粗壮双足','使用可步行的Shark Humanoid，不要求水中游泳形态',True)
add('S07','海族','法师','深海咒师',SEA,'章鱼触手、多臂施法','优先选择魔法向装配，避免商品图现代护目镜和炮管破坏主题',True)
add('B01','野兽','刺客','月牙猎手',chain('wolf'),'狼或狼人','可固定一个阶段，保留猛扑动作')
add('B02','野兽','刺客','沟渠潜猎者',P2/'RatAssassinDefault.prefab','鼠类刺客','检查匕首或爪击动作和伏低姿态')
add('B03','野兽','术士','血翼蝠',P1/'Bat.prefab','活体蝙蝠','吸取生命体现术士回血；不将活蝙蝠硬归亡灵')
add('B04','野兽','法师','雷纹灵猫',BEAST,'Cat Lightning或Cat Bolt的猫形与雷电主题','可固定单形态；魔法投射与法术表现需接入',True)
add('B05','野兽','战士','獠牙战犬',BEAST,'Dog Bowwow的犬形近战轮廓','用咬击、扑击，不强塞人形挥剑动作',True)
add('B06','野兽','刺客','掘地潜猎',BEAST,'Burrow/Mole Rat鼹鼠家族','地底出入和突袭；鼠刺客是另一套持械角色，须保持区别',True)
add('O01','兽人','战士','兽人酋长',C/'011_Orc_Chieftain/Prefabs/011_orc_chieftain.prefab','兽人头脸、壮硕体型和酋长武器','检查原模型武器和动作依赖')
add('O02','兽人','战士','狂刃斗士',C/'012_Orc_Berserker/Prefabs/Berserker.prefab','兽人狂战士','与酋长区分范围攻击和单体输出')
add('O03','兽人','战士','兽人步战',C/'013_Orc_Grunt/Prefabs/013_Orc_Grunt.prefab','兽人步兵','较低复杂度近战，不能只复制前两者技能')
add('O04','兽人','射手','猎头者',C/'015_Orc_HeadHunter/Prefabs/Orc_archer_withBow.prefab','兽人弓手','源带弓箭装配；检查射击动作')
add('O05','兽人','术士','荒原巫医',C/'014_Orc_Warlock/Prefabs/Warlock.prefab','兽人施法者、法杖','治疗或吸血能力需单独设计')
add('O06','兽人','法师','焰牙咒师',O,'官方预览中的红袍兽人法杖施法者','与本地Warlock换一套头脸、衣装和武器；源动作待获取核对',True)
assert len({x['id'] for x in rows})==len(rows)
races=Counter(x['race'] for x in rows);jobs=Counter(x['job'] for x in rows)
assert all(v>=6 for v in races.values()) and all(v>=6 for v in jobs.values())
result={'schema':'little-game.unit-roster-draft/v1','date':'2026-12-01','status':'proposal_not_runtime_config','rules':{'minimumPerRace':6,'minimumPerJob':6,'starFormsCountAsOne':True,'sameModelAcrossStarsAllowed':True,'appearanceApprovalRequired':True},'counts':{'races':dict(races),'jobs':dict(jobs),'availability':dict(Counter(x['availability'] for x in rows))},'candidates':rows}
(OUT/'expanded-roster.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
table=['| ID | 角色称呼草案 | 职业 | 外形依据 | 来源状态 | 仍需处理 |','| --- | --- | --- | --- | --- | --- |']
parts=[]
for race in races:
    lines=table.copy()
    for x in rows:
        if x['race']!=race:continue
        source_label='外部候选' if x['availability']=='external_candidate' else '本地模型'
        lines.append(f"| {x['id']} | {x['name']} | {x['job']} | {x['look']} | [{source_label}]({x['source'].replace(chr(92),'/').replace(' ','%20')}) | {x['work']} |")
    parts.append('## '+race+'候选\n\n'+'\n'.join(lines))
(OUT/'expanded-tables.md').write_text('\n\n'.join(parts)+'\n',encoding='utf-8')
print(json.dumps(result['counts'],ensure_ascii=False));print('total',len(rows))
