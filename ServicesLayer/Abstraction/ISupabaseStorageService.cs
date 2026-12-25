
using Microsoft.AspNetCore.Http;

namespace ServicesLayer.Abstraction
{
     public interface ISupabaseStorageService
    {
        Task<string> UploadImageAsync(IFormFile file);
        Task DeleteImageAsync(string imageUrl);
    }
}
