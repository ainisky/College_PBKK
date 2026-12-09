<?= $this->extend('layouts/shop') ?>
<?= $this->section('content') ?>
<div class="card shadow-sm border-0 p-4">
    <div class="row g-4">
        <div class="col-md-5">
            <img src="<?= base_url('uploads/products/' . esc($product['gambar'])) ?>"
                 onerror="this.src='https://placehold.co/500x360/198754/ffffff?text=<?= urlencode($product['nama']) ?>'"
                 class="img-fluid rounded" alt="<?= esc($product['nama']) ?>">
        </div>
        <div class="col-md-7">
            <span class="badge bg-success mb-2"><?= esc($product['kategori']) ?> &bull; <?= esc($product['kalori']) ?> kkal</span>
            <h2 class="fw-bold"><?= esc($product['nama']) ?></h2>
            <h4 class="text-success fw-bold my-3">Rp <?= number_format($product['harga'], 0, ',', '.') ?></h4>
            <p class="text-muted"><?= esc($product['deskripsi']) ?></p>
            <p class="small">Stok tersedia: <strong><?= esc($product['stok']) ?></strong></p>
            <form action="<?= base_url('/cart/add') ?>" method="post" class="d-flex gap-2 mt-3" style="max-width:300px;">
                <?= csrf_field() ?>
                <input type="hidden" name="product_id" value="<?= $product['id'] ?>">
                <input type="number" name="qty" value="1" min="1" max="<?= esc($product['stok']) ?>" class="form-control" style="width:90px;">
                <button class="btn btn-success flex-grow-1" <?= $product['stok'] < 1 ? 'disabled' : '' ?>>Tambah ke Keranjang</button>
            </form>
        </div>
    </div>
</div>
<?= $this->endSection() ?>
