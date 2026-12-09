<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title ?? 'DIET TOMORROW') ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet">
</head>
<body class="bg-light d-flex flex-column min-vh-100">
    <?php $cartCount = array_sum(array_column(session()->get('cart') ?? [], 'qty')); ?>
    <nav class="navbar navbar-expand-lg navbar-dark bg-success shadow-sm">
        <div class="container">
            <a class="navbar-brand fw-bold" href="<?= base_url('/') ?>"><i class="bi bi-leaf-fill me-2"></i>DIET TOMORROW</a>
            <div class="collapse navbar-collapse">
                <ul class="navbar-nav me-auto">
                    <li class="nav-item"><a class="nav-link" href="<?= base_url('/') ?>">Katalog</a></li>
                    <li class="nav-item"><a class="nav-link" href="<?= base_url('/about') ?>">About</a></li>
                    <li class="nav-item"><a class="nav-link" href="<?= base_url('/contact') ?>">Contact</a></li>
                </ul>
                <div class="d-flex gap-2">
                    <a href="<?= base_url('/cart') ?>" class="btn btn-light btn-sm fw-semibold">
                        <i class="bi bi-cart3 me-1"></i>Keranjang <span class="badge bg-success"><?= $cartCount ?></span>
                    </a>
                    <a href="<?= base_url('/admin/dashboard') ?>" class="btn btn-outline-light btn-sm">Admin</a>
                </div>
            </div>
        </div>
    </nav>

    <main class="container py-4 flex-grow-1">
        <?php if (session()->getFlashdata('success')): ?>
            <div class="alert alert-success"><?= esc(session()->getFlashdata('success')) ?></div>
        <?php endif; ?>
        <?php if (session()->getFlashdata('error')): ?>
            <div class="alert alert-danger"><?= esc(session()->getFlashdata('error')) ?></div>
        <?php endif; ?>
        <?= $this->renderSection('content') ?>
    </main>

    <footer class="bg-dark text-white-50 py-3 text-center small mt-auto">
        &copy; <?= date('Y') ?> DIET TOMORROW — Healthy Catering & E-Commerce (CodeIgniter 4)
    </footer>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
