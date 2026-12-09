<?php

namespace App\Database\Migrations;

use CodeIgniter\Database\Migration;

class CreateDietTomorrowTables extends Migration
{
    public function up()
    {
        // Tabel users (admin)
        $this->forge->addField([
            'id'           => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true, 'auto_increment' => true],
            'username'     => ['type' => 'VARCHAR', 'constraint' => 50, 'unique' => true],
            'nama_lengkap' => ['type' => 'VARCHAR', 'constraint' => 100],
            'email'        => ['type' => 'VARCHAR', 'constraint' => 120, 'unique' => true],
            'password'     => ['type' => 'VARCHAR', 'constraint' => 255],
            'role'         => ['type' => 'ENUM', 'constraint' => ['admin', 'customer'], 'default' => 'admin'],
            'created_at'   => ['type' => 'DATETIME', 'null' => true],
            'updated_at'   => ['type' => 'DATETIME', 'null' => true],
        ]);
        $this->forge->addKey('id', true);
        $this->forge->createTable('users');

        // Tabel products
        $this->forge->addField([
            'id'         => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true, 'auto_increment' => true],
            'nama'       => ['type' => 'VARCHAR', 'constraint' => 150],
            'kategori'   => ['type' => 'VARCHAR', 'constraint' => 60],
            'kalori'     => ['type' => 'INT', 'constraint' => 5, 'default' => 0],
            'harga'      => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true],
            'stok'       => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true, 'default' => 0],
            'deskripsi'  => ['type' => 'TEXT', 'null' => true],
            'gambar'     => ['type' => 'VARCHAR', 'constraint' => 255, 'default' => 'default-food.png'],
            'created_at' => ['type' => 'DATETIME', 'null' => true],
            'updated_at' => ['type' => 'DATETIME', 'null' => true],
        ]);
        $this->forge->addKey('id', true);
        $this->forge->createTable('products');

        // Tabel orders
        $this->forge->addField([
            'id'             => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true, 'auto_increment' => true],
            'order_code'     => ['type' => 'VARCHAR', 'constraint' => 30, 'unique' => true],
            'nama_pembeli'   => ['type' => 'VARCHAR', 'constraint' => 120],
            'email_pembeli'  => ['type' => 'VARCHAR', 'constraint' => 120],
            'telepon'        => ['type' => 'VARCHAR', 'constraint' => 25],
            'alamat'         => ['type' => 'TEXT'],
            'total_harga'    => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true],
            'status'         => ['type' => 'ENUM', 'constraint' => ['pending', 'diproses', 'dikirim', 'selesai', 'dibatalkan'], 'default' => 'pending'],
            'created_at'     => ['type' => 'DATETIME', 'null' => true],
            'updated_at'     => ['type' => 'DATETIME', 'null' => true],
        ]);
        $this->forge->addKey('id', true);
        $this->forge->createTable('orders');

        // Tabel order_items
        $this->forge->addField([
            'id'         => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true, 'auto_increment' => true],
            'order_id'   => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true],
            'product_id' => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true, 'null' => true],
            'nama_produk'=> ['type' => 'VARCHAR', 'constraint' => 150],
            'harga'      => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true],
            'qty'        => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true],
            'subtotal'   => ['type' => 'INT', 'constraint' => 11, 'unsigned' => true],
        ]);
        $this->forge->addKey('id', true);
        $this->forge->addForeignKey('order_id', 'orders', 'id', 'CASCADE', 'CASCADE');
        $this->forge->addForeignKey('product_id', 'products', 'id', 'SET NULL', 'CASCADE');
        $this->forge->createTable('order_items');
    }

    public function down()
    {
        $this->forge->dropTable('order_items', true);
        $this->forge->dropTable('orders', true);
        $this->forge->dropTable('products', true);
        $this->forge->dropTable('users', true);
    }
}
