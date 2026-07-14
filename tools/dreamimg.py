"""Decripta a interface do Mudream (.tdream/.pdream/.jdream = XOR de 3 bytes, chave
POR FORMATO, sobre TGA/JPG/PNG). Sem args: lista dimensoes de todos os .dream de um dir.
  python dreamimg.py <dir>                 -> lista formato/dimensao por arquivo
  python dreamimg.py <dir> --extract <out> -> decripta e salva .tga/.jpg/.png
"""
import sys, os, struct

# Cada formato tem sua propria chave XOR de 3 bytes (derivada da assinatura do
# formato: TGA 00 00 02, JPG FF D8 FF, PNG 89 50 4E 47).
KEYS = {
    '.tdream': bytes([0x58, 0xB6, 0x85]),  # TGA
    '.jdream': bytes([0x8D, 0x39, 0x1C]),  # JPG
    '.pdream': bytes([0x3A, 0xEC, 0x29]),  # PNG
}

def dexor(b, key):
    return bytes(b[i] ^ key[i % 3] for i in range(len(b)))

def ident(head):
    """(formato, w, h) a partir dos primeiros bytes ja decriptados."""
    if head[:3] == b'\x00\x00\x02' or (head[1:2] == b'\x00' and head[2:3] in (b'\x02', b'\x0a')):
        # TGA: w em 12-13, h em 14-15
        w = head[12] | (head[13] << 8); h = head[14] | (head[15] << 8)
        return ('tga', w, h)
    if head[:2] == b'\xff\xd8':
        return ('jpg', 0, 0)  # dimensao no meio; pula
    if head[:4] == b'\x89PNG':
        w = struct.unpack('>I', head[16:20])[0]; h = struct.unpack('>I', head[20:24])[0]
        return ('png', w, h)
    return ('?', 0, 0)

def process(path, key):
    with open(path, 'rb') as f:
        head = dexor(f.read(64), key)
    return ident(head)

def main():
    d = sys.argv[1]
    extract = '--extract' in sys.argv
    outdir = sys.argv[sys.argv.index('--extract') + 1] if extract else None
    if extract: os.makedirs(outdir, exist_ok=True)
    rows = []
    for root, _, files in os.walk(d):
        for fn in files:
            ext = os.path.splitext(fn)[1].lower()
            if ext not in KEYS:
                continue
            key = KEYS[ext]
            p = os.path.join(root, fn)
            fmt, w, h = process(p, key)
            rows.append((w * h, w, h, fmt, os.path.relpath(p, d)))
            if extract:
                data = dexor(open(p, 'rb').read(), key)
                oext = {'tga': '.tga', 'jpg': '.jpg', 'png': '.png'}.get(fmt, '.bin')
                open(os.path.join(outdir, os.path.splitext(fn)[0] + oext), 'wb').write(data)
    rows.sort(reverse=True)
    for area, w, h, fmt, rp in rows:
        print(f"{w:4}x{h:<4} {fmt:3} {rp}")
    print(f"\ntotal: {len(rows)} arquivos")

if __name__ == '__main__':
    main()
