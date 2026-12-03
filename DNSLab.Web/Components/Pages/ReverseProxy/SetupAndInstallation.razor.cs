using DNSLab.Web.API.Profile;
using DNSLab.Web.API.ReverseProxy;
using DNSLab.Web.Components.Dialogs;
using DNSLab.Web.Interfaces.Providers;
using DNSLab.Web.Interfaces.Repositories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace DNSLab.Web.Components.Pages.ReverseProxy;

partial class SetupAndInstallation
{
    [Inject] AuthenticationStateProvider _AuthenticationStateProvider { get; set; }
    [Inject] IReverseProxyApiClient ReverseProxyApiClient { get; set; }
    [Inject] IProfileApiClient ProfileApiClient { get; set; }

    public enum OS
    {
        Windows,
        Linux,
    }

    OS _SelectedOs = OS.Windows;

    void ChangeOS(OS selectedOS)
    {
        _SelectedOs = selectedOS;
        StateHasChanged();
    }

    string _Token = "XXXXXXX-XX-XXXXXXXX";
    bool? _IsMobileApproved = null;
    protected override async Task OnInitializedAsync()
    {
        var authState = await _AuthenticationStateProvider.GetAuthenticationStateAsync();
        if (authState.User.Identity != null && authState.User.Identity.IsAuthenticated)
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

            var mobileApproveResponse = await ProfileApiClient.IsMobileApprovedAsync();

            _IsMobileApproved = mobileApproveResponse.IsSuccess;
        }
        else
        {
            _Token = "[برای دریافت کلید لطفا وارد حساب کاربری خود شوید]";
        }
    }
}
