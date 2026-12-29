namespace EthiDog.Api.Services;

public class ImageService
{
    private readonly IWebHostEnvironment _environment;

    public ImageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> UploadAsync(
        IFormFile file,
        string breedSlug)
    {
        if (file.Length == 0)
        {
            throw new ArgumentException(
                "Le fichier est vide.");
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            throw new ArgumentException(
                "Le fichier est trop volumineux.");
        }

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        if (extension != ".png" &&
            extension != ".jpg" &&
            extension != ".webp" &&
            extension != ".jpeg")
        {
            throw new ArgumentException(
                "L'extension de l'image n'est pas autorisée.");
        }

        var header = new byte[12];

        await using (var img = file.OpenReadStream())
        {
            var bytesRead = await img.ReadAtLeastAsync(
                header,
                header.Length,
                throwOnEndOfStream: false);

            if (bytesRead < header.Length)
            {
                throw new ArgumentException(
                    "Le fichier est incomplet ou illisible.");
            }
        }

        // Vérification PNG
        bool isPng =
            extension == ".png" &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A;

        // Vérification JPG et JPEG
        bool isJpg =
            (extension == ".jpg" || extension == ".jpeg") &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;

        // Vérification WebP
        bool isWebp =
            extension == ".webp" &&
            header[0] == 0x52 &&
            header[1] == 0x49 &&
            header[2] == 0x46 &&
            header[3] == 0x46 &&
            header[8] == 0x57 &&
            header[9] == 0x45 &&
            header[10] == 0x42 &&
            header[11] == 0x50;

        // Refuser le fichier si sa signature ne correspond pas
        if (!isPng && !isJpg && !isWebp)
        {
            throw new ArgumentException(
                "La signature du fichier n'est pas correcte.");
        }

        var folder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "races",
            breedSlug);
        
        Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid() + extension;

        var completePath = Path.Combine(folder, fileName);
        
        await using var stream = new FileStream(
            completePath,
            FileMode.CreateNew);

        await file.CopyToAsync(stream);

        var imageUrl = $"/uploads/races/{breedSlug}/{fileName}";

        return imageUrl;
    }

    public bool DeleteImage(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            return false;
        }

        var filePath = Path.GetFullPath(
            Path.Combine(
                _environment.WebRootPath,
                imagePath.TrimStart('/')));

        var allowedFolder = Path.GetFullPath(
            Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "races")) + Path.DirectorySeparatorChar;

        // Vérifier le dossier de stockage
        if (!filePath.StartsWith(allowedFolder, StringComparison.Ordinal))
        {
            return false;
        }

        var fileName = Path.GetFileName(filePath);
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        // Vérifier que le nom correspond à un GUID
        bool isValid = Guid.TryParse(fileNameWithoutExt, out _);

        if (!isValid)
        {
            return false;
        }

        // Vérifier l'extension
        if (extension != ".png" &&
            extension != ".webp" &&
            extension != ".jpg" &&
            extension != ".jpeg")
        {
            return false;
        }

        // Vérifier l'existence du fichier
        if (!File.Exists(filePath))
        {
            return false;
        }

        // Supprimer physiquement le fichier
        File.Delete(filePath);

        return true;
    }
}