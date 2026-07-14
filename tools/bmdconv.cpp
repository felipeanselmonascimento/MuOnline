// Converte BMD modelo v14 (ModulusCrypto / chave webzen) -> v12 (MapFile XOR),
// que o nosso cliente MuMain le. Porta o esquema do MuClientTools (MuCrypto.cpp).
#include <cstdio>
#include <cstdint>
#include <cstring>
#include <vector>
#include <string>
#include <filesystem>
#include <cryptopp/cryptlib.h>
#include <cryptopp/tea.h>
#include <cryptopp/3way.h>
#include <cryptopp/cast.h>
#include <cryptopp/rc5.h>
#include <cryptopp/rc6.h>
#include <cryptopp/mars.h>
#include <cryptopp/idea.h>
#include <cryptopp/gost.h>

using BYTE = unsigned char;
namespace fs = std::filesystem;
#define MODULUS_KEY "webzen#@!01webzen#@!01webzen#@!0"

struct AbstractCipher {
    int m_blockSize = 0;
    virtual ~AbstractCipher() {}
    virtual void Init(BYTE* key) = 0;
    virtual void Decrypt(BYTE* in, size_t len, BYTE* out) = 0;
};
template <class CRYPTO> struct ConcreteCipher : AbstractCipher {
    typename CRYPTO::Decryption dec_;
    void Init(BYTE* key) override {
        dec_.SetKey(key, dec_.DEFAULT_KEYLENGTH);
        m_blockSize = CRYPTO::BLOCKSIZE;
    }
    void Decrypt(BYTE* in, size_t len, BYTE* out) override {
        for (size_t i = 0; i + m_blockSize <= len; i += m_blockSize)
            dec_.ProcessBlock(&in[i], &out[i]);
    }
};

static AbstractCipher* g_cipher = nullptr;
static void InitModulusCrypto(uint32_t algorithm, BYTE* key) {
    delete g_cipher;
    switch (algorithm & 7) {
        case 0: g_cipher = new ConcreteCipher<CryptoPP::TEA>(); break;
        case 1: g_cipher = new ConcreteCipher<CryptoPP::ThreeWay>(); break;
        case 2: g_cipher = new ConcreteCipher<CryptoPP::CAST128>(); break;
        case 3: g_cipher = new ConcreteCipher<CryptoPP::RC5>(); break;
        case 4: g_cipher = new ConcreteCipher<CryptoPP::RC6>(); break;
        case 5: g_cipher = new ConcreteCipher<CryptoPP::MARS>(); break;
        case 6: g_cipher = new ConcreteCipher<CryptoPP::IDEA>(); break;
        case 7: g_cipher = new ConcreteCipher<CryptoPP::GOST>(); break;
    }
    g_cipher->Init(key);
}
static int GetBlockSize() { return g_cipher ? g_cipher->m_blockSize : 0; }
static void BlockDecrypt(BYTE* b, size_t len) { g_cipher->Decrypt(b, len, b); }

static bool ModulusDecrypt(std::vector<BYTE>& buf) {
    if (buf.size() < 34) return false;
    BYTE key_1[33] = MODULUS_KEY;
    BYTE key_2[33] = {0};
    uint32_t algorithm_1 = buf[1];
    uint32_t algorithm_2 = buf[0];
    size_t size = buf.size();
    size_t data_size = size - 34;

    InitModulusCrypto(algorithm_1, key_1);
    size_t block_size = 1024 - (1024 % GetBlockSize());
    if (data_size > 4 * block_size) { BlockDecrypt(&buf[2 + (data_size >> 1)], block_size); }
    if (data_size > block_size) {
        BlockDecrypt(&buf[size - block_size], block_size);
        BlockDecrypt(&buf[2], block_size);
    }
    memcpy(key_2, &buf[2], 32);

    InitModulusCrypto(algorithm_2, key_2);
    block_size = data_size - (data_size % GetBlockSize());
    BlockDecrypt(&buf[34], block_size);

    buf.erase(buf.begin(), buf.begin() + 34);
    return true;
}

static void MapFileEncrypt(BYTE* buf, int len) {
    static const BYTE key[16] = {0xD1,0x73,0x52,0xF6,0xD2,0x9A,0xCB,0x27,0x3E,0xAF,0x59,0x31,0x37,0xB3,0xE7,0xA2};
    BYTE seed = 0x5E;
    for (int i = 0; i < len; i++) { buf[i] += seed; buf[i] ^= key[i % 16]; seed = buf[i] + 0x3D; }
}

static std::vector<BYTE> readfile(const std::string& p){ FILE*f=fopen(p.c_str(),"rb"); fseek(f,0,SEEK_END); long n=ftell(f); fseek(f,0,SEEK_SET); std::vector<BYTE> d(n); fread(d.data(),1,n,f); fclose(f); return d; }
static void writefile(const std::string& p, const BYTE* d, size_t n){ FILE*f=fopen(p.c_str(),"wb"); fwrite(d,1,n,f); fclose(f); }

// converte um bmd; retorna 0 ok, 1 copiado (ja v10/v12), -1 erro
static int convert(const std::string& in, const std::string& out, bool probe) {
    auto d = readfile(in);
    if (d.size() < 8 || d[0]!='B'||d[1]!='M'||d[2]!='D') return -1;
    BYTE ver = d[3];
    if (ver != 0x0E) { writefile(out, d.data(), d.size()); return 1; } // v10/v12 -> copia
    int32_t size; memcpy(&size, &d[4], 4);
    std::vector<BYTE> blob(d.begin()+8, d.begin()+8+size);
    if (!ModulusDecrypt(blob)) return -1;
    // blob agora = modelo plaintext (comeca com Name[32])
    if (probe) {
        char name[33]={0}; memcpy(name, blob.data(), 32);
        printf("  Name=[%.32s]\n", name);
    }
    // re-encripta como v12
    std::vector<BYTE> enc = blob;
    MapFileEncrypt(enc.data(), (int)enc.size());
    std::vector<BYTE> outbuf;
    outbuf.push_back('B'); outbuf.push_back('M'); outbuf.push_back('D'); outbuf.push_back(0x0C);
    int32_t osz = (int32_t)enc.size();
    outbuf.insert(outbuf.end(), (BYTE*)&osz, (BYTE*)&osz+4);
    outbuf.insert(outbuf.end(), enc.begin(), enc.end());
    writefile(out, outbuf.data(), outbuf.size());
    return 0;
}

int main(int argc, char** argv) {
    // modulus <in> <out> <skip> : pula <skip> bytes de header, ModulusDecrypt o resto, grava cru
    if (argc == 5 && std::string(argv[1]) == "modulus") {
        int skip = atoi(argv[4]);
        auto d = readfile(argv[2]);
        std::vector<BYTE> blob(d.begin()+skip, d.end());
        BYTE a2=blob[0], a1=blob[1];
        if (!ModulusDecrypt(blob)) { printf("falhou\n"); return 1; }
        writefile(argv[3], blob.data(), blob.size());
        printf("modulus: skip=%d algo2=%d algo1=%d in=%zu out=%zu\n", skip, a2, a1, d.size(), blob.size());
        return 0;
    }
    if (argc == 4 && std::string(argv[1]) == "probe") {
        printf("PROBE %s\n", argv[2]);
        int r = convert(argv[2], argv[3], true);
        printf("  result=%d\n", r);
        return 0;
    }
    if (argc == 3) { // pasta_in pasta_out
        int ok=0, cp=0, err=0;
        for (auto& e : fs::directory_iterator(argv[1])) {
            if (e.path().extension() != ".bmd") continue;
            std::string in = e.path().string();
            std::string out = (fs::path(argv[2]) / e.path().filename()).string();
            int r = convert(in, out, false);
            if (r==0) ok++; else if (r==1) cp++; else { err++; printf("ERRO: %s\n", in.c_str()); }
        }
        printf("convertidos v14->v12: %d | copiados: %d | erros: %d\n", ok, cp, err);
        return 0;
    }
    printf("uso: bmdconv probe <in.bmd> <out.bmd>  |  bmdconv <dir_in> <dir_out>\n");
    return 1;
}
