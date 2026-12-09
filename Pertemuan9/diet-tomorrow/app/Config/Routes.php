<?php

use CodeIgniter\Router\RouteCollection;

/**
 * @var RouteCollection $routes
 */

// Halaman Toko Online / Publik (Bootstrap 5)
$routes->get('/', 'ShopController::index');
$routes->get('/produk/(:num)', 'ShopController::detail/$1');
$routes->get('/about', 'ShopController::about');
$routes->get('/contact', 'ShopController::contact');

// Keranjang Belanja & Checkout
$routes->get('/cart', 'CartController::index');
$routes->post('/cart/add', 'CartController::add');
$routes->post('/cart/update', 'CartController::update');
$routes->get('/cart/remove/(:num)', 'CartController::remove/$1');
$routes->get('/checkout', 'CheckoutController::index');
$routes->post('/checkout/process', 'CheckoutController::process');
$routes->get('/checkout/success/(:segment)', 'CheckoutController::success/$1');

// Autentikasi Admin
$routes->get('/admin/login', 'AuthController::login');
$routes->post('/admin/login', 'AuthController::attemptLogin');
$routes->get('/admin/logout', 'AuthController::logout');

// Panel Administrator (SB Admin 2 - Dilindungi AdminFilter)
$routes->group('admin', ['filter' => 'admin'], static function ($routes) {
    $routes->get('/', 'Admin\DashboardController::index');
    $routes->get('dashboard', 'Admin\DashboardController::index');

    // CRUD Produk + Upload Gambar
    $routes->get('products', 'Admin\ProductController::index');
    $routes->get('products/create', 'Admin\ProductController::create');
    $routes->post('products/store', 'Admin\ProductController::store');
    $routes->get('products/edit/(:num)', 'Admin\ProductController::edit/$1');
    $routes->post('products/update/(:num)', 'Admin\ProductController::update/$1');
    $routes->post('products/delete/(:num)', 'Admin\ProductController::delete/$1');

    // Pengelolaan Pesanan
    $routes->get('orders', 'Admin\OrderController::index');
    $routes->get('orders/(:num)', 'Admin\OrderController::detail/$1');
    $routes->post('orders/status/(:num)', 'Admin\OrderController::updateStatus/$1');
});
