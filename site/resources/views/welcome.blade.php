<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>MuLipex — MU Online Season 6 Episode 3</title>
    @vite(['resources/css/app.css'])
</head>
<body class="bg-[#12100e] text-[#d8d2c6] antialiased" style="background: radial-gradient(ellipse at top, #241f18 0%, #12100e 65%); min-height: 100vh;">

    <!-- Nav -->
    <nav class="max-w-5xl mx-auto flex items-center justify-between px-6 py-5">
        <span class="text-xl font-bold tracking-widest">Mu<span class="text-[#c9a24b]">Lipex</span></span>
        <div class="flex items-center gap-6 text-sm">
            <a href="{{ route('rankings') }}" class="hover:text-[#e8c56a]">Rankings</a>
            <a href="{{ route('download') }}" class="hover:text-[#e8c56a]">Download</a>
            @auth
                <a href="{{ route('dashboard') }}" class="hover:text-[#e8c56a]">Minha conta</a>
            @else
                <a href="{{ route('login') }}" class="hover:text-[#e8c56a]">Entrar</a>
                <a href="{{ route('register') }}" class="px-4 py-2 bg-gradient-to-b from-[#e8c56a] to-[#c9a24b] text-[#1a1509] font-semibold rounded-lg hover:brightness-110">
                    Criar conta
                </a>
            @endauth
        </div>
    </nav>

    <!-- Hero -->
    <section class="max-w-5xl mx-auto px-6 pt-16 pb-12 text-center">
        <h1 class="text-6xl font-bold tracking-widest" style="text-shadow: 0 2px 20px rgba(201,162,75,.35);">
            Mu<span class="text-[#c9a24b]">Lipex</span>
        </h1>
        <p class="mt-3 text-sm tracking-[.4em] uppercase text-[#8a8274]">Season 6 Episode 3</p>
        <p class="mt-6 max-w-xl mx-auto text-[#a89f8f]">
            O clássico MU Online de volta. Crie sua conta, baixe o cliente e entre no continente de MU.
        </p>
        <div class="mt-8 flex items-center justify-center gap-4">
            <a href="{{ route('register') }}" class="px-8 py-3.5 bg-gradient-to-b from-[#e8c56a] to-[#c9a24b] text-[#1a1509] text-lg font-bold tracking-widest rounded-lg hover:brightness-110">
                COMEÇAR AGORA
            </a>
            <a href="{{ route('download') }}" class="px-8 py-3.5 border border-[#3a332a] rounded-lg text-lg tracking-widest hover:border-[#c9a24b]">
                DOWNLOAD
            </a>
        </div>
    </section>

    <!-- Stats -->
    <section class="max-w-3xl mx-auto px-6 pb-12">
        <div class="grid grid-cols-3 gap-4 text-center">
            <div class="bg-[#1d1a16] border border-[#3a332a] rounded-xl py-5">
                <div class="flex items-center justify-center gap-2">
                    <span class="w-2.5 h-2.5 rounded-full {{ $stats['online'] ? 'bg-green-500' : 'bg-red-500' }}"></span>
                    <span class="text-lg font-semibold">{{ $stats['online'] ? 'Online' : 'Offline' }}</span>
                </div>
                <p class="mt-1 text-xs uppercase tracking-wider text-[#8a8274]">Servidor</p>
            </div>
            <div class="bg-[#1d1a16] border border-[#3a332a] rounded-xl py-5">
                <div class="text-lg font-semibold text-[#e8c56a]">{{ number_format($stats['accounts']) }}</div>
                <p class="mt-1 text-xs uppercase tracking-wider text-[#8a8274]">Contas criadas</p>
            </div>
            <div class="bg-[#1d1a16] border border-[#3a332a] rounded-xl py-5">
                <div class="text-lg font-semibold text-[#e8c56a]">{{ number_format($stats['characters']) }}</div>
                <p class="mt-1 text-xs uppercase tracking-wider text-[#8a8274]">Personagens</p>
            </div>
        </div>
    </section>

    <!-- Top 5 + Como jogar -->
    <section class="max-w-5xl mx-auto px-6 pb-16 grid md:grid-cols-2 gap-6">
        <div class="bg-[#1d1a16] border border-[#3a332a] rounded-xl p-6">
            <h2 class="font-semibold text-[#e8c56a] uppercase tracking-wider text-sm">Top 5 jogadores</h2>
            <table class="mt-4 w-full text-sm">
                @forelse ($topCharacters as $i => $char)
                    <tr class="border-t border-[#2a251e]">
                        <td class="py-2 pr-3 text-[#8a8274]">{{ $i + 1 }}</td>
                        <td class="py-2 font-medium">{{ $char->name }}</td>
                        <td class="py-2 text-[#8a8274]">{{ $char->class }}</td>
                        <td class="py-2 text-right text-[#e8c56a]">Lv {{ $char->level }}</td>
                    </tr>
                @empty
                    <tr><td class="py-4 text-[#8a8274]">Nenhum personagem ainda — seja o primeiro!</td></tr>
                @endforelse
            </table>
            <a href="{{ route('rankings') }}" class="mt-4 inline-block text-sm text-[#c9a24b] hover:text-[#e8c56a]">Ver ranking completo →</a>
        </div>

        <div class="bg-[#1d1a16] border border-[#3a332a] rounded-xl p-6">
            <h2 class="font-semibold text-[#e8c56a] uppercase tracking-wider text-sm">Como jogar</h2>
            <ol class="mt-4 space-y-3 text-sm text-[#a89f8f]">
                <li class="flex gap-3"><span class="text-[#c9a24b] font-bold">1.</span> Crie sua conta aqui no site — ela já vale dentro do jogo.</li>
                <li class="flex gap-3"><span class="text-[#c9a24b] font-bold">2.</span> Baixe o cliente e o MuLipex Launcher na página de download.</li>
                <li class="flex gap-3"><span class="text-[#c9a24b] font-bold">3.</span> Abra o launcher, escolha o servidor e clique em JOGAR.</li>
                <li class="flex gap-3"><span class="text-[#c9a24b] font-bold">4.</span> Entre com seu login e senha do site. Bem-vindo a MU!</li>
            </ol>
        </div>
    </section>

    <footer class="border-t border-[#2a251e] py-6 text-center text-xs text-[#8a8274]">
        MuLipex — servidor privado de MU Online · Season 6 Episode 3
    </footer>

</body>
</html>
