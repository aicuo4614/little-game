import json
import time
import shutil
from pathlib import Path
from PIL import Image, ImageChops
import verify_combat as c

OUT=c.ROOT/'Reports/Combat/20261201-overlay-composite'
OUT.mkdir(parents=True,exist_ok=True)
def capture(name):
    request=c.call('capture_view')
    src=Path(request['path']); dest=OUT/(name+'.png')
    deadline=time.monotonic()+8
    while time.monotonic()<deadline:
        try:
            with Image.open(src) as im: im.load()
            shutil.copyfile(src,dest)
            return dest
        except (OSError,FileNotFoundError):time.sleep(.1)
    raise RuntimeError(request)
def sample(path):
    im=Image.open(path).convert('RGB')
    w,h=im.size
    return {name:im.getpixel((int(x*w),int((1-y)*h))) for name,x,y in
            [('camera_over',.18,.56),('ui_over',.50,.56),('white',.82,.56),('black',.18,.49)]}
def probe(prefix):
    c.mobile.connect_editor()
    c.action('restart',seed=173);time.sleep(.85)
    c.call('set_recruitment_open',open=False);time.sleep(.4)
    results={}
    world_frames=[]
    try:
        for scale in (1,.75):
            c.call('overlay_probe',scale=scale,swatches=True,gamma=prefix != "native");time.sleep(.4)
            capture_name=f'{prefix}-swatches-{scale}'
            rendering=c.call('get_view')['rendering']
            pixels=sample(capture(capture_name))
            expected_value = 188 if prefix == 'native' else 128
            assert rendering['canvasMode'] == 'ScreenSpaceOverlay'
            assert rendering['gammaComposite'] == (prefix == 'gamma')
            assert [rendering['sceneWidth'], rendering['sceneHeight']] == [int(540 * scale), int(960 * scale)]
            assert pixels['camera_over'] == pixels['ui_over'] == (expected_value,) * 3, pixels
            assert pixels['black'] == (0, 0, 0) and pixels['white'] == (255, 255, 255), pixels
            results[str(scale)]={'rendering':rendering,'pixels':pixels}
            print(scale,rendering,pixels,flush=True)
            c.call('overlay_probe',swatches=False);time.sleep(.3)
            world_frames.append(capture(f'{prefix}-world-{scale}'))
    finally:
        c.call('overlay_probe',swatches=False,scale=1,gamma=True)
    crop = (24, 13, 516, 135)
    with Image.open(world_frames[0]) as full, Image.open(world_frames[1]) as scaled:
        assert full.size == scaled.size == (540, 960)
        assert ImageChops.difference(full.convert('RGB').crop(crop), scaled.convert('RGB').crop(crop)).getbbox() is None
    results['headerPixelsIdentical'] = True
    (OUT/(prefix+'.json')).write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
def click(identifier):
    view = c.call('get_view')
    box = next(b for b in view['buttons'] if b['id'] == identifier)
    c.pointer('begin', box)
    c.pointer('end', box)

def verify_live():
    c.mobile.connect_editor()
    c.action('restart', seed=173)
    time.sleep(.85)
    try:
        c.call('overlay_probe', scale=.75, gamma=True)
        click('shop_buy_0')
        time.sleep(.45)
        before = c.state()
        view = c.call('get_view')
        unit = view['troops'][0]
        end = {'x': .57, 'y': .18}
        c.pointer('begin', unit)
        c.pointer('move', end)
        time.sleep(.35)
        during = c.call('get_view')['rendering']
        assert during['drag']['active'] and during['gammaComposite'], during
        capture('gamma-drag-over-reserve')
        c.pointer('cancel', end)
        time.sleep(.3)
        assert not c.call('get_view')['rendering']['drag']['active']
        assert c.state()['units'] == before['units']
        click('recruit_open')
        time.sleep(.45)
        assert c.call('get_view')['recruitment']['open']
        capture('gamma-recruit-at-075')
        c.call('overlay_probe', gamma=False)
        time.sleep(.3)
        capture('native-recruit-at-075')
        c.call('overlay_probe', gamma=True)
        click('recruit_open')
        time.sleep(.4)
        click('start_wave')
        assert c.state()['phase'] == 'Fighting'
        result = c.wait(lambda s: s['wave'] == 2 and s['phase'] == 'Preparation', 70)
        time.sleep(.8)
        assert c.call('get_view')['recruitment']['open']
        capture('gamma-next-wave-at-075')
        (OUT/'live-checks.json').write_text(json.dumps({'drag':during,'naturalWave':result['wave'],
            'recruitmentAutoOpened':True},indent=2),encoding='utf-8')
    finally:
        c.call('overlay_probe', swatches=False, scale=1, gamma=True)

if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser()
    parser.add_argument('mode', choices=('native','gamma','live'))
    mode = parser.parse_args().mode
    if mode == 'live':
        verify_live()
    else:
        probe(mode)
