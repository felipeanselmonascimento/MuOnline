"""Gera .att e .map em formato classico do MU, compativel com nosso cliente.
Porta exata de ZzzLodTerrain.h (MapFileEncrypt/Decrypt) e _crypt.h (BuxConvert)."""
import struct, sys

KEY = bytes([0xD1,0x73,0x52,0xF6,0xD2,0x9A,0xCB,0x27,0x3E,0xAF,0x59,0x31,0x37,0xB3,0xE7,0xA2])
BUX = bytes([0xFC,0xCF,0xAB])
SIZE = 256
N = SIZE*SIZE

def map_encrypt(src):
    out = bytearray(len(src)); k = 0x5E
    for i,b in enumerate(src):
        c = (b + (k & 0xFF)) ^ KEY[i % 16]
        out[i] = c & 0xFF
        k = (out[i] + 0x3D) & 0xFF
    return bytes(out)

def map_decrypt(src):
    out = bytearray(len(src)); k = 0x5E
    for i,b in enumerate(src):
        out[i] = ((b ^ KEY[i % 16]) - (k & 0xFF)) & 0xFF
        k = (b + 0x3D) & 0xFF
    return bytes(out)

def bux(b):  # involucao (XOR)
    return bytes(x ^ BUX[i % 3] for i,x in enumerate(b))

# ---------- gerar .att ----------
def build_att(map_num, wall):
    assert len(wall) == N
    plain = bytes([0x00, map_num & 0xFF, 0xFF, 0xFF]) + wall   # Version, iMap, W=255, H=255
    return map_encrypt(bux(plain))                              # BuxConvert -> Encrypt

# ---------- gerar .map ----------
def build_map(map_num, layer1, layer2, alpha):
    assert len(layer1)==N and len(layer2)==N and len(alpha)==N
    plain = bytes([0x00, map_num & 0xFF]) + layer1 + layer2 + alpha
    return map_encrypt(plain)                                   # sem BuxConvert

# ---------- verificacao: reproduzir o caminho de leitura do cliente ----------
def read_att_like_client(data):
    dec = map_decrypt(data)
    assert len(dec) in (N+4, N*2+4), f"tamanho invalido {len(dec)}"
    dec = bytearray(bux(dec))
    Version, iMap, W, H = dec[0], dec[1], dec[2], dec[3]
    wall = bytes(dec[4:4+N])
    return Version, iMap, W, H, wall

def read_map_like_client(data):
    dec = map_decrypt(data)
    Version = dec[0]; iMap = dec[1]
    p = 1  # cliente pula version, le iMap em [1]
    p = 2
    l1 = dec[p:p+N]; p+=N
    l2 = dec[p:p+N]; p+=N
    al = dec[p:p+N]; p+=N
    return Version, iMap, l1, l2, al

# Numero embutido DEVE ser igual ao numero da pasta/arquivo (iMapWorld = WorldActive+1).
# Servidor map=95 -> pasta World96 -> byte embutido 96.
FOLDER = int(sys.argv[1]) if len(sys.argv)>1 else 96
MAP_NUM = FOLDER  # embutido = numero da pasta

# .att: tudo caminhavel (0). Safezone 20x20 no centro (spawn).
wall = bytearray(N)
for y in range(118,138):
    for x in range(118,138):
        wall[y*SIZE+x] = 0x01  # TW_SAFEZONE
att = build_att(MAP_NUM, bytes(wall))

# .map: layer1 = textura 0 em tudo, sem overlay
l1 = bytes([0])*N; l2 = bytes([0])*N; al = bytes([0])*N
mp = build_map(MAP_NUM, l1, l2, al)

# --- round-trip ---
V,iM,W,H,wall2 = read_att_like_client(att)
assert (V,iM,W,H)==(0,MAP_NUM,255,255), (V,iM,W,H)
assert wall2==bytes(wall), "att wall mismatch"
assert max(wall2) < 128, "att tem valor >=128 (cliente rejeita)"
print(f".att OK: {len(att)} bytes (esperado {N+4}) header=v{V} map{iM} {W}x{H} safezone_tiles={sum(1 for b in wall2 if b)}")

V,iM,l1b,l2b,alb = read_map_like_client(mp)
assert (V,iM)==(0,MAP_NUM)
assert l1b==l1 and l2b==l2 and alb==al, "map layers mismatch"
print(f".map OK: {len(mp)} bytes (esperado {2+3*N}) header=v{V} map{iM}")

# gravar
import os
out = os.path.dirname(os.path.abspath(__file__))
open(os.path.join(out,"EncTerrain%d.att"%FOLDER),"wb").write(att)
open(os.path.join(out,"EncTerrain%d.map"%FOLDER),"wb").write(mp)
print("gravados EncTerrain%d.att/.map em scratchpad"%FOLDER)
