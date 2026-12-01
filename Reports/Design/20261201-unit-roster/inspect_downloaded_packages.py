"""Inspect Unity archives without importing or modifying the sources."""
from pathlib import Path, PurePosixPath
from collections import Counter
import tarfile, json, hashlib, re, gzip

SOURCE=Path('E:/Art/plugins')
OUT=Path('E:/Project/little-game/Reports/Design/20261201-unit-roster')
reports=[]
for package in sorted(SOURCE.rglob('*.unitypackage')):
    paths={}; contents={}; metas={}; path_suffixes=Counter()
    with gzip.open(package,'rb') as decompressed, tarfile.open(fileobj=decompressed,mode='r|') as archive:
        for member in archive:
            if not member.isfile():continue
            folder,_,leaf=member.name.rpartition('/')
            if leaf=='pathname':
                rawpath=archive.extractfile(member).read().decode('utf-8-sig').strip('\x00')
                lines=rawpath.splitlines()
                paths[folder]=lines[0].strip()
                if len(lines)>1:path_suffixes['\n'.join(lines[1:])]+=1
            elif leaf in ('asset','asset.meta') and member.size<1500000:
                raw=archive.extractfile(member).read()
                if leaf=='asset' and raw.startswith(b'%YAML'):contents[folder]=raw.decode('utf-8-sig',errors='replace')
                elif leaf=='asset.meta':metas[folder]=raw.decode('utf-8-sig',errors='replace')
    entries=list(paths.values())
    materials=[];rigs=[]
    for guid,path in paths.items():
        if path.lower().endswith('.mat'):
            s=contents.get(guid,'')
            shader=re.search(r'm_Shader: (.+)',s)
            props=re.findall(r'^\s+- (_\w+):',s,re.M)
            settings={key:float(value) for key,value in re.findall(r'^\s+- (_Mode|_Cutoff|_Metallic|_Glossiness): ([0-9.eE+-]+)',s,re.M)}
            texture_refs={name:ref for name,ref in re.findall(r'^\s+- (_\w+):\s*\n\s+m_Texture: (.+)',s,re.M)}
            materials.append({'path':path,'shader':shader.group(1) if shader else None,'properties':sorted(set(props)),'settings':settings,'textureReferences':texture_refs})
        if path.lower().endswith('.fbx'):
            s=metas.get(guid,'')
            t=re.search(r'^\s+animationType: (\d+)',s,re.M)
            rigs.append({'path':path,'animationType':int(t.group(1)) if t else None})
    report={'archive':str(package),'bytes':package.stat().st_size,'sha256':hashlib.file_digest(package.open('rb'),'sha256').hexdigest(),'pathnameTrailingLines':dict(path_suffixes),'assetCount':len(entries),'extensions':dict(Counter(PurePosixPath(p).suffix.lower() for p in entries)),'topFolders':dict(Counter('/'.join(p.split('/')[:3]) for p in entries)),'paths':entries,'materials':materials,'rigs':rigs,'scripts':[p for p in entries if p.endswith('.cs')],'shaderAssets':[p for p in entries if p.endswith(('.shader','.shadergraph','.hlsl'))]}
    reports.append(report)
    print(json.dumps({'archive':package.name,'assets':len(entries),'extensions':report['extensions'],'rigTypes':dict(Counter(r['animationType'] for r in rigs)),'materialProperties':dict(Counter(prop for m in materials for prop in m['properties']))},ensure_ascii=False),flush=True)
(OUT/'downloaded-package-inventory.json').write_text(json.dumps({'date':'2026-12-01','source':str(SOURCE),'scope':'archive inspection only; no Unity import','packages':reports},ensure_ascii=False,indent=2),encoding='utf-8')
