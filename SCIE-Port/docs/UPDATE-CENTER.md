# 游戏内更新

主菜单的「更新」按钮位于「连接服务器」旁边。有三个入口。

| 入口 | 更新方式 |
| --- | --- |
| 荒野探险家 | 从云天幻境查询高于当前版本、兼容当前 SCNET 的安装包。「更新并重启」下载并校验新包，备份原文件，再替换和重启。 |
| 其他模组 | 从已安装的 .netmod 中选一个模组，选择云天幻境或发行方的公开 GitHub 仓库，再选择版本。 |
| 游戏本体 | 查询 SCNET 或填写其他发布仓库。下载 APK 后检查包名、签名和 Android 版本号，再放到 Android 下载目录，由玩家打开文件并确认覆盖安装。 |

手动安装一次荒野探险家 1.15.5 即可接入云天幻境，后续 .netmod 可在游戏主菜单更新。房主和客户端须使用相同的模组版本。服务器按原生机制核对模组清单和资源。[网站模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)

## 发布约定

- 网站模组更新支持管理员上传标准 ZIP 格式的 .netmod。服务端读取包内标识、版本和 API，按原文件计算 SHA-256。安装包小于 24 MiB。荒野探险家的 PackageName 为 `SCIEPort`。
- 游戏读取同域 HTTPS 目录，对比模组标识和当前 SCNET API，并按预设路径下载。安装前验证大小、SHA-256 和包内标识。
- 使用外部 GitHub 发行源的其他模组，Release 标签以二至四段数字版本结尾，资产须提供 SHA-256。
- 游戏本体发布标签用 x年.月.日 或 x年.月.日.修订号，附带对应 Android 单体 APK。更新包必须与已安装游戏的应用 ID 及签名一致，Android versionCode 更高。系统安装器执行最终验签和安装确认。
- 预发布模组会标出。游戏本体只列正式发布。

## 文件与回退

更新器找到原生 ModsManager 报告的已安装路径，只替换相同 PackageName 的文件。临时包和最近的旧版本位于 NetMods 同级目录 SCIEPortUpdates。备份文件名为 PackageName.previous，加载器扫描目录内只有生效的版本。下载截断、哈希错误、版本回退或包身份不符都会在替换前失败。若新版自身无法启动，可退出游戏并用备份文件恢复原来的 .netmod 文件名和路径。

公开 x25.01.17 APK 的应用 ID 为 com.candy.survivalcraftAPI_Net_2_4。当前 GitHub 公开发布列表中的 x26.07.01.01 APK 使用 com.candy.survivalcraftAPI_Net_2_4_MP。其清单已从对应公开 APK 归档头读取，更新中心在下载这个已识别的版本前拦截包名不符。7723 渠道仍需由原渠道提供可覆盖的同签名新版 APK。升级游戏后，模组也需要对应新版 ABI。Android 7723 主菜单、重启、文件管理器和覆盖安装待实机验证。

## 验证命令

- 根目录及 SCIE-Port 的 Test-Environment.ps1，GameDir 指向 D:/Games/SCNET-x25.01.17。SCIE-Port 脚本可通过 FrameworkPathOverride 使用本机 Microsoft net472 引用程序集。
- dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17
- Windows PowerShell 执行 `SCIE-Port/scripts/Test-UpdateCenter.ps1 -GameDir D:/Games/SCNET-x25.01.17`，验证云天版本筛选、同域下载地址、哈希、包身份、替换及备份。`-CheckPublicFeeds` 另验证第三方 GitHub 发布源。
