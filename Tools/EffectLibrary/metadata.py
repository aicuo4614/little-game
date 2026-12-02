"""Normalize only GUID identity bookkeeping in a generated copy, never source assets."""
import re

def canonical_meta(text, canonical_guid):
    if not re.search(r'^<{7,}',text,re.M):return text,None
    blocks=re.findall(r'^<{7,}[^\n]*\n(.*?)^>{7,}[^\n]*(?:\n|$)',text,re.M|re.S)
    if not blocks or any(re.sub(r'^(?:guid: [a-f0-9]{32}|={7,})\s*$', '',block,flags=re.M).strip() for block in blocks):
        raise ValueError('Metadata conflict changes importer data; cannot infer a resolution')
    branches=re.findall(r'^guid:\s*([a-f0-9]{32})',text,re.M)
    if canonical_guid not in branches:raise ValueError('Canonical package identity is absent from metadata branches')
    clean=re.sub(r'^(?:<{7,}[^\n]*|={7,}|>{7,}[^\n]*|guid:\s*[a-f0-9]{32})\n?', '',text,flags=re.M)
    if 'fileFormatVersion: 2\n' not in clean:raise ValueError('Unknown metadata format')
    clean=clean.replace('fileFormatVersion: 2\n','fileFormatVersion: 2\nguid: '+canonical_guid+'\n',1)
    return clean,{'canonicalGuid':canonical_guid,'discardedBranchGuids':[g for g in branches if g!=canonical_guid],'note':'Identity-only conflict normalized in copy; alternate branches are not equivalent aliases'}
