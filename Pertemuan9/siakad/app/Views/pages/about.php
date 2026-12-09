<?= $this->extend('layouts/public') ?>
<?= $this->section('content') ?>
<div class="card shadow-sm border-0 p-4">
    <h2 class="fw-bold text-primary">Tentang SIAKAD</h2>
    <p>SIAKAD dibangun menggunakan CodeIgniter 4 dan arsitektur MVC dengan pemisahan hak akses (Role-Based Access Control) untuk Admin, Dosen, dan Mahasiswa.</p>
    <ul>
        <li><strong>Admin:</strong> Kelola data mahasiswa, dosen, mata kuliah, dan pantau KRS/nilai.</li>
        <li><strong>Dosen:</strong> Melihat peserta kelas dan menginput nilai huruf mahasiswa.</li>
        <li><strong>Mahasiswa:</strong> Mengambil mata kuliah (KRS) dan memantau transkrip nilai.</li>
    </ul>
</div>
<?= $this->endSection() ?>
