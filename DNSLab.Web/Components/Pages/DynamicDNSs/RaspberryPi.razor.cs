using DNSLab.Web.API.DNS.DDNS.DTOs;

namespace DNSLab.Web.Components.Pages.DynamicDNSs;

public partial class RaspberryPi
{
    TokenResponse? _Token { get; set; } = null;
    void SelectToken(TokenResponse token)
    {
        _Token = token;
    }
}
