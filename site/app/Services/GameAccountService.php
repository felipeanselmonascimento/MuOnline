<?php

namespace App\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Str;

/**
 * Cria e consulta contas no banco do servidor do jogo (OpenMU).
 *
 * O OpenMU valida a senha com BCrypt (BCrypt.Net), que é compatível
 * com os hashes $2y$ gerados pelo bcrypt do PHP/Laravel.
 */
class GameAccountService
{
    public function loginNameExists(string $loginName): bool
    {
        return DB::connection('openmu')
            ->table('data.Account')
            ->where('LoginName', $loginName)
            ->exists();
    }

    public function createAccount(string $loginName, string $email, string $password): void
    {
        DB::connection('openmu')->table('data.Account')->insert([
            'Id' => (string) Str::uuid(),
            'LoginName' => $loginName,
            'PasswordHash' => Hash::driver('bcrypt')->make($password),
            'SecurityCode' => '',
            'EMail' => $email,
            'RegistrationDate' => now(),
            'State' => 0, // Normal
            'TimeZone' => 0,
            'VaultPassword' => '',
            'IsVaultExtended' => false,
            'IsTemplate' => false,
            'LanguageIsoCode' => 'en',
        ]);
    }
}
