"""正常招募/部署/战斗验收：跨波生命、场上升星、敌人受击抑制；不注入调试单位或数值。"""
import json
import time
import shutil
import sys
from pathlib import Path
import verify_combat as c

OUT = c.ROOT / 'Reports/Combat/20261130-economy-recovery'

def capture(name):
    shot = c.call('capture_view')
    source = Path(shot['path'])
    deadline = time.monotonic() + 8
    while not source.exists():
        assert time.monotonic() < deadline, source
        time.sleep(.05)
    shutil.copy2(source, OUT / name)

def main():
    OUT.mkdir(parents=True, exist_ok=True)
    c.mobile.connect_editor()
    if '--resume-upgrade' in sys.argv:
        before = c.state()
        candidate = next(u for u in before['units'] if u['lane'] < 0 and u['canMerge'] and sum(t['lane'] >= 0 and t['heroId'] == u['heroId'] and t['star'] == u['star'] for t in before['units']) == 2)
        point = c.button('unit_' + str(candidate['id']))
        c.click(point)
        c.click(point)
        after = c.state()
        upgraded = next(u for u in after['units'] if u['heroId'] == candidate['heroId'] and u['star'] == candidate['star'] + 1)
        host = next(u for u in before['units'] if u['id'] == upgraded['id'])
        assert upgraded['hp'] == host['hp'] and len(after['units']) == len(before['units']) - 2
        capture('pointer-deploy-upgraded.png')
        (OUT/'pointer-upgrade.json').write_text(json.dumps({'before':before,'pointer':point,'after':after}, ensure_ascii=False, indent=2), encoding='utf-8')
        print('PLAYER_POINTER_UPGRADE_PASS', upgraded['id'], upgraded['star'], upgraded['hp'])
        return
    c.action('restart', seed=173)
    c.action('set_speed', speed=2)
    waves, hints, suppressions = [], [], []
    sampled = 0
    deadline = time.monotonic() + 300
    while time.monotonic() < deadline:
        s = c.state()
        if s['phase'] in ('Lost', 'Won'):
            break
        if s['phase'] == 'Preparation':
            while c.state()['spins'] > 0:
                c.arrange()
                c.action('spin')
                c.wait_recruit_anim()
                ready = c.state()
                candidates = [u for u in ready['units'] if u['lane'] < 0 and u['canMerge']]
                if candidates and not hints:
                    capture('reserve-upgrade-hint.png')
                    hints.append(ready)
                    if '--visual-qa' in sys.argv:
                        (OUT/'visual-qa-state.json').write_text(json.dumps(ready, ensure_ascii=False, indent=2), encoding='utf-8')
                        print('PORTRAIT_HINT_CAPTURED', ready['wave'], flush=True)
                        return
                c.arrange()
            c.arrange()
            setup = c.state()
            seq = setup['lastSequence'] if 'lastSequence' in setup else 0
            c.action('start_wave')
            start = c.state()
            for old in setup['units']:
                now = next(u for u in start['units'] if u['id'] == old['id'])
                assert now['hp'] <= old['hp'] + .01, (old, now)
            while True:
                current = c.state()
                v = c.call('get_view')
                sampled += 1
                for item in v['presentation']['skillTimeline']['active']:
                    if item.get('suppressedEnemyHitAnimations', 0) and len(suppressions) < 20:
                        suppressions.append(item)
                if current['phase'] != 'Fighting':
                    break
                assert time.monotonic() < deadline, 'combat timed out'
                time.sleep(.08)
            waves.append({'wave': current['wave'], 'phase': current['phase'], 'setup': setup, 'result': current})
            if len(waves) == 1:
                capture('wave-result.png')
            print('wave', current['wave'], current['phase'], 'hp', [(u['id'], round(u['hp'], 1)) for u in current['units']], flush=True)
        elif s['phase'] == 'Reward':
            c.action('choose_reward', reward='Reinforcements' if 'Reinforcements' not in s['rewards'] else 'WideStorm')
        elif s['phase'] == 'WaveResult':
            before = {u['id']:u['hp'] for u in s['units']}
            assert all(u['hp'] > 0 and u['combat']['mana'] == 0 for u in s['units'])
            after = c.action('next_wave')
            assert all(abs(u['hp'] - before[u['id']]) < .01 for u in after['units'])
        else:
            time.sleep(.1)
    else:
        raise AssertionError('campaign timed out')
    assert suppressions, '未采到敌人受击动作被拦截的实际片段'
    assert len(waves) >= 2
    assert any(u['hp'] < u['maxHp'] for row in waves for u in row['result']['units']), '没有受伤存活样本'
    result = {'platform':'Unity Editor', 'debug':False, 'samples':sampled, 'waves':waves,
              'reserveHints':hints, 'suppressedEnemyHitSamples':suppressions, 'final':c.state()}
    (OUT/'unity-normal-play.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    print('NORMAL_PLAY_PASS', len(waves), len(hints), len(suppressions), flush=True)

if __name__ == '__main__':
    main()
