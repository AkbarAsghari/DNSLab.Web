using DNSLab.Web.API.Tool;
using DNSLab.Web.API.Tool.DTOs;
using DNSLab.Web.API.Tool.Enum;
using DNSLab.Web.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace DNSLab.Web.Components.Pages.Tools;

partial class DNSLookup
{
    [Inject] IToolApiClient ToolApiClient { get; set; }
    [Inject] ISnackbar Snackbar { get; set; }
    [Inject] IJSRuntime JSRuntime{ get; set; }
    [Inject] NavigationManager _NavigationManager { get; set; }

    [Parameter, SupplyParameterFromQuery]
    public string? type
    {
        get
        {
            return _QueryType.ToString();
        }
        set
        {
            if (!Enum.TryParse(value, out _QueryType))
            {
                _QueryType = QueryTypes.A;
            }
        }
    }

    [Parameter, SupplyParameterFromQuery]
    public string query { get; set; } = String.Empty;

    QueryTypes _QueryType;
    string _NameServer = "217.218.127.127";

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (!String.IsNullOrEmpty(query) && !String.IsNullOrEmpty(type))
            {
                await Query();
                await InvokeAsync(() => StateHasChanged());
            }
        }
    }
    
    DnsQueryResponse? DnsQueryResponse { get; set; }
    public async Task Query()
    {
        DnsQueryResponse = null;

        _NavigationManager.NavigateTo($"Tools/DNSLookup?Type={type}&Query={query}", options: new NavigationOptions
        {
            ReplaceHistoryEntry = true
        });

        var response = await ToolApiClient.DnsQueryAsync(
            new DnsQueryRequest(_QueryType, query, _NameServer));

        if (response.IsSuccess)
        {
            DnsQueryResponse = response.Value;
        }
        else
        {
            Snackbar.Add(response.Error!.Message, Severity.Warning);
        }
    }

    private async Task CopyText(string value)
    {
        await JSRuntime.InvokeVoidAsync("navigator.clipboard.writeText", value);
    }
}
