<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
    <title><?= esc($title ?? 'SIAKAD') ?> - Dashboard</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/startbootstrap-sb-admin-2/4.1.4/css/sb-admin-2.min.css" rel="stylesheet">
</head>
<body id="page-top">
    <div id="wrapper">
        <?php $role = session()->get('role'); ?>
        <ul class="navbar-nav bg-gradient-primary sidebar sidebar-dark accordion" id="accordionSidebar">
            <a class="sidebar-brand d-flex align-items-center justify-content-center" href="<?= base_url('/dashboard') ?>">
                <div class="sidebar-brand-icon"><i class="fas fa-university"></i></div>
                <div class="sidebar-brand-text mx-3">SIAKAD</div>
            </a>
            <hr class="sidebar-divider my-0">
            <li class="nav-item"><a class="nav-link" href="<?= base_url('/dashboard') ?>"><i class="fas fa-tachometer-alt fa-fw"></i><span>Dashboard</span></a></li>

            <?php if ($role === 'admin'): ?>
                <hr class="sidebar-divider">
                <div class="sidebar-heading">Master Akademik</div>
                <li class="nav-item"><a class="nav-link" href="<?= base_url('/admin/mahasiswa') ?>"><i class="fas fa-user-graduate fa-fw"></i><span>Mahasiswa</span></a></li>
                <li class="nav-item"><a class="nav-link" href="<?= base_url('/admin/dosen') ?>"><i class="fas fa-chalkboard-teacher fa-fw"></i><span>Dosen</span></a></li>
                <li class="nav-item"><a class="nav-link" href="<?= base_url('/admin/matakuliah') ?>"><i class="fas fa-book fa-fw"></i><span>Mata Kuliah</span></a></li>
            <?php endif; ?>

            <hr class="sidebar-divider">
            <div class="sidebar-heading">Aktivitas Akademik</div>
            <?php if (in_array($role, ['mahasiswa', 'admin'], true)): ?>
                <li class="nav-item"><a class="nav-link" href="<?= base_url('/mahasiswa/krs') ?>"><i class="fas fa-clipboard-list fa-fw"></i><span>KRS & Transkrip</span></a></li>
            <?php endif; ?>
            <?php if (in_array($role, ['dosen', 'admin'], true)): ?>
                <li class="nav-item"><a class="nav-link" href="<?= base_url('/dosen/nilai') ?>"><i class="fas fa-check-circle fa-fw"></i><span>Input Nilai</span></a></li>
            <?php endif; ?>

            <hr class="sidebar-divider">
            <li class="nav-item"><a class="nav-link" href="<?= base_url('/logout') ?>"><i class="fas fa-sign-out-alt fa-fw"></i><span>Logout</span></a></li>
        </ul>

        <div id="content-wrapper" class="d-flex flex-column">
            <div id="content">
                <nav class="navbar navbar-expand navbar-light bg-white topbar mb-4 static-top shadow">
                    <span class="font-weight-bold text-primary"><?= esc($title ?? 'SIAKAD') ?></span>
                    <ul class="navbar-nav ml-auto">
                        <li class="nav-item">
                            <span class="nav-link text-gray-700 small">
                                <span class="badge badge-primary mr-2"><?= strtoupper(esc($role)) ?></span>
                                <?= esc(session()->get('nama_lengkap')) ?>
                            </span>
                        </li>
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
