"""Rename field keys in the JSON data that is keyed by RE4 attribute type and field path, following
out/reasy_names.json: FieldSemantics.re4.json and re4-attribute-defaults.json. Text edits inside each type's
object keep the files' layout."""
import collections, json, os, re

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..'))
renames = json.load(open(os.path.join(HERE, 'out', 'reasy_names.json'), encoding='utf-8'))['renames']
cs = json.load(open(os.path.join(HERE, 'out', 'cs_all.json'), encoding='utf-8'))
by_cls = collections.defaultdict(dict)
for r in renames:
    by_cls[r['cls']][r['old']] = r['new']
kinds = {e['kind']: e['cls'] for e in cs['RE4']}


def block(text, kind):
    m = re.search(r'"' + re.escape(kind) + r'"\s*:\s*\{', text)
    if not m:
        return None
    depth, i, in_str = 1, m.end(), False
    while depth:
        c = text[i]
        if c == '"' and text[i - 1] != chr(92):
            in_str = not in_str
        elif not in_str:
            depth += (c == '{') - (c == '}')
        i += 1
    return m.end(), i - 1


for rel in ('VfxStudio.LiveEditor/FieldSemantics.re4.json', 'VfxStudio.Re4Render/Data/re4-attribute-defaults.json'):
    path = os.path.join(REPO, rel)
    raw = open(path, 'rb').read()
    bom = raw.startswith(b'\xef\xbb\xbf')
    text = raw.decode('utf-8-sig')
    count = 0
    for kind, cls in kinds.items():
        names = by_cls.get(cls)
        if not names:
            continue
        span = block(text, kind)
        if not span:
            continue
        a, b = span
        body = text[a:b]
        for old, new in names.items():
            body, n = re.subn(r'"' + re.escape(old) + r'((?:\.[^"]*)?)"(\s*:)', '"' + new + r'\1"\2', body)
            count += n
        text = text[:a] + body + text[b:]
    json.loads(text)
    open(path, 'wb').write((b'\xef\xbb\xbf' if bom else b'') + text.encode('utf-8'))
    print(rel, count)
