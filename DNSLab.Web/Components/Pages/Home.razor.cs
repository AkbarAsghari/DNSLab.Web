using DNSLab.Web.API.Dashboard;
using DNSLab.Web.Interfaces.Repositories;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Pages;

partial class Home
{
    [Inject] IDashboardApiClient DashboardApiClient { get; set; }

    int? _AllRecordsCount { get; set; }
    int? _AllTodayChangesCount { get; set; }
    int? _AllUsersCount { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var usersCountResponse = await DashboardApiClient.GetTotalUsersCountAsync();
        if (usersCountResponse.IsSuccess)
        {
            _AllUsersCount = usersCountResponse.Value;
        }
        var todayChangesCountResponse = await DashboardApiClient.GetTodayChangesCountAsync();
        if (todayChangesCountResponse.IsSuccess)
        {
            _AllTodayChangesCount = todayChangesCountResponse.Value;
        }
        var recordsCountResponse = await DashboardApiClient.GetTotalRecordsCountAsync();
        if (recordsCountResponse.IsSuccess)
        {
            _AllRecordsCount = recordsCountResponse.Value;
        }
    }
}
