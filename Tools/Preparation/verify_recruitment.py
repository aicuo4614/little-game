"""真实Unity正常金币招募/人口/玩家输入/十波与镜头验收，不注入单位或数值。"""
import json
import shutil
import time
from pathlib import Path
import verify_combat as c

OUT = c.ROOT / 'Reports/Combat/20261130-recruitment'

def wait_reveal():
    return c.wait(lambda s: not s['economy']['revealing'], 10)

def button(ident):
    return next(b for b in c.call('get_view')['buttons'] if b['id'] == ident)

def click(ident):
    p = button(ident)
    c.pointer('begin', p);c.pointer('end', p)
    time.sleep(.12)

def capture(name):
    result = c.call('capture_view');p = Path(result['path']);deadline = time.monotonic()+8
    while not p.exists():
        assert time.monotonic()<deadline,p
        time.sleep(.05)
    shutil.copy2(p, OUT/(name+'.png'))
    return c.call('get_view')

def arrange():
    for _ in range(6):
        s = c.state();changed=False
        for u in sorted((u for u in s['units'] if u['lane']<0), key=lambda u: (-int(u['canMerge']),-u['star'])):
            now=c.state()
            if now['deployedCount']>=now['maxDeployed']:
                matching=[t for t in now['units'] if t['lane']>=0 and t['heroId']==u['heroId'] and t['star']==u['star']]
                spare=next((t for t in now['units'] if t['lane']>=0 and t['heroId']!=u['heroId']),None)
                if len(matching)==2 and spare and len([t for t in now['units'] if t['lane']<0])<6:
                    c.action('recall',unitId=spare['id'])
                else:continue
            current=c.state();occupied={(t['lane'],t['row']) for t in current['units'] if t['lane']>=0}
            cell=next(((lane,row) for row in range(3) for lane in range(3) if (lane,row) not in occupied),None)
            if cell:
                c.action('deploy',unitId=u['id'],lane=cell[0],row=cell[1]);changed=True
        if not changed:break

def main():
    OUT.mkdir(parents=True,exist_ok=True);c.mobile.connect_editor()
    c.action('restart',seed=173);s=wait_reveal();time.sleep(.35)
    assert not s['units'] and s['economy']['gold']==10
    initial=capture('01-empty-recruitment')
    assert initial['recruitment']['open'] and abs(initial['recruitment']['shadeAlpha']-.55)<.02
    click('shop_buy_0');time.sleep(.3);s=c.state()
    assert len(s['units'])==1 and s['deployedCount']==1 and s['economy']['gold']==9
    first=capture('02-first-hero')
    assert not first['recruitment']['open']
    before=c.state()['economy'];click('recruit_open');time.sleep(.3)
    after=c.state()['economy'];assert before==after
    click('shop_hide');time.sleep(.25)
    click('population_buy');s=c.state();assert s['maxDeployed']==4 and s['economy']['gold']==5
    click('recruit_open');time.sleep(.25)
    for slot in (1,2):
        if c.state()['economy']['offers'][slot]['price']<=c.state()['economy']['gold']:
            click('shop_buy_'+str(slot))
    click('shop_hide');time.sleep(.25)
    # 双击候补，回放玩家共用上阵入口。
    for unit in [u for u in c.state()['units'] if u['lane']<0]:
        p=button('unit_'+str(unit['id']));c.pointer('begin',p);c.pointer('end',p);time.sleep(.07);c.pointer('begin',p);c.pointer('end',p);time.sleep(.15)
    assert c.state()['deployedCount']>=2
    setup=capture('03-reserve-population');waves=[];camera_samples=[];captured=set();deadline=time.monotonic()+420
    c.action('set_speed',speed=2)
    while time.monotonic()<deadline:
        s=c.state()
        if s['phase'] in ('Won','Lost'):break
        if s['phase']=='Preparation':
            wait_reveal()
            for offer in list(c.state()['economy']['offers']):
                now=c.state()
                if not offer['sold'] and offer['price']<=now['economy']['gold'] and (len(now['units'])<now['maxDeployed']+2 or offer['canUpgrade']):
                    c.action('buy_recruit',slot=offer['slot'])
            arrange();now=c.state()
            if now['economy']['gold']>=6 and now['maxDeployed']<now['economy']['populationLimit']:
                c.action('buy_population_experience');arrange()
            c.call('set_recruitment_open',open=False);time.sleep(.2)
            c.action('start_wave')
        elif s['phase']=='Reward':
            c.action('choose_reward',reward='Reinforcements' if 'Reinforcements' not in s['rewards'] else 'WideStorm')
        elif s['phase']=='WaveResult':
            old={u['id']:u['hp'] for u in s['units']};new=c.action('next_wave')
            assert all(abs(u['hp']-old[u['id']])<.01 for u in new['units'])
        else:
            v=c.call('get_view');camera_samples.append({'wave':s['wave'],'pitch':v['presentation']['cameraPitch'],'size':v['presentation']['orthographicSize'],'view':{'troops':v['troops'],'enemies':v['enemies']}})
            if s['wave'] not in [w['wave'] for w in waves] and s['battleTime']>1:
                waves.append({'wave':s['wave'],'state':s})
            capture_ready = s['battleTime']>1 and (s['wave'] not in (5,10) or any(.15<e['x']<.85 for e in v['enemies']))
            if s['wave'] in (1,5,10) and s['wave'] not in captured and capture_ready:
                c.action('pause',paused=True);capture('wave-'+str(s['wave'])+'-fighting');c.action('pause',paused=False);captured.add(s['wave'])
            time.sleep(.15)
    else:raise AssertionError('campaign timeout')
    final=c.state();capture('final-'+final['phase'])
    assert len(waves)>=5,(final['phase'],final['wave'])
    assert all(abs(v['pitch']-30)<.1 and 9.79<=v['size']<=11.26 for v in camera_samples)
    result={'platform':'Unity Editor','debugSpawns':False,'initial':initial,'firstHero':first,'layout':setup,'waves':waves,'final':final,'cameraSamples':camera_samples}
    (OUT/'unity-validation.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf8')
    print('UNITY_RECRUITMENT_PASS',final['phase'],final['wave'],'camera samples',len(camera_samples),flush=True)

if __name__=='__main__':main()
