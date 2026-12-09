<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\MahasiswaModel;

class MahasiswaController extends BaseController
{
    public function index(): string
    {
        return view('admin/mahasiswa', [
            'title'     => 'Kelola Mahasiswa',
            'mahasiswa' => (new MahasiswaModel())->orderBy('id', 'DESC')->findAll(),
        ]);
    }

    public function store()
    {
        $rules = [
            'nim'      => 'required|is_unique[mahasiswa.nim]',
            'nama'     => 'required|min_length[3]',
            'prodi'    => 'required',
            'angkatan' => 'required|numeric|exact_length[4]',
        ];
        if (! $this->validate($rules)) {
            return redirect()->back()->withInput()->with('error', implode(' ', $this->validator->getErrors()));
        }

        (new MahasiswaModel())->save([
            'nim'      => $this->request->getPost('nim'),
            'nama'     => $this->request->getPost('nama'),
            'prodi'    => $this->request->getPost('prodi'),
            'angkatan' => $this->request->getPost('angkatan'),
        ]);

        return redirect()->to('/admin/mahasiswa')->with('success', 'Mahasiswa berhasil ditambahkan.');
    }

    public function delete(int $id)
    {
        (new MahasiswaModel())->delete($id);
        return redirect()->to('/admin/mahasiswa')->with('success', 'Data mahasiswa dihapus.');
    }
}
