"""Same-state Unity comparison of authorized sprites and generated nine-slice HUD pieces."""
import sys,time,json,shutil
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent));import verify_combat as c
OUT=c.ROOT/'Reports/Design/20261201-hud-polish';OUT.mkdir(parents=True,exist_ok=True)
checks=[];captures={}
def view():return c.call('get_view')
def button(id):return next(b for b in view()['buttons'] if b['id']==id)
def click(id):
 b=button(id);c.pointer('begin',b);c.pointer('end',b);time.sleep(.16)
def capture(name):
 r=c.call('capture_view');p=Path(r['path'])
 for _ in range(100):
  try:shutil.copy2(p,OUT/(name+'.png'));break
  except (FileNotFoundError,PermissionError):time.sleep(.1)
 else:raise AssertionError('capture not ready')
 v=view();captures[name]=v;return v
def state_key():
 s=c.state();return {k:s[k] for k in ('economy','phase','seed','wave','units','rewards','damageStatistics')}
def check(ok,label):
 assert ok,label
 checks.append(label)
def run():
 project=c.mobile.connect_editor()
 if not project['isPlaying']:
  c.mobile.mcp.tool('unity_enter_play_mode');time.sleep(1)
 deadline=time.monotonic()+30
 while True:
  try:c.state();break
  except RuntimeError:
   assert time.monotonic()<deadline,'Battle host did not start'
   time.sleep(.2)
 c.action('restart',seed=173);time.sleep(1)
 click('shop_buy_0');time.sleep(.4);click('start_wave')
 c.wait(lambda s:s['wave']==2 and s['phase']=='Preparation',70);time.sleep(1)
 offers=c.state()['economy']['offers'];ranger=next(o for o in offers if o['heroId']=='Ranger');undead=next(o for o in offers if o['heroId']=='Skeleton_Rogue')
 click('shop_buy_'+str(ranger['slot']));click('shop_buy_'+str(undead['slot']));click('shop_hide');time.sleep(.4)
 ranger=next(u for u in c.state()['units'] if u['heroId']=='Ranger');p=button('unit_'+str(ranger['id']));c.pointer('begin',p);c.pointer('end',p);time.sleep(.06);c.pointer('begin',p);c.pointer('end',p);time.sleep(.4)
 c.action('refresh_recruitment');c.wait(lambda s:not s['economy']['revealing']);time.sleep(.4)
 c.pointer('begin',{'x':.55,'y':.65});c.pointer('end',{'x':.55,'y':.65});time.sleep(.4)
 baseline=state_key();check(c.state()['deployedCount']==2 and len(c.state()['units'])==3,'Normal recruitment yields two deployed different humans and one reserve')
 for mode in ('AssetKit','Generated'):
  c.call('set_hud_artwork',mode=mode);time.sleep(.6)
  v=capture(mode+'-closed');check(v['artwork']['mode']==mode and not v['artwork']['footerBackdrop'],'Style applied and obsolete footer removed '+mode)
  check(v['skin']['missingSprites']==0,'All loaded sprites present '+mode)
  check(state_key()==baseline,'Switch leaves battle state and economy unchanged '+mode)
  b=button('synergy_0');c.pointer('begin',b);time.sleep(.5);v=capture(mode+'-synergy');check(v['floatingTip']['active'],'Long-press tooltip '+mode);c.pointer('cancel',b)
  click('recruit_open');time.sleep(.5);v=capture(mode+'-open')
  check(v['recruitment']['open'] and abs(v['recruitment']['surfaceAlpha']-.42)<.01,'Transparent recruitment '+mode)
  check(v['recruitment']['modal']['minY']>v['artwork']['reserve']['minY']+v['artwork']['reserve']['height'],'Recruitment does not overlap reserve '+mode)
  click('recruit_open');time.sleep(.4);check(state_key()==baseline,'Opening/closing does not refresh, charge or mutate roster '+mode)
  # Shared drag cancel and recall/deploy using actual new reserve drop-zone.
  u=next(u for u in c.state()['units'] if u['heroId']=='Ranger');p=next(x for x in view()['troops'] if x['id']==u['id'])
  c.pointer('begin',p);c.pointer('move',view()['reserveDropArea']);c.pointer('cancel',p);time.sleep(.3)
  check(state_key()==baseline,'Drag cancellation keeps formation '+mode)
  # Actual full recall and double-tap deployment; restore exact recorded slot afterward.
  home=(u['homeX'],u['homeZ']);c.pointer('begin',p);c.pointer('move',view()['reserveDropArea']);c.pointer('end',view()['reserveDropArea']);time.sleep(.3)
  check(next(t for t in c.state()['units'] if t['id']==u['id'])['lane']<0,'New reserve area accepts shared drag recall '+mode)
  p=button('unit_'+str(u['id']));c.pointer('begin',p);c.pointer('end',p);time.sleep(.06);c.pointer('begin',p);c.pointer('end',p);time.sleep(.3)
  check(next(t for t in c.state()['units'] if t['id']==u['id'])['lane']>=0,'Double-tap reserve deploy '+mode)
  c.action('deploy',unitId=u['id'],x=home[0],z=home[1]);c.pointer('begin',{'x':.55,'y':.65});c.pointer('end',{'x':.55,'y':.65});time.sleep(.35);baseline=state_key()
 # Texture/frame scaling and circle geometry under real editor resolution changes.
 for mode in ('AssetKit','Generated'):
  c.call('set_hud_artwork',mode=mode);time.sleep(.3)
  for size,expected in [('Portrait',(540,960)),('HighResolution',(1080,1920)),('Tall',(540,1200))]:
   before=state_key();c.call('set_hud_preview',size=size);time.sleep(1)
   v=capture(mode+'-'+size)
   check((v['width'],v['height'])==expected,'Actual preview resolution '+mode+' '+size)
   b=next(b for b in v['buttons'] if b['id']=='recruit_open')
   check(abs(b['width']*v['width']-b['height']*v['height'])<1,'Recruit remains circular '+mode+' '+size)
   check(v['recruitment']['startButton']['titleVisibleCharacters']>=4,'Start title rendered '+mode+' '+size)
   p=next(t for t in v['artwork']['textDiagnostics'] if t['text'].startswith('军团人口'))
   check(p['visibleCharacters']>=len(p['text']),'Population title rendered '+mode+' '+size)
   check(v['artwork']['activeColorSpace']=='Linear','Expected project color space '+mode+' '+size)
   check(abs(v['panels']['layout']['damageTop']-v['panels']['layout']['synergyTop'])<.001,'Secondary HUD rows share top edge '+mode+' '+size)
   check(v['artwork']['sliceLayout']=='alpha_trimmed_fixed_bevel' and {'GenBronze','GenFrame','GenSlot','BattleBanner'}<={sprite['name'] for sprite in v['artwork']['fittedSprites']},'Visible-trim sprites available '+mode+' '+size)
   for b in v['buttons']:
    check(b['x']-b['width']/2>=-.002 and b['x']+b['width']/2<=1.002 and b['y']-b['height']/2>=-.002 and b['y']+b['height']/2<=1.002,'Target bounds '+mode+' '+size+' '+b['id'])
   check(state_key()==before,'Preview size does not change state '+mode+' '+size)
   click('recruit_open');time.sleep(.5);v=capture(mode+'-'+size+'-open');check(v['recruitment']['open'],'Recruit pointer at preview size '+mode+' '+size)
   labels=v['artwork']['textDiagnostics']
   for title in ('英雄招募','骷髅盗贼','游侠','骷髅法师','收起 · 去布阵'):
    label=next(t for t in labels if t['text']==title)
    check(label['visibleCharacters']>=len(title),'Fully rendered shop label '+mode+' '+size+' '+title)
   click('recruit_open');time.sleep(.4)
 c.call('set_hud_preview',size='Portrait');time.sleep(1)
 # Leave generated default selected; compare gameplay continues normally with its layout.
 c.call('set_hud_artwork',mode='Generated');time.sleep(.3);click('start_wave');check(c.state()['phase']=='Fighting','Generated HUD shared start-wave pointer')
 capture('Generated-fighting');c.wait(lambda s:s['wave']==3 and s['phase']=='Preparation',70);time.sleep(.8)
 check(view()['recruitment']['open'],'Natural victory automatically opens next recruitment with new HUD')
 capture('Generated-next-wave')
 (OUT/'unity-ab-checks.json').write_text(json.dumps({'checks':checks,'captures':captures,'state':c.state()},ensure_ascii=False,indent=2),encoding='utf-8')
 print('HUD_AB_PASS',len(checks),flush=True)
if __name__=='__main__':run()
