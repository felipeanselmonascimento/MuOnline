<x-app-layout>
    <x-slot name="header">
        <h2 class="font-semibold text-xl text-gray-800 leading-tight">
            Ranking — Top 50
        </h2>
    </x-slot>

    <div class="py-12">
        <div class="max-w-4xl mx-auto sm:px-6 lg:px-8">
            <div class="bg-white overflow-hidden shadow-sm sm:rounded-lg">
                <table class="w-full text-sm">
                    <thead>
                        <tr class="bg-gray-100 text-left text-gray-600 uppercase text-xs">
                            <th class="px-4 py-3">#</th>
                            <th class="px-4 py-3">Personagem</th>
                            <th class="px-4 py-3">Classe</th>
                            <th class="px-4 py-3 text-right">Level</th>
                            <th class="px-4 py-3 text-right">Kills</th>
                        </tr>
                    </thead>
                    <tbody>
                        @forelse ($characters as $i => $char)
                            <tr class="border-t {{ $i < 3 ? 'font-semibold text-amber-700' : 'text-gray-700' }}">
                                <td class="px-4 py-2">{{ $i + 1 }}</td>
                                <td class="px-4 py-2">{{ $char->name }}</td>
                                <td class="px-4 py-2">{{ $char->class }}</td>
                                <td class="px-4 py-2 text-right">{{ $char->level }}</td>
                                <td class="px-4 py-2 text-right">{{ $char->kills }}</td>
                            </tr>
                        @empty
                            <tr>
                                <td colspan="5" class="px-4 py-6 text-center text-gray-500">
                                    Nenhum personagem ainda. Seja o primeiro!
                                </td>
                            </tr>
                        @endforelse
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</x-app-layout>
