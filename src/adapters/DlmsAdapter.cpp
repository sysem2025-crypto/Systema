#include "modus/adapters/DlmsAdapter.h"

#include <sstream>
#include <vector>

namespace modus
{
namespace adapters
{
namespace
{
using DlmsRunFn = int (__cdecl*)(int, char*[]);

domain::OperationResult makeError(domain::ErrorKind kind, int nativeCode, const std::string& message)
{
    return {false, kind, nativeCode, message};
}
} // namespace

domain::OperationResult DlmsAdapter::probe(const domain::ConnectionSettings& settings)
{
    std::string errorMessage;
    if (!library_.load(settings.dllPath, errorMessage))
    {
        return makeError(domain::ErrorKind::LibraryLoadFailed, 0, errorMessage);
    }

    if (library_.findSymbol("DLMS_Run", errorMessage) == nullptr)
    {
        return makeError(domain::ErrorKind::SymbolLoadFailed, 0, errorMessage);
    }

    return {true, domain::ErrorKind::None, 0, "DLMS DLL loaded and DLMS_Run resolved"};
}

domain::OperationResult DlmsAdapter::readInstantValues(
    const domain::ConnectionSettings&,
    domain::InstantValues&)
{
    return makeError(
        domain::ErrorKind::Unsupported,
        0,
        "DLMS instant values are not normalized yet. Use readText/probe first.");
}

domain::OperationResult DlmsAdapter::readText(
    const domain::ConnectionSettings& settings,
    std::string& output)
{
    if (settings.host.empty())
    {
        return makeError(domain::ErrorKind::InvalidArgument, 0, "DLMS host is required");
    }
    if (settings.obis.empty())
    {
        return makeError(domain::ErrorKind::InvalidArgument, 0, "DLMS obis is required");
    }

    std::vector<std::string> args = {
        "DLMS_GuruxClient",
        "-h", settings.host,
        "-p", std::to_string(settings.port),
        "-c", "16",
        "-s", "1",
        "-r", "ln",
        "-g", settings.obis
    };

    return runCommand(settings, args, output);
}

domain::OperationResult DlmsAdapter::runCommand(
    const domain::ConnectionSettings& settings,
    const std::vector<std::string>& args,
    std::string& output)
{
    std::lock_guard<std::mutex> lock(mutex_);

    std::string errorMessage;
    if (!library_.load(settings.dllPath, errorMessage))
    {
        return makeError(domain::ErrorKind::LibraryLoadFailed, 0, errorMessage);
    }

    auto run = reinterpret_cast<DlmsRunFn>(library_.findSymbol("DLMS_Run", errorMessage));
    if (run == nullptr)
    {
        return makeError(domain::ErrorKind::SymbolLoadFailed, 0, errorMessage);
    }

    std::vector<std::vector<char>> mutableArgs;
    mutableArgs.reserve(args.size());
    for (const std::string& arg : args)
    {
        mutableArgs.emplace_back(arg.begin(), arg.end());
        mutableArgs.back().push_back('\0');
    }

    std::vector<char*> argv;
    argv.reserve(mutableArgs.size());
    for (auto& buffer : mutableArgs)
    {
        argv.push_back(buffer.data());
    }

    const int ret = run(static_cast<int>(argv.size()), argv.data());
    std::ostringstream stream;
    stream << "DLMS_Run executed with return code " << ret
           << ". Check trace.txt and LogFile.txt in the current working directory.";
    output = stream.str();

    if (ret != 0)
    {
        return makeError(domain::ErrorKind::NativeCallFailed, ret, output);
    }

    return {true, domain::ErrorKind::None, ret, output};
}
} // namespace adapters
} // namespace modus
