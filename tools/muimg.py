#!/usr/bin/env python3
"""
Converte imagens do MU (OZJ/OZT/OZB) para formatos editaveis e de volta.

Os formatos do MU sao imagens comuns com um cabecalho extra no inicio:

    OZJ = 24 bytes de cabecalho + JPEG
    OZT =  4 bytes de cabecalho + TGA
    OZB =  4 bytes de cabecalho + BMP

Uso:
    python muimg.py unpack <arquivo-ou-pasta> [-o saida]   # OZ* -> jpg/tga/bmp
    python muimg.py pack   <arquivo-ou-pasta> [-o saida]   # jpg/tga/bmp -> OZ*

Exemplos:
    python muimg.py unpack "client-game\\Data\\Interface" -o editaveis
    (edita os arquivos em 'editaveis' no Photoshop/GIMP)
    python muimg.py pack editaveis -o "client-game\\Data\\Interface"

Ao reempacotar, o cabecalho original e preservado quando o arquivo OZ*
correspondente ainda existe no destino (o cliente e sensivel a ele).
"""

import argparse
import sys
from pathlib import Path

# extensao OZ -> (bytes de cabecalho, extensao editavel)
UNPACK = {
    ".ozj": (24, ".jpg"),
    ".ozt": (4, ".tga"),
    ".ozb": (4, ".bmp"),
}

# extensao editavel -> (bytes de cabecalho, extensao OZ)
PACK = {
    ".jpg": (24, ".OZJ"),
    ".jpeg": (24, ".OZJ"),
    ".tga": (4, ".OZT"),
    ".bmp": (4, ".OZB"),
}


def unpack_file(src: Path, out_dir: Path) -> bool:
    header_size, ext = UNPACK[src.suffix.lower()]
    data = src.read_bytes()
    if len(data) <= header_size:
        print(f"  ! {src.name}: arquivo curto demais, ignorado")
        return False

    out_dir.mkdir(parents=True, exist_ok=True)
    dest = out_dir / (src.stem + ext)
    dest.write_bytes(data[header_size:])

    # Guarda o cabecalho original para reempacotar identico.
    (out_dir / (src.stem + src.suffix.lower() + ".header")).write_bytes(data[:header_size])
    return True


def pack_file(src: Path, out_dir: Path) -> bool:
    header_size, ext = PACK[src.suffix.lower()]
    data = src.read_bytes()

    out_dir.mkdir(parents=True, exist_ok=True)
    dest = out_dir / (src.stem + ext)

    # 1) cabecalho salvo no unpack; 2) cabecalho do OZ* que ja existe no destino;
    # 3) zeros (o cliente aceita, mas preferimos preservar o original).
    header = None
    saved = src.with_name(src.stem + ext.lower() + ".header")
    if saved.is_file():
        header = saved.read_bytes()
    elif dest.is_file():
        header = dest.read_bytes()[:header_size]

    if header is None or len(header) != header_size:
        header = bytes(header_size)

    dest.write_bytes(header + data)
    return True


def collect(target: Path, table: dict) -> list:
    if target.is_file():
        return [target] if target.suffix.lower() in table else []
    return [p for p in sorted(target.rglob("*")) if p.is_file() and p.suffix.lower() in table]


def main() -> int:
    parser = argparse.ArgumentParser(description="Conversor de imagens do MU (OZJ/OZT/OZB)")
    parser.add_argument("mode", choices=["unpack", "pack"])
    parser.add_argument("target", type=Path, help="arquivo ou pasta")
    parser.add_argument("-o", "--out", type=Path, help="pasta de saida (padrao: ao lado do original)")
    args = parser.parse_args()

    if not args.target.exists():
        print(f"Nao encontrado: {args.target}")
        return 1

    table = UNPACK if args.mode == "unpack" else PACK
    files = collect(args.target, table)
    if not files:
        print("Nenhum arquivo compativel encontrado.")
        return 1

    base = args.target if args.target.is_dir() else args.target.parent
    count = 0
    for f in files:
        out_dir = args.out / f.parent.relative_to(base) if args.out else f.parent
        if (unpack_file if args.mode == "unpack" else pack_file)(f, out_dir):
            count += 1

    verb = "extraidos" if args.mode == "unpack" else "empacotados"
    print(f"{count} arquivo(s) {verb}.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
