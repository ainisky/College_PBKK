-- Database: ci4_siakad
CREATE DATABASE IF NOT EXISTS `ci4_siakad` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `ci4_siakad`;

CREATE TABLE IF NOT EXISTS `users` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `username` VARCHAR(50) NOT NULL UNIQUE,
  `nama_lengkap` VARCHAR(120) NOT NULL,
  `email` VARCHAR(120) NOT NULL UNIQUE,
  `password` VARCHAR(255) NOT NULL,
  `role` ENUM('admin','dosen','mahasiswa') NOT NULL DEFAULT 'mahasiswa',
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `dosen` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `user_id` INT(11) UNSIGNED NULL,
  `nidn` VARCHAR(20) NOT NULL UNIQUE,
  `nama` VARCHAR(120) NOT NULL,
  `bidang` VARCHAR(100) NOT NULL,
  `email` VARCHAR(120) NOT NULL,
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`),
  FOREIGN KEY (`user_id`) REFERENCES `users`(`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `mahasiswa` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `user_id` INT(11) UNSIGNED NULL,
  `nim` VARCHAR(20) NOT NULL UNIQUE,
  `nama` VARCHAR(120) NOT NULL,
  `prodi` VARCHAR(100) NOT NULL,
  `angkatan` YEAR NOT NULL,
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`),
  FOREIGN KEY (`user_id`) REFERENCES `users`(`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `mata_kuliah` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `kode_mk` VARCHAR(20) NOT NULL UNIQUE,
  `nama_mk` VARCHAR(120) NOT NULL,
  `sks` TINYINT(2) UNSIGNED NOT NULL,
  `semester` TINYINT(2) UNSIGNED NOT NULL,
  `dosen_id` INT(11) UNSIGNED NULL,
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`),
  FOREIGN KEY (`dosen_id`) REFERENCES `dosen`(`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `krs` (
  `id` INT(11) UNSIGNED NOT NULL AUTO_INCREMENT,
  `mahasiswa_id` INT(11) UNSIGNED NOT NULL,
  `mata_kuliah_id` INT(11) UNSIGNED NOT NULL,
  `tahun_ajaran` VARCHAR(20) NOT NULL DEFAULT '2025/2026 Ganjil',
  `nilai_huruf` VARCHAR(3) NULL,
  `created_at` DATETIME NULL,
  `updated_at` DATETIME NULL,
  PRIMARY KEY (`id`),
  FOREIGN KEY (`mahasiswa_id`) REFERENCES `mahasiswa`(`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  FOREIGN KEY (`mata_kuliah_id`) REFERENCES `mata_kuliah`(`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
-- Catatan: Jalankan `php spark db:seed SiakadSeeder` untuk mengisi akun admin/dosen/mahasiswa beserta data awal.
