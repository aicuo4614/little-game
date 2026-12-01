import sys,time,json,shutil
from pathlib import Path
sys.path.insert(0,str(Path('Tools/Preparation').resolve()))
import verify_combat as c
out=Path('Reports/Combat/20261201-wave-upgrade');out.mkdir(parents=True,exist_ok=True)
c.mobile.connect_editor()
def snap(name):
 r=c.call('capture_view');p=Path(r['path'])
 for _ in range(80):
  if p.exists():break
  time.sleep(.05)
 shutil.copy2(p,out/(name+'.png'))
 return c.call('get_view')
def click(id):
 b=next(b for b in c.call('get_view')['buttons'] if b['id']==id);c.pointer('begin',b);c.pointer('end',b);time.sleep(.14)
c.action('restart',seed=173);time.sleep(1)
initial=snap('01-transparent-recruitment')
click('shop_buy_0');time.sleep(.3)
b=next(b for b in c.call('get_view')['buttons'] if b['id']=='synergy_0')
c.pointer('begin',b);time.sleep(.5)
v=snap('02-synergy-held');assert v['floatingTip']['active'],v
c.pointer('end',b);assert not c.call('get_view')['floatingTip']['active']
c.pointer('begin',b);time.sleep(.4);c.pointer('cancel',b);assert not c.call('get_view')['floatingTip']['active']
click('start_wave')
start=time.monotonic();victory=None
while time.monotonic()-start<70:
 s=c.state()
 if s['phase']=='WaveResult':
  time.sleep(.25);victory=snap('03-wave-victory');break
 assert s['phase']=='Fighting',s['phase']
 time.sleep(.06)
assert victory and not any(b['id']=='next_wave' for b in victory['buttons'])
s=c.wait(lambda s:s['wave']==2 and s['phase']=='Preparation',8);time.sleep(1)
nextview=snap('04-auto-next-recruitment');assert nextview['recruitment']['open']
assert abs(initial['recruitment']['surfaceAlpha']-.42)<.01 and abs(initial['recruitment']['shadeAlpha']-.14)<.02
(out/'unity-checks.json').write_text(json.dumps({'initial':initial,'held':v,'victory':victory,'next':nextview,'state':s},ensure_ascii=False,indent=2),encoding='utf-8')
print('UNITY_FEEDBACK_PASS',flush=True)
