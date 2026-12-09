<?= $this->extend('layouts/shop') ?>
<?= $this->section('content') ?>
<h3 class="fw-bold mb-3">Checkout Pesanan</h3>
<div class="row g-4">
    <div class="col-md-7">
        <div class="card shadow-sm border-0 p-4">
            <?php if ($errors = session()->getFlashdata('errors')): ?>
                <div class="alert alert-danger"><ul class="mb-0"><?php foreach ($errors as $e): ?><li><?= esc($e) ?></li><?php endforeach; ?></ul></div>
            <?php endif; ?>
            <form action="<?= base_url('/checkout/process') ?>" method="post">
                <?= csrf_field() ?>
                <div class="mb-3"><label class="form-label">Nama Lengkap</label><input name="nama_pembeli" class="form-control" value="<?= old('nama_pembeli') ?>" required></div>
                <div class="mb-3"><label class="form-label">Email</label><input type="email" name="email_pembeli" class="form-control" value="<?= old('email_pembeli') ?>" required></div>
                <div class="mb-3"><label class="form-label">Nomor Telepon / WhatsApp</label><input name="telepon" class="form-control" value="<?= old('telepon') ?>" required></div>
                <div class="mb-3"><label class="form-label">Alamat Pengiriman</label><textarea name="alamat" rows="3" class="form-control" required><?= old('alamat') ?></textarea></div>
                <button class="btn btn-success btn-lg w-100">Buat Pesanan</button>
            </form>
        </div>
    </div>
    <div class="col-md-5">
        <div class="card shadow-sm border-0 p-4">
            <h5 class="fw-bold mb-3">Ringkasan Pesanan</h5>
            <ul class="list-group list-group-flush mb-3">
                <?php foreach ($cart as $item): ?>
                    <li class="list-group-item d-flex justify-content-between px-0">
                        <span><?= esc($item['nama']) ?> (x<?= $item['qty'] ?>)</span>
                        <strong>Rp <?= number_format($item['harga'] * $item['qty'], 0, ',', '.') ?></strong>
                    </li>
                <?php endforeach; ?>
                <li class="list-group-item d-flex justify-content-between px-0 fs-5 text-success fw-bold">
                    <span>Total Bayar</span>
                    <span>Rp <?= number_format($total, 0, ',', '.') ?></span>
                </li>
            </ul>
        </div>
    </div>
</div>
<?= $this->endSection() ?>
