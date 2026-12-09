# ShopEase — Aplikasi Toko Online (ASP.NET Core MVC / C#)

**ShopEase** adalah aplikasi toko online berbasis **C# / ASP.NET Core MVC (.NET 10)** yang menyediakan katalog produk, keranjang belanja dengan pemeriksaan harga & stok, checkout berbasis alamat pengiriman, pembayaran manual dengan verifikasi bukti bayar, serta pengelolaan pesanan dan pengiriman berbasis hak akses (*Role-Based Access Control*).

---

## Identitas Pembuat

| Keterangan | Informasi |
| :--- | :--- |
| **Nama** | Rifat Qurratu Aini Irwandi |
| **NRP** | 5025241233 |

---

## Teknologi yang Digunakan

- **Bahasa & Framework:** C#, ASP.NET Core MVC (.NET 10)
- **ORM & Database:** Entity Framework Core 10 + SQLite (`shopease.db`, siap pakai tanpa konfigurasi server) & skema MySQL/InnoDB tersedia di `database_mysql.sql`
- **Autentikasi & Otorisasi:** ASP.NET Core Cookie Authentication + PBKDF2 (`PasswordHasher<User>`) + Policy RBAC (`CustomerOnly`, `AdminOnly`, `OperatorOnly`)
- **Frontend:** Razor Views + Bootstrap 5 + Custom CSS

---

## Fitur dan Hak Akses

| Fitur | Pengunjung | Customer | Admin | Operator |
| :--- | :---: | :---: | :---: | :---: |
| Melihat beranda, katalog, dan detail produk | ✅ | ✅ | ✅ | ✅ |
| Mencari produk, filter kategori, mengurutkan harga | ✅ | ✅ | ✅ | ✅ |
| Registrasi dan login | ✅ | — | — | — |
| Mengelola password akun sendiri (`/account`) | — | ✅ | ✅ | ✅ |
| Keranjang, alamat, checkout, dan pesanan sendiri | — | ✅ | — | — |
| Mengunggah bukti pembayaran pesanan sendiri | — | ✅ | — | — |
| Dashboard, produk, kategori, customer, laporan, dan pengaturan | — | — | ✅ | — |
| Melihat semua pesanan serta memverifikasi pembayaran | — | — | ✅ | — |
| Membatalkan pesanan sebelum pembayaran diverifikasi | — | — | ✅ | — |
| Mengelola pengiriman dan menyelesaikan pesanan | — | — | ✅ | ✅ |

> **Catatan Hak Akses:**
> - **Operator** hanya melihat pesanan dengan status `processing`, `shipped`, atau `completed`.
> - **Admin** dan **Operator** dapat melihat toko publik, tetapi fitur belanja dan checkout dibatasi khusus untuk **Customer**.

---

## Alur Aplikasi (Flow)

1. **Admin** login, membuka `/admin/settings`, lalu mengisi biaya pengiriman (awal `Rp0`) dan instruksi pembayaran untuk mengaktifkan fitur Checkout.
2. **Customer** login (atau mendaftar di `/register`), memilih produk, menambahkannya ke keranjang, dan menyimpan alamat pengiriman di `/account/addresses`.
3. **Customer** memeriksa keranjang (`/cart`) — jika harga produk berubah sejak ditambahkan, customer diminta meninjau dan memperbarui harga keranjang — lalu membuat pesanan melalui `/checkout`. Stok berkurang saat pesanan dibuat dan status awal pesanan adalah `pending_payment`.
4. **Customer** mengunggah bukti pembayaran di `/orders/{id}`; status pesanan berpindah ke `waiting_verification`.
5. **Admin** memeriksa bukti pembayaran di `/admin/orders/{id}`:
   - Jika **disetujui**, status menjadi `processing`.
   - Jika **ditolak** (wajib disertai alasan), status kembali ke `pending_payment` agar customer dapat mengunggah ulang bukti.
6. **Admin** atau **Operator** (`/operator/orders/{id}`) memasukkan nama kurir dan nomor resi untuk mengubah status menjadi `shipped`, lalu menandainya `completed`.
7. **Admin** dapat membatalkan pesanan berstatus `pending_payment` atau `waiting_verification`; stok produk otomatis dikembalikan saat pembatalan.

---

## Daftar Route Utama

### Halaman Publik
| Halaman | Route | Keterangan |
| :--- | :--- | :--- |
| Beranda | `/` | Hero featured product slider otomatis + panah kiri/kanan, kategori, produk, footer |
| Katalog | `/catalog` | Pencarian nama, filter kategori aktif, urutan harga, pagination |
| Detail Produk | `/product/{slug}` | Gambar, nama, harga, deskripsi, stok, tombol tambah ke keranjang (customer) |
| About & Contact | `/about`, `/contact` | Informasi toko dan halaman kontak |
| Photo Credits | `/photo-credits` | Sumber, nama pembuat, dan lisensi foto produk |
| Autentikasi | `/login`, `/register` | Form login dan registrasi customer |

### Halaman Customer & Akun
| Halaman | Route | Keterangan |
| :--- | :--- | :--- |
| Akun | `/account` | Informasi akun dan form ubah password (semua role login) |
| Alamat | `/account/addresses` | Tambah, ubah, hapus, dan tetapkan alamat utama |
| Keranjang | `/cart` | Daftar item, update jumlah, hapus, sinkronisasi perubahan harga |
| Checkout | `/checkout` | Pilih alamat, ringkasan subtotal + ongkir + total, konfirmasi pesanan |
| Pesanan | `/orders`, `/orders/{id}` | Daftar & detail pesanan, instruksi pembayaran, unggah bukti bayar |

### Panel Admin & Operator
| Panel | Route | Fungsi |
| :--- | :--- | :--- |
| Admin Dashboard | `/admin` | Ringkasan produk, customer, pesanan, penjualan, pembayaran perlu diperiksa |
| Admin Orders | `/admin/orders` | Pencarian/filter semua pesanan, verifikasi bayar, pembatalan, pengiriman |
| Admin Products | `/admin/products` | Pencarian/filter, tambah, ubah, aktif/nonaktif, unggah gambar produk |
| Admin Categories | `/admin/categories` | Pencarian, tambah, ubah, aktif/nonaktif kategori |
| Admin Customers | `/admin/customers` | Pencarian dan daftar customer |
| Admin Reports | `/admin/reports` | Laporan jumlah & nilai pesanan (`processing`, `shipped`, `completed`) per rentang tanggal |
| Admin Settings | `/admin/settings` | Pengaturan ongkir tetap dan instruksi pembayaran |
| Operator Orders | `/operator/orders` | Antrean pesanan `processing`, `shipped`, `completed`; input kurir/resi & selesaikan |

---

## Struktur Database (12 Tabel)

| Tabel | Fungsi |
| :--- | :--- |
| `users` | Akun, password hash, role, dan status pengguna |
| `categories`, `products` | Kategori, produk, harga, stok, gambar, dan kredit foto |
| `carts`, `cart_items` | Keranjang customer, item, jumlah, dan harga snapshot saat ditambahkan |
| `addresses` | Alamat customer dan penanda alamat utama |
| `orders`, `order_items` | Identitas pesanan, salinan alamat, status, harga, dan rincian item saat checkout |
| `payments` | Status pembayaran, bukti bayar, alasan penolakan, dan verifikator |
| `shipments` | Kurir, nomor resi, waktu pengiriman, dan waktu penyelesaian |
| `order_status_events` | Riwayat perubahan status dan pengguna yang melakukannya |
| `settings` | Ongkir tetap, instruksi pembayaran, dan kesiapan checkout |

---
Database SQLite (`shopease.db`), data awal, dan gambar produk akan dibuat otomatis saat aplikasi pertama kali dijalankan.

### Akun Demo (Seeder)

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@shopease.local` | `admin123` |
| **Operator** | `operator@shopease.local` | `operator123` |
| **Customer** | `customer@shopease.local` | `customer123` |
