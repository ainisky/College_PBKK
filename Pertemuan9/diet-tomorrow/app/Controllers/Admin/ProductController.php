<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\ProductModel;

class ProductController extends BaseController
{
    protected ProductModel $productModel;

    public function __construct()
    {
        $this->productModel = new ProductModel();
    }

    public function index(): string
    {
        return view('admin/products/index', [
            'title'    => 'Kelola Produk',
            'products' => $this->productModel->orderBy('id', 'DESC')->findAll(),
        ]);
    }

    public function create(): string
    {
        return view('admin/products/form', [
            'title'   => 'Tambah Produk',
            'mode'    => 'create',
            'product' => null,
        ]);
    }

    public function store()
    {
        $rules = [
            'nama'     => 'required|min_length[3]',
            'kategori' => 'required',
            'kalori'   => 'required|integer',
            'harga'    => 'required|integer|greater_than[0]',
            'stok'     => 'required|integer|greater_than_equal_to[0]',
            'gambar'   => 'if_exist|max_size[gambar,2048]|is_image[gambar]|mime_in[gambar,image/jpg,image/jpeg,image/png,image/webp]',
        ];

        if (! $this->validate($rules)) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $namaGambar = 'default-food.png';
        $file       = $this->request->getFile('gambar');
        if ($file && $file->isValid() && ! $file->hasMoved()) {
            $namaGambar = $file->getRandomName();
            $file->move(FCPATH . 'uploads/products', $namaGambar);
        }

        $this->productModel->save([
            'nama'      => $this->request->getPost('nama'),
            'kategori'  => $this->request->getPost('kategori'),
            'kalori'    => $this->request->getPost('kalori'),
            'harga'     => $this->request->getPost('harga'),
            'stok'      => $this->request->getPost('stok'),
            'deskripsi' => $this->request->getPost('deskripsi'),
            'gambar'    => $namaGambar,
        ]);

        return redirect()->to('/admin/products')->with('success', 'Produk berhasil ditambahkan.');
    }

    public function edit(int $id)
    {
        $product = $this->productModel->find($id);
        if (! $product) {
            return redirect()->to('/admin/products')->with('error', 'Produk tidak ditemukan.');
        }

        return view('admin/products/form', [
            'title'   => 'Ubah Produk',
            'mode'    => 'edit',
            'product' => $product,
        ]);
    }

    public function update(int $id)
    {
        $product = $this->productModel->find($id);
        if (! $product) {
            return redirect()->to('/admin/products')->with('error', 'Produk tidak ditemukan.');
        }

        $namaGambar = $product['gambar'];
        $file       = $this->request->getFile('gambar');
        if ($file && $file->isValid() && ! $file->hasMoved()) {
            $namaGambar = $file->getRandomName();
            $file->move(FCPATH . 'uploads/products', $namaGambar);
            if ($product['gambar'] !== 'default-food.png' && is_file(FCPATH . 'uploads/products/' . $product['gambar'])) {
                unlink(FCPATH . 'uploads/products/' . $product['gambar']);
            }
        }

        $this->productModel->update($id, [
            'nama'      => $this->request->getPost('nama'),
            'kategori'  => $this->request->getPost('kategori'),
            'kalori'    => $this->request->getPost('kalori'),
            'harga'     => $this->request->getPost('harga'),
            'stok'      => $this->request->getPost('stok'),
            'deskripsi' => $this->request->getPost('deskripsi'),
            'gambar'    => $namaGambar,
        ]);

        return redirect()->to('/admin/products')->with('success', 'Produk berhasil diperbarui.');
    }

    public function delete(int $id)
    {
        $product = $this->productModel->find($id);
        if ($product && $product['gambar'] !== 'default-food.png' && is_file(FCPATH . 'uploads/products/' . $product['gambar'])) {
            unlink(FCPATH . 'uploads/products/' . $product['gambar']);
        }
        $this->productModel->delete($id);
        return redirect()->to('/admin/products')->with('success', 'Produk berhasil dihapus.');
    }
}
