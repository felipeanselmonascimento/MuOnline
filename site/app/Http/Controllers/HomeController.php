<?php

namespace App\Http\Controllers;

use Illuminate\Support\Facades\DB;
use Illuminate\View\View;

class HomeController extends Controller
{
    public function index(): View
    {
        $stats = ['accounts' => 0, 'characters' => 0, 'online' => false];
        $topCharacters = [];

        try {
            $game = DB::connection('openmu');
            $stats['accounts'] = $game->table('data.Account')->where('IsTemplate', false)->count();
            $stats['characters'] = $game->table('data.Character')->count();

            $topCharacters = $game->select(<<<'SQL'
                SELECT c."Name" AS name,
                       cc."Name" AS class,
                       COALESCE(s."Value", 1)::int AS level
                FROM data."Character" c
                JOIN config."CharacterClass" cc ON cc."Id" = c."CharacterClassId"
                LEFT JOIN data."StatAttribute" s ON s."CharacterId" = c."Id"
                  AND s."DefinitionId" = (
                      SELECT "Id" FROM config."AttributeDefinition"
                      WHERE "Designation" = 'Level' LIMIT 1
                  )
                ORDER BY s."Value" DESC NULLS LAST, c."Experience" DESC
                LIMIT 5
                SQL);
        } catch (\Throwable) {
            // Banco do jogo fora do ar não derruba a home.
        }

        $connection = @fsockopen(
            config('database.connections.openmu.host'),
            44406,
            $errorCode,
            $errorMessage,
            0.8
        );

        if ($connection !== false) {
            $stats['online'] = true;
            fclose($connection);
        }

        return view('welcome', [
            'stats' => $stats,
            'topCharacters' => $topCharacters,
        ]);
    }
}
