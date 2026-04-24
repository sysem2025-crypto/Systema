#include "modus/infra/DynamicLibrary.h"

#include <Windows.h>

#include <sstream>

namespace modus
{
namespace infra
{
namespace
{
std::string buildWindowsErrorMessage(const std::string& prefix)
{
    const DWORD errorCode = GetLastError();
    std::ostringstream stream;
    stream << prefix << " (Win32 error " << errorCode << ")";
    return stream.str();
}
} // namespace

DynamicLibrary::~DynamicLibrary()
{
    unload();
}

bool DynamicLibrary::load(const std::string& path, std::string& errorMessage)
{
    unload();
    HMODULE module = LoadLibraryA(path.c_str());
    if (module == nullptr)
    {
        errorMessage = buildWindowsErrorMessage("Unable to load library: " + path);
        return false;
    }
    handle_ = module;
    errorMessage.clear();
    return true;
}

void DynamicLibrary::unload()
{
    if (handle_ != nullptr)
    {
        FreeLibrary(static_cast<HMODULE>(handle_));
        handle_ = nullptr;
    }
}

void* DynamicLibrary::findSymbol(const char* name, std::string& errorMessage) const
{
    if (handle_ == nullptr)
    {
        errorMessage = "Library not loaded";
        return nullptr;
    }

    FARPROC symbol = GetProcAddress(static_cast<HMODULE>(handle_), name);
    if (symbol == nullptr)
    {
        errorMessage = buildWindowsErrorMessage(std::string("Unable to resolve symbol: ") + name);
        return nullptr;
    }

    errorMessage.clear();
    return reinterpret_cast<void*>(symbol);
}

bool DynamicLibrary::isLoaded() const
{
    return handle_ != nullptr;
}
} // namespace infra
} // namespace modus
