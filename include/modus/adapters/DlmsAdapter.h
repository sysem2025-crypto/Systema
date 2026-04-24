#ifndef MODUS_ADAPTERS_DLMSADAPTER_H
#define MODUS_ADAPTERS_DLMSADAPTER_H

#include <mutex>

#include "modus/application/IProtocolClient.h"
#include "modus/infra/DynamicLibrary.h"

namespace modus
{
namespace adapters
{
class DlmsAdapter : public application::IProtocolClient
{
public:
    domain::OperationResult probe(const domain::ConnectionSettings& settings) override;
    domain::OperationResult readInstantValues(
        const domain::ConnectionSettings& settings,
        domain::InstantValues& values) override;
    domain::OperationResult readText(
        const domain::ConnectionSettings& settings,
        std::string& output) override;

private:
    domain::OperationResult runCommand(
        const domain::ConnectionSettings& settings,
        const std::vector<std::string>& args,
        std::string& output);

    infra::DynamicLibrary library_;
    std::mutex mutex_;
};
} // namespace adapters
} // namespace modus

#endif
