"""Conservative capture diagnostics; no combat/mobile acceptance inferred."""
import collections,json
from build_library import CATALOG,VAULT,dump

def main():
    rows=json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'))
    blank_names={'LightningElemental_LightningShot','BubblyMissiles','DiscoProjectile_Impact','EmperorsMissiles'}
    shape_names={'DiscoProjectile_Projectile','CS_Impact_Disco'}
    stats=collections.Counter()
    for e in rows:
        o=e.get('observation',{});samples=o.get('samples',[])
        if 'activeColorSpace' not in o and o:
            o['activeColorSpace']='Gamma';o['colorSpaceEvidence']='historical lab ProjectSettings m_ActiveColorSpace=0; not a per-frame capture assertion'
        flags=[];status=None
        if not o.get('strip'):
            status='preview-blocked';flags.append('观察未加载成功或无图像输出；不可按名称选用。')
        if o.get('missingScripts',0):
            status=status or 'needs-adaptation';flags.append(f"隔离观察省略了 {o['missingScripts']} 个源脚本组件；完整呈现行为未验证。")
        unsupported=[m.get('shader') for m in o.get('materials',[]) if not m.get('supported',True)]
        if unsupported:
            status=status or 'needs-adaptation';flags.append('采样材质存在不支持的Shader，需逐材质适配。')
        if len(samples)==6 and max((s.get('visiblePixels',0) for s in samples),default=0)<12:
            status=status or 'needs-adaptation';flags.append('六个采样点均缺少清晰可见像素；可能受延迟/朝向/依赖影响，不能推定源效果损坏。')
        if e['pack']=='super-magic-1.8' and e['name'] in blank_names:
            status=status or 'needs-adaptation';flags.append('代表图实看未见清晰主体，先排查触发和呈现依赖。')
        if e['pack']=='super-magic-1.8' and e['name'] in shape_names:
            status=status or 'needs-adaptation';flags.append('代表图含矩形/图标或强品红面，需核对作者预期、贴图和材质，尚未验收。')
        manual=[f for f in e.get('qualityFlags',[]) if f not in e.get('captureQualityFlags',[])]
        if e.get('selectionStatus')==e.get('captureSelectionStatus'):e.pop('selectionStatus',None)
        if not manual and not status and e.get('selectionStatus')=='needs-adaptation':e.pop('selectionStatus',None)
        e['captureQualityFlags']=flags
        e['captureSelectionStatus']=status
        e['qualityFlags']=list(dict.fromkeys(manual+flags))
        if status and e.get('selectionStatus')!='preview-blocked':e['selectionStatus']=status
        if e['name'].lower().startswith(('lootbeam','lootbeams')):
            e['role']='reference';e['roleEvidence']='source naming and inspected loot-marker family; excluded from default battle selection'
        e['captureSummary']={'colorSpace':o.get('activeColorSpace'),'sampleCount':len(samples),'sampleTimes':[s['time'] for s in samples],
            'scope':'fixed-time isolated observation; single overview cannot establish start, peak or end',
            'missingScripts':o.get('missingScripts'),'supportedShadersOnly':not unsupported if o else None}
        e.setdefault('authoringUnknowns',{'sourceForwardAxis':None,'pivotToGround':None,'gameScale':None,'firstVisibleTime':None,'naturalPeakTime':None,'stopToClearTime':None,
            'deterministicShaderSampling':None,'poolReuse':None,'note':'粒子组件时长/局部世界空间见observation.particleTiming；它们不是整套效果自然寿命或实战验收。'})
        stats[e.get('selectionStatus','candidate')]+=1
    dump(CATALOG/'effects.json',rows)
    report={'total':len(rows),'statusCounts':dict(stats),'colorSpaces':dict(collections.Counter(e['observation'].get('activeColorSpace') for e in rows)),
        'missingScriptEntries':sum(e['observation'].get('missingScripts',0)>0 for e in rows),'sixSampleEntries':sum(e['captureSummary']['sampleCount']==6 for e in rows),
        'reviewedEntries':sum(e['evidence']['visualReview']=='reviewed' for e in rows),'referenceEntries':sum(e.get('role')=='reference' for e in rows)}
    dump(CATALOG/'capture-audit.json',report);print(json.dumps(report,ensure_ascii=False))

if __name__=='__main__':main()
