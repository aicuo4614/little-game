"""只读提取原28席的外部候选；隔离GUID与业务脚本，不修改运行角色。"""
from pathlib import Path
import hashlib, json, re, argparse
from collections import deque

ROOT = Path(__file__).resolve().parents[2]
REPORT = ROOT / 'Reports/Design/20261201-unit-roster'
DEST = ROOT / 'Assets/LittleGame/Art/LocalRosterSources/20261201'
SOURCES = {'autoclash': Path('E:/Project/AutoClash_20210125/AutoClash1/Assets'),
           'pelib': Path('E:/Project/PELibDemo/Assets')}
ALLOWED = {'.fbx', '.anim', '.mat', '.prefab', '.controller', '.overridecontroller',
           '.png', '.tga', '.psd', '.jpg', '.jpeg', '.tif', '.tiff', '.asset'}
GUID = re.compile(rb'guid:\s*([a-fA-F0-9]{32})')
roster = json.loads((REPORT/'expanded-roster.json').read_text(encoding='utf-8-sig'))
rows = [r for r in roster['candidates'] if r['availability']=='local_source']
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--supplement',action='store_true')
options=parser.parse_args()
if options.supplement:
    rows=json.loads((REPORT/'roster-supplement-input.json').read_text(encoding='utf-8-sig'))['localSamples']
    DEST=ROOT/'Assets/LittleGame/Art/RosterSupplementSources/20261201'
index = {}; reverse = {}
for key, base in SOURCES.items():
    for meta in base.rglob('*.meta'):
        src = Path(str(meta)[:-5])
        if src.suffix.lower() not in ALLOWED or not src.is_file(): continue
        match = GUID.search(meta.read_bytes())
        if match:
            index[(key, match[1].decode().lower())] = src
            reverse[src] = (key, match[1].decode().lower())

def clean(src, raw):
    if src.suffix.lower()=='.prefab' and raw.startswith(b'%YAML'):
        removed = []
        def drop(match):
            removed.append(match[1]); return b''
        raw = re.sub(rb'--- !u!114 &(-?\d+)[^\n]*\n.*?(?=--- !u!|\Z)', drop, raw, flags=re.S)
        for fileid in removed:
            raw = re.sub(rb'  - component: \{fileID: '+fileid+rb'\}\r?\n', b'', raw)
        raw = re.sub(rb'm_TagString: [^\r\n]*', b'm_TagString: Untagged', raw)
        raw = re.sub(rb'm_Layer: \d+', b'm_Layer: 0', raw)
    if src.suffix.lower()=='.mat':
        raw = re.sub(rb'm_Shader: \{[^\r\n]+\}', b'm_Shader: {fileID: 46, guid: 0000000000000000f000000000000000, type: 0}', raw)
    return raw

selected = set(); queue = deque(); samples = []
if not options.supplement:queue.append(reverse[SOURCES['autoclash']/'Assets/Zelda/Mapping/PolyArtTex.TGA'])
for row in rows:
    src = Path(row['source'])
    if src.is_relative_to(ROOT):
        samples.append({'id':row['id'], 'source':str(src), 'prefab':src.relative_to(ROOT).as_posix(), 'existing':True})
        continue
    key = reverse[src]
    # 从角色所属目录带入动作与材质；Zelda各人物共用动作与贴图。
    family = src.parent.parent if src.parent.name.lower() in ('prefabs','model') else src.parent
    if row['id']=='U05':
        extras = []  # 装配依赖由GUID闭包决定，避免整库搬入ModelNew。
    else:
        extras = [p for p in family.rglob('*') if p.is_file() and p.suffix.lower() in ('.fbx','.anim','.mat')]
    queue.append(key)
    queue.extend(reverse[p] for p in extras if p in reverse)
    samples.append({'id':row['id'], 'source':str(src), 'key':key, 'existing':False,
                    'animationSourceFiles':[str(p) for p in extras if p.suffix.lower() in ('.fbx','.anim')]})
unresolved = set()
while queue:
    key = queue.popleft()
    if key in selected: continue
    selected.add(key); src = index[key]
    raw = src.read_bytes()
    text = clean(src, raw) if raw.startswith(b'%YAML') else b''
    meta = Path(str(src)+'.meta').read_bytes()
    for guid in GUID.findall(text+meta):
        guid = guid.decode().lower()
        if guid.startswith('0000000000000000'): continue
        dep = (key[0],guid)
        if dep in index: queue.append(dep)
        else: unresolved.add(dep)

namespace='little-game-roster-supplement-v1:' if options.supplement else 'little-game-local-roster-v1:'
mapped = {k:hashlib.sha256((namespace+':'.join(k)).encode()).hexdigest()[:32] for k in selected}
def target(key):
    return DEST / key[0] / index[key].relative_to(SOURCES[key[0]])
def remap(raw, pkg):
    return GUID.sub(lambda m: b'guid: '+mapped.get((pkg,m[1].decode().lower()),m[1].decode()).encode(),raw)
records=[]
for key in sorted(selected):
    src=index[key]; dst=target(key); dst.parent.mkdir(parents=True,exist_ok=True)
    original=src.read_bytes(); raw=clean(src,original)
    if raw.startswith(b'%YAML'): raw=remap(raw,key[0])
    meta=remap(Path(str(src)+'.meta').read_bytes(),key[0])
    if not dst.exists() or dst.read_bytes()!=raw: dst.write_bytes(raw)
    meta_path=Path(str(dst)+'.meta')
    if not meta_path.exists() or meta_path.read_bytes()!=meta: meta_path.write_bytes(meta)
    records.append({'source':str(src),'destination':dst.relative_to(ROOT).as_posix(),
                    'sha256':hashlib.sha256(original).hexdigest(),'destinationSha256':hashlib.sha256(raw).hexdigest()})
for sample in samples:
    if sample['existing']: continue
    key=tuple(sample.pop('key')); sample['prefab']=target(key).relative_to(ROOT).as_posix()
    sample['animationFiles']=[target(reverse[Path(p)]).relative_to(ROOT).as_posix()
                              for p in sample.pop('animationSourceFiles') if reverse.get(Path(p)) in selected]
    sample['materialFiles']=[target(k).relative_to(ROOT).as_posix() for k in selected
                             if k[0]==key[0] and index[k].suffix.lower()=='.mat'
                             and index[k].is_relative_to(Path(sample['source']).parent.parent)]
result={'scope':'isolated local roster review; original rigs; no runtime definitions',
        'samples':samples,'assets':records,'unresolvedGuids':sorted(unresolved),
        'assetCount':len(records),'bytes':sum((ROOT/r['destination']).stat().st_size for r in records)}
(REPORT/('supplement-local-manifest.json' if options.supplement else 'local-source-manifest.json')).write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:result[k] for k in ('assetCount','bytes','unresolvedGuids')},ensure_ascii=False))
