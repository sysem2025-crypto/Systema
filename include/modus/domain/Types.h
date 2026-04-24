#ifndef MODUS_DOMAIN_TYPES_H
#define MODUS_DOMAIN_TYPES_H

#include <cstdint>
#include <string>

namespace modus
{
namespace domain
{
enum class ProtocolKind
{
    Genius,
    Dlms
};

enum class ErrorKind
{
    None,
    InvalidArgument,
    LibraryLoadFailed,
    SymbolLoadFailed,
    NativeCallFailed,
    Timeout,
    Unsupported
};

struct ConnectionSettings
{
    std::string dllPath;
    std::string host;
    std::string obis;
    int port = 4059;
    int comPort = 0;
    int baudRate = 9600;
    int timeout100ms = 20;
};

struct InstantValues
{
    double pressure = 0.0;
    double temperature = 0.0;
    double z = 0.0;
    double c = 0.0;
    std::uint32_t vm = 0;
    std::uint32_t vb = 0;
    std::uint32_t ve = 0;
};

struct OperationResult
{
    bool ok = false;
    ErrorKind error = ErrorKind::None;
    int nativeCode = 0;
    std::string message;
};
} // namespace domain
} // namespace modus

#endif
