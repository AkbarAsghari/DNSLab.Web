using DNSLab.Web.API.Common.Result;

namespace DNSLab.Web.API.Dashboard;

public interface IDashboardApiClient
{
    //Index
    Task<Result<int>> GetTotalUsersCountAsync(CancellationToken cancellationToken = default);
    Task<Result<int>> GetTotalRecordsCountAsync(CancellationToken cancellationToken = default);
    Task<Result<int>> GetTodayChangesCountAsync(CancellationToken cancellationToken = default);


    //Dashboard
    Task<Result<int>> GetTotalZonesCountAsync(CancellationToken cancellationToken = default);
    Task<Result<int>> GetTotalDdnsCountAsync(CancellationToken cancellationToken = default);
    Task<Result<int>> GetTotalDnsCountAsync(CancellationToken cancellationToken = default);
    Task<Result<int>> GetOnlineTunnelsCountAsync(CancellationToken cancellationToken = default);
}
