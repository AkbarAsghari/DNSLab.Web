namespace DNSLab.Web.API.DNS.DDNS.DTOs;

public record DDNSCredentialResponse(
    Guid Id,
    string Username,
    string? Password,
    DateTime CreateDate,
    DateTime? LastUsedAt);
