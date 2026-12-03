using DNSLab.Shared.DTOs.ReverseProxy;
using DNSLab.Web.API.Dashboard;
using DNSLab.Web.Interfaces.Repositories;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Pages.Defaults;

partial class Dashboard
{
    [Inject] IDashboardApiClient DashboardApiClient { get; set; }
    [Inject] NavigationManager _NavigationManager { get; set; }

    int? ZoneCount { get; set; }
    int? DNSsCount { get; set; }
    int? DDNSsCount { get; set; }
    int? OnlineTunnelsCount { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var zonesCountResponse = await DashboardApiClient.GetTotalZonesCountAsync();
        if (zonesCountResponse.IsSuccess)
        {
            ZoneCount = zonesCountResponse.Value;
        }

        var dnsCountResponse = await DashboardApiClient.GetTotalDnsCountAsync();
        if (dnsCountResponse.IsSuccess)
        {
            DNSsCount = dnsCountResponse.Value;
        }

        var ddnsCountResponse = await DashboardApiClient.GetTotalDdnsCountAsync();
        if (ddnsCountResponse.IsSuccess)
        {
            DDNSsCount = ddnsCountResponse.Value;
        }

        var onlineTunnelsCountResponse = await DashboardApiClient.GetOnlineTunnelsCountAsync();
        if (onlineTunnelsCountResponse.IsSuccess)
        {
            OnlineTunnelsCount = onlineTunnelsCountResponse.Value;
        }
    }
}
