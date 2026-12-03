namespace DNSLab.Web.API.Tool.DTOs;

public record PortAvailabilityCheckerRequest(
    string Address,
    int Port);
