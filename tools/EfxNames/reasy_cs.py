"""Print C# field declarations for one REasy EFX layout (fixed part only), for new or rewritten C# classes.

Usage: python -I -X utf8 reasy_cs.py <REasy checkout> <item or struct name> <version number>

Mapping: u32 holding r/g/b/a bytes -> via.Color; x.s + x.r and f32x2 -> via.Range (i32 -> via.RangeI);
x.x/.y/.z -> Vector3 (x.x/.y -> Vector2); other u32/i32/f32 -> uint/int/float. A field is named after the last
segment of REasy's path, or the whole path when that segment is taken. Bit groups go into a doc comment.
"""
import json, os, re, sys

REASY, NAME, VERSION = sys.argv[1], sys.argv[2], int(sys.argv[3])
data = json.load(open(os.path.join(REASY, 'resources', 'data', 'efx', 'items.json'), encoding='utf-8'))
spec = next(s for table in (data['items'], data['structs']) for s in table.get(NAME, {}).values()
            if VERSION in s['versions'])
PRIM = {'u32': 'uint', 'i32': 'int', 'f32': 'float', 'u16': 'ushort', 'i16': 'short', 'u8': 'byte', 'i8': 'sbyte'}


def pascal(path):
    return ''.join(p[:1].upper() + p[1:] for p in re.split(r'[.\[\]_]+', path) if p)


fields = spec['fields']
groups, i = [], 0
while i < len(fields):
    f = fields[i]
    name = f['name']
    m = re.match(r'(.*)\.(s|x)$', name)
    if m:
        base = m.group(1)
        tail = ['r'] if m.group(2) == 's' else ['y', 'z']
        run = [f]
        for t in tail:
            nxt = fields[i + len(run)] if i + len(run) < len(fields) else None
            if nxt and nxt['name'] == f'{base}.{t}' and nxt['type'] == f['type']:
                run.append(nxt)
            else:
                break
        if m.group(2) == 's' and len(run) == 2:
            groups.append((base, 'via.RangeI' if f['type'] == 'i32' else 'via.Range', None))
            i += 2
            continue
        if m.group(2) == 'x' and len(run) >= 2 and f['type'] == 'f32':
            groups.append((base, 'Vector3' if len(run) == 3 else 'Vector2', None))
            i += len(run)
            continue
    if f['type'] in ('f32x2', 'i32x2'):
        groups.append((name, 'via.Range' if f['type'] == 'f32x2' else 'via.RangeI', None))
    elif f.get('bits') and all(re.search(r'\.[rgba]$', b[2]) for b in f['bits']):
        groups.append((re.sub(r'\.rgba$', '', name), 'via.Color', None))
    else:
        groups.append((name, PRIM.get(f['type'], f['type']), f.get('bits')))
    i += 1

lasts = [re.split(r'[.\]]', n.rstrip(']'))[-1] for n, _, _ in groups]
for (path, ctype, bits), last in zip(groups, lasts):
    member = pascal(last) if lasts.count(last) == 1 else pascal(path)
    if bits:
        text = ', '.join(f'{s}' + (f'–{s + w - 1}' if w > 1 else '') + f' {n.split(".")[-1]}'
                         for s, w, n in bits if not re.search(r'unused', n))
        print(f'    /// <summary>REasy {path}: bits {text}.</summary>')
    print(f'    public {ctype} {member};')
print(f'    // fixed size {spec["size"]}; extras: ' + json.dumps(spec.get('extras', []))[:400])
