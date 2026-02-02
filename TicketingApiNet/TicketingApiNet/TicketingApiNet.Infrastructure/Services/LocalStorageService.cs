using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Infrastructure.Services
{
    public class LocalStorageService : IStorageService
    {
        private readonly string _storagePath = "Uploads";
        private readonly ILogger<LocalStorageService> _logger;

        public LocalStorageService(ILogger<LocalStorageService> logger)
        {
            _logger = logger;
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(_storagePath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(stream);
            }
            
            return filePath;
        }

        public Task DeleteFileAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            return Task.CompletedTask;
        }

        public async Task<Stream> GetFileAsync(string filePath)
        {
             if (File.Exists(filePath))
            {
                return new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            throw new FileNotFoundException("File not found", filePath);
        }
    }
}
