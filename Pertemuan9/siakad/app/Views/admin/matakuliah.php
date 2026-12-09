<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow mb-4">
    <div class="card-header"><h6 class="m-0 font-weight-bold text-primary">Tambah Mata Kuliah</h6></div>
    <div class="card-body">
        <form action="<?= base_url('/admin/matakuliah/store') ?>" method="post" class="form-row">
            <?= csrf_field() ?>
            <div class="col-md-2 mb-2"><input name="kode_mk" class="form-control" placeholder="Kode MK" required></div>
            <div class="col-md-3 mb-2"><input name="nama_mk" class="form-control" placeholder="Nama Mata Kuliah" required></div>
            <div class="col-md-1 mb-2"><input name="sks" type="number" min="1" max="6" class="form-control" placeholder="SKS" required></div>
            <div class="col-md-2 mb-2"><input name="semester" type="number" min="1" max="8" class="form-control" placeholder="Semester" required></div>
            <div class="col-md-3 mb-2">
                <select name="dosen_id" class="form-control">
                    <option value="">-- Pilih Dosen --</option>
                    <?php foreach ($dosenList as $d): ?>
                        <option value="<?= $d['id'] ?>"><?= esc($d['nama']) ?></option>
                    <?php endforeach; ?>
                </select>
            </div>
            <div class="col-md-1 mb-2"><button class="btn btn-primary btn-block">Tambah</button></div>
        </form>
    </div>
</div>

<div class="card shadow">
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>Kode</th><th>Mata Kuliah</th><th>SKS</th><th>Semester</th><th>Dosen Pengampu</th><th width="90">Aksi</th></tr></thead>
            <tbody>
                <?php foreach ($matakuliah as $mk): ?>
                <tr>
                    <td><?= esc($mk['kode_mk']) ?></td>
                    <td><?= esc($mk['nama_mk']) ?></td>
                    <td><?= esc($mk['sks']) ?></td>
                    <td><?= esc($mk['semester']) ?></td>
                    <td><?= esc($mk['nama_dosen'] ?? '-') ?></td>
                    <td>
                        <form action="<?= base_url('/admin/matakuliah/delete/' . $mk['id']) ?>" method="post" onsubmit="return confirm('Hapus mata kuliah?')">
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
