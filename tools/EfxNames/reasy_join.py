"""Join the C# EFX field table with REasy's EFX schema by type id and file offset.

REasy (MIT, Copyright (c) 2025 Battlezone) keeps one layout per attribute type in
resources/data/efx/items.json and names every field. This script places those names on our
fields so that unknown-named fields can be renamed.

Usage: python -I -X utf8 reasy_join.py <REasy checkout> [<cs dump>] [<out json>]
  <cs dump> defaults to out/cs_all.json (CsDump with the versions to compare).
"""
import json, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
REASY = sys.argv[1]
CS = sys.argv[2] if len(sys.argv) > 2 else os.path.join(HERE, 'out', 'cs_all.json')
OUT = sys.argv[3] if len(sys.argv) > 3 else os.path.join(HERE, 'out', 'reasy_join.json')

VERSIONS = {'RE2': 1769669, 'DMC5': 1769672, 'RE3': 2228526, 'RE8': 2621998, 'RERT': 2818689, 'SF6': 3474371,
            'RE4': 3539837, 'MHWilds': 5571972, 'OniWS': 5834247, 'RE9': 5899767, 'Pragmata': 5965300,
            'DD2New': 5965310}
GAME_ENUMS = {'RE2': 're2', 'DMC5': 'dmc5', 'RE3': 're3', 'RE8': 're8', 'RERT': 're2rt', 'SF6': 'sf6', 'RE4': 're4',
              'MHWilds': 'mhws', 'OniWS': 'oniwots', 'RE9': 're9', 'Pragmata': 'pragmata', 'DD2New': 'dd2'}

SZ = dict(Single=4, ExpressionAssignType=4, UInt32=4, CenterSpread=8, Color=4, Range=8, UndeterminedFieldType=4,
          Vector3=12, Int32=4, Boolean=1, MinExtraI=8, Byte=1, Vector2=8, RangeI=8, RotationOrder=4, MinMaxI=8,
          MinMax=8, InnerOuter=8, AxisXYZ=4, LifeType=4, MinMaxExclusiveI=8, StartSpan=8, Int3=12, MinExtra=8,
          CenterSpreadI=8, EmitterColorOperator=4, PlayType=4, PlayOrder=4, AnchorPair=8, AxisType=4,
          PtColorOperator=4, Int16=2, Int4=16, SortType=4, Repeat=4, VelocityType=4, ClampRange=8, Shape2DType=4,
          Shape3DType=4, RotationCorrectType=4, DistortionType=4, PtLifeStatus=4, LuminanceBleedType=4,
          LuminanceBleedSamplingType=4, Finish=4, Vector4=16, VelocityShapeType=4, EffectBoundsType=4,
          NodeBillboardType=4, VelocityEmitType=4, VelocityAttenuationType=4, SolidBodyShapeType=4,
          TerrainSnapType=4, ByteSet=4, ShadowType=4)
TYPE_SIZE = {'u8': 1, 'i8': 1, 'u16': 2, 'i16': 2, 'u32': 4, 'i32': 4, 'f32': 4, 'u64': 8, 'i64': 8, 'f64': 8,
             'f32x2': 8, 'f32x3': 12, 'f32x4': 16, 'i32x4': 16, 'bool': 1}
UNK = re.compile(r'unk|ukn|^field_|reserved|^pad', re.I)


def load(path):
    with open(path, encoding='utf-8') as f:
        return json.load(f)


cs = load(CS)
items = load(os.path.join(REASY, 'resources', 'data', 'efx', 'items.json'))['items']
versions = load(os.path.join(REASY, 'resources', 'data', 'efx', 'versions.json'))['versions']


def item_types(game):
    entry = versions[str(VERSIONS[game])]
    if 'item_types' in entry:
        return entry['item_types']
    enums = load(os.path.join(REASY, 'resources', 'data', 'enums', GAME_ENUMS[game] + '_enums.json'))
    return [m['name'] for m in sorted(enums['via.effect.graph.ItemType'], key=lambda m: m['value'])]


def spec_for(name, version):
    for spec in items.get(name, {}).values():
        if version in spec['versions']:
            return spec
    return None


def type_size(t):
    # REasy writes arrays as <scalar>x<count>, e.g. i32x2 for an int range, u32x8 for a block of words.
    if t in TYPE_SIZE:
        return TYPE_SIZE[t]
    m = re.fullmatch(r'([a-z]+\d+)x(\d+)', t)
    return TYPE_SIZE[m.group(1)] * int(m.group(2)) if m and m.group(1) in TYPE_SIZE else None


def reasy_fields(spec):
    out = []
    for f in spec['fields']:
        size = type_size(f['type'])
        out.append({'at': f['at'], 'size': size, 'type': f['type'], 'name': f.get('name'),
                    'bits': f.get('bits'), 'enum': f.get('enum'), 'enums': f.get('enums')})
    return out


result = {}
for game, entries in cs.items():
    if game not in VERSIONS or not entries:
        continue
    version = VERSIONS[game]
    types = item_types(game)
    rows = []
    for e in entries:
        rname = types[e['id']] if e['id'] < len(types) else None
        spec = spec_for(rname, version) if rname else None
        row = {'id': e['id'], 'kind': e['kind'], 'cls': e['cls'], 'reasy': rname, 'cs_size': e['size'],
               'reasy_size': spec['size'] if spec else None, 'fields': []}
        rf = reasy_fields(spec) if spec else []
        at, fixed = 0, True
        for field in e['fields']:
            name, t = field[0], field[1]
            # CsDump gives the byte length of fields whose size depends on the instance (BitSet).
            size = int(field[2]) if len(field) > 2 else SZ.get(t)
            if size is None or not fixed:
                fixed = False
                row['fields'].append({'name': name, 'type': t, 'at': None})
                continue
            hits = [f for f in rf if f['size'] and f['at'] < at + size and f['at'] + f['size'] > at]
            row['fields'].append({'name': name, 'type': t, 'at': at, 'size': size, 'unknown': bool(UNK.search(name)),
                                  'reasy': [{k: v for k, v in f.items() if v is not None} for f in hits]})
            at += size
        row['cs_fixed'] = at if fixed else None
        rows.append(row)
    result[game] = rows

with open(OUT, 'w', encoding='utf-8') as f:
    json.dump(result, f, ensure_ascii=False, indent=1)

for game, rows in result.items():
    unk = [x for r in rows for x in r['fields'] if x.get('unknown')]
    named = [x for x in unk if x['reasy']]
    mismatch = [r for r in rows if r['reasy_size'] is not None and r['cs_fixed'] is not None
                and r['cs_fixed'] != r['reasy_size']]
    nospec = [r['kind'] for r in rows if r['reasy_size'] is None]
    print(f"{game}: types {len(rows)}, unknown fields {len(unk)}, with REasy name {len(named)}, "
          f"fixed-size mismatch {len(mismatch)}, no REasy layout {len(nospec)}")
