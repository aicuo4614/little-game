"""AI-readable effect retrieval: python Tools/EffectLibrary/query.py '水系 命中'"""
import argparse,json,hashlib,sys
sys.stdout.reconfigure(encoding='utf-8')
from build_library import CATALOG

def search(query='',pack=None,group=None,limit=8,offset=0,reviewed=False,include_references=False):
    payload=(CATALOG/'effects.json').read_bytes();rows=json.loads(payload)
    groups={g['id']:g for g in json.loads((CATALOG/'groups.json').read_text(encoding='utf-8'))}
    tokens=query.lower().split();ranked=[]
    for e in rows:
        if not include_references and e.get('role')=='reference':continue
        if pack and e['pack']!=pack:continue
        if group and e.get('groupId')!=group:continue
        if reviewed and e['evidence']['visualReview']!='reviewed':continue
        hay=(e.get('searchText',e['name'])+' '+e.get('reviewSearchText','')).lower();hits=[t for t in tokens if t in hay]
        if tokens and len(hits)!=len(tokens):continue
        score=sum(4 if t in e['name'].lower() else 1 for t in hits)
        score+=20 if e.get('runtimeAddress') else 0
        score+=20 if e['evidence']['visualReview']=='reviewed' else 0
        score-=1000 if e.get('selectionStatus')=='preview-blocked' else 100 if e.get('selectionStatus')=='needs-adaptation' else 0
        ranked.append((score,e))
    ranked.sort(key=lambda pair:(-pair[0],pair[1]['id']))
    selected=[]
    for score,e in ranked[offset:offset+limit]:
        item={k:e.get(k) for k in ('id','name','pack','role','sourceCollection','selectionStatus','qualityFlags','groupId','themes','forms','stages','sourcePath','particleSystems','description','previewStrip','evidence','runtimeAddress')}
        card=groups.get(e.get('groupId'),{})
        item['groupDescription']=card.get('description');item['groupVisualReview']=card.get('visualReview');item['usageConstraints']=card.get('usageConstraints');selected.append(item)
    return dict(catalogHash=hashlib.sha256(payload).hexdigest(),total=len(ranked),offset=offset,items=selected)

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('query',nargs='?',default='');p.add_argument('--pack');p.add_argument('--group');p.add_argument('--limit',type=int,default=8);p.add_argument('--offset',type=int,default=0);p.add_argument('--reviewed',action='store_true');p.add_argument('--include-references',action='store_true');p.add_argument('--id')
    a=p.parse_args()
    if a.id:
        rows=json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'));result=next((e for e in rows if e['id']==a.id),None)
        if result is None:p.error('Unknown effect id')
    else:result=search(a.query,a.pack,a.group,max(1,min(a.limit,100)),max(0,a.offset),a.reviewed,a.include_references)
    print(json.dumps(result,ensure_ascii=False,indent=2))
