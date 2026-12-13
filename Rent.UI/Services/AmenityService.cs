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
            var httpClient = _httpClientFactory.CreateClient("RentApi");

            try
            {
                using var response = await httpClient.GetAsync(
                    $"api/amenity/ListAmenities/{propId}/{floorId}");

                var json = await response.Content.ReadAsStringAsync();

                var body = JsonSerializer.Deserialize<ApiResponse<List<AmenityResponse>>>(
                    json, _jsonOptions);

                var data =  new ApiResult<List<AmenityResponse>>
                {
                    Success = response.IsSuccessStatusCode && body != null,
                    StatusCode = response.StatusCode,
                    Data = body?.Data ?? new(),
                    Message = body?.Message ?? "Could not load amenities.",
                    Errors = body?.Errors
                };

                return data.Data;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                var data =  new ApiResult<List<AmenityResponse>>
                {
                    Success = false,
                    StatusCode = ex is TaskCanceledException
                        ? HttpStatusCode.GatewayTimeout
                        : HttpStatusCode.ServiceUnavailable,
                    Message = "Unable to load amenities."
                };

                return data.Data;
            }
        }



        public async Task<ApiResult<int>> AddAmenity(int floorId, int amenityId)
        {
            var httpClient = _httpClientFactory.CreateClient("RentApi");

            try
            {
                using var response = await httpClient.PostAsync(
                    $"api/amenity/addamenity/{floorId}/{amenityId}", null);

                var json = await response.Content.ReadAsStringAsync();

                var body = JsonSerializer.Deserialize<ApiResponse<int>>(json, _jsonOptions);

                return new ApiResult<int>
                {
                    Success = response.IsSuccessStatusCode && body != null,
                    StatusCode = response.StatusCode,
                    Data = body?.Data ?? 0,
                    Message = body?.Message ?? "Request failed.",
                    Errors = body?.Errors
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                return new ApiResult<int>
                {
                    Success = false,
                    StatusCode = ex is TaskCanceledException
                        ? HttpStatusCode.GatewayTimeout
                        : HttpStatusCode.ServiceUnavailable,
                    Message = "Unable to process request."
                };
            }
        }


        public async Task<ApiResult<int>> RemoveAmenity(int amenityId, int floorId)
        {
            HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

            try
            {
                using var response = await httpClient.PostAsync($"api/amenity/removeamenity/{amenityId}/{floorId}", null);
                
                var json = await response.Content.ReadAsStringAsync();

                var body = JsonSerializer.Deserialize<ApiResult<int>>(json, _jsonOptions);

                return new ApiResult<int>
                {
                    Success = response.IsSuccessStatusCode && body != null,
                    StatusCode = response.StatusCode,
                    Data = body?.Data ?? 0,
                    Message = body?.Message ?? "Request failed.",
                    Errors = body?.Errors
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                return new ApiResult<int>
                {
                    Success = false,
                    StatusCode = ex is TaskCanceledException
                        ? HttpStatusCode.GatewayTimeout
                        : HttpStatusCode.ServiceUnavailable,
                    Message = "Unable to process request."
                };
            }
        }
    }
}
