<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow mb-4">
    <div class="card-header"><h6 class="m-0 font-weight-bold text-primary">Ambil Mata Kuliah (KRS)</h6></div>
    <div class="card-body">
        <form action="<?= base_url('/mahasiswa/krs/ambil') ?>" method="post" class="form-row">
            <?= csrf_field() ?>
            <?php if (session()->get('role') === 'admin'): ?>
                <div class="col-md-3 mb-2">
                    <select name="mahasiswa_id" class="form-control" required>
                        <option value="">-- Pilih Mahasiswa --</option>
                        <?php foreach ($mahasiswaList as $m): ?>
                            <option value="<?= $m['id'] ?>"><?= esc($m['nim'] . ' - ' . $m['nama']) ?></option>
                        <?php endforeach; ?>
                    </select>
                </div>
            <?php endif; ?>
            <div class="col-md-5 mb-2">
                <select name="mata_kuliah_id" class="form-control" required>
                    <option value="">-- Pilih Mata Kuliah --</option>
                    <?php foreach ($matakuliah as $mk): ?>
                        <option value="<?= $mk['id'] ?>"><?= esc($mk['kode_mk'] . ' - ' . $mk['nama_mk'] . ' (' . $mk['sks'] . ' SKS)') ?></option>
                    <?php endforeach; ?>
                </select>
            </div>
            <div class="col-md-2 mb-2"><input name="tahun_ajaran" class="form-control" value="2025/2026 Ganjil" required></div>
            <div class="col-md-2 mb-2"><button class="btn btn-primary btn-block">Ambil MK</button></div>
        </form>
    </div>
</div>

<div class="card shadow">
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>Mahasiswa</th><th>Kode MK</th><th>Mata Kuliah</th><th>SKS</th><th>Dosen</th><th>Tahun Ajaran</th><th>Nilai</th><th width="80">Aksi</th></tr></thead>
            <tbody>
                <?php foreach ($krsList as $row): ?>
                <tr>
                    <td><?= esc($row['nim'] . ' - ' . $row['nama_mhs']) ?></td>
                    <td><?= esc($row['kode_mk']) ?></td>
                    <td><?= esc($row['nama_mk']) ?></td>
                    <td><?= esc($row['sks']) ?></td>
                    <td><?= esc($row['nama_dosen'] ?? '-') ?></td>
                    <td><?= esc($row['tahun_ajaran']) ?></td>
                    <td><span class="badge badge-info"><?= esc($row['nilai_huruf'] ?? 'Belum Dinilai') ?></span></td>
                    <td>
                        <form action="<?= base_url('/mahasiswa/krs/hapus/' . $row['id']) ?>" method="post">
                            <?= csrf_field() ?>
                            <button class="btn btn-danger btn-sm">Batal</button>
                        </form>
                    </td>
                </tr>
                <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>
<?= $this->endSection() ?>
