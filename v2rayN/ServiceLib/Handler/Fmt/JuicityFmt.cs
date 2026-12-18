namespace ServiceLib.Handler.Fmt;

public class JuicityFmt : BaseFmt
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
            ConfigType = EConfigType.Juicity,
            Address = url.IdnHost,
            Port = url.Port,
            Remarks = url.GetComponents(UriComponents.Fragment, UriFormat.Unescaped),
        };
        // Split before decoding so a percent-encoded ':' inside the password survives.
        var userInfoParts = url.UserInfo.Split(':', 2);
        item.Username = Utils.UrlDecode(userInfoParts[0]);
        item.Password = userInfoParts.Length == 2 ? Utils.UrlDecode(userInfoParts[1]) : string.Empty;

        var query = Utils.ParseQueryString(url.Query);
        item.StreamSecurity = Global.StreamSecurity;
        item.Sni = GetQueryValue(query, "sni");
        if (GetQueryValue(query, "allow_insecure") == "1")
        {
            item.AllowInsecure = Global.StringTrue;
        }
        item.SetProtocolExtra(item.GetProtocolExtra() with
        {
            CongestionControl = GetQueryValue(query, "congestion_control").NullIfEmpty(),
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

        var dicQuery = new Dictionary<string, string>();
        if (item.Sni.IsNotEmpty())
        {
            dicQuery.Add("sni", Utils.UrlEncode(item.Sni));
        }
        dicQuery.Add("allow_insecure", item.GetAllowInsecure() ? "1" : "0");
        var congestion = item.GetProtocolExtra().CongestionControl;
        if (congestion.IsNotEmpty())
        {
            dicQuery.Add("congestion_control", congestion);
        }

        var query = "?" + string.Join("&", dicQuery.Select(x => x.Key + "=" + x.Value));
        var userInfo = $"{Utils.UrlEncode(item.Username ?? string.Empty)}:{Utils.UrlEncode(item.Password ?? string.Empty)}";
        return $"{Global.ProtocolShares[EConfigType.Juicity]}{userInfo}@{GetIpv6(item.Address)}:{item.Port}{query}{remark}";
    }
}
