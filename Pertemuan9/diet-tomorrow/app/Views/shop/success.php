<?= $this->extend('layouts/shop') ?>
<?= $this->section('content') ?>
<div class="card shadow-sm border-0 p-5 text-center">
    <i class="bi bi-check-circle-fill text-success display-3 mb-3"></i>
    <h2 class="fw-bold text-success">Pesanan Berhasil Dibuat!</h2>
    <p class="text-muted">Terima kasih, <strong><?= esc($order['nama_pembeli']) ?></strong>. Kode pesanan Anda adalah:</p>
    <h4 class="fw-bold text-dark mb-3"><?= esc($order['order_code']) ?></h4>
    <p>Total Pembayaran: <strong>Rp <?= number_format($order['total_harga'], 0, ',', '.') ?></strong></p>
    <div><a href="<?= base_url('/') ?>" class="btn btn-success mt-2">Kembali ke Katalog</a></div>
</div>
<?= $this->endSection() ?>
