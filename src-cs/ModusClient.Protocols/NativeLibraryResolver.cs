using System.Runtime.InteropServices;

namespace ModusClient.Protocols;

public static class NativeLibraryResolver
{
    public static bool CanLoad(string path, out string message)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            message = "DLL path mancante.";
            return false;
        }

        if (!File.Exists(path))
        {
            message = $"DLL non trovata: {path}";
            return false;
        }

        IntPtr handle;
        try
        {
            handle = NativeLibrary.Load(path);
        }
        catch (Exception ex)
        {
            message = $"Caricamento DLL fallito: {ex.Message}";
            return false;
        }

        NativeLibrary.Free(handle);
        message = "DLL caricata correttamente.";
        return true;
    }
}
