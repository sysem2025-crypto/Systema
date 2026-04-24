using ModusClient.Contracts;

namespace ModusClient.Protocols;

public static class ProtocolNativeLibraryMap
{
    public static string? GetRelativeDllPath(ProtocolKind protocol) =>
        protocol switch
        {
            ProtocolKind.Ctr => Path.Combine("dllCTR", "ModusProto.dll"),
            ProtocolKind.Dlms => Path.Combine("dllDLMS", "DLMS_GuruxClient.dll"),
            ProtocolKind.Genius => Path.Combine("dllGenius", "Genius_Monitor.dll"),
            ProtocolKind.Modbus => null,
            _ => null
        };

    public static string? ResolveDefaultDllPath(ProtocolKind protocol, string baseDirectory)
    {
        var relativePath = GetRelativeDllPath(protocol);
        return relativePath is null
            ? null
            : Path.GetFullPath(Path.Combine(baseDirectory, relativePath));
    }
}
