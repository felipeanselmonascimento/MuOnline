import struct, glob, os
KEY=bytes([0xD1,0x73,0x52,0xF6,0xD2,0x9A,0xCB,0x27,0x3E,0xAF,0x59,0x31,0x37,0xB3,0xE7,0xA2])
def mapdec(src):
    out=bytearray(len(src));k=0x5E
    for i,b in enumerate(src):
        out[i]=((b^KEY[i%16])-(k&0xFF))&0xFF; k=(b+0x3D)&0xFF
    return bytes(out)
# tamanhos on-disk (sizeof MSVC x86, com padding)
V_SZ=16   # Vertex_t: short+pad+vec3
N_SZ=20   # Normal_t: short+pad+vec3+short+pad
T_SZ=8    # TexCoord_t: 2 floats
TRI_SZ=64 # Triangle_t2 (com LightMapCoord)

def tex_names(model):
    p=0
    name=model[p:p+32]; p+=32
    nMesh,nBone,nAct=struct.unpack_from('<hhh',model,p); p+=6
    names=[]
    for i in range(nMesh):
        nv,nn,nt,ntri,tex=struct.unpack_from('<hhhhh',model,p); p+=10
        p+=nv*V_SZ + nn*N_SZ + nt*T_SZ + ntri*TRI_SZ
        fn=model[p:p+32]; p+=32
        names.append(fn.split(b'\x00')[0].decode('latin1',errors='replace'))
    return names, p

O96="C:/Users/felip/Desktop/MuLipex/client-game/Data/Object96"
have={h.lower() for h in os.listdir(O96)}
def resolves(fn):
    base=fn.rsplit('.',1)[0].lower()
    return any((base+e) in have for e in ('.ozj','.ozt','.jpg','.tga','.bmp'))

# calibrar em Object01 (sabemos que decripta certo)
d=open("conv_out/Object01.bmd","rb").read(); size=struct.unpack_from('<i',d,4)[0]; m=mapdec(d[8:8+size])
names,endp=tex_names(m)
print("Object01: texturas=",names," (parser terminou em %d de %d bytes -> %s)"%(endp,len(m),"OK" if abs(endp-len(m))<64 else "DESALINHADO"))
print()
allmiss={}
aligned=0
for p in sorted(glob.glob("conv_out/*.bmd")):
    d=open(p,'rb').read(); size=struct.unpack_from('<i',d,4)[0]; m=mapdec(d[8:8+size])
    try:
        names,endp=tex_names(m)
    except Exception as e:
        print("erro parse",os.path.basename(p),e); continue
    if abs(endp-len(m))<128: aligned+=1
    for nm in names:
        if nm and not resolves(nm):
            allmiss.setdefault(nm.lower(),[]).append(os.path.basename(p))
print("modelos alinhados: %d"%aligned)
print("TEXTURAS FALTANDO (nome exato do campo):")
for k,v in sorted(allmiss.items()):
    print("  %-28s (%d modelos: %s)"%(repr(k),len(v),v[:4]))
if not allmiss: print("  nenhuma!")
