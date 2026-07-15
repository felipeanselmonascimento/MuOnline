// dteconv: decripta a camada DTE do Mudream.
//   uso: dteconv <in> <out>          (um arquivo)
//        dteconv -d <in_dir> <out_dir>  (pasta inteira)
// DTE = 4B header (DTE+verbyte) + XOR 6B + block cipher ECB (algo=verbyte&7).
#include <cstdio>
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
using BYTE=unsigned char; using namespace CryptoPP; namespace fs=std::filesystem;
static BYTE KEY[32]={0x5c,0x75,0xa6,0x15,0xb5,0x4f,0x66,0x3a,0x01,0xb5,0xa2,0x70,0xb8,0xf1,0x85,0x52,0xf0,0x5a,0xf1,0xd8,0x87,0xd2,0xdd,0xcd,0xca,0x01,0xd2,0xed,0xcb,0x27,0xa5,0x80};
static BYTE XK[6]={0x20,0x36,0x0a,0x91,0xd3,0xc6};
static std::vector<BYTE> rf(const std::string&p){FILE*f=fopen(p.c_str(),"rb");if(!f)return{};fseek(f,0,SEEK_END);long n=ftell(f);fseek(f,0,SEEK_SET);std::vector<BYTE>d(n);fread(d.data(),1,n,f);fclose(f);return d;}
static void wf(const std::string&p,const std::vector<BYTE>&d){FILE*f=fopen(p.c_str(),"wb");fwrite(d.data(),1,d.size(),f);fclose(f);}

template<class C> void blk(std::vector<BYTE>&pl,int kl){typename C::Decryption d;d.SetKey(KEY,kl);int bs=C::BLOCKSIZE;std::vector<BYTE>o=pl;for(size_t i=0;i+bs<=o.size();i+=bs)d.ProcessBlock(&pl[i],&o[i]);pl.swap(o);}

// retorna vazio se nao for DTE
std::vector<BYTE> dte(const std::vector<BYTE>& enc){
    if(enc.size()<8 || enc[0]!='D'||enc[1]!='T'||enc[2]!='E') return {};
    int algo=enc[3]&7;
    std::vector<BYTE> pl(enc.begin()+4,enc.end());
    for(size_t i=0;i<pl.size();i++) pl[i]^=XK[(i+1)%6];  // undo XOR (offset +1)
    switch(algo){
        case 0: blk<MARS>(pl,16); break;   case 1: blk<TEA>(pl,16); break;
        case 2: blk<RC5>(pl,16); break;    case 3: blk<CAST128>(pl,16); break;
        case 4: blk<IDEA>(pl,16); break;   case 5: blk<GOST>(pl,32); break;
        case 6: blk<RC6>(pl,16); break;    case 7: blk<ThreeWay>(pl,12); break;
    }
    return pl;
}

int main(int argc,char**argv){
    if(argc==4 && std::string(argv[1])=="-d"){
        int ok=0,skip=0;
        fs::create_directories(argv[3]);
        for(auto&e:fs::directory_iterator(argv[2])){
            if(!e.is_regular_file())continue;
            auto enc=rf(e.path().string());
            auto out=dte(enc);
            std::string dst=(fs::path(argv[3])/e.path().filename()).string();
            if(out.empty()){ wf(dst,enc); skip++; }  // nao-DTE: copia
            else { wf(dst,out); ok++; }
        }
        printf("DTE decriptados: %d | copiados (nao-DTE): %d\n",ok,skip);
        return 0;
    }
    if(argc==3){
        auto enc=rf(argv[1]); auto out=dte(enc);
        if(out.empty()){printf("nao e DTE\n");return 1;}
        wf(argv[2],out); printf("ok: %zu -> %zu B (algo %d)\n",enc.size(),out.size(),enc[3]&7);
        return 0;
    }
    printf("uso: dteconv <in> <out> | dteconv -d <in_dir> <out_dir>\n");return 1;
}
