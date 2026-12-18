using DNSLab.Web.API.DNS.DDNS;
using DNSLab.Web.API.DNS.DDNS.DTOs;
using DNSLab.Web.API.DNS.DTOs.Common;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Pages.DynamicDNSs;

partial class RouterSettings
{
    [Inject] public IDDNSApiClient DDNSApiClient { get; set; }
    [Inject] public ISnackbar Snackbar { get; set; }

    List<ZoneAndRecordsResponse>? _AllRecords { get; set; }
    string? _SelectedHostName { get; set; } = null;

    DDNSCredentialResponse? _Credentional { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var response = await DDNSApiClient.GetZonesAndARecordsAsync();

        if (response.IsSuccess)
        {
            _AllRecords = response.Value;
        }

        var credentionalResponse = await DDNSApiClient.GetDDNSCredentialAsync();

        if (!credentionalResponse.IsSuccess)
        {
            Snackbar.Add(credentionalResponse.Error!.Message);
        }

        _Credentional = credentionalResponse.Value;
    }

    async Task RevokeDDNSCredentionalPassword()
    {
        var response = await DDNSApiClient.RevokeDDNSCredentialPasswordAsync();

        if (!response.IsSuccess)
        {
            Snackbar.Add(response.Error!.Message);
        }

        _Credentional = response.Value;
    }

}
