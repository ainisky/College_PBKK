<!DOCTYPE html>
<html lang="id">
<head>
    <meta charset="UTF-8">
    <title>Login Admin - DIET TOMORROW</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/startbootstrap-sb-admin-2/4.1.4/css/sb-admin-2.min.css" rel="stylesheet">
</head>
<body class="bg-gradient-success">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-5">
                <div class="card shadow-lg border-0 my-5">
                    <div class="card-body p-4">
                        <h4 class="text-center font-weight-bold text-gray-900 mb-3">Admin DIET TOMORROW</h4>
                        <?php if (session()->getFlashdata('error')): ?>
                            <div class="alert alert-danger"><?= esc(session()->getFlashdata('error')) ?></div>
                        <?php endif; ?>
                        <form action="<?= base_url('/admin/login') ?>" method="post">
                            <?= csrf_field() ?>
                            <div class="form-group"><label>Username</label><input name="username" class="form-control" required></div>
                            <div class="form-group"><label>Password</label><input type="password" name="password" class="form-control" required></div>
                            <button class="btn btn-success btn-block">Masuk</button>
                        </form>
                        <hr>
                        <div class="text-center small"><a href="<?= base_url('/') ?>">Kembali ke Toko</a></div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</body>
</html>
