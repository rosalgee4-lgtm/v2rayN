namespace ServiceLib.Handler.Fmt;

/// <summary>
/// snell://psk@host:port?version=&amp;obfs=&amp;obfs-host=&amp;udp= has no upstream standard; it is the
/// form subscription converters and 3x-ui emit.
/// </summary>
public class SnellFmt : BaseFmt
{
    public static ProfileItem? Resolve(string str, out string msg)
    {
        msg = ResUI.ConfigurationFormatIncorrect;

        var url = Utils.TryUri(str);
        if (url == null)
        {
            return null;
        }

        ProfileItem item = new()
        {
            ConfigType = EConfigType.Snell,
            Address = url.IdnHost,
            Port = url.Port,
            Remarks = url.GetComponents(UriComponents.Fragment, UriFormat.Unescaped),
            Password = Utils.UrlDecode(url.UserInfo),
        };

        var query = Utils.ParseQueryString(url.Query);
        var udp = GetQueryValue(query, "udp");
        item.SetProtocolExtra(item.GetProtocolExtra() with
        {
            SnellVersion = int.TryParse(GetQueryValue(query, "version"), out var version) ? version : null,
            SnellObfs = GetQueryValue(query, "obfs").NullIfEmpty(),
            SnellObfsHost = GetQueryValue(query, "obfs-host").NullIfEmpty(),
            SnellUdp = udp is "true" or "1" ? true : null,
        });

        return item;
    }

    public static string? ToUri(ProfileItem? item)
    {
        if (item == null)
        {
            return null;
        }

        var remark = string.Empty;
        if (item.Remarks.IsNotEmpty())
        {
            remark = "#" + Utils.UrlEncode(item.Remarks);
        }

        var extra = item.GetProtocolExtra();
        var dicQuery = new Dictionary<string, string>();
        if (extra.SnellVersion is > 0)
        {
            dicQuery.Add("version", extra.SnellVersion.Value.ToString());
        }
        if (extra.SnellObfs.IsNotEmpty())
        {
            dicQuery.Add("obfs", extra.SnellObfs);
            if (extra.SnellObfsHost.IsNotEmpty())
            {
                dicQuery.Add("obfs-host", Utils.UrlEncode(extra.SnellObfsHost));
            }
        }
        if (extra.SnellUdp == true)
        {
            dicQuery.Add("udp", "true");
        }

        var query = dicQuery.Count > 0 ? "?" + string.Join("&", dicQuery.Select(x => x.Key + "=" + x.Value)) : string.Empty;
        return $"{Global.ProtocolShares[EConfigType.Snell]}{Utils.UrlEncode(item.Password ?? string.Empty)}@{GetIpv6(item.Address)}:{item.Port}{query}{remark}";
    }
}
