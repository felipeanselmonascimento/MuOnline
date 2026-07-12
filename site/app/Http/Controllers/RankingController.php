<?php

namespace App\Http\Controllers;

use Illuminate\Support\Facades\DB;
use Illuminate\View\View;

class RankingController extends Controller
{
    public function index(): View
    {
        $characters = DB::connection('openmu')->select(<<<'SQL'
            SELECT c."Name" AS name,
                   cc."Name" AS class,
                   COALESCE(s."Value", 1)::int AS level,
                   c."Experience" AS experience,
                   c."PlayerKillCount" AS kills
            FROM data."Character" c
            JOIN config."CharacterClass" cc ON cc."Id" = c."CharacterClassId"
            LEFT JOIN data."StatAttribute" s ON s."CharacterId" = c."Id"
              AND s."DefinitionId" = (
                  SELECT "Id" FROM config."AttributeDefinition"
                  WHERE "Designation" = 'Level' LIMIT 1
              )
            ORDER BY s."Value" DESC NULLS LAST, c."Experience" DESC
            LIMIT 50
            SQL);

        return view('rankings', ['characters' => $characters]);
    }
}
