using System.Net.Http.Json;
using System.Text.Json;
using try4.AI.Models;

namespace try4.AI.Services
{
    public class NlpClient : INlpClient
    {
        private readonly HttpClient _httpClient;

        public NlpClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ChatIntent> ParseAsync(string message)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "/parse",
                    new ChatRequest
                    {
                        Message = message
                    });

                if (!response.IsSuccessStatusCode)
                {
                    return new ChatIntent
                    {
                        Success = false,
                        ErrorMessage = "NLP service returned an error."
                    };
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = await response.Content.ReadFromJsonAsync<NlpParseResponse>(options);

                if (result == null)
                {
                    return new ChatIntent
                    {
                        Success = false,
                        ErrorMessage = "Empty response from NLP service."
                    };
                }

                return new ChatIntent
                {
                    Success = result.Errors.Count == 0,

                    Intent = "RouteSearch",

                    FromCenterId = result.FromCenter?.Id,
                    FromCenterName = result.FromCenter?.Name,

                    ToCenterId = result.ToCenter?.Id,
                    ToCenterName = result.ToCenter?.Name,

                    TravelDate = result.TravelDate,
                    DepartureAfter = result.DepartureAfter,

                    Errors = result.Errors,

                    ErrorMessage = result.Errors.Count > 0
                        ? string.Join(", ", result.Errors)
                        : string.Empty
                };
            }
            catch (HttpRequestException)
            {
                return new ChatIntent
                {
                    Success = false,
                    ErrorMessage = "خدمة فهم الرسائل غير متاحة حالياً."
                };
            }
            catch (TaskCanceledException)
            {
                return new ChatIntent
                {
                    Success = false,
                    ErrorMessage = "انتهت مهلة الاتصال بخدمة فهم الرسائل."
                };
            }
            catch (Exception)
            {
                return new ChatIntent
                {
                    Success = false,
                    ErrorMessage = "حدث خطأ أثناء التواصل مع خدمة فهم الرسائل."
                };
            }
        }
    }
}