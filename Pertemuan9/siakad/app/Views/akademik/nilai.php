<?= $this->extend('layouts/admin') ?>
<?= $this->section('content') ?>
<div class="card shadow">
    <div class="card-header"><h6 class="m-0 font-weight-bold text-primary">Input Nilai Mahasiswa</h6></div>
    <div class="card-body table-responsive">
        <table class="table table-bordered table-sm">
            <thead class="thead-light"><tr><th>NIM</th><th>Mahasiswa</th><th>Mata Kuliah</th><th>Tahun Ajaran</th><th>Nilai Saat Ini</th><th width="200">Ubah Nilai</th></tr></thead>
            <tbody>
                <?php foreach ($krsList as $row): ?>
                <tr>
                    <td><?= esc($row['nim']) ?></td>
                    <td><?= esc($row['nama_mhs']) ?></td>
                    <td><?= esc($row['kode_mk'] . ' - ' . $row['nama_mk']) ?></td>
                    <td><?= esc($row['tahun_ajaran']) ?></td>
                    <td><strong><?= esc($row['nilai_huruf'] ?? '-') ?></strong></td>
                    <td>
                        <form action="<?= base_url('/dosen/nilai/update/' . $row['id']) ?>" method="post" class="form-inline">
                            <?= csrf_field() ?>
                            <select name="nilai_huruf" class="form-control form-control-sm mr-1">
                                <?php foreach (['A', 'AB', 'B', 'BC', 'C', 'D', 'E'] as $g): ?>
                                    <option value="<?= $g ?>" <?= ($row['nilai_huruf'] === $g) ? 'selected' : '' ?>><?= $g ?></option>
                                <?php endforeach; ?>
                            </select>
                            <button class="btn btn-sm btn-success">Simpan</button>
                        </form>
                    </td>
                </tr>
                <?php endforeach; ?>
            </tbody>
        </table>
    </div>
</div>
<?= $this->endSection() ?>
