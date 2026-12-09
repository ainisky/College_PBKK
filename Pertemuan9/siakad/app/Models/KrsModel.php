<?php

namespace App\Models;

use CodeIgniter\Model;

class KrsModel extends Model
{
    protected $table         = 'krs';
    protected $primaryKey    = 'id';
    protected $useTimestamps = true;
    protected $allowedFields = ['mahasiswa_id', 'mata_kuliah_id', 'tahun_ajaran', 'nilai_huruf'];

    public function getDetailed(?int $mahasiswaId = null, ?int $dosenId = null): array
    {
        $builder = $this->select('krs.*, mahasiswa.nim, mahasiswa.nama as nama_mhs, mata_kuliah.kode_mk, mata_kuliah.nama_mk, mata_kuliah.sks, dosen.nama as nama_dosen')
            ->join('mahasiswa', 'mahasiswa.id = krs.mahasiswa_id')
            ->join('mata_kuliah', 'mata_kuliah.id = krs.mata_kuliah_id')
            ->join('dosen', 'dosen.id = mata_kuliah.dosen_id', 'left');

        if ($mahasiswaId !== null) {
            $builder->where('krs.mahasiswa_id', $mahasiswaId);
        }
        if ($dosenId !== null) {
            $builder->where('mata_kuliah.dosen_id', $dosenId);
        }

        return $builder->orderBy('krs.id', 'DESC')->findAll();
    }
}
