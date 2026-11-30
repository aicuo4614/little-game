"""正常固定种子取得同名英雄，检查玩家输入、两处升星提示与常驻底板。"""
import json
import time
import verify_recruitment as v

def main():
    c=v.c;c.mobile.connect_editor();c.action('restart',seed=24);v.wait_reveal();time.sleep(.3)
    assert all(o['heroId']=='Knight' for o in c.state()['economy']['offers'])
    v.click('shop_buy_0');time.sleep(.25);v.click('recruit_open');time.sleep(.25);v.click('shop_buy_1')
    hint=v.capture('04-recruit-upgrade-hint');assert c.state()['economy']['offers'][2]['canUpgrade']
    v.click('shop_buy_2');v.click('shop_hide');time.sleep(.25)
    bench=v.capture('05-reserve-upgrade-hint');assert len(c.state()['units'])==3
    for u in [u for u in c.state()['units'] if u['lane']<0]:
        p=v.button('unit_'+str(u['id']));c.pointer('begin',p);c.pointer('end',p);time.sleep(.06);c.pointer('begin',p);c.pointer('end',p);time.sleep(.18)
    s=c.state();assert len(s['units'])==1 and s['units'][0]['star']==2
    promoted=v.capture('06-player-merge')
    v.click('start_wave');time.sleep(.5);fighting=v.capture('07-persistent-fighting-dock')
    assert fighting['recruitment']['dockAlwaysVisible']
    assert not any(b['id'] in ('pause','speed') for b in fighting['buttons'])
    assert not c.call('buy_population_experience')['accepted']
    c.wait(lambda s:s['phase']!='Fighting')
    result=v.capture('08-persistent-result-dock');assert result['recruitment']['dockAlwaysVisible']
    v.click('next_wave');v.wait_reveal();time.sleep(.3)
    assert c.call('get_view')['recruitment']['open']
    (v.OUT/'unity-edges.json').write_text(json.dumps({'hint':hint,'bench':bench,'promoted':promoted,'fighting':fighting,'result':result,'nextWave':c.state()},ensure_ascii=False,indent=2),encoding='utf8')
    print('RECRUITMENT_EDGES_PASS',flush=True)

if __name__=='__main__':main()
