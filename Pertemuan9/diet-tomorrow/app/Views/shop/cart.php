<?= $this->extend('layouts/shop') ?>
<?= $this->section('content') ?>
<h3 class="fw-bold mb-3">Keranjang Belanja</h3>
<?php if (empty($cart)): ?>
    <div class="alert alert-info">Keranjang Anda masih kosong. <a href="<?= base_url('/') ?>">Mulai belanja sekarang</a>.</div>
<?php else: ?>
    <form action="<?= base_url('/cart/update') ?>" method="post">
        <?= csrf_field() ?>
        <div class="card shadow-sm border-0">
            <div class="table-responsive">
                <table class="table align-middle mb-0">
                    <thead class="table-light"><tr><th>Produk</th><th>Harga</th><th width="120">Jumlah</th><th>Subtotal</th><th width="80"></th></tr></thead>
                    <tbody>
                        <?php foreach ($cart as $item): ?>
                        <tr>
                            <td class="fw-semibold"><?= esc($item['nama']) ?></td>
                            <td>Rp <?= number_format($item['harga'], 0, ',', '.') ?></td>
                            <td><input type="number" name="qty[<?= $item['id'] ?>]" value="<?= $item['qty'] ?>" min="1" class="form-control form-control-sm"></td>
                            <td>Rp <?= number_format($item['harga'] * $item['qty'], 0, ',', '.') ?></td>
                            <td><a href="<?= base_url('/cart/remove/' . $item['id']) ?>" class="btn btn-outline-danger btn-sm">Hapus</a></td>
                        </tr>
                        <?php endforeach; ?>
                    </tbody>
                    <tfoot>
                        <tr class="table-light">
                            <th colspan="3" class="text-end">Total</th>
                            <th colspan="2" class="text-success fs-5">Rp <?= number_format($total, 0, ',', '.') ?></th>
                        </tr>
                    </tfoot>
                </table>
            </div>
        </div>
        <div class="d-flex justify-content-between mt-3">
            <button type="submit" class="btn btn-outline-secondary">Perbarui Keranjang</button>
            <a href="<?= base_url('/checkout') ?>" class="btn btn-success btn-lg">Lanjut ke Checkout</a>
        </div>
    </form>
<?php endif; ?>
<?= $this->endSection() ?>
