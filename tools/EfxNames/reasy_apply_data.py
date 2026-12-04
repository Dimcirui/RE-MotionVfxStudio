"""Usage: python -I -X utf8 reasy_apply_data.py [<names json>] [<cs dump>]

Rename fields in the JSON data that is keyed by RE4 attribute type and field path, following
out/reasy_names.json: FieldSemantics.re4.json, FieldSemantics.reasy.json and re4-attribute-defaults.json. Keys and
"field" values (the field a condition reads) are renamed. Text edits inside each type's object keep the files' layout."""
import collections, json, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..'))
NAMES = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, 'out', 'reasy_names.json')
CS = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, 'out', 'cs_all.json')
renames = json.load(open(NAMES, encoding='utf-8'))['renames']
cs = json.load(open(CS, encoding='utf-8'))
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


for rel in ('VfxStudio.LiveEditor/FieldSemantics.re4.json', 'VfxStudio.LiveEditor/FieldSemantics.reasy.json',
            'VfxStudio.Re4Render/Data/re4-attribute-defaults.json'):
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
        # Two phases (old -> placeholder -> new) keep chains such as A -> B, B -> C apart. Keys are field paths
        # ("Name" or "Name.sub"); a "field" value names the field that a condition reads.
        for i, old in enumerate(names):
            mark = '\x00' + str(i) + '\x00'
            body, n = re.subn(r'"' + re.escape(old) + r'((?:\.[^"]*)?)"(\s*:)', lambda m: '"' + mark + m.group(1) + '"' + m.group(2), body)
            body, k = re.subn(r'("field"\s*:\s*)"' + re.escape(old) + r'"', lambda m: m.group(1) + '"' + mark + '"', body)
            count += n + k
        for i, new in enumerate(names.values()):
            body = body.replace('\x00' + str(i) + '\x00', new)
        text = text[:a] + body + text[b:]
    json.loads(text)
    open(path, 'wb').write((b'\xef\xbb\xbf' if bom else b'') + text.encode('utf-8'))
    print(rel, count)
