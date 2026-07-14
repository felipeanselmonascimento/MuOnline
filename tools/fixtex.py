import struct, glob, os, re, shutil
KEY=bytes([0xD1,0x73,0x52,0xF6,0xD2,0x9A,0xCB,0x27,0x3E,0xAF,0x59,0x31,0x37,0xB3,0xE7,0xA2])
def mapdec(src):
    out=bytearray(len(src));k=0x5E
    for i,b in enumerate(src):
        out[i]=((b^KEY[i%16])-(k&0xFF))&0xFF; k=(b+0x3D)&0xFF
    return bytes(out)
MU=r"C:/Users/felip/Downloads/Mudream.online (28.05.26)/Mudream.online/Data"
O96=r"C:/Users/felip/Desktop/MuLipex/client-game/Data/Object96"

# indice de TODAS as texturas do Mudream por basename (sem extensao) -> caminho
mudream_tex={}
for root,_,files in os.walk(MU):
    for f in files:
        b,e=os.path.splitext(f)
        if e.lower() in ('.ozj','.ozt','.jpg','.tga','.bmp','.ozb'):
            mudream_tex.setdefault(b.lower(), os.path.join(root,f))
print("texturas no Mudream:",len(mudream_tex))

have={os.path.splitext(h)[0].lower() for h in os.listdir(O96)}

# candidatos de nome de textura de todos os modelos convertidos
cands=set()
pat=re.compile(rb'([A-Za-z][\w\-]{2,30})\.(jpg|tga|bmp)', re.I)
for p in glob.glob("conv_out/*.bmd"):
    d=open(p,'rb').read(); s=struct.unpack_from('<i',d,4)[0]; m=mapdec(d[8:8+s])
    for mt in pat.finditer(m):
        cands.add(mt.group(1).decode('latin1').lower())

copied=[]; nofile=[]
for c in sorted(cands):
    if c in have: continue                 # ja tem no Object96
    if c in mudream_tex:                    # existe no Mudream em outra pasta
        src=mudream_tex[c]
        ext=os.path.splitext(src)[1]
        shutil.copy2(src, os.path.join(O96, c+ext))
        copied.append((c+ext, os.path.relpath(src,MU)))
    else:
        nofile.append(c)                    # provavel fragmento (nao existe arquivo)
print("\nCOPIADAS (faltavam no Object96, achadas no Mudream):")
for name,src in copied: print("  %-22s <- %s"%(name,src))
if not copied: print("  nenhuma")
print("\ncandidatos SEM arquivo no Mudream (fragmentos, ignorar):", sorted(nofile))
