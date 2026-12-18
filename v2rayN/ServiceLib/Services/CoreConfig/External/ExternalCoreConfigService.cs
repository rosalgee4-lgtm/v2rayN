using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace ServiceLib.Services.CoreConfig.External;

/// <summary>
/// Builds the config of a protocol that neither Xray nor sing-box speaks. The external core only
/// exposes a loopback SOCKS/HTTP listener on the node's pre-socks port; the regular core fronts it.
/// </summary>
public static class ExternalCoreConfigService
{
    public static RetResult GenerateClientConfig(ProfileItem node)
    {
        var ret = new RetResult();
        if (node.PreSocksPort is not (> 0 and <= 65535))
        {
            ret.Msg = ResUI.CheckServerSettings;
            return ret;
        }

        ret.Data = node.ConfigType switch
        {
            EConfigType.Juicity => BuildJuicity(node, node.PreSocksPort.Value),
            EConfigType.Snell => BuildSnell(node, node.PreSocksPort.Value),
            _ => null,
        };
        if (ret.Data is null)
        {
            ret.Msg = ResUI.CheckServerSettings;
            return ret;
        }
        ret.Msg = string.Format(ResUI.SuccessfulConfiguration, "");
        ret.Success = true;
        return ret;
    }

    private static string BuildJuicity(ProfileItem node, int listenPort)
    {
        var config = new JsonObject
        {
            ["listen"] = $"{Global.Loopback}:{listenPort}",
            ["server"] = $"{HostForEndpoint(node.Address)}:{node.Port}",
            ["uuid"] = node.Username,
            ["password"] = node.Password,
            // juicity-client checks the certificate against sni and has no default of its own.
            ["sni"] = node.Sni.IsNullOrEmpty() ? node.Address : node.Sni,
            ["allow_insecure"] = node.GetAllowInsecure(),
            ["congestion_control"] = node.GetProtocolExtra().CongestionControl.IsNullOrEmpty()
                ? Global.JuicityCongestionControls.First()
                : node.GetProtocolExtra().CongestionControl,
            ["log_level"] = "info",
        };
        return JsonUtils.Serialize(config);
    }

    private static string BuildSnell(ProfileItem node, int listenPort)
    {
        var extra = node.GetProtocolExtra();
        const string proxyName = "proxy";
        var proxy = new YamlMappingNode
        {
            { "name", proxyName },
            { "type", "snell" },
            { "server", node.Address },
            { "port", node.Port.ToString() },
            { "psk", new YamlScalarNode(node.Password) { Style = ScalarStyle.DoubleQuoted } },
        };
        if (extra.SnellVersion is > 0)
        {
            proxy.Add("version", extra.SnellVersion.Value.ToString());
        }
        proxy.Add("udp", extra.SnellUdp == true ? "true" : "false");
        if (extra.SnellObfs.IsNotEmpty())
        {
            var obfs = new YamlMappingNode { { "mode", extra.SnellObfs } };
            if (extra.SnellObfsHost.IsNotEmpty())
            {
                obfs.Add("host", extra.SnellObfsHost);
            }
            proxy.Add("obfs-opts", obfs);
        }

        var root = new YamlMappingNode
        {
            { "mixed-port", listenPort.ToString() },
            { "bind-address", Global.Loopback },
            { "allow-lan", "false" },
            { "mode", "rule" },
            { "log-level", "info" },
            { "ipv6", "true" },
            { "proxies", new YamlSequenceNode(proxy) },
            { "rules", new YamlSequenceNode(new YamlScalarNode($"MATCH,{proxyName}")) },
        };
        return YamlUtils.ToYaml(root);
    }

    private static string HostForEndpoint(string address) =>
        Utils.IsIpv6(address) ? $"[{address}]" : address;
}
