import sys,time,json,shutil
from pathlib import Path
sys.path.insert(0,str(Path('Tools/Preparation').resolve()));import verify_combat as c
c.mobile.connect_editor();out=Path('Reports/Combat/20261201-wave-upgrade')
def view():return c.call('get_view')
def tap():
 b=next(b for b in view()['buttons'] if b['id']=='recruit_open');c.pointer('begin',b);c.pointer('end',b)
def capture(name):
 r=c.call('capture_view');time.sleep(.1);shutil.copy2(r['path'],out/(name+'.png'))
c.action('restart',seed=173);time.sleep(1)
assert view()['recruitment']['entry']['shape']=='circle'
capture('06-circle-open')
before=c.state()['economy'];tap();closing=[]
for _ in range(5):closing.append(view()['recruitment']);time.sleep(.018)
time.sleep(.3);closed=view();assert not closed['recruitment']['open'] and closed['recruitment']['visibility']==0
b=next(b for b in closed['buttons'] if b['id']=='recruit_open');assert abs(b['width']*closed['width']-b['height']*closed['height'])<1
# transparent corner of the square must not open the circular button
p={'x':b['x']+b['width']*.48,'y':b['y']+b['height']*.48};c.pointer('begin',p);c.pointer('end',p);assert not view()['recruitment']['open']
capture('07-circle-closed')
tap();opening=[]
for _ in range(6):opening.append(view()['recruitment']);time.sleep(.018)
time.sleep(.4);assert view()['recruitment']['open'];assert before==c.state()['economy']
# Reverse during animation without resetting progress or consuming currency.
tap();time.sleep(.07);tap();time.sleep(.5);assert view()['recruitment']['open']
assert any(0 < r['visibility'] < 1 and r['transition']['offsetX']>0 for r in opening)
assert any(0 < r['visibility'] < 1 and r['transition']['scaleX']<1 for r in closing)
(out/'circle-animation.json').write_text(json.dumps({'closed':closed,'opening':opening,'closing':closing,'after':view()},ensure_ascii=False,indent=2),encoding='utf-8')
print('CIRCLE_ANIMATION_PASS',flush=True)
