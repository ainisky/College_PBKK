<?php

namespace App\Database\Seeds;

use CodeIgniter\Database\Seeder;

class DietTomorrowSeeder extends Seeder
{
    public function run()
    {
        $now = date('Y-m-d H:i:s');

        $this->db->table('users')->insert([
            'username'     => 'admin',
            'nama_lengkap' => 'Admin Diet Tomorrow',
            'email'        => 'admin@diettomorrow.id',
            'password'     => password_hash('admin123', PASSWORD_DEFAULT),
            'role'         => 'admin',
            'created_at'   => $now,
            'updated_at'   => $now,
        ]);

        $this->db->table('products')->insertBatch([
            [
                'nama'       => 'Grilled Chicken Quinoa Bowl',
                'kategori'   => 'High Protein',
                'kalori'     => 420,
                'harga'      => 45000,
                'stok'       => 25,
                'deskripsi'  => 'Dada ayam panggang herb dengan quinoa organik, brokoli kukus, dan saus wijen rendah kalori.',
                'gambar'     => 'default-food.png',
                'created_at' => $now,
                'updated_at' => $now,
            ],
            [
                'nama'       => 'Avocado Salmon Salad',
                'kategori'   => 'Low Carb',
                'kalori'     => 380,
                'harga'      => 58000,
                'stok'       => 18,
                'deskripsi'  => 'Salmon panggang kaya Omega-3, alpukat segar, selada romaine, dan lemon olive dressing.',
                'gambar'     => 'default-food.png',
                'created_at' => $now,
                'updated_at' => $now,
            ],
            [
                'nama'       => 'Overnight Berry Chia Oats',
                'kategori'   => 'Breakfast',
                'kalori'     => 290,
                'harga'      => 32000,
                'stok'       => 30,
                'deskripsi'  => 'Rolled oats dengan susu almond, chia seed, blueberry, dan madu murni tanpa gula tambahan.',
                'gambar'     => 'default-food.png',
                'created_at' => $now,
                'updated_at' => $now,
            ],
            [
                'nama'       => 'Green Detox Cold-Pressed Juice',
                'kategori'   => 'Minuman Sehat',
                'kalori'     => 110,
                'harga'      => 28000,
                'stok'       => 40,
                'deskripsi'  => 'Perasan dingin kale, apel hijau, seledri, timun, dan lemon segar 100% alami.',
                'gambar'     => 'default-food.png',
                'created_at' => $now,
                'updated_at' => $now,
            ],
        ]);
    }
}
