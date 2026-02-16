using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using TestCase_Web_API.Core.Interfaces;

namespace TestCase_Web_API.Infrastructure.Services;

public class GigaChatService : IGigaChatService
{
    private const string OAuthUrl = "https://ngw.devices.sberbank.ru:9443/api/v2/oauth";
    private const string Scope = "GIGACHAT_API_PERS";

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    private string? _accessToken;
    private DateTime _tokenExpiration;

    public GigaChatService(
        HttpClient httpClient,
        IConfiguration configuration
        )
    {
        _httpClient = httpClient;
        _configuration = configuration;

        _httpClient.BaseAddress = new Uri("https://gigachat.devices.sberbank.ru/api/v1/");
    }

    public async Task<string> AnalyzeMainItemsAsync(Guid fileId)
    {
        var prompt = BuildMainItemsPrompt();
        return await AnalyzeAsync(fileId, prompt, 200);
    }

    public async Task<string> AnalyzeMaterialsAsync(Guid fileId, List<string> itemNames)
    {
        var prompt = BuildMaterialsPrompt(itemNames);
        return await AnalyzeAsync(fileId, prompt, 200);
    }

    private async Task<string> AnalyzeAsync(Guid fileId, string prompt, int maxTokens)
    {
        await EnsureAuthorizationAsync();

        var requestBody = new
        {
            model = _configuration["GigaChat:Model"],
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = prompt,
                    attachments = new[] { fileId }
                }
            },
            temperature = 0.1,
            max_tokens = maxTokens
        };

        var response = await _httpClient.PostAsync(
            "chat/completions",
            Serialize(requestBody));

        response.EnsureSuccessStatusCode();

        return await ExtractContentAsync(response);
    }

    public async Task<Guid> UploadFileAsync(byte[] imageBytes)
    {
        await EnsureAuthorizationAsync();

        using var multipart = new MultipartFormDataContent();
        var imageContent = new ByteArrayContent(imageBytes);
        imageContent.Headers.ContentType =
            new MediaTypeHeaderValue("image/jpeg");

        multipart.Add(imageContent, "file", "image.jpg");
        multipart.Add(new StringContent("general"), "purpose");

        var response = await _httpClient.PostAsync("files", multipart);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("id").GetGuid();
    }


    private async Task EnsureAuthorizationAsync()
    {
        if (string.IsNullOrEmpty(_accessToken) ||
            _tokenExpiration < DateTime.UtcNow)
        {
            await GetAccessTokenAsync();
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _accessToken);
    }


    private async Task<string> GetAccessTokenAsync()
    {
        var clientSecret = _configuration["GigaChat:ClientSecret"];

        using var request = new HttpRequestMessage(HttpMethod.Post, OAuthUrl);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Basic", clientSecret);
        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Add("RqUID", Guid.NewGuid().ToString());

        request.Content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("scope", Scope)
        });

        using var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        _accessToken = doc.RootElement
            .GetProperty("access_token")
            .GetString()!;

        var expiresAt = doc.RootElement
            .GetProperty("expires_at")
            .GetInt64();

        _tokenExpiration =
            DateTimeOffset.FromUnixTimeMilliseconds(expiresAt)
                .UtcDateTime;

        return _accessToken;
    }

    private static StringContent Serialize(object obj) =>
        new(
            JsonSerializer.Serialize(obj),
            Encoding.UTF8,
            "application/json");

    private static async Task<string> ExtractContentAsync(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString()!;
    }

    private static string BuildMainItemsPrompt() => @"
        Ты - система компьютерного зрения.
        Проанализируй изображение и определи основные предметы на нем.
        Ответ должен быть строго в формате JSON без дополнительного текста.
        Формат ответа:
        { ""items"": [ 
            {""name"": ""предмет1"", ""confidence"": уверенность1},
            {""name"": ""предмет2"", ""confidence"": уверенность2}
        ] } 
        Правила: 
        - Названия предметов на русском языке в именительном падеже 
        - confidence отражает твою уверенность в том что предмет есть на изображении и является основным
        - confidence от 0 до 1, например 0.54
        - Если предмет один, верни массив с одним элементом
        - Если предметов несколько — укажи все значимые предметы";

    private static string BuildMaterialsPrompt(List<string> itemNames)
    {
        var items = string.Join(", ", itemNames);

        return $@"Ты - система компьютерного зрения. 
                  На изображении уже определены предметы: {items}. 
                  Для каждого предмета определи материалы, из которых он сделан. 
                  Ответ должен быть строго в формате JSON без дополнительного текста. 
                  Формат ответа: 
                  {{ ""items"":
                      [ {{ ""name"": ""предмет1"", 
                              ""materials"": [ 
                              {{ ""name"": ""материал1"", ""confidence"": уверенность1 }},
                              {{ ""name"": ""материал2"", ""confidence"": уверенность2 }}
                      ] }} 
                  ] }}

                  Правила: 
                  - Названия предметов должны ТОЧНО совпадать с указанными выше 
                  - Названия материалов на русском языке 
                  - confidence отражает твою уверенность в том что предмет состоит из этого материала
                  - confidence от 0 до 1, например 0.54
                  - Если материал один — верни массив из одного элемента
                  - Если материалов несколько — укажи все значимые материалы";
    }
}
