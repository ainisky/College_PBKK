namespace ShopEase.Services;

public class FileUploadService(IWebHostEnvironment env)
{
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };

    private const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    public async Task<(bool Ok, string? RelativePath, string? Error)> SaveImageAsync(
        IFormFile? file,
        string subFolder)
    {
        if (file is null || file.Length == 0)
            return (false, null, "File gambar wajib dipilih.");

        if (file.Length > MaxBytes)
            return (false, null, "Ukuran file maksimal 5 MB.");

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            return (false, null, "Format file harus JPG, PNG, atau WEBP.");

        var targetDir = Path.Combine(env.WebRootPath, "uploads", subFolder);
        Directory.CreateDirectory(targetDir);

        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return (true, $"/uploads/{subFolder}/{fileName}", null);
    }

    public void DeleteIfUploaded(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/"))
            return;

        var fullPath = Path.Combine(env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
        {
            try { File.Delete(fullPath); } catch { /* ignore */ }
        }
    }
}
