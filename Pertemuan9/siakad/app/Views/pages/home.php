<?= $this->extend('layouts/public') ?>
<?= $this->section('content') ?>
<div class="p-5 bg-white rounded-3 shadow-sm border mb-4">
    <h1 class="display-6 fw-bold text-primary">Sistem Informasi Akademik (SIAKAD)</h1>
    <p class="fs-5 text-muted">Portal pengelolaan data mahasiswa, dosen, mata kuliah, KRS, dan penilaian berbasis hak akses (Admin, Dosen, Mahasiswa).</p>
    <a href="<?= base_url('/login') ?>" class="btn btn-primary btn-lg">Masuk ke SIAKAD</a>
</div>
<div class="row g-3 text-center">
    <div class="col-md-4"><div class="card p-4 shadow-sm border-0"><h2 class="fw-bold text-primary"><?= esc($totalMahasiswa) ?></h2><p class="mb-0 text-muted">Mahasiswa Terdaftar</p></div></div>
    <div class="col-md-4"><div class="card p-4 shadow-sm border-0"><h2 class="fw-bold text-success"><?= esc($totalDosen) ?></h2><p class="mb-0 text-muted">Dosen Pengampu</p></div></div>
    <div class="col-md-4"><div class="card p-4 shadow-sm border-0"><h2 class="fw-bold text-info"><?= esc($totalMk) ?></h2><p class="mb-0 text-muted">Mata Kuliah Aktif</p></div></div>
</div>
<?= $this->endSection() ?>
