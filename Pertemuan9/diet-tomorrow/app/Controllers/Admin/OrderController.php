<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\OrderItemModel;
use App\Models\OrderModel;

class OrderController extends BaseController
{
    public function index(): string
    {
        return view('admin/orders/index', [
            'title'  => 'Kelola Pesanan',
            'orders' => (new OrderModel())->orderBy('id', 'DESC')->findAll(),
        ]);
    }

    public function detail(int $id)
    {
        $order = (new OrderModel())->find($id);
        if (! $order) {
            return redirect()->to('/admin/orders')->with('error', 'Pesanan tidak ditemukan.');
        }

        return view('admin/orders/detail', [
            'title' => 'Detail Pesanan ' . $order['order_code'],
            'order' => $order,
            'items' => (new OrderItemModel())->where('order_id', $id)->findAll(),
        ]);
    }

    public function updateStatus(int $id)
    {
        $status = $this->request->getPost('status');
        if (! in_array($status, ['pending', 'diproses', 'dikirim', 'selesai', 'dibatalkan'], true)) {
            return redirect()->back()->with('error', 'Status pesanan tidak valid.');
        }

        (new OrderModel())->update($id, ['status' => $status]);
        return redirect()->back()->with('success', 'Status pesanan berhasil diperbarui menjadi ' . strtoupper($status) . '.');
    }
}
