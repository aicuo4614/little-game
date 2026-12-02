"""Prepare a separate Unity 2022/URP14 observation project, leaving the game untouched."""
import argparse,hashlib,json,pathlib,re,shutil
from build_library import ROOT,VAULT,CATALOG,dump
from metadata import canonical_meta
LAB=VAULT/'unity-preview'
def main():
    global LAB
    parser=argparse.ArgumentParser();parser.add_argument('--pack',action='append');parser.add_argument('--lab',default='unity-preview');args=parser.parse_args()
    if not re.fullmatch(r'unity-preview[a-z0-9-]*',args.lab):raise ValueError('Invalid lab name')
    LAB=VAULT/args.lab
    manifest=json.loads((ROOT/'Packages/manifest.json').read_text(encoding='utf-8-sig'))['dependencies']
    deps={k:v for k,v in manifest.items() if k.startswith('com.unity.') and k not in ('com.unity.textmeshpro','com.unity.test-framework','com.unity.scriptablebuildpipeline')}
    for k,v in list(deps.items()):
        if v.startswith('file:'):deps[k]='file:'+str(ROOT/'Packages'/v[5:]).replace('\\','/')
    dump(LAB/'Packages/manifest.json',{'dependencies':deps})
    (LAB/'ProjectSettings').mkdir(parents=True,exist_ok=True)
    shutil.copyfile(ROOT/'ProjectSettings/ProjectVersion.txt',LAB/'ProjectSettings/ProjectVersion.txt')
    # Each package has a separate GUID namespace; shared source files cannot silently overwrite each other.
    rows=[];excluded=[];metadata_repairs=[]
    for pack in json.loads((CATALOG/'packages.json').read_text(encoding='utf-8')):
        key=pack['id'];records=json.loads((VAULT/'manifests'/f'{key}.json').read_text(encoding='utf-8'))
        if args.pack and key not in args.pack:continue
        print('Preparing observation assets',key,flush=True)
        state_path=LAB/('prepared-'+key+'.json')
        prepared=json.loads(state_path.read_text(encoding='utf-8')) if state_path.exists() else {}
        mapping={r['guid']:hashlib.md5(('little-game-effects:'+key+':'+r['guid']).encode()).hexdigest() for r in records}
        for record_index,rec in enumerate(records):
            rel=rec['path'];src=VAULT/'sources'/key/rel
            if src.suffix.lower() in ('.cs','.unity','.pdf','.docx','.txt','.json','.wav','.mp3','.mp4','.lighting') or not src.suffix:
                excluded.append({'pack':key,'path':rel,'reason':'not imported into observation project; source retained'})
                continue
            dst=LAB/'Assets/Library'/key/rel[7:];dst.parent.mkdir(parents=True,exist_ok=True)
            if prepared.get(rec['guid'])==rec['sha256'] and dst.exists():continue
            data=src.read_bytes()
            if src.suffix.lower() in ('.prefab','.mat','.asset','.anim','.controller','.shader','.shadergraph','.shadersubgraph','.playable'):
                try:
                    text=data.decode('utf-8-sig')
                    text=re.sub(r'\b[a-f0-9]{32}\b',lambda m:mapping.get(m.group(),m.group()),text)
                    text=text.replace('Assets/Hovl Studio/',f'Assets/Library/{key}/Hovl Studio/')
                    text=text.replace('Assets/Piloto Studio/',f'Assets/Library/{key}/Piloto Studio/')
                    data=text.encode('utf-8')
                except UnicodeDecodeError:pass
            dst.write_bytes(data)
            meta=pathlib.Path(str(src)+'.meta')
            if meta.exists():
                text=meta.read_text(encoding='utf-8-sig',errors='replace')
                text,repair=canonical_meta(text,rec['guid'])
                if repair:metadata_repairs.append({'pack':key,'path':rel,**repair})
                text=re.sub(r'\b[a-f0-9]{32}\b',lambda m:mapping.get(m.group(),m.group()),text)
                pathlib.Path(str(dst)+'.meta').write_text(text,encoding='utf-8')
            prepared[rec['guid']]=rec['sha256']
            if record_index%100==0:dump(state_path,prepared);print(key,record_index,'/',len(records),flush=True)
        dump(state_path,prepared)
        for rec in records:
            if rec['path'].endswith('.prefab'):rows.append({'id':key+'/'+rec['guid'],'path':'Assets/Library/'+key+'/'+rec['path'][7:]})
    dump(LAB/'jobs.json',{'items':rows,'output':str(VAULT/'previews').replace('\\','/')})
    dump(CATALOG/'observation-import.json',{'project':str(LAB),'guidNamespace':'md5(little-game-effects:pack:sourceGuid)','excluded':excluded,'metadataRepairs':metadata_repairs,'note':'Isolated observation copies only; omitted scripts/audio are retained externally. Missing behaviours are recorded, not approved.'})
    (LAB/'Assets/Editor').mkdir(parents=True,exist_ok=True)
    shutil.copyfile(ROOT/'Tools/EffectLibrary/EffectLibraryLab.cs',LAB/'Assets/Editor/EffectLibraryLab.cs')
    print('Prepared observation project:',LAB,'prefabs:',len(rows),flush=True)
if __name__=='__main__':main()
