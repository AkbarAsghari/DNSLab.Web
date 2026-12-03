using DNSLab.Web.API.Tool.Enum;

namespace DNSLab.Web.API.Tool.DTOs;

public record DnsQueryRequest(
    QueryTypes QueryType,
    string Query,
    string? NameServer = null);