using ModusClient.Contracts;

namespace ModusClient.App.ViewModels;

public sealed class ProtocolOptionViewModel
{
    public ProtocolOptionViewModel(ProtocolKind kind, string label)
    {
        Kind = kind;
        Label = label;
    }

    public ProtocolKind Kind { get; }

    public string Label { get; }
}
