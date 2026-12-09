<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow">
    <div class="card-header"><h6 class="m-0 font-weight-bold text-success"><?= $mode === 'edit' ? 'Ubah Produk' : 'Tambah Produk' ?></h6></div>
    <div class="card-body">
        <form action="<?= $mode === 'edit' ? base_url('/admin/products/update/' . $product['id']) : base_url('/admin/products/store') ?>" method="post" enctype="multipart/form-data">
            <?= csrf_field() ?>
            <div class="form-row">
                <div class="form-group col-md-6"><label>Nama Produk</label><input name="nama" class="form-control" value="<?= old('nama', $product['nama'] ?? '') ?>" required></div>
                <div class="form-group col-md-6"><label>Kategori</label><input name="kategori" class="form-control" value="<?= old('kategori', $product['kategori'] ?? '') ?>" placeholder="High Protein / Low Carb / Breakfast" required></div>
            </div>
            <div class="form-row">
                <div class="form-group col-md-4"><label>Kalori (kkal)</label><input type="number" name="kalori" class="form-control" value="<?= old('kalori', $product['kalori'] ?? 300) ?>" required></div>
                <div class="form-group col-md-4"><label>Harga (Rp)</label><input type="number" name="harga" class="form-control" value="<?= old('harga', $product['harga'] ?? 0) ?>" required></div>
                <div class="form-group col-md-4"><label>Stok</label><input type="number" name="stok" class="form-control" value="<?= old('stok', $product['stok'] ?? 10) ?>" required></div>
            </div>
            <div class="form-group"><label>Deskripsi</label><textarea name="deskripsi" rows="3" class="form-control"><?= old('deskripsi', $product['deskripsi'] ?? '') ?></textarea></div>
            <div class="form-group"><label>Gambar Produk</label><input type="file" name="gambar" class="form-control-file" accept="image/*"></div>
            <button class="btn btn-success">Simpan</button>
            <a href="<?= base_url('/admin/products') ?>" class="btn btn-secondary">Batal</a>
        </form>
    </div>
</div>
<?= $this->endSection() ?>
