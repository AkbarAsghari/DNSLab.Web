namespace DNSLab.Web.API.Tool.DTOs;

public record PingResponse(
    string Host,
    string IpAddress,
    int PacketSize,
    List<PingPacketResponse> Packets,
    PingStatisticsResponse Statistics,
    PingRoundTripTimeResponse RoundTripTime
);

public record PingPacketResponse(
    int Sequence,
    int Ttl,
    double TimeMs
);

public record PingStatisticsResponse(
    int PacketsTransmitted,
    int PacketsReceived,
    double PacketLossPercentage,
    double TotalTimeMs
);

public record PingRoundTripTimeResponse(
    double MinMs,
    double AverageMs,
    double MaxMs,
    double MdevMs
);