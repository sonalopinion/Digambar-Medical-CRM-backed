using ERPWEBAPI.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace ERPWEBAPI.Services
{
    public interface IStorageService
    {
        Task<string> UploadAsync(IFormFile file);
    }
   

public class SupabaseStorageService : IStorageService
    {
        private readonly HttpClient _httpClient;
        private readonly SupabaseSettings _settings;

        public SupabaseStorageService(
            HttpClient httpClient,
            IOptions<SupabaseSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            using var stream = file.OpenReadStream();
            using var content = new StreamContent(stream);

            content.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_settings.Url}/storage/v1/object/{_settings.BucketName}/{fileName}");

            request.Headers.Add("apikey", _settings.ApiKey);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _settings.ApiKey);

            request.Content = content;

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            return $"{_settings.Url}/storage/v1/object/public/{_settings.BucketName}/{fileName}";
        }
    }
}
