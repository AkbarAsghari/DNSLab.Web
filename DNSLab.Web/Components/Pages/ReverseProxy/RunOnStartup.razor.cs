using DNSLab.Web.API.ReverseProxy;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Pages.ReverseProxy;

partial class RunOnStartup
{
    [Inject] IReverseProxyApiClient ReverseProxyApiClient { get; set; }

    string _Token;
    protected override async Task OnInitializedAsync()
    {
        var response = await ReverseProxyApiClient.GetClientTokenAsync();
        if (response.IsSuccess)
        {
            _Token = response.Value!;
        }
        else
        {
            _Token = String.Empty;
        }
    }
}
