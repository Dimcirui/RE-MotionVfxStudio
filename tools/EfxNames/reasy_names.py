"""Turn reasy_join.json into a rename table for unknown-named C# EFX fields.

A field gets a name only when REasy's fields cover exactly its bytes: one field with the same offset and size,
or several components of one value (.x/.y/.z/.w, .s/.r, .min/.max) that together fill it. Each C# field is one
member shared by every version. Names are taken only from RE4 and MHWilds, the two versions whose C# layout the
corpus gate checks byte for byte; elsewhere our offsets are unchecked, so those versions only show up in 'others'.

Usage: python -I -X utf8 reasy_names.py [<join json>] [<out json>]
"""
import collections, glob, json, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
JOIN = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, 'out', 'reasy_join.json')
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, 'out', 'reasy_names.json')
VERSION_ORDER = ['RE4', 'MHWilds', 'Pragmata', 'RE8', 'RERT', 'RE3', 'DMC5', 'RE2']
TRUSTED = ('RE4', 'MHWilds')
COMPONENT = re.compile(r'\.(x|y|z|w|s|r|min|max|start|span|center|spread)$')
TYPE_FOR = {'f32': 'Single', 'i32': 'Int32', 'u32': 'UInt32'}


def pascal(path):
    path = re.sub(r'\.rgba$', '', path)
    return ''.join(p[:1].upper() + p[1:] for p in re.split(r'[.\[\]_]+', path) if p)


def proposal(field):
    hits = field['reasy']
    at, size = field['at'], field['size']
    if not hits:
        return None
    if len(hits) == 1:
        h = hits[0]
        if h['at'] == at and h.get('size') == size:
            return pascal(h['name']), h
        # A two-element value (f32x2 / i32x2, REasy's ranges) split over two 4-byte C# fields.
        if h['type'] in ('f32x2', 'i32x2') and size == 4 and at in (h['at'], h['at'] + 4):
            return pascal(h['name']) + ('S' if at == h['at'] else 'R'), {**h, 'type': h['type'][:3]}
        return None
    bases = {COMPONENT.sub('', h['name']) for h in hits}
    covered = sum(h.get('size', 0) for h in hits)
    if (len(bases) == 1 and all(COMPONENT.search(h['name']) for h in hits) and covered == size
            and min(h['at'] for h in hits) == at):
        return pascal(bases.pop()), None
    return None


join = json.load(open(JOIN, encoding='utf-8'))

# Offsets after an RszConditional field depend on the data, so fields from there on get no name.
after_conditional = collections.defaultdict(set)
for path in glob.glob(os.path.join(HERE, '..', '..', 'VfxStudio.Core', 'Formats', 'EFX', '*.cs')):
    src = open(path, encoding='utf-8-sig').read()
    for m in re.finditer(r'class\s+(\w+)\b[^{]*\{', src):
        i, depth = m.end(), 1
        while depth:
            depth += (src[i] == '{') - (src[i] == '}')
            i += 1
        body = src[m.end():i]
        k = body.find('RszConditional')
        if k >= 0:
            after_conditional[m.group(1)] |= set(re.findall(r'public\s+[\w.<>\[\]?]+\s+(\w+)\s*[;=]', body[k:]))
props = collections.defaultdict(list)  # (cls, field) -> [(game, name, type, hit)]
existing = collections.defaultdict(set)
for game in VERSION_ORDER:
    for row in join.get(game, []):
        for f in row['fields']:
            existing[row['cls']].add(f['name'])
        for f in row['fields']:
            if not f.get('unknown') or f.get('at') is None or f['name'] in after_conditional[row['cls']]:
                continue
            p = proposal(f)
            if p:
                name, hit = p
                base = re.sub(r'(Expression|Clip|DelayFrame)$', '', row['kind'])
                if name.startswith(base) and len(name) > len(base):
                    name = name[len(base):]
                new_type = None
                if hit and f['type'] in ('UndeterminedFieldType', 'UInt32', 'Int32') and hit['type'] in TYPE_FOR \
                        and not hit.get('bits') and TYPE_FOR[hit['type']] != f['type']:
                    new_type = TYPE_FOR[hit['type']]
                props[(row['cls'], f['name'])].append(
                    {'game': game, 'name': name, 'type': new_type, 'kind': row['kind'], 'at': f['at'],
                     'bits': hit.get('bits') if hit else None, 'enum': (hit.get('enum') or
                                                                      next(iter((hit.get('enums') or {}).values()), None)) if hit else None})

norm = lambda n: re.sub(r'[^a-z0-9]', '', n.lower())
renames, conflicts, misaligned = [], [], []
for cls in sorted({c for c, _ in props}):
    taken = set(existing[cls])
    for (c, old), plist in sorted(props.items()):
        if c != cls:
            continue
        names = {p['name'] for p in plist}
        trusted = [p for p in plist if p['game'] in TRUSTED]
        if not trusted:
            continue
        chosen = trusted[0]
        main = {p['name'] for p in plist if p['game'] in ('RE4', 'MHWilds')}
        if len(main) > 1:
            conflicts.append({'cls': cls, 'old': old, 'kind': chosen['kind'], 'skipped': True,
                              'by_game': {p['game']: p['name'] for p in plist}})
            continue
        new = chosen['name']
        # A name that already belongs to another field, or a component of a value that another field holds,
        # means the two layouts disagree around this offset.
        stem = norm(re.sub(r'(S|R|X|Y|Z|W|Min|Max)$', '', new))
        named = {norm(n) for n in taken}
        if new == cls or norm(new) in named or (stem != norm(new) and stem in named):
            misaligned.append({'cls': cls, 'old': old, 'kind': chosen['kind'], 'name': new, 'from': chosen['game']})
            continue
        taken.add(new)
        entry = {'cls': cls, 'old': old, 'new': new, 'type': chosen['type'], 'from': chosen['game'],
                 'kind': chosen['kind'], 'at': chosen['at'], 'bits': chosen['bits'], 'enum': chosen['enum'],
                 'others': sorted(names - {chosen['name']})}
        renames.append(entry)

# Where RE4 and Wilds put different REasy fields on the same C# member, the Wilds layout of that class is off;
# names that come from Wilds alone are not trusted there either.
shifted = {c['cls'] for c in conflicts}
for r in [r for r in renames if r['cls'] in shifted and r['from'] != 'RE4']:
    renames.remove(r)
    misaligned.append({k: r[k] for k in ('cls', 'old', 'kind', 'from')} | {'name': r['new']})
json.dump({'renames': renames, 'skipped': conflicts, 'misaligned': misaligned}, open(OUT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print(f'renames {len(renames)} in {len({r["cls"] for r in renames})} classes, '
      f'type changes {sum(1 for r in renames if r["type"])}, RE4/Wilds disagree (skipped) {len(conflicts)}, '
      f'misaligned (skipped) {len(misaligned)}, older games disagree {sum(1 for r in renames if r["others"])}')
for c in conflicts:
    print(' ', c['cls'], c['old'], c['by_game'])
