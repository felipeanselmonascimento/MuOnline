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
- **Zoom com roda do mouse**: 6 níveis (`m_Lenth` 240–1800); nível 0 = overview do mapa
  inteiro ancorado no centro do mapa; demais níveis centrados no herói.
- **Auto-walk**: clique direito no mapa calcula rota real (BFS 8-direções sobre
  `TerrainWall`, sem corner-cutting) em `client-src/src/source/GameLogic/AutoWalk.cpp`,
  desenha tracejado pela rota e o herói segue por segmentos de ~9 tiles
  (`PathFinding2` + `SendMove`, hook por frame em `MoveHero()`). Botão esquerdo cancela;
  troca de mapa/morte cancela; desvio grande da rota recalcula.
- O mini-mapa é desenhado com **rotação de 45°** (para alinhar com a câmera isométrica);
  toda conversão clique↔tile passa por `GetViewAnchor`/`MouseToTile` — mudanças de
  layout devem manter essas funções consistentes com o render.
- Cuidado com `RenderColor`: desliga texturização; restaurar com
  `DisableAlphaBlend(); EnableAlphaTest();` antes de desenhar botões/imagens.

## Jewel Bank (feature própria, jul/2026)

Banco de joias por conta (compartilhado entre personagens). Tecla **J** (ou `/jbank`,
`/banco`) abre/fecha a janela "Jewels Bank": **11 barras flutuantes empilhadas**
(164x264, centralizada, sem painel de fundo nem moldura) — barra de título +
10 tipos de joia com ícone 3D, quantidade e seta dourada de saque (1); fecha com
J/ESC (não tem X). Clicar na barra abre popup com campo de quantidade (abre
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
- **Skin**: arte própria "relicário antigo" (feita em PNG → TGA 32-bit sem compressão
  → OZT) em `client-game\Data\Local\JewelBank\` — `jb_row.OZT` (barra 164x24, também é
  a barra de título), `jb_arrow.OZT` (seta 3 estados 20x23), `jb_btn.OZT` (botão
  dourado 62x22, texto escuro por cima), `jb_popup.OZT` (fundo do popup 150x118) —
  índices `BITMAP_JEWEL_BANK_BEGIN`; fontes TGA versionadas em
  `client-src/mulipex-data/JewelBank/`. Não usa mais as peças `newui_item_back*`.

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
| `C:\Users\felip\Downloads\Mudream.online (28.05.26)\Mudream.online\Data` | 30k arquivos, 3.1 GB. **Season 6 — compatível com o cliente.** ~13k OZJ + 2.5k OZT + modelos `.bmd` em formato padrão (usáveis; ver `Monster\CustomMonsters\`, ~220 modelos custom — foi de lá que veio o Abbadon do Muggron). Set visual "Abyssal" (`Item\CustomItem\Skin\Abyssal`). ⚠️ O mapa **Shadow Abyss** (`World2`/`Object2`) **NÃO é utilizável** — ver a seção de mapas abaixo. Os ~1.086 `.tdream/.pdream/.jdream` são a interface proprietária deles (cifrada), irrelevante já que fazemos a nossa. |
| `C:\Users\felip\Downloads\MuPad 10-07-26\MuPad\Data` | 22k arquivos, 1.8 GB. `Interface\` já extraída para `C:\Users\felip\Desktop\MuPad-Interface` (748 imagens: telas de login, ícones de skill, backpanels, GFx, InGameShop, MacroUI). |

Regras ao usar: **backup antes de sobrescrever**; asset com o mesmo nome do original é
substituição direta e segura; asset novo (de season mais recente) pode exigir mudança no
C++ e costuma crashar o cliente se o formato do `.bmd` for incompatível — o `MuError.log`
do `client-game` diz qual arquivo falhou.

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

Conclusão prática: **modelos (`.bmd`) e texturas de terceiros são portáveis; um mapa custom
que o dono cifrou, não.** Para ter mapa novo: (a) usar mapa de outro cliente S6 no formato
clássico (aberto), (b) editar/criar terreno com editor de mapas de MU que gere o clássico.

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
