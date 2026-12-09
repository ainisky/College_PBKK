<?php

namespace App\Controllers;

use App\Models\DosenModel;
use App\Models\KrsModel;
use App\Models\MahasiswaModel;
use App\Models\MataKuliahModel;

class AkademikController extends BaseController
{
    public function krsIndex(): string
    {
        $krsModel = new KrsModel();
        $mhsModel = new MahasiswaModel();
        $role     = session()->get('role');
        $mhsId    = null;

        if ($role === 'mahasiswa') {
            $mhs   = $mhsModel->where('user_id', session()->get('user_id'))->first();
            $mhsId = $mhs['id'] ?? 0;
        }

        return view('akademik/krs', [
            'title'         => 'Kartu Rencana Studi (KRS)',
            'krsList'       => $krsModel->getDetailed($mhsId),
            'matakuliah'    => (new MataKuliahModel())->withDosen(),
            'mahasiswaList' => $mhsModel->findAll(),
            'currentMhsId'  => $mhsId,
        ]);
    }

    public function ambilKrs()
    {
        $role  = session()->get('role');
        $mhsId = (int) $this->request->getPost('mahasiswa_id');

        if ($role === 'mahasiswa') {
            $mhs   = (new MahasiswaModel())->where('user_id', session()->get('user_id'))->first();
            $mhsId = $mhs['id'] ?? 0;
        }

        $mkId = (int) $this->request->getPost('mata_kuliah_id');
        if (! $mhsId || ! $mkId) {
            return redirect()->back()->with('error', 'Data mahasiswa atau mata kuliah tidak valid.');
        }

        $krsModel = new KrsModel();
        $exists   = $krsModel->where(['mahasiswa_id' => $mhsId, 'mata_kuliah_id' => $mkId])->first();
        if ($exists) {
            return redirect()->back()->with('error', 'Mata kuliah tersebut sudah diambil pada KRS.');
        }

        $krsModel->save([
            'mahasiswa_id'   => $mhsId,
            'mata_kuliah_id' => $mkId,
            'tahun_ajaran'   => $this->request->getPost('tahun_ajaran') ?: '2025/2026 Ganjil',
        ]);

        return redirect()->to('/mahasiswa/krs')->with('success', 'Mata kuliah berhasil ditambahkan ke KRS.');
    }

    public function hapusKrs(int $id)
    {
        (new KrsModel())->delete($id);
        return redirect()->to('/mahasiswa/krs')->with('success', 'Mata kuliah dihapus dari KRS.');
    }

    public function nilaiIndex(): string
    {
        $role    = session()->get('role');
        $dosenId = null;

        if ($role === 'dosen') {
            $dosen   = (new DosenModel())->where('user_id', session()->get('user_id'))->first();
            $dosenId = $dosen['id'] ?? 0;
        }

        return view('akademik/nilai', [
            'title'   => 'Input & Pengelolaan Nilai',
            'krsList' => (new KrsModel())->getDetailed(null, $dosenId),
        ]);
    }

    public function updateNilai(int $id)
    {
        $nilai = strtoupper((string) $this->request->getPost('nilai_huruf'));
        if (! in_array($nilai, ['A', 'AB', 'B', 'BC', 'C', 'D', 'E'], true)) {
            return redirect()->back()->with('error', 'Nilai huruf tidak valid.');
        }

        (new KrsModel())->update($id, ['nilai_huruf' => $nilai]);
        return redirect()->to('/dosen/nilai')->with('success', 'Nilai mahasiswa berhasil diperbarui.');
    }
}
