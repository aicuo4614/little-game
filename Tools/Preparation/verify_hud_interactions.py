import sys,time,json,shutil
from pathlib import Path
sys.path.insert(0,str(Path('Tools/Preparation').resolve()))
import verify_combat as c
out=Path('Reports/Combat/20261201-hud-interactions');out.mkdir(parents=True,exist_ok=True)
checks=[];captures={}
def ck(v,msg):
 assert v,msg
 checks.append(msg);print(msg,flush=True)
def click(id):
 b=next(b for b in c.call('get_view')['buttons'] if b['id']==id);c.pointer('begin',b);c.pointer('end',b)
def snap(name):
 r=c.call('capture_view');p=Path(r['path'])
 for _ in range(80):
  try:shutil.copy2(p,out/(name+'.png'));break
  except (FileNotFoundError,PermissionError):time.sleep(.05)
 captures[name]=c.call('get_view');return captures[name]
c.mobile.connect_editor();c.action('restart',seed=173);time.sleep(1)
snap('01-recruit-open');click('shop_buy_0');time.sleep(.5)
click('synergy_0');time.sleep(.1)
ck(c.call('get_view')['floatingTip']['active'],'Tap synergy persists after release')
snap('02-synergy-click');c.pointer('begin',{'x':.5,'y':.55});c.pointer('end',{'x':.5,'y':.55})
ck(not c.call('get_view')['floatingTip']['active'],'Tap battlefield dismisses synergy')
click('start_wave');time.sleep(.2);click('recruit_open');time.sleep(.4)
ck(c.state()['phase']=='Fighting' and c.call('get_view')['recruitment']['open'],'Recruitment opens during combat')
click('shop_hide');time.sleep(.3)
samples=[];last=time.monotonic();deadline=last+70;buffered=False;popup=False
while time.monotonic()<deadline:
 s=c.state()
 if s['phase']=='WaveResult':
  samples.append(s)
  if s['waveVictory']['buffering'] and not buffered:
   buffered=True;v=snap('03-victory-buffer');ck(not v['victory']['active'],'Victory buffer hides popup')
  elif not s['waveVictory']['buffering'] and not popup:
   popup=True;time.sleep(.3);snap('04-victory-toast')
 if s['phase']=='Preparation' and s['wave']==2:break
 ck(s['phase']!='Lost','First wave remains alive') if s['phase']=='Lost' else None
 time.sleep(.045)
ck(buffered and popup and s['wave']==2,'Natural wave buffer, popup and auto preparation')
(out/'buffer-samples.json').write_text(json.dumps(samples,ensure_ascii=False,indent=2),encoding='utf-8')
time.sleep(1)
# Keep 6 natural income for combat spending, using the normal shared pointer.
click('shop_hide');time.sleep(.4);click('start_wave');time.sleep(.1);click('recruit_open');time.sleep(.4)
before=c.state();offer=next(o for o in before['economy']['offers'] if not o['sold'] and o['price']<=2)
click('shop_buy_'+str(offer['slot']));after=c.state()
ck(after['phase']=='Fighting' and after['economy']['gold']==before['economy']['gold']-offer['price'],'Combat purchase charges exact card price')
click('shop_refresh');time.sleep(.9);after=c.state()
ck(not after['economy']['revealing'] and after['economy']['gold']==before['economy']['gold']-offer['price']-2,'Combat refresh charges and reveal completes')
snap('05-combat-shop')
# Pause diagnostics only for stable visual comparison; spending already tested naturally.
c.action('pause',paused=True)
for size in ['Portrait','HighResolution','Tall']:
 c.call('set_hud_preview',size=size);time.sleep(.7);v=snap('06-'+size)
 ck(v['skin']['missingSprites']==0,'All UI sprites loaded '+size)
 ck(v['recruitment']['modal']['minY']>v['recruitment']['reserveTile']['minY']+v['recruitment']['reserveTile']['height'],'Shop clears reserve '+size)
c.call('set_hud_preview',size='Portrait');c.action('pause',paused=False)
(out/'unity-checks.json').write_text(json.dumps({'checks':checks,'captures':captures},ensure_ascii=False,indent=2),encoding='utf-8')
print('PASS',flush=True)
