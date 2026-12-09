<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?= esc($title ?? 'SIAKAD') ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet">
</head>
<body class="bg-light d-flex flex-column min-vh-100">
    <nav class="navbar navbar-expand-lg navbar-dark bg-indigo shadow-sm" style="background-color:#1e3a8a;">
        <div class="container">
            <a class="navbar-brand fw-bold" href="<?= base_url('/') ?>"><i class="bi bi-bank2 me-2"></i>SIAKAD CI4</a>
            <div class="collapse navbar-collapse">
                <ul class="navbar-nav me-auto">
                    <li class="nav-item"><a class="nav-link" href="<?= base_url('/') ?>">Beranda</a></li>
                    <li class="nav-item"><a class="nav-link" href="<?= base_url('/about') ?>">About</a></li>
                    <li class="nav-item"><a class="nav-link" href="<?= base_url('/contact') ?>">Contact</a></li>
                </ul>
                <?php if (session()->get('isLoggedIn')): ?>
                    <a href="<?= base_url('/dashboard') ?>" class="btn btn-light btn-sm me-2">Dashboard</a>
                    <a href="<?= base_url('/logout') ?>" class="btn btn-outline-light btn-sm">Logout</a>
                <?php else: ?>
                    <a href="<?= base_url('/login') ?>" class="btn btn-light btn-sm fw-semibold">Login Portal</a>
                <?php endif; ?>
            </div>
        </div>
    </nav>
    <main class="container py-5 flex-grow-1"><?= $this->renderSection('content') ?></main>
    <footer class="bg-dark text-white-50 py-3 text-center small mt-auto">&copy; <?= date('Y') ?> SIAKAD — Praktikum PBKK CodeIgniter 4</footer>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
