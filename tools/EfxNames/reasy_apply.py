"""Apply out/reasy_names.json to the C# EFX classes: rename each field inside its class body (declaration,
nameof and other uses) and switch its type where REasy gives a plain f32/i32/u32 for an untyped field.
Renames go through a placeholder so chains (A -> B, B -> C) stay apart. Entries marked "collide" are skipped.
References outside the class body are left for the compiler to report. A field named like its own type
(`Repeat Repeat`) has the type token renamed too and needs a hand fix."""
import collections, glob, json, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..'))
NAMES = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, 'out', 'reasy_names.json')
KEYWORD = {'Single': 'float', 'Int32': 'int', 'UInt32': 'uint'}
renames = json.load(open(NAMES, encoding='utf-8'))['renames']
by_cls = collections.defaultdict(list)
for r in renames:
    by_cls[r['cls']].append(r)
files = glob.glob(os.path.join(REPO, 'VfxStudio.Core', 'Formats', 'EFX', '*.cs'))


def body_span(text, cls):
    m = re.search(r'class\s+' + cls + r'\b[^{]*\{', text)
    if not m:
        return None
    depth, i = 1, m.end()
    while depth:
        c = text[i]
        depth += c == '{'
        depth -= c == '}'
        i += 1
    return m.end(), i - 1


def code_sub(body, old, new):
    # Only the code part of each line; comments keep the old name.
    pat = re.compile(r'(?<![\w])' + re.escape(old) + r'\b')
    out = []
    for line in body.split('\n'):
        cut = line.find('//')
        code, rest = (line, '') if cut < 0 else (line[:cut], line[cut:])
        out.append(pat.sub(new, code) + rest)
    return '\n'.join(out)


done = 0
for path in files:
    with open(path, encoding='utf-8-sig', newline='') as f:
        text = f.read()
    bom = open(path, 'rb').read(3) == b'\xef\xbb\xbf'
    changed = False
    for cls, items in by_cls.items():
        span = body_span(text, cls)
        if not span:
            continue
        a, b = span
        body = text[a:b]
        items = [r for r in items if not r.get('collide')]
        for i, r in enumerate(items):
            mark = '__RN' + str(i) + '__'
            new_body = re.sub(r'(?<![\w.])' + re.escape(r['old']) + r'\b', mark, body)
            new_body = re.sub(r'(?<=[\w)])\.' + re.escape(r['old']) + r'\b', '.' + mark, new_body)
            if new_body == body:
                print('not found', cls, r['old'])
                continue
            body = new_body
        for i, r in enumerate(items):
            mark = '__RN' + str(i) + '__'
            if mark not in body:
                continue
            body = body.replace(mark, r['new'])
            if r.get('type'):
                body, n = re.subn(r'(public\s+)(\w+)(\s+' + re.escape(r['new']) + r'\s*[;=])',
                                  lambda m: m.group(1) + KEYWORD[r['type']] + m.group(3), body)
                if n != 1:
                    print('type not set', cls, r['new'], n)
            done += 1
        text = text[:a] + body + text[b:]
        changed = True
    if changed:
        with open(path, 'w', encoding='utf-8-sig' if bom else 'utf-8', newline='') as f:
            f.write(text)
print('renamed', done)
