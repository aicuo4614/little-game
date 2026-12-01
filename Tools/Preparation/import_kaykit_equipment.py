"""只读提取已有授权KayKit免费包中的原配武器，不改角色与动画导入设置。"""
from pathlib import Path
import zipfile,json,hashlib
ROOT=Path(__file__).resolve().parents[2]
archive=Path('E:/Art/material-vault/libraries/kaykit/downloads/adventurers-free-2.0.zip')
dest=ROOT/'Assets/LittleGame/Art/UnitSources/KayKit/Equipment'
names={'sword_1handed.fbx','shield_badge_color.fbx','bow_withString.fbx','staff.fbx','dagger.fbx'}
records=[]
with zipfile.ZipFile(archive) as z:
 for name in sorted(names):
  entry=next(x for x in z.namelist() if '/Assets/fbx(unity)/' in x and x.endswith('/'+name))
  raw=z.read(entry);target=dest/name;target.parent.mkdir(parents=True,exist_ok=True)
  if target.exists() and target.read_bytes()!=raw:raise RuntimeError('Refuse differing overwrite: '+str(target))
  if not target.exists():target.write_bytes(raw)
  records.append({'sourceArchive':str(archive),'entry':entry,'destination':target.relative_to(ROOT).as_posix(),'sha256':hashlib.sha256(raw).hexdigest()})
p=ROOT/'Reports/Design/20261201-unit-equipment';p.mkdir(parents=True,exist_ok=True)
(p/'source-manifest.json').write_text(json.dumps({'archiveSha256':hashlib.sha256(archive.read_bytes()).hexdigest(),'assets':records},ensure_ascii=False,indent=2),encoding='utf-8')
print('Extracted original equipment meshes: '+str(len(records)))
