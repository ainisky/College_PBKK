<?php

namespace App\Controllers;

use App\Models\DosenModel;
use App\Models\KrsModel;
use App\Models\MahasiswaModel;
use App\Models\MataKuliahModel;

class DashboardController extends BaseController
{
    public function index(): string
    {
        return view('dashboard/index', [
            'title'          => 'Dashboard SIAKAD',
            'role'           => session()->get('role'),
            'totalMahasiswa' => (new MahasiswaModel())->countAll(),
            'totalDosen'     => (new DosenModel())->countAll(),
            'totalMk'        => (new MataKuliahModel())->countAll(),
            'totalKrs'       => (new KrsModel())->countAll(),
        ]);
    }
}
