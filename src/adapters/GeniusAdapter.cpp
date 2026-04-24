#include "modus/adapters/GeniusAdapter.h"

#include <sstream>

namespace modus
{
namespace adapters
{
namespace
{
using GM_HANDLE = void*;

constexpr std::uint16_t GM_PARITY_NONE = 0;
constexpr std::uint16_t GM_STOPBITS_ONE = 0;

struct GM_InstantValuesNative
{
    double p;
    double t;
    std::uint32_t Vm;
    std::uint32_t Vm_frac;
    std::uint32_t Vb;
    std::uint32_t Vb_frac;
    std::uint32_t Ve;
    std::uint32_t Ve_frac;
    double z;
    double c;
    std::uint16_t ch1;
    std::uint16_t ch2;
    std::uint16_t ch3;
    std::uint32_t diagnostic;
    double VTout;
};

using CreateSessionFn = GM_HANDLE (*)();
using DestroySessionFn = void (*)(GM_HANDLE);
using OpenSerialFn = int (*)(GM_HANDLE, std::uint8_t, std::uint8_t, std::uint32_t, std::uint16_t, std::uint16_t, std::uint16_t);
using CloseSerialFn = void (*)(GM_HANDLE);
using SetTimeoutFn = void (*)(GM_HANDLE, int);
using ReadInstantValuesFn = int (*)(GM_HANDLE, std::uint8_t, std::uint8_t, GM_InstantValuesNative*);
using GetLastProtocolErrorFn = std::uint32_t (*)(GM_HANDLE);

domain::OperationResult makeError(domain::ErrorKind kind, int nativeCode, const std::string& message)
{
    return {false, kind, nativeCode, message};
}
} // namespace

domain::OperationResult GeniusAdapter::probe(const domain::ConnectionSettings& settings)
{
    std::string errorMessage;
    if (!library_.load(settings.dllPath, errorMessage))
    {
        return makeError(domain::ErrorKind::LibraryLoadFailed, 0, errorMessage);
    }

    if (library_.findSymbol("GM_CreateSession", errorMessage) == nullptr ||
        library_.findSymbol("GM_DestroySession", errorMessage) == nullptr ||
        library_.findSymbol("GM_OpenSerial", errorMessage) == nullptr ||
        library_.findSymbol("GM_CloseSerial", errorMessage) == nullptr ||
        library_.findSymbol("GM_ReadInstantValues", errorMessage) == nullptr)
    {
        return makeError(domain::ErrorKind::SymbolLoadFailed, 0, errorMessage);
    }

    return {true, domain::ErrorKind::None, 0, "Genius DLL loaded and required symbols resolved"};
}

domain::OperationResult GeniusAdapter::readInstantValues(
    const domain::ConnectionSettings& settings,
    domain::InstantValues& values)
{
    std::string errorMessage;
    if (!library_.load(settings.dllPath, errorMessage))
    {
        return makeError(domain::ErrorKind::LibraryLoadFailed, 0, errorMessage);
    }

    auto createSession = reinterpret_cast<CreateSessionFn>(library_.findSymbol("GM_CreateSession", errorMessage));
    auto destroySession = reinterpret_cast<DestroySessionFn>(library_.findSymbol("GM_DestroySession", errorMessage));
    auto openSerial = reinterpret_cast<OpenSerialFn>(library_.findSymbol("GM_OpenSerial", errorMessage));
    auto closeSerial = reinterpret_cast<CloseSerialFn>(library_.findSymbol("GM_CloseSerial", errorMessage));
    auto setTimeout = reinterpret_cast<SetTimeoutFn>(library_.findSymbol("GM_SetTimeout", errorMessage));
    auto readInstantValuesFn = reinterpret_cast<ReadInstantValuesFn>(library_.findSymbol("GM_ReadInstantValues", errorMessage));
    auto getLastProtocolError = reinterpret_cast<GetLastProtocolErrorFn>(library_.findSymbol("GM_GetLastProtocolError", errorMessage));

    if (createSession == nullptr || destroySession == nullptr || openSerial == nullptr ||
        closeSerial == nullptr || setTimeout == nullptr || readInstantValuesFn == nullptr ||
        getLastProtocolError == nullptr)
    {
        return makeError(domain::ErrorKind::SymbolLoadFailed, 0, errorMessage);
    }

    GM_HANDLE handle = createSession();
    if (handle == nullptr)
    {
        return makeError(domain::ErrorKind::NativeCallFailed, 0, "GM_CreateSession failed");
    }

    setTimeout(handle, settings.timeout100ms);

    const int openOk = openSerial(
        handle,
        0,
        static_cast<std::uint8_t>(settings.comPort),
        static_cast<std::uint32_t>(settings.baudRate),
        GM_PARITY_NONE,
        8,
        GM_STOPBITS_ONE);

    if (!openOk)
    {
        const std::uint32_t protocolError = getLastProtocolError(handle);
        destroySession(handle);
        std::ostringstream stream;
        stream << "GM_OpenSerial failed, protocol error " << protocolError;
        return makeError(domain::ErrorKind::NativeCallFailed, static_cast<int>(protocolError), stream.str());
    }

    GM_InstantValuesNative nativeValues = {};
    const int readOk = readInstantValuesFn(handle, 0, 0, &nativeValues);
    if (!readOk)
    {
        const std::uint32_t protocolError = getLastProtocolError(handle);
        closeSerial(handle);
        destroySession(handle);
        std::ostringstream stream;
        stream << "GM_ReadInstantValues failed, protocol error " << protocolError;
        return makeError(domain::ErrorKind::NativeCallFailed, static_cast<int>(protocolError), stream.str());
    }

    values.pressure = nativeValues.p;
    values.temperature = nativeValues.t;
    values.z = nativeValues.z;
    values.c = nativeValues.c;
    values.vm = nativeValues.Vm;
    values.vb = nativeValues.Vb;
    values.ve = nativeValues.Ve;

    closeSerial(handle);
    destroySession(handle);

    return {true, domain::ErrorKind::None, 0, "Instant values read successfully"};
}

domain::OperationResult GeniusAdapter::readText(
    const domain::ConnectionSettings& settings,
    std::string& output)
{
    domain::InstantValues values;
    const domain::OperationResult result = readInstantValues(settings, values);
    if (!result.ok)
    {
        return result;
    }

    std::ostringstream stream;
    stream << "pressure=" << values.pressure
           << ", temperature=" << values.temperature
           << ", z=" << values.z
           << ", c=" << values.c
           << ", vm=" << values.vm
           << ", vb=" << values.vb
           << ", ve=" << values.ve;
    output = stream.str();

    return {true, domain::ErrorKind::None, 0, "Text output produced"};
}
} // namespace adapters
} // namespace modus
