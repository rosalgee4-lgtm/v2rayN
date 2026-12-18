using YamlDotNet.RepresentationModel;

namespace ServiceLib.Tests.CoreConfig.External;

public class ExternalCoreConfigServiceTests
{
    [Test]
    public async Task Juicity_ShouldListenOnThePreSocksPortAndCarryTheNode()
    {
        var node = FmtHandler.ResolveConfig(
            "juicity://a0000000-0000-4000-8000-000000000001:pw@[2001:db8::1]:8443?allow_insecure=1&congestion_control=cubic&sni=relay.example.com", out _)!;
        node.PreSocksPort = 23456;

        var result = ExternalCoreConfigService.GenerateClientConfig(node);

        await result.Success.Should().BeTrue().Because(result.Msg ?? "");
        var json = JsonNode.Parse(result.Data!.ToString()!)!;
        await json["listen"]!.GetValue<string>().Should().BeEqualTo("127.0.0.1:23456");
        await json["server"]!.GetValue<string>().Should().BeEqualTo("[2001:db8::1]:8443");
        await json["uuid"]!.GetValue<string>().Should().BeEqualTo("a0000000-0000-4000-8000-000000000001");
        await json["password"]!.GetValue<string>().Should().BeEqualTo("pw");
        await json["sni"]!.GetValue<string>().Should().BeEqualTo("relay.example.com");
        await json["allow_insecure"]!.GetValue<bool>().Should().BeTrue();
        await json["congestion_control"]!.GetValue<string>().Should().BeEqualTo("cubic");
    }

    [Test]
    public async Task Juicity_WithoutSni_ShouldUseTheServerAddress()
    {
        // juicity-client verifies the certificate against sni and has no default of its own.
        var node = FmtHandler.ResolveConfig("juicity://a0000000-0000-4000-8000-000000000001:pw@relay.example.com:443", out _)!;
        node.PreSocksPort = 23456;

        var json = JsonNode.Parse(ExternalCoreConfigService.GenerateClientConfig(node).Data!.ToString()!)!;

        await json["sni"]!.GetValue<string>().Should().BeEqualTo("relay.example.com");
        await json["allow_insecure"]!.GetValue<bool>().Should().BeFalse();
        await json["congestion_control"]!.GetValue<string>().Should().BeEqualTo("bbr");
    }

    [Test]
    public async Task Snell_ShouldBuildAMihomoConfigThatSendsEverythingToTheNode()
    {
        var node = FmtHandler.ResolveConfig(
            "snell://p%22s%3Ak@relay.example.com:8443?obfs=tls&obfs-host=bing.com&udp=true&version=5", out _)!;
        node.PreSocksPort = 23457;

        var result = ExternalCoreConfigService.GenerateClientConfig(node);

        await result.Success.Should().BeTrue().Because(result.Msg ?? "");
        var root = YamlUtils.FromYaml(result.Data!.ToString()!);
        await Scalar(root, "mixed-port").Should().BeEqualTo("23457");
        await Scalar(root, "bind-address").Should().BeEqualTo("127.0.0.1");
        await Scalar(root, "allow-lan").Should().BeEqualTo("false");
        var proxy = (YamlMappingNode)((YamlSequenceNode)root.Children[new YamlScalarNode("proxies")]).Children[0];
        await Scalar(proxy, "type").Should().BeEqualTo("snell");
        await Scalar(proxy, "server").Should().BeEqualTo("relay.example.com");
        await Scalar(proxy, "port").Should().BeEqualTo("8443");
        await Scalar(proxy, "psk").Should().BeEqualTo("p\"s:k");
        await Scalar(proxy, "version").Should().BeEqualTo("5");
        await Scalar(proxy, "udp").Should().BeEqualTo("true");
        var obfs = (YamlMappingNode)proxy.Children[new YamlScalarNode("obfs-opts")];
        await Scalar(obfs, "mode").Should().BeEqualTo("tls");
        await Scalar(obfs, "host").Should().BeEqualTo("bing.com");
        var rules = (YamlSequenceNode)root.Children[new YamlScalarNode("rules")];
        await ((YamlScalarNode)rules.Children.Single()).Value.Should().BeEqualTo($"MATCH,{Scalar(proxy, "name")}");
    }

    [Test]
    public async Task Snell_WithoutOptions_ShouldLeaveThemOut()
    {
        var node = FmtHandler.ResolveConfig("snell://psk@relay.example.com:8443", out _)!;
        node.PreSocksPort = 23457;

        var root = YamlUtils.FromYaml(ExternalCoreConfigService.GenerateClientConfig(node).Data!.ToString()!);
        var proxy = (YamlMappingNode)((YamlSequenceNode)root.Children[new YamlScalarNode("proxies")]).Children[0];

        await proxy.Children.ContainsKey(new YamlScalarNode("version")).Should().BeFalse();
        await proxy.Children.ContainsKey(new YamlScalarNode("obfs-opts")).Should().BeFalse();
        await Scalar(proxy, "udp").Should().BeEqualTo("false");
    }

    [Test]
    public async Task WithoutAPreSocksPort_ShouldFail()
    {
        var node = FmtHandler.ResolveConfig("snell://psk@relay.example.com:8443", out _)!;

        var result = ExternalCoreConfigService.GenerateClientConfig(node);

        await result.Success.Should().BeFalse();
    }

    private static string? Scalar(YamlMappingNode node, string key) =>
        ((YamlScalarNode)node.Children[new YamlScalarNode(key)]).Value;
}
