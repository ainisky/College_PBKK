<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="row">
    <div class="col-md-3 mb-4"><div class="card border-left-primary shadow py-2"><div class="card-body"><div class="text-xs font-weight-bold text-primary text-uppercase">Mahasiswa</div><div class="h5 font-weight-bold"><?= esc($totalMahasiswa) ?></div></div></div></div>
    <div class="col-md-3 mb-4"><div class="card border-left-success shadow py-2"><div class="card-body"><div class="text-xs font-weight-bold text-success text-uppercase">Dosen</div><div class="h5 font-weight-bold"><?= esc($totalDosen) ?></div></div></div></div>
    <div class="col-md-3 mb-4"><div class="card border-left-info shadow py-2"><div class="card-body"><div class="text-xs font-weight-bold text-info text-uppercase">Mata Kuliah</div><div class="h5 font-weight-bold"><?= esc($totalMk) ?></div></div></div></div>
    <div class="col-md-3 mb-4"><div class="card border-left-warning shadow py-2"><div class="card-body"><div class="text-xs font-weight-bold text-warning text-uppercase">Total KRS</div><div class="h5 font-weight-bold"><?= esc($totalKrs) ?></div></div></div></div>
</div>
<div class="card shadow">
    <div class="card-body">
        <h5 class="font-weight-bold text-primary">Selamat Datang, <?= esc(session()->get('nama_lengkap')) ?></h5>
        <p class="mb-0">Anda login dengan peran <strong><?= strtoupper(esc($role)) ?></strong>. Gunakan menu di sidebar kiri sesuai hak akses Anda.</p>
    </div>
</div>
<?= $this->endSection() ?>
