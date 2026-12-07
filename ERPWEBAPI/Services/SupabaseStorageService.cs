using ERPWEBAPI.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace ERPWEBAPI.Services
{
    public interface IStorageService
    {
        Task<string> UploadAsync(IFormFile file);
    }
   

// public class SupabaseStorageService : IStorageService
//     {
//         private readonly HttpClient _httpClient;
//         private readonly SupabaseSettings _settings;

//         public SupabaseStorageService(
//             HttpClient httpClient,
//             IOptions<SupabaseSettings> settings)
//         {
//             _httpClient = httpClient;
//             _settings = settings.Value;
//         }

//         public async Task<string> UploadAsync(IFormFile file)
//         {
//             var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

//             using var stream = file.OpenReadStream();
//             using var content = new StreamContent(stream);

//             content.Headers.ContentType =
//                 new MediaTypeHeaderValue(file.ContentType);

//             var request = new HttpRequestMessage(
//                 HttpMethod.Post,
//                 $"{_settings.Url}/storage/v1/object/{_settings.BucketName}/{fileName}");

//             request.Headers.Add("apikey", _settings.ApiKey);
//             request.Headers.Authorization =
//                 new AuthenticationHeaderValue("Bearer", _settings.ApiKey);

//             request.Content = content;

//             var response = await _httpClient.SendAsync(request);

//             if (!response.IsSuccessStatusCode)
//             {
//                 var error = await response.Content.ReadAsStringAsync();
//                 throw new Exception(error);
//             }

//             return $"{_settings.Url}/storage/v1/object/public/{_settings.BucketName}/{fileName}";
//         }
//     }
    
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

        if (string.IsNullOrWhiteSpace(_settings.Url) ||
        string.IsNullOrWhiteSpace(_settings.ApiKey) ||
        string.IsNullOrWhiteSpace(_settings.BucketName))
        {
            throw new InvalidOperationException(
                "Supabase configuration is missing.");
        }
    }

    
public async Task<string> UploadAsync(IFormFile file)
{
    if (file == null || file.Length == 0)
        throw new Exception("File is empty.");

    var fileName =
        $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

    var uploadUrl =
        $"{_settings.Url.TrimEnd('/')}/storage/v1/object/" +
        $"{_settings.BucketName}/{fileName}";

    using var stream = file.OpenReadStream();
    using var content = new StreamContent(stream);

    content.Headers.ContentType =
        new MediaTypeHeaderValue(
            string.IsNullOrWhiteSpace(file.ContentType)
                ? "application/octet-stream"
                : file.ContentType);

    using var request = new HttpRequestMessage(
        HttpMethod.Post, uploadUrl);

    request.Headers.Add("apikey", _settings.ApiKey);
    
    request.Headers.Authorization =
    new AuthenticationHeaderValue(
        "Bearer",
        _settings.AuthorizationToken);
        
    request.Content = content;

    using var response = await _httpClient.SendAsync(request);

    if (!response.IsSuccessStatusCode)
    {
        var error = await response.Content.ReadAsStringAsync();

        Console.WriteLine("SUPABASE STATUS: " + response.StatusCode);
        Console.WriteLine("SUPABASE ERROR: " + error);

        throw new Exception(
            $"Supabase upload failed: {response.StatusCode} - {error}");
    }

    Console.WriteLine("Supabase upload successful: " + fileName);

    return
        $"{_settings.Url.TrimEnd('/')}/storage/v1/object/public/" +
        $"{_settings.BucketName}/{fileName}";
}

}

}
