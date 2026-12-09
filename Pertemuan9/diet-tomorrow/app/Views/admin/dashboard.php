<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="row">
    <div class="col-md-4 mb-4"><div class="card border-left-success shadow py-2"><div class="card-body"><div class="text-xs font-weight-bold text-success text-uppercase">Total Produk</div><div class="h5 font-weight-bold"><?= esc($totalProduk) ?></div></div></div></div>
    <div class="col-md-4 mb-4"><div class="card border-left-primary shadow py-2"><div class="card-body"><div class="text-xs font-weight-bold text-primary text-uppercase">Total Pesanan</div><div class="h5 font-weight-bold"><?= esc($totalPesanan) ?></div></div></div></div>
    <div class="col-md-4 mb-4"><div class="card border-left-info shadow py-2"><div class="card-body"><div class="text-xs font-weight-bold text-info text-uppercase">Total Pendapatan</div><div class="h5 font-weight-bold">Rp <?= number_format($totalOmzet, 0, ',', '.') ?></div></div></div></div>
</div>

<div class="card shadow">
    <div class="card-header d-flex justify-content-between align-items-center">
        <h6 class="m-0 font-weight-bold text-success">Pesanan Terbaru</h6>
        <a href="<?= base_url('/admin/orders') ?>" class="btn btn-sm btn-success">Lihat Semua</a>
    </div>
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>Kode</th><th>Pembeli</th><th>Total</th><th>Status</th></tr></thead>
            <tbody>
                <?php foreach ($recentOrders as $o): ?>
                <tr>
                    <td><a href="<?= base_url('/admin/orders/' . $o['id']) ?>"><?= esc($o['order_code']) ?></a></td>
                    <td><?= esc($o['nama_pembeli']) ?></td>
                    <td>Rp <?= number_format($o['total_harga'], 0, ',', '.') ?></td>
                    <td><span class="badge badge-info"><?= strtoupper(esc($o['status'])) ?></span></td>
                </tr>
                <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>
<?= $this->endSection() ?>
