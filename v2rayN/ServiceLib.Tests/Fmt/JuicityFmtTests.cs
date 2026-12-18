namespace ServiceLib.Tests.Fmt;

public class JuicityFmtTests
{
    // The link shape 3x-ui's subscription service emits for a Juicity client.
    private const string PanelLink =
        "juicity://a0000000-0000-4000-8000-000000000001:dev%3Asecret%20x@relay.example.com:8443?allow_insecure=1&congestion_control=bbr&sni=relay.example.com#%E8%8A%82%E7%82%B9";

    [Test]
    public async Task ResolveConfig_PanelLink_ShouldReadEveryField()
    {
        var resolved = FmtHandler.ResolveConfig(PanelLink, out var msg);

        await resolved.Should().NotBeNull().Because(msg);
        await resolved!.ConfigType.Should().BeEqualTo(EConfigType.Juicity);
        await resolved.Address.Should().BeEqualTo("relay.example.com");
        await resolved.Port.Should().BeEqualTo(8443);
        await resolved.Username.Should().BeEqualTo("a0000000-0000-4000-8000-000000000001");
        await resolved.Password.Should().BeEqualTo("dev:secret x");
        await resolved.Sni.Should().BeEqualTo("relay.example.com");
        await resolved.GetAllowInsecure().Should().BeTrue();
        await resolved.GetProtocolExtra().CongestionControl.Should().BeEqualTo("bbr");
        await resolved.Remarks.Should().BeEqualTo("节点");
    }

    [Test]
    public async Task ResolveConfig_WithoutInsecureFlag_ShouldVerifyTheCertificate()
    {
        var resolved = FmtHandler.ResolveConfig(
            "juicity://a0000000-0000-4000-8000-000000000001:pw@relay.example.com:443?allow_insecure=0&congestion_control=cubic", out _);

        await resolved.Should().NotBeNull();
        await resolved!.GetAllowInsecure().Should().BeFalse();
        await resolved.GetProtocolExtra().CongestionControl.Should().BeEqualTo("cubic");
    }

    [Test]
    public async Task ToUri_ShouldRoundTripThroughResolve()
    {
        var original = FmtHandler.ResolveConfig(PanelLink, out _)!;

        var shared = FmtHandler.GetShareUri(original);
        var again = FmtHandler.ResolveConfig(shared!, out var msg);

        await again.Should().NotBeNull().Because($"{shared}: {msg}");
        await again!.Username.Should().BeEqualTo(original.Username);
        await again.Password.Should().BeEqualTo(original.Password);
        await again.Address.Should().BeEqualTo(original.Address);
        await again.Port.Should().BeEqualTo(original.Port);
        await again.Sni.Should().BeEqualTo(original.Sni);
        await again.GetAllowInsecure().Should().BeTrue();
        await again.GetProtocolExtra().CongestionControl.Should().BeEqualTo("bbr");
        await again.Remarks.Should().BeEqualTo(original.Remarks);
    }
}
