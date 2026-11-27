using System.Text.Json;

namespace CriptoBackend.Services
{
    public class CriptoYaService
    {
        private readonly HttpClient _httpClient;

        public CriptoYaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetPrice(string cryptoCode)
        {
            try
            {
                string shortCode = NormalizeCryptoCode(cryptoCode);
                string url = $"https://criptoya.com/api/satoshitango/{shortCode}/ars";

                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return 0;

                var json = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("bid", out JsonElement bidElement))
                    {
                        return bidElement.GetDecimal();
                    }
                }

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        public static string NormalizeCryptoCode(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";

            return code.ToLower() switch
            {
                "bitcoin" => "btc",
                "ethereum" => "eth",
                _ => code.ToLower()
            };
        }
    }
}
