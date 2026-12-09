<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow mb-4">
    <div class="card-header"><h6 class="m-0 font-weight-bold text-primary">Tambah Dosen</h6></div>
    <div class="card-body">
        <form action="<?= base_url('/admin/dosen/store') ?>" method="post" class="form-row">
            <?= csrf_field() ?>
            <div class="col-md-2 mb-2"><input name="nidn" class="form-control" placeholder="NIDN" required></div>
            <div class="col-md-3 mb-2"><input name="nama" class="form-control" placeholder="Nama Dosen" required></div>
            <div class="col-md-3 mb-2"><input name="bidang" class="form-control" placeholder="Bidang Keahlian" required></div>
            <div class="col-md-3 mb-2"><input name="email" type="email" class="form-control" placeholder="Email" required></div>
            <div class="col-md-1 mb-2"><button class="btn btn-primary btn-block">Tambah</button></div>
        </form>
    </div>
</div>

<div class="card shadow">
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>NIDN</th><th>Nama</th><th>Bidang</th><th>Email</th><th width="90">Aksi</th></tr></thead>
            <tbody>
                <?php foreach ($dosen as $d): ?>
                <tr>
                    <td><?= esc($d['nidn']) ?></td>
                    <td><?= esc($d['nama']) ?></td>
                    <td><?= esc($d['bidang']) ?></td>
                    <td><?= esc($d['email']) ?></td>
                    <td>
                        <form action="<?= base_url('/admin/dosen/delete/' . $d['id']) ?>" method="post" onsubmit="return confirm('Hapus dosen?')">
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
