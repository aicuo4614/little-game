"""Validate catalog identity, group coverage and retrieval invariants."""
import json,pathlib
from build_library import CATALOG
from query import search

def main():
    rows=json.loads((CATALOG/'effects.json').read_text(encoding='utf-8'))
    groups=json.loads((CATALOG/'groups.json').read_text(encoding='utf-8'))
    ids=[r['id'] for r in rows];assert len(ids)==len(set(ids)),'Duplicate effect IDs'
    assert len({g['id'] for g in groups})==len(groups),'Duplicate group IDs'
    collections={r.get('sourceCollection') for r in rows if r['pack']=='super-magic-1.8'}
    assert len(collections)==24 and None not in collections,'All Super Magic entries must retain their source theme'
    members=[i for g in groups for i in g['effectIds']]
    assert sorted(members)==sorted(ids),'Group membership must cover each effect once'
    for group in groups:
        assert group.get('visualReview')=='representatives-reviewed',group['id']
        review=group['review'];assert pathlib.Path(review['evidence']).is_file(),group['id']
        assert set(review['observedIds']).issubset(group['effectIds']),group['id']
    for row in rows:
        assert len(row['sourceSha256'])==64 and len(row['sourceGuid'])==32,row['id']
        assert row['pack'] in row['id'] and row['sourcePath'].startswith('Assets/'),row['id']
        assert row['evidence']['mobileValidation']!='passed' or row.get('mobileEvidence'),row['id']
        if row['evidence']['visualReview']=='reviewed':assert row.get('review'),row['id']
        if row.get('previewStrip'):assert pathlib.Path(row['previewStrip']).is_file(),row['id']
        if row['observation'].get('missingScripts',0):assert row.get('selectionStatus') in ('needs-adaptation','preview-blocked'),row['id']
    result=search('Prick',pack='sword-pro-3.0',limit=100)
    assert result['total']==5,result
    assert all('Prick' in e['name'] for e in result['items'])
    result=search('水系 命中',limit=100)
    assert result['total']>0
    assert all('water' in e['themes'] or e.get('sourceCollection')=='Water' for e in result['items'])
    assert not search('__NO_SUCH_VISUAL_8f772__')['items']
    selected=search('水系 环斩',limit=100)
    assert any(e['name']=='Water Sword Slash' for e in selected['items'])
    assert all(e['name']!='Water Sword Slash' for e in search('海浪',limit=100)['items']),'Contraindications must not become positive retrieval tags'
    assert not any(e.get('role')=='reference' for e in search('',limit=100)['items'])
    print(json.dumps({'effects':len(rows),'groups':len(groups),'coverage':'complete','identity':'unique','retrieval':'passed'},ensure_ascii=False))

if __name__=='__main__':main()
