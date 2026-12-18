namespace ServiceLib.Tests.Fmt;

public class SnellFmtTests
{
    // The link shapes 3x-ui's subscription service emits for a Snell client.
    [Test]
    public async Task ResolveConfig_PanelLinkWithObfs_ShouldReadEveryField()
    {
        var resolved = FmtHandler.ResolveConfig(
            "snell://dev%3Apsk@relay.example.com:8443?obfs=http&obfs-host=bing.com&udp=true&version=5#snell-node", out var msg);

        await resolved.Should().NotBeNull().Because(msg);
        await resolved!.ConfigType.Should().BeEqualTo(EConfigType.Snell);
        await resolved.Address.Should().BeEqualTo("relay.example.com");
        await resolved.Port.Should().BeEqualTo(8443);
        await resolved.Password.Should().BeEqualTo("dev:psk");
        var extra = resolved.GetProtocolExtra();
        await extra.SnellVersion.Should().BeEqualTo(5);
        await extra.SnellObfs.Should().BeEqualTo("http");
        await extra.SnellObfsHost.Should().BeEqualTo("bing.com");
        await extra.SnellUdp.Should().BeEqualTo(true);
        await resolved.Remarks.Should().BeEqualTo("snell-node");
    }

    [Test]
    public async Task ResolveConfig_WithoutUdp_ShouldLeaveUdpOff()
    {
        // The panel spells out udp only when it is on; converters read its absence as off.
        var resolved = FmtHandler.ResolveConfig("snell://psk@relay.example.com:8443?version=4", out _);

        await resolved.Should().NotBeNull();
        var extra = resolved!.GetProtocolExtra();
        await extra.SnellVersion.Should().BeEqualTo(4);
        await extra.SnellUdp.Should().BeNull();
        await extra.SnellObfs.Should().BeNull();
    }

    [Test]
    public async Task ToUri_ShouldRoundTripThroughResolve()
    {
        var original = FmtHandler.ResolveConfig(
            "snell://dev%3Apsk@[2001:db8::1]:8443?obfs=tls&obfs-host=bing.com&udp=true&version=4#s", out _)!;

        var shared = FmtHandler.GetShareUri(original);
        var again = FmtHandler.ResolveConfig(shared!, out var msg);

        await again.Should().NotBeNull().Because($"{shared}: {msg}");
        await again!.Address.Should().BeEqualTo("2001:db8::1");
        await again.Port.Should().BeEqualTo(8443);
        await again.Password.Should().BeEqualTo("dev:psk");
        await again.GetProtocolExtra().Should().BeEqualTo(original.GetProtocolExtra());
    }
}
