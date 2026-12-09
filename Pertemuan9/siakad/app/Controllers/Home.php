<?php

namespace App\Controllers;

use App\Models\DosenModel;
use App\Models\MahasiswaModel;
use App\Models\MataKuliahModel;

class Home extends BaseController
{
    public function index(): string
    {
        return view('pages/home', [
            'title'          => 'SIAKAD - Sistem Informasi Akademik',
            'totalMahasiswa' => (new MahasiswaModel())->countAll(),
            'totalDosen'     => (new DosenModel())->countAll(),
            'totalMk'        => (new MataKuliahModel())->countAll(),
        ]);
    }

    public function about(): string
    {
        return view('pages/about', ['title' => 'Tentang SIAKAD']);
    }

    public function contact(): string
    {
        return view('pages/contact', ['title' => 'Kontak Akademik']);
    }
}
