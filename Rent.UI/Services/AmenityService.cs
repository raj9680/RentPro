using Rent.Contracts.DTOs.Owner;
using Rent.UI.Services.Api;
using System.Net;
using System.Text.Json;

namespace Rent.UI.Services
{
    public class AmenityService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private static readonly JsonSerializerOptions _jsonOptions = CreateJsonOptions();

        private static JsonSerializerOptions CreateJsonOptions()
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;
            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.PropertyNameCaseInsensitive = true;
            return options;
        }

        public AmenityService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<AmenityResponse>> ListAllAmenities(int propId, int floorId)
        {
            ApiResult<List<AmenityResponse>> result = new ApiResult<List<AmenityResponse>>();
            HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

            try
            {
                using (HttpResponseMessage response = await httpClient.GetAsync($"api/amenity/ListAmenities/{propId}/{floorId}"))
                {
                    string responseJson = await response.Content.ReadAsStringAsync();

                    try
                    {
                        if (!string.IsNullOrEmpty(responseJson))
                        {
                            using var doc = JsonDocument.Parse(responseJson);
                            List<AmenityResponse>? amenities = doc.RootElement.GetProperty("data").Deserialize<List<AmenityResponse>>(_jsonOptions) ?? new();

                            if (amenities != null)
                            {
                                try
                                {
                                    result.Success = true;
                                    result.Data = amenities;
                                }
                                catch (JsonException)
                                {
                                    result.Success = false;
                                }
                            }
                        }
                    }
                    catch (JsonException)
                    {
                        result.Success = false;
                        result.Message = "Unexpected response from the server.";
                    }
                }
            }
            catch (HttpRequestException)
            {
                result.StatusCode = HttpStatusCode.ServiceUnavailable;
                result.Success = false;
                result.Message = "Service is not available. Try again later.";
            }
            catch (TaskCanceledException)
            {
                result.StatusCode = HttpStatusCode.GatewayTimeout;
                result.Success = false;
                result.Message = "Service took too long to respond. Try again later.";
            }

            if (!result.Success && result.Message == null)
            {
                result.Message = "Could not load the property. Please try again.";
            }

            return result.Data;
        }
    }
}
