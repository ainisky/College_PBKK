<?php

namespace App\Controllers;

use App\Models\ProductModel;

class CartController extends BaseController
{
    public function index(): string
    {
        $cart  = session()->get('cart') ?? [];
        $total = 0;
        foreach ($cart as $item) {
            $total += $item['harga'] * $item['qty'];
        }

        return view('shop/cart', [
            'title' => 'Keranjang Belanja - DIET TOMORROW',
            'cart'  => $cart,
            'total' => $total,
        ]);
    }

    public function add()
    {
        $productId = (int) $this->request->getPost('product_id');
        $qty       = max(1, (int) $this->request->getPost('qty'));
        $product   = (new ProductModel())->find($productId);

        if (! $product || $product['stok'] < 1) {
            return redirect()->back()->with('error', 'Produk tidak tersedia atau stok habis.');
        }

        $cart = session()->get('cart') ?? [];
        if (isset($cart[$productId])) {
            $cart[$productId]['qty'] = min($product['stok'], $cart[$productId]['qty'] + $qty);
        } else {
            $cart[$productId] = [
                'id'     => $product['id'],
                'nama'   => $product['nama'],
                'harga'  => (int) $product['harga'],
                'qty'    => min($product['stok'], $qty),
                'gambar' => $product['gambar'],
            ];
        }

        session()->set('cart', $cart);
        return redirect()->to('/cart')->with('success', $product['nama'] . ' ditambahkan ke keranjang.');
    }

    public function update()
    {
        $cart = session()->get('cart') ?? [];
        $qtys = $this->request->getPost('qty') ?? [];

        foreach ($qtys as $id => $qty) {
            $qty = (int) $qty;
            if (isset($cart[$id])) {
                if ($qty <= 0) {
                    unset($cart[$id]);
                } else {
                    $cart[$id]['qty'] = $qty;
                }
            }
        }

        session()->set('cart', $cart);
        return redirect()->to('/cart')->with('success', 'Keranjang diperbarui.');
    }

    public function remove(int $id)
    {
        $cart = session()->get('cart') ?? [];
        unset($cart[$id]);
        session()->set('cart', $cart);

        return redirect()->to('/cart')->with('success', 'Item dihapus dari keranjang.');
    }
}
