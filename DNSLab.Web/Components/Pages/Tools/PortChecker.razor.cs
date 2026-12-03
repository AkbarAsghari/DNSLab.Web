using DNSLab.Web.API.Tool;
using DNSLab.Web.API.Tool.DTOs;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Pages.Tools;

partial class PortChecker
{
    [Inject] IToolApiClient ToolApiClient { get; set; }
    [Inject] ISnackbar Snackbar { get; set; }

    string _Host;
    int _Port = 80;

    bool? _Result { get; set; }
    async Task CalcPing()
    {
        _Result = null;

        var response = await ToolApiClient.PortAvailabilityCheckerAsync(
            new PortAvailabilityCheckerRequest(_Host, _Port));

        if (response.IsSuccess)
        {
            _Result = response.Value!.IsOpen;
        }
        else
        {
            Snackbar.Add(response.Error!.Message, Severity.Warning);
        }
    }
}
