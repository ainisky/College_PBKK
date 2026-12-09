<?php

namespace App\Models;

use CodeIgniter\Model;

class OrderModel extends Model
{
    protected $table         = 'orders';
    protected $primaryKey    = 'id';
    protected $useTimestamps = true;
    protected $allowedFields = ['order_code', 'nama_pembeli', 'email_pembeli', 'telepon', 'alamat', 'total_harga', 'status'];
}
