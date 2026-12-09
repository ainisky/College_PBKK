# Praktikum PBKK Pertemuan 6 — Student Registration (SQL Server & WPF ADO.NET)

| Informasi | Detail |
| :--- | :--- |
| **Nama** | Rifat Qurratu Aini Irwandi |
| **NRP** | 5025241233 |
| **Mata Kuliah** | Pemrograman Berbasis Kerangka Kerja (PBKK) |
| **Pertemuan** | Pertemuan 6 — SQL Server & WPF ADO.NET |
| **Studi Kasus** | Aplikasi **Student Registration** |

---

## Ringkasan Proyek

Repositori ini berisi implementasi dua praktikum yang saling terhubung pada studi kasus **Student Registration**:

1. **Praktikum 1 — Database Relasional `StudentRegistrationDB` (SQL Server & SSMS)**
   - Membuat database `StudentRegistrationDB` beserta tabel `Programs` dan `Students`.
   - Menerapkan relasi **one-to-many (1:N)** menggunakan `PRIMARY KEY`, `UNIQUE KEY`, dan `FOREIGN KEY`.
   - Mengisi data awal (*seed data*) dan menjalankan query `SELECT`, `JOIN`, `COUNT`, `WHERE`, serta `GROUP BY`.
   - Menguji integritas data untuk membuktikan constraint `FOREIGN KEY` dan `UNIQUE` menolak input tidak valid.

2. **Praktikum 2 — Aplikasi Desktop WPF dengan C# dan ADO.NET**
   - Membangun aplikasi desktop WPF (.NET 8) dengan pemisahan lapisan **Model** (`Models/`) dan **Repository** (`Repositories/`).
   - Membaca data dari SQL Server menggunakan `SqlConnection`, `SqlCommand`, dan `SqlDataReader` (`Microsoft.Data.SqlClient`).
   - Memetakan hasil query menjadi objek `Student` dan menampilkannya pada `DataGrid`, lengkap dengan tombol **Refresh Data**, fitur pencarian cepat, serta ringkasan **Total Mahasiswa** dan **Program Studi Aktif**.
   - Dirancang bersih sebagai fondasi untuk praktikum berikutnya (**CRUD** dan arsitektur **MVVM**).

---

## Struktur Folder

```text
pertemuan6/
├── README.md
├── LAPORAN_BLOG.md
├── database/
│   ├── 01_create_database_and_tables.sql   # DDL: Database, tabel Programs & Students, PK, UNIQUE, FK
│   ├── 02_seed_data.sql                    # DML: Data awal Programs (4) dan Students (8)
│   ├── 03_queries.sql                      # Query SELECT, JOIN, COUNT, WHERE, GROUP BY
│   └── 04_test_constraints.sql             # Pengujian penolakan data invalid (FK & UNIQUE)
└── StudentRegistrationApp/                 # Project WPF C# (.NET 8 + ADO.NET)
    ├── StudentRegistrationApp.csproj
    ├── appsettings.json                    # Konfigurasi Connection String SQL Server
    ├── App.xaml & App.xaml.cs
    ├── Models/
    │   ├── ProgramStudy.cs
    │   └── Student.cs
    ├── Repositories/
    │   ├── DatabaseConfig.cs
    │   └── StudentRepository.cs
    └── MainWindow.xaml & MainWindow.xaml.cs
```

---

## Prasyarat

- **SQL Server** (Express / Developer / LocalDB) & **SQL Server Management Studio (SSMS)**
- **.NET 8 SDK** (atau lebih baru, mendukung `net8.0-windows` / WPF)
- Windows 10 / 11

---

## Cara Menjalankan

### 1. Praktikum 1 — Menyiapkan Database di SSMS

1. Buka **SQL Server Management Studio (SSMS)** dan hubungkan ke instance SQL Server lokal Anda (misalnya `.\SQLEXPRESS`, `localhost`, atau `(localdb)\MSSQLLocalDB`).
2. Jalankan skrip SQL di folder `database/` secara berurutan:
   - `01_create_database_and_tables.sql` — membuat database `StudentRegistrationDB`, tabel `Programs`, dan `Students`.
   - `02_seed_data.sql` — mengisi data awal program studi dan mahasiswa.
   - `03_queries.sql` — menjalankan contoh query `SELECT`, `INNER JOIN`, `WHERE`, `COUNT`, dan `GROUP BY`.
   - `04_test_constraints.sql` — menguji constraint `FOREIGN KEY` (Error `547`) dan `UNIQUE` (Error `2627`).

### 2. Praktikum 2 — Menjalankan Aplikasi WPF

1. Sesuaikan connection string pada `StudentRegistrationApp/appsettings.json` dengan instance SQL Server Anda:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.\\SQLEXPRESS;Database=StudentRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```
   *(Jika memakai LocalDB, ganti `Server=.\\SQLEXPRESS` menjadi `Server=(localdb)\\MSSQLLocalDB`.)*

2. Jalankan melalui terminal (PowerShell) dari folder `pertemuan6`:
   ```powershell
   dotnet build .\StudentRegistrationApp\StudentRegistrationApp.csproj
   dotnet run --project .\StudentRegistrationApp\StudentRegistrationApp.csproj
   ```
3. Klik tombol **Refresh Data** untuk memuat ulang data langsung dari SQL Server melalui ADO.NET.
