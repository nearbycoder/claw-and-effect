"""The numbered collection, shared by the Blender library and the game."""
import json
import collections
import os

def toy(key, name, rank, blurb):
    if key in assets:
        raise ValueError("Duplicate mesh " + key)
    start(key)
    collection.append((key, name, rank, blurb))

def write_catalog(records,folder):
    if len(records)!=6 or len(set(map(len,records)))!=1:
        raise ValueError("Uneven cabinets: " + str(list(map(len,records))))
    specs=[row for room in records for row in room]
    icons="capsule coin ticket bag book settings camera magnet clasp timer trophy badge".split()
    for col in (0,1,3):
        duplicates=[name for name,n in collections.Counter(row[col] for row in specs).items() if n>1]
        assert not duplicates, duplicates
    for row in specs:
        assert 0<=row[2]<=5 and len(row[1])<=19, row
    def encode(title,items,columns=6,datatype="string"):
        lines=["        public static readonly "+datatype+"[] "+title+"={"]
        for i in range(0,len(items),columns):
            lines.append("            "+",".join(json.dumps(v,ensure_ascii=False) for v in items[i:i+columns])+",")
        return "\n".join(lines+["        };"])
    rows=[
        "// Generated from the Blender toy descriptions by Tools/sculpt.",
        "namespace PlushPanic",
        "{",
        "    public static partial class Catalog",
        "    {",
        "        public const int Slots="+str(len(records[0]))+";",
        encode("Models",[r[0] for r in specs]+icons),
        encode("Names",[r[1] for r in specs]+["Star Capsule"],5),
        encode("Ranks",[r[2] for r in specs]+[0],25,"byte"),
        encode("Notes",[r[3] for r in specs]+["A little surprise tucked inside a star."],1),
        "    }",
        "}",""
    ]
    with open(os.path.join(folder,"Assets","Scripts","Collection.g.cs"),"w",encoding="utf-8") as out:
        out.write("\n".join(rows))

def load_toys(filename):
    path=os.path.join(ROOT,"Art","toys",filename+".py")
    with open(path,encoding='utf-8') as f:
        exec(compile(f.read(),path,'exec'),globals())

def assemble():
    global collection
    load_toys("originals")
    load_toys("stitches")
    for i,filename in enumerate(("cotton","sugar","tide","moss","space","dream")):
        collection=signatures[i]
        load_toys(filename)
    for cabinet in signatures:
        assert len(cabinet)==50, len(cabinet)
        sizes=collections.Counter(spec[2] for spec in cabinet)
        assert sizes[0]>=10 and sizes[5]>=4 and len(sizes)==6, sizes
        for key,_,_,_ in cabinet:
            if not any(ob.data.materials[0]['mask']==1 for ob in assets[key].objects):
                raise ValueError(key+" has no dyed panels")
    return [row[0] for group in signatures for row in group]
