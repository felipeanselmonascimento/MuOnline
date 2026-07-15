# MuLipex — Servidor privado de MU Online (Season 6 Episode 3)

Projeto pessoal do Felipe. Ecossistema completo: servidor, cliente, launcher e site,
tudo rodando localmente no Windows. Repositório: github.com/felipeanselmonascimento/MuOnline

## Estrutura

| Pasta | Conteúdo | Linguagem | Versionado |
|---|---|---|---|
| `server/` | Servidor OpenMU (snapshot de MUnique/OpenMU @ `da42d4a4`) | C# / .NET 10 | ✅ |
| `client-src/` | Cliente MuMain (snapshot de sven-n/MuMain @ `e426b5df`) | C++ / CMake | ✅ |
| `launcher-src/` | MuLipex Launcher (feito do zero) | Rust + Tauri 2 | ✅ |
| `site/` | Site com auth (Breeze/Blade), rankings, registro integrado | PHP / Laravel 12 | ✅ |
| `client-game/` | Cliente jogável — binários + assets Webzen | — | ❌ local |
| `launcher/` | ClientLauncher antigo do OpenMU (substituído pelo nosso) | — | ❌ local |

`client-game/` e `launcher/` nunca commitar (assets proprietários da Webzen, >100MB).
O `.env` do site nunca commitar (só o `.env.example`).

## Portas

| Serviço | Porta |
|---|---|
| Site (Laravel/Sail) | http://localhost:8080 |
| Mailpit (e-mails de dev) | http://localhost:8025 |
| Painel admin do jogo | http://localhost:5000 |
| Banco do jogo (Docker `openmu-db`, postgres 16) | 5432 (senha `admin`) |
| Banco do site (Sail pgsql) | 5433 |
| ConnectServer | 44405 (cliente original) / 44406 (cliente MuMain) |
| GameServers | 55901–55906 |

## Como rodar

1. **Banco do jogo:** `docker start openmu-db` (se não estiver rodando)
2. **Servidor:** `server\src\Startup\bin\Debug\MUnique.OpenMU.Startup.exe -autostart -resolveIP:loopback`
3. **Site:** na pasta `site`: `docker compose up -d` (containers `laravel.test`, `pgsql`, `mailpit`)
4. **Jogar:** `launcher-src\src-tauri\target\debug\launcher-src.exe` (ou o launcher antigo em `launcher\`)
   → entrada "MuLipex (local)" porta 44406 → JOGAR
5. Contas de teste do jogo: `test0`–`test9`, `test300`, `test400`, `testgm` (senha = usuário)

## Como compilar

- **Servidor:** `dotnet build server\src\MUnique.OpenMU.sln` (Node.js precisa estar no PATH)
- **Cliente C++:** na pasta `client-src`: `cmake --preset windows-x86` + `cmake --build --preset windows-x86-release`;
  copiar `Main.exe` para `client-game\` (ainda não validado localmente — usamos build do CI via nightly.link)
- **Biblioteca de rede do cliente** (C#, Native AOT, OBRIGATÓRIA para o cliente conectar):
  `dotnet publish client-src\ClientLibrary\MUnique.Client.Library.csproj -c Release -r win-x86 -p:PlatformTarget=x86`
  → copiar `MUnique.Client.Library.dll` para `client-game\`.
  Requer VS Build Tools (C++) e `C:\Program Files (x86)\Microsoft Visual Studio\Installer` no PATH (vswhere).
- **Launcher:** na pasta `launcher-src\src-tauri`: `cargo build` (release: `cargo tauri build`)
- **Site (assets):** na pasta `site`: `npm run build` (rodar após mudar views/CSS)

## Integração site ↔ jogo

- O Laravel tem duas conexões: `pgsql` (banco do site) e `openmu` (banco do jogo,
  `host.docker.internal:5432`, config em `site/config/database.php`).
- **Registro no site cria a conta do jogo**: `App\Services\GameAccountService` insere em
  `data."Account"` com hash bcrypt do PHP (`$2y$`), que o OpenMU (BCrypt.Net) valida
  nativamente. Campo `game_login` (4–10 chars `[a-z0-9]`) no formulário e na tabela users.
  Vault pode ficar NULL — o jogo cria sob demanda.
- **Rankings**: level vem de `data."StatAttribute"` join `config."AttributeDefinition"`
  (Designation = 'Level'); não existe coluna Level em Character.
- Verificação de e-mail obrigatória (MustVerifyEmail) + throttle 6/min no registro.

## Armadilhas conhecidas (aprendidas na prática)

- **Cliente Main.exe é 32-bit (x86)**: biblioteca de rede e runtime .NET precisam ser x86.
  Sem a `MUnique.Client.Library.dll` ao lado do Main.exe → abre mas "Failed to connect".
- **Build Debug do servidor grava caminhos absolutos** (static web assets do painel):
  se mover a pasta, recompilar (`dotnet build`).
- **Jogo local exige `-resolveIP:loopback`** — cliente conecta em `127.127.127.127`
  (`127.0.0.1` é bloqueado pelo cliente).
- **Sail no Windows**: `.env` precisa de `WWWUSER=1000` e `WWWGROUP=1000` (sem isso o
  build da imagem falha em groupadd). Se der erro 500 "tempnam" após recriar containers:
  `docker compose exec -u root laravel.test chmod -R 777 storage bootstrap/cache`
- **Binários antigos do MuMain (FAQ Discord, dez/2023) estão quebrados** — usar build
  recente do CI (nightly.link/sven-n/MuMain) ou compilar do código.
- **psql via PowerShell**: aspas duplas em `-c` são mangleadas; salvar a query em arquivo
  e usar `Get-Content query.sql -Raw | docker exec -i openmu-db psql -U postgres -d openmu`.
- **Cliente: lógica por-frame precisa de `* FPS_ANIMATION_FACTOR`** — o código original
  assumia 25 fps fixos; o MuMain libera o FPS. Qualquer `valor += passo` por frame sem esse
  fator roda rápido demais em FPS alto (ex.: fade do teleport, corrigido em `ZzzAI.cpp Alpha()`
  e `ZzzInterface.cpp`). Ao ver efeito/animação "rápido demais", procurar essa classe de bug.
  Outra instância: os pássaros/corvos de boid (`MoveBoid` em `ZzzAI.cpp`) giravam em 360°
  no mesmo lugar em FPS alto porque `TurnAngle` recebia `o->Gravity` (passo fixo em graus)
  sem multiplicar por `FPS_ANIMATION_FACTOR` — chamado uma vez por frame, girava até 13°
  a cada chamada independente do tempo real decorrido. Corrigido escalando o passo e trocando
  `TurnAngle`/`maxTURN` de `int` para `float` (senão o cast para `int` zera o giro em FPS
  muito alto).
  Variantes da mesma classe (Fire Burst do DL, "fogo pra tela toda", jul/2026):
  **multiplicação** por frame (`Velocity *= 1.05f`) explode exponencialmente em FPS alto —
  corrigir com `powf(base, FPS_ANIMATION_FACTOR)`, não `*` (partículas `BITMAP_FIRE+1` em
  `ZzzEffectParticle.cpp`); e **loops** `for (i < o->Gravity)` rodando por frame multiplicam
  o trabalho pelo FPS — limitar a `ceil(FPS_ANIMATION_FACTOR)` iterações (`MoveHandlers.cpp`,
  `MODEL_PIER_PART`/`MODEL_DEATH_SPI_SKILL`). Bônus da mesma caçada: `MoveHumming` (`ZzzAI.cpp`)
  oscilava o pitch ±90° quando a distância horizontal ao alvo colapsa (atan2 com ruído de
  float) — pitch agora congela a <10 unidades do alvo.
- **Build do cliente C++**: rodar dentro do vcvars —
  `cmd /c "call vcvarsall.bat x86 && cmake --preset windows-x86 && cmake --build --preset windows-x86-release"`.
  Exige .NET 10 runtime **x86** instalado (o gerador ResxGen roda em 32-bit; sem ele a build
  falha com app-launch-failed). Saída: `client-src\out\build\windows-x86\src\Release\Main.exe`.
  **Validado localmente (jul/2026):** BuildTools 2022 em
  `C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools` (vcvarsall + cmake embutido),
  .NET 10 x86 (10.0.9) presente, build **incremental** (só o `.cpp` alterado + link) leva ~1 min.
  Deploy: copiar o `Main.exe` gerado por cima de `client-game\Main.exe` (fechar o jogo antes —
  senão "Device or resource busy"; backup automático recomendado). O `Main.exe` do CI e o build
  local batem em tamanho, então são a mesma base — trocar é seguro.

## Checklist antes de ir para produção (pendente)

- `APP_DEBUG=false` no site; senhas fortes nos dois bancos
- Usuário de banco restrito para a conexão `openmu` do site (INSERT Account + SELECT rankings)
- HTTPS (Let's Encrypt); mail real (trocar Mailpit nas MAIL_*)
- Servidor com `-resolveIP:<ip-público>`; portas do jogo abertas no firewall
- Desativar contas de teste; proteger painel admin (deploy/ do OpenMU já tem exemplos)

## Mini-mapa customizado (feature própria, jul/2026)

O Tab abre um painel quadrado 340x340 no topo direito (constantes `MMP_*` em
`client-src/src/source/UI/NewUI/HUD/NewUIMiniMap.cpp`). Features além do original:

- **Bolinhas vermelhas de spawn de monstros** com nome no hover. Dados por mapa em
  arquivo texto: `Data\Local\MonsterSpots_World<N>.txt` (formato: `X Y Nome` por linha,
  coordenadas de tile 0-255). Cópia versionada em `client-src/mulipex-data/`; a cópia
  ativa fica em `client-game\Data\Local\`. Sem recompilação para editar.
- **Ícones de NPC** (feature própria, jul/2026): marcador com imagem própria em vez de
  bolinha. Dados por mapa em `Data\Local\NpcSpots_World<N>.txt` (formato: `X Y ÍCONE Nome`,
  ÍCONE = índice 1-based). A arte é `Data\Local\MiniMap\npcicon_<XX>.OZT` (até 4 ícones,
  `MAX_NPC_SPOT_ICONS`; ocupam `IMAGE_MINIMAP_INTERFACE + 7..+10` no range `BITMAP_MINI_MAP`).
  `Kind==4` em `m_Mini_Map_Data`; `LoadNpcSpots`/`Render` em `NewUIMiniMap.cpp`. Nome no hover
  igual às bolinhas. Ícone ausente não desenha e não dá popup (só carrega o que existe). Feito
  para o Arcane Nexus (Potion Girl, Vault, Pasi, Eo) com `npcicon_01.OZT` = `kind_19.png` do
  Mudream (escudo/espada). Sem recompilar pra editar o txt; ícone novo = recompilar (novo slot).
- **Zoom com roda do mouse**: 5 níveis hero-centered limitados a **±60%** da escala
  original do cliente (`m_Lenth` 320–1280, padrão 800; jul/2026, era ±30%/560–1040). O modo
  overview do mapa inteiro (antigo nível 0 = 240, ancorado no centro) foi removido em jul/2026.
- **Auto-walk**: clique direito no mapa calcula rota real (BFS 8-direções sobre
  `TerrainWall`, sem corner-cutting) em `client-src/src/source/GameLogic/AutoWalk.cpp`,
  desenha tracejado pela rota e o herói segue por segmentos de ~9 tiles
  (`PathFinding2` + `SendMove`, hook por frame em `MoveHero()`). Botão esquerdo cancela;
  troca de mapa/morte cancela; desvio grande da rota recalcula.
- **Rotação (`MMP_ROTATION`, hoje `90.f`)**: o mapa gira 90° pra direita (jul/2026, a pedido).
  É **global** (todos os mapas giram junto — arte, bolinhas, ícones, herói e rota giram juntos).
  Já foi `0` (norte-pra-cima) e `45` antes disso (removido por deixar mapas simétricos tortos).
  O render (`Render`), a âncora (`GetViewAnchor`) e o inverso clique→tile (`MouseToTile`)
  **têm que usar o mesmo valor**, senão o clique do auto-walk desalinha.
- **Armadilha do offset de 25px (fix jul/2026):** `RenderPointRotate` (marcadores) somava um
  `+25` fixo de pixel em X (`Matrix[0][3] = p3[0] + 25`) que `RenderBitRotate` (a arte do mapa)
  **não** tem. Isso deslocava TODOS os marcadores 25px da arte — que vira **muitos tiles** em
  zoom-out (a `m_Lenth=320`, 25px ≈ 20 tiles), fazendo a rota "se perder" e o clique→tile cair
  no tile errado quanto mais afastado o zoom. Fix: removido o `+25` do `RenderPointRotate` (é
  usado SÓ pelo minimapa) e as duas compensações de `25.f` no `GetViewAnchor` e `MouseToTile`.
  Agora marcadores, arte e clique batem em qualquer zoom. Se voltar a desalinhar com o zoom,
  procurar diferença de centralização entre `RenderPointRotate` e `RenderBitRotate`.
- Cuidado com `RenderColor`: desliga texturização; restaurar com
  `DisableAlphaBlend(); EnableAlphaTest();` antes de desenhar botões/imagens.
- **RE do minimapa do Mudream (jul/2026):** o mapa deles (a "NaviMap" fullscreen com painel de
  quests) é **norte-pra-cima, sem rotação** — confirmado por disassembly do `MU.exe` x64
  (textura do mapa = ID `0x7ebf`, desenhada em `0x1403b2521`; nenhum `sin/cos` nem constante de
  ângulo no módulo NaviMap `0x3b0000–0x3c5000`; os `45` que aparecem são offset de pixel de
  layout). A moldura deles vem de `Interface\NaviMap\ui\ui_elements2.tga` (não da `frame.png`).
  O mapa escala por zoom (fator `/100`, centro 256), igual ao nosso modelo herói-centrado.

## Jewel Bank (feature própria, jul/2026)

Banco de joias por conta (compartilhado entre personagens). Tecla **J** (ou `/jbank`,
`/banco`) abre/fecha a janela "Jewels Bank": **janela emoldurada 216x342** (arte do
Mudream, 9-slice vertical topo/meio/base + barra vermelha de título com X) — 10 barras
de joia com ícone 3D, quantidade e seta de saque (1) **fora da barra, à direita**;
fecha com J/ESC/X. Clicar na barra abre popup com campo de quantidade (abre
**vazio**; Take sem número não faz nada) + Take/Close (saque em lote, máx. 999,
sai empilhado). Depósito é **Ctrl+botão direito** numa joia no inventário
(deposita a pilha inteira daquele slot); não existe botão de depósito na janela.

- As 10 joias empilham no inventário até 255 (drag uma sobre a outra), igual poção —
  `AreItemsStackable`/`RenderNumberOfItem` em `NewUIInventoryCtrl.cpp`. Servidor:
  `ItemDefinition.Durability` das joias subiu de 1 para 255 (seed +
  `IncreaseJewelStackSizeUpdatePlugIn`, já aplicado no banco local).
- **Servidor**: `Account.JewelBank` (ItemStorage, 1 item por tipo, `Durability` = contador)
  + `GameLogic/PlayerActions/JewelBank/JewelBankService.cs` +
  `JewelBankChatCommandPlugIn` (`/jbank | deposit | depositslot <slot> | take <i> [qtd]`).
  Toda ação responde a linha de sync `[JBANK] c1..c10` via blue message. O parser de
  chat commands NÃO aceita `int?` (Convert.ChangeType) — usar `int` com 0 = ausente.
- **Cliente**: `UI/NewUI/Inventory/NewUIJewelBank.cpp` (`INTERFACE_JEWEL_BANK`).
  `ReceiveNotice` (WSclient.cpp) intercepta `[JBANK]` e alimenta a janela (não vai pro
  chat); botões enviam subcomandos como chat público. Tecla J em `NewUIHotKey.cpp`;
  comando em `CheckCommand` (ZzzInterface.cpp). Saque chega pelo pacote de loot (0x22)
  — o "Obtained" é suprimido enquanto a janela está visível.
- **Skin** (reskin jul/2026, arte extraída da interface do Mudream com `tools/dreamimg.py`;
  PNG → TGA 32-bit sem compressão → OZT) em `client-game\Data\Local\JewelBank\` —
  `jb_top/jb_mid/jb_bottom.OZT` (moldura 9-slice vertical, 329 de largura nativa,
  de `panel_top/mid/bottom`), `jb_close.OZT` (X 10x10), `jb_rowbg.OZT` (fundo de cada
  barra, de `ingame_Box.png` 640x164), `jb_arrow.OZT` (seta de saque 3 estados, de
  `MacroUI_Start`), `jb_row.OZT` (arte antiga, hoje só realce no popup), `jb_btn.OZT`
  (botão dourado 62x22), `jb_popup.OZT` (fundo do popup 150x118) — índices
  `BITMAP_JEWEL_BANK_BEGIN`; fontes TGA versionadas em `client-src/mulipex-data/JewelBank/`.
  Layout todo em constantes `JB_*` no `NewUIJewelBank.h`. Não usa mais as peças
  `newui_item_back*`.

Armadilhas de UI aprendidas nessa feature (valem para qualquer janela nova):
- **Texturas são padded para potência de 2**: desenhar OZT com UV 0..1 encolhe a arte
  (88px numa textura de 128). Usar `RenderImageStretch(img, x, y, w, h, 0, 0, imgW, imgH, cor)`.
- **Itens 3D em UI renderizam num passe separado**: implementar `INewUI3DRenderObj`
  + `Add3DRenderObj` (câmera `INVENTORY_CAMERA_Z_ORDER`); chamar `RenderItem3D` dentro
  do `Render()` 2D corrompe o estado GL (barras pretas, ícone invisível).
- **`RenderText` com string vazia desenha lixo** (reusa glifo anterior) — pular o call.
- **Escala dos modelos de item é fixa por tipo** (tabela em `RenderObjectScreen`);
  Gemstone estoura caixas pequenas — usar o param `fScaleMult` (MuLipex) do `RenderItem3D`.
- **Pegar um item (drag) já remove ele de `m_vecItem`** (`CreatePickedItem` + `RemoveItem`
  em `NewUIInventoryCtrl.cpp`), antes mesmo de soltar. Fluxos que enviam um pedido de
  "usar/aplicar item" (não um "mover item") — ex. `ApplyJewels` — e esperam uma resposta
  que só *atualiza* o item existente (`ReceiveDurability` faz `FindItem` por slot) precisam
  chamar `CNewUIInventoryCtrl::BackupPickedItem()` antes de retornar, senão o item some
  da tela até relogar (o `FindItem` da resposta do servidor não acha mais nada pra
  atualizar). Bug real: aplicar uma pilha de joia empilhada num item sumia a pilha
  inteira porque esse passo faltava (só não aparecia com joia não-empilhável, porque aí
  o item realmente era destruído mesmo).

## Assets: bancos externos e ferramenta de conversão

**Ferramenta:** `tools/muimg.py` converte as imagens do MU para formatos editáveis e de
volta (round-trip byte-idêntico — preserva o cabeçalho original em arquivos `.header`):

```powershell
python tools\muimg.py unpack "client-game\Data\Interface" -o pasta-editavel
# edita os .jpg/.tga em qualquer editor de imagem
python tools\muimg.py pack pasta-editavel -o "client-game\Data\Interface"
```

Formatos (confirmados no código do cliente, `ZzzTexture.cpp` / `GlobalBitmap.cpp`):
`.OZJ` = 24 bytes de header + JPEG · `.OZT` = 4 bytes + TGA · `.OZB` = 4 bytes + BMP.

**Clientes de outros servidores nos Downloads do Felipe** — fonte de assets para
customização (interface, sons, mapas, modelos). NÃO são do projeto, só referência:

| Pasta | Conteúdo |
|---|---|
| `C:\Users\felip\Downloads\Mudream.online (28.05.26)\Mudream.online\Data` | 30k arquivos, 3.1 GB. **Season 6 — compatível com o cliente.** ~13k OZJ + 2.5k OZT + modelos `.bmd` em formato padrão (usáveis; ver `Monster\CustomMonsters\`, ~220 modelos custom — foi de lá que veio o Abbadon do Muggron). Set visual "Abyssal" (`Item\CustomItem\Skin\Abyssal`). O mapa **Shadow Abyss** (`World2`/`Object2`) é **montável** — só o `.att`/`.map` são cifrados (regeneráveis); o resto (obj, OZB, tiles, bmd) é padrão. Ver a seção de mapas abaixo. Os ~1.086 `.tdream/.pdream/.jdream` são a interface deles (cifrada) — **a cifra é trivial: XOR de chave 3 bytes `58 B6 85` sobre TGA/JPG/PNG padrão** (ver seção "Interface do Mudream" abaixo), então a arte de UI deles é toda extraível se um dia quisermos reaproveitar algo visual. |
| `C:\Users\felip\Downloads\MuPad 10-07-26\MuPad\Data` | 22k arquivos, 1.8 GB. `Interface\` já extraída para `C:\Users\felip\Desktop\MuPad-Interface` (748 imagens: telas de login, ícones de skill, backpanels, GFx, InGameShop, MacroUI). |

Regras ao usar: **backup antes de sobrescrever**; asset com o mesmo nome do original é
substituição direta e segura; asset novo (de season mais recente) pode exigir mudança no
C++ e costuma crashar o cliente se o formato do `.bmd` for incompatível — o `MuError.log`
do `client-game` diz qual arquivo falhou.

### Interface do Mudream (`.tdream/.pdream/.jdream`) — cifra rachada (jul/2026)

A interface do Mudream é cifra **trivial**: **XOR de chave de 3 bytes por cima de um arquivo
de imagem padrão**, com uma **chave por formato** (cada uma derivada da assinatura do formato):
- `.tdream` = TGA → chave **`58 B6 85`** (assinatura `00 00 02`)
- `.jdream` = JPG → chave **`8D 39 1C`** (assinatura `FF D8 FF`)
- `.pdream` = PNG → chave **`3A EC 29`** (assinatura `89 50 4E 47`)

Decripta: `plain[i] = cipher[i] ^ key[i%3]`. Ferramenta: **`tools/dreamimg.py`** (lista
dimensões ou extrai tudo com `--extract`). Provas: `mini_map_ui_cancel.tdream` → TGA 144×232;
`accept_box01.jdream` → JFIF; `CollectionItemIcon.pdream` → assinatura PNG. Todos batem.

Uso prático: decriptar `.tdream` → salvar como `.OZT` (é só prefixar 4 bytes de header OZT,
ex.: `00 00 02 00`, no TGA); `.jdream` → `.OZJ` (24 bytes de header) ou usar o JPG direto;
`.pdream` → PNG direto. Aí o nosso cliente lê. **TODA a arte de UI do Mudream (~1.086
arquivos: telas de login, molduras, ícones, painéis) é reaproveitável.** Extração completa
(~975 imagens) já feita em `C:\Users\felip\Desktop\Mudream-Interface-PNG` (não versionado).

Fronteira importante (regra geral do projeto): **asset (arte/modelo/som) é portável; sistema
(comportamento) não** — copiar a IMAGEM de uma janela/ícone é fácil (extrair + apontar, tipo
o banner "Shadow Abyss" e o minimapa); fazer aquilo FUNCIONAR como feature (janela nova com
lógica) é código no nosso cliente C++, por-feature (tipo Jewel Bank e mini-mapa). A cifra
ModulusCrypto (`tools/bmdconv.cpp`) NÃO se aplica aqui — a UI usa esse XOR de 3 bytes, bem
mais simples.

**Assets proprietários trocados NÃO são versionados** (mesma regra do `Data/`). Registrar
aqui a origem para poder refazer após recriar o `client-game`. Trocas aplicadas:

- Mini-mapa de Lorencia (o que abre no Tab): `client-game\Data\World1\mini_map.OZT`
  substituído pelo do MuPad (`Downloads\MuPad 10-07-26\MuPad\Data\World1\mini_map.OZT`,
  ~4 MB, mais detalhado). Refazer: copiar esse arquivo por cima.
- Boss Muggron: `client-game\Data\Monster\Monster218.bmd` = `Abbadon.bmd` do Mudream
  (`Downloads\Mudream.online (28.05.26)\...\Data\Monster\CustomMonsters\`), mais as 4
  texturas dele `daimer462.ozj / daimer4621.ozt / daimer4621_R.ozj / daimer462_R.ozj`
  copiadas pra `Data\Monster\`. Linha `700	1	"Muggron"` adicionada antes do `end` em
  `client-game\Data\Local\Eng\NpcName_Eng.txt` (backup `.bak-muggron` ao lado).

## Mapas de terceiros: o que dá e o que não dá (investigado jul/2026)

Tentativa de portar o **Shadow Abyss** do Mudream — **inviável: o mapa é cifrado por eles.**
NÃO é diferença de season (o Mudream é S6 igual ao nosso). A prova: os outros mapas deles
(World1/3/4...) estão no formato clássico idêntico ao nosso (65.540 B, header `8be5...`) —
**só o Shadow Abyss** está protegido, porque é o mapa-assinatura deles. Medições:
`EncTerrain2.att` = header `ATT\x01` (42 B) + payload de 131.072 B = 256×256×2 (atributos
16-bit); `EncTerrain2.map` = header `MAP\x01` (40 B) + 196.608 B = 256×256×3 (tiles). Os
tamanhos batem certinho com um mapa completo, então a geometria toda está lá — mas o payload
está **realmente criptografado** (byte mais comum ~2-3%; num `.att` normal 0x00/0x04 domina),
com o header provavelmente carregando chave/IV. Não abre com o XOR `MapFileDecrypt`, nem cru,
nem com `webzen#@!01...`/3DES. Reverter a cifra é um projeto à parte.

(Nosso cliente S6 só lê o formato clássico de qualquer forma: `OpenTerrainAttribute` em
`ZzzLodTerrain.cpp` faz XOR `MapFileDecrypt` e exige tamanho 65.540/131.076 B; o servidor
embute `Resources\Terrain{N+1}.att` cru de 65.539 B.)

**Revisão (jul/2026) — o mapa É montável, só os 2 arquivos cifrados que se regeneram.**
Reanálise mais rigorosa: dos 9 tipos de arquivo do World2, **só `.att` e `.map` têm a cifra
própria** (header `ATT\x01`/`MAP\x01` + 40-42 B, entropia ~7,0). Todo o resto é formato
clássico aberto e usável direto: **`EncTerrain2.obj` decripta 100%** com o `MapFileDecrypt`
clássico (8.494 objetos, posições/ângulos sãos), e `TerrainHeight.OZB`, `TerrainLight.OZB`,
tiles e `Object2\*.bmd` são padrão. Prova de que só os dois estão protegidos de verdade: a
saída do cifrador clássico tem entropia **7,997** (o World1 e o `.obj` do World2 decriptam
limpos); o payload do `.att`/`.map` do World2 resiste a **todo** seed (0-255), offset (0-79)
e fase de chave, e a análise por-posição descarta substituição simples — é cifra real com
chave por-arquivo (não quebrável sem o binário deles).

Mas **não precisa quebrar**: os únicos dois arquivos travados são justamente colisão (`.att`)
e índice de textura do chão (`.map`), que dá pra **gerar do zero** no formato clássico —
tenho o relevo (OZB) e todos os 8.494 objetos como base. Receita e ferramentas validadas:
- `MapFileEncrypt`/`Decrypt` (XOR encadeado de 16 B, `ZzzLodTerrain.h`) + `BuxConvert`
  (XOR `FC CF AB`, só no `.att`) portados pra Python; round-trip confere byte-a-byte e
  decripta o World1 real recuperando o tile-sentinela (`[123*256+135]==5`).
- **Armadilha crítica**: o cliente exige `iMapWorld == iResult` (MapManager.cpp:1231/1294) —
  o byte de número-de-mapa **embutido** no `.att`/`.map` tem que ser igual ao número da
  pasta (`WorldActive+1`), senão "file corrupted" e fecha. Ex.: servidor map 95 → pasta
  `World96` → byte embutido **96**.
- Carregamento de terreno é **genérico** (`World%d`/`EncTerrain%d`, `Object%d\Object01.bmd`
  com zero à esquerda p/ <10) — nenhum código C++ por-mapa é preciso pra carregar. O enum
  `ENUM_WORLD` vai até 81, mas `m_mapImgPath` é `std::map` (chave nova é segura).

**Montado em jul/2026** — mapa nº **95** ("Shadow Abyss"), pasta cliente **World96**
(regra `WorldActive+1`). Client-side (`client-game\`, não versionado, verificado relendo
os arquivos colocados): `Data\World96\` (terreno + `.att`/`.map` gerados + `.obj` do Mudream
renomeado) e `Data\Object96\` (99 modelos/texturas do Object2). `.att` = tudo caminhável +
safezone central; `.map` = TileGrass01 (índice 0) em tudo. Refazer após recriar `client-game`:
`python tools\genmap.py 96` + copiar World2/Object2 do Mudream (ver `tools/assemble` no
scratchpad, ou copiar à mão pulando os `EncTerrain2.att/.map` cifrados).

**Fix da iluminação (chão branco → texturado):** o Mudream entrega `TerrainLight.OZB`
(BMP), mas nosso cliente carrega a luz via `OpenJpegBuffer` = **OZJ** (World1 usa
`TerrainLight.OZJ`). Sem OZJ a luz não carrega e o chão fica branco. Converter:
extrair o BMP (pular 4 B do OZB) → JPEG (System.Drawing no PowerShell) → prefixar
24 B de header OZJ (copiado de um OZJ que funciona) → salvar `World96\TerrainLight.OZJ`.
(TerrainHeight continua OZB, que o cliente lê; só a **luz** é OZJ.)

**Colisão e texturas REAIS — `.att`/`.map` também eram ModulusCrypto (jul/2026):** a cifra
própria do Mudream no `EncTerrain2.att`/`.map` (que antes eu não abria) é a **mesma
ModulusCrypto** do BMD v14 — só com um header `ATT\x01`/`MAP\x01` (4 B) na frente. Depois
dos 4 B, o payload é `[algo_2][algo_1][key_2][data]` (confirma: bytes `06 04` no att, `04 03`
no map = algos <8). Decriptar: `bmdconv.exe modulus <arquivo> <saida> 4`. O `.map` sai
plaintext (v0, map121, 8 índices de textura reais); o `.att` sai 16-bit e ainda precisa de
**BuxConvert** (XOR `FC CF AB`) → header `00 79 FF FF`, 45% paredes reais. Reempacotado no
formato clássico do nosso cliente (com o byte de mapa trocado pra 96): World96 agora tem a
**colisão e as texturas de chão reais** do Shadow Abyss, não mais as geradas. O `.att` cru do
servidor (`Resources\Terrain96.att` + coluna `TerrainData` no banco) e o spawn gate (safezone
real ~124,120) também foram regenerados da colisão real. **Isto supera a nota antiga de que a
cifra do mapa era "não quebrável" — era ModulusCrypto o tempo todo.**

**Fix das estruturas — cifra BMD v14 rachada (jul/2026):** os 68 objetos do Object2 são
**BMD v14** e nosso cliente só lê v10/v12 (ZzzBMD.cpp: v14=0x0E é "not yet supported").
v14 NÃO é formato diferente, é a mesma estrutura com a cifra **ModulusCrypto** (chave
`webzen#@!01webzen#@!01webzen#@!0`). Descoberto via MuClientTools (`_src_/Core/MuCrypto.cpp`):
o payload após `BMD 0x0E <int32 size>` é `[algo_2][algo_1][key_2 32B][data]`; algo_1/2 (0-7)
escolhem 1 de 8 cifras de bloco do Crypto++ (TEA/3Way/CAST128/RC5/RC6/MARS/IDEA/GOST) — os
68 arquivos usam **todas as 8** (random por arquivo). `ModulusDecrypt`: decripta com algo_1
os blocos das bordas/meio (revela key_2), depois com algo_2 o bloco de dados; miolo em
`tools/bmdconv.cpp`. Conversor **v14→v12**: `ModulusDecrypt` → `MapFileEncrypt` (XOR do v12)
→ regravar `BMD 0x0C ...`. Assim o cliente lê sem recompilar. Build/uso:
`pacman -S mingw-w64-x86_64-crypto++` (MSYS2) e
`g++ -O2 -std=c++17 tools\bmdconv.cpp -o bmdconv.exe -lcryptopp`, depois
`bmdconv.exe <Object2_do_Mudream> <Object96>`. Validado: 68/68 convertem e reabrem como v12
com Name `.smd` e mesh/bone sãos; as texturas que os modelos pedem (`deep_wall*`, `cobweb`,
`BosBB`, `squid*`...) já vêm no Object2 como OZJ/OZT. **Isto substitui a nota antiga
"v14/v15 não (crasha)" — v14 agora é conversível.**
- **Texturas compartilhadas faltando:** vários modelos pedem texturas que o Mudream guarda
  em OUTRAS pastas (Object3/8/139/...) e NÃO copiou pra Object2 — ex.: `bons.jpg`, `g01.jpg`.
  Sem elas o cliente dá popup **`LoadBitmap Failed: Data\Object96\<tex>`** (bCheck=true em
  `OpenTexture`), que fecha o jogo se clicar Não. Ferramenta `tools/fixtex.py`: extrai os
  nomes de textura de todos os `.bmd` convertidos, e pra cada uma ausente no Object96 procura
  na árvore inteira do Mudream (`os.walk`) e copia. Rodar até dar "nenhuma". (O popup NÃO vai
  pro `MuError.log` — só `MessageBox` —, então tem que caçar pelo nome, não pelo log.)
  `tools/parsetex.py` faz o parse exato do campo `FileName[32]` no fim de cada malha do BMD
  (offsets on-disk x86: Vertex 16 B, Normal 20 B, TexCoord 8 B, Triangle_t2 64 B); ~8/68
  modelos desalinham (structs variantes) e caem no fallback de string-scan do `fixtex`.
- **Folhas:** nosso cliente pede `leaf01/leaf02` no World96 (efeito de folhas caindo) que o
  Shadow Abyss do Mudream não tinha — copiar de `World1\` (só "file not found" no log, não é
  fatal; sem elas não cai, só não renderiza folha).
- **Popup `LoadBitmap Failed: Data\` (caminho vazio) — fix no código:** a tela de nome-do-mapa
  (`CUIMapName`, o banner que aparece ao entrar) faz `LoadBitmap(m_mapImgPath[WorldActive])`;
  `m_mapImgPath` é um `std::map` só com os mapas conhecidos (hardcoded em `SetImagePath`), então
  pra World96 o `operator[]` devolve **string vazia** → `LoadBitmap("")` = `"Data\"` → popup
  (não-fatal, mas fecha se clicar Não). Fix em `UIMapName.cpp` (~L156): só chamar `LoadBitmap`
  se `szImgPath[0] != '\0'`. **Exige recompilar o cliente** (não tem fix por dado — o caminho é
  vazio). Vale pra qualquer mapa custom sem entrada no `m_mapImgPath`.
  **Banner de nome próprio (jul/2026):** adicionada entrada `m_mapImgPath[95] = "...shadowabyss.tga"`
  em `InitImgPathMap` + arte `shadowabyss.OZT` (166×90, TGA 32-bit, dourado, gerada com
  System.Drawing) em `Data\Local\{Eng,Por,Spn}\ImgsMapName\`. Agora o Shadow Abyss mostra o
  banner "Shadow Abyss" ao entrar, igual aos mapas oficiais. (O código pede `.tga`, o cliente
  resolve pra `.OZT`.) Refazer a arte: `tools/` (script no scratchpad).
- **Baú do Vault (armazém pessoal):** é o NPC **240 "Baz The Vault Keeper"** (`NpcWindow.VaultStorage`),
  o mesmo das cidades. Adicionado spawn em 123,122 (safezone) no mapa 95 — `MonsterSpawnArea`
  no banco + `CreateNpcSpawns` no `ShadowAbyss.cs`. NÃO precisa mexer no cliente (ele já
  renderiza o NPC 240). Só reiniciar o servidor. Clicar abre o Vault da conta.
- **Entrada na lista de Move (tecla M):** a lista da janela de move é **client-side**, do
  arquivo `Data\Local\<ML>\movereq_<ML>.bmd` (e o `Movereq.bmd` sem idioma) — `int count` +
  N registros de **84 bytes** com **BuxConvert** (XOR `FC CF AB`); struct
  `<i(index) 32s(main) 32s(sub) i(reqLvl) i(maxLvl) i(zen) i(gateNum)>`. A **ordem da janela =
  ordem do arquivo**; os últimos registros costumam ser slots vazios (idx=0) de reserva. O
  cliente envia o campo **`index`** no warp (`SendWarpCommandRequest`), que tem que casar com a
  **`WarpInfo.Index` do servidor** (Shadow Abyss = 49); `iGateNum` é só display. Adicionado o
  registro "Shadow Abyss" (index 49, lvl 1, 5000 zen) logo após "Devias4" nos 4 arquivos —
  dado puro, sem recompilar. Refazer após recriar `client-game`: script no scratchpad (parse
  count+registros, insere após Devias4, consome 1 slot vazio pra manter o tamanho).
  **Arena removida (jul/2026):** registro de warp index 1 tirado dos 4 movereq (backups
  `.bak-arena`) e a entrada "Arena" apagada da `WarpInfo` (banco + seed `VersionSeasonSix/
  Gates.cs`) — jogador não chega nem por M, nem `/move arena`, nem `/warp` (o `GetWarpInfo`
  só resolve o que está na warp list; GM ainda vai com `/move <char> 6`). No `Movereq.bmd`
  raiz (japonês) o registro se acha pelo **index**, não pelo nome.
- **Minimapa (Tab):** nosso sistema usa `World<N>\mini_map.OZT` (igual à troca do Lorencia).
  O carregamento é **genérico** (`MapManager.cpp:1507` chama `LoadImages("World<N>")` ao entrar
  no mapa) — só o arquivo basta, sem código C++ por-mapa. O Mudream guarda os minimapas como PNG
  em `Interface\NaviMap\Navimap<N>.png` (Navimap02 = World2 = Shadow Abyss; Navimap139 = Arcane
  Nexus). Converter PNG→`mini_map.OZT` = decodificar o PNG (zlib puro, sem PIL) → TGA 32-bit
  bottom-up BGRA (imgtype 2, depth 32, descriptor `0x00`, igual ao World1) → prefixar 4 B de
  header OZT `00 00 02 00`. Ferramenta: `png2minimap.py` no scratchpad. **Arcane Nexus (World98)
  feito (jul/2026):** `Navimap139.png` (512×512) → `Data\World98\mini_map.OZT`. Com a rotação
  de 45° removida (`MMP_ROTATION=0`, ver seção do mini-mapa acima), a arte aparece reta/norte-
  pra-cima igual à miniatura — sem mais ficar torto.
  **Orientação (transpose) resolvida por correlação com a colisão (jul/2026):** o marcador do
  herói é pintado numa **convenção fixa** do motor (eixos trocados). A arte de minimapa do
  Mudream (Navimap) é pintada noutra convenção, então nos mapas portados (Shadow Abyss, Arcane
  Nexus) o herói saía **transposto** (andava pra esquerda, aparecia em cima) — os mapas vanilla
  ficam certos. Fix por DADO (sem recompilar):
  1. **Ground truth = `Terrain{N}.att` do servidor** (formato `00 FF FF` + 65536 B,
     `andável = (v & 0x0C)==0`). Confirmado que bate byte-a-byte (match 1.000, transform
     identidade) com o att do **cliente** decodificado (`MapFileDecrypt` + **`BuxConvert` sobre o
     buffer inteiro**, header 4 B, `TerrainWall[i]=buf[4+i]`) — logo o att do servidor está no
     mesmo frame do terreno desenhado e do marcador.
  2. **Convenção do motor E**: calibrar correlacionando brilho-da-arte × andável em **vários
     mapas vanilla** (World2/3/4/5/8/9/11) — **7/7 votam `E=(swap=1, flipU=0, flipV=0)`**,
     |corr| 0.53–0.90 (unânime; um mapa só, ex. World1, dá sinal fraco e engana).
  3. **Achar a diedral do PNG**: buscar a transformação (das 8) que, aplicada ao Navimap, maximiza
     a correlação **sob E**. Os dois mapas do Mudream deram a MESMA: **`swap=1, flipU=1, flipV=0`**
     (Arcane Nexus corr +0.60; Shadow Abyss +0.32, mais baixo só porque o mapa é esparso).
  Ferramentas no scratchpad: `calib.py` (calibra E + mostra nativo do Navimap) e
  `fix_navimap.py` (aplica a diedral, regrava o OZT com header OZT+TGA bottom-up, auto-verifica
  relendo). **Feito jul/2026 para World98 (Navimap139→Terrain98) e World96 (Navimap02→Terrain96).**
  ARMADILHA: o cliente só relê o `mini_map.OZT` quando **troca de mapa** (`LoadImages` em
  `MapManager.cpp:1507`) — reabrir o Tab ou reabrir o jogo parado no mesmo mapa mostra o cache
  antigo. Pra testar depois de regravar: **trocar de mapa e voltar** (ou relogar).

Server-side (versionado, compila com 0 erros):
- `Resources\Terrain96.att` — `.att` **cru do servidor** (formato ≠ cliente: 3 B header
  `00 FF FF` + 65536 B; 0=caminhável, 1=safezone, resto=bloqueado), embutido no `.csproj`
  (`<None Remove>` + `<EmbeddedResource Include>`). Servidor procura `Terrain{Number+1}` =
  Terrain96 para o map 95 (`TerrainUpdateHelper`).
- `VersionSeasonSix\Maps\ShadowAbyss.cs` (Number=95) — cria spawn gate na safezone central
  (125..131) e uma entrada de warp (índice 49) no `AdditionalInitialization`. Registrado em
  `GameMapsInitializer` (para inits novos).
- `Updates\AddShadowAbyssMapUpdatePlugIn.cs` (`UpdateVersion.AddShadowAbyssMap = 97`) —
  aplica no banco existente instanciando o `ShadowAbyss` e chamando `Initialize()`+`SetSafezoneMap()`.

**Para jogar (aplicar + testar):** (1) reiniciar o servidor com o binário recompilado;
(2) aplicar o update **"Add Shadow Abyss custom map"** pelo painel admin (localhost:5000,
página Updates) — updates de dados não rodam no boot; (3) entrar no jogo e teleportar com
**`/move 95`** (ou `/move "Shadow Abyss"`), ou usar a lista de Move/warp. O chão fica grama
uniforme e sem monstros (primeira versão); paredes reais e blend de texturas exigiriam o
`.att`/`.map` originais (cifrados) ou edição manual.

Conclusão prática revisada: **modelos, texturas E o layout de objetos de terceiros são
portáveis; a colisão e o tile-map cifrados NÃO se copiam, mas se regeneram** — um mapa custom
cifrado pelo dono vira jogável sem reverter a cifra, só recriando esses dois arquivos.

### Cifra "DTE" do Mudream — RACHADA por engenharia reversa (jul/2026)

Alguns mapas-assinatura do Mudream (ex.: World139) têm **TODOS** os arquivos cifrados com
uma cifra própria "DTE" (todo arquivo começa com bytes `44 54 45` = "DTE"). Diferente do
Shadow Abyss (só `.att`/`.map` cifrados), aqui terreno, altura, tiles, luz, modelos e minimapa
estão todos protegidos. **Rachada via disassembly do `MU.exe` x64 deles (capstone):** a rotina
`sub_140062060` lê o verbyte no offset +3 e decripta. A cifra é:
1. **Header 4 bytes**: `DTE` + verbyte.
2. **Camada 1 (XOR)**: XOR do payload com chave de 6 bytes `20 36 0A 91 D3 C6` (o offset do
   payload começa no índice 1 da chave, pois o XOR cobre desde o byte 3 do arquivo).
3. **Camada 2 (block cipher ECB)**: ModulusCrypto — `algo = verbyte & 7`, chave global de
   32 bytes extraída do binário (`5C 75 A6 15 B5 4F 66 3A 01 B5 A2 70 B8 F1 85 52 F0 5A F1 D8
   87 D2 DD CD CA 01 D2 ED CB 27 A5 80`). Mapa algo→cipher do Crypto++:
   `0→MARS, 1→TEA, 2→RC5, 3→CAST128, 4→IDEA, 5→GOST, 6→RC6, 7→3Way` (TEA/RC5/CAST/IDEA/GOST
   com bloco de 8 B; MARS/RC6 de 16 B; 3Way de 12 B; chave 32 B pra GOST, 16 pro resto).
   Descoberto testando cada cipher contra o OZB (plaintext conhecido = header BMP do World1).

**Ferramenta: `tools/dteconv.cpp`** (build: `g++ -O2 -std=c++17 tools/dteconv.cpp -o dteconv.exe
-lcryptopp`) — `dteconv <in> <out>` ou `dteconv -d <dir_in> <dir_out>`. Decripta a camada DTE;
para `.att`/`.map`/`.obj`/`.bmd` o resultado ainda é o formato clássico (aplicar `MapFileDecrypt`
+ Bux depois). Os BMD saem **v12** direto (o cliente lê sem conversão). **Isto supera a nota de
que a cifra do World139 era "não quebrável" — era ModulusCrypto+XOR o tempo todo.**

Armadilhas ao portar um mapa DTE-decriptado (aprendidas no Arcane Nexus/World139):
- **OZJ/OZT vêm CRUS**: o Mudream salva OZJ = JPEG puro (FF D8 no byte 0) e OZT = TGA puro,
  mas nosso cliente **pula 24 bytes (OZJ) / 4 bytes (OZT)** esperando o header vanilla
  (`GlobalBitmap.cpp` LoadImage). Sem o header ele lê do meio do JPEG → "OpenTexture Failed".
  Fix: **prefixar 24 B (OZJ) / 4 B (OZT)** em todo arquivo cru (conteúdo do header é ignorado).
- **JPEG EXIF não carrega**: texturas `FF D8 FF E1` (EXIF/APP1) falham no turbojpeg do cliente;
  só `FF D8 FF E0` (JFIF/APP0). Re-encodar via System.Drawing (baseline JFIF).
- **Texturas PNG**: BMDs referenciam `.png` (que o cliente não lê — só `.jpg`→OZJ e `.tga`→OZT).
  Converter os `.png` pra OZT (TGA 32-bit + header 4 B) **e** patchar o BMD trocando `.png`→`.tga`
  no campo FileName (decripta v12, replace, re-encripta). Plantas/decoração usam isso.
- **TerrainHeight.OZB**: o Mudream tem header BMP de 1078 B (arquivo 66618); o cliente quer 1080
  (arquivo 66620). Reconstruir = header de 1084 B de um OZB que funciona (World1) + as 65536
  alturas do Mudream `[1082:]`. TerrainLight vem `.ozj` → renomear pra `.OZJ`.
- **Afundamento nas pontes**: o Mudream põe pontes como objetos sobre void de altura 0 (o
  cliente deles anda no objeto; o nosso anda no terreno). Fix por dado no OZB: (a) propagar a
  altura pelos tiles ANDÁVEIS (att 0/1) pra nenhum ficar >25 abaixo do vizinho andável mais
  alto (preserva rampas suaves); (b) levantar a **borda do void** (tiles bloqueados adjacentes
  a andáveis) até a altura do vizinho, senão a interpolação da beirada afunda o personagem.
  Mapeamento att↔OZB é **sem-flip** (mesmo índice `y*256+x`); confirmado porque a rampa andável
  bate com a colisão só assim.

**Dois mapas montados assim (jul/2026):**
- **Dream Land** — mapa **96** (cliente `World97`), do **World107** do Mudream (formato aberto,
  sem DTE). `DreamLand.cs` + `AddDreamLandMapUpdatePlugIn` (UpdateVersion 98) + `Terrain97.att`.
  Warp index 50, spawn na safezone oeste (9-13,78). Banner `dreamland.OZT`.
- **Arcane Nexus** — mapa **97** (cliente `World98`), do **World139** DTE-decriptado (o templo
  circular real, com colisão/texturas/estruturas 3D verdadeiras). `ArcaneNexus.cs` +
  `AddArcaneNexusMapUpdatePlugIn` (UpdateVersion 99) + `Terrain98.att`. Warp index 51, spawn na
  safezone central do templo (120-124,134-136). Banner `arcanenexus.OZT`.
  NPCs no mapa (em `CreateNpcSpawns`): Vault Keeper (240) em 122,133 e **Chaos Machine / Chaos
  Goblin (238) em 126,169** (`AddArcaneNexusChaosMachineUpdatePlugIn`, UpdateVersion 100). O
  Chaos Goblin é o NPC **238** no OpenMU (`NpcWindow.ChaosMachine`) — não 251. Cliente já
  renderiza os dois, sem mudança C++.
  **NPCs de cidade (jul/2026, `AddArcaneNexusNpcsUpdatePlugIn`, UpdateVersion 101):** Potion Girl
  Amy (**253**) em 199,43, um **2º Vault Keeper** (240) em 221,40, Pasi The Mage (**254**) em
  209,31 olhando pra **Leste** (direita da tela) e Eo the Craftsman (**243**) em 204,49 olhando
  pra **Sul**. Idempotência por NPC+coordenada (não só número — o mapa já tem outro Vault). Todos
  com ícone próprio no minimapa (`NpcSpots_World98.txt`).
  **Dark Wizard nasce aqui:** `GameLogic/PlugIns/DarkWizardStartInArcaneNexusPlugIn.cs`
  (`ICharacterCreatedPlugIn`) troca o `CurrentMap`/posição do DW recém-criado pra mapa 97,
  248,24 (safezone). É plugin auto-descoberto (`[PlugIn]`), não precisa aplicar update. Outras
  classes seguem no `HomeMap` padrão.
  Ambos entram na tecla M (registro no `movereq_*.bmd`) e no `/move`. Client-side (World97/98,
  Object97/98, banners, movereq) NÃO versionado — refazer com os scripts do scratchpad
  (`assemble_both.py`, `fix_ozheader.py`, `reencode_jfif.ps1`, `png2ozt_batch.ps1`,
  `patch_bmd_png.py`, `fix_holes2.py`) após recriar `client-game`.

**Marca d'água "www.mudream.online" removida do Arcane Nexus (jul/2026):** o Mudream planta a
URL como **decal 3D no chão** (objeto flat, `.bmd` de exatamente **680 B** = quad + textura),
não como tile pintado. No World98 eram **4 instâncias**, em 2 modelos: **type 93**
(`Object94.bmd`) em tile 126,5·166 e 126,5·87; **type 96** (`Object97.bmd`) em 142,8·142,6 e
110·110. Removidas editando o `EncTerrain98.obj`: decifrar (`MapFileDecrypt`, XOR encadeado de
16 B), apagar os registros de 30 B cujo `type` está no set, decrementar o `count` do header,
re-cifrar (inverso do XOR — round-trip byte-idêntico). Script `remove_wm.py` no scratchpad
(`REMOVE_TYPES={93,96}`); backup `.bak-mudream-wm` (guarda o original com as 4). Refazer após
recriar `client-game`. Achar decals de watermark = varrer o `.obj` por objetos cujo `.bmd`
tenha ~680 B e esteja flat no chão. Os outros mapas Mudream (World96/97) podem ter os mesmos.

## Bosses customizados (receita validada com o Muggron, jul/2026)

O Muggron (número 700) é um boss em Lorencia: 10 no mapa, cada um nasce em ponto
aleatório **fora de safezone** (o `MonsterSpawnArea` 0..255 usa `IsValidSpawnPoint`,
que valida walkable+não-PZ), respawna **1h após a própria morte** em novo ponto
(`MonsterDefinition.RespawnDelay`) e dropa **sempre 1 excellent aleatório**
(`DropItemGroup` com `Chance=1.0` + `ItemType=SpecialItemType.Excellent`, sem
PossibleItems = item sorteado pelo level do monstro). NÃO precisa de plugin de evento —
é só dado (definição+spawn), o respawn é o sistema padrão.

Para criar outro boss (número novo `N`, livre nos dois lados — conferir NpcName e seed):

1. **Servidor**: copiar `Updates/AddMuggronBossUpdatePlugIn.cs` (novo GUID + entrada no
   `UpdateVersion`). Updates de dados NÃO aplicam no boot — aplicar pelo painel admin
   (página Updates) ou direto no banco via SQL (modelo do Muggron: MonsterDefinition +
   7 MonsterAttribute + DropItemGroup + MonsterDefinitionDropItemGroup + MonsterSpawnArea
   + marcar em ConfigurationUpdate). IDs úteis: GameConfiguration
   `00000001-0001-0000-0000-000000000000`, Lorencia `00000300-...`; AttributeDefinition
   por `Designation` ('Level', 'Maximum Health', ...). Reiniciar o servidor depois
   (config é cacheada em memória).
2. **Cliente — modelo**: escolher um `.bmd` de monstro (fonte principal:
   `Mudream...\Data\Monster\CustomMonsters\` — ~220 modelos custom: Abbadon, Cerberus,
   DevilLord, LordOfDarkness, Reaper, série golden*, TERA_BOSS...). Copiar pra
   `client-game\Data\Monster\Monster{M+1}.bmd` onde `M` = próximo slot livre do
   `EMonsterModelType` (Muggron usou 217 → `Monster218.bmd`; capacidade 400). Descobrir
   as texturas que o bmd referencia (v12 é criptografado — decriptar com o XOR de
   `MapFileDecrypt`/`ZzzLodTerrain.h` e procurar strings `.jpg/.tga`) e copiá-las junto.
   BMD v12/v10 o cliente lê; v14/v15 não (crasha — `MuError.log` aponta o arquivo).
3. **Cliente — código** (3 pontos): entrada no `EMonsterModelType` + alias `MODEL_X` em
   `_enum.h`; nome na tabela `s_names` de `GetMonsterModelName` (`ZzzOpenData.cpp`, tem
   static_assert); `case MONSTER_X:` no switch de `CreateCharacterPointer`
   (`ZzzCharacter.cpp`) com `OpenMonsterModel` + `CreateCharacter` + escala. Enum
   `MONSTER_X = N` no `EMonsterType`.
4. **Cliente — nome**: linha `N	1	"Nome"` antes do `end` em
   `Data\Local\Eng\NpcName_Eng.txt` (arquivo texto, sem recompilar).

## Convenções

- Commits em português.
- Mecânica/balanceamento → `server/` (preferir painel admin; dados iniciais em
  `server/src/Persistence/Initialization`).
- Visual/UI do jogo → `client-src/` (ex.: mini-mapa em
  `src/source/UI/NewUI/HUD/NewUIMiniMap.cpp`, teclas em `NewUIHotKey.cpp`).
- Site: Blade + Tailwind (tema dark/dourado da home: bg `#12100e`, dourado `#c9a24b`).
