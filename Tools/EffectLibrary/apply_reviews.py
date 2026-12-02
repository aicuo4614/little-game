"""Merge actually inspected evidence notes. Does not approve every group member."""
import json
from build_library import CATALOG,VAULT,dump

POSITIVE_KEYWORDS={
 'toon-fire-water-2.0/water/slash':['环斩','水环','水刃','潮汐挥击','蓝色','旋转'],
 'toon-fire-water-2.0/fire/slash':['火环斩','火弧','多次切割','橙色'],
 'toon-fire-water-2.0/water/beam':['水柱','持续喷流','竖直'],
 'toon-fire-water-2.0/fire/beam':['火柱','持续喷火','竖直'],
 'toon-fire-water-2.0/water/misc':['水雨','落水','落点水花','蓝色'],
 'toon-fire-water-2.0/fire/impact':['轻命中','落地火团','短星芒'],
 'black-mage-1.2/poison/zone':['毒池','腐蚀区','绿色','持续区域'],
 'black-mage-1.2/fire/impact':['熔岩','地面喷发','岩体','预示'],
 'black-mage-1.2/dark/vortex':['黑洞','紫色','旋涡','蓄力'],
 'black-mage-1.2/dark/cast':['起手','青黑烟气','蓄力','短星芒'],
 'sword-pro-3.0/physical/slash':['刀弧','挥击','连击','灰烟'],
 'sword-pro-3.0/physical/thrust':['刺击','接触点','蓝白碎粒'],
 'sword-pro-3.0/physical/misc':['空间切面','蓝紫圆环','结界'],
 'sword-pro-3.0/earth/misc':['地面重击','亮刺','灰烟']}

def main():
    notes=json.loads((CATALOG/'review-notes.json').read_text(encoding='utf-8'))
    for extra in sorted(CATALOG.glob('super-review-notes*.json')):
        notes.update(json.loads(extra.read_text(encoding='utf-8')))
    groups=json.loads((CATALOG/'groups.json').read_text(encoding='utf-8'))
    rows=json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'));byid={e['id']:e for e in rows}
    anchor_path=CATALOG/'review-anchors.json'
    anchors=json.loads(anchor_path.read_text(encoding='utf-8')) if anchor_path.exists() else {}
    updated=0
    for group in groups:
        note=notes.get(group['id']);evidence=group.get('visualEvidence')
        if not note or not evidence:continue
        group['description']=note['description'];group['usageConstraints']=note['usage']
        group['visualReview']='representatives-reviewed'
        if group['id'] not in anchors:
            observed=note.get('observedIds',evidence['representativeIds'])
            anchors[group['id']]={'date':'2026-12-02','scope':'sampled-time-atlas representatives; not full natural playback or game acceptance','context':note.get('reviewContext','Historical isolated shape observation; see individual capture context'),'evidence':note.get('reviewEvidence',evidence['representativeTimeAtlas']),'observedIds':observed,'individualStrips':{eid:byid[eid].get('previewStrip') for eid in observed if eid in byid}}
            if note.get('reviewContext','').startswith('Gamma historical'):
                anchors[group['id']]['individualStrips']={eid:str(VAULT/'previews'/eid/'strip.png') for eid in observed}
        group['review']=anchors[group['id']]
        group['review'].setdefault('context',note.get('reviewContext','Historical Gamma isolated shape screening; Linear supplement is separate.'))
        for eid in group['effectIds']:
            if eid in byid:
                byid[eid]['groupKnowledge']=group['id']
                byid[eid]['reviewSearchText']=' '.join(note.get('keywords',POSITIVE_KEYWORDS.get(group['id'],[])))
                if eid in group['review']['observedIds']:
                    byid[eid]['evidence']['visualReview']='reviewed'
                    byid[eid]['review']={'date':'2026-12-02','scope':'six-timestamp image observation; not full lifecycle or game approval','groupId':group['id'],'context':group['review']['context'],'evidence':group['review']['evidence'],'individualStrip':group['review']['individualStrips'].get(eid)}
                    if group['effectCount']==1:byid[eid]['description']=note['description']
                if group['id'] in ('black-mage-1.2/other/misc','black-mage-1.2/ice/misc'):byid[eid]['role']='reference'
                e=byid[eid]
                if (e['pack'],e['name']) in (('black-mage-1.2','Dark projectile'),('black-mage-1.2','TargetMarker'),('toon-fire-water-2.0','Fire meteors')):
                    e['selectionStatus']='preview-blocked';e['qualityFlags']=['六帧观察未见可辨识主体；先查呈现依赖/激活/朝向，不能按名字直接选用']
                elif e['pack']=='toon-fire-water-2.0' and e['name']=='Fire thrower ultra':
                    e['selectionStatus']='needs-adaptation';e['qualityFlags']=['观察中有品红异常，优先比较普通Fire thrower']
        updated+=1
    dump(CATALOG/'groups.json',groups);dump(CATALOG/'effects.json',rows);dump(anchor_path,anchors)
    print('Reviewed group notes merged:',updated)
if __name__=='__main__':main()
