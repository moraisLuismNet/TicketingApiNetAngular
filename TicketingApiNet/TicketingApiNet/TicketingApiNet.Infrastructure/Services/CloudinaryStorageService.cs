using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Configuration;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Infrastructure.Services;

public class CloudinaryStorageService : IStorageService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryStorageService(IConfiguration configuration)
    {
        var cloudName = configuration["CloudinarySettings:CloudName"];
        var apiKey = configuration["CloudinarySettings:ApiKey"];
        var apiSecret = configuration["CloudinarySettings:ApiSecret"];

        var account = new Account(cloudName, apiKey, apiSecret);
        _cloudinary = new Cloudinary(account);
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
    {
        var uploadParams = new RawUploadParams
        {
            File = new FileDescription(fileName, fileStream),
            PublicId = $"tickets/{Guid.NewGuid()}_{fileName}"
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams);

        if (uploadResult.Error != null)
        {
            throw new Exception(uploadResult.Error.Message);
        }

        return uploadResult.SecureUrl.ToString();
    }

    public async Task DeleteFileAsync(string filePath)
    {
        var publicId = GetPublicIdFromUrl(filePath);
        if (string.IsNullOrEmpty(publicId)) return;

        var deletionParams = new DeletionParams(publicId);
        await _cloudinary.DestroyAsync(deletionParams);
    }

    public async Task<Stream> GetFileAsync(string filePath)
    {
        using var httpClient = new HttpClient();
        var response = await httpClient.GetAsync(filePath);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStreamAsync();
    }

    private string GetPublicIdFromUrl(string url)
    {
        // Simple logic to extract public ID from Cloudinary URL
        // Example: https://res.cloudinary.com/cloudname/raw/upload/v1/tickets/filename
        var uri = new Uri(url);
        var path = uri.AbsolutePath;
        var parts = path.Split('/');
        var ticketsIndex = Array.FindIndex(parts, p => p == "tickets");
        if (ticketsIndex != -1)
        {
            return string.Join("/", parts.Skip(ticketsIndex));
        }
        return string.Empty;
    }
}
