# 1.15.3 游戏内更新

主菜单的「更新」按钮位于「连接服务器」旁边。有三个入口。

| 入口 | 更新方式 |
| --- | --- |
| 荒野探险家 | 查询本项目 GitHub Release，选择高于已安装版本的荒野探险家包。点击「更新并重启」后自动下载、替换并调用游戏原生重启。 |
| 其他模组 | 从本机已安装的 .netmod 选一个模组。使用其 GitHub 项目链接，或填写发行方的公开 GitHub 仓库。选择对应的发布文件后自动更新。 |
| 游戏本体 | 查询 SCNET 或填写其他发布仓库。下载 APK 后检查包名、签名和 Android 版本号，再放到 Android 下载目录，由玩家打开文件并确认覆盖安装。 |

首次使用需要安装含更新中心的荒野探险家。之后更新 .netmod 无需再走导入管理器。更新按钮在主菜单使用，联网后才请求发布源。房主和客户端更新后仍须使用相同的模组版本。服务器按原生机制核对模组清单和资源。

## 发布约定

- 荒野探险家 GitHub Release 标签为 wilderness-explorer-v版本号。按统一包约定使用中文文件名。也支持历史英文名 WildernessExplorer 和 GitHub 处理后只保留版本号的资产名。资产内 modinfo.json 的 PackageName 固定为 SCIEPort。
- 其他模组的 Release 标签以二至四段数字版本结尾，例如 v1.2.3 或 my-mod-v1.2.3。目标文件为 .netmod。包内 PackageName 与已安装值一致，Version 与标签版本一致，ApiVersion 为 1.42，ScVersion 为 2.4.10.6。当前支持标准 ZIP 容器。
- 游戏本体发布标签用 x年.月.日 或 x年.月.日.修订号，附带对应 Android 单体 APK。更新包必须与已安装游戏的应用 ID 及签名一致，Android versionCode 更高。系统安装器执行最终验签和安装确认。
- 发布源通过 HTTPS 读取 GitHub Release 元数据，要求资产具备 GitHub 提供的 SHA-256；下载只跟随 GitHub 官方资产域，并检查完整文件的大小和 SHA-256。预发布模组会标出。游戏本体只列正式发布。

## 文件与回退

更新器找到原生 ModsManager 报告的已安装路径，只替换相同 PackageName 的文件。临时包和最近的旧版本位于 NetMods 同级目录 SCIEPortUpdates。备份文件名为 PackageName.previous，加载器扫描目录内只有生效的版本。下载截断、哈希错误、版本回退或包身份不符都会在替换前失败。若新版自身无法启动，可退出游戏并用备份文件恢复原来的 .netmod 文件名和路径。

公开 x25.01.17 APK 的应用 ID 为 com.candy.survivalcraftAPI_Net_2_4。当前 GitHub 公开发布列表中的 x26.07.01.01 APK 使用 com.candy.survivalcraftAPI_Net_2_4_MP。其清单已从对应公开 APK 归档头读取，更新中心在下载这个已识别的版本前拦截包名不符。7723 渠道仍需由原渠道提供可覆盖的同签名新版 APK。升级游戏后，模组也需要对应新版 ABI。Android 7723 主菜单、重启、文件管理器和覆盖安装待实机验证。

## 验证命令

- 根目录及 SCIE-Port 的 Test-Environment.ps1，GameDir 指向 D:/Games/SCNET-x25.01.17。SCIE-Port 脚本可通过 FrameworkPathOverride 使用本机 Microsoft net472 引用程序集。
- dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17
- Windows PowerShell 执行 SCIE-Port/scripts/Test-UpdateCenter.ps1 -GameDir D:/Games/SCNET-x25.01.17 -CheckPublicFeeds。离线部分覆盖源与哈希筛选、错误包和 API、替换、备份及旁路模组文件。在线部分通过应用实际使用的传输读取发布元数据。
