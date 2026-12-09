<?php

namespace App\Database\Seeds;

use CodeIgniter\Database\Seeder;

class SiakadSeeder extends Seeder
{
    public function run()
    {
        $now = date('Y-m-d H:i:s');

        // 1. Akun pengguna untuk 3 role
        $this->db->table('users')->insertBatch([
            [
                'username'     => 'admin',
                'nama_lengkap' => 'Admin Akademik',
                'email'        => 'admin@siakad.ac.id',
                'password'     => password_hash('admin123', PASSWORD_DEFAULT),
                'role'         => 'admin',
                'created_at'   => $now,
                'updated_at'   => $now,
            ],
            [
                'username'     => 'dosen1',
                'nama_lengkap' => 'Dr. Hendra Wijaya, M.Kom.',
                'email'        => 'hendra@siakad.ac.id',
                'password'     => password_hash('dosen123', PASSWORD_DEFAULT),
                'role'         => 'dosen',
                'created_at'   => $now,
                'updated_at'   => $now,
            ],
            [
                'username'     => 'mhs1',
                'nama_lengkap' => 'Rina Kusuma',
                'email'        => 'rina@siakad.ac.id',
                'password'     => password_hash('mhs123', PASSWORD_DEFAULT),
                'role'         => 'mahasiswa',
                'created_at'   => $now,
                'updated_at'   => $now,
            ],
        ]);

        // 2. Data Dosen
        $this->db->table('dosen')->insert([
            'user_id'    => 2,
            'nidn'       => '0012048501',
            'nama'       => 'Dr. Hendra Wijaya, M.Kom.',
            'bidang'     => 'Rekayasa Perangkat Lunak',
            'email'      => 'hendra@siakad.ac.id',
            'created_at' => $now,
            'updated_at' => $now,
        ]);

        // 3. Data Mahasiswa
        $this->db->table('mahasiswa')->insert([
            'user_id'    => 3,
            'nim'        => '5025221010',
            'nama'       => 'Rina Kusuma',
            'prodi'      => 'Teknik Informatika',
            'angkatan'   => '2022',
            'created_at' => $now,
            'updated_at' => $now,
        ]);

        // 4. Mata Kuliah
        $this->db->table('mata_kuliah')->insertBatch([
            [
                'kode_mk'    => 'EF234501',
                'nama_mk'    => 'Pemrograman Berbasis Kerangka Kerja',
                'sks'        => 3,
                'semester'   => 5,
                'dosen_id'   => 1,
                'created_at' => $now,
                'updated_at' => $now,
            ],
            [
                'kode_mk'    => 'EF234502',
                'nama_mk'    => 'Pemrograman Web',
                'sks'        => 3,
                'semester'   => 4,
                'dosen_id'   => 1,
                'created_at' => $now,
                'updated_at' => $now,
            ],
            [
                'kode_mk'    => 'EF234503',
                'nama_mk'    => 'Manajemen Basis Data',
                'sks'        => 3,
                'semester'   => 4,
                'dosen_id'   => 1,
                'created_at' => $now,
                'updated_at' => $now,
            ],
        ]);

        // 5. KRS awal
        $this->db->table('krs')->insert([
            'mahasiswa_id'   => 1,
            'mata_kuliah_id' => 1,
            'tahun_ajaran'   => '2025/2026 Ganjil',
            'nilai_huruf'    => 'A',
            'created_at'     => $now,
            'updated_at'     => $now,
        ]);
    }
}
