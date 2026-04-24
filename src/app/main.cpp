#include <iostream>
#include <memory>
#include <string>

#include "modus/adapters/DlmsAdapter.h"
#include "modus/adapters/GeniusAdapter.h"

using modus::adapters::DlmsAdapter;
using modus::adapters::GeniusAdapter;
using modus::application::IProtocolClient;
using modus::domain::ConnectionSettings;
using modus::domain::InstantValues;
using modus::domain::OperationResult;

namespace
{
void printHelp()
{
    std::cout
        << "Modus client test shell\n"
        << "Usage:\n"
        << "  modus_client genius --dll <path> --com <n> [--baud 9600] [--timeout 20]\n"
        << "  modus_client dlms --dll <path> --host <ip> [--port 4059] --obis <ln:attr>\n";
}

std::string valueFor(int argc, char* argv[], const std::string& key)
{
    for (int i = 0; i < argc - 1; ++i)
    {
        if (argv[i] == key)
        {
            return argv[i + 1];
        }
    }
    return {};
}

bool hasMissingCoreArgs(const std::string& protocol, const ConnectionSettings& settings)
{
    if (settings.dllPath.empty())
    {
        return true;
    }

    if (protocol == "genius")
    {
        return settings.comPort <= 0;
    }

    if (protocol == "dlms")
    {
        return settings.host.empty() || settings.obis.empty();
    }

    return true;
}

void printResult(const OperationResult& result)
{
    std::cout << (result.ok ? "[OK] " : "[ERR] ") << result.message << "\n";
    if (result.nativeCode != 0)
    {
        std::cout << "nativeCode=" << result.nativeCode << "\n";
    }
}
} // namespace

int main(int argc, char* argv[])
{
    if (argc < 2)
    {
        printHelp();
        return 1;
    }

    const std::string protocol = argv[1];
    ConnectionSettings settings;
    settings.dllPath = valueFor(argc, argv, "--dll");

    const std::string comPort = valueFor(argc, argv, "--com");
    if (!comPort.empty())
    {
        settings.comPort = std::stoi(comPort);
    }

    const std::string baudRate = valueFor(argc, argv, "--baud");
    if (!baudRate.empty())
    {
        settings.baudRate = std::stoi(baudRate);
    }

    const std::string timeout = valueFor(argc, argv, "--timeout");
    if (!timeout.empty())
    {
        settings.timeout100ms = std::stoi(timeout);
    }

    settings.host = valueFor(argc, argv, "--host");
    settings.obis = valueFor(argc, argv, "--obis");

    const std::string port = valueFor(argc, argv, "--port");
    if (!port.empty())
    {
        settings.port = std::stoi(port);
    }

    if (hasMissingCoreArgs(protocol, settings))
    {
        printHelp();
        return 1;
    }

    std::unique_ptr<IProtocolClient> client;
    if (protocol == "genius")
    {
        client = std::make_unique<GeniusAdapter>();
    }
    else if (protocol == "dlms")
    {
        client = std::make_unique<DlmsAdapter>();
    }
    else
    {
        printHelp();
        return 1;
    }

    OperationResult probeResult = client->probe(settings);
    printResult(probeResult);
    if (!probeResult.ok)
    {
        return 2;
    }

    if (protocol == "genius")
    {
        InstantValues values;
        OperationResult readResult = client->readInstantValues(settings, values);
        printResult(readResult);
        if (!readResult.ok)
        {
            return 3;
        }

        std::cout << "pressure=" << values.pressure << "\n";
        std::cout << "temperature=" << values.temperature << "\n";
        std::cout << "z=" << values.z << "\n";
        std::cout << "c=" << values.c << "\n";
        std::cout << "vm=" << values.vm << "\n";
        std::cout << "vb=" << values.vb << "\n";
        std::cout << "ve=" << values.ve << "\n";
        return 0;
    }

    std::string output;
    OperationResult readResult = client->readText(settings, output);
    printResult(readResult);
    if (!output.empty())
    {
        std::cout << output << "\n";
    }

    return readResult.ok ? 0 : 3;
}
