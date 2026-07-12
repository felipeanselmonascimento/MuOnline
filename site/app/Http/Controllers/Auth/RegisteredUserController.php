<?php

namespace App\Http\Controllers\Auth;

use App\Http\Controllers\Controller;
use App\Models\User;
use App\Services\GameAccountService;
use Illuminate\Auth\Events\Registered;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Hash;
use Illuminate\Validation\Rules;
use Illuminate\Validation\ValidationException;
use Illuminate\View\View;

class RegisteredUserController extends Controller
{
    /**
     * Display the registration view.
     */
    public function create(): View
    {
        return view('auth.register');
    }

    /**
     * Handle an incoming registration request.
     *
     * @throws ValidationException
     */
    public function store(Request $request, GameAccountService $gameAccounts): RedirectResponse
    {
        $request->validate([
            'name' => ['required', 'string', 'max:255'],
            'game_login' => ['required', 'string', 'min:4', 'max:10', 'regex:/^[a-z0-9]+$/', 'unique:users,game_login'],
            'email' => ['required', 'string', 'lowercase', 'email', 'max:255', 'unique:'.User::class],
            'password' => ['required', 'confirmed', Rules\Password::defaults()],
        ], [
            'game_login.regex' => 'O login do jogo deve ter apenas letras minúsculas e números.',
        ]);

        if ($gameAccounts->loginNameExists($request->game_login)) {
            throw ValidationException::withMessages([
                'game_login' => 'Este login do jogo já está em uso.',
            ]);
        }

        $user = User::create([
            'name' => $request->name,
            'game_login' => $request->game_login,
            'email' => $request->email,
            'password' => Hash::make($request->password),
        ]);

        try {
            $gameAccounts->createAccount($request->game_login, $request->email, $request->password);
        } catch (\Throwable $e) {
            $user->delete();

            throw ValidationException::withMessages([
                'game_login' => 'Não foi possível criar a conta do jogo. Tente novamente em instantes.',
            ]);
        }

        event(new Registered($user));

        Auth::login($user);

        return redirect(route('dashboard', absolute: false));
    }
}
