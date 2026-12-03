namespace DNSLab.Web.API.Tool.DTOs;

public sealed record DnsRecordResponse
{
    public string Name { get; init; } = string.Empty;

    public string Type { get; init; } = string.Empty;

    public long TimeToLive { get; init; }

    public object? Data { get; init; }
}