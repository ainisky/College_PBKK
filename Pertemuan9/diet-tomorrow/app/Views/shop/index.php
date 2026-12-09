<?= $this->extend('layouts/shop') ?>
<?= $this->section('content') ?>
<div class="p-4 mb-4 bg-white rounded-3 shadow-sm border d-flex flex-wrap justify-content-between align-items-center">
    <div>
        <h2 class="fw-bold text-success mb-1">Menu Sehat DIET TOMORROW</h2>
        <p class="text-muted mb-0">Makanan sehat terukur kalori, segar setiap hari untuk gaya hidup lebih baik.</p>
    </div>
    <form method="get" action="<?= base_url('/') ?>" class="d-flex gap-2 mt-2 mt-md-0">
        <select name="kategori" class="form-select form-select-sm" style="width:160px;">
            <option value="">Semua Kategori</option>
            <?php foreach ($kategoriList as $kat): ?>
                <option value="<?= esc($kat) ?>" <?= ($selectedKat === $kat) ? 'selected' : '' ?>><?= esc($kat) ?></option>
            <?php endforeach; ?>
        </select>
        <input type="text" name="q" class="form-control form-control-sm" placeholder="Cari menu sehat..." value="<?= esc($keyword ?? '') ?>">
        <button class="btn btn-success btn-sm">Cari</button>
    </form>
</div>

<div class="row g-4">
    <?php if (empty($products)): ?>
        <div class="col-12 text-center text-muted py-5">Produk tidak ditemukan.</div>
    <?php else: ?>
        <?php foreach ($products as $p): ?>
            <div class="col-md-3">
                <div class="card h-100 shadow-sm border-0">
                    <img src="<?= base_url('uploads/products/' . esc($p['gambar'])) ?>"
                         onerror="this.src='https://placehold.co/400x260/198754/ffffff?text=<?= urlencode($p['nama']) ?>'"
                         class="card-img-top" style="height:170px; object-fit:cover;" alt="<?= esc($p['nama']) ?>">
                    <div class="card-body d-flex flex-column">
                        <span class="badge bg-success-subtle text-success mb-1 align-self-start"><?= esc($p['kategori']) ?> &bull; <?= esc($p['kalori']) ?> kkal</span>
                        <h6 class="fw-bold"><a href="<?= base_url('/produk/' . $p['id']) ?>" class="text-decoration-none text-dark"><?= esc($p['nama']) ?></a></h6>
                        <p class="small text-muted flex-grow-1"><?= esc(substr($p['deskripsi'] ?? '', 0, 75)) ?>...</p>
                        <div class="d-flex justify-content-between align-items-center mb-2">
                            <span class="fw-bold text-success">Rp <?= number_format($p['harga'], 0, ',', '.') ?></span>
                            <small class="text-muted">Stok: <?= esc($p['stok']) ?></small>
                        </div>
                        <form action="<?= base_url('/cart/add') ?>" method="post">
                            <?= csrf_field() ?>
                            <input type="hidden" name="product_id" value="<?= $p['id'] ?>">
                            <input type="hidden" name="qty" value="1">
                            <button class="btn btn-success btn-sm w-100" <?= $p['stok'] < 1 ? 'disabled' : '' ?>>
                                <i class="bi bi-cart-plus me-1"></i>Tambah ke Keranjang
                            </button>
                        </form>
                    </div>
                </div>
            </div>
        <?php endforeach; ?>
    <?php endif; ?>
</div>
<?= $this->endSection() ?>
