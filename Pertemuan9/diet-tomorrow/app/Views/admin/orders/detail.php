<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow mb-4">
    <div class="card-header d-flex justify-content-between align-items-center">
        <h6 class="m-0 font-weight-bold text-success">Detail Pesanan: <?= esc($order['order_code']) ?></h6>
        <form action="<?= base_url('/admin/orders/status/' . $order['id']) ?>" method="post" class="form-inline">
            <?= csrf_field() ?>
            <select name="status" class="form-control form-control-sm mr-2">
                <?php foreach (['pending', 'diproses', 'dikirim', 'selesai', 'dibatalkan'] as $st): ?>
                    <option value="<?= $st ?>" <?= $order['status'] === $st ? 'selected' : '' ?>><?= strtoupper($st) ?></option>
                <?php endforeach; ?>
            </select>
            <button class="btn btn-sm btn-success">Update Status</button>
        </form>
    </div>
    <div class="card-body">
        <p class="mb-1"><strong>Pembeli:</strong> <?= esc($order['nama_pembeli']) ?> (<?= esc($order['email_pembeli']) ?>)</p>
        <p class="mb-1"><strong>Telepon:</strong> <?= esc($order['telepon']) ?></p>
        <p class="mb-3"><strong>Alamat:</strong> <?= esc($order['alamat']) ?></p>

        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>Produk</th><th>Harga</th><th>Qty</th><th>Subtotal</th></tr></thead>
            <tbody>
                <?php foreach ($items as $it): ?>
                <tr>
                    <td><?= esc($it['nama_produk']) ?></td>
                    <td>Rp <?= number_format($it['harga'], 0, ',', '.') ?></td>
                    <td><?= esc($it['qty']) ?></td>
                    <td>Rp <?= number_format($it['subtotal'], 0, ',', '.') ?></td>
                </tr>
                <?php endforeach; ?>
            </tbody>
            <tfoot>
                <tr><th colspan="3" class="text-right">Total</th><th>Rp <?= number_format($order['total_harga'], 0, ',', '.') ?></th></tr>
            </tfoot>
        </table>
        <a href="<?= base_url('/admin/orders') ?>" class="btn btn-secondary btn-sm">Kembali</a>
    </div>
</div>
<?= $this->endSection() ?>
