"""Repair only unambiguous GUID-only conflict blocks in generated observation copies."""
import hashlib,json,pathlib,re,subprocess
from build_library import ROOT,VAULT,CATALOG,dump

def main():
    pack='super-magic-1.8';source=VAULT/'sources'/pack
    lab=VAULT/'unity-preview/Assets/Library'/pack
    records=json.loads((VAULT/'manifests'/f'{pack}.json').read_text(encoding='utf-8'))
    index={r['guid']:r for r in records};paths={r['path']:r for r in records}
    found=subprocess.run(['rg','-l','^<<<<<<<',str(source/'Assets'),'-g','*.meta'],capture_output=True,encoding='utf-8',check=False)
    if found.returncode not in (0,1):raise RuntimeError(found.stderr)
    print('Conflict meta candidates:',len(found.stdout.splitlines()),flush=True)
    aliases={};repairs=[];blocked=[]
    for line in found.stdout.splitlines():
        path=pathlib.Path(line);rel=path.relative_to(source).as_posix();rec=paths.get(rel[:-5])
        if not rec:blocked.append({'path':rel,'reason':'no canonical package entry'});continue
        text=path.read_text(encoding='utf-8-sig')
        blocks=re.findall(r'^<{7,}[^\n]*\n(.*?)^>{7,}[^\n]*(?:\n|$)',text,re.M|re.S)
        if not blocks or any(re.sub(r'^(?:guid: [a-f0-9]{32}|={7,})\s*$', '',b,flags=re.M).strip() for b in blocks):
            blocked.append({'path':rel,'reason':'conflict affects more than GUID identity'});continue
        guids=re.findall(r'^guid:\s*([a-f0-9]{32})',text,re.M);canonical=rec['guid']
        if canonical not in guids:blocked.append({'path':rel,'reason':'canonical tar GUID not among branches'});continue
        for guid in guids:
            if guid!=canonical:
                if guid in index and index[guid]['path']!=rec['path']:blocked.append({'path':rel,'alias':guid,'reason':'alias is another package asset'});continue
                if guid in aliases and aliases[guid]!=canonical:raise RuntimeError('Ambiguous GUID alias')
                aliases[guid]=canonical
        clean=re.sub(r'^(?:<{7,}[^\n]*|={7,}|>{7,}[^\n]*|guid:\s*[a-f0-9]{32})\n?', '',text,flags=re.M)
        clean=clean.replace('fileFormatVersion: 2\n','fileFormatVersion: 2\nguid: '+hashlib.md5(('little-game-effects:'+pack+':'+canonical).encode()).hexdigest()+'\n',1)
        target=lab/rel[7:];target.write_text(clean,encoding='utf-8')
        repairs.append({'sourcePath':rel,'sourceGuid':canonical,'branches':guids,'target':str(target),'operation':'canonical tar identity; preserve importer settings; original untouched'})
    touched=[]
    dump(CATALOG/'observation-meta-repairs.json',{'pack':pack,'repairs':repairs,'aliases':aliases,'referenceFilesUpdated':touched,'blocked':blocked,'state':'repairing references','scope':'observation copies only; no source or game runtime changes'})
    print('Canonical metadata repaired:',len(repairs),'alternate GUIDs retained for diagnosis:',len(aliases),flush=True)
    # A merge branch can name a completely different asset (e.g. a dialogue balloon).
    # Never redirect its references to this asset merely because the GUID is unowned.
    dump(CATALOG/'observation-meta-repairs.json',{'pack':pack,'repairs':repairs,'alternateGuidsNotRemapped':aliases,'referenceFilesUpdated':touched,'blocked':blocked,'state':'canonical metadata repaired; alternate branch identity not assumed equivalent','scope':'observation copies only; no source or game runtime changes'})
    print(json.dumps({'repairedMetaFiles':len(repairs),'aliases':len(aliases),'referenceFilesUpdated':len(touched),'blocked':blocked},ensure_ascii=False),flush=True)
if __name__=='__main__':main()
