<?php

namespace App\Controllers;

use App\Models\UserModel;

class AuthController extends BaseController
{
    public function login()
    {
        if (session()->get('isAdminLoggedIn')) {
            return redirect()->to('/admin/dashboard');
        }
        return view('auth/login', ['title' => 'Login Admin DIET TOMORROW']);
    }

    public function attemptLogin()
    {
        $user = (new UserModel())
            ->where('username', $this->request->getPost('username'))
            ->where('role', 'admin')
            ->first();

        if (! $user || ! password_verify((string) $this->request->getPost('password'), $user['password'])) {
            return redirect()->back()->withInput()->with('error', 'Username atau password admin salah.');
        }

        session()->set([
            'admin_id'        => $user['id'],
            'admin_nama'      => $user['nama_lengkap'],
            'isAdminLoggedIn' => true,
        ]);

        return redirect()->to('/admin/dashboard')->with('success', 'Selamat datang di Panel Admin DIET TOMORROW!');
    }

    public function logout()
    {
        session()->remove(['admin_id', 'admin_nama', 'isAdminLoggedIn']);
        return redirect()->to('/admin/login')->with('success', 'Logout berhasil.');
    }
}
