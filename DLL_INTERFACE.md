# DLMS_GuruxClient.dll Interface

## Overview

The library is built as a native Windows DLL:

- DLL: `x64\Release\DLMS_GuruxClient.dll`
- Import library: `x64\Release\DLMS_GuruxClient.lib`

The DLL currently exposes a single entry point that wraps the existing command-line logic of the Gurux DLMS client.

## Exported Function

```cpp
extern "C" __declspec(dllimport) int DLMS_Run(int argc, char* argv[]);
```

### Notes

- Language ABI: C
- Name exported: `DLMS_Run`
- Calling convention: default C/C++ compiler convention (`cdecl` on MSVC unless changed externally)
- Return value: integer status code
  - `0` = success
  - non-zero = error

## Behavior

`DLMS_Run` behaves like the old executable entry point.

You pass arguments exactly as if you were invoking the original client from command line.

Example conceptual command line:

```text
DLMS_GuruxClient -h 192.168.1.10 -p 4059 -c 16 -s 1 -r ln -g 1.0.0.2.0.255:2
```

Equivalent DLL call:

```cpp
char* argv[] = {
    (char*)"DLMS_GuruxClient",
    (char*)"-h",
    (char*)"192.168.1.10",
    (char*)"-p",
    (char*)"4059",
    (char*)"-c",
    (char*)"16",
    (char*)"-s",
    (char*)"1",
    (char*)"-r",
    (char*)"ln",
    (char*)"-g",
    (char*)"1.0.0.2.0.255:2"
};

int ret = DLMS_Run(sizeof(argv) / sizeof(argv[0]), argv);
```

## Supported Parameters

The DLL accepts the same parameters implemented in `src\main.cpp`.

### Connection

- `-h` host or IP address
- `-p` TCP port
- `-S` serial port definition
- `-i` interface type: `HDLC`, `WRAPPER`, `HdlcModeE`, `Plc`, `PlcHdlc`, `PlcPrime`

### Addressing

- `-c` client address
- `-s` server address
- `-n` server address from serial number
- `-l` logical server address
- `-r` reference mode: `ln` or `sn`

### Authentication / Security

- `-a` authentication mode
- `-P` password
- `-C` security level
- `-V` security suite
- `-T` system title
- `-A` authentication key
- `-B` block cipher key
- `-D` dedicated key
- `-v` invocation counter logical name
- `-I` auto increase invoke ID

### Read / Write / Method

- `-g` read object(s)
- `-x` write object
- `-z` invoke method

### Other

- `-t` trace level
- `-o` XML cache/output file
- `-m` PLC MAC destination
- `-W` general block transfer window size
- `-w` HDLC window size
- `-f` HDLC frame size
- `-L` manufacturer ID
- `-N` generate certificates
- `-E` export certificates

## Important Integration Notes

### 1. `argv[0]` should be present

Even if not used as executable path, pass a dummy first argument to mimic standard command-line layout.

Example:

```cpp
(char*)"DLMS_GuruxClient"
```

### 2. Mutable `char*` signature

The function signature is `char* argv[]`, not `const char* argv[]`.

If your client stores immutable strings, allocate writable buffers before calling `DLMS_Run`.

### 3. Logging side effects

The DLL writes files in the current working directory:

- `trace.txt`
- `LogFile.txt`

At startup it removes these files if they exist.

### 4. Console output

The implementation still uses `printf`, so messages are written to standard output.

If the DLL is loaded from a GUI process or service, output might not be visible unless redirected by the host.

### 5. Threading

The current implementation should be treated as not thread-safe.

Reasons:

- it uses global/static state
- it uses shared logging files
- it sets static pointers during execution

Recommended usage: one call at a time, serialized by the host application.

## Minimal C/C++ Example

```cpp
#include <windows.h>
#include <iostream>

typedef int (__cdecl* DLMSRunFn)(int argc, char* argv[]);

int main()
{
    HMODULE dll = LoadLibraryA("DLMS_GuruxClient.dll");
    if (!dll)
    {
        std::cerr << "Failed to load DLL\n";
        return 1;
    }

    auto run = (DLMSRunFn)GetProcAddress(dll, "DLMS_Run");
    if (!run)
    {
        std::cerr << "Failed to resolve DLMS_Run\n";
        FreeLibrary(dll);
        return 1;
    }

    char arg0[] = "DLMS_GuruxClient";
    char arg1[] = "-h";
    char arg2[] = "192.168.1.10";
    char arg3[] = "-p";
    char arg4[] = "4059";
    char arg5[] = "-c";
    char arg6[] = "16";
    char arg7[] = "-s";
    char arg8[] = "1";
    char arg9[] = "-r";
    char arg10[] = "ln";
    char arg11[] = "-g";
    char arg12[] = "1.0.0.2.0.255:2";

    char* argv[] = {
        arg0, arg1, arg2, arg3, arg4, arg5, arg6,
        arg7, arg8, arg9, arg10, arg11, arg12
    };

    int ret = run(sizeof(argv) / sizeof(argv[0]), argv);
    std::cout << "DLMS_Run returned: " << ret << "\n";

    FreeLibrary(dll);
    return ret;
}
```

## Minimal C# P/Invoke Example

```csharp
using System;
using System.Runtime.InteropServices;

internal static class DlmsNative
{
    [DllImport("DLMS_GuruxClient.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    public static extern int DLMS_Run(int argc, IntPtr argv);
}

public class Program
{
    public static void Main()
    {
        string[] args =
        {
            "DLMS_GuruxClient",
            "-h", "192.168.1.10",
            "-p", "4059",
            "-c", "16",
            "-s", "1",
            "-r", "ln",
            "-g", "1.0.0.2.0.255:2"
        };

        IntPtr[] argPointers = new IntPtr[args.Length];
        IntPtr argv = IntPtr.Zero;

        try
        {
            for (int i = 0; i < args.Length; i++)
            {
                argPointers[i] = Marshal.StringToHGlobalAnsi(args[i]);
            }

            argv = Marshal.AllocHGlobal(IntPtr.Size * args.Length);
            Marshal.Copy(argPointers, 0, argv, args.Length);

            int ret = DlmsNative.DLMS_Run(args.Length, argv);
            Console.WriteLine($"DLMS_Run returned: {ret}");
        }
        finally
        {
            if (argv != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(argv);
            }

            foreach (var ptr in argPointers)
            {
                if (ptr != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(ptr);
                }
            }
        }
    }
}
```

## Recommendation For Future Evolution

For quick integration, `DLMS_Run` is sufficient.

For a cleaner client integration, a future DLL API would be better if split into dedicated functions, for example:

```cpp
int DLMS_Connect(...);
int DLMS_ReadObis(...);
int DLMS_WriteObis(...);
int DLMS_InvokeMethod(...);
int DLMS_Disconnect(...);
```

That would avoid command-line style marshaling and make usage from C# or other host environments much simpler.
