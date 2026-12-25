using ServicesLayer.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
namespace ServicesLayer.Service
{
    internal class SupabaseStorageService : ISupabaseStorageService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public SupabaseStorageService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return;

            var supabaseUrl = _configuration["Supabase:Url"];
            var bucketName = _configuration["Supabase:BucketName"];
            var secretKey = _configuration["Supabase:SecretKey"];

            var fileName = Path.GetFileName(
                new Uri(imageUrl).AbsolutePath
            );

            var url = $"{supabaseUrl}/storage/v1/object/{bucketName}/{fileName}";

            using var request = new HttpRequestMessage(HttpMethod.Delete, url);

            request.Headers.Add("apikey", secretKey);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", secretKey);

            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();
        }
        public async Task<string> UploadImageAsync(IFormFile file)
        {
            var supabaseUrl = _configuration["Supabase:Url"];
            var bucketName = _configuration["Supabase:BucketName"];

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            var url = $"{supabaseUrl}/storage/v1/object/{bucketName}/{fileName}";

            using var content = new StreamContent(file.OpenReadStream()) ;

            content.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            var secretKey = _configuration["Supabase:SecretKey"];

            using var request = new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Add("apikey", secretKey);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", secretKey);

            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            return $"{supabaseUrl}/storage/v1/object/public/{bucketName}/{fileName}";
        }
    }
}
