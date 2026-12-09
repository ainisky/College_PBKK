<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow mb-4">
    <div class="card-header"><h6 class="m-0 font-weight-bold text-primary">Tambah Mahasiswa</h6></div>
    <div class="card-body">
        <form action="<?= base_url('/admin/mahasiswa/store') ?>" method="post" class="form-row">
            <?= csrf_field() ?>
            <div class="col-md-2 mb-2"><input name="nim" class="form-control" placeholder="NIM" required></div>
            <div class="col-md-4 mb-2"><input name="nama" class="form-control" placeholder="Nama Lengkap" required></div>
            <div class="col-md-3 mb-2"><input name="prodi" class="form-control" placeholder="Program Studi" required></div>
            <div class="col-md-2 mb-2"><input name="angkatan" type="number" class="form-control" placeholder="Angkatan" value="<?= date('Y') ?>" required></div>
            <div class="col-md-1 mb-2"><button class="btn btn-primary btn-block">Tambah</button></div>
        </form>
    </div>
</div>

<div class="card shadow">
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>NIM</th><th>Nama</th><th>Prodi</th><th>Angkatan</th><th width="90">Aksi</th></tr></thead>
            <tbody>
                <?php foreach ($mahasiswa as $m): ?>
                <tr>
                    <td><?= esc($m['nim']) ?></td>
                    <td><?= esc($m['nama']) ?></td>
                    <td><?= esc($m['prodi']) ?></td>
                    <td><?= esc($m['angkatan']) ?></td>
                    <td>
                        <form action="<?= base_url('/admin/mahasiswa/delete/' . $m['id']) ?>" method="post" onsubmit="return confirm('Hapus mahasiswa?')">
                            <?= csrf_field() ?>
                            <button class="btn btn-danger btn-sm">Hapus</button>
                        </form>
                    </td>
                </tr>
                <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>
<?= $this->endSection() ?>
