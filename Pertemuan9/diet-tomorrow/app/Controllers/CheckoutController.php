<?php

namespace App\Controllers;

use App\Models\OrderItemModel;
use App\Models\OrderModel;
use App\Models\ProductModel;

class CheckoutController extends BaseController
{
    public function index()
    {
        $cart = session()->get('cart') ?? [];
        if (empty($cart)) {
            return redirect()->to('/')->with('error', 'Keranjang belanja masih kosong.');
        }

        $total = array_reduce($cart, static fn($carry, $item) => $carry + ($item['harga'] * $item['qty']), 0);

        return view('shop/checkout', [
            'title' => 'Checkout - DIET TOMORROW',
            'cart'  => $cart,
            'total' => $total,
        ]);
    }

    public function process()
    {
        $cart = session()->get('cart') ?? [];
        if (empty($cart)) {
            return redirect()->to('/')->with('error', 'Keranjang kosong.');
        }

        $rules = [
            'nama_pembeli'  => 'required|min_length[3]',
            'email_pembeli' => 'required|valid_email',
            'telepon'       => 'required|min_length[8]',
            'alamat'        => 'required|min_length[10]',
        ];

        if (! $this->validate($rules)) {
            return redirect()->back()->withInput()->with('errors', $this->validator->getErrors());
        }

        $total     = array_reduce($cart, static fn($carry, $item) => $carry + ($item['harga'] * $item['qty']), 0);
        $orderCode = 'DT-' . date('YmdHis') . '-' . random_int(100, 999);

        $orderModel     = new OrderModel();
        $orderItemModel = new OrderItemModel();
        $productModel   = new ProductModel();

        $orderId = $orderModel->insert([
            'order_code'    => $orderCode,
            'nama_pembeli'  => $this->request->getPost('nama_pembeli'),
            'email_pembeli' => $this->request->getPost('email_pembeli'),
            'telepon'       => $this->request->getPost('telepon'),
            'alamat'        => $this->request->getPost('alamat'),
            'total_harga'   => $total,
            'status'        => 'pending',
        ]);

        foreach ($cart as $item) {
            $orderItemModel->insert([
                'order_id'    => $orderId,
                'product_id'  => $item['id'],
                'nama_produk' => $item['nama'],
                'harga'       => $item['harga'],
                'qty'         => $item['qty'],
                'subtotal'    => $item['harga'] * $item['qty'],
            ]);

            $prod = $productModel->find($item['id']);
            if ($prod) {
                $productModel->update($item['id'], ['stok' => max(0, $prod['stok'] - $item['qty'])]);
            }
        }

        session()->remove('cart');
        return redirect()->to('/checkout/success/' . $orderCode);
    }

    public function success(string $orderCode)
    {
        $order = (new OrderModel())->where('order_code', $orderCode)->first();
        if (! $order) {
            return redirect()->to('/');
        }

        return view('shop/success', [
            'title' => 'Pesanan Berhasil - DIET TOMORROW',
            'order' => $order,
        ]);
    }
}
