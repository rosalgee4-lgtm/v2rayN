using ServiceLib.Tests.CoreConfig;

namespace ServiceLib.Tests.Handler;

public class ConfigHandlerExternalProtocolImportTests
{
    [Test]
    public async Task AddBatchServers_PanelJuicityAndSnellLinks_ShouldImportBoundToTheirCores()
    {
        var config = CoreConfigTestFactory.CreateConfig();
        CoreConfigTestFactory.BindAppManagerConfig(config);
        TestDatabase.Initialize();
        var subId = $"sub-external-{Guid.NewGuid():N}";
        await SQLiteHelper.Instance.ReplaceAsync(new SubItem { Id = subId, Remarks = "sub", Url = "http://127.0.0.1/sub" });
        const string links = """
            juicity://a0000000-0000-4000-8000-000000000001:pw@relay.example.com:443?allow_insecure=0&congestion_control=new_reno&sni=relay.example.com#j
            snell://psk@relay.example.com:8443?obfs=http&obfs-host=bing.com&udp=true&version=5#s
            """;

        var count = await ConfigDbHandler.AddBatchServers(links, subId, true);
        var profiles = await ConfigDbQuery.ProfileItems(subId) ?? [];

        await count.Should().BeEqualTo(2);
        var juicity = profiles.Single(p => p.ConfigType == EConfigType.Juicity);
        await juicity.CoreType.Should().BeEqualTo(ECoreType.juicity);
        await juicity.StreamSecurity.Should().BeEqualTo(Global.StreamSecurity);
        await juicity.GetProtocolExtra().CongestionControl.Should().BeEqualTo("new_reno");
        var snell = profiles.Single(p => p.ConfigType == EConfigType.Snell);
        await snell.CoreType.Should().BeEqualTo(ECoreType.mihomo);
        await snell.GetProtocolExtra().SnellVersion.Should().BeEqualTo(5);
        await snell.GetProtocolExtra().SnellObfsHost.Should().BeEqualTo("bing.com");
    }

    [Test]
    public async Task AddBatchServers_SnellWithAnUnknownObfsMode_ShouldBeSkipped()
    {
        var config = CoreConfigTestFactory.CreateConfig();
        CoreConfigTestFactory.BindAppManagerConfig(config);
        TestDatabase.Initialize();
        var subId = $"sub-external-{Guid.NewGuid():N}";
        await SQLiteHelper.Instance.ReplaceAsync(new SubItem { Id = subId, Remarks = "sub", Url = "http://127.0.0.1/sub" });

        await ConfigDbHandler.AddBatchServers("snell://psk@relay.example.com:8443?obfs=shadow-tls#s", subId, true);
        var profiles = await ConfigDbQuery.ProfileItems(subId) ?? [];

        await profiles.Should().BeEmpty();
    }
}
