"""Create multilingual retrieval metadata, keeping inference separate from visual review."""
import collections,json,pathlib,re
from build_library import CATALOG,VAULT,dump

THEMES={
 'fire':('火焰 熔岩 燃烧 火系',['fire','flame','lava','magma','burn','inferno']),
 'water':('水系 海族 水流 水花 潮汐',['water','aqua','ocean','beach','surf','splash']),
 'ice':('冰霜 冰系 冻结',['ice','frost','snow','frozen']),
 'lightning':('雷电 闪电 电系',['lightning','electric','thunder','storm']),
 'poison':('毒液 毒雾 酸液 中毒',['poison','toxic','acid','venom']),
 'nature':('自然 植物 叶片 根须',['nature','leaf','leaves','root','vine','plant']),
 'holy':('圣光 治疗 复活 祝福',['holy','heal','rebirth','bless','light of','angel']),
 'dark':('暗系 亡灵 黑法术 虚空 灵魂',['dark','black','void','universe','soul','ink','death']),
 'arcane':('奥术 魔法 秘法',['arcane','magic','wizard']),
 'wind':('风系 龙卷 气流',['wind','air','tornado','gale']),
 'earth':('土石 岩石 地面 地刺',['earth','rock','stone','spike','ground']),
 'physical':('物理 剑斩 近战 刀剑',['sword','slash','prick','blade','weapon']),
 'other':('其他 装饰 演示',['disco','heart','coin','money','confetti','staff','demo'])}
FORMS={
 'slash':('挥斩 斩击 近战',['slash','cut','blade']),
 'thrust':('突刺 刺击 直线 近战',['prick','thrust','stab']),
 'projectile':('弹体 远程 飞行 发射',['projectile','missile','orb','bolt','arrow','ball']),
 'impact':('命中 爆点 受击 冲击',['hit','impact','burst','explosion','eruption','detonation']),
 'zone':('范围 地面 法阵 领域 毒池',['zone','circle','puddle','pool','signet','rain','ring','area']),
 'aura':('持续 状态 增益 减益 光环 护盾',['aura','buff','debuff','shield','protection']),
 'beam':('射线 喷射 持续 直线',['beam','laser','thrower','breath','stream']),
 'vortex':('旋涡 龙卷 聚拢',['vortex','tornado','spiral','black hole']),
 'cast':('施法 起手 蓄力',['cast','charge','flash']),
 'portal':('传送 入口 召唤',['portal','gate','summon']),
 'misc':('其他 待判断',[])}

COLLECTIONS={
 'Universe':'宇宙 星辰 星云', 'Water':'水系 海族 水流 水花', 'Disco':'音乐 声波 迪斯科 音符',
 'Holy':'圣光 神圣 治疗', 'Arcane':'奥术 秘法', 'Cosmic Cubemap':'宇宙 星空 天体', 'Wind':'风系 气流',
 'Bees':'蜂群 蜜蜂 蜂巢', 'Void':'虚空 空间', 'Nature':'自然 植物 根须',
 'Arcade Pixel Retro VFX Pack':'像素 复古 街机', 'Shock':'雷电 电击 触电 电弧', 'Poison And Acid':'毒液 酸液 腐蚀 毒雾',
 'Mist':'雾气 迷雾 烟雾', 'Tech':'科技 科幻 机械 能量', 'Fairy':'仙灵 花粉 梦幻',
 'MegaBundle Exclusives':'合集专属 混合', 'Dark':'黑暗 暗影 亡灵', 'Frost':'冰霜 寒冰 冰系',
 'Light':'光系 光束 光点', 'Circus':'马戏 彩色 装饰', 'Fire':'火焰 熔岩 火系',
 'Crimson':'血色 鲜血 血系 红色', 'Elemental Mesh FX':'元素 网格 主体'}

NAME_ALIASES={'tentacle':'触手','octopus':'章鱼','wave':'波浪 海浪 波面','shield':'护盾','heal':'治疗','tornado':'龙卷',
 'beam':'射线','muzzle':'枪口','piercing':'穿刺','chain':'链式','rain':'雨幕','pillar':'光柱','geyser':'喷泉',
 'wall':'屏障','dome':'穹顶','bubble':'气泡','wing':'翅膀','butterfly':'蝴蝶','bee':'蜂群','sword':'剑',
 'laser':'激光','eruption':'喷发','burst':'爆点','spark':'火花','orb':'光球','trail':'拖尾','slash':'斩击',
 'horizontal':'横向','vertical':'纵向','cone':'锥形','nova':'新星爆发'}

def main():
    rows=json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'))
    groups=collections.defaultdict(list)
    for e in rows:
        source=(e['sourceFolder']+'/'+e['name']).lower()
        parts=e['sourcePath'].split('/')
        collection=parts[3] if len(parts)>3 and parts[2]=='Elemental VFX Mega Bundle' else None
        e['sourceCollection']=collection
        collection_tags=COLLECTIONS.get(collection,'')
        split_name=re.sub(r'(?<=[a-z])(?=[A-Z])',' ',e['name']).lower()
        name_tags=' '.join(alias for word,alias in NAME_ALIASES.items() if re.search(r'(?<![a-z])'+word+r's?(?![a-z])',split_name))
        e['nameKeywords']=name_tags
        themes=[k for k,(cn,words) in THEMES.items() if any(w in source for w in words)] or ['arcane']
        forms=[k for k,(cn,words) in FORMS.items() if words and any((bool(re.search(r'(?<![a-z])stab(?![a-z])',split_name)) if w=='stab' else w in e['name'].lower()) for w in words)] or ['misc']
        name=e['name'].lower()
        stages=['cast'] if any(w in name for w in ('cast','charge','flash')) else ['impact'] if any(w in name for w in ('hit','impact','splash')) else ['sustain'] if any(w in name for w in ('loop','aura','zone','buff','beam','thrower')) else ['travel'] if any(w in name for w in ('projectile','missile','orb','arrow')) else ['undetermined']
        # Group by source theme folder and form; retained individual IDs avoid collapsing distinct effects.
        primary=next((t for t in themes if t not in ('physical','arcane','other')),themes[0])
        form=forms[0];group=e['pack']+'/'+primary+'/'+form
        stage_tags={'cast':'起手 蓄力 施法','impact':'命中 爆点','sustain':'持续 状态','travel':'飞行 弹道','undetermined':'阶段待判断'}
        e.update(groupId=group,themes=themes,forms=forms,stages=stages,tags=[THEMES[t][0] for t in themes]+[FORMS[f][0] for f in forms]+[stage_tags[s] for s in stages],
                 classificationEvidence='source-path/name inference; not visual acceptance',
                 searchText=' '.join([e['name'],e['sourceFolder'],e['pack'],collection_tags,name_tags]+[THEMES[t][0] for t in themes]+[FORMS[f][0] for f in forms]+[stage_tags[s] for s in stages]))
        observation=VAULT/'previews-linear'/e['id']/'observation.json'
        if not observation.exists():observation=VAULT/'previews'/e['id']/'observation.json'
        if observation.exists():
            data=json.loads(observation.read_text(encoding='utf-8'));e['observation']=data
            e['previewStrip']=str(observation.parent/'strip.png') if data.get('strip') else None
        groups[group].append(e)
    prior={g['id']:g for g in json.loads((CATALOG/'groups.json').read_text(encoding='utf-8'))} if (CATALOG/'groups.json').exists() else {}
    cards=[]
    for gid,effects in sorted(groups.items()):
        pack,theme,form=gid.split('/')
        card=dict(id=gid,title=THEMES[theme][0]+' / '+FORMS[form][0],pack=pack,effectCount=len(effects),
            effectIds=[e['id'] for e in effects],
            description='按源目录与名称归类；具体形状、方向、节奏与适用范围等待动态证据审核。',
            suggestedStage={'slash':'动作挥击','thrust':'动作刺击','projectile':'飞行','impact':'命中','zone':'范围或持续','aura':'状态持续','beam':'持续喷射','cast':'起手蓄力'}.get(form,'依技能确认'),
            usageConstraints=['本组只给出检索方向，不代表组内所有效果可以互换。','组内条目仍须查看动态证据、时序与方向；缺少运行地址时不能直接写入Timeline。'],
            visualReview='pending',representatives=[e['id'] for e in effects[:min(4,len(effects))]])
        old=prior.get(gid)
        if old:
            for key in ('description','usageConstraints','visualReview','representatives','review','visualEvidence'):
                if key in old:card[key]=old[key]
            if set(old.get('effectIds',[]))!=set(card['effectIds']):card['membershipChanged']=True
        cards.append(card)
    dump(CATALOG/'effects.json',rows);dump(CATALOG/'groups.json',cards)
    print(json.dumps({'effects':len(rows),'groups':len(cards)},ensure_ascii=False))
if __name__=='__main__':main()
