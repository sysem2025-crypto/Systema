using ModusClient.Contracts;

namespace ModusClient.Infrastructure;

public sealed class DatapointCatalog
{
    public IReadOnlyList<string> InstantValueKeys { get; } =
    [
        "instant.pressure",
        "instant.temperature",
        "instant.z",
        "instant.c",
        "instant.vm",
        "instant.vb",
        "instant.ve"
    ];

    public bool SupportsProtocol(ProtocolKind protocol) => protocol is
        ProtocolKind.Dlms or
        ProtocolKind.Genius or
        ProtocolKind.Modbus or
        ProtocolKind.Ctr;
}
