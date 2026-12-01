import sys,time,shutil,json
from pathlib import Path
sys.path.insert(0,str(Path('Tools/Preparation').resolve()));import verify_combat as c
c.mobile.connect_editor();out=Path('Reports/Combat/20261201-wave-upgrade')
def capture(name):
 r=c.call('capture_view')
 for _ in range(80):
  try:shutil.copy2(r['path'],out/(name+'.png'));break
  except (FileNotFoundError,PermissionError):time.sleep(.1)
 else:raise RuntimeError('capture not ready')
 return c.call('get_view')
c.action('restart',seed=173);time.sleep(1);c.call('set_recruitment_open',open=False);time.sleep(.35)
empty=capture('08-banner-empty');assert not empty['recruitment']['startButton']['ready']
c.call('set_recruitment_open',open=True);time.sleep(.4)
b=next(b for b in c.call('get_view')['buttons'] if b['id']=='shop_buy_0');c.pointer('begin',b);c.pointer('end',b);time.sleep(.4)
ready=capture('09-banner-ready');assert ready['recruitment']['startButton']['ready'];assert ready['recruitment']['startButton']['titleVisibleCharacters']>=4;assert ready['skin']['missingSprites']==0
b=next(b for b in ready['buttons'] if b['id']=='start_wave');c.pointer('begin',b);time.sleep(.1);pressed=capture('10-banner-pressed');c.pointer('cancel',b);assert c.state()['phase']=='Preparation'
c.pointer('begin',b);c.pointer('end',b);time.sleep(.3);fighting=capture('11-banner-fighting');assert c.state()['phase']=='Fighting';assert not fighting['recruitment']['startButton']['ready']
s=c.wait(lambda s:s['wave']==2 and s['phase']=='Preparation',70);time.sleep(.6);assert c.call('get_view')['recruitment']['open']
(out/'battle-button-checks.json').write_text(json.dumps({'empty':empty,'ready':ready,'pressed':pressed,'fighting':fighting,'after':s},ensure_ascii=False,indent=2),encoding='utf-8')
print('BATTLE_BANNER_PASS',flush=True)
