"""Read-only dependency extraction from user-provided archives for visual trials."""
from pathlib import Path, PurePosixPath
from collections import deque
import gzip, tarfile, json, re, hashlib, argparse

ROOT=Path(__file__).resolve().parents[2]
REPORT=ROOT/'Reports/Design/20261201-unit-roster'
DEST=ROOT/'Assets/LittleGame/Art/ExpansionSources/20261201'
packages=json.loads((REPORT/'downloaded-package-inventory.json').read_text(encoding='utf-8'))['packages']
parser=argparse.ArgumentParser()
parser.add_argument('--package',choices=['elves','orcs','pack 03','pack 10'])
parser.add_argument('--supplement',action='store_true',help='Only additional identity reserves; preserve the original trial manifest')
options=parser.parse_args()
previous=json.loads((REPORT/'trial-source-manifest.json').read_text(encoding='utf-8')) if options.package else None
if options.package:packages=[p for p in packages if options.package in p['archive'].lower()]
if options.supplement:packages=[p for p in packages if any(k in p['archive'].lower() for k in ['orcs','pack 03'])]
choices=[
 ('ElfShield','elves','Assets/Toon_RTS/Elves/prefabs/High_Elves/HighELF_Heavy_Infantry.prefab'),
 ('ElfCavalry','elves','Assets/Toon_RTS/Elves/prefabs/High_Elves/HighELF_Cavalry_Heavy.prefab'),
 ('ElfArcher','elves','Assets/Toon_RTS/Elves/prefabs/Wood_Elves/WoodELF_Archer.prefab'),
 ('OrcShaman','orcs','Assets/Toon_RTS/Orcs/prefabs/ORC_Shaman.prefab'),
 ('FishMerman','pack 10','Assets/Monsters Ultimate Pack 10/Fish Merman/Prefabs/No Root/Fish Merman Blue No Root With Trident.prefab'),
 ('CatBolt','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Cat Bolt Cute Series/Prefabs/Cat Bolt.prefab'),
 ('OctopusFace','pack 10','Assets/Monsters Ultimate Pack 10/Octopus King/Customize Character here/00 Samples/No Root/Sample 01.prefab'),
 ('ElfSilverShield','elves','Assets/Toon_RTS/Elves/prefabs/Dark_Elves/DarkELF_Heavy_Infantry.prefab'),
 ('ElfSpearman','elves','Assets/Toon_RTS/Elves/prefabs/Wood_Elves/WoodELF_Spearman.prefab'),
 ('ElfMountedArcher','elves','Assets/Toon_RTS/Elves/prefabs/Wood_Elves/WoodELF_Cavalry_Archer.prefab'),
 ('ElfHighMage','elves','Assets/Toon_RTS/Elves/prefabs/High_Elves/HighELF_Mage.prefab'),
 ('ElfWoodMage','elves','Assets/Toon_RTS/Elves/prefabs/Wood_Elves/WoodELF_Mage.prefab'),
 ('ElfHighArcher','elves','Assets/Toon_RTS/Elves/prefabs/High_Elves/HighELF_Archer.prefab'),
 ('SharkHumanoid','pack 10','Assets/Monsters Ultimate Pack 10/Shark Humanoid/Prefabs/Shark Humanoid No Root.prefab'),
 ('Turtle','pack 10','Assets/Monsters Ultimate Pack 10/Turtle/Prefabs/Turtle No Root.prefab'),
 ('TitanTurtle','pack 10','Assets/Monsters Ultimate Pack 10/Titan Turtle/Create Character/01 Choose Base Character/No Root Setup/Titan Turtle Sci Green No Root.prefab'),
 ('DogPup','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Dog Pup Cute Series/Prefabs/Dog Pup.prefab'),
 ('DogBark','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Dog Bark Cute Series/Prefabs/Dog Bark.prefab'),
 ('DogBowwow','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Dog Bowwow Cute Series/Prefabs/Dog Bowwow.prefab'),
 ('Burrow','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Burrow Cute Series/Prefabs/Burrow.prefab'),
 ('MoleRat','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Mole Rat Cute Series/Prefabs/Mole Rat.prefab'),
 ('MoleRatKing','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Mole Rat King Cute Series/Prefabs/Mole Rat King.prefab'),
 ('OrcHeavyReserve','orcs','Assets/Toon_RTS/Orcs/prefabs/ORC_Heavy_Infantry.prefab'),
 ('OrcLightReserve','orcs','Assets/Toon_RTS/Orcs/prefabs/ORC_Light_Infantry.prefab'),
 ('SkeletonMageReserve','pack 03','Assets/Monsters Ultimate Pack 03 Cute Series/Skeleton Mage Cute Series/Prefabs/Skeleton Mage.prefab'),
]
reserve_ids={'OrcHeavyReserve','OrcLightReserve','SkeletonMageReserve'}
choices=[c for c in choices if (c[0] in reserve_ids)==options.supplement]
animation_groups={
 'ElfShield':('Infantry','ELF_infantry', ['01_idle','02_walk','07_attack_A']),
 'ElfCavalry':('Cavalry','ELF_cavalry', ['01_idle','02_walk','07_attack_A']),
 'ElfArcher':('Archer','ELF_archer', ['01_idle','02_walk','07_attack']),
 'OrcShaman':('Mage','ORC_mage', ['01_idle','02_walk','07_attack_A']),
 'ElfSilverShield':('Infantry','ELF_infantry', ['01_idle','02_walk','07_attack_A']),
 'ElfSpearman':('Spearman','ELF_spearman', ['01_idle','02_walk','07_attack']),
 'ElfMountedArcher':('Cavalry_Archer','ELF_cavalry_archer', ['01_idle','02_walk','07_attack']),
 'ElfHighMage':('Mage','ELF_mage', ['01_idle','02_walk','07_attack_A']),
 'ElfWoodMage':('Mage','ELF_mage', ['01_idle','02_walk','07_attack_A']),
 'ElfHighArcher':('Archer','ELF_archer', ['01_idle','02_walk','07_attack']),
 'OrcHeavyReserve':('Infantry','ORC_infantry', ['01_idle','02_walk','07_attack_A']),
 'OrcLightReserve':('Infantry','ORC_infantry', ['01_idle','02_walk','07_attack_A']),
}
def archive_rows(p):
    with gzip.open(p,'rb') as f,tarfile.open(fileobj=f,mode='r|') as t:
        for m in t:
            if m.isfile():yield m.name,t.extractfile(m).read()
nodes={};samples=[]
for pack in packages:
    pkgid=next(k for k in ['elves','orcs','pack 03','pack 10'] if k in pack['archive'].lower())
    local={}
    for name,raw in archive_rows(pack['archive']):
        guid,_,leaf=name.rpartition('/')
        if not re.fullmatch('[a-fA-F0-9]{32}',guid):continue
        n=local.setdefault(guid,{'guid':guid,'pkg':pkgid,'refs':set(),'meta':b'','path':None})
        if leaf=='pathname':
            path=raw.decode('utf-8-sig').splitlines()[0].strip('\x00').strip()
            rel=PurePosixPath(path)
            if rel.is_absolute() or '..' in rel.parts or not path.startswith('Assets/'):raise ValueError(path)
            n['path']=path
        elif leaf=='asset.meta':
            n['meta']=raw
            n['refs'].update(re.findall(rb'guid:\s*([a-fA-F0-9]{32})',raw))
        elif leaf=='asset' and raw.startswith(b'%YAML'):
            n['refs'].update(re.findall(rb'guid:\s*([a-fA-F0-9]{32})',raw))
    for guid,n in local.items():nodes[(pkgid,guid)]=n
    for role,pkg,path in choices:
        if pkg!=pkgid:continue
        key=next((key for key,n in nodes.items() if n['pkg']==pkgid and n['path']==path),None)
        if key is None:raise ValueError('missing '+path)
        sample={'id':role,'key':key,'sourceArchive':pack['archive'],'sourcePrefab':path}
        if role in animation_groups:
            group,prefix,suffixes=animation_groups[role]
            base='Assets/Toon_RTS/'+('Elves' if pkgid=='elves' else 'Orcs')+'/animation/'+group+'/'
            sample['animationKeys']=[next(k for k,n in nodes.items() if n['pkg']==pkgid and n['path']==base+prefix+'_'+suffix+'.FBX') for suffix in suffixes]
        samples.append(sample)
selected=set();pending=deque(tuple(s['key']) for s in samples);unknown=set()
for sample in samples:pending.extend(sample.get('animationKeys',[]))
while pending:
    key=pending.popleft()
    if key in selected:continue
    n=nodes[key];selected.add(key)
    for ref in n['refs']:
        guid=ref.decode().lower();dep=(n['pkg'],guid)
        if dep not in nodes:
            matches=[k for k in nodes if k[1]==guid]
            if len(matches)==1:dep=matches[0]
            else:
                if not guid.startswith('0000000000000000'):unknown.add(guid)
                continue
        if dep not in selected:pending.append(dep)
if unknown:raise ValueError('Unresolved GUIDs: '+str(sorted(unknown)))
guidmap={key:hashlib.sha256(('little-game-expansion-trial-v1:'+':'.join(key)).encode()).hexdigest()[:32] for key in selected}
destpaths={key:DEST/key[0].replace(' ','')/nodes[key]['path'][7:] for key in selected if nodes[key]['path']}
def rewrite(raw,key,is_meta=False):
    if raw.endswith(b'\n00'):raw=raw[:-3]
    def repl(m):
        dep=(key[0],m[1].decode().lower())
        if dep not in guidmap:
            matches=[k for k in guidmap if k[1]==dep[1]]
            if len(matches)==1:dep=matches[0]
        return b'guid: '+guidmap.get(dep,m[1].decode()).encode()
    raw=re.sub(rb'guid:\s*([a-fA-F0-9]{32})',repl,raw)
    if is_meta and nodes[key]['path'].lower().endswith(('.png','.tga','.psd')):
        raw=re.sub(rb'maxTextureSize: \d+',b'maxTextureSize: 1024',raw)
    return raw
files=[]
for pack in packages:
    pkgid=next(k for k in ['elves','orcs','pack 03','pack 10'] if k in pack['archive'].lower())
    for name,raw in archive_rows(pack['archive']):
        guid,_,leaf=name.rpartition('/');key=(pkgid,guid)
        if key not in destpaths or leaf not in ('asset','asset.meta'):continue
        dst=destpaths[key]
        # Folder meta entries need directory creation, not an empty asset file.
        folder=b'folderAsset: yes' in nodes[key]['meta']
        if folder:
            dst.mkdir(parents=True,exist_ok=True)
            if leaf=='asset':continue
        else:dst.parent.mkdir(parents=True,exist_ok=True)
        if leaf=='asset.meta':dst=Path(str(dst)+'.meta')
        sourcehash=hashlib.sha256(raw).hexdigest()
        if leaf=='asset.meta' or raw.startswith(b'%YAML'):raw=rewrite(raw,key,leaf=='asset.meta')
        if dst.exists() and dst.read_bytes()!=raw:
            # Unity upgrades importer metadata. Preserve its settings if identity is unchanged.
            if leaf=='asset.meta' and re.search(rb'guid:\s*'+guidmap[key].encode(),dst.read_bytes()):raw=dst.read_bytes()
            else:raise ValueError('refusing differing overwrite '+str(dst))
        if not dst.exists():dst.write_bytes(raw)
        files.append({'sourceArchive':pack['archive'],'sourcePath':nodes[key]['path'],'destination':str(dst.relative_to(ROOT)).replace('\\','/'),'sourceSha256':sourcehash,'destinationSha256':hashlib.sha256(raw).hexdigest()})
for s in samples:
    s['prefab']=str(destpaths[tuple(s.pop('key'))].relative_to(ROOT)).replace('\\','/')
    if 'animationKeys' in s:
        s['animationFiles']=[str(destpaths[tuple(k)].relative_to(ROOT)).replace('\\','/') for k in s.pop('animationKeys')]
if previous:
    oldPrefix=str((DEST/options.package.replace(' ','')).relative_to(ROOT)).replace('\\','/')+'/'
    samples=[s for s in previous['samples'] if not s['prefab'].startswith(oldPrefix)]+samples
    files=[f for f in previous['files'] if not f['destination'].startswith(oldPrefix)]+files
manifest={'date':'2026-12-01','scope':'visual trials only; no recruitment/rules changes','samples':samples,'assetCount':len({f['destination'].removesuffix('.meta') for f in files}),'files':files,'unresolvedGuids':sorted(unknown)}
(REPORT/('supplement-package-manifest.json' if options.supplement else 'trial-source-manifest.json')).write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'samples':[s['id'] for s in samples],'dependencyAssets':manifest['assetCount'],'files':len(files)},ensure_ascii=False))
