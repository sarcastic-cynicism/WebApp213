using.System.net;
using System.Net.Http;
using System.Text.Json;

public class Calendar
{
    private readonly HttpClient _httpClient;

    public Calendar(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GenerateICalFileAsync(object requestData)
    {
        var jsonContent = new StringContent(JsonSerializer.Serialize(requestData), System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("", jsonContent);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}