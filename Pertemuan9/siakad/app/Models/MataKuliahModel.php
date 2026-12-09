<?php

namespace App\Models;

use CodeIgniter\Model;

class MataKuliahModel extends Model
{
    protected $table         = 'mata_kuliah';
    protected $primaryKey    = 'id';
    protected $useTimestamps = true;
    protected $allowedFields = ['kode_mk', 'nama_mk', 'sks', 'semester', 'dosen_id'];

    public function withDosen(): array
    {
        return $this->select('mata_kuliah.*, dosen.nama as nama_dosen')
            ->join('dosen', 'dosen.id = mata_kuliah.dosen_id', 'left')
            ->orderBy('mata_kuliah.semester', 'ASC')
            ->findAll();
    }
}
