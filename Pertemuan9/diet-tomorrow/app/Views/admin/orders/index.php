<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow">
    <div class="card-header"><h6 class="m-0 font-weight-bold text-success">Daftar Pesanan</h6></div>
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>Kode Pesanan</th><th>Pembeli</th><th>Telepon</th><th>Total</th><th>Status</th><th>Tanggal</th><th width="90">Detail</th></tr></thead>
            <tbody>
                <?php foreach ($orders as $o): ?>
                <tr>
                    <td><?= esc($o['order_code']) ?></td>
                    <td><?= esc($o['nama_pembeli']) ?></td>
                    <td><?= esc($o['telepon']) ?></td>
                    <td>Rp <?= number_format($o['total_harga'], 0, ',', '.') ?></td>
                    <td><span class="badge badge-info"><?= strtoupper(esc($o['status'])) ?></span></td>
                    <td><?= esc($o['created_at']) ?></td>
                    <td><a href="<?= base_url('/admin/orders/' . $o['id']) ?>" class="btn btn-sm btn-primary">Lihat</a></td>
                </tr>
                <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>
<?= $this->endSection() ?>
