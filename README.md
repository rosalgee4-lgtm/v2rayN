# v2rayN

> [!NOTE]
> 这是 [2dust/v2rayN](https://github.com/2dust/v2rayN) 的自用分支，配合 [3x-ui 分支](https://github.com/rosalgee4-lgtm/3x-ui) 使用。版本号在上游版本后加一位（例如 `8.0.6.1`），从本仓库的 [Releases](https://github.com/rosalgee4-lgtm/v2rayN/releases) 下载。发布文件没有 GPG 签名。

## 本分支新增

| 协议 | 由谁运行 | 说明 |
|---|---|---|
| AnyTLS（TLS / REALITY） | sing-box | 上游已支持；面板生成的链接已实测可直接导入使用 |
| NaiveProxy | sing-box | 上游已支持；需要服务器有有效证书 |
| **Juicity** | juicity-client | 新增：`juicity://` 链接导入导出、添加/编辑窗口 |
| **Snell v1–v5**（含 http / tls 混淆） | mihomo | 新增：`snell://` 链接导入导出、添加/编辑窗口 |

- Juicity 和 Snell 节点由各自的内核监听本机端口，前面再由 Xray 或 sing-box（取自“自定义配置”的内核设置）接管入站、路由、TUN 和流量统计。
- 这两种节点不能放进策略组和链式代理，批量真连接测速也会跳过它们；Snell 仍可做 TCP 延迟测试。
- 发布的 zip 包为每个平台带上了 juicity-client（上游的内核包只在 Windows 带它）；mihomo 本来就在内核包里。

---

### A GUI client for Windows, Linux and macOS. Support [Xray](https://github.com/XTLS/Xray-core) and [sing-box](https://github.com/SagerNet/sing-box) and [others](https://github.com/2dust/v2rayN/wiki/List-of-supported-cores)

[![CodeFactor](https://www.codefactor.io/repository/github/2dust/v2rayn/badge)](https://www.codefactor.io/repository/github/2dust/v2rayn)
[![Release](https://img.shields.io/github/v/release/2dust/v2rayN?logo=github&label=Release)](https://github.com/2dust/v2rayN/releases)
[![Downloads](https://img.shields.io/github/downloads/2dust/v2rayN/latest/total?logo=github&label=Downloads)](https://github.com/2dust/v2rayN/releases)
[![Telegram](https://img.shields.io/badge/Telegram-Chat-26A5E4?logo=telegram)](https://t.me/v2rayn)
 
[![Windows](https://img.shields.io/badge/Windows-supported-0078D6?logo=windows)](https://github.com/2dust/v2rayN) 
[![Linux](https://img.shields.io/badge/Linux-supported-FCC624?logo=linux&logoColor=000)](https://github.com/2dust/v2rayN) 
[![macOS](https://img.shields.io/badge/macOS-supported-000000?logo=apple)](https://github.com/2dust/v2rayN) 
[![GPG Signed](https://img.shields.io/badge/GPG-signed-4B32C3?logo=gnuprivacyguard)](https://github.com/2dust/v2rayN)


---

## Download / 下载

Download the latest release here:

在这里下载最新版本：

[https://github.com/rosalgee4-lgtm/v2rayN/releases](https://github.com/rosalgee4-lgtm/v2rayN/releases)


> [!TIP]
> v2rayN is the desktop version. For the mobile version, please visit the v2rayNG \
> v2rayN 是电脑版，手机版请访问 v2rayNG
>
> https://github.com/2dust/v2rayNG

---

## Documentation / 使用文档

Read the Wiki for usage guides and configuration details.

请阅读 Wiki 获取使用说明和配置教程。

[https://github.com/2dust/v2rayN/wiki](https://github.com/2dust/v2rayN/wiki)

---

## Supported Platforms / 支持平台

| Platform / 平台 | x64 | x86 | arm64 |
| --- | --- | --- | --- |
| Windows | ✅ | ✅ | ✅ |
| Linux | ✅ | - | ✅ |
| macOS | ✅ | - | ✅ |

Minimum OS requirements: [Release files introduction](https://github.com/2dust/v2rayN/wiki/Release-files-introduction) / 最低系统要求：[发布文件介绍](https://github.com/2dust/v2rayN/wiki/Release-files-introduction)

---

## GPG Verification / GPG 签名校验

Release files are signed with GPG to verify authenticity and integrity, helping prevent mirror, ISP, or CDN hijacking.

发布文件已使用 GPG 签名，可用于校验文件真实性与完整性，预防镜像站、运营商或 CDN 劫持。

### Fingerprint / 公钥指纹

```text
7694 5E9F 3E9A 168F 8070 F195 805D 661C
134D FAF6 8903 C199 463C 31E5 AE90 3AE0
```

---

## Community / 社区

Telegram Group / Telegram 群组：

[https://t.me/v2rayN](https://t.me/v2rayN)

Telegram Channel / Telegram 频道：

[https://t.me/github_2dust](https://t.me/github_2dust)
