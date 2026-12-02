"""Evidence atlases. Labels retain EffectIds; timestamps are explicit."""
import collections,json,pathlib,hashlib,io
from PIL import Image,ImageDraw,ImageFont
from build_library import CATALOG,VAULT,dump

def save_evidence(image,out,stem):
    buffer=io.BytesIO();image.save(buffer,format='PNG');data=buffer.getvalue()
    path=out/(stem+'-'+hashlib.sha256(data).hexdigest()[:12]+'.png')
    if not path.exists():path.write_bytes(data)
    return str(path)

def main():
    rows=json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'))
    groups=json.loads((CATALOG/'groups.json').read_text(encoding='utf-8'))
    byid={e['id']:e for e in rows};out=VAULT/'atlases';out.mkdir(parents=True,exist_ok=True)
    try:font=ImageFont.truetype('C:/Windows/Fonts/msyh.ttc',14)
    except OSError:font=ImageFont.load_default()
    cards=[]
    for group in groups:
        available=[]
        for eid in group['effectIds']:
            p=VAULT/'previews-linear'/eid/'observation.json'
            if not p.exists():p=VAULT/'previews'/eid/'observation.json'
            if p.exists():
                try:obs=json.loads(p.read_text(encoding='utf-8'))
                except json.JSONDecodeError:continue
                byid[eid]['observation']=obs
                byid[eid]['particleSystems']=obs.get('particleSystemCount')
                if obs.get('strip'):
                    byid[eid]['previewStrip']=str(p.parent/'strip.png')
                    available.append(eid)
        if not available:continue
        # Every captured member is represented in peak-frame overviews, not only the nicest sample.
        pages=[]
        for page_index,start in enumerate(range(0,len(available),36)):
            chunk=available[start:start+36];image=Image.new('RGB',(960,((len(chunk)+5)//6)*152+32),'#202735');draw=ImageDraw.Draw(image)
            draw.text((6,5),group['id']+' — sampled peak frames (not necessarily natural lifetime peak)',font=font,fill='white')
            for i,eid in enumerate(chunk):
                e=byid[eid];obs=e['observation'];samples=obs.get('samples',[])
                best=max(range(len(samples)),key=lambda k:samples[k]['visiblePixels']-samples[k]['magentaPixels']*2) if samples else 0
                with Image.open(e['previewStrip']) as strip:frame=strip.crop((best*256,0,(best+1)*256,256)).resize((128,128))
                x=(i%6)*160;y=(i//6)*152+32;image.paste(frame,(x,y))
                draw.text((x,y+128),e['name'][:20],font=font,fill='white')
                draw.text((x+128,y+4),str(start+i),font=font,fill='#ddddaa')
            pages.append(save_evidence(image,out,group['id'].replace('/','__')+f'--{page_index}'))
        # Time strips for distributed representatives make temporal differences inspectable.
        timed=[eid for eid in available if len(byid[eid]['observation'].get('samples',[]))==6]
        if not timed:timed=available
        reps=list(dict.fromkeys([timed[0],timed[len(timed)//2],timed[-1]]))
        image=Image.new('RGB',(960,len(reps)*194+36),'#202735');draw=ImageDraw.Draw(image)
        draw.text((6,3),group['id']+' | t = .05 / .15 / .35 / .70 / 1.4 / 2.8 s',font=font,fill='white')
        for i,eid in enumerate(reps):
            e=byid[eid];y=36+i*194;draw.text((6,y),e['name']+' | '+eid.split('/')[-1],font=font,fill='white')
            with Image.open(e['previewStrip']) as strip:image.paste(strip.resize((960,160)),(0,y+25))
        timepath=save_evidence(image,out,group['id'].replace('/','__')+'--time')
        group['visualEvidence']={'capturedCount':len(available),'totalCount':len(group['effectIds']),'peakAtlases':pages,'representativeTimeAtlas':str(timepath),'representativeIds':reps,'review':'pending'}
        cards.append({'groupId':group['id'],'evidence':group['visualEvidence']})
    dump(CATALOG/'effects.json',rows);dump(CATALOG/'groups.json',groups);dump(CATALOG/'atlas-index.json',cards)
    print('Atlas groups:',len(cards),'captured effects:',sum('observation' in e for e in rows))
if __name__=='__main__':main()
