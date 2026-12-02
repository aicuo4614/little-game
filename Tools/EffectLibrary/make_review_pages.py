"""Compact, labelled review sheets, with a machine-readable manifest of exact evidence IDs."""
import json,math,pathlib
from PIL import Image,ImageDraw,ImageFont
from build_library import CATALOG,VAULT,dump
from make_atlas import save_evidence

def main():
    groups=[g for g in json.loads((CATALOG/'groups.json').read_text(encoding='utf-8')) if g['pack']=='super-magic-1.8' and g.get('visualEvidence')]
    out=VAULT/'review-pages';out.mkdir(exist_ok=True)
    pages=[]
    for start in range(0,len(groups),4):
        chunk=groups[start:start+4];images=[]
        for group in chunk:
            im=Image.open(group['visualEvidence']['representativeTimeAtlas']).convert('RGB');im=im.resize((720,round(im.height*.75)));images.append(im)
        canvas=Image.new('RGB',(720,sum(im.height for im in images)+24),'#202735');draw=ImageDraw.Draw(canvas);draw.text((6,5),'Review page '+str(len(pages))+' | order top to bottom | representatives only',fill='white')
        y=24
        for im in images:canvas.paste(im,(0,y));y+=im.height
        path=save_evidence(canvas,out,'page-'+str(len(pages)).zfill(2))
        pages.append({'page':len(pages),'image':path,'groups':[{'id':g['id'],'representativeIds':g['visualEvidence']['representativeIds'],'evidence':g['visualEvidence']['representativeTimeAtlas']} for g in chunk]})
    dump(CATALOG/'review-pages.json',pages)
    print(json.dumps({'pages':len(pages),'groups':len(groups)},ensure_ascii=False))
if __name__=='__main__':main()
