<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow">
    <div class="card-header d-flex justify-content-between align-items-center">
        <h6 class="m-0 font-weight-bold text-success">Daftar Produk</h6>
        <a href="<?= base_url('/admin/products/create') ?>" class="btn btn-sm btn-success"><i class="fas fa-plus mr-1"></i>Tambah Produk</a>
    </div>
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>Nama</th><th>Kategori</th><th>Kalori</th><th>Harga</th><th>Stok</th><th width="140">Aksi</th></tr></thead>
            <tbody>
                <?php foreach ($products as $p): ?>
                <tr>
                    <td><?= esc($p['nama']) ?></td>
                    <td><?= esc($p['kategori']) ?></td>
                    <td><?= esc($p['kalori']) ?> kkal</td>
                    <td>Rp <?= number_format($p['harga'], 0, ',', '.') ?></td>
                    <td><?= esc($p['stok']) ?></td>
                    <td>
                        <a href="<?= base_url('/admin/products/edit/' . $p['id']) ?>" class="btn btn-warning btn-sm">Ubah</a>
                        <form action="<?= base_url('/admin/products/delete/' . $p['id']) ?>" method="post" class="d-inline" onsubmit="return confirm('Hapus produk?')">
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
