<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\DosenModel;

class DosenController extends BaseController
{
    public function index(): string
    {
        return view('admin/dosen', [
            'title' => 'Kelola Dosen',
            'dosen' => (new DosenModel())->orderBy('id', 'DESC')->findAll(),
        ]);
    }

    public function store()
    {
        $rules = [
            'nidn'   => 'required|is_unique[dosen.nidn]',
            'nama'   => 'required|min_length[3]',
            'bidang' => 'required',
            'email'  => 'required|valid_email',
        ];
        if (! $this->validate($rules)) {
            return redirect()->back()->withInput()->with('error', implode(' ', $this->validator->getErrors()));
        }

        (new DosenModel())->save([
            'nidn'   => $this->request->getPost('nidn'),
            'nama'   => $this->request->getPost('nama'),
            'bidang' => $this->request->getPost('bidang'),
            'email'  => $this->request->getPost('email'),
        ]);

        return redirect()->to('/admin/dosen')->with('success', 'Dosen berhasil ditambahkan.');
    }

    public function delete(int $id)
    {
        (new DosenModel())->delete($id);
        return redirect()->to('/admin/dosen')->with('success', 'Data dosen dihapus.');
    }
}
