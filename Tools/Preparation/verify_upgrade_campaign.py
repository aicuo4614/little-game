import sys,time,json,shutil
from pathlib import Path
sys.path.insert(0,str(Path('Tools/Preparation').resolve()));import verify_combat as c
c.mobile.connect_editor();out=Path('Reports/Combat/20261201-wave-upgrade');waves=[];merged=[]
c.action('set_speed',speed=2);deadline=time.monotonic()+230
while time.monotonic()<deadline:
 s=c.state()
 if s['phase'] in ('Won','Lost'):break
 if s['phase']=='Preparation':
  c.wait(lambda s:not s['economy']['revealing'],10)
  for i in sorted(range(3),key=lambda i:not s['economy']['offers'][i]['canUpgrade']):
   s=c.state();o=s['economy']['offers'][i]
   if o['heroId'] and o['price']<=s['economy']['gold'] and (o['canUpgrade'] or s['deployedCount']<s['maxDeployed'] or len(s['units'])<s['maxDeployed']+3):
    before={u['id']:u['star'] for u in s['units']};c.action('buy_recruit',slot=i)
    now=c.state()
    upgraded=[u for u in now['units'] if u['id'] in before and u['star']>before[u['id']]]
    if upgraded:
     merged.append({'before':s,'after':now,'upgraded':upgraded});print('MERGED',[(u['heroId'],u['star']) for u in upgraded],flush=True)
  for u in c.state()['units']:
   now=c.state()
   if u['lane']<0 and now['deployedCount']<now['maxDeployed']:
    occupied={(t['lane'],t['row']) for t in now['units'] if t['lane']>=0};l,r=next((l,r) for r in range(3) for l in range(3) if (l,r) not in occupied);c.action('deploy',unitId=u['id'],lane=l,row=r)
  s=c.state()
  if s['economy']['gold']>=4 and s['maxDeployed']<s['economy']['populationLimit']:c.action('buy_population_experience')
  c.call('set_recruitment_open',open=False);time.sleep(.2);c.action('start_wave');print('WAVE',s['wave'],flush=True)
 elif s['phase']=='Reward':
  c.action('choose_reward',reward=next(r for r in ('Reinforcements','WideStorm','LongFreeze') if r not in s['rewards']))
 elif s['phase']=='WaveResult':
  if not waves or waves[-1]['wave']!=s['wave']:waves.append(s)
 time.sleep(.14)
s=c.state();assert s['phase'] in ('Won','Lost'),s['phase'];assert merged,'正常招募尚未触发合成'
(out/'unity-campaign.json').write_text(json.dumps({'waves':waves,'merged':merged,'final':s},ensure_ascii=False,indent=2),encoding='utf-8');print('CAMPAIGN_PASS',s['phase'],s['wave'],len(merged),flush=True)

