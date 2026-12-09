<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
    <title><?= esc($title ?? 'Admin DIET TOMORROW') ?></title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/startbootstrap-sb-admin-2/4.1.4/css/sb-admin-2.min.css" rel="stylesheet">
</head>
<body id="page-top">
    <div id="wrapper">
        <ul class="navbar-nav bg-gradient-success sidebar sidebar-dark accordion" id="accordionSidebar">
            <a class="sidebar-brand d-flex align-items-center justify-content-center" href="<?= base_url('/admin/dashboard') ?>">
                <div class="sidebar-brand-icon"><i class="fas fa-leaf"></i></div>
                <div class="sidebar-brand-text mx-2">DIET ADMIN</div>
            </a>
            <hr class="sidebar-divider my-0">
            <li class="nav-item"><a class="nav-link" href="<?= base_url('/admin/dashboard') ?>"><i class="fas fa-tachometer-alt fa-fw"></i><span>Dashboard</span></a></li>
            <hr class="sidebar-divider">
            <div class="sidebar-heading">Toko Online</div>
            <li class="nav-item"><a class="nav-link" href="<?= base_url('/admin/products') ?>"><i class="fas fa-utensils fa-fw"></i><span>Produk</span></a></li>
            <li class="nav-item"><a class="nav-link" href="<?= base_url('/admin/orders') ?>"><i class="fas fa-shopping-bag fa-fw"></i><span>Pesanan</span></a></li>
            <hr class="sidebar-divider">
            <li class="nav-item"><a class="nav-link" href="<?= base_url('/') ?>"><i class="fas fa-store fa-fw"></i><span>Lihat Toko</span></a></li>
            <li class="nav-item"><a class="nav-link" href="<?= base_url('/admin/logout') ?>"><i class="fas fa-sign-out-alt fa-fw"></i><span>Logout</span></a></li>
        </ul>

        <div id="content-wrapper" class="d-flex flex-column">
            <div id="content">
                <nav class="navbar navbar-expand navbar-light bg-white topbar mb-4 static-top shadow">
                    <span class="font-weight-bold text-success"><?= esc($title ?? 'Admin') ?></span>
                    <ul class="navbar-nav ml-auto">
                        <li class="nav-item"><span class="nav-link text-gray-600 small"><?= esc(session()->get('admin_nama')) ?></span></li>
                    </ul>
                </nav>
                <div class="container-fluid">
                    <?php if (session()->getFlashdata('success')): ?>
                        <div class="alert alert-success"><?= esc(session()->getFlashdata('success')) ?></div>
                    <?php endif; ?>
                    <?php if (session()->getFlashdata('error')): ?>
                        <div class="alert alert-danger"><?= esc(session()->getFlashdata('error')) ?></div>
                    <?php endif; ?>
                    <?= $this->renderSection('content') ?>
                </div>
            </div>
        </div>
    </div>
    <script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/startbootstrap-sb-admin-2/4.1.4/js/sb-admin-2.min.js"></script>
</body>
</html>
