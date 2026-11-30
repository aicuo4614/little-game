"""新候补瓦片与低俯角下，实际共用输入的起拖/取消/落地/召回。"""
import json
import time
import verify_recruitment as v

def main():
    c=v.c;c.mobile.connect_editor();c.action('restart',seed=24);v.wait_reveal();time.sleep(.25)
    v.click('shop_buy_0');time.sleep(.25);v.click('recruit_open');time.sleep(.25);v.click('shop_buy_1');v.click('shop_hide');time.sleep(.25)
    reserve=next(u for u in c.state()['units'] if u['lane']<0);point=v.button('unit_'+str(reserve['id']))
    view=c.call('get_view');cell=next(p for p in view['cells'] if p['lane']==2 and p['row']==1)
    c.pointer('begin',point);c.pointer('move',cell);c.pointer('cancel',cell)
    assert next(u for u in c.state()['units'] if u['id']==reserve['id'])['lane']==-1
    c.pointer('begin',point);c.pointer('move',cell);time.sleep(.1);c.pointer('end',cell);time.sleep(.2)
    assert next(u for u in c.state()['units'] if u['id']==reserve['id'])['lane']>=0
    view=c.call('get_view');deployed=next(u for u in view['troops'] if u['id']==reserve['id']);drop=view['reserveDropArea']
    c.pointer('begin',deployed);c.pointer('move',drop);time.sleep(.1);c.pointer('end',drop);time.sleep(.2)
    assert next(u for u in c.state()['units'] if u['id']==reserve['id'])['lane']==-1
    v.capture('09-input-drag-recall')
    (v.OUT/'player-drag.json').write_text(json.dumps({'passed':True,'input':'shared pointer','state':c.state(),'view':c.call('get_view')},ensure_ascii=False,indent=2),encoding='utf8')
    print('PLAYER_DRAG_CANCEL_DEPLOY_RECALL_PASS',flush=True)

if __name__=='__main__':main()
