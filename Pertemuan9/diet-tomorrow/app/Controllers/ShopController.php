<?php

namespace App\Controllers;

use App\Models\ProductModel;

class ShopController extends BaseController
{
    public function index(): string
    {
        $productModel = new ProductModel();
        $keyword      = $this->request->getGet('q');
        $kategori     = $this->request->getGet('kategori');

        $kategoriList = $productModel->select('kategori')->distinct()->findAll();

        return view('shop/index', [
            'title'        => 'DIET TOMORROW - Toko Makanan Sehat',
            'products'     => $productModel->filterProducts($keyword, $kategori),
            'kategoriList' => array_column($kategoriList, 'kategori'),
            'keyword'      => $keyword,
            'selectedKat'  => $kategori,
        ]);
    }

    public function detail(int $id)
    {
        $product = (new ProductModel())->find($id);
        if (! $product) {
            return redirect()->to('/')->with('error', 'Produk tidak ditemukan.');
        }

        return view('shop/detail', [
            'title'   => $product['nama'] . ' - DIET TOMORROW',
            'product' => $product,
        ]);
    }

    public function about(): string
    {
        return view('shop/about', ['title' => 'Tentang DIET TOMORROW']);
    }

    public function contact(): string
    {
        return view('shop/contact', ['title' => 'Kontak DIET TOMORROW']);
    }
}
