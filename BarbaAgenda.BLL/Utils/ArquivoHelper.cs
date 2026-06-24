using Amazon.S3;
using Amazon.S3.Model;
using BarbaAgenda.BLL.Utils.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

public class ArquivoHelper : IArquivoHelper
{
    private readonly IAmazonS3 _s3;
    private readonly string _bucket;
    private readonly string _publicUrl;

    private const long MaxSize = 5 * 1024 * 1024;

    public ArquivoHelper(IConfiguration config)
    {
        var accessKey = config["R2:AccessKey"];
        var secretKey = config["R2:SecretKey"];
        var endpoint = config["R2:Endpoint"];

        _bucket = config["R2:Bucket"];
        _publicUrl = config["R2:PublicUrl"];

        _s3 = new AmazonS3Client(
            accessKey,
            secretKey,
            new AmazonS3Config
            {
                ServiceURL = endpoint,
                ForcePathStyle = true,
                UseHttp = false
            });
    }

    public async Task<string?> SalvarAsync(
        IFormFile file,
        string pasta,
        int empresaId,
        string? arquivoAntigo = null)
    {
        if (file == null || file.Length == 0)
            return null;

        if (file.Length > MaxSize)
            throw new Exception("Imagem excede 5MB.");

        var key = $"uploads/empresa-{empresaId}/{pasta}/{Guid.NewGuid()}.webp";

        using var image = await Image.LoadAsync(file.OpenReadStream());

        if (image.Width > 1200)
        {
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(1200, 0),
                Mode = ResizeMode.Max
            }));
        }

        using var ms = new MemoryStream();

        await image.SaveAsync(ms, new WebpEncoder { Quality = 75 });

        ms.Position = 0;

        var request = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = ms,
            ContentType = "image/webp",
            DisablePayloadSigning = true
        };

        await _s3.PutObjectAsync(request);

        if (!string.IsNullOrEmpty(arquivoAntigo))
        {
            try
            {
                var keyAntiga = arquivoAntigo
                    .Replace(_publicUrl + "/", "");

                await _s3.DeleteObjectAsync(new DeleteObjectRequest
                {
                    BucketName = _bucket,
                    Key = keyAntiga
                });
            }
            catch
            {
            }
        }

        return $"{_publicUrl}/{key}";
    }
}