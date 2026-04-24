#ifndef MODUS_INFRA_DYNAMICLIBRARY_H
#define MODUS_INFRA_DYNAMICLIBRARY_H

#include <string>

namespace modus
{
namespace infra
{
class DynamicLibrary
{
public:
    DynamicLibrary() = default;
    ~DynamicLibrary();

    DynamicLibrary(const DynamicLibrary&) = delete;
    DynamicLibrary& operator=(const DynamicLibrary&) = delete;

    bool load(const std::string& path, std::string& errorMessage);
    void unload();
    void* findSymbol(const char* name, std::string& errorMessage) const;
    bool isLoaded() const;

private:
    void* handle_ = nullptr;
};
} // namespace infra
} // namespace modus

#endif
