# MuLipex

Servidor privado de MU Online (Season 6 Episode 3) com servidor e cliente open source.

## Estrutura

| Pasta | Conteúdo | Versionado |
|---|---|---|
| `server/` | Servidor OpenMU (C# / .NET 10) | ✅ |
| `client-src/` | Cliente MuMain (C++ / CMake) | ✅ |
| `client-game/` | Cliente jogável (binários + assets Webzen) | ❌ local |
| `launcher/` | Launcher do cliente | ❌ local |

## Origem do código (upstream)

Este repositório contém snapshots dos projetos abaixo. Para trazer atualizações
futuras, buscar a partir destes commits:

- `server/` — [MUnique/OpenMU](https://github.com/MUnique/OpenMU) @ `da42d4a49cab853d6b7b0ad85c0daba96f269bb8`
- `client-src/` — [sven-n/MuMain](https://github.com/sven-n/MuMain) @ `e426b5df4037acb992eb0e8bd303e0fe0e688165`

## Como rodar

1. **Banco:** container Docker `openmu-db` (PostgreSQL 16, porta 5432, senha `admin`)
2. **Servidor:** `server\src\Startup\bin\Debug\MUnique.OpenMU.Startup.exe -autostart -resolveIP:loopback`
   - Painel admin: http://localhost:5000
3. **Cliente:** `launcher\MUnique.OpenMU.ClientLauncher.exe` → entrada "MuMain Open Source" (porta 44406)

### Compilar

- Servidor: `dotnet build server\src\MUnique.OpenMU.sln`
- Biblioteca de rede do cliente: `dotnet publish client-src\ClientLibrary\MUnique.Client.Library.csproj -c Release -r win-x86 -p:PlatformTarget=x86`
  (copiar `MUnique.Client.Library.dll` para `client-game\`)
- Cliente C++: `cmake --preset windows-x86 && cmake --build --preset windows-x86-release` (na pasta `client-src`)

## Contas de teste

`test0`–`test9`, `test300`, `test400`, `testgm` — senha igual ao usuário.
