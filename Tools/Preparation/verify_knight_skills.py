"""Normal recruitment and three waves; no debug spawns or attribute changes."""
import json
import shutil
import time
from pathlib import Path
from capture_skill_review import connect
import verify_combat as c
import verify_recruitment as recruitment

OUT = c.ROOT / 'Reports/Skills/20261202-knight'


def click(ident):
    button = next(b for b in c.call('get_view')['buttons'] if b['id'] == ident)
    c.pointer('begin', button)
    c.pointer('end', button)
    time.sleep(.35)


def main():
    connect()
    OUT.mkdir(parents=True, exist_ok=True)
    c.action('restart', seed=173)
    c.call('set_hud_preview', size='Portrait')
    rows, events, captures, waves = {}, {}, {}, []
    for wave in range(1, 4):
        c.wait(lambda s: s['phase'] == 'Preparation' and not s['economy']['revealing'], 15)
        time.sleep(.4)
        if wave == 1:
            assert c.state()['economy']['gold'] == 1 and not c.state()['units']
            click('shop_buy_0')
            assert c.state()['units'][0]['heroId'] == 'Knight'
        else:
            for offer in c.state()['economy']['offers']:
                if not offer['sold'] and offer['price'] <= c.state()['economy']['gold']:
                    c.action('buy_recruit', slot=offer['slot'])
            recruitment.arrange()
        if c.call('get_view')['recruitment']['open']:
            click('shop_close')
        setup = c.state()
        click('start_wave')
        assert c.state()['phase'] == 'Fighting'
        deadline = time.monotonic() + 90
        while True:
            state, view = c.state(), c.call('get_view')
            skills = {s['id']: s for s in state['skills']}
            for event in state['events']:
                events[event['Sequence']] = event
            for visual in view['presentation']['skillTimeline'].get('active', []):
                rule = skills.get(visual['skillInstanceId'])
                if not rule or rule['timelineId'] not in ('knight_basic', 'knight_shield_strike'):
                    continue
                error = abs(rule['impactAt'] - rule['startedAt'] - visual['visualImpactAt'])
                recovery_error = abs(rule['endAt'] - rule['startedAt'] - visual['duration'])
                rows[rule['id']] = dict(wave=wave, rule=rule, visual=visual,
                                       differenceSeconds=error, recoveryDifferenceSeconds=recovery_error)
                ident = rule['timelineId']
                if ident not in captures and state['battleTime'] >= rule['impactAt']:
                    c.action('pause', paused=True)
                    shot = Path(c.call('capture_view')['path'])
                    end = time.monotonic() + 8
                    while not shot.exists():
                        assert time.monotonic() < end
                        time.sleep(.05)
                    shutil.copyfile(shot, OUT / (ident + '-combat.png'))
                    captures[ident] = dict(state=c.state(), view=c.call('get_view'))
                    c.action('pause', paused=False)
            if state['phase'] != 'Fighting':
                break
            assert time.monotonic() < deadline
            time.sleep(.035)
        assert state['phase'] != 'Lost'
        waves.append(dict(wave=wave, setup=setup, finished=state))
        print('WAVE', wave, state['phase'], 'samples', len(rows), flush=True)
    assert set(captures) == {'knight_basic', 'knight_shield_strike'}
    max_hit = max(r['differenceSeconds'] for r in rows.values())
    max_recovery = max(r['recoveryDifferenceSeconds'] for r in rows.values())
    assert max_hit < .001 and max_recovery < .001
    for ident in captures:
        assert any(e['Type'] == 'hit' and e['TimelineId'] == ident for e in events.values())
    result = dict(passed=True, platform='Unity Editor', debugSpawns=False,
                  maxDifferenceSeconds=max_hit, maxRecoveryDifferenceSeconds=max_recovery,
                  samples=list(rows.values()), events=list(events.values()), captures=captures, waves=waves)
    (OUT / 'combat-validation.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    print('KNIGHT_SKILLS_PASS', len(rows), max_hit, max_recovery, flush=True)


if __name__ == '__main__':
    main()
