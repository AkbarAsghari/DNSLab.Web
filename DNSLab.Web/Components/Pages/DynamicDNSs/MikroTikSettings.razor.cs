using DNSLab.Web.API.DNS.DDNS.DTOs;

namespace DNSLab.Web.Components.Pages.DynamicDNSs;

partial class MikroTikSettings
{
    TokenResponse? _Token { get; set; } = null;
    void SelectToken(TokenResponse token)
    {
        _Token = token;
    }
}
