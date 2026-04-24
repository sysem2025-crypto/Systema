#ifndef MODUS_APPLICATION_IPROTOCOLCLIENT_H
#define MODUS_APPLICATION_IPROTOCOLCLIENT_H

#include <string>

#include "modus/domain/Types.h"

namespace modus
{
namespace application
{
class IProtocolClient
{
public:
    virtual ~IProtocolClient() = default;

    virtual domain::OperationResult probe(const domain::ConnectionSettings& settings) = 0;
    virtual domain::OperationResult readInstantValues(
        const domain::ConnectionSettings& settings,
        domain::InstantValues& values) = 0;
    virtual domain::OperationResult readText(
        const domain::ConnectionSettings& settings,
        std::string& output) = 0;
};
} // namespace application
} // namespace modus

#endif
