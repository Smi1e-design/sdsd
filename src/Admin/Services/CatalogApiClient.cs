using System.Net;
using System.Net.Http.Json;
using System.Globalization;
using System.Text.Json;
using Maza.Admin.Models;

namespace Maza.Admin.Services;

public sealed class CatalogApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private const int MaxAttempts = 3;

    public async Task<AdminOverviewModel> GetOverviewAsync(CancellationToken cancellationToken = default)
        => await GetJsonAsync<AdminOverviewModel>("api/v1/admin/overview", cancellationToken)
            ?? new AdminOverviewModel();

    public async Task<DashboardInsightsModel> GetDashboardInsightsAsync(CancellationToken cancellationToken = default)
        => await GetJsonWithFallbackAsync<DashboardInsightsModel>(
            "api/admin/dashboard",
            "api/v1/admin/insights/dashboard",
            cancellationToken)
            ?? new DashboardInsightsModel();

    public async Task<CatalogMetaModel> GetMetaAsync(CancellationToken cancellationToken = default)
        => await GetJsonAsync<CatalogMetaModel>("api/v1/restaurants/meta", cancellationToken)
            ?? new CatalogMetaModel();

    public async Task<CatalogListResponse> GetRestaurantsAsync(
        string? query = null,
        string? city = null,
        string? cuisineCategory = null,
        string? dataStatus = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new List<string> { "pageSize=200" };
        if (!string.IsNullOrWhiteSpace(query))
        {
            parameters.Add($"query={Uri.EscapeDataString(query)}");
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            parameters.Add($"city={Uri.EscapeDataString(city)}");
        }

        if (!string.IsNullOrWhiteSpace(cuisineCategory))
        {
            parameters.Add($"cuisineCategory={Uri.EscapeDataString(cuisineCategory)}");
        }

        if (!string.IsNullOrWhiteSpace(dataStatus))
        {
            parameters.Add($"dataStatus={Uri.EscapeDataString(dataStatus)}");
        }

        var path = $"api/v1/admin/catalog/restaurants?{string.Join("&", parameters)}";
        return await GetJsonAsync<CatalogListResponse>(path, cancellationToken) ?? new CatalogListResponse();
    }

    public async Task<CatalogRestaurantDetailsModel?> GetRestaurantAsync(Guid id, CancellationToken cancellationToken = default)
        => await GetJsonAsync<CatalogRestaurantDetailsModel>($"api/v1/admin/catalog/restaurants/{id}", cancellationToken);

    public async Task<AdminRestaurantRouteModel?> GetRestaurantRouteAsync(
        Guid id,
        decimal? originLat = null,
        decimal? originLng = null,
        CancellationToken cancellationToken = default)
    {
        var path = $"api/restaurants/{id}/route";
        if (originLat.HasValue && originLng.HasValue)
        {
            path += $"?originLat={originLat.Value.ToString(CultureInfo.InvariantCulture)}&originLng={originLng.Value.ToString(CultureInfo.InvariantCulture)}";
        }

        return await GetJsonAsync<AdminRestaurantRouteModel>(path, cancellationToken);
    }

    public async Task<CatalogRestaurantDetailsModel?> CreateRestaurantAsync(RestaurantUpsertRequest request, CancellationToken cancellationToken = default)
        => await PostJsonAsync<CatalogRestaurantDetailsModel>("api/v1/admin/catalog/restaurants", request, cancellationToken);

    public async Task<CatalogRestaurantDetailsModel?> UpdateRestaurantAsync(Guid id, RestaurantUpsertRequest request, CancellationToken cancellationToken = default)
        => await PutJsonAsync<CatalogRestaurantDetailsModel>($"api/v1/admin/catalog/restaurants/{id}", request, cancellationToken);

    public async Task DeleteRestaurantAsync(Guid id, CancellationToken cancellationToken = default)
        => await SendAsync(HttpMethod.Delete, $"api/v1/admin/catalog/restaurants/{id}", null, null, cancellationToken);

    public async Task<CatalogMenuItemModel?> CreateMenuItemAsync(Guid restaurantId, MenuItemUpsertRequest request, CancellationToken cancellationToken = default)
        => await PostJsonAsync<CatalogMenuItemModel>($"api/v1/admin/catalog/restaurants/{restaurantId}/menu-items", request, cancellationToken);

    public async Task<CatalogMenuItemModel?> UpdateMenuItemAsync(Guid id, MenuItemUpsertRequest request, CancellationToken cancellationToken = default)
        => await PutJsonAsync<CatalogMenuItemModel>($"api/v1/admin/catalog/menu-items/{id}", request, cancellationToken);

    public async Task DeleteMenuItemAsync(Guid id, CancellationToken cancellationToken = default)
        => await SendAsync(HttpMethod.Delete, $"api/v1/admin/catalog/menu-items/{id}", null, null, cancellationToken);

    public async Task<ImportResultModel?> ImportRestaurantsJsonAsync(ImportRestaurantsJsonRequest request, CancellationToken cancellationToken = default)
        => await PostJsonAsync<ImportResultModel>("api/v1/import/restaurants/json", request, cancellationToken);

    public async Task<ReviewQueueResponseModel> GetReviewQueueAsync(CancellationToken cancellationToken = default)
        => await GetJsonAsync<ReviewQueueResponseModel>("api/v1/admin/insights/review-queue", cancellationToken)
            ?? new ReviewQueueResponseModel();

    public async Task<List<OperationSnapshotModel>> GetOperationsAsync(CancellationToken cancellationToken = default)
        => await GetJsonAsync<List<OperationSnapshotModel>>("api/v1/admin/insights/operations?limit=20", cancellationToken)
            ?? [];

    public async Task<GenerateDraftMenuResponse?> GenerateDraftMenuAsync(
        Guid restaurantId,
        GenerateDraftMenuRequest request,
        CancellationToken cancellationToken = default)
        => await PostJsonAsync<GenerateDraftMenuResponse>($"api/v1/admin/insights/restaurants/{restaurantId}/draft-menu", request, cancellationToken);

    public string GetExportUrl(string format) => $"{httpClient.BaseAddress}api/v1/export/restaurants/{format}";

    private async Task<T?> GetJsonAsync<T>(string path, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(HttpMethod.Get, path, null, null, cancellationToken);
        if (response is null)
        {
            return default;
        }

        return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
    }

    private async Task<T?> GetJsonWithFallbackAsync<T>(string primaryPath, string fallbackPath, CancellationToken cancellationToken)
    {
        try
        {
            return await GetJsonAsync<T>(primaryPath, cancellationToken);
        }
        catch (CatalogApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return await GetJsonAsync<T>(fallbackPath, cancellationToken);
        }
    }

    private async Task<T?> PostJsonAsync<T>(string path, object body, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(HttpMethod.Post, path, null, () => JsonContent.Create(body), cancellationToken);
        if (response is null)
        {
            return default;
        }

        return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
    }

    private async Task<T?> PutJsonAsync<T>(string path, object body, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(HttpMethod.Put, path, null, () => JsonContent.Create(body), cancellationToken);
        if (response is null)
        {
            return default;
        }

        return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
    }

    private async Task<HttpResponseMessage?> SendAsync(
        HttpMethod method,
        string path,
        HttpContent? content,
        Func<HttpContent?>? contentFactory,
        CancellationToken cancellationToken)
    {
        Exception? lastError = null;

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                using var request = new HttpRequestMessage(method, path)
                {
                    Content = content ?? contentFactory?.Invoke()
                };

                var response = await httpClient.SendAsync(request, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                if (response.StatusCode == HttpStatusCode.NotFound && attempt == 1)
                {
                    throw await CreateApiExceptionAsync(path, response, cancellationToken);
                }

                if (IsRetryable(response.StatusCode) && attempt < MaxAttempts)
                {
                    await DelayForRetryAsync(attempt, cancellationToken);
                    continue;
                }

                throw await CreateApiExceptionAsync(path, response, cancellationToken);
            }
            catch (CatalogApiException)
            {
                throw;
            }
            catch (Exception exception) when (IsRetryable(exception) && attempt < MaxAttempts)
            {
                lastError = exception;
                Console.Error.WriteLine($"[Maza Admin] {method} {path} failed on attempt {attempt}: {exception.Message}");
                await DelayForRetryAsync(attempt, cancellationToken);
            }
        }

        throw new CatalogBackendUnavailableException(path, lastError);
    }

    private static bool IsRetryable(HttpStatusCode statusCode)
        => statusCode is HttpStatusCode.RequestTimeout or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout;

    private static bool IsRetryable(Exception exception)
        => exception is HttpRequestException or TaskCanceledException;

    private static async Task DelayForRetryAsync(int attempt, CancellationToken cancellationToken)
    {
        var delay = TimeSpan.FromMilliseconds(250 * attempt);
        await Task.Delay(delay, cancellationToken);
    }

    private static async Task<CatalogApiException> CreateApiExceptionAsync(string endpoint, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        string? requestId = null;
        if (response.Headers.TryGetValues("x-request-id", out var requestIds))
        {
            requestId = requestIds.FirstOrDefault();
        }

        if (string.IsNullOrWhiteSpace(requestId) && response.Headers.TryGetValues("traceparent", out var traceParents))
        {
            requestId = traceParents.FirstOrDefault();
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return new CatalogApiException(endpoint, response.StatusCode, requestId, body);
    }
}

public sealed class CatalogApiException(string endpoint, HttpStatusCode statusCode, string? requestId, string? responseBody)
    : Exception(BuildMessage(endpoint, statusCode, requestId, responseBody))
{
    public string Endpoint { get; } = endpoint;
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string? RequestId { get; } = requestId;
    public string? ResponseBody { get; } = responseBody;

    private static string BuildMessage(string endpoint, HttpStatusCode statusCode, string? requestId, string? responseBody)
        => $"Backend request to {endpoint} failed with {(int)statusCode} {statusCode}."
        + (string.IsNullOrWhiteSpace(requestId) ? string.Empty : $" RequestId: {requestId}.")
        + (string.IsNullOrWhiteSpace(responseBody) ? string.Empty : $" Response: {responseBody}");
}

public sealed class CatalogBackendUnavailableException(string endpoint, Exception? innerException)
    : Exception($"Backend connection lost while calling {endpoint}.", innerException);
