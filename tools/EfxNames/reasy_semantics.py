"""Write VfxStudio.LiveEditor/FieldSemantics.reasy.json: REasy's bit names and enum values for RE4 fields.

For each RE4 attribute type, a C# field gets an entry when one REasy field covers exactly its bytes and REasy
gives that field bit groups or an enum. Bit groups become a "bits" block (exclusive groups get their enum member
names as options); an enum becomes a help line listing its values. FieldSemantics.re4.json, read from re4.exe,
stays first: the loader fills only what it leaves empty.

Usage: python -I -X utf8 reasy_semantics.py <REasy checkout>
Inputs: out/reasy_join.json (reasy_join.py), out/reasy_names.json (reasy_names.py).
"""
import json, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..'))
REASY = sys.argv[1]
VERSION = 3539837
OUT = os.path.join(REPO, 'VfxStudio.LiveEditor', 'FieldSemantics.reasy.json')
MAX_OPTION_WIDTH = 6


def load(path):
    with open(path, encoding='utf-8') as f:
        return json.load(f)


join = load(os.path.join(HERE, 'out', 'reasy_join.json'))['RE4']
renamed = {(r['cls'], r['old']): r['new'] for r in load(os.path.join(HERE, 'out', 'reasy_names.json'))['renames']}
efx_enums = load(os.path.join(REASY, 'resources', 'data', 'efx', 'enums.json'))['enums']
game_enums = load(os.path.join(REASY, 'resources', 'data', 'enums', 're4_enums.json'))


def members(enum):
    for spec in efx_enums.get(enum, {}).values():
        if VERSION in spec['versions']:
            return spec['members']
    return game_enums.get(enum)


def short(enum):
    return enum.split('.')[-1]


def bit_label(shift, width, name):
    where = f'位 {shift}' if width == 1 else f'位 {shift}–{shift + width - 1}'
    return f'{where}：{name}'


def bits_block(hit):
    enums = hit.get('enums') or {}
    groups = []
    for shift, width, name in hit['bits']:
        if re.match(r'unused|reserved|pad', name, re.I):
            continue
        group = {'shift': shift, 'width': width, 'label': bit_label(shift, width, name)}
        enum = enums.get(name)
        values = members(enum) if enum else None
        if values and width > 1 and width <= MAX_OPTION_WIDTH:
            by_value = {m['value']: m['name'] for m in values}
            count = 1 << width
            if all(0 <= v < count for v in by_value):
                top = max(by_value) + 1
                group['options'] = [by_value.get(v, f'{v}') for v in range(top)]
        elif values:
            group['label'] += '（' + '、'.join(f"{m['value']} {m['name']}" for m in values) + '）'
        groups.append(group)
    return {'summary': f"REasy：{hit['name']}", 'groups': groups} if groups else None


attributes = {}
for row in join:
    for f in row['fields']:
        if f.get('at') is None or len(f['reasy']) != 1:
            continue
        hit = f['reasy'][0]
        if hit['at'] != f['at'] or hit.get('size') != f['size']:
            continue
        path = renamed.get((row['cls'], f['name']), f['name'])
        entry = {}
        # Colours are split into r/g/b/a bytes; the colour editor already shows those.
        if hit.get('bits') and not all(re.search(r'\.[rgba]$', b[2]) for b in hit['bits']):
            block = bits_block(hit)
            if block:
                entry['bits'] = block
        if hit.get('enum') and (values := members(hit['enum'])):
            entry['help'] = f"取值（REasy {short(hit['enum'])}）：" + '、'.join(f"{m['value']} {m['name']}" for m in values)
        if entry:
            attributes.setdefault(row['kind'], {})[path] = entry

doc = {
    '_comment': 'RE4（EFX 3539837）字段的位名与枚举值，由 tools/EfxNames/reasy_semantics.py 从 REasy '
                '（https://github.com/seifhassine/REasy，MIT，Copyright (c) 2025 Battlezone）的 '
                'resources/data/efx 生成。FieldSemantics.re4.json 优先，本文件只补它没写的部分。',
    'attributes': attributes,
}
with open(OUT, 'w', encoding='utf-8', newline='\n') as f:
    json.dump(doc, f, ensure_ascii=False, indent=1)
    f.write('\n')
print(OUT, sum(len(v) for v in attributes.values()), 'fields in', len(attributes), 'types')
