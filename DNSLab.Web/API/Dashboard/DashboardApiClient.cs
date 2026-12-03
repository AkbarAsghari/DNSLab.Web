using DNSLab.Web.API.Abstractions;
using DNSLab.Web.API.Common.Result;

namespace DNSLab.Web.API.Dashboard;

public class DashboardApiClient(IApiClient apiClient) : IDashboardApiClient
{
    const string _Prefix = "api/reverseproxy/";

    public Task<Result<int>> GetOnlineTunnelsCountAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<int>(
            $"{_Prefix}GetOnlineTunnelsCount",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }

    public Task<Result<int>> GetTodayChangesCountAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<int>(
            $"{_Prefix}GetTodayChangesCount",
            new ApiRequestOptions { RequiresAuthentication = false },
            cancellationToken);
    }

    public Task<Result<int>> GetTotalDdnsCountAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<int>(
            $"{_Prefix}GetTotalDdnsCount",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }

    public Task<Result<int>> GetTotalDnsCountAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<int>(
            $"{_Prefix}GetTotalDnsCount",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }

    public Task<Result<int>> GetTotalRecordsCountAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<int>(
            $"{_Prefix}GetTotalRecordsCount",
            new ApiRequestOptions { RequiresAuthentication = false },
            cancellationToken);
    }

    public Task<Result<int>> GetTotalUsersCountAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<int>(
            $"{_Prefix}GetTotalUsersCount",
            new ApiRequestOptions { RequiresAuthentication = false },
            cancellationToken);
    }

    public Task<Result<int>> GetTotalZonesCountAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<int>(
            $"{_Prefix}GetTotalZonesCount",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }
}
