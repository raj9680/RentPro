using Rent.Contracts.DTOs.Owner;
using Rent.UI.Services.Api;
using System.Net;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;

namespace Rent.UI.Services
{
    public class OwnerService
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

        public OwnerService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<PropertySummaryResponse> ListPropertiesAsync(int page)
        {
            HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");
            ApiResult<PropertySummaryResponse> result = new ApiResult<PropertySummaryResponse>();

            using (HttpResponseMessage response = await httpClient.GetAsync($"/api/owner/property?page={page}"))
            {
                response.StatusCode = response.StatusCode;

                string responseJson = await response.Content.ReadAsStringAsync();

                try
                {
                    if (!string.IsNullOrWhiteSpace(responseJson))
                    {
                        ApiResponse<PropertySummaryResponse>? body = JsonSerializer.Deserialize<ApiResponse<PropertySummaryResponse>>(responseJson, _jsonOptions);

                        if (body != null)
                        {
                            try
                            {
                                result.Data = body.Data;
                                result.Message = body.Message;
                                result.Errors = body.Errors;

                            }
                            catch (JsonException)
                            {
                                result.Success = false;
                            }
                        }
                    }
                }
                catch (HttpRequestException)
                {
                    result.StatusCode = HttpStatusCode.ServiceUnavailable;
                    result.Success = false;
                    result.Message = "The service is not available. Try again later";
                    return result.Data;
                }

                catch (TaskCanceledException)
                {
                    result.StatusCode = HttpStatusCode.GatewayTimeout;
                    result.Success = false;
                    result.Message = "The service took too long to respond. Please try again.";
                    return result.Data;
                }

                // A success must contain null data; a failure must have a message
                if (result.Success && result.Data == null)
                {
                    result.Success = false;
                }
                if (!result.Success && result.Message == null)
                {
                    result.Message = "Login failed. Please try again.";
                }

                return result.Data;
            }
        }

        public async Task<ApiResult<PropertyHierarchyResponse>> GetPropertyHierarchyAsync(int id)
        {
            ApiResult<PropertyHierarchyResponse> result = new ApiResult<PropertyHierarchyResponse>();
            HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

            try
            {
                // The call that can throw is now INSIDE the try
                using (HttpResponseMessage response = await httpClient.GetAsync("api/owner/GetPropertyHierarchy/" + id))
                {
                    result.StatusCode = response.StatusCode;
                    result.Success = response.IsSuccessStatusCode;

                    string responseJson = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrWhiteSpace(responseJson))
                    {
                        try
                        {
                            // Deserialize is the line that can throw JsonException
                            ApiResponse<PropertyHierarchyResponse>?body = JsonSerializer.Deserialize<ApiResponse<PropertyHierarchyResponse>>(responseJson, _jsonOptions);

                            if (body != null)
                            {
                                result.Data = body.Data;
                                result.Message = body.Message;
                                result.Errors = body.Errors;
                            }
                        }
                        catch (JsonException)
                        {
                            result.Success = false;
                            result.Message = "Unexpected response from the server.";
                        }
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

            return result;
        }

        public async Task<ApiResult<PropertyAddResponse>> AddProperty(PropertyAddRequest property)
        {
            try
            {
                // Create a client
                HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

                // format the modal to required format
                string requestJson = JsonSerializer.Serialize(property, _jsonOptions);

                // convert it to json
                using StringContent content = new(requestJson, Encoding.UTF8, "application/json");

                // hit API and get response
                using HttpResponseMessage response = await httpClient.PostAsync($"api/owner/addproperty/", content);

                string responseJson = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(responseJson))
                {
                    return new ApiResult<PropertyAddResponse>
                    {
                        Success = false,
                        Message = "API returned an empty response."
                    };
                }

                ApiResponse<PropertyAddResponse>? body =
                    JsonSerializer.Deserialize<ApiResponse<PropertyAddResponse>>(responseJson, _jsonOptions);

                if(body == null)
                {
                    return new ApiResult<PropertyAddResponse>
                    {
                        Success = false,
                        Message = "Unable to process API response"
                    };
                }

                // return final
                return new ApiResult<PropertyAddResponse>
                {
                    Success = body.Success,
                    Data = body.Data,
                    Message = body.Message,
                    Errors = body.Errors
                };

            } catch (HttpRequestException)
            {
                return new ApiResult<PropertyAddResponse>
                {
                    Success = false,
                    Message = "Unable to communicate with API"
                };
            } catch(JsonException)
            {
                return new ApiResult<PropertyAddResponse>
                {
                    Success = false,
                    Message = "API retuend invalid JSON"
                };
            } catch(Exception)
            {
                return new ApiResult<PropertyAddResponse>
                {
                    Success = false,
                    Message = "An unexpected error occured"
                };
            }
        } 

        public async Task<ApiResult<FloorAddResponse>> AddFloorResponseAsync(int propId, FloorAddRequest model)
        {
            ApiResult<FloorAddResponse> result = new ApiResult<FloorAddResponse>();
            HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

            string requestJson = JsonSerializer.Serialize(model, _jsonOptions);

            try
            {
                // 3. Prepare Body Data & SEND
                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))

                using (HttpResponseMessage response = await httpClient.PostAsync($"api/owner/addfloor/{propId}", content))
                {
                    // Read the body
                    string responseJson = await response.Content.ReadAsStringAsync();

                    // Json to DTO
                    if (!string.IsNullOrWhiteSpace(responseJson))
                    {
                        try
                        {
                            ApiResponse<FloorAddResponse>? body = JsonSerializer.Deserialize<ApiResponse<FloorAddResponse>>(responseJson, _jsonOptions);

                            if(body != null)
                            {
                                result.Data = body.Data;
                                result.Message = body.Message;
                                result.Errors = body.Errors;
                            }
                        }
                        catch (JsonException)  // not the valid json response
                        {
                            result.Success = false;
                        }
                    }
                }
            } catch(HttpRequestException)
            {
                result.StatusCode = HttpStatusCode.ServiceUnavailable;
                result.Success = false;
                result.Message = "The service is not available currently";
                return result;
            }
            catch (TaskCanceledException)
            {
                result.StatusCode = HttpStatusCode.GatewayTimeout;
                result.Success = false;
                result.Message = "The service took too long to respond. Please try again.";
                return result;
            }

            // A success must contain null data; a failure must have a message
            if (result.Success && result.Data == null)
            {
                result.Success = false;
            }
            if (!result.Success && result.Message == null)
            {
                result.Message = "Login failed. Please try again.";
            }

            return result;
        }

        public async Task<ApiResult<FlatAddResponse>> AddFlatAsync(int floorId, FlatAddRequest model)
        {
            ApiResult<FlatAddResponse> result = new ApiResult<FlatAddResponse>();
            HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

            string requestJson = JsonSerializer.Serialize(model, _jsonOptions);

            try
            {
                using (StringContent content = new StringContent(requestJson, Encoding.UTF8, "application/json"))
                using(HttpResponseMessage response = await httpClient.PostAsync($"api/owner/addflat/{floorId}", content))
                {
                    string responseJson = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrWhiteSpace(responseJson))
                    {
                        try
                        {
                            ApiResponse<FlatAddResponse>? body = JsonSerializer.Deserialize<ApiResponse<FlatAddResponse>>(responseJson, _jsonOptions);

                            if (body != null)
                            {
                                result.Data = body.Data;
                                result.Message = body.Message;
                                result.Errors = body.Errors;
                            }
                        } catch (JsonException)
                        {
                            result.Success = false;
                        }
                    }
                }
            } catch (HttpRequestException)
            {
                result.StatusCode = HttpStatusCode.ServiceUnavailable;
                result.Success = false;
                result.Message = "Service unavailable try later.";
                return result;
            }
            catch (TaskCanceledException)
            {
                result.StatusCode = HttpStatusCode.GatewayTimeout;
                result.Success = false;
                result.Message = "Service took too long to respond, try later";
                return result;
            }

            if(result.Success && result.Data == null)
            {
                result.Success = false;
            }

            if(!result.Success && result.Message == null)
            {
                result.Message = "Login failed, try later";
            }

            return result;
        }

        public async Task<ApiResult<RoomAddResponse>> AddRoomAsync(int flatId, RoomAddRequest model)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

                string requestJson = JsonSerializer.Serialize(model, _jsonOptions);

                using StringContent content = new(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage response = await httpClient.PostAsync($"api/owner/addroom/{flatId}", content);

                string responseJson = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(responseJson))
                {
                    return new ApiResult<RoomAddResponse>
                    {
                        Success = false,
                        Message = "API returned an empty response."
                    };
                }

                ApiResponse<RoomAddResponse>? body = JsonSerializer.Deserialize<ApiResponse<RoomAddResponse>>(responseJson, _jsonOptions);

                if (body == null)
                {
                    return new ApiResult<RoomAddResponse>
                    {
                        Success = false,
                        Message = "Unable to process API response."
                    };
                }

                // return
                return new ApiResult<RoomAddResponse>
                {
                    Success = response.IsSuccessStatusCode && body.Success,
                    Data = body.Data,
                    Message = body.Message,
                    Errors = body.Errors
                };

            }
            catch (HttpRequestException)
            {
                return new ApiResult<RoomAddResponse>
                {
                    Success = false,
                    Message = "Unable to communicate with the API."
                };
            }
            catch (JsonException)
            {
                return new ApiResult<RoomAddResponse>
                {
                    Success = false,
                    Message = "Invalid JSON response received from API."
                };
            }
            catch (Exception)
            {
                return new ApiResult<RoomAddResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred."
                };
            }
        }

        public async Task<ApiResult<BedAddResponse>> AddBedAsync(int roomId, BedAddRequest model)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

                string requestJson = JsonSerializer.Serialize(model, _jsonOptions);

                using StringContent content = new(requestJson, Encoding.UTF8, "application/json");

                using HttpResponseMessage response = await httpClient.PostAsync($"api/owner/addbed/{roomId}", content);

                string responseJson = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(responseJson))
                {
                    return new ApiResult<BedAddResponse>
                    {
                        Success = false,
                        Message = "API returned an empty response."
                    };
                }

                ApiResponse<BedAddResponse>? body = JsonSerializer.Deserialize<ApiResponse<BedAddResponse>>(responseJson, _jsonOptions);

                if (body == null)
                {
                    return new ApiResult<BedAddResponse>
                    {
                        Success = false,
                        Message = "Unable to process API response."
                    };
                }

                // return
                return new ApiResult<BedAddResponse>
                {
                    Success = body.Success,
                    Data = body.Data,
                    Message = body.Message,
                    Errors = body.Errors
                };

            }
            catch (HttpRequestException)
            {
                return new ApiResult<BedAddResponse>
                {
                    Success = false,
                    Message = "Unable to communicate with the API."
                };
            }
            catch (JsonException)
            {
                return new ApiResult<BedAddResponse>
                {
                    Success = false,
                    Message = "Invalid JSON response received from API."
                };
            }
            catch (Exception)
            {
                return new ApiResult<BedAddResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred."
                };
            }
        }

        public async Task<ApiResult<List<TenantsResponse>>> AllTenants()
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

                using HttpResponseMessage response = await httpClient.GetAsync($"api/owner/AllTenants");
                string responseJson = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(responseJson))
                {
                    return new ApiResult<List<TenantsResponse>>
                    {
                        Success = false,
                        Message = "Empty response"
                    };
                }

                    ApiResponse<List<TenantsResponse>>? body =
                        JsonSerializer.Deserialize<ApiResponse<List<TenantsResponse>>>(responseJson, _jsonOptions);

                    return new ApiResult<List<TenantsResponse>>
                    {
                        Success = response.IsSuccessStatusCode && (body?.Success ?? false),
                        Data = body?.Data,
                        Message = body?.Message,
                        Errors = body?.Errors
                    };
            }

            catch (HttpRequestException)
            {
                return new ApiResult<List<TenantsResponse>>
                {
                    Success = false,
                    Message = "Api not reachable"
                };
            }

            catch (TaskCanceledException)
            {
                return new ApiResult<List<TenantsResponse>>
                {
                    Success = false,
                    Message = "Api timed out"
                };
            }

            catch (JsonException)
            {
                return new ApiResult<List<TenantsResponse>>
                {
                    Success = false,
                    Message = "Invalid Json"
                };
            }

            catch (Exception)
            {
                return new ApiResult<List<TenantsResponse>>
                {
                    Success = false,
                    Message = "Unexpected error"
                };
            }
        }

        public async Task<ApiResult<TenancyDetailResponse>> TenantDetail(int id)
        {
            try
            {
                HttpClient httpClient = _httpClientFactory.CreateClient("RentApi");

                using HttpResponseMessage response = await httpClient.GetAsync($"api/owner/TenantDetail/{id}");
                string responseJson = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(responseJson))
                {
                    return new ApiResult<TenancyDetailResponse>
                    {
                        Success = false,
                        Message = "Empty response"
                    };
                }

                ApiResponse<TenancyDetailResponse>? body = JsonSerializer.Deserialize<ApiResponse<TenancyDetailResponse>>(responseJson, _jsonOptions);

                return new ApiResult<TenancyDetailResponse>
                {
                    Success = response.IsSuccessStatusCode && (body?.Success ?? false),
                    Data = body?.Data,
                    Message = body?.Message,
                    Errors = body?.Errors
                };
            }
            catch (HttpRequestException)
            {
                return new ApiResult<TenancyDetailResponse>
                {
                    Success = false,
                    Message = "Api not reachable"
                };
            }
            catch (TaskCanceledException)
            {
                return new ApiResult<TenancyDetailResponse>
                {
                    Success = false,
                    Message = "Api timed out"
                };
            }
            catch (JsonException)
            {
                return new ApiResult<TenancyDetailResponse>
                {
                    Success = false,
                    Message = "Invalid Json"
                };
            }
            catch(Exception)
            {
                return new ApiResult<TenancyDetailResponse>
                {
                    Success = false,
                    Message = "Unexpected Error"
                };
            }
        }
    }
}
