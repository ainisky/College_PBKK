<?php

namespace App\Models;

use CodeIgniter\Model;

class ProductModel extends Model
{
    protected $table         = 'products';
    protected $primaryKey    = 'id';
    protected $useTimestamps = true;
    protected $allowedFields = ['nama', 'kategori', 'kalori', 'harga', 'stok', 'deskripsi', 'gambar'];

    public function filterProducts(?string $keyword = null, ?string $kategori = null): array
    {
        if ($kategori) {
            $this->where('kategori', $kategori);
        }
        if ($keyword) {
            $this->groupStart()
                ->like('nama', $keyword)
                ->orLike('deskripsi', $keyword)
                ->orLike('kategori', $keyword)
                ->groupEnd();
        }
        return $this->orderBy('id', 'DESC')->findAll();
    }
}
