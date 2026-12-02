"""Read-only package ingestion. Originals remain outside Unity; catalog is reproducible."""
import argparse, collections, gzip, hashlib, json, pathlib, re, shutil, tarfile, zipfile

ROOT = pathlib.Path(__file__).resolve().parents[2]
SOURCE = pathlib.Path('E:/Art/plugins/effects')
VAULT = pathlib.Path('E:/Art/effect-library')
CATALOG = ROOT / 'ArtLibrary/Effects'

def dump(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')

def digest(path):
    h=hashlib.sha256()
    with path.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024), b''): h.update(b)
    return h.hexdigest()

def ingest(fileobj, key):
    destination=VAULT/'sources'/key
    destination.mkdir(parents=True,exist_ok=True)
    # Use gzip.GzipFile: tarfile's streaming gzip reader mishandles these FEXTRA headers.
    pending={}; records=[]
    with gzip.GzipFile(fileobj=fileobj) as gz, tarfile.open(fileobj=gz,mode='r|') as tar:
        for member in tar:
            parts=[p for p in member.name.strip('/').split('/') if p!='.']
            if not member.isfile() or len(parts)!=2 or parts[1] not in ('asset','asset.meta','pathname'): continue
            guid,kind=parts
            if not re.fullmatch('[a-fA-F0-9]{32}',guid): continue
            folder=destination/'.objects'/guid;folder.mkdir(parents=True,exist_ok=True)
            with tar.extractfile(member) as src,(folder/kind).open('wb') as out: shutil.copyfileobj(src,out)
            pending[guid]=folder
    for guid,folder in pending.items():
        if not (folder/'pathname').exists(): continue
        raw=(folder/'pathname').read_text(encoding='utf-8-sig',errors='replace')
        path=raw.splitlines()[0].strip('\x00 ').replace('\\','/')
        rel=pathlib.PurePosixPath(path)
        if not path.startswith('Assets/') or '..' in rel.parts or any(':' in part for part in rel.parts): raise ValueError(path)
        target=destination/path
        if not target.resolve().is_relative_to(destination.resolve()):raise ValueError(path)
        if not (folder/'asset').exists(): continue
        target.parent.mkdir(parents=True,exist_ok=True)
        shutil.copyfile(folder/'asset',target)
        if (folder/'asset.meta').exists(): shutil.copyfile(folder/'asset.meta',str(target)+'.meta')
        records.append(dict(guid=guid,path=path,sha256=digest(target),size=target.stat().st_size,pathnameTrailer=raw[len(raw.splitlines()[0]):] or None))
    dump(VAULT/'manifests'/f'{key}.json',records)
    return records

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--inspect-yaml',action='store_true');args=parser.parse_args()
    CATALOG.mkdir(parents=True,exist_ok=True)
    packages=[('black-mage-1.2',SOURCE/'Black_mage_spells_v1.2.unitypackage'),
              ('sword-pro-3.0',next(SOURCE.rglob('Sword slashes PRO v3.0.unitypackage'))),
              ('super-magic-1.8',SOURCE/'Super Magic FX - 1700 Unique VFX 1.8.unitypackage')]
    archives=[]
    for key,path in packages:
        manifest=VAULT/'manifests'/f'{key}.json'
        if manifest.exists(): records=json.loads(manifest.read_text(encoding='utf-8'))
        else: records=[]
        if not records:
            print('Extracting',key,flush=True)
            with path.open('rb') as f: records=ingest(f,key)
        archives.append(dict(id=key,source=str(path),sha256=digest(path),assets=records))
    archive=next(SOURCE.glob('*.zip'));key='toon-fire-water-2.0'
    manifest=VAULT/'manifests'/f'{key}.json'
    if manifest.exists(): records=json.loads(manifest.read_text(encoding='utf-8'))
    else:
        with zipfile.ZipFile(archive) as z:
            with z.open(next(n for n in z.namelist() if n.endswith('.unitypackage'))) as f: records=ingest(f,key)
    archives.append(dict(id=key,source=str(archive),sha256=digest(archive),assets=records))
    dump(CATALOG/'packages.json',[{k:v for k,v in a.items() if k!='assets'}|{'assetCount':len(a['assets'])} for a in archives])
    entries=[]
    for archive in archives:
        byguid={r['guid']:r for r in archive['assets']}
        for rec in archive['assets']:
            if not rec['path'].lower().endswith('.prefab'):continue
            source=VAULT/'sources'/archive['id']/rec['path']
            text=source.read_text(encoding='utf-8-sig',errors='replace') if args.inspect_yaml else ''
            deps=set(re.findall(r'guid:\s*([a-f0-9]{32})',text))
            entries.append(dict(id=archive['id']+'/'+rec['guid'],pack=archive['id'],sourcePath=rec['path'],sourceGuid=rec['guid'],sourceSha256=rec['sha256'],name=pathlib.PurePosixPath(rec['path']).stem,
                sourceFolder=str(pathlib.PurePosixPath(rec['path']).parent),particleSystems=len(re.findall(r'^--- !u!198 ',text,re.M)) if args.inspect_yaml else None,
                meshRenderers=len(re.findall(r'^--- !u!23 ',text,re.M)) if args.inspect_yaml else None,loopFlags=re.findall(r'^[ \t]+looping:[ \t]*(\d+)',text,re.M) if args.inspect_yaml else None,
                directDependencies=[dict(guid=g,path=byguid[g]['path'] if g in byguid else None) for g in sorted(deps)] if args.inspect_yaml else None,
                evidence={'visualReview':'pending','editorValidation':'pending','combatValidation':'pending','mobileValidation':'pending'},
                description=None,runtimeAddress=None,technicalScan='yaml' if args.inspect_yaml else 'manifest'))
    previous={e['id']:e for e in json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'))} if (CATALOG/'effects.json').exists() else {}
    for entry in entries:
        old=previous.get(entry['id'])
        if old and old.get('sourceSha256')==entry['sourceSha256']:
            for key in ('description','evidence','runtimeAddress','runtimePreparation','review','groupId','themes','forms','stages','tags','searchText','observation','previewStrip','groupKnowledge','reviewSearchText','role','roleEvidence','editorRecipe','editorProof','selectionStatus','qualityFlags','captureQualityFlags','captureSelectionStatus','captureSummary','authoringUnknowns','sourceCollection','nameKeywords'):
                if key in old:entry[key]=old[key]
        elif old:entry['previousReview']={k:old.get(k) for k in ('sourceSha256','description','evidence','runtimeAddress')}
    dump(CATALOG/'effects.json',entries)
    print(json.dumps({'packages':len(archives),'prefabs':len(entries),'perPack':dict(collections.Counter(e['pack'] for e in entries))}),flush=True)

if __name__=='__main__':main()
