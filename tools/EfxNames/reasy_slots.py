"""Name the unknown slots of Expression attributes from REasy's solver slot lists.

An Expression attribute is a bit set, one ExpressionAssignType per slot, then the solvers. Its bit set is a class
instance, so the offset join (reasy_join.py) cannot place the slots; here they are matched by position instead.
A class is used only when its ExpressionAssignType count equals REasy's slot count for that game. A field gets a
name when it is still unknown and every game that reads it (RE4, MHWilds) gives the same name.

Usage: python -I -X utf8 reasy_slots.py <REasy checkout> [<cs dump>] [<out json>]
Output has the shape of reasy_names.json, so reasy_apply.py can apply it.
"""
import collections, json, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
REASY = sys.argv[1]
CS = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, 'out', 'cs_post.json')
OUT = sys.argv[3] if len(sys.argv) > 3 else os.path.join(HERE, 'out', 'reasy_slots.json')
VERSIONS = {'RE4': 3539837, 'MHWilds': 5571972}
UNK = re.compile(r'unk|ukn|^field_?\d|reserved|^pad', re.I)

items = json.load(open(os.path.join(REASY, 'resources', 'data', 'efx', 'items.json'), encoding='utf-8'))['items']
cs = json.load(open(CS, encoding='utf-8'))


def pascal(text):
    return ''.join(p[:1].upper() + p[1:] for p in re.split(r'[.\[\]_]+', text) if p)


def slot_names(slots):
    lasts = [s.split('.')[-1] for s in slots]
    # The last path segment, unless two slots share it; then the whole path without the item prefix.
    return [pascal(last) if lasts.count(last) == 1 else pascal('.'.join(s.split('.')[1:]) or s)
            for s, last in zip(slots, lasts)]


votes = collections.defaultdict(dict)   # (cls, old) -> {game: new}
retype = {}                             # (cls, old) -> C# type name for reasy_apply.py
skipped = []
for game, version in VERSIONS.items():
    for row in cs[game]:
        spec = next((s for s in items.get(row['kind'], {}).values() if version in s['versions']), None)
        solvers = next((e for e in (spec or {}).get('extras', []) if e.get('kind') == 'solvers'), None)
        if not solvers:
            continue
        # Slots are the ExpressionAssignType fields before the solver list; a material expression's flags word
        # after the list is sometimes declared with the same type.
        head = row['fields']
        cut = next((i for i, (_, kind) in enumerate(head) if kind == 'EFXExpressionList'), len(head))
        ours = [name for name, kind in head[:cut] if kind == 'ExpressionAssignType']
        slots = solvers['slots']
        if len(ours) != len(slots):
            skipped.append({'game': game, 'kind': row['kind'], 'cls': row['cls'], 'ours': len(ours), 'reasy': len(slots)})
            continue
        taken = {name for name, _ in row['fields']}
        for old, new in zip(ours, slot_names(slots)):
            if UNK.search(old):
                votes[(row['cls'], old)][game] = new if new not in taken else None
        # REasy MaterialParameterExpressionFlags: the u32 right after the solver list of a material expression.
        has_flags = any(e.get('struct') == 'MaterialParameterExpressionFlags' for e in spec.get('extras', []))
        after = head[cut + 1] if cut + 1 < len(head) else None
        if has_flags and after and after[1] == 'ExpressionAssignType' and UNK.search(after[0]) and 'MaterialFlags' not in taken:
            votes[(row['cls'], after[0])][game] = 'MaterialFlags'
            retype[(row['cls'], after[0])] = 'UInt32'

renames, conflicts = [], []
for (cls, old), by_game in sorted(votes.items()):
    names = set(by_game.values())
    if len(names) == 1 and None not in names:
        renames.append({'cls': cls, 'old': old, 'new': names.pop(), 'type': retype.get((cls, old)),
                        'from': '+'.join(sorted(by_game))})
    else:
        conflicts.append({'cls': cls, 'old': old, 'by_game': by_game})

# Two unknown fields of one class must not receive the same name.
seen = collections.Counter((r['cls'], r['new']) for r in renames)
dupes = [r for r in renames if seen[(r['cls'], r['new'])] > 1]
renames = [r for r in renames if seen[(r['cls'], r['new'])] == 1]
conflicts += [{'cls': r['cls'], 'old': r['old'], 'by_game': {'duplicate': r['new']}} for r in dupes]

with open(OUT, 'w', encoding='utf-8') as f:
    json.dump({'renames': renames, 'conflicts': conflicts, 'count_mismatch': skipped}, f, ensure_ascii=False, indent=1)
print(f'renames {len(renames)}, conflicts {len(conflicts)}, classes with a different slot count {len(skipped)}')
