"""Normal recruitment campaign validates independent per-hero/per-skill routing."""
import json
import time
from pathlib import Path
from capture_skill_review import connect
import verify_combat as c
import verify_recruitment as recruitment

OUT = c.ROOT / 'Reports/Skills/20261202-production'


def main():
    connect()
    # Read-only polling can reconnect after a transient local MCP server restart.
    original_state = c.state
    def read_state():
        for attempt in range(3):
            try:
                return original_state()
            except (ConnectionError, OSError):
                if attempt == 2:
                    raise
                connect()
        raise AssertionError('unreachable')
    c.state = read_state
    manifest = json.loads((OUT / 'authoring-manifest.json').read_text(encoding='utf-8-sig'))
    expected = {(r['heroId'], r['skillId']): r['timelineId'] for r in manifest if not r.get('passive')}
    c.action('restart', seed=173)
    c.action('set_speed', speed=2)
    c.call('set_hud_preview', size='Portrait')
    units, samples, waves, events = {}, {}, {}, {}
    deadline = time.monotonic() + 240
    while time.monotonic() < deadline:
        state = c.state()
        units.update({u['id']: u['heroId'] for u in state['units']})
        for event in state['events']:
            events[event['Sequence']] = event
        for skill in state['skills']:
            hero = units.get(skill['source'])
            if hero is None:
                continue
            key = (hero, skill['skill'] or 'BasicAttack')
            assert skill['timelineId'] == expected[key], (key, skill['timelineId'], expected[key])
            samples[skill['id']] = dict(heroId=hero, skill=skill)
        if state['phase'] in ('Won', 'Lost'):
            break
        if state['phase'] == 'Preparation':
            c.wait(lambda s: not s['economy']['revealing'], 10)
            for offer in sorted(c.state()['economy']['offers'], key=lambda o: not o['canUpgrade']):
                now = c.state()
                if not offer['sold'] and offer['price'] <= now['economy']['gold'] and (offer['canUpgrade'] or len(now['units']) < now['maxDeployed'] + 3):
                    c.action('buy_recruit', slot=offer['slot'])
            recruitment.arrange()
            state = c.state()
            if state['economy']['gold'] >= 4 and state['maxDeployed'] < state['economy']['populationLimit']:
                c.action('buy_population_experience')
            units.update({u['id']: u['heroId'] for u in c.state()['units']})
            waves[state['wave']] = c.state()
            c.call('set_recruitment_open', open=False)
            c.action('start_wave')
            print('WAVE', state['wave'], 'heroes', sorted(set(units.values())), flush=True)
        elif state['phase'] == 'Reward':
            reward = next(r for r in ('Reinforcements', 'WideStorm', 'LongFreeze') if r not in state['rewards'])
            c.action('choose_reward', reward=reward)
        time.sleep(.07)
    final = c.state()
    assert final['phase'] == 'Won', (final['phase'], final['wave'])
    result = dict(passed=True, platform='Unity Editor', seed=173, debugSpawns=False,
                  samples=list(samples.values()), events=list(events.values()), waves=list(waves.values()),
                  final=final, coveredBindings=sorted({(r['heroId'], r['skill']['skill'] or 'BasicAttack') for r in samples.values()}),
                  scope='Normal campaign routing only; uncovered heroes/stars and manual animation polish remain pending')
    (OUT / 'normal-campaign-validation.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
    print('PRODUCTION_ROUTING_PASS', len(samples), result['coveredBindings'], flush=True)


if __name__ == '__main__':
    main()
