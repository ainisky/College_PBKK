<?php

namespace App\Controllers\Admin;

use App\Controllers\BaseController;
use App\Models\OrderModel;
use App\Models\ProductModel;

class DashboardController extends BaseController
{
    public function index(): string
    {
        $productModel = new ProductModel();
        $orderModel   = new OrderModel();

        $revenue = $orderModel->selectSum('total_harga')
            ->where('status !=', 'dibatalkan')
            ->first()['total_harga'] ?? 0;

        return view('admin/dashboard', [
            'title'        => 'Dashboard DIET TOMORROW',
            'totalProduk'  => $productModel->countAll(),
            'totalPesanan' => $orderModel->countAll(),
            'totalOmzet'   => $revenue,
            'recentOrders' => $orderModel->orderBy('id', 'DESC')->findAll(5),
        ]);
    }
}
