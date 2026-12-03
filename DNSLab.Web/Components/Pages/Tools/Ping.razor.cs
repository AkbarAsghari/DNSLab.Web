using DNSLab.Web.API.Tool;
using DNSLab.Web.API.Tool.DTOs;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Pages.Tools;

partial class Ping
{
    [Inject] IToolApiClient ToolApiClient { get; set; }
    [Inject] ISnackbar Snackbar { get; set; }

    string _Host;

    PingResponse? PingResponse { get; set; }
    async Task CalcPing()
    {
        var response = await ToolApiClient.PingAsync(
            new PingRequest(_Host));

        if (response.IsSuccess)
        {
            PingResponse = response.Value!;
        }
        else
        {
            PingResponse = default;
            Snackbar.Add(response.Error!.Message, Severity.Warning);
        }

    }
}
