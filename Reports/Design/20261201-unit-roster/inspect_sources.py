"""Read-only source inventory for the unit roster discussion."""
from pathlib import Path
import json, hashlib, csv

ROOT = Path('E:/Project/little-game')
OUT = ROOT / 'Reports/Design/20261201-unit-roster'
PE = Path('E:/Project/PELibDemo/Assets/Art/3D/Monsters Ultimate Pack 02 Cute Series')
AC = Path('E:/Project/AutoClash_20210125/AutoClash1/Assets/Assets')
chains = {
    'shell': ['Shell', 'Spike', 'Hermit King'],
    'dummy': ['Practice Dummy', 'Target Dummy', 'Training Dummy'],
    'snake': ['Snakelet', 'Snake', 'Snake Naga'],
    'wolf': ['Wolf Pup', 'Wolf', 'Werewolf'],
    'flower': ['Sun Blossom', 'Sunflower Fairy', 'Sunflora Pixie'],
    'plant': ['Bud', 'Bloom', 'Blossom'],
    'dragon': ['Dragon Spark', 'Dragon Fire', 'Dragon Inferno'],
    'bomb': ['Bomb', 'Snow Bomb', 'Poison Bomb'],
}
result = {'date':'2026-12-01', 'scope':'static source inventory; no new Unity imports or runtime validation', 'chains':{}, 'otherGroups':[]}
for key,names in chains.items():
    entries=[]
    for name in names:
        prefab=next(p for p in PE.rglob(name+'.prefab') if p.parent.name=='Prefabs')
        folder=prefab.parent.parent
        clips=sorted(p.stem for p in folder.rglob('*') if p.suffix.lower() in ('.fbx','.anim') and '@' in p.stem)
        entries.append({'name':name, 'prefab':str(prefab), 'sha256':hashlib.sha256(prefab.read_bytes()).hexdigest(), 'fbxAnimationNames':clips, 'fileCountFBX':len(list(folder.rglob('*.FBX')))})
    result['chains'][key]=entries
for folder in sorted((AC/'Characters').iterdir()):
    if folder.is_dir() and (folder.name.startswith(('00','01','052','064','066'))):
        result['otherGroups'].append({'folder':str(folder),'prefabs':[str(p) for p in folder.rglob('*.prefab')], 'animationsAndModels':[p.name for p in folder.rglob('*') if p.suffix.lower() in ('.fbx','.anim')]})
result['zeldaModels']=[str(p) for p in (AC/'Zelda/Model').glob('*.FBX')]
result['tinyHeroPrefabs']=[str(p) for p in Path('E:/Project/PELibDemo/Assets/Art/3D/RPGTinyHeroWavePBR/Prefab/ModularCharacters').glob('*.prefab')]
result['additionalGroups']=[]
for name in ['RPG Monster Wave Polyart','RPGMonsterWave02Polyart','Ghost Cute Series','Spook Cute Series','Spider King Cute Series']:
    folder=AC/name
    result['additionalGroups'].append({'folder':str(folder),'prefabs':[str(p) for p in folder.rglob('*.prefab')], 'animationAndModelFiles':[str(p) for p in folder.rglob('*') if p.suffix.lower() in ('.fbx','.anim')]})
result['currentUnits']=list(csv.DictReader((ROOT/'Assets/LittleGame/Resources/BattleTables/units.csv').open(encoding='utf-8-sig')))
(OUT/'source-inventory.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
rows=[]
for family,entries in result['chains'].items():
    for star,e in enumerate(entries,1):
        rows.append({'family':family,'suggestedStar':star,'sourceModel':e['name'],'sourcePrefab':e['prefab'],'animationFiles':len(e['fbxAnimationNames']),'status':'local source checked; Unity integration pending'})
with (OUT/'evolution-inventory.csv').open('w',encoding='utf-8-sig',newline='') as f:
    w=csv.DictWriter(f,fieldnames=rows[0]);w.writeheader();w.writerows(rows)
print(json.dumps({'families':len(chains),'forms':len(rows),'tinyHeroPrefabs':len(result['tinyHeroPrefabs']),'zeldaModels':len(result['zeldaModels']),'otherGroups':[(Path(g['folder']).name,len(g['prefabs'])) for g in result['otherGroups']]},ensure_ascii=False))
for family,entries in result['chains'].items():
    print(family,[(e['name'],len(e['fbxAnimationNames'])) for e in entries])
