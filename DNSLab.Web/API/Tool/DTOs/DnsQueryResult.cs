namespace DNSLab.Web.API.Tool.DTOs;

public sealed record DnsQueryResult
{

    public string NameServer { get; init; } = string.Empty;

    public bool IsSuccessful { get; init; }

    public IReadOnlyList<DnsRecordResponse> Answers { get; init; }
        = Array.Empty<DnsRecordResponse>();
}