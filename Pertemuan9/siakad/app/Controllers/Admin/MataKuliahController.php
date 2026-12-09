<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\DosenModel;
use App\Models\MataKuliahModel;

class MataKuliahController extends BaseController
{
    public function index(): string
    {
        return view('admin/matakuliah', [
            'title'      => 'Kelola Mata Kuliah',
            'matakuliah' => (new MataKuliahModel())->withDosen(),
            'dosenList'  => (new DosenModel())->findAll(),
        ]);
    }

    public function store()
    {
        $rules = [
            'kode_mk'  => 'required|is_unique[mata_kuliah.kode_mk]',
            'nama_mk'  => 'required|min_length[3]',
            'sks'      => 'required|integer|greater_than[0]|less_than_equal_to[6]',
            'semester' => 'required|integer|greater_than[0]|less_than_equal_to[8]',
        ];
        if (! $this->validate($rules)) {
            return redirect()->back()->withInput()->with('error', implode(' ', $this->validator->getErrors()));
        }

        (new MataKuliahModel())->save([
            'kode_mk'  => $this->request->getPost('kode_mk'),
            'nama_mk'  => $this->request->getPost('nama_mk'),
            'sks'      => $this->request->getPost('sks'),
            'semester' => $this->request->getPost('semester'),
            'dosen_id' => $this->request->getPost('dosen_id') ?: null,
        ]);

        return redirect()->to('/admin/matakuliah')->with('success', 'Mata kuliah berhasil ditambahkan.');
    }

    public function delete(int $id)
    {
        (new MataKuliahModel())->delete($id);
        return redirect()->to('/admin/matakuliah')->with('success', 'Mata kuliah dihapus.');
    }
}
