"""Usage: python -I -X utf8 reasy_names_all.py out/reasy_join.json out/reasy_names_all.json

Rename every EFX field, not only the unknown ones, to its REasy name. Output has the same "renames" shape as
reasy_names.py, so reasy_apply.py and reasy_apply_data.py take it unchanged.

Rules:
- RE4 and MHWilds must give the same name; a field where they differ goes to "conflicts".
- A field matches when one REasy field sits at the same offset and size, when a REasy f32x2 / i32x2 covers it
  (S / R for a range, X / Y for a vector), or when REasy component fields (.x .y .z .w .s .r .min .max .rgba)
  together cover it exactly.
- REasy component suffixes become name suffixes (X, Y, Z, W, S, R, G, B, A, Min, Max), [n] becomes X / Y / Z / W.
- The leaf name is used; the full REasy path only when two fields of one class would get the same leaf.
- Skipped: union names with '_', types whose fixed size differs from REasy, BitSet fields, ShaderSettings classes,
  and any rename whose new name already belongs to another, unrenamed field ("collide").
- REasy spells TypePolygon's blend header "belndTypeParams"; the name is taken as "blendTypeParams".

After applying, check classes where an old name is reused as a new name (A -> B, C -> A): code outside the class
still compiles against the reused name, so the compiler cannot find those references."""
import json,sys,re,collections,os
JOIN, OUT = sys.argv[1], sys.argv[2]
d=json.load(open(JOIN,encoding='utf-8'))
norm=lambda n: re.sub(r'[^a-z0-9]','',n.lower())
COMP=re.compile(r'\.(x|y|z|w|s|r|min|max|start|span|center|spread|rgba)$')
COMPSUF=re.compile(r'\.(x|y|z|w|s|r|g|b|a|min|max)$')
SUF={'x':'X','y':'Y','z':'Z','w':'W','s':'S','r':'R','g':'G','b':'B','a':'A','min':'Min','max':'Max'}
IDX={'0':'X','1':'Y','2':'Z','3':'W'}
def pas(s):
    s=s.replace('belnd','blend')
    s=re.sub(r'\[(\d)\]', lambda m: IDX.get(m.group(1), m.group(1)), s)
    return ''.join(p[:1].upper()+p[1:] for p in re.split(r'[.\[\]]+',s) if p)
def leaf(path):
    path=COMP.sub('',path)
    return path.split('.')[-1]
def proposal(f):
    hits=f['reasy']; at,size=f['at'],f['size']
    if not hits: return None
    if len(hits)==1:
        h=hits[0]
        if h['at']==at and h.get('size')==size:
            m=COMPSUF.search(h['name'])
            return (h['name'][:m.start()], SUF[m.group(1)]) if m else (h['name'], '')
        if h['type'] in ('f32x2','i32x2') and size==4 and at in (h['at'],h['at']+4):
            first = at==h['at']
            vec = re.search(r'[XY]$', f['name']) and not re.search(r'[SR]$', f['name'])
            return h['name'], ('X' if first else 'Y') if vec else ('S' if first else 'R')
        return None
    bases={COMP.sub('',h['name']) for h in hits}
    if len(bases)==1 and all(COMP.search(h['name']) for h in hits) and sum(h.get('size',0) for h in hits)==size and min(h['at'] for h in hits)==at:
        return bases.pop(), ''
    return None
SKIP_CLS={'EFXAttributeShaderSettings','EFXAttributeShaderSettingsExpression'}
props=collections.defaultdict(dict); fields_of=collections.defaultdict(set)
for g in ('RE4','MHWilds'):
  for r in d[g]:
    for f in r['fields']: fields_of[r['cls']].add(f['name'])
    for f in r['fields']:
      if f.get('at') is None or f['type']=='BitSet': continue
      if r['cls'] in SKIP_CLS: continue
      if r['reasy_size'] is not None and r['cs_fixed'] is not None and r['cs_fixed']!=r['reasy_size']: continue
      p=proposal(f)
      if p: props[(r['cls'],f['name'])][g]=p
renames=[]; conflicts=[]
by_cls=collections.defaultdict(list)
for (c,o),v in props.items(): by_cls[c].append((o,v))
for c,items in by_cls.items():
    # leaf names; full path when two fields of the class would get the same leaf
    def nm(path,suf,full=False): return pas(COMP.sub('',path) if full else leaf(path))+suf
    leafs=collections.Counter()
    chosen={}
    for o,v in items:
        if any('_' in leaf(p) for p,s in v.values()): continue
        names={nm(p,s) for p,s in v.values()}
        if len(names)>1: conflicts.append((c,o,v)); continue
        chosen[o]=v
    cnt=collections.Counter(nm(*list(v.values())[0]) for v in chosen.values())
    for o,v in chosen.items():
        p,s=list(v.values())[0]
        new=nm(p,s, full=cnt[nm(p,s)]>1)
        if norm(new)==norm(o): continue
        renames.append({'cls':c,'old':o,'new':new,'from':'/'.join(v),'path':p+(('#'+s) if s else '')})
dup=collections.Counter((r['cls'],r['new']) for r in renames)
renames=[r for r in renames if dup[(r['cls'],r['new'])]==1]
# collisions with an existing, unrenamed member name
for c in by_cls:
    olds={r['old'] for r in renames if r['cls']==c}
    for r in [r for r in renames if r['cls']==c]:
        if r['new'] in fields_of[c]-olds: r['collide']=True
json.dump({'renames':renames,'conflicts':[{'cls':c,'old':o,'by':v} for c,o,v in conflicts]},open(OUT,'w',encoding='utf-8'),ensure_ascii=False,indent=0)
print('renames',len(renames),'classes',len({r['cls'] for r in renames}),'conflicts skipped',len(conflicts),'collide',sum(1 for r in renames if r.get('collide')))
