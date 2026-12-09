# Praktikum PBKK Pertemuan 9 — CodeIgniter 4 (MVC)

Repositori ini berisi implementasi praktikum **Pemrograman Berbasis Kerangka Kerja (PBKK)** menggunakan **PHP** dan **CodeIgniter 4** dengan pola arsitektur **Model-View-Controller (MVC)**, database **MySQL**, **Bootstrap 5** untuk halaman publik/About/Contact, serta **SB Admin 2 (Bootstrap 4.6)** untuk dashboard administrator.

---

| Informasi | Detail |
| :--- | :--- |
| **Nama** | Rifat Qurratu Aini Irwandi |
| **NRP** | 5025241233 |

## Struktur Direktori

```text
pertemuan9/
├── latihan1-mahasiswa/   # Latihan 1: Aplikasi Pengelolaan Data Mahasiswa
├── siakad/               # Aplikasi Sistem Informasi Akademik (SIAKAD)
├── diet-tomorrow/        # Aplikasi Toko Online DIET TOMORROW
└── README.md
```

---

## Ringkasan Aplikasi

### 1. Latihan 1 — Aplikasi Pengelolaan Data Mahasiswa (`latihan1-mahasiswa/`)
- **Fitur Utama:**
  - Halaman publik (`Home`, `About`, `Contact`) dengan **Bootstrap 5**.
  - Dashboard Administrator dengan **SB Admin 2 (Bootstrap 4.6)**.
  - **CRUD Data Mahasiswa** (Tambah, Tampil, Pencarian, Ubah, Hapus) dengan validasi input.
  - **File Upload** foto mahasiswa (`public/uploads/mahasiswa/`) beserta penghapusan file lama saat update/delete.
  - **Autentikasi & Proteksi Akses** (Login, Register, Logout, Session, dan `AuthFilter`).
- **Database:** `ci4_latihan1_mahasiswa` | **Port default:** `8081`
- **Akun Seeder:** `admin` / `admin123`

### 2. Sistem Informasi Akademik — SIAKAD (`siakad/`)
- **Fitur Utama:**
  - Manajemen **Mahasiswa**, **Dosen**, dan **Mata Kuliah** (CRUD oleh Admin).
  - Aktivitas Akademik **KRS** (pengambilan mata kuliah oleh Mahasiswa) dan **Input Nilai** (oleh Dosen).
  - **Hak Akses Berbasis Peran (RBAC)** menggunakan `AuthFilter` dan `RoleFilter` (`admin`, `dosen`, `mahasiswa`).
  - Halaman publik (`Home`, `About`, `Contact`) menggunakan **Bootstrap 5**, dashboard menggunakan **SB Admin 2**.
- **Database:** `ci4_siakad` | **Port default:** `8082`
- **Akun Seeder:**
  - Admin: `admin` / `admin123`
  - Dosen: `dosen1` / `dosen123`
  - Mahasiswa: `mhs1` / `mhs123`

### 3. DIET TOMORROW — Toko Online Makanan Sehat (`diet-tomorrow/`)
- **Fitur Utama:**
  - **Storefront (Bootstrap 5):** Katalog produk makanan sehat (info kalori & stok), pencarian, filter kategori, detail produk, keranjang belanja berbasis **Session**, checkout pesanan, serta halaman `About` dan `Contact`.
  - **Admin Panel (SB Admin 2):** Dashboard ringkasan omzet/pesanan, **CRUD Produk + upload gambar**, dan **Pengelolaan Pesanan** (detail item & pembaruan status pesanan), dilindungi `AdminFilter`.
- **Database:** `ci4_diet_tomorrow` | **Port default:** `8083`
- **Akun Seeder:** `admin` / `admin123` (login melalui `/admin/login`)

---

## Teknologi yang Digunakan

- **Bahasa & Framework:** PHP 8.1+, CodeIgniter 4.5+
- **Arsitektur:** Model-View-Controller (MVC)
- **Database & Server:** MySQL, phpMyAdmin, Apache (XAMPP)
- **Dependency Manager:** Composer
- **Frontend:** Bootstrap 5 (halaman publik, About, Contact) & SB Admin 2 / Bootstrap 4.6 (dashboard admin)

---

## Cara Instalasi & Menjalankan (XAMPP + Composer)

1. **Aktifkan Apache & MySQL** di XAMPP Control Panel.
2. **Buat database di phpMyAdmin** (atau import file `database.sql` di masing-masing folder proyek):
   - `ci4_latihan1_mahasiswa`
   - `ci4_siakad`
   - `ci4_diet_tomorrow`
3. **Install dependensi, migrasi, seeder, dan jalankan server** pada masing-masing folder proyek:

```powershell
# Contoh untuk Latihan 1 (ulangi untuk siakad dan diet-tomorrow)
cd latihan1-mahasiswa
composer install
php spark migrate
php spark db:seed InitialSeeder
php spark serve --port 8081
```

Perintah seeder & port untuk dua proyek lainnya:
- **SIAKAD:** `php spark db:seed SiakadSeeder` lalu `php spark serve --port 8082`
- **DIET TOMORROW:** `php spark db:seed DietTomorrowSeeder` lalu `php spark serve --port 8083`
