"""Plan/import one selected dependency closure. Never modifies a Timeline or original archive."""
import argparse,hashlib,json,pathlib,re
from build_library import ROOT,VAULT,CATALOG,dump,digest
from metadata import canonical_meta

# Serialized material upgrade bookkeeping from Built-in/URP/HDRP, not effect behaviours.
MATERIAL_VERSION_SCRIPTS={'639247ca83abc874e893eb93af2b5e44','d0353a89b1f911e48b9e16bdc9f2e058','da692e001514ec24dbc4cca1949ff7e8'}

def material_content(text):
    blocks=re.split(r'(?=^--- !u!)',text,flags=re.M)
    removed=[];kept=[]
    for block in blocks:
        script=re.search(r'm_Script:.*guid:\s*([a-f0-9]{32})',block)
        if block.startswith('--- !u!114 ') and script and script.group(1) in MATERIAL_VERSION_SCRIPTS and re.search(r'^  version: \d+',block,re.M):removed.append(script.group(1))
        else:kept.append(block)
    return ''.join(kept),removed

def prepare(effect_id,address,apply=False):
    if not re.fullmatch(r'[a-z][a-z0-9_/]*',address) or '..' in address:raise ValueError('Use a lowercase logical address')
    rows=json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'))
    row=next(e for e in rows if e['id']==effect_id)
    records=json.loads((VAULT/'manifests'/f"{row['pack']}.json").read_text(encoding='utf-8'))
    index={r['guid']:r for r in records};pending=[row['sourceGuid']];found={};unresolved=set();scripts=[]
    text_ext={'.prefab','.mat','.asset','.anim','.controller','.shader','.shadergraph','.shadersubgraph','.playable'}
    while pending:
        guid=pending.pop()
        if guid in found:continue
        if guid not in index:unresolved.add(guid);continue
        rec=index[guid];found[guid]=rec
        src=VAULT/'sources'/row['pack']/rec['path']
        if src.suffix=='.cs':scripts.append(rec['path'])
        if src.suffix.lower() in text_ext:
            content=src.read_text(encoding='utf-8-sig',errors='replace')
            if src.suffix=='.mat':content,_=material_content(content)
            pending.extend(set(re.findall(r'\b[a-f0-9]{32}\b',content))-found.keys())
    # Built-in GUIDs and unrelated ShaderGraph object ids are not necessarily missing asset references.
    unresolved_asset=[]
    for rec in found.values():
        src=VAULT/'sources'/row['pack']/rec['path']
        if src.suffix in text_ext:
            content=src.read_text(encoding='utf-8-sig',errors='replace')
            if src.suffix=='.mat':content,_=material_content(content)
            unresolved_asset+= [g for g in re.findall(r'guid:\s*([a-f0-9]{32})',content) if g not in index and not g.startswith('0000000000000000')]
    metadata_repairs=[]
    for guid,rec in found.items():
        meta=pathlib.Path(str(VAULT/'sources'/row['pack']/rec['path'])+'.meta')
        if meta.exists():
            _,repair=canonical_meta(meta.read_text(encoding='utf-8-sig'),guid)
            if repair:metadata_repairs.append({'path':rec['path'],**repair})
    plan={'effectId':effect_id,'runtimeAddress':address,'files':len(found),'presentationScriptsRequiringAdapter':scripts,'unresolvedAssetGuids':sorted(set(unresolved_asset)),'metadataRepairs':metadata_repairs,
          'applied':False,'materialAdaptation':'Strip only known Built-in/URP/HDRP material AssetVersion subassets in copies, preserving material properties. Unity recreates current-pipeline editor metadata.', 'note':'Imported copies still require material/pipeline, visual, timeline and pool validation.'}
    if not apply:return plan
    if scripts or unresolved_asset:raise ValueError(json.dumps(plan,ensure_ascii=False))
    prefix='Assets/LittleGame/Art/EffectLibrarySelected/'+row['pack']+'/'
    mapping={g:hashlib.md5(('little-game-selected-vfx:'+row['pack']+':'+g).encode()).hexdigest() for g in found}
    targets={g:ROOT/(('Assets/Package_Effect/Low/Base/'+address+'.prefab') if g==row['sourceGuid'] else prefix+r['path'][7:]) for g,r in found.items()}
    staged=[]
    for guid,rec in found.items():
        src=VAULT/'sources'/row['pack']/rec['path'];dst=targets[guid]
        if digest(src)!=rec['sha256']:raise ValueError('Source hash changed: '+str(src))
        data=src.read_bytes()
        if src.suffix.lower() in text_ext:
            text=data.decode('utf-8-sig')
            if src.suffix=='.mat':text,_=material_content(text)
            text=re.sub(r'\b[a-f0-9]{32}\b',lambda m:mapping.get(m.group(),m.group()),text)
            for folder in ('Hovl Studio','Piloto Studio'):text=text.replace('Assets/'+folder+'/',prefix+folder+'/')
            data=text.encode('utf-8')
        meta=pathlib.Path(str(src)+'.meta').read_text(encoding='utf-8-sig')
        meta,_=canonical_meta(meta,guid)
        meta=re.sub(r'\b[a-f0-9]{32}\b',lambda m:mapping.get(m.group(),m.group()),meta).encode('utf-8')
        for path,content in ((dst,data),(pathlib.Path(str(dst)+'.meta'),meta)):
            if path.exists() and path.read_bytes()!=content:raise FileExistsError('Refusing to overwrite: '+str(path))
            staged.append((path,content))
    for path,data in staged:path.parent.mkdir(parents=True,exist_ok=True);path.write_bytes(data)
    row['runtimeAddress']=address;row['runtimePreparation']={'state':'imported-unvalidated','sourceSha256':row['sourceSha256']}
    dump(CATALOG/'effects.json',rows);plan['applied']=True
    dump(CATALOG/'preparations'/(row['pack']+'-'+row['sourceGuid']+'.json'),plan)
    return plan

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('id');p.add_argument('--address',required=True);p.add_argument('--apply',action='store_true');a=p.parse_args()
    print(json.dumps(prepare(a.id,a.address,a.apply),ensure_ascii=False,indent=2))
