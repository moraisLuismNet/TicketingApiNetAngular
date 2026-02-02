using System.IO;
using System.Threading.Tasks;

namespace TicketingApiNet.Domain.Interfaces
{
    public interface IStorageService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName);
        Task DeleteFileAsync(string filePath);
        Task<Stream> GetFileAsync(string filePath);
    }
}
