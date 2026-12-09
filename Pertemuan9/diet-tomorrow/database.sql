-- Database: ci4_diet_tomorrow
CREATE DATABASE IF NOT EXISTS `ci4_diet_tomorrow` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `ci4_diet_tomorrow`;

CREATE TABLE IF NOT EXISTS `users` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `username` VARCHAR(50) NOT NULL UNIQUE,
  `nama_lengkap` VARCHAR(100) NOT NULL,
  `email` VARCHAR(120) NOT NULL UNIQUE,
  `password` VARCHAR(255) NOT NULL,
  `role` ENUM('admin','customer') NOT NULL DEFAULT 'admin',
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `products` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `nama` VARCHAR(150) NOT NULL,
  `kategori` VARCHAR(60) NOT NULL,
  `kalori` INT(5) NOT NULL DEFAULT 0,
  `harga` INT(11) UNSIGNED NOT NULL,
  `stok` INT(11) UNSIGNED NOT NULL DEFAULT 0,
  `deskripsi` TEXT NULL,
  `gambar` VARCHAR(255) NOT NULL DEFAULT 'default-food.png',
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `orders` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `order_code` VARCHAR(30) NOT NULL UNIQUE,
  `nama_pembeli` VARCHAR(120) NOT NULL,
  `email_pembeli` VARCHAR(120) NOT NULL,
  `telepon` VARCHAR(25) NOT NULL,
  `alamat` TEXT NOT NULL,
  `total_harga` INT(11) UNSIGNED NOT NULL,
  `status` ENUM('pending','diproses','dikirim','selesai','dibatalkan') NOT NULL DEFAULT 'pending',
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `order_items` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `order_id` INT(11) UNSIGNED NOT NULL,
  `product_id` INT(11) UNSIGNED NULL,
  `nama_produk` VARCHAR(150) NOT NULL,
  `harga` INT(11) UNSIGNED NOT NULL,
  `qty` INT(11) UNSIGNED NOT NULL,
  `subtotal` INT(11) UNSIGNED NOT NULL,
  PRIMARY KEY (`id`),
  FOREIGN KEY (`order_id`) REFERENCES `orders`(`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  FOREIGN KEY (`product_id`) REFERENCES `products`(`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
-- Catatan: Jalankan `php spark db:seed DietTomorrowSeeder` untuk mengisi akun admin dan produk awal.
