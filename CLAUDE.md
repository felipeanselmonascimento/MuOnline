# MuLipex — Servidor privado de MU Online (Season 6 Episode 3)

Projeto pessoal do Felipe. Servidor e cliente open source, rodando localmente no Windows.

## Estrutura

| Pasta | Conteúdo | Linguagem |
|---|---|---|
| `server/` | Servidor OpenMU (snapshot de MUnique/OpenMU @ `da42d4a4`) | C# / .NET 10 |
| `client-src/` | Cliente MuMain (snapshot de sven-n/MuMain @ `e426b5df`) | C++ / CMake |
| `client-game/` | Cliente jogável — binários + assets Webzen (**não versionado**) | — |
| `launcher/` | ClientLauncher do OpenMU (**não versionado**) | — |

`client-game/` e `launcher/` existem só na máquina local; nunca commitar (assets
proprietários da Webzen e arquivos >100MB).

## Como rodar

1. Banco: container Docker `openmu-db` (PostgreSQL 16, porta 5432, user `postgres`, senha `admin`).
   Se não estiver rodando: `docker start openmu-db`
2. Servidor: `server\src\Startup\bin\Debug\MUnique.OpenMU.Startup.exe -autostart -resolveIP:loopback`
   - Painel admin: http://localhost:5000
   - ConnectServer: porta 44405 (cliente original) e 44406 (cliente MuMain)
3. Cliente: `launcher\MUnique.OpenMU.ClientLauncher.exe` → entrada "MuMain Open Source" (44406)
4. Contas de teste: `test0`–`test9`, `test300`, `test400`, `testgm` — senha igual ao usuário

## Como compilar

- **Servidor:** `dotnet build server\src\MUnique.OpenMU.sln` (precisa de Node.js no PATH)
- **Cliente C++:** na pasta `client-src`: `cmake --preset windows-x86` e depois
  `cmake --build --preset windows-x86-release`. Copiar o `Main.exe` resultante para `client-game\`.
- **Biblioteca de rede do cliente** (C#, Native AOT):
  `dotnet publish client-src\ClientLibrary\MUnique.Client.Library.csproj -c Release -r win-x86 -p:PlatformTarget=x86`
  e copiar `MUnique.Client.Library.dll` para `client-game\`.
  - Precisa do VS Build Tools (C++) instalado e do `vswhere.exe` no PATH
    (`C:\Program Files (x86)\Microsoft Visual Studio\Installer`).

## Armadilhas conhecidas

- O `Main.exe` do cliente é **32-bit (x86)** — a biblioteca de rede e o runtime .NET
  precisam ser x86 também. Sem a `MUnique.Client.Library.dll` correta ao lado do
  Main.exe, o cliente abre mas mostra "Failed to connect".
- A build Debug do servidor grava caminhos absolutos (static web assets do painel
  admin) — se mover a pasta do projeto, recompilar o servidor.
- Para jogo local o servidor deve rodar com `-resolveIP:loopback` (o cliente conecta
  em `127.127.127.127`; `127.0.0.1` é bloqueado pelo cliente).
- Binários pré-compilados antigos do MuMain (FAQ do Discord, dez/2023) estão
  quebrados — compilar do código ou usar artefatos recentes do CI.

## Convenções

- Commits em português.
- Mudanças de mecânica/balanceamento → `server/` (preferir configuração pelo painel
  admin quando possível; dados iniciais em `server/src/Persistence/Initialization`).
- Mudanças visuais/UI do jogo → `client-src/` (ex.: mini-mapa em
  `src/source/UI/NewUI/HUD/NewUIMiniMap.cpp`, teclas em `NewUIHotKey.cpp`).
