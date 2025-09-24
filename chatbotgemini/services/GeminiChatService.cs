using System;
using System.Text;
using System.Text.Json;

public class GeminiChatService
{
    private readonly HttpClient _httpClient;

    public GeminiChatService( HttpClient httpClient)
    {
        this._httpClient = httpClient;
    }

    public async Task<string > getchatresponse(string prompt)
    {
        var key = "AIzaSyDtfgssgP4qYGEVWXsvdECegAlFHdsEVEVeLzz4SDRVEpQPdHoB2HWGTHGMNiPzA";
        var apiurl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={key}";

        var body = new
        {
            contents = new[]
        {
            new
            {
                role = "user",
                parts = new[]
                {
                    new { text = prompt }
                }
            }
        }
        };

        var jsonbody = JsonSerializer.Serialize(body);
        var content = new StringContent(jsonbody, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(apiurl, content);
        var responseString = await response.Content.ReadAsStringAsync();

        Console.WriteLine(responseString); // Debug

        var doc = JsonDocument.Parse(responseString);
 
      
        var text = doc.RootElement
                      .GetProperty("candidates")[0]
                      .GetProperty("content")
                      .GetProperty("parts")[0]
                      .GetProperty("text")
                      .GetString();

        return text ?? "No response";

    }
}
