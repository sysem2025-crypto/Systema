#ifndef MODUS_ADAPTERS_GENIUSADAPTER_H
#define MODUS_ADAPTERS_GENIUSADAPTER_H

#include "modus/application/IProtocolClient.h"
#include "modus/infra/DynamicLibrary.h"

namespace modus
{
namespace adapters
{
class GeniusAdapter : public application::IProtocolClient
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
    infra::DynamicLibrary library_;
};
} // namespace adapters
} // namespace modus

#endif
