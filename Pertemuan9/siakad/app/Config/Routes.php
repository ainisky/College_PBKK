<?php

use CodeIgniter\Router\RouteCollection;

/**
 * @var RouteCollection $routes
 */

// Halaman Publik (Bootstrap 5)
$routes->get('/', 'Home::index');
$routes->get('/about', 'Home::about');
$routes->get('/contact', 'Home::contact');

// Autentikasi
$routes->get('/login', 'AuthController::login');
$routes->post('/login', 'AuthController::attemptLogin');
$routes->get('/logout', 'AuthController::logout');

// Dashboard Umum (Semua role yang login)
$routes->get('/dashboard', 'DashboardController::index', ['filter' => 'auth']);

// Hak Akses ADMIN: Kelola Mahasiswa, Dosen, Mata Kuliah
$routes->group('admin', ['filter' => ['auth', 'role:admin']], static function ($routes) {
    $routes->get('mahasiswa', 'Admin\MahasiswaController::index');
    $routes->post('mahasiswa/store', 'Admin\MahasiswaController::store');
    $routes->post('mahasiswa/delete/(:num)', 'Admin\MahasiswaController::delete/$1');

    $routes->get('dosen', 'Admin\DosenController::index');
    $routes->post('dosen/store', 'Admin\DosenController::store');
    $routes->post('dosen/delete/(:num)', 'Admin\DosenController::delete/$1');

    $routes->get('matakuliah', 'Admin\MataKuliahController::index');
    $routes->post('matakuliah/store', 'Admin\MataKuliahController::store');
    $routes->post('matakuliah/delete/(:num)', 'Admin\MataKuliahController::delete/$1');
});

// Hak Akses DOSEN & ADMIN: Input Nilai & Kelas
$routes->group('dosen', ['filter' => ['auth', 'role:dosen,admin']], static function ($routes) {
    $routes->get('nilai', 'AkademikController::nilaiIndex');
    $routes->post('nilai/update/(:num)', 'AkademikController::updateNilai/$1');
});

// Hak Akses MAHASISWA & ADMIN: KRS & Transkrip
$routes->group('mahasiswa', ['filter' => ['auth', 'role:mahasiswa,admin']], static function ($routes) {
    $routes->get('krs', 'AkademikController::krsIndex');
    $routes->post('krs/ambil', 'AkademikController::ambilKrs');
    $routes->post('krs/hapus/(:num)', 'AkademikController::hapusKrs/$1');
});
