using System.Net;

namespace hava_topu.API.Services;

public interface IHtmlService
{
    Task<string> GetHtmlAsync(string url);
}

public class HtmlService : IHtmlService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HtmlService> _logger;

    public HtmlService(HttpClient httpClient, ILogger<HtmlService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        // Headers setup
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
    }

    public async Task<string> GetHtmlAsync(string url)
    {
        int r = 0; 
        while (r < 3)
        { 
            try
            {
                var res = await _httpClient.GetAsync(url);
                if (res.StatusCode == HttpStatusCode.OK) return await res.Content.ReadAsStringAsync();
                
                if (res.StatusCode == HttpStatusCode.TooManyRequests)
                { 
                    _logger.LogWarning("!!! [429] 60sn Mola..."); 
                    await Task.Delay(60000); 
                    r++; 
                    continue; 
                }
                
                return $"ERROR: {res.StatusCode}";
            }
            catch (Exception e)
            { 
                return $"ERROR: {e.Message}"; 
            } 
        } 
        return "ERROR: Timeout";
    }
}
