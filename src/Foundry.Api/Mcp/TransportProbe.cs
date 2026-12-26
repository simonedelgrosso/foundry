using System.ComponentModel;
using System.Text.Json.Serialization;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Foundry.Api.Mcp;

[McpServerToolType]
internal sealed class TransportProbe
{
    public const string Path = "/mcp";

    [McpServerTool(Name = "get_transport_probe", ReadOnly = true, UseStructuredContent = true)]
    [Description("Returns a fixed result for the Foundry transport validation.")]
    public static TransportProbeResult GetTransportProbe(RequestContext<CallToolRequestParams> request)
    {
        if (request.Params?.Arguments is { Count: > 0 })
            throw new McpException("get_transport_probe does not accept arguments.");

        return new("ok");
    }

    public sealed record TransportProbeResult([property: JsonPropertyName("status")] string Status);
}
