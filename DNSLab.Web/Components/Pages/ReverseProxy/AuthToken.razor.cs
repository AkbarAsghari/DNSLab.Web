using DNSLab.Web.API.ReverseProxy;
using DNSLab.Web.Components.Dialogs;
using DNSLab.Web.Interfaces.Repositories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace DNSLab.Web.Components.Pages.ReverseProxy;

partial class AuthToken
{
    [Inject] IReverseProxyApiClient ReverseProxyApiClient { get; set; }
    [Inject] IDialogService _DialogService { get; set; }
    string _Token = "XXXXXXX-XX-XXXXXXXX";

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

    async Task RevokeClientToken()
    {
        var parameters = new DialogParameters<BaseDialog>
            {
                { x => x.ContentText, $"شما در حال تغییر کلید {_Token} میباشید آیا تایید میکنید؟" },
                { x => x.ButtonText, "تفییر کلید" },
                { x => x.Color, Color.Warning }
            };

        var options = new DialogOptions() { CloseButton = true, MaxWidth = MaxWidth.ExtraSmall };

        var dialog = await _DialogService.ShowAsync<BaseDialog>("تغییر کلید", parameters, options);
        var result = await dialog.Result;
        if (!result!.Canceled)
        {
            var response = await ReverseProxyApiClient.RevokeClientTokenAsync();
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
}
