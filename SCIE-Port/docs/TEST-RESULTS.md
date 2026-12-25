# 测试结果

## 2026-12-25 · 1.27.0 圣诞套装与礼物

- 构建提交 `81cb0328f1bfb98333c27c2cefcffa43b6686cf5` 合并了另一工作副本的 1.26.0 主线 `2165e19` 和远端 `origin/codex/christmas-suit-and-gifts` 的 `c48ced3`。本地正在开发的创造飞行改动已还原到工作区，未纳入构建。
- 使用 .NET SDK 9.0.300、net472 1.0.3 引用程序集以及 `D:/Games/SCNET-x25.01.17`，分别执行根 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 和 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/christmas-1.27.0`，均退出 0，Release 编译 0 警告、0 错误。构建使用绝对输出路径。
- 圣诞专项 1,172 项通过。衣物原生合并测试覆盖 16 种混搭，雪橇验证浮空岛无雪降落及礼物货箱。浮空岛规则 3,140,810 项、杜阿特原生 270,557 项、物品栏规则 1,336 项、钓鱼规则 2,526 项通过。书柜、天工绘卷和内置云天书典一起通过统一构建检查。
- 固定名和版本副本逐字节相同，16,323,001 字节，SHA-256 `8cfd3e4d72b8638d5b4f4e8476bbdc8ec1bb82140ae648aac1d4312c09f6065a`。ZIP 327 条目通过 CRC，包含唯一 DLL，程序集 1.27.0.0，MVID `fae92b09-0ebe-4ce3-9d84-77b86383776b`。较 1.26.0 保留全部 314 个条目，新增 13 项圣诞资源。既有资源中 18 份文本仅行尾不同。
- PowerShell 直连首次超时。确认公开目录未变后，以同一管理员接口重试，于 `2026-12-25T11:58:31.584Z` 预发布。公开目录首项的版本、预发布标记、文件名、大小和摘要正确。[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates) · [1.27.0 完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.27.0/netmod) 回读 16,323,001 字节，与本地逐字节一致。
- 使用已验摘要的 1.26.0 公开包 DLL 调用 `ReleaseUpdates.FindCloudAssets`，以 API 1.42、游戏 2.4.10.6 读取实际公开目录，唯一发现 1.27.0.0，云端来源、预发布标记、文件名、大小、摘要和下载 URL 均匹配。
- Android 7723 实机触屏、穿戴渲染、彩带表现、旧世界读档和真实联机待验证。

## 2026-12-25 · 1.23.2.3 圣诞礼物、圣诞袜和拐杖糖（本地测试）

- 基于本地 `4cc7c52`，继承远端主线 `af6fb86` 以及可穿戴圣诞套装。核对本机工作副本、GitHub 主线和云天幻境，公开版 1.26.0 的后续源码尚不可用。保留空岛测试分支。只在新建测试世界试用，不可降级存档。[机制、模型和资源哈希](CHRISTMAS.md)
- 分别运行根目录和 SCIE-Port 的 `scripts/Test-Environment.ps1`。Windows Net_x25.01.17、2.4.0.0、API 1.42、net472，Survivalcraft.exe SHA-256 为 `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`。查到 260 个原生方块 ID，最大 263。核对目标程序集和当前模组的 842–844 均无重复。
- `Test-Christmas.ps1` 在目标程序集上检查原生 CSV、PNG、四个 DAE、BlockMesh、三个创造值、四面挂墙、空满交互框、拒绝覆盖、隔墙、连点、掉落和 224 动作 8 的序列化。图形句柄离线占位。另检查 2,932 个三角面，绕序与法线一致，UV 在范围内。1,000 次开盒涵盖三种苹果数量和全部 12 项随机池，每次都有一根拐杖糖。彩带触发一次、同时 8 组上限和到期清理通过。
- 本地模拟单机醒来补货、短睡打断、距离、未取更换、拆除满袜和同一轮九只袜子每帧最多四次写入，角色死亡中止剩余队列。模拟房主处理两名玩家的重叠睡眠及争领，仅发一件。普通客户端不自行开盒掉落或写入袜子。雪橇另抽 1,000 车，新增两件、套装和原贵重物品规则均保留。
- 实机待验证项包括 Android 7723 触屏放置、各分辨率点取、食用、彩带遮挡与帧率、满袜读档、断线重连、真实单机与房主和普通客户端的同步。未创建或修改玩家存档。
- Windows PowerShell 运行 `SCIE-Port/scripts/Build-NetMod.ps1 -Configuration Release -OutputDir E:\Survivalcraft2\SCIE-Port\artifacts\holiday\release`。DOTNET_ROLL_FORWARD=Major，SCNET_TEST_JSON_DLL 指向本机同指纹的 Newtonsoft.Json.dll。前两次整包回归分别在雪橇和动物测试输出通过后返回异常退出码，单独复测均通过。用独立 Windows PowerShell、标准模块路径、COMPlus_gcConcurrent=0、DOTNET_PROCESSOR_COUNT=4 从头重跑，未跳过检查。完整构建、动物、雪橇、圣诞专项进程均退出 0，专项 1,172 项通过，6 个新增资源与源文件一致。
- 固定名与版本副本逐字节相同，16,021,559 字节，SHA-256 `6C7AEA71FB35E36DF67ACE02C2DD0D2A03563AB9522F6FDFF2A56C7E4E32BCC5`。315 个条目 CRC 通过。唯一 DLL 为 SCIEPort 1.23.2.3，与构建输出相同。复查五分类、书柜、钓鱼、圣诞套装和云天书典资源及原生测试。
- 构建对应源码提交 `d02de1d533e3f87f5ea2071773960143d990613b`。交付前再次核对，GitHub main 仍为 `af6fb86`，云天幻境公开目录仍为 1.26.0（16,151,529 字节，目录 SHA-256 `66074c82a23eed03187098d1b1e1dcda77b4af6997affa525fcdf5cf5043018c`）。本地包基线较旧，未上传或覆盖云端，无本版公开下载地址，未执行云端回读和前版发现。未推送源码。

## 2026-12-25 · 1.23.2.2 圣诞老人套装（本地测试）

- 基线为本地及 GitHub 主线 `af6fb86` 的 1.23.2，空岛测试分支 `faf4620` 保留在原分支。公开目录最新为 1.26.0，当前可访问的主线缺少新版源码，未上传、未触发云端更新发现验证。测试包仅限新世界，不可覆盖新版存档。[套装与资源哈希](SANTA-SUIT.md)
- 运行根目录和 SCIE-Port 的 `scripts/Test-Environment.ps1`。Windows Net_x25.01.17、2.4.0.0、API 1.42、net472 目标指纹与 ABI 已确认。原生方块常量 260 项，最大 263。复用 203，原生衣物未占用 204–207。
- `SCIE-Port/scripts/Test-SantaVisit.ps1` 调用 `Test-SantaSuit.ps1`。目标 `CombineClo`、衣物加载、缺失项补登、四个创造值、原生穿脱、同层互斥、带损耗的 16 种混搭与全脱、四组男女模型骨架校准、8 个分组和 4 个图标的 BlockMesh 构建与重置均通过。PNG 使用原生解码，图形设备句柄离线占位。另查 3,368 个三角面无退化、法线绕序一致、UV 在界内。1,000 次抽取每辆新雪橇有一件，四种均出现，保留 8–12 格、两组贵重物资与大奖分布检查。
- 单机与主机沿用原货箱生成和持久化，普通玩家通过原 224 号包取礼。已有货箱不重抽。离线检查已确认，真实单机、主机、普通客户端、Android 7723 触屏、旋转预览、动态穿插、第一人称和读档待验证。
- 初次编译使用的 NuGet 引用路径不存在，改用已安装的 .NET Framework 4.7.2 目标包。首次完整构建发现新增 Santa 主题与既有 PixelFX 快照不同，按天工绘卷先例仅剔除确切新增行后比对原哈希。再次构建时游戏目录的 JSON 依赖被 Windows 来源标记阻止加载，按仓库测试入口指定本机同字节依赖。未改游戏目录。
- 完整 Release 构建退出 0。物品栏纯规则 1,336 项、目标 API 633 项、四圣兽、PixelFX、书柜、钓鱼、天工绘卷、内置云天书典与统一包校验已通过。测试引用与游戏目录的 Newtonsoft.Json.dll 均为 SHA-256 `E1E27AF7B07EEEDF5CE71A9255F0422816A6FC5849A483C6714E1B472044FA9D`。

```powershell
$env:DOTNET_ROLL_FORWARD = 'Major'
$env:SCNET_TEST_JSON_DLL = 'D:\VS2022\Common7\Tools\Newtonsoft.Json.dll'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -Configuration Release -OutputDir E:\Survivalcraft2\SCIE-Port\artifacts\santa-suit\release
```

构建源码对应本地提交 `fa374b2`。统一包与版本副本逐字节一致，15,929,999 字节、309 个条目，SHA-256 `08E13C890CB7315794FFA86DD6DDEB9F916107D5761B2C503C417BB36EDA38C9`。唯一 DLL 为 SCIEPort 1.23.2.2，MVID `aa4413cb-a167-4885-862d-10a00205f9e6`。压缩包 CRC、七份新增资源哈希及包内 DLL 与两次独立编译产物逐字节核验通过。

2026-12-25 再次核对[云天幻境公开目录](https://wxhappylife.top/digital-study/api/game-mods/v1/releases?packageName=SCIEPort)，最新预发布为 1.26.0，目录标注 16,151,529 字节、SHA-256 `66074c82a23eed03187098d1b1e1dcda77b4af6997affa525fcdf5cf5043018c`。该信息仅用于版本比对。圣诞套装测试包没有云端下载地址。

## 1.26.0 · 浮空主岛

- 从本地 main 的 57a023c 开发，已包含 origin/main 的 af6fb86。相邻 Surviveft2 不是 Git 工作副本。Windows Net_x25.01.17 游戏目录 D:/Games/SCNET-x25.01.17。用户目录 .dotnet 的 SDK 9.0.300、DOTNET_ROLL_FORWARD=Major、NuGet 1.0.3 的 net472 FrameworkPathOverride，SCNET_GAME_DIR 指向游戏目录。根和 SCIE-Port 各自的 scripts/Test-Environment.ps1 -GameDir 指定上述目录均通过。
- 在 SCIE-Port 下运行 dotnet run --project tests/SCIEPort.Scenery.Tests -c Release，3,140,810 项通过。48 座不同主岛逐个核对坡道、植物支撑、雪橇净空、旧岛尺寸与神器种子。发现入口中线可能长菇，已保留通道并回归。
- 执行 dotnet build src/SCIEPort/SCIEPort.csproj -c Release -o "$out/probe"，0 警告、0 错误。$out 为 artifacts/sky-1.26.0 的绝对路径。用 powershell.exe -NoProfile -ExecutionPolicy Bypass -File 运行脚本，-GameDir 指定游戏目录，-AssemblyPath 指定 "$out/probe/SCIEPort.dll"。Test-Scenery.ps1 118,829 项通过，含区块边界、同种子分块顺序、现有固体保护、加载时取消、11,264 格上限、注入第 256 格后异常并逐格恢复光照与内容、客户端与虚无世界隔离。Test-TidePalace.ps1 -MiracleOnly 的 293 项通过，覆盖已保存区块沿用旧岛和持久化新岛逐格恢复。
- Test-Wildlife.ps1 的 276 项通过。Local、Server 在内存场景中实际调用雷羽鹰 Update，遮挡取消、失高脱战、预警后俯冲、原生 AttackBody 一次及拉升通过，记录钩子在实际扣血前拦截。Client 不发出飞行指令。Test-SantaVisit.ps1 合并目标数据库并检查三种实体，实际测试云绒草地 7×5 支撑、无雪降落、航线、缺角拒降、地面雪地规则及原雪橇座位/礼物回归。
- 未启动玩家世界。完整自然刷新周期、飞行手感、渲染效果、真实联机、Android 7723 设备性能与旧世界迁移待验证。
- 在构建提交 `61b9fe6b6a8834af1e9b407c59c54c5a1471bc1f` 从仓库根执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir "$out"`，退出 0。程序集 1.26.0.0，MVID `120c475c-94f4-412b-adbc-3be3c31a1e35`。天工绘卷 4,060,072 项、杜阿特原生 270,557 项、书典目标 36,113 项、物品栏 807 项、钓鱼 2,526 项，书柜和原五分类回归通过。两个安装包逐字节相同。与 1.25.1 公开包对比，原 307 项中仅 DLL 和 modinfo.json 改动，新增 7 份空岛资源，均与源码一致，314 项无重名，只有一份 DLL。
- 额外使用目标 TerrainContentsGenerator24 和 PlantTerrainGenerator 的大陆模式隔离场景，种子 SkyIsland（108794），在临时内存世界跑完 25 区块四阶段。岛心 (-260,168,-788)，名义直径 65，单一神器陈列器 (-260,170,-793)，一处奇迹方块，三处动物刷新候选均通过净空检查。两次采样使用独立 Release 探测 DLL 与正式构建 DLL，岛内 47,260 个非空气体素的坐标和内容编号记录逐字节相同，CSV SHA-256 为 `697683ca65ee88b9b6d3a9e2006f7474bab8bf17080b578aa4e29272aa8204ce`。本地勘察图 SkyIsland.html 首屏、岛面/晶洞/岛底切换、滑条和选点已在 Edge 无头模式检查。
- 2026-12-21 16:08:28 UTC，经仓库 scripts/Publish-WildernessExplorerRelease.ps1 -Direct 管理员发布至[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。[1.26.0 预发布版](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.26.0/netmod) 大小 16,151,529 字节，SHA-256 为 `66074c82a23eed03187098d1b1e1dcda77b4af6997affa525fcdf5cf5043018c`。公开目录首项版本、预发布标记、长度与摘要正确。独立完整下载与本地安装包逐字节一致，ZIP 复验通过。以已核验的 1.25.1 公开包中实际 DLL 调用 ReleaseUpdates.FindCloudAssets，传入公开目录、1.25.1.0、API 1.42 及 2.4.10.6，首项返回 1.26.0.0，云端来源、预发布、长度、摘要及下载地址均吻合。

## 2026-12-21 · 1.25.1 杜阿特照明、地形与战后返回

- 继承本地 main 的 1.25.0 `f5e6198`，远端 main `af6fb86` 已包含在当前历史。相邻 Surviveft2 目录没有 Git 工作副本。目标 Windows Net_x25.01.17、SDK 9.0.300，设置用户级 DOTNET_ROOT、DOTNET_ROLL_FORWARD=Major、NuGet 1.0.3 的 net472 FrameworkPathOverride。运行根目录和 SCIE-Port 各自的 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17`，环境、哈希、ABI 通过。输出目录为 SCIE-Port/artifacts/duat-1.25.1 的绝对路径。
- 设置 SCNET_GAME_DIR 为上述目录，执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -o "$out/probe"`，0 警告、0 错误。用 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File` 分别执行 SCIE-Port/scripts 下的 Test-Duat.ps1 和 Test-TidePalace.ps1，参数为 `-GameDir $game -AssemblyPath "$out/probe/SCIEPort.dll"`。杜阿特 270,557 项、墓室与首领 1,252 项通过。
- 将天光设为 0，实际调用目标 TerrainUpdater 的 GenerateChunkSunLightAndHeight、GenerateChunkLightSources、PropagateLight，覆盖 25 区块内竞技场 3,236 个可站立位置。旧 1.25.0 DLL 在新增光照断言处按预期失败，视线层平均 1.02，1,688 格为 0。新版脚下及视线层最低均为 8，视线层平均 10.27、全黑 0 格，满值为 15。无 GPU 画面测量。
- 隔离工程检查完整封闭外壳、64 个玩家落点、首领与两处阿米特落点。模拟 600 处旧地形差异，先扫描后分批修改，首批 512 格。第二批写前插入冲突，触发异常后取消并撤销首批，外来方块保留。移除冲突后再次修复通过。
- Windows 原生画布复现向不存在的子控件调用 Remove 抛出 InvalidOperationException。新版在 360×740、640×360、960×540、1280×720、2340×1080 检查首次挂载、重挂、原生命中与边界。Local 和 Server 均从半血入场，击败首领后等待拾取，通过原生 WidgetInput 触控模拟点击「返回现世」，验证回原位、清零速度、解除会话。胜利存档在玩家列表为空时保留，玩家加载后回原位且心脏仅一颗。Client 隔离回放验证提交后下一帧、重复 Commit、进出场 Finish 丢失、恢复战斗和过期胜利消息。
- 在本地 main 的 `6ff5fc639e1a7ee7f90a3e14d4aefb6d19335053` 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir "$out"`。退出 0，程序集 1.25.1.0，MVID `73842480-169c-4294-a4af-591454a1d573`。杜阿特规则 587 项、原生 270,557 项、墓室与首领 1,252 项、金字塔 18,454 项、天工绘卷 4,060,066 项、钓鱼 2,526 项、物品栏 807 项、书典目标 36,106 项通过，保留书柜与五分类。
- 补充隔离回放使用 1.25.0 公开包对应 DLL 导出的 256,000 格原布局和本次 Release 构建。在 Local 和 Server 分别按旧布局填充 25 个区块，模拟区块就绪。实际修改 1,817 格，4 批完成。除战斗中的称心台状态外，全部内容和 DATA 与新布局一致。战斗高度的可玩区域没有新增碰撞。两次均通关并回原位。
- 固定名和版本名安装包逐字节相同。ZIP 完整性、程序集和资源校验通过。与 1.25.0 对比保留全部 307 个条目，仅 `modinfo.json`、`SCIEPort.dll`、`Assets/Blocks/Duat.csv` 有变化，包内仅一个 DLL。
- 2026-12-21 14:48:24 UTC 通过 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 以管理员身份发布至[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。[1.25.1 预发布版](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.25.1/netmod) 共 16,012,230 字节，SHA-256 为 `a1bda935c8d658b118271442c88afbb8e08ed59753d44c9d4db2b07c2a750e29`。公开目录首项的版本、预发布标记、大小和摘要正确，独立完整下载逐字节一致。
- 从已核对公开摘要的 1.25.0 原包提取 DLL，调用 `ReleaseUpdates.FindCloudAssets`，传入公开目录、版本 1.25.0.0、API 1.42 和游戏 2.4.10.6。首项为 1.25.1.0，云端来源、预发布标记、大小、摘要、下载地址全部一致。
- Android 7723、实际触控与画面、旧世界加载耗时、真实多人网络与跨设备同步待验证。测试未访问玩家主存档。源码和发行记录仅在本地 main 提交，未推送 GitHub。

## 2026-12-20 · 1.25.0 杜阿特的神话级阿米特

- 以当前 main 快进纳入同仓主线截至 `daaee10` 的六个提交，保留 1.24.5–1.24.7 落地、光效、拾取与返回按钮。另一工作副本的未提交飞行功能保持原样。
- Windows Net_x25.01.17，SDK 9.0.300，net472。运行根及 SCIE-Port 的 `scripts/Test-Environment.ps1 -GameDir $game`，`dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -o "$out/probe"` 和 `SCIE-Port/scripts/Test-TidePalace.ps1 -GameDir $game -AssemblyPath "$out/probe/SCIEPort.dll"`。两套环境、ABI、编译和 1,127 项墓室及首领原生检查通过。
- Local、Server 隔离工程使用原生 ProjectNet 编号分配、真实 XDB 和按种子生成的 25 个区块。51% 不引魂，50% 进入，传送后生成一只。验证 43 格外共同索敌、切换第二名参与者、忽略死亡或离场者、无害模式、友伤、冥魂弹穿过阿米特、审判印过滤、两种 10% 限伤、原生模型咬合到 Miner.Hit 实扣血。Client 不自主选敌。保存并恢复会话绑定现有实体，先杀阿米特不补刷，团灭再战重置，首领先死清理阿米特并留下 1 颗心脏与手动返回状态。
- 原生头骨变换和绘制批次检查正面两眼 204 个顶点、转头定位、脉动、减闪固定、背向、不可见和死亡熄灭。载入原生中文语言包和字体度量，在 360×740、640×360、960×540、1280×720、2340×1080 检查独立血量、名称、边界、预留控件、非交互与释放。无窗口测试不含实际 GPU 出图或播放音频。
- 完整回归先后发现旧的 PixelFX 收服豁免检查只认阿努比斯、静态数据库未登记四足模型父模板。已要求双首领精确豁免且伤害保持 75 / 110，按目标原生数据库补录 `FourLeggedModel`。单独将其 GUID 末位改错的临时样本仍被拒绝。
- 在本地 main 的 `d8ab7755307299572eb0b251c3c58a432289778f` 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir "$out"`，其中 `$out` 为仓库内 `SCIE-Port/artifacts/ammit` 的绝对路径。退出 0，SCIEPort 1.25.0.0，MVID `b87fc05f-f8ed-4fdc-b761-18729670fcf5`。杜阿特规则 587 项、杜阿特原生 270,556 项、金字塔固定目标 18,454 项、墓室和首领 1,127 项、PixelFX 1,196 项通过。原生导入阿米特 7 骨骼、2,450 个三角形。
- 固定名和版本名安装包字节一致，ZIP 完整性通过，307 个条目，只有一个 `SCIEPort.dll`。对照与公开摘要一致的 1.24.7，保留 304 个原有条目，仅新增 Ammit.xdb、Ammit.dae、Ammit.png。旧条目中 10 个 CSV / XDB 仅换行有差异，另有 DLL 和 modinfo.json 更新。已回归书柜、五分类、钓鱼、天工绘卷及云天书典，书典目标测试 36,106 项通过，包内资源与 DLL 校验通过。
- 2026-12-20 04:43:08 UTC 使用管理员身份通过 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。[荒野探险家 1.25.0 预发布版](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.25.0/netmod) 共 16,011,013 字节，SHA-256 为 `b8484a794005412808f4170dbc02d7463da4a7d59aedefb65ee28a9d3daffc33`。回读公开目录并重新完整下载，与构建产物逐字节一致。
- 从 1.24.7 原包提取程序集，调用 `ReleaseUpdates.FindCloudAssets` 解析公开目录，使用版本 1.24.7.0、API 1.42、游戏 2.4.10.6。首项为 1.25.0.0，云端来源、预发布标志、大小、摘要和下载地址均一致。
- Android 7723、新旧世界实机、触屏、发光观感与真实多人同步待验证。源码与发行记录仅在本地 main 提交，未推送 GitHub。

## 2026-12-20 · 1.24.7 修复胜利提示与返回按钮不显示

- 问题：1.24.6 实测战胜阿努比斯后未显示「恭喜战胜阿努比斯」提示与「返回现世」按钮。本版针对可能原因做四层加固：
  1. `DuatOverlay` 父画布由 `gui.m_componentPlayer.GuiWidget` 改为与 `AnubisHud`、`DeathRidingHud` 一致的 `gui.ControlsContainerWidget`，`ActualSize` 无效时回退 `1280×720`；避免在 Android 进入错误显示/命中层级。
  2. `UpdateDuatOverlay` 在权威端（`duat.Victory && duat.Phase == InDuat` 且本地参与者存活在杜阿特内）或客户端（`duatClientVictory && duatClientPhase == InDuat`）时每帧确保 `PresentVictory` 存在，若缺失/模式错误/已被释放则立即重建，保证界面不会因一次展示表丢失而永久隐藏。
  3. `UpdateDuatCombat` 在 `InDuat` 阶段遇到 `BossRemoved` 或 `FindBoss == null` 时不再走 `StartReturning(false)` 静默返回，一律进入 `EnterDuatVictory`，避免战斗阶段首领被移除却无提示直接退出。
  4. `EnterDuatVictory` 对陨落点记录、掉落捕获、祭坛 Done、掉落生成加 try/catch，异常也继续展示胜利提示；新增 `[SCIEPort:Duat] Victory ... loot stack(s) dropped inside Duat at X,Z; localPrompt=N`、`Victory prompt visible; client=...`、跳过参与者与手动退出日志。
- 版本保持 `DuatPackage` 号 221 / 新增 `KindExit=8`、方块号与存档键不变；1.24.6 的技能特效、战利品落杜阿特、1.24.5 自动清除修复/昏暗光照/红眼及更早内容全部保留。
- 构建隔离说明：主工作区当时存在另一任务的未提交改动（CreativeFlight/Gungnir 等），其中 `SubsystemCreativeFlight.cs` 编译未通过；按多 Agent 规则原样保留未纳入本版。本版在独立 git worktree 检出精确提交 `8778628fe1efd7f4d1e7c135e69a586e4e5850db`，仅复制仓库忽略的授权 `SCIE-Port/upstream` 资产后完整构建。
- Windows 验证：`Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 退出 0；`Build-NetMod.ps1 -GameDir -Configuration Release` 退出 0，全部工程 0 警告 0 错误；杜阿特规则 587 项、原生探针 270,538 项、金字塔固定目标 18,454 项、守卫 892 项与其余回归全部通过；包 304 条目、资源与 XDB 校验通过。
- 构建源码提交 `8778628fe1efd7f4d1e7c135e69a586e4e5850db`。程序集 1.24.7.0，MVID `cd1f85f4-190c-4594-bdb6-08c0d9aec24b`。统一包与版本副本相同：15,932,343 字节，304 条目，SHA-256 `f98c1c2d49812e917c78444b31a715b4cf0dac5ffecdf4914e08b7e16209e201`。
- 以管理员身份预发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)（preview=true，publishedAt `2026-12-19T19:39:29.603Z`）。公开清单文件名/大小/摘要一致；[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.7/netmod)回读 15,932,343 字节、SHA-256 一致，304 个 ZIP 条目逐项摘要一致。下载线上 1.24.6 DLL 调用 `ReleaseUpdates.FindCloudAssets(feed, "SCIEPort", 1.24.6.0, "1.42", "2.4.10.6")` 唯一发现 1.24.7.0 预发布，摘要/大小一致、Preview=True、下载地址正确。
- 待验证：Android 7723 实机安装 1.24.7 后战胜阿努比斯是否显示顶部恭喜横幅与「返回现世」按钮、触屏点击是否返回、战利品是否可拾取；若仍异常，请提供 `[SCIEPort:Duat]` 日志中的 `Victory`/`Victory prompt visible` 行；真实联机、技能特效观感仍待实测。当前不宣称手机或真实联机兼容。源码仅本地提交，未推送 GitHub。

## 2026-12-20 · 1.24.6 阿努比斯技能特效与胜利手动退出

- 战胜不再自动返回：`DuatSession` 增加 `Victory / VictoryAnnounced / ExitRequested / LootPointSet / LootAt`；首领死亡或移除且已捕获掉落时进入 `EnterDuatVictory`，保持 `InDuat` 阶段并解除输入锁，`UpdateDuatVictoryHold` 仅处理离场/死亡剔除与玩家手动 `ExitRequested`，不会在全员离开前触发返回；`StartReturning` 仅在手动退出或兼容旧存档返回时启动既有握手。
- 战利品在杜阿特内掉落：`RecordDuatLootPoint` 在 `ForgetBossDuat` / `EnterDuatVictory` 记录首领死亡躯体经 `ClampToArena` 后的位置（兜底北侧祭坛前），`SpawnDuatLoot` 在 `LootPointSet` 为真时直接生成到杜阿特内；`StartReturning`/`UpdateDuatReturning` 重复调用因 `LootSpawned` 不再重复生成；存档恢复/强制回滚仍使用 `BossOrigin` 兜底。
- 提示与手动退出：`DuatOverlay` 增加持久顶部半透明横幅「恭喜战胜阿努比斯 / 审判终结 · 阿努比斯已陨落 / 拾取战利品后，点击按钮返回现世」与 `BevelledButtonWidget` 触屏按钮「返回现世」（等待期间「正在返回现世…」禁用），不遮挡主要视野与操作；新增 `PresentReturn=2` 全屏「魂归现世」过渡。本地点击直接置 `ExitRequested`；远端客户端发送新增 `DuatPackage.KindExit=8`（PhaseInDuat，玩家当前合法坐标），2 秒未收到返回 Prepare 可重试；服务端 `Handle` 允许 Ready/Ack/Exit，`ProcessDuatClientReplies` 校验胜利态与阶段后置 `ExitRequested`。`KindVictory` 在胜利保持态保持 `PhaseInDuat` 不锁输入，收到返回 Prepare 后切 `PresentReturn` 并进入既有握手。
- 技能特效（仅表现层）：`SubsystemAnubis.Visuals` 新增加色批次、地面加色盘、摄像机朝向光晕盘与光线带；狂暴地环与上升余烬、蓄力法杖光核/双环/聚拢碎晶/瞄准魂线、审判印外环/刻度/内圈/警示光柱/落点预警、命中扩散双环/地闪/天光、魂弹拖尾光珠与狂暴变红。分段、碎晶、光柱、拖尾光珠按 `Quality` 0–2 分档，保持 52 格可见与原有伤害、冷却、判定及网络协议。
- Windows 验证：`.NET SDK 9.0.300`、net472 1.0.3 参考程序集、`DOTNET_ROLL_FORWARD=Major`、`SCNET_GAME_DIR=D:/Games/SCNET-x25.01.17`。`Test-Environment.ps1 -GameDir` 退出 0；`Build-NetMod.ps1 -GameDir -Configuration Release` 退出 0，全部工程 0 警告 0 错误。杜阿特规则 587 项、杜阿特原生 270,538 项、金字塔固定目标 18,454 项、金字塔守卫 892 项及其余全部回归通过；包内 304 条目、资源匹配与 XDB 校验通过。
- 构建源码提交 `01f0341dacf93a120f6a6b4f708b2a66dc8f436e`。程序集 1.24.6.0，MVID `45e4cb40-a0c1-4896-ad4c-2bdf54382a0d`。统一包与版本副本逐字节相同：15,931,800 字节，304 条目，SHA-256 `0782358ed0529fac9a7d521d49009bf44fa124f58e55459c5613400a354f7d71`。
- 以管理员身份预发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)（preview=true，publishedAt `2026-12-19T19:12:37.494Z`）。公开清单 1.24.6 预发布，文件名/大小/摘要一致；[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.6/netmod)回读 15,931,800 字节、SHA-256 一致，304 个 ZIP 条目逐项摘要一致。下载线上 1.24.5 包内 DLL 调用 `ReleaseUpdates.FindCloudAssets(feed, "SCIEPort", 1.24.5.0, "1.42", "2.4.10.6")` 唯一发现 1.24.6.0 预发布，大小 15,931,800、摘要一致、Preview=True、下载地址正确。
- 待验证：Android 7723 手机上战胜后是否停留在杜阿特、心/战利品是否可见可拾取、顶部横幅与「返回现世」按钮触屏命中及不遮挡原生按键、点击后返回原位；新技能特效在低/中/高画质下的观感与帧率；真实联机中主机与客户端胜利提示、客户端退出请求以及返回握手。当前不宣称手机或真实联机兼容。源码仅本地提交，未推送 GitHub。

## 2026-12-20 · 1.24.5 杜阿特自动退出修复、昏暗光照、红眼与金字塔巡守合并

- 合并另一主线 1.24.4 的 `97f2a92`（金字塔巡守/创造开棺/旧墓室火盆与木乃伊补充）与 `bc7413d`（1.24.4 发布记录），保留本工作副本对杜阿特自动退出、昏暗可见光照与联机握手的未提交修复，并新增阿努比斯红色脉动发光眼睛。
- 杜阿特约 3 秒退出根因（强证据推断，待实机日志确认）：`Anubis.xdb` 继承 `AICreature`，原版 `ComponentSpawn.AutoDespawn=True`；反编译 `SubsystemSpawn.DespawnChunks` 每 2 秒清距离所有玩家 XZ 超过 52 格的自动清除实体，`Despawn()` 约 2 秒后移除首领触发 `ForgetBossDuat` 返回。修复：`Anubis.xdb` 新增独立 GUID 的 `Spawn` 成员覆盖 `AutoDespawn=False`（参数 GUID `76cc44b0-38ae-47f1-b4e0-35942a79b46c`，避免原版模板 GUID 重复冲突），`ComponentAnubisChase.OnEntityAdded` 再次强制关闭以覆盖旧存档及旧模板实体。
- 杜阿特光照：`DuatLightBlock` 发光 `{9,6,7,8}`、`DuatScaleBlock` 9 部件 `{1,3,4,2,3,3,12,10,13}`；`DuatLayout` 地面间隔 8 格符纹嵌灯与天平座前 3 灯、四壁 y=18 柔光；雾色 `Color(32,24,48)` 混合 0.84。联机握手：Loading/Returning 的 Prepare 每 2 秒重发、Commit 每 1.5 秒重发，客户端同计划复用租约、重复 Commit 重发 Ack、返回以服务端原点为准、Victory 锁输入。
- 红色发光眼睛：`SubsystemAnubis.Visuals` 以 `ComponentAnubisModel` 头部骨骼绝对矩阵乘以相机逆视图矩阵，在头骨局部 (±0.196, 0.242, 0.248) 用加色批次绘制三层摄像机朝向光晕盘（外层暗红 0.24、内层朱红 0.115、核心暖红 0.05），随呼吸脉动，半血狂暴时尺寸 1.32 倍且闪烁更快；仅表现层，不改模型、贴图、碰撞、伤害与网络协议。
- Windows 验证：`.NET SDK 9.0.300`、net472 1.0.3 参考程序集、`DOTNET_ROLL_FORWARD=Major`、`SCNET_GAME_DIR=D:/Games/SCNET-x25.01.17`。`Test-Environment.ps1 -GameDir` 通过；`Build-NetMod.ps1 -GameDir -Configuration Release` 退出 0，全部工程 0 警告 0 错误。杜阿特规则 585 项、杜阿特原生 270,538 项、金字塔固定目标 18,454 项、金字塔守卫 892 项（含 Local/Server 创造开棺、旧墓室木乃伊补充与火盆循环）全部通过，其余既有回归保持通过；包内 304 条目与 XDB/资源校验通过。
- 构建源码提交 `bbd3b8a73e0920a6c035bef04af89ae7675b61d2`（父提交 `bc7413d`，已完整包含 `97f2a92` 与 `04f572d` 历史）。程序集 1.24.5.0，MVID `2d4ac465-c8c7-432e-a96c-4dacdf516bba`。统一包与版本副本逐字节相同，15,928,822 字节，304 个条目，SHA-256 `1a40c48c02b067fb8a97b3ee15aaf9e1807bd805ec48255c88b4540cd2dfe58a`。
- 以管理员身份预发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)（preview=true）。公开清单 SCIEPort 1.24.5 预发布，文件名/大小/摘要一致；[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.5/netmod)回读 15,928,822 字节、SHA-256 一致，304 个 ZIP 条目逐项摘要一致。下载线上 1.24.4 包内 DLL 调用 `ReleaseUpdates.FindCloudAssets(feed, "SCIEPort", 1.24.4.0, "1.42", "2.4.10.6")`，结果为唯一一项 1.24.5.0 预发布，名称、地址、大小 15,928,822、摘要与本地一致。
- 待验证：Android 7723 手机实际加载后阿努比斯不再约 3 秒消失、杜阿特昏暗但天平/景物可辨的实际观感、红眼在实机与不同画质下的亮度、真实联机所有玩家拉入/握手重试与返回；若仍出现 3 秒退出，请提供设备日志中的 `[SCIEPort:Duat]` 行。当前不宣称手机或真实联机兼容。

## 2026-12-20 · 1.24.4 金字塔巡守与开棺

- Windows 使用 .NET SDK 9.0.300、net472 1.0.3 参考程序集与 `DOTNET_ROLL_FORWARD=Major`。运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir $game`，再运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir $game -Configuration Release -OutputDir $out`。`$game` 为 Net_x25.01.17，`$out` 为 `SCIE-Port/artifacts/tomb1244`。根环境、移植工程环境、ABI、完整构建与包校验全部通过。金字塔 18,454 项、守卫 892 项、杜阿特规则 585 项、杜阿特原生 270,538 项通过。另核验书柜、五分类、钓鱼、天工绘卷、云天书典与统一包。
- 在 Windows Net_x25.01.17 的单机和主机隔离工程加载实际 GameProject、XDB 与墓室 CSV，由 SubsystemBlockBehaviors 解析编号 886 与 1023，通过 ComponentMiner.Raycast 和 Interact 触发真实交互。覆盖创造触屏事件、原生与补查去重、隔墙拒绝、区块未就绪、旧切片位缺失和 234 主机请求。五具石棺各生成 1 名法老和 8 只木乃伊。
- 回归专门保留 25 个生成区块并清空遗址行和火盆索引，不重发 OnBlockGenerated。对照同一场景，1.24.3 发布 DLL 在 Local 和 Server 均为入口 0 只、棺盖 DATA9、伏兵 0、火盆变化 0 次。1.24.4 在两种角色均为入口 5 只、棺盖 DATA137、伏兵 9。首次对照中随后 27 秒火盆分别变化 4 次和 6 次，时间随机。另检查 60 秒补充预算、开棺中途保存重载、再次开启不重复、普通客户端不改状态。此故障条件可复现三种现象，无法据此确定用户存档中的具体原因。
- 原生探针运行于无界面隔离工程。Android 7723 手机、玩家原存档、实际光效和真实联机待验证。
- 构建源码提交 `97f2a9258b09e8d1fd1b6514d22714745174f4df`，继承同仓主线 `04f572d` 的杜阿特修复和 GitHub main `af6fb86`。程序集 1.24.4.0，MVID `a499a399-8d1c-47e2-bfa5-230484405cf5`。统一包与版本副本逐字节相同，15,927,742 字节，304 个条目，SHA-256 `87d0732c0b4150de4c994ed1fdbc58662d5ffcf2abb6fa44b1500632993d5e9b`。与 1.24.3 在忽略文本换行差异后仅 SCIEPort.dll 和 modinfo.json 有内容变化。
- 以管理员身份通过 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。公开清单 SCIEPort 1.24.4、preview=true，大小和摘要一致。[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.4/netmod)与本地安装包逐字节相同，全部 ZIP 条目校验通过。载入 1.24.3 发布包中的 DLL 调用 `ReleaseUpdates.FindCloudAssets`，传入公开清单、1.24.3.0、API 1.42、SC 2.4.10.6，首项为 1.24.4 预发布，地址、大小、SHA-256 匹配。

## 2026-12-20 · 1.24.3 杜阿特引魂触发修复

- 用户实测 1.24.2 新建世界、手机单机时，阿努比斯半血完全没有反应。代码复核确认：旧实现只在 `Fight()` 且 `Target != null` 时检查半血，进入后立即把 `enraged` 置真且只调用一次 `TryOpenDuat`；远程/范围伤害未建立目标、或首次尝试失败后，首领降到半血也不会再尝试引魂，表现为完全无反应。另有旧会话锚点判定仅认新带、取消引魂后 `DuatOpened` 残留的问题。
- 修改：权威端在 `ComponentAnubisChase.Update` 每帧检查 `Fraction <= 0.5`，进入狂暴并每秒调用 `TryOpenDuat` 直到成功；无活动会话时清理首领残留 `DuatOpened`；取消引魂后 10 秒冷却再重试；`TryOpenDuat` 对非权威端、非敌意模式、首领不可用、方块缺失、无存活参与者、区块租约失败分原因节流记录日志，打开与开始加载记录锚点；`IsPlayerInDuat`、`SameDuatRealm`、天空混合与战斗内判定统一按当前会话锚点并识别新旧两个保留带。
- Windows 完整构建：`SCIE-Port/scripts/Test-Environment.ps1` 与 `SCIE-Port/scripts/Build-NetMod.ps1 -Configuration Release` 全部通过，0 警告、0 错误；杜阿特纯规则 585 项通过，原生探针 270,538 项通过，其余既有回归（墓室、守卫、绘卷、模型、生态、家居、书典等）保持通过。
- 构建源码提交 `1664d13acbd5d47c0a8451f3ce014bafc072ddad`。程序集 1.24.3.0，MVID `d717d9f5-f741-42d4-b853-d9d184e95c01`。统一包 15,925,108 字节，304 个条目，SHA-256 `a7dc4a084fe7da08efc7e9210eb80126b148defefb3160ab6df5fa243399f7ba`。
- 以管理员身份预发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)（preview=true）；公开目录 1.24.3 元数据一致且保留 1.24.2/1.24.1 条目，[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.3/netmod)回读 15,925,108 字节、SHA-256 及全部 304 个 ZIP 条目校验通过。用线上 1.24.2 原包 DLL 实测 `FindCloudAssets` 唯一发现 1.24.3 预发布，名称、地址、大小、摘要匹配。
- 待验证：Android 7723 实机新建世界半血引魂是否正常拉入、落地移动与帧率、旧 1.24.1/1.24.2 存档兼容及真实联机。若仍不触发，需要设备日志中的 `[SCIEPort:Duat] Trigger unavailable` / `Opened` / `Loading` / `Cancelled` 行定位具体拒绝原因与装载阶段。

## 2026-12-20 · 1.24.2 杜阿特流畅度修复

- 问题定位：旧锚点位于远东 3,800,000–3,990,000，float 最小步进为 0.25 格，角色、镜头与碰撞呈四分之一格跳变（用户反馈落地后移动发涩掉帧）；同时原生相机固定以 64 格内容半径分配区块，5×5 口袋外的野外区块在走动时持续生成，且杜阿特区块先完整跑过原生 Pass1–4 再覆盖布局。
- 修改：新锚点带改为 180,000–200,000（16 对齐、种子确定，float 步进 0.015625 格），`ValidAnchor` 与 `DuatTerrain` 同时接受 1.24.1 旧远东锚点进行中会话；围绕口袋保留 15×15 区块（相对锚点区块 -5..9，240×240 格）全空气隔离带，完整覆盖相机内容窗口；`PlantTerrainGenerator` 在 Pass1 拦截并清零口袋及隔离带，Pass2/Pass3 跳过，Pass4 口袋直接写入杜阿特布局、隔离带直接返回，不再执行原生地形、地质、金字塔、海底宫殿、植物、自然奇观与云瀑清理。方块号 827–834、221 号包、46 格租约与存档键均未改动。
- 在 Windows 使用 .NET SDK 9.0.300、net472 参考程序集、`DOTNET_ROLL_FORWARD=Major`。运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 与 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release`，环境、ABI、XDB、模型、加载器、权限与包校验全部通过，0 警告、0 错误。
- 杜阿特纯规则测试增至 585 项通过（新增低精度锚点带、旧远东锚点兼容、隔离带 -5..9 边界与相机窗口覆盖检查）；原生探针 270,538 项通过；`Test-Duat.ps1` 图集/CSV/包内资源哈希通过。1.24.0 金字塔 18,454 项、守卫 865 项、绘卷、模型、生态、家居、物品栏、建造与书典等既有检查保持通过。
- 构建源码提交 `31cf463977bd66c8a746f64b8de0716f470500d5`。程序集 1.24.2.0，MVID `b63a1215-a8c7-4a1d-9e42-97f427487418`。统一包与版本副本逐字节相同，15,924,223 字节，304 个条目，SHA-256 `6652eee0b4db625a56968c88279f496d46b0f9f9b463ab9bcadfd57eb2345679`。
- 2026-12-20 以管理员身份发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)，因 Android 7723 与真实联机未实测，按预发布发布（preview=true）。公开目录返回 SCIEPort 1.24.2、文件名 `荒野探险家-1.24.2.netmod`、大小 15,924,223、摘要一致且 1.24.1 历史条目保留；[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.2/netmod)回读 15,924,223 字节，SHA-256 与全部 304 个 ZIP 条目逐项校验通过。使用线上 1.24.1 原包 `SCIEPort.dll` 调用 `ReleaseUpdates.FindCloudAssets`（公开清单、1.24.1.0、API 1.42、SC 2.4.10.6），唯一目标为 1.24.2 预发布，名称、地址、长度、摘要均匹配。
- 尚待验证：Android 7723 新锚点落地移动手感与帧率、旧 1.24.1 进行中远东会话兼容与下一次引魂切换新锚点、真实联机引魂/返回同步及 7723 实机触屏。Windows 与离线夹具通过不代表手机或真实联机兼容。

## 2026-12-20 · 1.24.1 杜阿特与法老墓室

- 在 Windows 使用 .NET SDK 9.0.300、net472 参考程序集、`DOTNET_ROLL_FORWARD=Major`。运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 与 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release`，环境、ABI、XDB、模型、加载器、权限与包校验全部通过，0 警告、0 错误。
- 杜阿特纯规则测试 525 项通过（锚点、5×5 区块边界、体积、降落槽、边界钳制、协议序号、黑幕时间线、天平尺寸）。原生探针 270,538 项通过：在目标 Net_x25.01.17 程序集上确认 827–834 八个方块的 CSV 注册、无创造值、不可编辑/不可放置/无掉落、槽位、发光与碰撞；完整 80×80×40 布局的密封、净空、冥河、芦苇、时门、称心台及巨型天平构件计数（基座 54、立柱 7、横梁 13、吊链 12、秤盘 18、心脏/羽毛/支点各 1）；存档 GUID 键校验与往返。`Test-Duat.ps1` 确认 512×512 图集关键槽位、透明槽底、CSV 类顺序及安装包内 `Assets/Blocks/Duat.csv`、`Assets/Textures/Duat.png` 哈希与源码一致。完整保留 1.24.0 的金字塔 18,454 项、守卫 865 项、木乃伊/火盆/石像/神器陈列与阿努比斯跨物种选敌探针。
- 构建前发现原定索引冲突并修正：865–872 已被既有方块占用，改用闲置的 827–834；255 号包超出原生 `PackageManager` 255 项数组且 237 已被天工绘卷预留，改用闲置的 221。客户端预载中心改到杜阿特 5×5 区块中心（租约半径 46 格），加载超时 25 秒，准备阶段剔除死亡或离线参与者，并在读档恢复时重置未传送首领的一次性标记。
- 按多代理主线保留规则，先快进整合同仓另一工作副本已发布 1.24.0 的提交 `fafdd2b`、`f4be280`（法老墓室），再在其上合入杜阿特并统一升至 1.24.1；阿努比斯组件冲突按保留跨物种选敌与杜阿特同界过滤合并。对应构建源码提交 `d627a5bb881718f45f64dfec13b774af950de5a5`，程序集 1.24.1.0，MVID `f949e8ae-6dbe-4a1c-9cf0-ed768e830442`。统一包与版本副本逐字节相同，15,923,602 字节，304 个条目（新增 `Assets/Blocks/Duat.csv`、`Assets/Textures/Duat.png`），SHA-256 `e003ab44124ac2dc3f4f3c7aab773457d55b80614bc07cc5e93eb83277ccc92e`。
- 2026-12-20 以管理员身份发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)，因 Android 7723 与真实联机未实测，按预发布发布（preview=true）。本机无 PowerShell 7，按 `scripts/Publish-WildernessExplorerRelease.ps1` 相同接口与直接连接完成管理员登录、上传与公开回读。公开目录返回 SCIEPort 1.24.1、文件名 `荒野探险家-1.24.1.netmod`、大小 15,923,602 与摘要一致，1.24.0 历史条目保留。[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.1/netmod)回读 15,923,602 字节，SHA-256 与全部 304 个 ZIP 条目校验通过。使用已核验的 1.24.0 原包 `SCIEPort.dll` 调用 `ReleaseUpdates.FindCloudAssets`，传入公开清单、1.24.0.0、API 1.42 与 SC 2.4.10.6，唯一目标为 1.24.1 预发布，名称、地址、长度和 SHA-256 均匹配。
- 尚待验证：Android 7723 触屏、全屏文字与天平观感、旧存档 80×80 区域有界重写耗时、真实多人房间的引魂/返回同步与回原位位置、单人及联机实战节奏与掉落；Windows 与离线夹具通过不代表手机或真实联机兼容。

## 2026-12-19 · 1.24.0 法老墓室

- 在 Windows 使用 .NET SDK 9.0.300、net472 1.0.3 参考程序集与 `DOTNET_ROLL_FORWARD=Major`。依次运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir $game` 和 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir $game -Configuration Release -OutputDir $out`。其中 `$game` 指向 Net_x25.01.17，`$out` 为 `SCIE-Port/artifacts/tomb1240`。根环境、移植工程环境和 ABI、完整编译、回归与包校验通过。金字塔 18,454 项，守卫 865 项，另验证 20 件装饰模型、书典、书柜、五分类、钓鱼、裂界星门和手电筒。
- Windows Net_x25.01.17 原生探针覆盖创造模式超过 5 格开棺、同棺相邻部件、遮挡拒绝、短时重复交互和 234 号主机请求。单机与主机模拟各开启 5 具石棺，各生成 5 名法老和 40 只木乃伊。只加载终点区块时，悬浮陈列器可领取一件神器，取走不补发。
- 检查 12 处常驻木乃伊、火盆熄灭和复燃、区块卸载、石像受阻及转化、阿努比斯对不同生物的选敌和两种技能，普通客户端不自行改写墓室。原生测试使用隔离世界与无界面模型，Android 7723 触屏、光照观感、完整游戏流程和真实联机待验证。
- 对应构建源码提交 `fafdd2b9ed2dedaaf61aaef5db3594bfa5ecfb36`，继承 GitHub main 与同仓副本主线 `af6fb86`。程序集 1.24.0.0，MVID `f21bb8d3-72be-4929-8111-5dc71a28e556`。统一包与版本副本均为 15,852,906 字节，SHA-256 `2ef1f050b2d1e5c685cd3db9b45f662ea9563cb304d4b18609882f29829782be`。与 1.23.2 的 302 个条目同名，忽略文本换行差异后仅 SCIEPort.dll、modinfo.json、Assets/Blocks/Pyramid.csv 有内容变化。
- 以管理员身份通过 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 发布至[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。公开目录返回 SCIEPort 1.24.0、preview=true，大小与摘要吻合。[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.24.0/netmod)与本地包逐字节相同，全部 ZIP 条目校验通过。使用已核验的 1.23.2 原包 DLL 调用 `ReleaseUpdates.FindCloudAssets`，传入公开清单、1.23.2.0、API 1.42 与 SC 2.4.10.6，首项为 1.24.0 预发布，地址、长度和 SHA-256 均匹配。

## 2026-12-19 · 1.23.2 阿努比斯战斗修复

- 使用 net472 1.0.3 参考程序集设置 `FrameworkPathOverride`、`DOTNET_ROLL_FORWARD=Major`，运行 `Build-NetMod.ps1`，949 行日志、0 错误，环境、ABI、XDB、模型、PixelFX、绘卷、家居、钓鱼与包校验全部通过。构建前修正两处校验：`Test-Database.ps1` 补入原生 StareBehavior/LookAroundBehavior 模板 GUID；`GuidCompatibilityProbe` 的兼容 shim 调用数由 5 更新为 9（新增裂界星门个人路线读取）。
- 程序集 1.23.2.0，MVID `071727ff-564b-4043-adab-2264adeb2273`。统一包与版本副本逐字节相同，15,850,974 字节，302 个条目，SHA-256 `8819a89f9cb0a85bf16576ee7f33b50a5fe412b098c71db940bee4e134e5cff5`。
- 构建源码提交 `aad4ff4`，包含 1.23.1 裂界星门、1.23.2 阿努比斯修复与手电筒 32 格照明；代码与其后的文档修正一并纳入本次发布。
- 2026-12-19 以管理员身份发布到云天幻境[模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)，本版为正式版。公开目录 1.23.2 的 preview=false、大小与 SHA-256 一致；[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.23.2/netmod)回读一致。
- 单机与联机的创造模式敌对、受击反击、36 格追击、血条显示与半血阶段、手电筒 32 格照明、Android 7723 触屏与真实联机待验证。[首领记录](ANUBIS.md)

## 2026-12-19 · 1.23.1 裂界星门

- 与 1.23.2 同一构建与发布（见上）。星门注册与持久化 208 项、传送权威/超时/清理/重复触发 30 项规则检查通过；Codex 原生权限与存储检查、PixelFX 1,195 项保留检查通过。
- 单人、主机和普通客户端的首次选点、60 秒内重复使用、读档重连、独立重选、删门与加载回退待验证。Android 7723 触屏面板、画质/减闪表现与真实联机待验证。[星门记录](SHARED-VOID-PORTALS.md)

## 2026-12-19 · 1.23.0 阿努比斯

- Windows Net_x25.01.17、2.4.0.0、API 1.42、net472。程序集指纹与本机目标一致。根目录和 SCIE-Port 的 Test-Environment.ps1 通过。SDK 9.0.300 编译 Release 为 0 警告、0 错误。
- Test-WildlifeAssets.py 与 Test-Wildlife.ps1 经目标 Engine 实际导入 Anubis 6 骨骼/6 网格/2,742 三角面、AnubisHeart 1 骨骼/1 网格；异物生成器、心脏分类与 262 项原生数据库/行为/容量检查通过。22 种生物待机动作在 Local/Server/Client 各得 19 条非头部轨迹。
- 使用 net472 1.0.3 参考程序集设置 FrameworkPathOverride、DOTNET_ROLL_FORWARD=Major，运行 Build-NetMod.ps1，948 行日志无失败项，环境、ABI、XDB、模型、PixelFX、绘卷、家居、钓鱼与包校验全部通过。
- 程序集 1.23.0.0，MVID d887654d-c8fb-444b-933e-36893522b052。统一包与版本副本逐字节相同，15,845,425 字节，302 个条目，SHA-256 1ba202ee7788182201b3a32abde807d215b3ecd5cc2b4e03d90791d06250f251。
- 构建源码提交 ac84cd7。2026-12-19 以管理员身份发布到云天幻境模组更新，本版为正式版。公开目录和完整下载回读的版本、文件名、大小、SHA-256 均一致，旧版可发现 1.23.0。单机的自然刷新、技能命中、半血阶段、普通和着火掉落、主机权威、普通客户端接收、Android 7723 触屏与多分辨率血条均待验证。[首领规则](ANUBIS.md)

## 2026-12-19 · 1.22.11 法老石棺与守卫

- Windows `Net_x25.01.17`、2.4.0.0、API 1.42、net472。[程序集指纹](../../docs/PROJECT-REPAIR-2026-12-12.md)与本机目标一致。根目录和 SCIE-Port 的 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 均通过。SDK 9.0.300 编译 Release 为 0 警告、0 错误。
- `SCIE-Port/scripts/Test-TidePalace.ps1` 金字塔 18,442 项、守卫与装饰 789 项通过。在内存中加载原生模板和实际墓室布局，Local 种子 68251 和 Server 种子 -7798 各开五具大型石棺，各得五名法老和四十只木乃伊。覆盖隔墙拒绝、非根格、234 号远程请求、缺失切片、占位、净空、重复开合、跨楼层暂停、中途存读进度、清场后读档和旧墓室。Client 不生成、不主动选敌。
- 经原生 `IUpdateable` 与行为选择器确认低血量主动追击、同类阵营、受击反击、隔墙、无害模式、逐个生物类别选敌和目标死亡切换。检验近战免伤、免击退和免眩晕，非玩家定身、三跳诅咒、双目标裁决与光环归还。无头测试没有加载原生撞击音效，出现 `Audio/Impacts/Body` 警告。Android 7723 实际开盖、密集战斗表现和真实多人房间同步待验证。[专项](PYRAMID-GUARDIANS-1.5.0.md)

- 构建提交 `beb9464ccb28efa98683619bbd592597d4153159`，包含本机 1.22.10、远端 main 的 `b4155ec` 和另一工作副本 main 的 `2287275`。使用 net472 1.0.3 参考程序集设置 `FrameworkPathOverride`，设置 `DOTNET_ROLL_FORWARD=Major` 和外部测试曲 `SCIE_PIANO_MP3`，运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17` 完整构建及包校验通过。含绘卷 4,060,055 项、物品栏 807 项、家居 911 项、钢琴 542 项、钓鱼规则 2,526 项及内置书典检查。
- 程序集 1.22.11.0。统一包与版本副本逐字节相同，15,698,785 字节，SHA-256 `267f6619fc38eeba665726653a06776b66eeb0a40d8d5cb64063eb116b3c268b`。与已核验的 1.22.10 比较，298 个条目仅 `SCIEPort.dll`、`modinfo.json` 和 `Assets/Database/PyramidGuardians.xdb` 变化。书柜、五分类、钓鱼、书典及内嵌 DEX 保留。
- 使用 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 以管理员身份发布到云天幻境[模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。公开目录中 1.22.11 的预发布标记、文件名、大小和 SHA-256 均一致。[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.11/netmod)与本地安装包逐字节一致。用 1.22.10 包内 `ReleaseUpdates.FindCloudAssets` 读取公开目录，唯一更新目标为 1.22.11，预发布标记、URL、大小及摘要均匹配。源码和记录本地提交，未推送。

## 2026-12-19 · 1.22.10 合成闪退

- Windows `Net_x25.01.17`、2.4.0.0、API 1.42、net472。[目标指纹](../../docs/PROJECT-REPAIR-2026-12-12.md)一致。根目录与 SCIE-Port 的 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。SDK 9.0.300 编译 Release 为 0 警告、0 错误。
- 对照包为下文已核验的 1.22.9。原生合成组件放入一根木棍即在 `TransformRecipe` 越界。替换为修复后的 DLL 后，背包和工作台各测五种物品，每种连续取出两次，扣料与清空均正确，随后可正常合成竹材。模组提供的 20 张配方均通过原生匹配检查。[复现及配方布局](CRAFTING-CRASH-FIX-1.22.10.md)
- 构建提交 `609509f2283f87a8249a1ec4e97cf9d33e9cd653`，包含远端 main 当时的 `b4155ec` 和另一工作副本 main 的 `2287275`。使用 NuGet net472 1.0.3 参考程序集设置 `FrameworkPathOverride`，设置 `DOTNET_ROLL_FORWARD=Major` 和外部测试曲 `SCIE_PIANO_MP3`。执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17`，Release 全量构建及包校验通过。绘卷 4,060,055 项，物品栏 807 项，家居 911 项，钢琴 542 项，钓鱼规则 2,526 项，书典离线 627 项、目标测试 36,079 项。
- 另用原生 `CraftingRecipesManager.Initialize` 加载目标游戏合成表和程序化配方，共 601 张。1.22.9 同样复现越界。最终 1.22.10 包在 Local、Server、Client 离线模式下分别验证两种网格及镜像、五种修复配方、竹材、原版工作台、木棍，以及多放一份材料后移除恢复结果。只有 Server 将结果槽加入同步队列。没有启动多人房间或读写玩家存档。
- 公开 Android 静态快照 `Survivalcraft.dll` SHA-256 为 `3520162afb8dccc51dd32a2fe22114d0325dd55d270b4b922aabf16a4aa4429b`。核对 `ComponentCraftingTable`、`CraftingRecipesManager` 的行宽、空槽和匹配逻辑，与 Windows 目标一致。7723 实机触屏合成、游戏内下载重启及真实联机同步待验证。
- 程序集 1.22.10.0。两份统一包逐字节一致，15,697,342 字节，SHA-256 `8e59023b69f8cbebca43df117af7dc6f5d98de3ade33e6c393d056e7de5b0191`。与 1.22.9 比较，298 个条目中仅 `SCIEPort.dll` 和 `modinfo.json` 变化。书柜、五分类、钓鱼、内置书典及 DEX 均保留。
- 使用 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 以管理员身份发布至云天幻境[模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。核对公开目录的版本、预发布标记、文件名、大小与 SHA-256，[完整下载 1.22.10](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.10/netmod) 与本地包逐字节一致。用 1.22.9 包内的 `ReleaseUpdates.FindCloudAssets` 读取公开目录，唯一更新目标为 1.22.10，预发布标记、下载地址、大小与摘要均正确。未推送源码。

## 2026-12-19 · 1.22.9 生物待机动作与近期优化整合

- 构建源码提交 `a61b71b`，整合提交 `0a86178`，包含完整构建的钓鱼原生探针修正。Windows `Net_x25.01.17`、2.4.0.0、API 1.42、net472 的环境检查、Release 编译、全量回归与安装包校验通过。待机动作由统一歪头改为参数化动画，原生夹具在 Local、Server、Client 三种模式各通过 19 种互不相同的非头部轨迹。
- 厨师友好与睡眠、金字塔机关、火山地形、触屏技能布局和 PixelFX 既有检查保留。Stormhammer 机制保留清单的来源哈希随本轮实际改动同步更新，保护校验未被跳过。
- 统一包 15,735,550 字节，SHA-256 `56f58e0f76ba83f990727119bd1d3d046202896dbbd3482198a0c70fcd090ec9`，`荒野探险家.netmod` 与 `荒野探险家-1.22.9.netmod` 字节一致。与公开 1.22.7 比较共 298 个条目，新增 `Assets/Textures/ArtifactSkills.png`，变化 `Chef.xdb`、`Creatures.xdb`、`PyramidGuardians.xdb`、`Yeti.xdb`、`modinfo.json` 和 `SCIEPort.dll`，书柜、五分类、钓鱼、书典和内嵌 DEX 保留。
- 通过管理员身份发布到云天幻境[模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)的 [1.22.9 预发布](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.9/netmod)。公开目录的版本、预发布标记、大小和 SHA-256 一致，完整下载逐字节与本机包相同。
- 加载已核验的 1.22.7 包内程序集执行 `ReleaseUpdates.FindCloudAssets`，公开目录唯一升级目标为 1.22.9，下载地址一致。1.22.8 的厨师与睡眠改动并入本版，未单独发布。Android 7723 实机动作表现、触屏与真实联机房间待验证。

## 2026-12-19 · 1.22.8 厨师友好行为与作息

- Windows `Net_x25.01.17`，2.4.0.0、API 1.42、net472。根目录和 SCIE-Port 的 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过，[目标指纹](../../docs/PROJECT-REPAIR-2026-12-12.md)一致。GitHub main 的 `a81c84b` 与另一工作副本 main 的 `2287275` 均为本轮起点 `23ea82f` 的祖先。工作区原有火山说明、骨龙设计及导出工具改动独立保留。
- SDK 9.0.300、net472 1.0.3 参考程序集，设 `FrameworkPathOverride`、`DOTNET_ROLL_FORWARD=Major`。先运行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -p:NuGetAudit=false -o artifacts/chef228/build`，0 警告、0 错误。执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Chef.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath artifacts/chef228/build/SCIEPort.dll` 通过。
- 在游戏原生数据库合并后的模板上，挑战模式距玩家一格，旧四格半径下 `ScoreTarget` 大于零，更新后的昼夜半径均为零且评分为零。单机和主机调用 `NetInjure` 验证受玩家攻击后醒来且没有追击目标，另测 `OnMinerHit` 误击玩家时命中率与攻击力清零。近身非玩家攻击仍能触发自卫，低血量不还击。普通客户端不启动战斗、不改计时和库存，保留收到的睡姿。
- 直接驱动厨师工作组件和六骨模型的 `Update`、`Animate`，检查躯干角度和离地高度。整块、半砖、灶旁入睡，受击后 4 秒仍清醒、6 秒后可再睡。检查着火、入水、相邻明火、半砖避险路径、地面高差和天亮起身。30 秒工作进度过夜保留，再工作 30 秒只出一份菜。保留旧存档找灶、拆灶换位、配方和满库存检查。
- 用外部 MP3 样本执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17`。完整 Release 构建和包内校验通过。天工绘卷 4,060,055 项，书典离线 627 项、目标 36,072 项，物品栏 807 项，钓鱼 2,526 项，家居 911 项，钢琴 542 项。与已核验的 1.22.7 比较，297 个条目仅 `SCIEPort.dll`、`modinfo.json` 和 `Assets/Database/Chef.xdb` 变化。书柜、五分类、书典及内嵌 DEX 保留。
- 使用与下方 1.22.7 相同指纹的公开 Android 程序集快照，Cecil 静态解析厨师模块及 `SCIEPortLoader.OnMinerHit` 在 Engine、Survivalcraft、EntitySystem 上的 243 个不同方法及字段引用，均可解析。未使用玩家存档。Android 7723 的实机姿势、触屏交互、睡眠中存读档、主机与普通玩家同房测试仍待验证。[厨师说明](CHEF.md)

## 2026-12-14 · 1.22.7 联机钢琴旁听

- 构建源码提交 `e1d58798b6c70514e35b9852ac187473ab849333`。通过 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 发布至云天幻境[模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。公开目录已核对 1.22.7 预发布标记、大小与 SHA-256。[公开下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.7/netmod) 完整回读后与本机包逐字节相同。加载已核验的 1.22.6 包内程序集，运行 `ReleaseUpdates.FindCloudAssets`，公开目录唯一升级目标为 1.22.7，下载地址一致。实际游戏内下载安装待验证。
- Release 完整构建通过。程序集 1.22.7.0。统一包与版本包逐字节一致，14,761,464 字节，SHA-256 `7952d7e6994324a77fff2ce3b60cb2c37b18cf847a4789b0abf8ce360608a564`。与已核对哈希的 1.22.6 对比，297 个条目仅 SCIEPort.dll、modinfo.json、THIRD-PARTY-NOTICES.md 变化。书柜、五分类、钓鱼和书典保留，内嵌 DEX 字节匹配，未打包导入歌曲。

- Windows `Net_x25.01.17`、2.4.0.0、API 1.42、net472。根目录及 SCIE-Port 的 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。Windows 指纹同[目标记录](../../docs/PROJECT-REPAIR-2026-12-12.md)。远端 main 的 a81c84b 和另一工作副本 main 的 2287275 均为本轮起点 e2288d9 的祖先。未推送源码。
- 设 `SCIE_PIANO_MP3` 为外部样本，使用 JDK 17 运行 `python SCIE-Port/scripts/Build-CodexPicker.py --tools artifacts/piano226/tools --output artifacts/piano227/rebuild`，52 项 JVM 检查通过，含起播跳转、立体声合并和采样率转换。Test-CodexPicker.py 核对 7 个原创类、入口、源码及 DEX，21,244 字节，SHA-256 `4c051a954cc35faa8060a67822b122616573245f31a3843f1e429fed95b2be51`。
- 正式构建命令为 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17`。SDK 9.0.300、net472 1.0.3 参考程序集、DOTNET_ROLL_FORWARD=Major。钢琴座位、地形、动作和旁听 542 项，家居 911 项。单机及联机各跑 8 种控件尺寸，含 320×240、360×640 至 1560×720 的按钮命中、标题、键盘与切换。天工绘卷 4,060,055 项，书典离线 627 项、目标 36,072 项，物品栏 807 项、钓鱼 2,526 项。
- 原生离线夹具中单机无声音包。房主弹奏只发给近处客户端，也能接收普通玩家的琴键。普通玩家通过主机转发，旁听端只接受服务端消息。核对 223 三种长度、238 原布局、和弦、共享关闭、音频播放对象、暂停、继续、离座、距离衰减、重复序号、错误连接、过期座位、异常数据、限流与环形缓冲。未访问玩家存档。
- 用外部 MP3（2,819,336 字节，MCI 报告 70,484 毫秒）静音运行 Windows 本机播放器和发送端，按播放进度把实际 223 消息写入原生压缩流并反序列化到旁听 PCM。初次发现冷启动跳过前三段，放宽至 480 毫秒缓冲并在自然曲终排空后，正式 DLL 复测收到 881 段、共 70.48 秒。与 FFmpeg 解码的 24 kHz 单声道参考在第 0、10、20、30、40、50、60、68 秒各取两秒对齐，偏移均为 940 个采样，相关系数 0.9884–0.9953。此为波形比较，不代表网络延迟。另测暂停、继续、自听、恢复共享、停止，三次中断均收到停播，期间自听保持本机播放。原文件和本地测试副本哈希相同。
- 附加回环测试使用本机游戏 LiteNetLib.dll 和正式 SCIEPort.dll。演奏端、转发端、接收端分别绑定 127.0.0.1 临时端口。将 881 个实际音频帧按每批 1–3 帧写入 441 批 ReliableOrdered 消息，经转发端读包、验证、重写后，接收端按顺序逐帧比较并解码，881 帧一致，零回声。回环测试加速发送，不模拟公网时延。琴座授权和玩家距离由上面的游戏夹具独立验证。
- 公开 Android 静态快照 Engine.dll SHA-256 `8811109fda2ef14aaa97de537a686a355f32784996181c5a9fe9416ecbf314a7`、Survivalcraft.dll `3520162afb8dccc51dd32a2fe22114d0325dd55d270b4b922aabf16a4aa4429b`。Test-CodexPickerAndroid.ps1 核对 17 项 JNI 与 Activity 签名。Cecil 核对钢琴、家居子系统及 AndroidBookPicker 的 660 个外部字段和方法引用，658 个可解析，另两个为仅 Windows 的 Media Foundation 解码器调用的 Marshal.Copy(IntPtr, short[], int, int) 和 ReleaseComObject。Android 走独立 Java 解码分支。Android 7723 的选曲、MediaCodec、实际扬声器、网络抖动、跨设备与真实多人房间均待验证。[说明与验收清单](PIANO.md)

## 2026-12-14 · 1.22.6 两格钢琴与 MP3

- 构建源码提交 `241bb29493df3e69a1aa67b7d353383955002953`。已通过 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 发布至云天幻境[模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。[1.22.6 预发布下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.6/netmod) 的公开目录版本、预发布标记、字节数和 SHA-256 均匹配。再从公开地址完整下载，逐字节与本机包相同。读取已验哈希的 1.22.5 包内程序集，调用 `ReleaseUpdates.FindCloudAssets` 筛选实际公开目录，唯一升级目标为 1.22.6。未实测游戏内下载安装。
- Release 全量构建、回归和安装包校验通过。固定名和版本副本逐字节一致，共 14,750,896 字节，SHA-256 `8ce519c27a333850ba08efd1ee38a8d387e847f935f229876f1402df7fa4e57b`。与已核对哈希的 1.22.5 逐项比较，共 297 个条目，只有 SCIEPort.dll 和 modinfo.json 的内容变化。内嵌 DEX 匹配，未打包测试音乐，保留书柜、五分类、钓鱼、书典和既有资源。
- Windows `Net_x25.01.17`、程序集 2.4.0.0、API 1.42、net472。根目录与移植目录的 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过，指纹同[目标记录](../../docs/PROJECT-REPAIR-2026-12-12.md)。GitHub main 的 a81c84b 和另一工作副本 main 的 2287275 均为本地 d9da158 的祖先。
- JDK 17.0.21.1.1 使用清单固定的两个编译引用。设置 `SCIE_PIANO_MP3` 指向外部测试曲，运行 `python SCIE-Port/scripts/Build-CodexPicker.py --tools artifacts/piano226/tools --output artifacts/piano226/rebuild`。49 项 JVM 检查通过，含样本限量复制和逐字节核对。Test-CodexPicker.py 校验 DEX 16520 字节、6 个原创类及音乐入口。手机系统选曲和解码待验证。
- Windows PowerShell 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17`。使用 SDK 9.0.300、NuGet net472 1.0.3 参考程序集，测试进程设置 `DOTNET_ROLL_FORWARD=Major` 以使用已安装的 .NET 9 运行时。首轮测试发现蓝图测试沿用了注册钢琴前的方块缓存，改为隔离夹具后还原。统一包解析审计发现 MCI 回执使用了 BCL TryParse，替换为现有 LegacyParsing 后通过。
- 原生钢琴座位、动作包、地形共 494 项，家居 911 项。四向各半琴 26 个白键、18 个黑键，碰撞限制在所属格。单机四向放置和拆两端均只掉一架。主机覆盖跨区块、延迟占用、取消、写入异常回退、旧琴不扩建及孤格清理。普通客户端等待同步。每帧最多 8 项读档核对，队列上限 128。天工绘卷 4,060,054 项，含两半禁清障、旧琴 DATA 和施工撤销。书典离线 627 项，目标检查 36,015 项。
- 320×240 至 1560×720 共 8 种原生控件布局检查导入、时长、进度、音域、和弦和滑奏。Windows 用 2,819,336 字节、44.1 kHz、立体声、320 kbps 的外部 MP3 静音检查选曲后的播放、暂停、继续和停止，系统报告 70,484 毫秒。另以本机播放器完整跑到曲终归零，原文件 SHA-256 保持不变。未用文件选择器手动点选，未听测音量。Android 7723、设备触控、实际声音与真实联机待验证。[使用说明和实机清单](PIANO.md)

## 2026-12-14 · 1.22.5 钢琴主线整合

- 合并远端钢琴提交 72bc41e、a81c84b 与本地 1.22.4；保留雪怪、喷泉、双座雪橇、书柜、五分类、钓鱼及内置书典。
- 根环境检查和 SCIE-Port/scripts/Build-NetMod.ps1 Release 全量构建、回归及包校验通过，目标 Windows Net_x25.01.17 程序集哈希与既有记录一致。钢琴原生按键、播放、四方向检查及座位/联机动作 242 项通过；绘卷 4,059,901 项检查通过。Android 7723 与真实联机待验证。
- 两份统一包共 14,743,968 字节，SHA-256 `62bb339a431c32faebfdace3c9b182667a54769c90cb13fdbf66d2f6f7aee634`。
- 构建源码提交 `2ae6923`。已在云天幻境[预发布 1.22.5](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.5/netmod)，目录版本、预发布标记、大小及完整下载 SHA-256 与本地一致。以哈希匹配的 1.22.4 包内更新器筛选公开目录，成功发现 1.22.5；本轮未实测更新器下载和安装。

## 2026-12-13 · 1.22.4 自然体态重建

- 本地 main 构建提交 1787685。沿用下方 1.22.3 的 Windows PowerShell Build-NetMod.ps1 命令和目标程序集，Release 与内置测试通过。鸡 984、兔子 920、狐狸 976 个三角面，保留原生骨架。眼眶对称测试发现截面收窄引起的偏移，修正后共 21206 个三角面检查通过。方块、DATA 和蓝图不变。
- 按用户要求直接用 Publish-WildernessExplorerRelease.ps1 -Direct [预发布](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.4/netmod)，14730272 字节，SHA-256 `62a6c0208f2f0f1028e3fc4f8ec4908c4d27e5f5b917a26f24798cf79b02e1ca`，发布脚本的目录及完整下载校验通过。未另跑上一版更新器。Android 7723 和真实联机待验证。

## 2026-12-13 · 1.22.3 鸡、兔子与狐狸

- 构建提交 968eecda82417508e5b1a718c8efbd138df3ba03。Blender 5.1.1 生成模型与[预览](../design/wildlife/faces.png)。Test-WildlifeAssets.py 共检查 20644 个三角面及眼眶边界。Windows Net_x25.01.17 原生导入鸡 7 骨骼 728 面、兔 6 骨骼 760 面、狐狸 6 骨骼 830 面。蓝图材料和 DATA 不变。
- PowerShell 7 的钓鱼 CodeDOM 校验不支持，改用 Windows PowerShell 运行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17`，SDK 9.0.300、FrameworkPathOverride 指向 NuGet net472 1.0.3，环境、Release、书典与包校验通过。296 个条目中仅三件 DAE、SCIEPort.dll、modinfo.json 与公开 1.22.2 不同。
- Publish-WildernessExplorerRelease.ps1 -Direct 已[预发布](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.3/netmod)。目录和完整回下载哈希核对通过，14711816 字节，SHA-256 `0fdb37ba58b6fae48d2c8997e71af9890cdb0297ac029c8e106c9391b0d91e0e`。公开 1.22.2 的 FindCloudAssets 返回唯一升级目标 1.22.3。Android 7723 和真实联机待验证。

## 2026-12-12 · 1.22.2 施工、家居、地形和书典

- 本地 main 构建源码对应 `4afeb7ef4ecb1cfbae7ff3f7e0510b7df51dc986`。[命令、目标程序集和项目复测](../../docs/PROJECT-REPAIR-2026-12-12.md)。Windows Net_x25.01.17 的完整 Build-NetMod.ps1 及统一包检查已确认。天工绘卷追加运行世界队列用例后共 4059699 项检查。书典离线 627 项，目标程序集 35871 项。
- 固定包和版本副本均有 296 个条目、14694059 字节，SHA-256 为 `d2d96985d463f95c38553904aa8e7f5b460e22939bf7dfae318c2ef71c77112b`。与公开 1.22.1 逐条比较，仅 SCIEPort.dll、modinfo.json 的内容改变。内置书典资源和运行类型校验通过。
- 使用 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 发布到[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)。[公开目录](https://wxhappylife.top/digital-study/api/game-mods/v1/releases?packageName=SCIEPort)列出 SCIEPort 1.22.2，预发布为 true。[完整下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.2/netmod)的大小、SHA-256 和逐字节比较通过。
- 使用校验过的[公开 1.22.1](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.1/netmod)中的 SCIEPort.dll 执行 FindCloudAssets。公开目录返回唯一升级目标 1.22.2，下载路径与版本一致。用该旧版的 Install 在临时 NetMods 目录安装回读文件，安装结果和 SCIEPort.previous 分别与新旧包哈希一致。
- Android 7723、触屏、GPU 和真实联机房间待验证。未改动玩家安装或存档。源码和本次记录仅提交到本地 main。

## 2026-12-12 · 1.22.1 皇家喷泉

- 构建源码对应本地提交 `8811dc28c866195ddfe5069e55c4fbc1eb22de08`。使用 .NET SDK 9.0.300、Microsoft net472 引用程序集 1.0.3，设置 `DOTNET_ROLL_FORWARD=Major` 以运行 net8 测试。执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <仓库绝对路径>/SCIE-Port/artifacts/fountain/release`，环境检查、完整回归、Release 构建和包校验通过。保留书典、五分类、书柜、钓鱼、双人雪橇和雪怪。
- 固定 Windows 程序集下，建筑套件 150 种造型、1,200 个朝向状态通过，蓝图测试 4,053,141 项。原生地形夹具在负坐标与四区块交界验证单喷口、组合、拆分、额外邻接、盘心对齐与移除水面。近景样本 7,548 个水效顶点，远景 764 个。用最终 DLL 分别执行 `SCIEPort.Blueprints.Tests.exe <GameDir> <DLL> --blueprint <JSON>`，R15、R16、R17 完整宫殿各 24 组定向施工、取消、失败保护和撤销通过。
- 在 Net_x25.01.17 的离屏渲染目标中以相同机位比较 1.22.0 和 1.22.1 的实际喷口网格、装饰水面和粒子绘制。测试庭院使用简化环境与原前庭尺寸，144 帧预览覆盖正视和俯视。未进入玩家存档。Android 7723 真机帧率、实际昼夜与联机表现待验证。[皇家喷泉](AZURE-PALACE-R15.md)
- 两份统一包字节一致，296 个条目，14,689,526 字节，SHA-256 为 `9d6854f03de4c824697f33ebc1fdf905c4ff94f6e4b702c0b7d5dc18c3cf759f`。相比 1.22.0 仅更新 SCIEPort.dll 和 modinfo.json。已通过 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 在云天幻境预发布，[公开包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.1/netmod)目录、大小、完整下载和哈希回验通过。1.22.0 内置更新器在隔离目录发现、下载并安装 1.22.1，备份与[上一版](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.0/netmod)字节一致。

## 2026-12-12 · 1.22.0 雪怪

- 构建提交 `2d5be160b4400574312d841561086b5451a1374c`。使用 .NET SDK 9.0.300 和 Microsoft net472 引用程序集 1.0.3，执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <仓库绝对路径>/SCIE-Port/artifacts/yeti/release`。完整构建、回归和安装包校验通过，书典、五分类、书柜、钓鱼和双座雪橇保留。
- 在固定的 Net_x25.01.17 Windows 程序集上运行 `Test-Environment.ps1`、Release 编译、`Test-WildlifeAssets.py`、`Test-Wildlife.ps1` 和生态规则测试。模型与原生数据库通过，野生动物夹具共 259 项，生态规则 11,136 项。单机与模拟主机接受雪山，客户端拒绝生成。原生追击测试验证未受击时选择玩家、无害模式、昼夜距离和双手出拳命中帧。[雪怪与实机验收范围](YETI.md)
- 使用最终 DLL 和模组地形扩展，按内部种子 602131 分别抽查 5 片大陆雪山、5 片增强雪山，找到 587 和 553 个符合条件的地表坐标。原生 HumanModel 载入实际 DAE 后以每秒 60 帧驱动一秒，检测到两次命中时机。使用原生创造栏取景离屏绘制，891/DATA0、1、2 分别有 856、355、1,637 个可见像素。Android 7723 实际触控、自然刷新密度、坡面追击和真实联机待验证。
- 统一包与版本副本均为 296 个条目、14,684,828 字节，SHA-256 为 `ec4a33e69724e42c581d80b9c13320ea2a922ff0d63f6426ad2b1301746a4812`。比公开 1.21.4 新增雪怪 XDB、模型和纹理，改动统一 DLL、版本元数据与资源来源记录，其余 290 个条目字节不变。
- 首次上传超时，核实目录未更新后使用 `scripts/Publish-WildernessExplorerRelease.ps1 -Direct` 发布。云天幻境 1.22.0 预发布目录、大小、SHA-256 和公开完整下载字节均已核对。公开 1.21.4 内置更新器在 Windows 隔离目录发现、下载并安装 1.22.0，旧包备份与原件逐字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.22.0/netmod)

## 2026-12-12 · 1.21.4 双人驯鹿雪橇

- 构建提交 `26ee47ca1a9dd1e406b9724d60482034ffa08343`。使用 .NET SDK 9.0.300 和 Microsoft net472 引用程序集 1.0.3，执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <仓库绝对路径>/SCIE-Port/artifacts/sleigh-1.21.4/release`。固定目标环境检查、Release 编译、全量回归与包校验通过。
- Windows 原生程序集夹具验证前后座分配和第三人拒绝、两座取礼、仅驾驶位可控制推进和升降、空中悬停、原生撞墙和碰顶、最高飞行高度、活动到时先下降，以及驾驶员离开后的自动下降。模拟普通客户端验证乘客隔离和自动下降时的车体状态来源。六组不同屏幕尺寸与左右手布局通过离线检查。Android 7723 双指触控、两名玩家乘坐姿势和真实联机会话待验证。
- 雪橇由目标引擎导入为单骨骼、单网格，仍在原模型碰撞边界内。新增后座后共 1,968 个三角面。前后坐垫表面均为高 0.775 格，前后挂点高 0.78 格，沿车身间距 1.08 格。
- 统一安装包和版本副本均含 293 个条目、14,587,822 字节，SHA-256 为 `7886eb568cdabed8d78586bd03618801181b728149e7d37747063837991c8e81`。与公开 1.21.3 逐条核对，只更新雪橇模型、实体数据库、统一 DLL、版本元数据和资源来源记录。云天幻境预发布目录、下载大小、SHA-256 和完整下载字节均已核对。公开 1.21.3 的内置更新器在 Windows 隔离目录发现、下载并安装 1.21.4，旧包备份与原件逐字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.21.4/netmod)

## 2026-12-12 · 1.21.3 雪橇取礼与驾驶

- 构建提交 `a25b55465bff330cdf04342f217ffa004e046a3b`。使用 .NET SDK 9.0.300 和 Microsoft net472 引用程序集 1.0.3，执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <仓库绝对路径>/SCIE-Port/artifacts/sleigh-1.21.3/release`。固定目标环境检查、Release 编译、全量回归和包校验通过。
- Windows 原生程序集夹具检查触屏输入在原生玩家动作之前被雪橇读取，公开 1.21.2 在此用例中失败。本版验证骑乘时操控加速与转向，使用原生车体碰撞推进到墙边并阻挡穿墙，停车阶段保留驶离后的位置，下车后停止接收驾驶输入。原生骑手同步包包含雪橇车体的位姿更新。
- 原生夹具验证骑乘时可访问货箱，原有落地和飞行净空、取礼权限与容量、1,000 次奖池抽取均通过。Android 7723 的触屏点按、不同分辨率上的「取礼」按钮和真实联机会话中的驾驶与取礼待验证。
- 统一安装包和版本副本均含 293 个条目、14,584,669 字节，SHA-256 为 `e14c051aa75d986bd3e9a941ac51622d1d557a1d85e63cb5990e1079a59c578e`。与公开 1.21.2 逐条核对，差异为统一 DLL 与版本元数据。云天幻境预发布目录、下载大小、SHA-256 和完整下载字节均已核对。公开 1.21.2 的内置更新器在 Windows 隔离目录发现、下载并安装 1.21.3，旧包备份与原件逐字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.21.3/netmod)

## 2026-12-12 · 1.21.2 厨师与圣诞老人

- 构建提交 `2864c3e7573bf65de24632d5b2b25519926d27fb`。使用 .NET SDK 9.0.300 和 Microsoft net472 引用程序集 1.0.3，执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <仓库绝对路径>/SCIE-Port/artifacts/chef-santa-1.21.2/release`。固定目标环境、Release 编译、全量回归和包校验通过。
- 厨师原生更新夹具验证旧存档重新找灶、半砖支撑、夜间暂停、点燃熔炉后续作、满 60 游戏秒出菜、拆灶后改用附近空闲灶和客户端库存权限。公开 1.21.1 在旧厨师重新找灶的用例中失败。
- 圣诞老人生成蛋使用原生创造栏取景在 Windows 离屏渲染。公开 1.21.1 为 0 个可见像素，本版有 2,418 个，模拟图形设备重置后像素数一致。原生地形夹具验证从点击的地面取得安置位置、屋顶下直接安置的净空、飞行遇遮挡以及实体占用区域的固体拒绝。货箱的库存权限、容量和 1,000 次奖池抽取回归通过。Android 7723 实际触控与真实联机待验证。
- 统一安装包与版本副本均含 293 个条目、14,583,195 字节，SHA-256 为 `e989daee855886b70ec8e2ef71a2f0f6b9a98f339573634ac0aa547b42eddaac`。与 1.21.1 逐条核对，差异为统一 DLL 和版本元数据。云天幻境已预发布，公开目录与完整下载字节已核对。公开 1.21.1 内置更新器在 Windows 隔离目录发现、下载并安装 1.21.2，旧包备份与原件逐字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.21.2/netmod)

## 2026-12-12 · 1.21.1 黑色图标与皇家守卫

- 构建提交 `9d0bfe3594d952fd4b1a0f7250967277d1b654e0`。以 .NET SDK 9.0.300 和 Microsoft net472 引用程序集 1.0.3 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <仓库绝对路径>/SCIE-Port/artifacts/guard-and-icons-1.21.1/release`。固定目标环境、Release 编译、全量回归与包校验通过。
- 以 Windows 原生离屏图标渲染验证九种奇景建材、厨师聘书、三道菜和奇迹方块，共 14 个取值。用原生方法模拟纹理设备丢失和重置，公开 1.21.0 的 14 项均失去原彩色像素。本版在方块初始化时预加载图集，重置后各项有效像素数与重置前一致。四种厨师物品的原生图标比例为 1。
- 原生生物夹具 233 项通过。旧包在未设置路线的巡逻兵防御用例中失败。本版验证未设路线时发现并命中捕食者，已有路线时命中、越界放弃和恢复巡逻，以及弓箭手受击后反击、前摇期间遇墙取消、非攻击者安全和普通客户端无伤害权。用最终 DLL 复验 R17 整图与庭园增量导入。Android 7723 触屏、设备恢复及真实联机待验证。
- 统一安装包和版本副本均含 293 条目，14,582,491 字节，SHA-256 为 `3b51cfb93206db3f042e5120ff9806ad1f1a8f08f7f03aee5c822f2882685adb`。与 1.21.0 的条目路径相同，变化为厨师物品 CSV、统一 DLL 和版本元数据，所有原纹理文件逐字节一致。
- 云天幻境预发布目录的版本、大小、摘要和完整下载均已核对。公开 1.21.0 内置更新器在 Windows 隔离目录发现、下载并安装 1.21.1，旧包备份与原件逐字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.21.1/netmod)

## 2026-12-14 · 1.21.0.2 琴凳和联机演奏动作本地验证

- 在本地 `72bc41e` 上迭代。`git fetch origin main` 核对远端为 `eaac80c`，已被本地继承。按要求只做本地开发和验证，未推送或发布。与云端 1.22.4 有功能差异，请另用测试环境。[功能与设备验收](PIANO.md)
- 根目录与移植工程 `scripts/Test-Environment.ps1` 通过。Windows Net_x25.01.17，2.4.0.0，API 1.42，net472。Survivalcraft.exe 的 SHA-256 为 `3d14b8d698546f13e66fbf49dbcfac45a2cddfc97709d738050df2e1cc74a7ad`。保持 826/DATA 0–3，无额外地形写入。公开 Android 目标程序集静态核对钢琴、家居座位与家居子系统等 324 个游戏和引擎成员引用。7723 重新打包版本、实际触屏与真实多人房间 **待验证**。
- 本地运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -Configuration Release -OutputDir E:\Survivalcraft2\SCIE-Port\artifacts\piano-seat\release`。沿用上一轮相同 SHA-256 的 `SCNET_TEST_JSON_DLL` 和书典隔离测试目录。完整 Release 构建、回归和包校验通过。家居原生 911 项、绘卷 48 个家居状态及蓝图 3,953,347 项检查通过。五分类、书柜、钓鱼与内置书典均保留。
- `Test-HomeNative.ps1` 内钢琴座位专项 242 项通过。读取目标男女模型，按真实骨骼层级计算四个方向的手脚位置、凳面高度、双手和弦、自动演奏交替和超时复位。用内存地形及原生控件验证单机、主机和普通客户端的交互、确认后开窗、起身、卸下与恢复手持物显示。六种分辨率的黑白键分别核对音高和对应侧手势。
- 原生 238 号包按 38 字节往返，普通玩家请求经主机处理，旁观客户端接收授权动作并调用动画入口。错误身份、旧座次、错误坐标、错误物品、非法键位、越权状态、重复帧和非主机转发均未驱动动作。拆琴与离座后释放座位。此项为进程内模拟，未验证公网延迟、断线和设备表现。
- 使用目标引擎离线绘制整套家具及人物，发现脚尖穿地后调整腿长与姿势，男女模型四向复验通过。9 秒样片使用测试音阶与模拟触键，经过上行、转发和旁观端动作计算。未使用或打包《发如雪弦乐加长版》。自动播放只有循环手势，未做逐音分析。
- 两份统一包逐字节相同，共 294 项、14,596,077 字节，SHA-256 为 `2292627ca5ff7c1792a554981d785247a28c7d5ca6128223a666119b0ab51324`。与 1.21.0.1 逐项对照，只有 `SCIEPort.dll` 和 `modinfo.json` 变化，19 份音频均与原文件相同。

## 2026-12-14 · 1.21.0.1 立式钢琴本地验证

- 基于 `eaac80c` 的 1.21.0，保留圣诞活动、皇家守卫和五分类。公开 1.22.4 的后续改动尚未同步到此工作区。按本次要求仅本地验证，未发布或推送，不建议覆盖新版或使用新版世界。[功能与验收](PIANO.md)
- 根目录和移植工程的 `scripts/Test-Environment.ps1` 通过。目标 Windows Net_x25.01.17、API 1.42、net472，原生 260 个方块常量最高 263。使用 `python SCIE-Port/scripts/Build-CodexPicker.py --tools artifacts/codex-picker-audit/tools --output SCIE-Port/artifacts/piano/picker` 重建选择器。JVM 41 项通过，包含中文歌名、图书与音乐分流、96 MiB 边界、失败和取消。DEX 15,456 字节，来源与哈希见[清单](../tools/codex-picker/manifest.json)。
- 运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -Configuration Release -OutputDir E:\Survivalcraft2\SCIE-Port\artifacts\piano\release`。书典的隔离测试需写入测试程序自己的 AppData。原游戏 Newtonsoft.Json.dll 带 Windows 来源标记，图鉴的编译调用审计首次直接加载报 0x80131515。复验使用 `SCNET_TEST_JSON_DLL` 指向已安装的同字节依赖，仅供测试。SHA-256 `e1e27af7b07eeedf5ce71a9255f0422816a6fc5849a483c6714e1b472044fa9d` 与游戏目录一致，不同哈希的反例被拒绝。未改动游戏目录或把该依赖放入安装包。
- 钢琴专项通过原生配方和缺铜反例、四向网格、碰撞、掉落、图标朝向及交互注册。320×240、360×640、568×320、800×480、1024×768、1560×720 的真实控件与字体度量检查均通过。旧界面曾在窄屏截字，修正后复验标题、按钮、所有黑白键、多指和弦、长按不重触、滑奏、松键和重复关闭。另用目标 OpenGL 离线渲染检查琴身与键盘。
- 目标 PCM 合成、WAV 解析、截断拒绝与播放控制通过。Windows 未检测到可用扬声器，使用 OpenAL Soft 空输出设备播放 10 秒自制 WAV，读指针在暂停时保持、继续后前进、曲终释放，连续触发十音最多保留八个声部。未试听真实录音。天工绘卷 48 个家居状态、3,953,347 项蓝图检查及 911 项家居原生回归通过。单机、主机和普通客户端均使用本机音频路径，真实房间待验证。
- 公开 Android 目标程序集静态核对 17 项 JNI / Activity 签名及钢琴相关 193 个引用。7723 实机文件授权、MediaPlayer 解码、实际出声与延迟、后台返回、原曲试听和真实联机 **待验证**。安装包不内置《发如雪弦乐加长版》。
- 完整 Release 构建、全量回归和包校验通过。两份统一包逐字节相同，共 294 项、14,592,965 字节，SHA-256 为 `59cb6c901ad9509faa887fc56a7504c4e639a52b78a78fff4fbc4a6e4ab1ac45`。包内仅一份 `SCIEPort.dll`，含钢琴和书典运行类型与已核对的 DEX，原有 19 份音频与源码资产逐一相同。

## 2026-12-11 · 1.21.0 圣诞活动与皇家守卫主线合并

- 构建提交 `ccdd53f4c5c6f29794952ed33a464c0055d3acd9`，包含本地皇家弓箭手主线 `00eb872` 和 GitHub 圣诞活动主线 `8dc318d`。使用 .NET SDK 9.0.300 和 Microsoft net472 引用程序集 1.0.3，执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <仓库绝对路径>/SCIE-Port/artifacts/merge-1.21.0/release`。固定目标环境检查、Release 编译、全量回归和包校验通过。
- 皇家弓箭手和城堡巡逻路线沿用 225、226，圣诞活动使用 224。目标原生编号检查及编译程序集内的网络包去重检查通过。原生生物夹具 225 项、奇迹方块 289 项和圣诞活动专项通过。圣诞专项覆盖实体模板、6/1 根骨骼、铃声音频、飞行边界、1,000 次抽奖及共享库存。最终 DLL 复验 R17 整图 20,352 格与庭园增量 8,066 格的导入。创造栏五分类、家居、书柜、钓鱼与内置云天书典均通过回归。
- 统一安装包与版本副本逐字节一致，均含 293 个条目、14,581,729 字节，SHA-256 为 `407a75a6a719e857329fefe26e8f5857496f8ed8d75fd669962427ec20283ec8`。保留公开 1.20.0 的全部 287 个包内路径，新增 6 项圣诞活动资源。圣诞老人和雪橇模型的字节与第三方说明中的来源哈希一致。Android 7723 与真实联机待验证。
- 云天幻境已预发布。公开目录的版本、预发布标记、大小和 SHA-256 均已核对，完整下载与本地包逐字节一致。用公开 1.20.0 包内的更新器在 Windows 隔离目录发现、下载及安装 1.21.0，旧包备份与原件逐字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.21.0/netmod)

## 2026-12-11 · 1.20.0 皇家弓箭手

- 构建提交 `9ec6ffbb2852aa189876542f07a30387c8f2eb74`。执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/royal-archer/release-final`，固定目标环境、Release（0 警告、0 错误）、全量回归及安装包校验通过。
- 原生生物夹具 225 项通过，覆盖弓箭手驻守、拉弓后命中远处的敌对生物、放箭前和飞行中被墙或玩家阻挡、被动生物过滤以及客户端伤害权限。保留原禁卫军行礼和巡逻回归。Android 7723 与真实联机待验证。
- Blender 5.1.1 检查待机与拉弓姿势。目标引擎导入 12 骨骼、12 网格、3,270 三角面。Windows 原生 OpenGL 世界渲染夹具以 14 个骨骼矩阵容量绘出 9,999 个模型像素，满弓弦段接合误差小于 0.0001 格，右手距搭箭点 0.0081 格。
- 统一包与版本副本均为 287 条目、14,459,043 字节，保留 1.19.0 的全部 285 条路径，新增弓箭手模型与图集。SHA-256 为 `1d0799ba551dc3fce1e0f9db0eaed906b420dc1101cce05d0c0b6679f5ff96a4`。云天幻境公开目录的预发布标记、大小和摘要已确认，完整下载逐字节一致。公开 1.19.0 包内更新器在 Windows 隔离目录完成发现、下载、安装及旧包备份，备份与 1.19.0 原件逐字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.20.0/netmod)

## 2026-12-11 · 1.19.0 城堡巡逻禁卫军与持续行礼

- 构建提交 `cc54ab051d644cadc3d51a037032b9ace3af86c5`。使用 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/castle-guard/release` 完成固定目标环境、Release（0 警告、0 错误）、全量回归及包校验。
- 原生生物夹具 211 项通过，覆盖巡逻路标顺序、越界停追、路线和路标游标存读、多玩家留场持续行礼、离场结束和受袭打断。用原生网络读写器验证路标保存往返、超长路线拒绝和两种行礼状态，验证放置者及访客编辑权限。Android 7723 触屏与真实联机待验证。
- Blender 5.1.1 检查了站姿、步态和持矛刺击效果。目标版引擎导入 10 骨骼、10 网格、3,606 三角面，原生 OpenGL 世界渲染夹具绘出 11,351 个模型像素。
- 统一包及其版本副本均为 285 条目、14,383,618 字节，SHA-256 为 `48c40069a7b25be13c34a1e2097f2e82bcd2456e756dbfd94f062f7b8abeda23`。保留 1.18.2 的全部路径，两份巡逻兵模型资源新增，皇家禁卫军原模型和图集与 1.18.2 一致。云天幻境公开目录预发布标记、大小、摘要和完整下载安装包已核对。用 1.18.2 包内更新器在 Windows 隔离目录验证发现、下载、安装和旧包备份。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.19.0/netmod)

## 2026-12-11 · 1.20.0 圣诞老人和驯鹿雪橇（远端分支构建）

- 构建提交 `e061accf83b488a9bea265b77a9bd450e85e873f` 基于 GitHub 的 1.18.2 主线。使用 1.20.0 是因为云天幻境的 1.19.0 已用于巡逻禁卫军。构建命令为 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir <TEMP>/SCNET-x250117-fountain-fixture -Configuration Release -OutputDir SCIE-Port/artifacts/santa-1.20.0/final`。隔离副本的游戏程序集、资源和依赖哈希与本机固定版一致，完整环境检查、Release 编译及回归通过。
- 目标 Engine 导入老人六骨和雪橇单骨，车辆网格落在碰撞盒内，铃声音频成功解码，飞行路线端点符合设计。实测 1,000 轮奖池抽取均保留 8–12 组礼物与两组高价值物品，出现 102 次大奖。空位不足、两人先后取同一格以及重复取件均保留正确库存。原生数据库合并、825/DATA0、226 号包和最终资源字节检查通过。Blender 已检查离线模型预览。
- 统一包及版本副本均为 289 条目、14424773 字节，SHA-256 为 `82ef8fe013ef3a703bdf0b40c64b89188cea287bc619483499bae6949c0b2ffe`，编译 DLL 与包内字节一致。本次交付范围为 GitHub 源码与本地安装包。Android 7723 触屏、雪地实况、乘坐和真实联机待验证。

## 2026-12-11 · 1.18.2 皇家禁卫军世界模型

- 构建提交 `7fa45a4ac8c7565f9efb3f0d6ed1ca8fd2cc9f69`。通过 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/royal-guard-visibility/release` 完成固定版环境检查、Release（0 警告、0 错误）、全量回归及包校验。原生生物夹具 200 项通过。
- 回归通过实际注册的钩子汇总渲染器容量，并让原生着色器接受 9 骨骼禁卫军和 14 骨骼沙蝎。公开版 1.18.1 的 DLL 在新增回归中失败。Windows 隔离 OpenGL 夹具调用原生 `DrawInstancedModels`，旧版在容量 7 抛出 `Invalid instances count.`，新版以容量 14 成功绘制禁卫军，离屏帧出现 10,804 个模型像素。
- 统一包和版本副本共 283 条目、14,304,111 字节，SHA-256 `f5ec62bc573e30a834a9bfb682a99adf6fb03a4b97c3634119dc01d65c699fe2`。与 1.18.1 对比只更新统一 DLL 与版本元数据。云天幻境已预发布，目录、完整下载与本地文件逐字节核对通过。用 1.18.1 包内更新器在 Windows 隔离目录验证发现、下载、安装和旧包备份。Android 7723 和真实联机待验证。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.18.2/netmod)

## 2026-12-11 · 1.18.1 主线合并与双渠道预发布

- 构建提交 `7f5c0904e6a430702ccc9bd1ca47dda0ae99cd14` 同时包含本地禁卫军和 GitHub 的皇家喷泉、R17 蓝图、蓝色双人越野车、厨师及奇迹方块提交。执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/merge-1.18.1/release`。用本机 .NET SDK 9.0.300 和 Microsoft net472 引用程序集 1.0.3，固定目标环境、Release（0 警告、0 错误）、完整回归及包校验通过。
- 原生生物夹具 197 项通过，奇迹方块 289 项通过。通过厨师数据库、配方、工作计时及库存回归，验证越野车 2,260 三角面模型的目标引擎导入，以及创造栏五分类、书柜、钓鱼、家居和内置云天书典。使用核对过 SHA-256 的公开 R17 完整包（20,352 格）和庭园增量包（8,066 格），由统一包对应 DLL 复验天工绘卷导入。
- 统一包及版本副本均含 283 个条目，保留 1.16.3 的全部 277 条路径。每份安装包为 14,304,057 字节，SHA-256 为 `5a9e89fb5b2ecf1b92b7f501087c003cd2de8a6edc819b867033fc639e5f03da`。两处公开下载与本地包逐字节一致。[GitHub 预发布](https://github.com/godblessmezyan-art/Survivalcraft2/releases/tag/wilderness-explorer-v1.18.1) · [云天幻境公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.18.1/netmod)
- 公开 1.16.3 包中的内置更新器已在 Windows 隔离目录发现、下载、验证并安装 1.18.1，旧包备份字节一致。Android 7723 真机与真实联机待验证。

## 2026-12-11 · 1.18.0 奇迹方块

- 构建源码为 `1f30a1deae2baacd4ad77235423faad5286ab904`。命令为 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir <TEMP>/SCNET-x250117-fountain-fixture -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/miracle-1.18.0/validated`。固定目标环境检查、net472 Release 编译、全量回归、统一包资源及版本副本检查通过。
- 奇迹方块专项通过 289 项固定目标检查。24 种跨区块地质类型均取得实际生成样本，另验证了普通地标、樱花溪谷、沉船、飞艇、浮空岛、两座神殿、旧区块接续、站点预约存读与采尽后加载。原生第四阶段曾覆盖云瀑峰林奖励，调整写入阶段后重测通过。Android 7723、实际加载帧耗时及真实联机待验证。
- 统一安装包及版本副本均为 14,241,464 字节，SHA-256 `89FD67237C768012CBE3850CD817603127C2C07E35232C1447C77BB4DEDBA8C6`。云天幻境当前公开版 1.16.3 含皇家禁卫军，与该功能共同发行前需合入另一台机器上的禁卫军源码。

## 2026-12-11 · 1.17.0 厨师

- 构建源码为 `fe06e03664d3f7c1d1d394966496f65e552954b8`。命令为 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir <TEMP>/SCNET-x250117-fountain-fixture -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/chef-1.17.0/validated`。固定目标环境检查、net472 编译、完整回归、统一包与版本副本校验通过。首次全量回归发现 GUID 解析引用，改为保存强类型 GUID 后重新执行完整构建。
- 目标引擎导入厨师的 6 骨、6 网格、924 三角面。厨师专项通过原生合并数据库、四个配方匹配、奇迹方块隐藏、三种菜品免腐坏、工作计时存读和五份库存验证。额外内存地形夹具通过平地休息、邻火与水中拒绝休息、普通和点燃熔炉的工作位、四面堵塞拒绝出菜。
- 校验已发布的 1.16.3 安装包后确认，厨师使用的方块 820–824 和包 227 与皇家禁卫军的方块 864 和包 228/229 无冲突。Android 7723 触屏、实际游戏读档和真实联机待验证。
- 本地 `荒野探险家.netmod` 与 `荒野探险家-1.17.0.netmod` 逐字节一致，均为 14,234,666 字节，SHA-256 `F1BD7B40FC0CAA798C6A7F6156B6EE385179381F30BAD7C281350C0CF79A7CA2`。按用户当次要求，源码推送至 GitHub，云天幻境发行由用户在另一台机器合入皇家禁卫军后处理。

## 2026-12-10 · 1.16.5 蓝色双人越野车

- 构建提交为 `c0b357f38b3e7645b905c68938ef0966ff06d1f1`。以 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir <TEMP>/SCNET-x250117-fountain-fixture -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/offroad-blue/1.16.5-local` 完成统一构建、离线回归和包校验。
- Blender 4.3.0 导出的蓝色车型为 2,260 个三角面。目标 Engine 实际导入为单骨骼、单网格、单网格部件，模型边界 X ±1.193、Y 0.018–1.518、Z −1.9055–1.775。图集为 128×128，方块 925 沿用原数据库绑定和双座挂点。
- 统一包及版本副本均为 14,171,508 字节，SHA-256 `9EC6682AA27DD3C28F3D596D2511D4614C2D852476490DA378629BF7562C0F21`。游戏内验收由用户进行。云天幻境当前为 1.16.3，公开发行等待合入皇家禁卫军源码。

## 2026-12-10 · 1.16.4 双人越野车装甲外观

- 构建源码为 `8c006c8193dca535da7f3876a5fdaedcf30cc13b`。实际命令为 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir <TEMP>/SCNET-x250117-fountain-fixture -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/offroad-model/1.16.4-local`。目标夹具与固定 Net_x25.01.17 原文件的 SHA-256 一致。统一构建、离线回归和包校验通过，越野车规则 20 项通过。
- Blender 4.3.0 的八个建模部件导出为单骨骼、单网格、单网格部件，2,392 个三角面。目标 Engine 实际导入边界为 X ±1.191、Y 0.02–1.532、Z −1.84–1.8225，落在现有碰撞盒内。128×128 不透明图集和 DAE 可重复生成同字节导出。前后视图已渲染，现有两个座位各五个垂直采样点通过离线净空检查。
- 本地测试包为 14,173,284 字节，SHA-256 `5F288389BBFBF2AF8821A06B69622D715A27AAAAAE63769DC475E3DF85E7E5A3`。游戏内画面、骑乘及真实联机由用户验收。云天幻境仍保留 1.16.3，待皇家禁卫军对应源码合入后才可完整构建下一次公开发行。

## 蔚蓝童话宫殿 R17 · 湖畔庭园

2026-12-09：完整蓝图 20,352 格，R16 庭园增量 8,066 格。根目录及 SCIE-Port 固定 Windows 目标环境检查通过。使用已发行的 1.16.0 包内 DLL 运行 `Test-BlueprintJson.ps1`，两个文件均通过实际导入和材料校验。施工夹具通过 24 组角色与方向组合，八方向增量接合与单独撤销，以及整图取消、写入故障回滚、非空气保护及高度上限检查。完整版原始朝向施工帧数为单机 215、主机 644、普通客户端 643，仅为内存夹具计数。数字书房两份公开文件及 1.16.0 绘卷解析通过。Android 7723 与真实联机待验证。 [设计与发布记录](AZURE-PALACE-R17.md)

## 1.16.0 · 皇家喷泉 / R15

2026-12-09：`powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir <TEMP>/SCNET-x250117-fountain-fixture -OutputDir SCIE-Port/artifacts/fountain-1.16.0` 通过；临时目标程序集逐文件与目标目录 SHA-256 一致。首次构建因原 Newtonsoft.Json.dll 的 Windows 来源标记阻止加载而失败，未修改原文件。统一包 SHA-256 `FDDC83D4D3681144BB17757DF674E479E79E2CF4EA1AD0A6D5C648363BCD3EE6`。R15 10,860 格、41×45×71；真实目标导入器和 Local/Server/Client、八方向、取消、撤销、故障、不覆盖及高度边界夹具通过。喷泉粒子上升、扩散、下落公式及容量边界离线通过。Android 7723 画面、存档和真实联机待验证。

## 2026-12-10 · 1.16.3 皇家禁卫军迎敌归岗预发布

- 构建提交 `03e2584928562e66742d8b85dd7a2a6b4bfe4866`。在隔离源码快照中执行 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <产物目录>`。固定环境、Release（0 警告、0 错误）、完整回归与最终包校验通过。
- 原生生物夹具合计 197 项通过。禁卫军覆盖中立目标过滤、隔墙选敌和命中重验、寻路目的地、连续命中至死亡、客户端无伤害权、返回岗位、保存重载后继续回岗、恢复朝向和重新行礼。实际 DAE 9 骨骼、9 网格、2,474 三角形，Blender 观察了立正、鞠躬和步态关键姿势。
- 统一包及版本副本均为 277 条目、14,203,340 字节。SHA-256 为 `c17c44be8c6030580ea77455849687aa5ee1825a1c866acb321f3dd2b6fdbea4`。与 1.16.2 的包内差异仅涉及皇家禁卫军 XDB、皇家禁卫军 DAE、统一 DLL 和版本元数据。核对云天幻境公开目录和完整下载。公开 1.16.2 的内置更新器已在隔离目录发现并安装 1.16.3，原包备份字节一致。Android 7723 运动和真实房间待验证。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.16.3/netmod)

## 2026-12-10 · 1.16.2 皇家禁卫军守岗预发布

- 构建提交 `4784847b4c60be3ef2eec682494c769860049890`。使用隔离源码快照运行 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <产物目录>`，环境、Release（0 警告、0 错误）、完整回归及安装包校验通过。
- 固定目标生物夹具共 191 项通过。使用原生生物加载、追猎评分与攻击钩子验证守卫分类、70% 动物近战减伤、免击退及硬直，并覆盖原生伤害事件、隔墙、推退冷却、原岗位复礼及客户端表现。
- 统一包及版本副本共有 277 个条目，各 14,199,336 字节。SHA-256 为 `9a4d32d7dd0e2055b1c90856a7955bbdfdf7afe36be147830d11878c2479a8ac`。公开目录、预发布标记及完整下载已核对。公开 1.16.1 内置更新器已在隔离目录发现并安装 1.16.2，旧包备份字节一致。Android 7723 和真实联机待验证。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.16.2/netmod)

## 2026-12-09 · 1.16.1 皇家禁卫军与云天幻境预发布

- 实际构建提交 `833d291a49d06a0ea66ed7fca0926475538676e6`。在隔离的源码快照中执行 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <产物目录>`。固定目标环境、Release（0 警告、0 错误）、全部回归与最终包检查通过。
- 目标引擎导入禁卫军 7 骨骼、7 网格、2,474 三角形。生物离线夹具合计 175 项通过，包括同层 2.5 格触发、隔墙与楼层阻隔、停留不重复、离开重进、客户端不自行触发和房主触发。Blender 以导出资产检查立正及抚胸鞠躬姿势。
- 用最终包 DLL 验证公开 R17 整体蓝图 20,352 格、71×45×82。1.16.0 的 875 喷泉款式、家居与五分类、书柜、钓鱼和统一云天书典均纳入本次构建与回归。对比 1.16.0，包保留全部原路径，新增禁卫军的 XDB、模型和图集。
- 统一包及版本副本均为 14,198,294 字节、277 条目，SHA-256 为 `e5d041a100d40219672c72f36ce265c8d0319b831b3fef10580c6f8c5633b89c`。云天幻境的目录、预发布标记和完整下载字节一致。用公开 1.16.0 内置更新器在隔离目录发现并安装 1.16.1，旧包备份与原件字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.16.1/netmod)
- Android 7723 触屏、实体保存重进和真实联机待验证。[角色说明](ROYAL-GUARD.md)

## 2026-12-07 · 1.15.9 云天幻境预发布

- 使用提交 `0c49692cb25b8f1ee4d7c802fc55e0887bc15b8c` 的源码快照，在 Windows PowerShell 执行 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <产物目录>`。完整环境、Release、原生夹具和包校验通过。统一包共 274 个条目，与 1.15.8 相比只有建筑件 CSV、DLL 和版本元数据的字节变化。
- 安装包与版本副本均为 14,139,880 字节，SHA-256 为 `24726fadcd948970cfe7bd7f830a93bb849cc2efc26368a20c2dd7a100293d79`。云天幻境公开目录显示为预发布，版本、预发布状态、大小、SHA-256 和完整下载文件已核对。用公开 1.15.8 包里的更新器在隔离目录发现、下载、校验并替换新版，备份与旧包字节一致。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.15.9/netmod)
- 使用包内 DLL 复核 R13 主楼 10,000 格与 R14 花庭 376 格的公开蓝图原件。合建夹具通过 24 个施工组合、187 处原生支撑，以及八种旋转与镜像下的单独撤销。Android 7723 的夜景、触控和真实联机待验证。

## 2026-12-07 · 1.15.9 蔚蓝城堡灯具

- `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过，固定 Windows 程序集哈希匹配。Release 预检编译通过，0 警告、0 错误。
- 目标 `Content.scpak` 的原版火把标为 15 级。该版本的原生 `GenerateChunkLightSources` 在注册的 `DefaultEmittedLightAmount` 为正时才读取状态发光量。865、876 的旧 CSV 均缺这一列。新版为两类灯开启注册，状态仍从地形 DATA 获取。
- `Test-Architecture.ps1` 装载实际方块 CSV，运行原生天空光重算、光源扫描与传播。在暗区块里，原版火把和新版九款灯具在距光源 0、1、4、7 格时均为 15、14、11、8 级。关闭的灯具、吊链和普通柜体均为 0。带旧光照位的输入经过重算后保留 DATA。Android 7723 夜景、真实世界存读档及联机待验证。

## 2026-12-07 · 蔚蓝城堡 R14 正门花庭

- `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。用公开荒野探险家 1.15.8 包内 DLL 和 `SCIE-Port/scripts/Test-BlueprintJson.ps1` 复核了 376 格花庭的导入与材料。数字书房公开目录、条目和 17,752 字节原始下载均已回读核对。[发布回执](../blueprints/azure-palace/r14/publication.json)
- Release 夹具对花庭及 10,376 格离线合成布局分别执行 `--blueprint` 和 `--blueprint-assembly`，各通过 24 个朝向与角色组合、取消、写入失败回滚、默认原物保护、清障后撤销和高度边界，峰值每帧 96 格。高度越界算例按蓝图高度推导施工原点。合建额外核对 187 处原生支撑，以及八种旋转与镜像下关闭清障的分次施工与撤销花庭后的主楼方块值。原 R7 的 11 模组合建也通过。
- 生成器平地通路夹具覆盖 86 处路线落脚点及全部花灯承托。Blender 使用 1.15.8 导出的建筑件网格检查花床、入园石阶与双翼外梯的接合。原版铺地和草地为近似，Android 7723 实机通行、夜景及真实联机待验证。

## 2026-12-07 · 蔚蓝城堡 R13 环廊与空中客厅

- 根目录 `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。使用公开荒野探险家 1.15.8 包内 DLL 的真实蓝图导入器校验 R13 10,000 格整合版与 15 格空格增量。
- 用 `SCIEPort.Blueprints.Tests.exe D:/Games/SCNET-x25.01.17 SCIEPort.dll --blueprint SCIE-Port/blueprints/azure-palace/r13/azure-fairy-palace-r13.json` 验证 24 个施工组合、187 处原生支撑、边界、取消、失败回滚及撤销。原朝向内存施工为单机 108 帧，房主和普通客户端各 319 帧。
- 核对两塔 13 格横向通路、前后廊到达点、七盏环廊壁灯的实墙挂点、沙发和茶桌操作位。用包内网格校验双入口及坐姿眼位的主窗通视和普通站位的窗帘命中。离线夜景用于检查灯位。Android 观感、点按及真实联机待验证。
- R12 加 15 格空格增量、15 格腾退及 7 格替换可逐格重建 R13。数字书房整合版修订 13 与独立增量均已核对公共目录、详情和完整下载字节。[发布回执](../blueprints/azure-palace/r13/publication.json)

## 2026-12-07 · 1.15.8 云天幻境预发布

- 使用 `2f237d8c85fab0c789c75fa4490b2fecbcabdad3` 的源码快照执行 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <产物目录>`。完整环境、Release、原生夹具和包校验通过。统一包 274 个条目，与 1.15.7 相比只有 DLL 和版本元数据的字节变化。
- 安装包与版本副本均为 14,139,838 字节，SHA-256 为 `741c22047e7c76ec633ed171a7092fd6a1e3772597a8548852d25f0140c473cd`。云天幻境公开文件通过完整下载和哈希验收。公开 1.15.7 安装包里的游戏更新器在隔离目录发现、下载、校验并替换新版，旧版备份同字节。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.15.8/netmod)
- 包内导入器验收 R12 10,000 格整合版和 R11 至 R12 7 格空格增量。两份 JSON 均已发布并验证公开目录、详情和下载字节。Blender 近景和花房剖视中的网格与最终包内网格逐项相等。[发布回执](../blueprints/azure-palace/r12/publication.json)

## 2026-12-07 · 1.15.8 蔚蓝暖房 R12

- 固定 Windows 目标的 Release 编译和建筑件夹具通过。五件花艺网格为 928–1,572 三角面；验证单格边界、旋转与镜像、原生绕序、碰撞盒和 DATA。完整天工绘卷套件通过 3,940,627 项。
- `SCIEPort.Blueprints.Tests.exe D:/Games/SCNET-x25.01.17 SCIEPort.dll --blueprint SCIE-Port/blueprints/azure-palace/r12/azure-fairy-palace-r12.json` 通过。整合版 10,000 格，24 个朝向与角色组合、195 处原生支撑，取消、失败回滚、撤销和高度边界通过。
- Blender 5.1.1 检视运行网格近景，离线剖视复核花槽连排、吊篮挂点和室内站位。Android 7723 实机观感、实际通行及真实联机待验证。

## 2026-12-07 · 蔚蓝童话宫殿 R11

- `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。用已发布的荒野探险家 1.15.7 安装包内 DLL 复核两份 JSON，并检查两个书架类别、五个网格款式和 35 个最终书架构件的实际书脊面、DATA 朝向及架前站位。
- 用 `SCIEPort.Blueprints.Tests.exe D:/Games/SCNET-x25.01.17 SCIEPort.dll --blueprint SCIE-Port/blueprints/azure-palace/r11/azure-fairy-palace-r11.json` 核对 10,000 格，24 个施工组合、195 处原生支撑，取消、回滚及撤销通过。原朝向内存施工单人 109 个更新帧，房主与普通客户端各 320 帧。
- 22 格空格增量和 18 格旧件处置可精确重建 R11。数字书房整合版修订 11 及独立增量均完成公开详情、目录和完整下载字节核对。Android 界面、通行及真实联机待验证。[发布回执](../blueprints/azure-palace/r11/publication.json)

## 2026-12-07 · 1.15.7 预发布

- 使用 `ef0838b937a7ee5532c8c7b8cbbcaa895e7e2e51` 的源码快照执行 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <产物目录>`。完整 Release、环境、原生夹具及包内容回归通过。统一包 274 个条目，与 1.15.6 相比只有 DLL、版本元数据及蔚蓝方块 CSV 的字节变化。
- 统一包及版本副本均为 14,137,702 字节，SHA-256 为 `b80dd26e7d8b9862dcf1c71106d3ff18b39a58d1759c5138a7384c6e22b78ccd`。云天幻境目录标为预发布，公开文件完成下载和 SHA-256 回读。用公开 1.15.6 中的真实更新器在隔离目录发现、下载和替换 1.15.7，旧包备份与原件同字节。[公开安装包](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.15.7/netmod)
- 使用包内 DLL 的真实导入器与材料表复核 9,996 格整合版、43 格增量。数字书房整合版原条目修订到 10，增量为独立条目。两份公开目录、详情、修订及下载字节与验证文件一致。R9 加空格增量与 3 格手动替换可逐格重建 R10。[发布回执](../blueprints/azure-palace/r10/publication.json)

## 2026-12-06 · 1.15.7 蔚蓝宫殿开合窗帘

- `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过，固定目标 Windows 程序集哈希匹配。Release 程序集和天工绘卷目标夹具编译通过。
- 实际建筑件的 48 个窗帘款式与朝向状态核对了收拢宽度、闭合宽度、触点、碰撞、掉落与 7 号包往返。两色帘在四朝向下都可从各段找齐两侧并在窗间石柱停止。完整蓝图套件通过 3,559,283 项检查。
- `SCIEPort.Blueprints.Tests.exe D:/Games/SCNET-x25.01.17 SCIEPort.dll --blueprint SCIE-Port/blueprints/azure-palace/r10/azure-fairy-palace-r10.json` 通过。整合版 9,996 格，24 个朝向与角色组合、187 处原生支撑；原朝向内存施工单机 108 个更新帧，房主和普通客户端各 319 帧。取消、失败回滚、撤销、原物保护、高度边界通过。
- Android 7723 实机触屏、外观、存读档及真实房间同步待验证。

## 2026-12-06 · 1.15.6 云天幻境发行

- 使用 `4f9456c2d03ad920216c31590cdd625b4ebe87d3` 的源码快照执行 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <产物目录>`。环境、Release 编译、离线回归、XDB 和完整包校验通过。用 Release DLL 复测坦克触控与更新顺序。包内继续包含云天书典、书柜、钓鱼和独立物品分类。
- `荒野探险家.netmod` 与 `荒野探险家-1.15.6.netmod` 字节一致，均为 14,136,453 字节、274 个条目。SHA-256 为 `9cfa7973fe070b09a6147890ce68c14ff25e960115d0c0a6c184e2ff9986f828`，程序集版本为 `1.15.6.0`。与公开 1.15.5 对比，资源条目完整，九份文本资源只有换行符变化。
- 云天幻境在 2026-12-06 20:41（UTC+8）公开了 1.15.6 预发布。已核对公开目录版本、大小、SHA-256 及完整下载字节。用公开 1.15.5 包里的更新器在 Windows 隔离目录验证了新版发现、下载、校验、替换和旧包备份，备份与原包同字节。Android 7723 真机重启、坦克操作和真实联机待验证。[公开下载](https://wxhappylife.top/digital-study/api/game-mods/v1/releases/SCIEPort/1.15.6/netmod)

## 2026-12-06 · T-34 开火与炮塔稳定性

- 根目录及 `SCIE-Port` 两份 `Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。目标 `Survivalcraft.exe` SHA-256 为 `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`。执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj --no-restore -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/tank-fire-stability/build`，0 警告、0 错误。
- `Test-TankControls.ps1` 使用固定版窗口组件和 Release DLL，验证独立双指开火、同帧只消费一次、移动或松手不连发、收起时清除未消费输入，以及输入、原生摄像机和炮塔的更新顺序。坦克规则测试验证插值跨越 ±180° 的最短方向、无过冲、帧率一致性、装填与深水门及 216 组炮口净距。`Test-TankModel.ps1` 验证三根原生导入骨骼、三组网格和炮管枢轴。
- 目标程序集的内存场景验证单人和房主生成炮弹、房主原生包 28 保留驾驶员和炮口、首次命中只排队一次爆炸、普通客户端不创建权威炮弹。Android 7723 真机按键和转炮表现、房主与普通客户端在真实联机中的发射与旁观者同步 **待验证**。

## 2026-12-06 · 1.15.5 云天幻境模组更新

- 固定 Windows Net_x25.01.17 环境检查、Release 编译、统一包资源和天工绘卷、云天书典等回归通过。使用 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir <绝对产物路径>` 构建版本副本。SHA-256 为 `9ECE193C393F6D573234D559F48301007A21532CD9FF5A213855986810A04766`。
- `Test-UpdateCenter.ps1` 验证云天目录版本及 API 筛选、固定域名下载、分段 SHA-256、原文件备份和替换。公开 Android BCL 快照内 265 处更新器引用通过检查，Windows 专用且禁止内联的文件替换方法单独由 Windows 测试。Android 7723 的实际下载和重启待验证。
- 云天幻境本地 Nest 验证使用真实安装包检查发布权限、版本重复、公开下载和 SHA-256。Edge 以 412×915 访客和 1440×900 管理员验证「生存战争助手 → 模组更新」导航及角色界面。
- 1.15.5 已在云天幻境公开发布。Windows 目标程序集中的实际更新器通过直连发现发行并完整下载 14,135,673 字节，SHA-256 与本地包一致。该测试进程的系统代理连接曾超时，直连复测通过。公网浏览器可用的下载接口另由 curl 完整回读验证。

## 2026-12-06 · 1.15.4 天工绘卷施工提速

- Windows 固定目标 `Net_x25.01.17` 的根目录和 SCIE-Port 环境检查通过。执行 `dotnet build SCIE-Port/tests/SCIEPort.Blueprints.Tests/SCIEPort.Blueprints.Tests.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 --nologo -v:minimal`，编译 net472 模组及夹具，0 警告、0 错误。`Test-BlueprintAndroidBcl.ps1` 对公开 Android 客户端的 BCL 检查 515 处引用，缺失 0 处。更新中心和云天书典回归通过。
- 目标游戏程序集夹具通过 3,552,194 项检查。原生地形降级到 `InvalidLight` 时，已经过方块行为初始化的区块可继续写入，仍在初始化的区块等待。覆盖取消、故障回滚、撤销、非空气保护、世界高度边界、同一渲染帧的重复更新、联机原生 7 号包传播，以及单机每帧 96 格、联机和还原每帧 32 格的上限。施工循环在单次操作之间检查约 2.5 毫秒的时间预算。
- 用 `SCIEPort.Blueprints.Tests.exe D:/Games/SCNET-x25.01.17 SCIE-Port/src/SCIEPort/bin/Release/net472/SCIEPort.dll --blueprint SCIE-Port/blueprints/azure-palace/royal-interiors/azure-fairy-palace-r9.json` 运行实际导入与分批施工逻辑。R9 共 9,953 格，验证了 24 个朝向和网络角色组合、175 个原生支撑检查。原朝向的内存地形测试用时为单机 107 个施工更新帧，房主、普通客户端各 318 帧，包含完工支撑复核。Android 7723 实机耗时、帧率及实际联机房间表现待验证。

## 2026-12-06 · 1.15.3 游戏内更新

- Windows 固定 x25.01.17 环境检查和 Release 编译通过。公开 Android APK 和 Windows 客户端均核对了主菜单联机按钮的布局、加载完成入口及原生重启调用，Android 宿主 Newtonsoft.Json 程序集身份与 Windows 一致。
- Test-UpdateCenter.ps1 -CheckPublicFeeds 通过。通过客户端的发布查询识别 5 个荒野探险家历史包和 1 个新版 APK，离线验证降级、无哈希、错误仓库、错误模组标识及错误 API 会被拒绝，更新成功时旧文件存入备份，其他模组保持原字节。
- 云天书典独立与目标回归通过 627 和 35,521 项，神器书典、书柜、物品栏、钓鱼和坦克触控规则通过 Windows 离线验证。Android 7723 的触屏入口、更新写盘、自动重启、下载目录和覆盖安装待实测。[功能与发行约定](UPDATE-CENTER.md)
- 按用户要求执行完整打包 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/update-center-1.15.3`，编译及包内校验通过。补齐家居离线测试的宫殿规则依赖，并从目标 Content.scpak 复核和登记原生熔炉模板。调整宫殿薄饰件倒角和弯曲饰条的截面方向，148 款、1,184 个构件状态及整宫导入回归通过。
- 主包与版本副本均为 14,133,823 字节、274 条目，SHA-256 为 `C930A5549B01D127F69F9BDB2D040340C82D5EB700EC2C69E1ADB059100ABAF0`。包内只有 `SCIEPort.dll`，与 Release DLL 同字节，SHA-256 为 `EF7A07DD2B241EA169B160BC1F07B8D8F45D29248CF9E32B7CB3D2B34C86FA3F`。包内实查更新中心、云天书典、书柜、钓鱼、坦克的运行类型，并通过更新器对实际安装包的包名、版本和 API 校验。

## 2026-12-03 · 1.15.2 坦克攻击、模型与驾驶

- Windows `Net_x25.01.17` 的根目录与 SCIE-Port 两份 `Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 均通过。目标游戏程序集 SHA-256 为 `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`。SDK 9.0.300 执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj --no-restore -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/tank-controls/build`，0 警告、0 错误。
- `dotnet run --project SCIE-Port/tests/SCIEPort.Tanks.Tests -c Release` 通过。涵盖比例调速、反推制动、不同时间步、216 组炮口角度及三种逻辑宽度的左右手开火键布局，含查看区隐藏和安全空间不足。
- `Test-NativeShells.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/tank-controls/build/SCIEPort.dll` 在目标程序集上执行 20 项检查，包括车外发射、近墙和近身阻挡、同帧双目标先后、一次命中、普通移除，以及服务器发出的原生 28 号包所含驾驶员、位置和生成方式。
- `SCIE-Port/scripts/Test-TankModel.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。目标引擎导入 3 根骨骼、3 个网格、2,972 个三角形，验证静止碰撞范围、炮管枢轴、炮口位置和 128×128 不透明图集。模型预览为离线渲染。
- 载具授权 22 项、神器布局与规则 806 项、物品栏 807 项、钓鱼 2,526 项、书柜 40 个网格及 5 种方块检查通过。云天书典目标测试通过 35,278 项检查。Android 7723 第一炮、骑乘姿态、帧率、双指手感、存读档及双机同步待验证。[操作与实机复测](TANK-V0.2-AUDIT.md)

## 2026-11-29 · 1.15.1 宫殿皇家陈设交付记录

- 遵从用户「你不用测试，我亲自测试」：未运行游戏和测试套件。执行 `Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage SCIE-Port/artifacts/azure-palace-interior-6/荒野探险家-1.15.0.netmod -OutputDir SCIE-Port/artifacts/azure-royal-1.15.1`，net472 Release 编译 0 警告、0 错误。
- 统一包 274 条目，对比 1.15.0 只有 `SCIEPort.dll` 和 `modinfo.json` 改动，全部既有资源字节保留。标准包与版本副本同字节，SHA256 `3350ab5f2c42412c5a619debafa2a8b25d7d4781d3e0b2bb6d20507d21208834`；包内 DLL `6340078cb2bae4b84e8f9bb72521c618a282cd80f8dfbe0774e15f9ad119853d`。
- 实际包内 DLL 的 `BlueprintImportService` 与材料表接受最终 R9 9,953 格及 R8 精装增量 375 格。生成期核对原 R8 9,578 格保持、手动家具与派生格不被覆盖、既有保守动线；这是数据检查，不能作为游戏施工/撤销实测。
- 从同一 DLL 导出网格形成 12 张室内剖视。检查修改款式顶点边界落在单格内；本轮家具单款最多 1,588 三角形，窗帘单款最多 636 三角形。未测 Android 帧率，不以三角形数量推断设备性能。
- Android 画面、柜具操作、睡眠、通行、生物防护、存读档及主机/普通客户端同步 **待验证**。详见 [R9 说明](AZURE-PALACE-ROYAL-INTERIORS-1.15.1.md)。

## 2026-11-29 · 1.15.0 宫殿室内构件

- 固定 Windows `Net_x25.01.17` 的环境、程序集指纹和保留 ID 检查通过。使用 SDK 9.0.300 与本机 net472 参考程序集执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release --no-restore -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/azure-interior-1.15.0/build --nologo`，0 警告、0 错误。
- 已从新 DLL 导出四处样板的网格供离线审阅，参见[构件说明](AZURE-PALACE-INTERIOR-PHASE3.md)。按用户要求由用户实测。Android 触屏、座席、柜具存读档、上下格拆除、烹饪和真实联机同步待验证。

## 2026-11-29 · 1.14.9 宫殿灯光开关

- 固定 Windows `D:/Games/SCNET-x25.01.17` 的 `Test-Environment.ps1` 环境与 ABI 检查通过。执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -o SCIE-Port/artifacts/azure-light-1.14.9/build`，0 警告、0 错误。
- 按用户要求由用户实测。Android 触屏、已建宫殿的开关、灯光更新、存档重进与房主及普通客户端同步 **待验证**。

## 2026-11-29 · 1.14.8 蔚蓝宫殿构件细化

- 根目录和 SCIE-Port 的 `Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过 Windows x25.01.17 程序集指纹与 ABI 检查。`SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir <绝对产物目录>` 完成 Release 编译、原生模型与统一包校验。
- 建筑模型 125 款、1,000 个朝向与镜像组合通过边界、绕序、碰撞和发光检查。主吊灯 992 三角形，转角栏杆 1,124 三角形。专项检查直栏和转角净空、壁灯贴墙、台灯落地与支链上下端衔接。
- R7 整合版 9,551 格通过 24 组离线施工与撤销，11 个模块通过八种朝向组合。离线预览使用与安装包字节一致的 DLL 和实际材质图集。Android 7723 的画面、帧率和真实联机待验证。
- 与 1.14.7 逐项对比，安装包内仅 SCIEPort.dll、AzureArchitecture.png 和 modinfo.json 三项变化。标准包与版本副本字节一致，SHA-256 为 `17FCDEC39AF992199199E09C8A7586B68F56D8F1A4AEB102A6E97458E10313A5`。

## 2026-11-29 · 1.14.7 蔚蓝童话宫殿 R7

- `Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir <绝对产物路径>` 通过固定版 ABI、Release 编译、资源及包内容检查。版本包与标准包的 SHA-256 均为 `C3472757E2C0280D6C0E1E67EBE4AE78109A998BD859D06E259A102EAC96F031`。
- 固定版原生透明着色器离屏样本中，观景窗在同一背景下两面颜色一致。在两档背景红通道相差 160 时两面均保留 106，暗灰背景样本均为 RGB 69、86、105，与 1.14.6 外侧样本一致。模型夹具校验 125 款式共 1,000 个朝向和镜像状态。
- 生成器检查阳台门实心门垛、连廊正背及左右对称、闭门围护和通行落点。整合版 9,551 格通过原始字节导入和 24 组离线施工/撤销，11 个模块通过全部八种朝向装配。Android 观感、门扇交互与真实联机 **待验证**。

## 2026-11-29 · 1.14.6 蔚蓝窗玻璃透光

- 读取固定版 `Content.scpak` 中的 `Transparent.vsh` 和 `Transparent.psh`，确认顶点 alpha 选择地形面系数，片元保留纹理 alpha。1.14.5 的 Android 实测出现黑窗，原来的顶点断言未验证最终混合。
- 使用目标 Engine 和原生透明着色器将 873 的观景窗渲染到离屏缓冲。在两档中性背景的红通道亮度相差 160 时，室内面保留 153，室外蓝色面保留 106。蓝色面在暗灰背景上的样本 RGB 为 69、86、105。Windows 离屏证据单列，Android 画面与真实联机 **待验证**。
- `Test-Tiangong.ps1` 核对八种窗样的旋转、镜像、实际提交 UV、纹理 alpha 和侧面标记。R6 的 JSON 原始字节及 SHA-256 与已发布修订相同。
- `Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir <绝对产物路径>` 通过固定版 ABI、Release 编译与包内资源检查。版本包与标准包的 SHA-256 均为 `773E6D8F0546F6644CA5CA48AAACE5BDF708A62612A32FD25ED9D7DB558707AD`。包内 DLL 与离屏验证使用的 DLL 一致。

## 2026-11-29 · 1.14.5 蔚蓝童话宫殿 R6

- `Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir <绝对产物路径>` 完成固定版 ABI、Release 编译与统一包内容检查。版本包与标准包 SHA-256 均为 `CB114A1CBC106C41A1B9BD840B4EB672A83A0C2584EAC4F697364C22C94C2208`。
- 固定版透明地形提交夹具核对观景玻璃八个朝向与镜像组合的内外 alpha 和预乘 RGB。整合版 9,553 格通过 24 组施工与撤销，11 个模块通过全部八种朝向组合。生成器另核对阳台步行落点及关门后的整栋外围连通性。
- `Test-BlueprintJson.ps1` 使用包内同一构建的 SCIEPort.dll 核对 R6 原始字节。Android 画面、阳台转角通行、生物路径与真实联机 **待验证**，由用户实测。

## 2026-11-29 · 1.14.4 蔚蓝童话宫殿阳台与围护

- 使用 `D:/Games/SCNET-x25.01.17` 执行 `Test-Environment.ps1` 和 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -o SCIE-Port/artifacts/azure-palace-r5/build`。编译 0 警告、0 错误。
- `Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir <绝对产物路径>` 通过。固定版离线夹具通过构件、整合版和模块装配检查，统一包 SHA-256 为 `F1342D6837A910CD2BD428AA20E2D3E66F306E49BD89EF146CB071AAB9B909C0`。
- `Test-BlueprintJson.ps1` 以固定版导入器校验 9,242 个蓝图根格。Android 人物通行、玻璃两面观感、动物实际路径和真实联机 **待验证**，由用户实测。

## 2026-11-28 · 1.14.3 蔚蓝童话宫殿实测修订

- 使用固定 Windows `D:/Games/SCNET-x25.01.17` 运行 `Test-Environment.ps1`。使用 SDK 9.0.300 执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -o SCIE-Port/artifacts/azure-palace-r3/build`，0 警告、0 错误。
- `Test-Tiangong.ps1` 校验 122 个构件款式、976 个朝向及镜像状态，单状态最多 624 个三角形。固定版离线施工夹具通过整合版的 24 组施工与撤销、11 个模块的八种朝向组合，以及取消、异常回滚、遮挡保护和高度边界检查。每帧写入峰值 32 格。
- `Test-BlueprintJson.ps1` 核对修订 4 的 9,207 格与材料 DATA。数字书房原条目发布修订 4，并从匿名公开接口回读及比对原始 JSON。Android 7723、真实联机、人物通行与画面完成度 **待验证**，由用户实测。
- `Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir <绝对产物路径>` 完成统一包构建与内容检查。包与版本副本 SHA-256 均为 `009CB8C659F0C78AEB4B7B83B13169DED8E0A471252EFDB4D64947AFDADACB01`。包内 DLL 与蓝图导入校验使用的 DLL 一致，云天书典、书柜、五分类和钓鱼的既有检查通过。

## 1.14.2 · 天工绘卷木门支撑

- 固定 Windows `Net_x25.01.17` 的环境检查通过。`dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -o SCIE-Port/artifacts/azure-palace-door-r2/build` 编译 0 警告、0 错误。
- `Test-Tiangong.ps1` 调用固定版的地形网关和原生门行为。旧门槛在预览阶段零写入被拒，新门槛确认写入两对门并记录各自的上半格。整合版与 11 个模块在八种旋转和镜像组合中通过装配校验。整合版在单人、房主和客户端夹具中完成 24 组施工、撤销与预算检查。
- 整合版和 M01 用 1.14.0 的已构建 DLL 执行 `Test-BlueprintJson.ps1` 校验原始 JSON 字节。Android 实机与真实房间 **待验证**。

## 2026-11-28 · 1.14.1 日阶金字塔石构

- 使用固定 Windows `D:/Games/SCNET-x25.01.17` 运行 `SCIE-Port/scripts/Test-Environment.ps1`。执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -o SCIE-Port/artifacts/pyramid-masonry-1.14.1/build`，0 警告、0 错误。
- `Test-PyramidDecorGeometry.py` 与 `Test-PyramidDecor.ps1 -GameDir <固定版> -AssemblyPath <Release DLL>` 核对 20 份模型、16,783 个三角形、落地坐标、纹理指纹和透光注册。固定版原生导入验证单格及分段模型的包围盒。
- `Test-TidePalace.ps1 -GameDir <固定版> -AssemblyPath <Release DLL>` 验证三种世界类型的实际地形切片生成、墓室通行、摆件占地、存档及领奖。实机画面和多人房间待验证，由用户测试。

## 2026-11-26 · 1.14.0 蔚蓝童话宫殿

- 使用 Windows `D:/Games/SCNET-x25.01.17` 执行 `SCIE-Port/scripts/Test-Environment.ps1` 和 `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir SCIE-Port/artifacts/azure-palace-1.14.0`。固定程序集指纹与 ABI 检查、Release 编译及统一包资源验证通过。统一包与版本副本均为 14,063,481 字节，SHA-256 为 `5D25C1F652704C62ABDB113E4044694C29767F01432A39EAB24BC4116C01B495`。
- 107 个建筑外观共 856 个几何状态通过碰撞盒、顶点、绕序、UV 和镜像检查，单状态最多 540 个三角形。原生图像加载验证 64×16 图集。书典、书柜、五分类和钓鱼的现有构建检查通过。
- 整合版与 11 个模块均以包内同构建的 SCIEPort.dll 通过 `Test-BlueprintJson.ps1`。内存地形夹具验证了全部八种朝向与镜像的模块装配，以及整合版在三种角色中的 24 组施工与撤销。写入峰值 32 格每帧，取消、异常回滚、边界与默认占用保护通过。
- Windows 固定版隔离客户端启动到了主菜单。宫殿游戏内画面、Android 7723、真实联机与人工还原度评分 **待验证**，由用户执行。离线渲染文件用于检查轮廓和构件位置。[宫殿专项](AZURE-FAIRY-PALACE.md)

## 2026-11-26 · 1.13.1 手电筒与双人庇护帐

- 根工程和 SCIE-Port 的 `Test-Environment.ps1` 均通过。用 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release --nologo -v:q -p:NoWarn=1591` 针对固定 Windows `Net_x25.01.17` 编译，0 警告、0 错误。
- `Test-Flashlight.ps1` 调用原生 `ComponentFirstPersonModel.Update`。旧 DLL 在第 2 秒的电量更新触发换持物动画。修复版验证扣电到耗尽期间模型立即接收新值且无换持物动画，普通物品切换仍沿用原生动画，空电保留物品。
- `Test-MountainShelter.ps1` 通过 1791 项。旧 DLL 无法在点击位置中心被挡、旁侧有合适占地的用例搭起帐篷。修复版经 `ComponentMiner.Use` 识别原生地面点击，选择合法占地。离线主机执行原生选槽包后处理搭帐，远端原生输入重放期间无额外搭建。持折叠帐仍可开合已展开的帐门。既有遮挡、跨区块、施工中断恢复、库存和睡眠用例通过。
- 书柜注册、五分类及物品栏 396 项、钓鱼 2526 项、野生生物原生模型和数据库 157 项、墓室装饰原生导入均通过。云天书典通过 627 项核心和 36,142 项 Windows 固定目标检查。
- Android 7723 实际触屏与真实多人房间 **待验证**。本次交付为 Release 编译与源码修复。

## 2026-11-26 · 1.13.0 苔背巨龟和云翼巨鳐

- 根目录与 SCIE-Port 的 Test-Environment.ps1 使用 E:/SCNET/SCNETx25.01.17，通过固定环境和原生 ID 检查。执行 dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=E:/SCNET/SCNETx25.01.17，0 警告、0 错误。
- Test-WildlifeAssets.py 检查 8878 个三角形和实际尺寸。Test-Wildlife.ps1 通过 157 项原生数据库和生境检查，包括巨龟浅水路径及断崖、巨鳐降落净空与未加载区块、新编号和创造栏变体。生态规则通过 11133 项，XDB 静态检查通过。
- 按实际模型制作同尺度预览。Android 7723、真实联机及游戏内刷新密度和动作观感待实测。[大型野生生物](LARGE-WILDLIFE.md)

## 2026-11-26 · 1.12.0 野外沙蝎和招潮蟹

- 在 Git 暂存快照执行 powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17。固定环境、Release 完整回归和 .netmod 内容校验通过。版本包 SHA-256 为 c6cf66317af88878cc1b2fbfcca419a67d335f27067fde746215c860bb820dba。
- python SCIE-Port/scripts/Test-WildlifeAssets.py 通过 5150 项三角形检查，核对两种生物的着地高度和静止尺寸。
- dotnet run --project SCIE-Port/tests/SCIEPort.Ecology.Tests -c Release 通过 11127 项生态规则检查。Test-Wildlife.ps1 使用固定目标引擎导入 14 骨骼沙蝎和 11 骨骼招潮蟹，另通过 126 项有效数据库、生境、命中、鱼饵和网络注册检查。
- 用实际导出的 DAE 制作同比例预览。Android 7723 画面、触屏命中、野外刷新频率和真实联机待实测。[尺寸及首测入口](WILD-ARTHROPODS.md)

## 2026-11-26 · 1.11.0 手电筒

- 固定 Windows `Net_x25.01.17` 的根工程与 SCIE-Port 两套 `Test-Environment.ps1` 均通过。游戏 SHA-256 为 `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`，Engine SHA-256 为 `98F2035B98129259567E39ECAC46638226B46A842D3062D83AA934716E770694`。从主线与手电筒改动的独立快照执行 `dotnet build <SCIEPort.csproj> -c Release --nologo -v:q -p:NoWarn=1591`，0 警告、0 错误。
- `Test-Flashlight.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath <SCIEPort.dll>` 通过物品注册、300 档电量、熄灭、暂停、存档值、原生合成、原生槽位读写、客户端只读、请求包往返及三个着色器补丁检查。`Test-Database.ps1` 通过 XDB 继承和合并检查。
- 固定目标 Engine 的独立 GPU 场景编译三对原生地形着色器，调用实际补丁与绘制方法检查光束中心变亮、纹理颜色、边缘、距离和深度遮挡。手电筒模型及开关时的灯头像素均通过读回检查。
- 云天书典通过 627 项核心和 30,328 项固定目标检查。物品栏 387 项、书柜注册、钓鱼 2,526 项及 API 检查通过。墓室装饰 20 个模型和图集经目标引擎导入，886 与 947 独立注册。
- Android 7723 触屏、多人实际房间和长时间帧耗 **待验证**。本次验证针对 Release 编译输出。

## 2026-11-24 · 1.10.5 法老主墓室

- `python SCIE-Port/scripts/New-PyramidDecorAssets.py` 生成 20 个模型和 512×512 墓室图集。静态几何与 `Test-PyramidDecor.ps1` 原生导入通过，合计 16,783 三角形，检查了各部件边界、UV、绕序和原点。
- 固定目标环境检查通过。SDK 8.0.427 从仓库外运行 `dotnet build <SCIEPort.csproj 的绝对路径> -c Release --no-restore -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o <输出目录> --nologo`，0 警告、0 错误。
- `Test-TidePalace.ps1` 的金字塔通过 15,412 项检查，涵盖大陆、岛屿和 Better 的石棺占用、两侧与后方绕行、隔墙拒绝、非根格开合、原有 234 请求、拆除和布局保存。守卫及旧装饰 421 项通过。水幕沉殿、火山、特殊地形和云瀑峰林回归通过。
- Blender 使用实际输出资产检查入口和开棺的第一人称比例。Android 7723 实际亮度、触屏命中及真实联机待验证。[装饰规格](PYRAMID-DECOR-PLAN.md)

## 2026-11-23 · 1.10.4 墓室装饰重制

- `python SCIE-Port/scripts/New-PyramidDecorAssets.py` 生成九种装饰的 14 个模型和 512×512 不透明图集。静态测试通过 10,662 个三角形的索引、绕序、法线、UV、落点及单格边界检查。Blender 5.1.1 用导出资产生成正侧与背侧渲染，检查日阶神殿模型的轮廓、图集和棺盖落点。
- 根目录与 SCIE-Port 各自的 `Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。通过 SDK 8.0.427 从仓库外运行 `dotnet build <SCIEPort.csproj 绝对路径> -c Release --no-restore -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o <输出目录> --nologo`，0 警告、0 错误。
- `Test-PyramidDecor.ps1` 以固定目标引擎成功导入 14 个模型及图集，验证原生包围盒和 886/947 的独立注册。物品栏通过 385 项。金字塔世界生成与旧存档离线回归通过 15,346 项，守卫与墓室装饰通过 421 项。水幕沉殿、火山、特殊地形和云瀑峰林回归同时通过。
- Android 7723 实际画面、触屏命中和联机互动待验证。[资产清单](assets/pyramid-decor/manifest.json)

## 2026-11-23 · 1.10.3 日阶金字塔尖顶

- 根目录及 SCIE-Port 的 `Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过固定 Windows 目标与 ABI 检查。SDK 8.0.427 从仓库外调用 `dotnet build <SCIEPort.csproj 的绝对路径> -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o <构建输出目录> --nologo`，使用本机 net472 参考程序集，0 警告、0 错误。XDB 静态验证通过。
- `Test-TidePalace.ps1` 的金字塔通过 15,346 项固定目标检查。大陆、岛屿和 Better 各实际生成 25 个新区块，候选分别为 7/256、5/256、8/256。三种地形的基座边缘与原生地表高差均不超过 2 格，北门无外部台阶。验证矩形底层、四边逐级收分、单方块顶、切片顺序、表外方块保护、旧区块和客户端拒绝生成、装饰编号迁移。25 个迷宫布局的最短路线为 633–823 步，装饰与守卫 421 项通过。
- 关联回归通过，含峰林和坡地瀑布 119 项、特殊地形 303,718 项、火山 77,829 项、水幕沉殿 384 项、奇幻地形 28,435 项、山地庇护帐 1,777 项、物品栏 385 项、家居 911 项、钓鱼 40 项、书柜原生模型与配方，以及云天书典 627 项逻辑和 35,236 项固定目标检查。14 个墓室装饰模型与图集均由目标引擎成功导入。
- 本次验证使用 Release 编译输出。Android 7723、入口实机通行、旧存档实际迁移和真实联机待验证。[复测点](PYRAMID-1.10.3.md)

## 2026-11-22 · 1.10.2 云瀑峰林单道宽瀑

- `Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 校验固定程序集和 ABI。设置 `FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2` 后，从索引快照运行 `dotnet build SCIE-Port/artifacts/cloudfall-single-staged/source/SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/cloudfall-single-staged/build --nologo`，0 警告、0 错误。
- `Test-TidePalace.ps1` 的峰林和坡地瀑布 119 项通过。原生大陆、Better、岛屿模式分别确认 2/2、1/1、2/2 个选中的样点生成一条连续五格宽水幕，最近样点经历四轮原生流体更新后仍保持。验证了保留峰间原始地形、弯曲进路、潭岸、干扰方块整组回退、旧区块跳过和石阶配方。普通三格宽瀑布分别在 383、380、459 个抽样陆地区块实际生成 8、7、12 处。[样点坐标](CLOUDFALL-1.10.2.md)
- 现有特殊地形 303,718 项、火山 16,626 项、水幕沉殿 384 项、日阶神殿 9,124 项通过。回归覆盖图鉴和神器、物品栏、山地庇护帐、书柜、云天书典、钓鱼和盐晶工艺。
- 当前结果来自 Windows 固定目标的 Release 编译和原生生成验证。Android 7723 实景、探索表现与真实联机待验证。

## 2026-11-22 · 1.10.1 山地庇护帐睡觉修复

- 固定目标检查通过。设置 `FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2` 后，使用 SDK 9.0.300 执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17`，0 警告、0 错误。
- 对编译 DLL 执行 `Test-MountainShelter.ps1`，1,777 项通过。`Build-NetMod.ps1` 全量回归和统一包校验通过；人物界面睡觉按钮在帐内改走庇护帐入睡流程，清除点击标记以阻止原版漏风判定。
- `荒野探险家-1.10.1.netmod` 与 `荒野探险家.netmod` 字节一致，SHA-256 为 `DF63E4519998904E412A995122F6AA0AB2C75DC016FFDC6EB7F8206532072326`。包内 `Assets/Blocks/MountainShelter.csv` 的 SleepSuitability 为 1，`SCIEPort.dll` 文件版本 1.10.1.0。
- Android 7723 实际触屏点击、单机/主机/普通客户端的真实睡觉同步待验证。

## 2026-11-22 · 1.9.0 地形图鉴与地貌材料

- 固定目标 `Net_x25.01.17` 的程序集哈希、ABI 和 895–897 的原生 ID 校验通过。设置 `FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2` 后，使用 SDK 9.0.300 执行 `dotnet build SCIE-Port/artifacts/terrain-guide-staged/source/SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/terrain-guide-staged/build --nologo`，0 警告、0 错误。
- 特殊地形固定目标 331,692 项通过，三种新方块在五类地貌落地，自身掉落和冰面摩擦通过。另有火山 16,626 项、水幕沉殿 384 项、日阶神殿 9,124 项通过。五张新图块完全不透明，旧图集区域像素一致，新图集 SHA-256 为 `F80E3134A0D0312A85E28AF9053D28170389D82A00E6B27D7DB5B7AAAE9FE31C`。
- 神器图谱原生行为 517 项、物品栏 335 项通过。云天书典共用的原生界面测试 30,292 项通过，含地形 46 条、现实来源 17 条、320×240 / 375×812 / 812×375 的阅读布局、完整换行和触屏目标。云天书典逻辑 627 项、双人庇护帐 1,777 项、钓鱼 40 项、书柜及盐晶工艺回归通过。
- 交付本地源码及 Release 编译验证。Android 7723 的实际画面、来源按钮行为、触屏操作与真实联机待验证。

## 2026-11-22 · 1.8.0 地形盘点与盐晶工艺

- 从 Git 索引快照运行 `Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17`，通过 Windows 固定目标 `Net_x25.01.17` 的程序集哈希、加载器 ABI 和 898、899 的原生 ID 检查。设置 `FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2` 后，使用本机 SDK 9.0.300 执行 `dotnet build SCIE-Port/artifacts/salt-crafting-staged/source/SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/salt-crafting-staged/build --nologo`，0 警告、0 错误。
- `Test-SaltCrafting.ps1` 使用原生方块数据加载和配方匹配器检查两条合成、缺少材料拒绝、注册唯一性、盐晶不可放置、灯可放置、12 级光源与原生掉落。物品栏通过 329 项，构建输出的两份地质 CSV 和图集与源码一致。图集 SHA-256 为 `049A180DE6D528CAABD60A8A214A336494A14D967DC995B21A7E1CB1F93DF62C`，旧 12 张材质像素逐字节一致。
- 固定目标回归通过。特殊地形 331,680 项，火山 16,626 项，水幕沉殿 384 项，日阶神殿 9,124 项，山地庇护帐 1,777 项，云天书典逻辑 627 项及固定目标 30,085 项。书柜模型、配方与碰撞检查通过，钓鱼固定目标 40 项通过。
- 本次交付本地源码和 Release 编译验证。Android 7723、实际显示与触屏合成、真实联机待验证。

## 2026-11-22 · 山地庇护帐天窗、窗帘和蓝色内饰

- 固定环境检查通过。执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/mountain-shelter-views-20261122 --nologo`，0 警告、0 错误。
- `Test-MountainShelter.ps1` 通过 1777 项。核验原生顺时针绕序、窗面开合后无遮挡视线、透明批次保留预乘 Alpha、四朝向碰撞、真实游戏射线按面区分窗帘和灯、远程请求序列化、两块天窗同步及窗灯状态独立。家居原生 911 项及物品栏 325 项通过。
- Android 7723 实机显示、触屏及真实双端联机待验证。原安装包 SHA-256 与上一轮记录一致。

## 2026-11-22 · 山地庇护帐修复

- `SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17` 通过。执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 -o SCIE-Port/artifacts/mountain-shelter-fixes-20261122 --nologo`，0 警告、0 错误。
- 按编译 DLL 执行 `Test-MountainShelter.ps1`，737 项通过。核验四朝向的中间通道和地布颜色、实心方块旁的原生地形网格、原生 CSV 手持配置及模型范围、从帐内实际射线点击睡垫、创造模式满精神入睡、生存疲劳判定、关门受阻时的回退、同时争用和两门闭合时的防护。家居原生 911 项及物品栏 325 项通过。
- Android 7723 实机显示、触屏和真实联机待验证。本轮执行源码编译和回归，原安装包 SHA-256 与上一轮记录一致。

## 2026-11-21 · 1.7.0 双人折叠山地庇护帐

- 固定环境通过。索引快照构建命令为 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File artifacts/mountain-shelter-1.7.0/source/SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir artifacts/mountain-shelter-1.7.0/output`。Release 0 警告、0 错误，完整回归和统一包检查退出 0。
- 对成品 DLL 执行 `Test-MountainShelter.ps1` 的 352 项检查通过。使用原生地形、睡眠、网络数据流和光照更新器验证跨区块一格高差搭建、未生成区块拒绝、写入中断回滚、原生光源开关、连接鉴权、独立铺位、占满拒绝、动物伤害与击退拦截、破坏后唤醒和回收。均在隔离的内存世界执行。
- 本地 Android 快照中解析新模块 228 个游戏、引擎、实体和留存 BCL 成员，0 缺失。两个统一包逐字节一致，共 232 项、13,135,501 字节，SHA-256 为 `C8469A05E4999EFAD42BC8D932D81B804E1906B57DF6007896487E835AD751B0`。相对 1.6.0 仅新增庇护帐 CSV/XDB 并更新 DLL 和版本元数据，旧资源逐项一致。
- Android 7723 触屏、实际夜间画面与真实双机联机待验证。验收包括两人各自关门和控制灯、同侧抢位、狼或熊贴帐攻击、支脚上方存读档、天亮离开并收回。

## 2026-11-21 · 1.6.0 海岸与高地奇景

- 固定环境检查通过：`powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17`。从 Git 索引快照执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File artifacts/terrain-1.6.0/source/SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir artifacts/terrain-1.6.0/output`，Release、完整回归和统一包校验通过。
- 两组固定种子共抽样 18,818 个区块，18 种小型地标都进入过候选，周围两圈区块（含斜向）内无重复同类候选。固定条件各抽 400 个种子，暖湿内陆出现 10 种奇景，浅海台地 3 种，寒冷高地 4 种。对应最高频型分别为 41/341、122/341、99/341，1.5.0 分别为 50/341、181/341、122/341。
- 固定目标专项 331,680 项检查通过。验证两座礁池围岸和液面顶标志、草岛周围留水、峡湾五格宽至少三格深的连续水路、八种新地貌落地及已保存区块跳过。
- 种子 `HighVolcano` 的大陆模式四种地标样本中心 X/Z 为潮缘礁池 `680,-120`、湿地草岛 `1000,40`、雪线风脊 `-1288,-136`、红岩窄缝 `2120,2248`。四种跨区块奇景样本为寒崖峡湾 `2568,-104`、断云桌山 `1640,1256`、浅海礁道 `-248,440`、雪脊冰阶 `2056,-72`，Better 样本分别为 `6024,-120`、`4360,136`、`-248,440`、`2056,-72`。测试各模式抽样 4,624 个区域，并确认样本中心与相邻区块均有写入。
- 书柜、五分类、钓鱼、云天书典、火山及两处遗迹回归通过。两份安装包字节一致，共 230 项、13,125,645 字节。相对本地 1.5.0 统一包仅更新 `modinfo.json` 和 `SCIEPort.dll`。SHA-256 为 `89BE2DA5D03C929F771F96401D9BADBEF9C1B1CA00D80B4B1A525E1580396032`。
- Android 7723、实际探索频率和真实联机 **待验证**。

## 2026-11-21 · 1.5.0 奇景候选

- 固定环境与 ABI 检查通过：`powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17`。从 Git 索引快照执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File artifacts/wonders-1.5.0/source/SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir artifacts/wonders-1.5.0/output`，Release、完整回归和统一包校验通过。
- 四种地形分别固定高度、湿度、温度与距海距离，在同一区域换 400 个种子。对 1.4.0 和 1.5.0 的实际构建调用同一测试，各组均有 341 个选址。暖湿内陆与近海沙地各由 8 种增至 9 种，最高频型由 77/341 降至 50/341。浅海台地由 1 种增至 2 种，最高频型由 341/341 降至 181/341。寒冷高地由 2 种增至 3 种，最高频型由 222/341 降至 122/341。同一种子从区域不同区块进入时，最终坐标与类型相同。这些是固定地形夹具数据，实际频率随地图变化。
- 地形专项 307,733 项检查通过。验证石桥净空、潟湖原生液面/封闭围岸及阻挡整池回退、蓝洞水深和环礁。原生大陆、Better 模式各抽样 900 个区域，并对四种新奇景检查相邻两块区块的地貌写入与跳过存档区块。种子 `HighVolcano` 的大陆四处样本 X/Z 为三桥天坑 `1048,1432`、白沙蓝潟 `3320,-120`、环礁蓝洞 `-248,440`、冰川长脊 `4664,-88`，Better 样本分别为 `2568,504`、`3320,-120`、`-248,440`、`3704,1480`。
- 固定目标水幕沉殿 384 项、火山 16,626 项和日阶神殿 9,124 项回归通过。Android 7723 实机、实际探索和真实联机 **待验证**。
- 书柜、五分类、钓鱼和云天书典回归通过。两份安装包字节一致，共 230 项、13,122,905 字节。相对本地 1.4.0 统一包仅更新 `modinfo.json` 和 `SCIEPort.dll`。SHA-256 为 `A8C23A185E6FE0C5740360B090662A211D866303F9EF5224B7F495D9C2E4C3C8`。

## 2026-11-20 · 1.4.0 地表与奇景

- 固定环境检查通过：`powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17`。从 Git 索引快照执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File artifacts/terrain-1.4.0/source/SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir artifacts/terrain-1.4.0/output`，Release、完整回归和统一包校验通过。快照引用本机授权上游目录。
- 比较两个固定种子共 18,818 个区块的候选。1.3.0 中 10,977 个区块保留候选，1.4.0 中为 6,773 个，14 种均出现。新规则下两圈区块内无同类候选，含备选和斜向。同样窗口复算旧规则时有 16,063 对区块共享同类候选。计数仅涉及生成器候选，游戏内还需通过地表校验。
- 固定目标地形专项共通过 304,270 项检查，覆盖实际地形落地、跨区块写入、备选、写入范围及旧区块跳过。种子 `HighVolcano` 的大陆样本区块中心 X/Z 为碎石坡扇 `2184,-104`、草覆岩丘 `904,824`、冻土石纹 `2008,-104`。三种奇景的大陆样本中心为花岗岩穹丘 `1288,1096`、冲蚀沟壑 `1608,648`、冰蚀围谷 `264,1032`，Better 样本为 `2424,1048`、`1608,648`、`696,1256`。
- 书柜、五分类、钓鱼、云天书典与三项原有火山及遗迹回归通过。两份包字节一致，共 230 项、13,121,209 字节。相对本地 1.3.0 统一包只更新 `modinfo.json` 和 `SCIEPort.dll`。SHA-256 为 `F235072BF9DF7FCDF9BF5DC92C10473ABE5C7A1A8D629E8DAC7657EBC2030C1B`。
- Android 7723、旧世界实际过渡和真实联机 **待验证**。[生成规则](SURFACE-WONDERS-1.4.0.md)

## 2026-11-23 · 1.7.5 金字塔落地与取消外部楼梯

- 重塑 `PyramidSite.Choose`：基准高度改为入口正前方 (local 37,9) 自然地面 − 1（并要求 `frontY >= 33` 以维持存档校验的 `baseY >= 32`）。门口 local y=1 与沙地齐平，实体基座 local y=-14..0 全部埋于地下，阶梯四棱锥从地面直接升起。墓室布局移除 `Approach()` 外部引道，旧版迷宫布局保留以兼容旧存档；`ApproachFloor` 新站点恒为 0。
- 更新 `PyramidNativeProbe.CheckGroundEntrance`：验证 `ApproachFloor==0`、门口世界高度与 native 地表相差 ≤1 格、门前 local z0..9 无人工石灰岩/大理石台阶铺面。
- 执行 `dotnet build SCIEPort.csproj -c Release`，0 警告、0 错误；`Test-TidePalace.ps1` 全部通过：金字塔固定目标 **14,955**（原 14,832，因基座改由自然地形承载而增加）、守卫/装饰 421 项、25 种子迷宫连通（634–824 步）、装饰每层 87/90/107 格、火山 77,829、潮汐宫殿 384、特殊地形 126,134 均保持通过。站点数 Continent 8 / Island 1 / Better 8（每 256 区域）。
- Android 7723 下金字塔落地观感、门口蹲伏进入、渲染与真实 Local/Server/Client **待验证**。[装饰方案](PYRAMID-DECOR-PLAN.md)

## 2026-11-23 · 1.7.4 金字塔装饰地形接入

- 重新设计 `PyramidLayout` 的装饰管线：三层迷宫 192 个房间中，除入口房与已有标志物的藏器室房外，每房按 `(seed, level, cell, slot)` 无状态哈希在地面四角放 1–2 件，主题按层变化；墓室/藏器室保留原 anchors；无迷宫的旧版布局补齐同样九种方块。所有摆放只写完整布局中确认为空气的单格，房间中心、通道、机关和奖台不占用。
- 执行 `scripts/Build-NetMod.ps1 -GameDir 'E:/SCNET/SCNETx25.01.17' -Configuration Release -OutputDir 'E:/Survivalcraft2/SCIE-Port/artifacts/pyramid-decor-terrain-1.7.4'`，退出 0，Release 编译 0 警告、0 错误；品牌契约、127 行创造栏 CSV、XDB、统一包、书典、绘卷及全部既有回归通过。包内 `modinfo.json` 为 1.7.4。
- 金字塔原生测试（`Test-TidePalace.ps1`）：守卫/装饰检查由 217 增至 **421** 项，新增每层装饰数量（87 / 90 / 107 格）、192 处房间中心保持空气、旧版布局九种 kind 全部出现；25 种子迷宫最短路径仍为 634–824 步，金字塔固定目标 14,832、火山 77,829、潮汐宫殿 384 等全部保持通过。正反切片顺序的完整布局逐格一致。
- 两份安装包字节一致：`荒野探险家.netmod` / `荒野探险家-1.7.4.netmod`，253 个条目、13,507,999 字节，SHA-256 `09DF47FD28FD26FC182726B8C816351F6B2A6640C8476FB6A87FB965014AC996`。相对 1.7.3 仅 `SCIEPort.dll` 与版本元数据变化，资源条目不变。
- Android 7723 下每层房间的实际密度、渲染、碰撞、触屏开棺/点火交互与真实 Local/Server/Client **待验证**。[装饰方案](PYRAMID-DECOR-PLAN.md)

## 2026-11-23 · 1.7.3 埃及墓葬装饰

- 执行 `scripts/Test-Environment.ps1`，原生 260 方块常量无冲突，903–1023 保留区间有效。
- 执行 `scripts/New-PyramidDecorAssets.py` 生成 14 个原创 Y_UP 模型（3200 三角形）与 512×512 不透明图集；`scripts/Test-PyramidDecorGeometry.py` 静态校验（有限/非退化几何、独立索引、单 tile UV、opaque PNG）通过。
- 执行 `scripts/Test-PyramidDecor.ps1`：目标 Engine `ModelData.Load` 实际导入 14 模型/3200 三角形（骨骼=1、网格/三角形数与 manifest 一致），512×512 图集原生解码通过；方块 ID 947 注册检查通过。
- `dotnet build SCIEPort.csproj -c Release` 0 警告、0 错误。
- 金字塔原生测试（`Test-TidePalace.ps1`）：守卫检查由 207 增至 **217** 项，新增 9 种装饰 kind 的墓室布置断言与总数断言；迷宫 25 种子连通、金字塔固定目标 14832、火山 77829 等全部保持通过。装饰避开路线终点 (61,-11,62)，未破坏任何房间连通。
- 实现要点：`Terrain.ContentsMask=1023` 硬上限，九种装饰共用索引 947，DATA 位编码 kind/变体/状态/旋转；石棺与火盆经 `SubsystemPyramidDecor` 在权威端 `ChangeCell` 切换状态位，无新网络包。
- 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir 'E:/SCNET/SCNETx25.01.17' -Configuration Release -OutputDir 'E:/Survivalcraft2/SCIE-Port/artifacts/pyramid-decor-1.7.3-final'`，退出 0，Release 编译 0 警告、0 错误；品牌契约、127 行创造栏 CSV、XDB GUID/继承、完整统一包与全部既有回归通过。包内 `modinfo.json` 与 csproj 均为 1.7.3。
- 两份安装包字节一致：`荒野探险家.netmod` / `荒野探险家-1.7.3.netmod`，253 个条目、13,507,501 字节，SHA-256 `98457D7BF1BD631C32EF7E5EB90B143DEFF4AC1074167742B3A67EDF62C5020E`。相对 1.7.2 增加 `PyramidDecor.csv`、`PyramidDecor.png` 与 14 个装饰模型，并更新 `SCIEPort.dll`、`modinfo.json`、`Pyramid.xdb`。
- Android 7723 渲染、碰撞盒、朝向、触屏开棺/点火交互与真实 Local/Server/Client **待验证**。[装饰方案](PYRAMID-DECOR-PLAN.md)

## 2026-11-23 · 1.7.2 守卫强度与技能

- 执行 `scripts/Test-Environment.ps1`，Windows 目标程序集哈希与 Net_x25.01.17 ABI 检查通过。
- 执行 `dotnet build SCIEPort.csproj -c Release`，Release 编译 0 警告、0 错误。
- 金字塔守卫 207 项原生检查通过，覆盖木乃伊/法老的新攻击抗性、攻击力、步行速度、追击时长、火焰抗性与 Loot 掉落表；法老血量改为 480，圣剑/雷神击杀次数断言同步更新。
- 新增技能在权威端结算：木乃伊「裹尸缠绕」（近战 +4、命中定身 0.7 秒，8 秒冷却）、法老「法老诅咒」（3 跳 × 7 攻击点数）、「太阳裁决」（0.8 秒后半径 4 格 25→10）与「亡者号令」（12 格内木乃伊攻击力 +20%）。离线探针不触发真实攻击 Hook，技能命中、定身与联机表现 **待验证**。
- Android 7723 实机战斗、触屏表现与真实 Local/Server/Client **待验证**。[守卫规则](PYRAMID-GUARDIANS-1.5.0.md)

## 2026-11-23 · 1.7.0 石灰岩金字塔与环壁火山

- 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17`，目标程序集与公开 ABI 检查通过。
- 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/tomb-volcano-1.7.0`，退出 0，Release 编译 0 警告、0 错误。书柜、五分类、钓鱼、云天书典等统一包回归通过。
- 金字塔通过 14,832 项原生检查。模拟原生第四阶段装饰会让旧表拒绝目标格的用例，确认提前预检后可完整落下切片。检查覆盖受保护块、已保存区块、负坐标、切片顺序和三种地形的封闭性、入口及陈列器。25 个布局种子的墓道最短路径为 634–824 方格步，旧 1.6 记录仍按旧几何绘制。
- 守卫通过 189 项原生检查，覆盖缺失远处切片时触发入口木乃伊、生成点所在切片缺失时跳过、其余七个木乃伊点位、单一法老、占位与净空以及重载不重复生成。
- 火山通过 77,829 项原生检查。覆盖三种变体的整圈山脊、山脊下旧通道高度的岩基、余火型池床、137 格液面和围岸、跨区块顺序以及保存区块保护。
- 两份安装包字节一致，237 个条目、13,226,597 字节，SHA-256 为 `2F4BAD821E6ADA6C27E9EDBEB29B2DE97B7D1370579B2A092EA914858349D2CD`。与 1.6.0 运行包逐条比较，仅主 DLL 和版本元数据不同。
- Android 7723 实机、已有存档的实际守卫行为及房主和客户端同步 **待验证**。[复测点](TOMB-VOLCANO-1.7.0.md)

## 2026-11-23 · 1.6.0 日阶迷宫

- 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17`，Windows 目标程序集哈希与 ABI 检查通过。
- 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/pyramid-maze-1.6.0`，退出 0。Release 编译 0 警告、0 错误，原有地形、书柜、五分类、钓鱼与云天书典回归通过。
- 金字塔原生检查 14,639 项通过。25 个布局种子均有唯一 1×1 开口和 192 个可达小间，正门到藏器室的最短路径为 632–822 方格步。大陆、岛屿与 Better 的实际生成验证了门前石阶、地形围合、藏器室与一次性神器陈列。还检查了原生玩家蹲行包围盒、负坐标、相反切片顺序、旧区块拒绝、表外占用中止整片以及客户端拒绝生成。
- 守卫原生检查 187 项通过，覆盖单机和房主的八只木乃伊与唯一法老、其他高度与点位占用、存档恢复、一次性生成和旧神殿封印进度。
- 统一包及版本副本字节一致，共 237 个条目、13,226,061 字节。SHA-256 为 `24E2EA7A4F3B87C90892710ED87AC6888D0372737466BA1328A6629008860EAA`。与 1.5.0 的运行包逐条比较，只有 `SCIEPort.dll` 和 `modinfo.json` 的字节不同。
- Android 7723 的蹲行进出、石阶实机通行、战斗和真实联机同步 **待验证**。[复测点](PYRAMID-MAZE-1.6.0.md)

## 2026-11-23 · 1.5.0 日阶神殿守卫

- 仓库根目录执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17`，目标 Windows 程序集哈希与 Net_x25.01.17 的公开 ABI 检查通过。
- 执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/pyramid-guardians-1.5.0`，退出 0。Release 编译 0 警告、0 错误。书柜、五分类、钓鱼、云天书典、天工绘卷和既有地形回归通过。
- 守卫专项 75 项检查通过。目标引擎载入两个模型、图集与有效 XDB，并在无图形设备的原生 Project 中创建两种实体。测试覆盖负坐标、25 个切片齐备、房间高度、净空、实体占位、Local 与 Server 生成、Client 拒绝生成、藏器室解锁、旧存档缺省值、保存重读及一次性生成。既有金字塔选址、路线、机关与奖励的 9,124 项检查通过。
- 两个安装包字节一致，含 237 个条目、13,224,285 字节。SHA-256 为 `B1C2DB1214B2725A9C82A72E0D7EBD4D508A412C1873D43799658C695D2D8FC3`。包内守卫 XDB、两套模型与贴图和源码资源逐字节相符。
- Android 7723 的画面、实际寻路与战斗、游戏内保存与读档及真实房主与普通客户端同步 **待验证**。[守卫复测点](PYRAMID-GUARDIANS-1.5.0.md)

## 2026-11-22 · 1.4.1 沉船、飞艇与浮空岛

- 从 `SCIE-Port` 目录执行 `powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Build-NetMod.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release -OutputDir 'D:\Dev\Survivalcraft2\SCIE-Port\artifacts\scenery-1.4.1'`，退出 0。固定 Windows 三程序集（net472 / API 1.42 / SC 2.4.10.6）、Release 构建、全部既有回归、统一包与版本副本校验通过；编译无警告。
- 规则测试 `tests/SCIEPort.Scenery.Tests` 通过 857,139 项检查：世界种子确定性、海洋/陆地高度带、四分之一旋转体积守恒、跨区块裁剪稳定、沉船全在水下、空中场景净空、AABB 包含体素、方块 ID 完整、每 512 格区域至多一座天空地标、出地标区域不超过 70%、相邻天空地标至少相隔 256 格、每个天空地标恰好一个奖励陈列器。
- 资源守卫与固定目标原生探针 `scripts/Test-Scenery.ps1` 通过：`Scenery.csv` 6 行 / 10 个图集格 / 512×512 PNG；原生 28,435 项检查使用目标 `Engine.dll`、`EntitySystem.dll`、`Survivalcraft.exe` 和内存 Terrain，覆盖真实 `TerrainChunk` 写入、海床不被覆盖、沉船替换水且不露出水面、飞艇/浮空岛保持净空、飞艇与浮空岛各含一个陈列器、客户端与 Nihility 跳过、正逆序区块生成一致、固体障碍不被覆盖、单区块预算及生成异常不破坏原生地形。
- `Test-PortInventory.ps1` 通过 338 项目标 API 检查 / 126 个实际方块分类、807 项分类与槽位规则：六个新方块可反射实例化，分类为 `SCIEPort.Structures`，创造变体不逃逸专用 Tab。
- 场景方块使用本工作区空闲编号 880–885；978–983 已被苹果木与特色树木占用，1014–1020 为古建、1021 猫生成器、1022 沉殿机关、1023 日阶机关，1024 起超出目标 `BlocksManager` 的 1024 槽数组。
- 奖励发放使用新增 `SubsystemScenery`（`Assets/Database/Scenery.xdb` 注册）与既有 `ShrineWorld.TryStock`：仅主机或本地发放，区块未就绪时等待，陈列器被破坏或已有实体时不再补发，未发放奖励写入 `Scenery` 存档键。Windows 编译与静态检查通过；实机发奖与联机同步 **待验证**。
- 统一包与版本副本字节一致：`荒野探险家.netmod` / `荒野探险家-1.4.1.netmod`，233 个条目、13,150,720 字节，SHA-256 `93B394E402A23370092DAFFF218465146DB5A1CEC16483C0D3435FB64557C3F0`。相对 1.3.0 增加 `Assets/Blocks/Scenery.csv`、`Assets/Textures/Scenery.png` 与 `Assets/Database/Scenery.xdb`，并更新 `SCIEPort.dll`、`modinfo.json`。
- Android 7723 实机、触屏放置六种新方块、长期世界分布、现有世界的已加载区块回填、奖励实际领取及真实 Local/Server/Client 联机 **待验证**。[奇幻地形专项](SCENERY-1.4.1.md)

## 2026-11-20 · 1.3.0 特殊地形

- 从仓库根执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/special-terrain-1.3.0`。固定目标依赖与 ABI 检查、Release 编译、完整回归及包校验通过。
- 专项原生测试通过 126,134 项检查。对两个世界种子各抽样 9,409 个区块，分别有 5,445、5,532 个区块保留候选；各组均覆盖 11 种，东西南北相邻区块无同类候选。测试还涵盖备选落地、障碍拒绝后无部分写入、区块与高度边界、旧区块跳过、天坑出口和近岸浅水间距。
- 大陆原生区块测试使用 `HighVolcano`。六种小地标的测试区块中心 X/Z 分别是立石环 `1480,-40`，风蚀蘑菇岩 `-88,24`，冰塔林 `-1240,-408`，沙丘脊 `56,1256`，海蚀柱群 `1704,-184`，天坑 `1192,-8`。测试使用原生四阶段和地标生成器。
- 同种子在大陆 400 个区域选到 6 处柱状节理台地和 6 处干峡谷，Better 各选到 1 处与 2 处。大陆跨区块样本中心为 `88,2616` 和 `2632,680`，Better 为 `2040,2440` 和 `-88,2936`。每个样本确认相邻两个原生区块都生成对应材料。
- 水幕沉殿 384 项、火山 16,626 项、日阶神殿 9,124 项原生回归通过，书柜、五分类、钓鱼和云天书典通过整包检查。两个安装包字节一致，共 230 项、13,119,480 字节，SHA-256 为 `21144D1C0C2EA55766177A4462B78A3748A0F2EA5A92A1DA95E362CAD3631825`。与 1.2.0 的包逐项比对，仅更新 `SCIEPort.dll` 和 `modinfo.json`。
- Android 7723、实际游玩分布和真实联机 **待验证**。[生成规则](SPECIAL-TERRAIN-1.3.0.md)

## 2026-11-20 · 1.2.0 日阶神殿

- 从仓库根执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/pyramid-1.2.0`。目标环境校验、Release 编译、完整回归和包检查退出 0，编译 0 警告、0 错误。
- 日阶神殿通过 9,124 项固定目标程序集检查。使用 `SunPyramid` 在大陆、岛屿和 Better 各采样 256 个区域，分别找到 8、1、8 个候选，每种模式通过原生入口完整写入 25 个新区块。测试覆盖旧区块回避、断桥与落坑返回、东廊和上层路线、六种封印排列、三叉戟排除、9,000 次奖池抽样、隔墙拒绝、单人及主机领取、取出和重读后禁止重复装填。
- 通过水幕沉殿 384 项和火山 16,626 项原生专项回归。整包以相同字节生成两份，共 230 项、13,113,830 字节。SHA-256 为 `38127262DC34558CEC512A28130E6574214DEC08061F3162D5A51C18ADF73C36`。两版包对比保留了 1.1.1 的全部资源，新加金字塔数据表、数据库和机关贴图。
- Android 7723 实机、画面及跳跃手感、真实联机 **待验证**。[生成规则与入口坐标](PYRAMID-1.2.0.md)

## 2026-11-20 · 1.1.1 高地火山口

- 从仓库根执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/volcanoes-1.1.1`。固定目标环境、Release 构建、完整回归和包检查退出 0，编译 0 警告、0 错误。
- 火山专项通过 16,626 项检查。固定 Windows 目标生成器对大陆、Better 和 3072×3072 格岛屿各采样 400 个区域。大陆为冷却 12、余火 10、三色 1，Better 为冷却 8、余火 4，岛屿为冷却 9、余火 7。完整生成 16 座火山，验证山脊开口、五格路径范围内一格以内的通行高差，以及余火型原版第四阶段后仍保留的 137 格裸露岩浆。还检查池底与四向围岸、外部方块打断时整池跳过、已加载区块保留、负坐标、跨区块写入顺序。
- 主包与版本副本字节一致，共 227 条目、13,094,446 字节。SHA-256 为 `47AB8F4EEE4C93ECBE6B553DC17FE955DB6DE1BC707E3E12F96075DF404B01BF`。与 1.1.0 比较，更新的包条目是 `SCIEPort.dll` 和 `modinfo.json`。水幕沉殿 384 项检查，以及书柜、五类创造栏、钓鱼和云天书典回归通过。
- Android 7723 的实机观感、控制、岩浆演化和真实联机 **待验证**。[首测种子与坐标](GEOLOGY-VOLCANOES-1.1.1.md)

## 2026-11-20 · 1.1.0 水幕沉殿

- 从仓库根执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/tide-palace-1.1.0`。环境检查、Release、既有自动回归和包校验退出 0，编译 0 警告、0 错误。
- 沉殿专项通过 384 项检查。用固定目标实际地形生成器，在大陆、岛屿和 Better 模式各采样 100 个区域，分别有 18、21、18 个候选。每种模式逆序生成三个完整宫殿，共 108 个新区块切片。检查了负坐标、旧存档区块重叠、纯客户端隔离、空气口与水幕侧漏、开闸前后路线及回程竖井。
- 检查全部 26 种潮轮解、原生机关绑定、235 请求的 13 字节有效负载、普通客户端身份绑定和隔墙拒绝。Local 与 Server 隔离夹具均通过一次装填、取空和拆除后读回状态检查。原有书柜、五类创造栏、钓鱼、绘卷、云天书典和陈列器回归通过。
- 两份安装包字节一致，共 227 条目、13,094,021 字节，SHA-256 为 `648B03A3C75DED596591D1B31B363FA7302F9901ADD267AD0C3585192DB5A21B`。包内只有一个 SCIEPort.dll，沉殿 CSV、XDB 和像素图集与源文件一致。
- Android 7723 的触屏、氧气时长和水下观感，以及真实联机和晚加入同步 **待验证**。[生成、路线与首测种子](TIDE-PALACE-1.1.0.md)

## 2026-11-20 · 1.0.1 植物物品大小

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -OutputDir E:\Survivalcraft2\SCIE-Port\artifacts\plants-1.0.1` 退出 0，Release 编译 0 警告/错误；目标程序集植物几何、尺寸与生命周期测试通过（1,071,251 项）。使用 Test-PlantsGpu.ps1 按原生掉落物 size=0.3 渲染浆果、苹果、椰子、猴面包果和椰子叶，对比图见 artifacts/plants-1.0.1/gpu/plant-pickable-sizes.png。安装包 SHA-256 `7F43208F38E7C8D5046EAEAFCB9CA9196A1414968C10AE01B667388989B0F182`。Android 实机和真实联机待验证。

## 2026-11-20 · 1.0.0 主线合并

执行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -OutputDir E:\Survivalcraft2\SCIE-Port\artifacts\merge-1.0.0-final`，退出 0，Release 编译 0 警告、0 错误；环境和数据库、蓝图、古建、动物模型导入以及动物食物/鸡蛋/权限检查通过。安装包 SHA-256 `620E9FCF80E9AC73360EE98E4B4F0C8FB811FE74E7EA2DBB4DD3152102C82DEF`。Android 实机、真实世界与联机待验证。

## 2026-11-19 · 0.99.2 修复世界加载

- 使用 0.99.0 和 0.99.1 的实际安装包，在固定 x25.01.17 的 `SubsystemBlockBehaviors.Load` 中复现 `Required subsystem Game.SubsystemBlockBehavior with name "WaterBlockBehavior" does not exist in project.`
- 0.99.2 的实际安装包通过原生加载流程检查。合并全部包内 XDB 后，`Project` 和 `GameProject` 均解析全部 22 个 CSV 行为名，原版水 18 和矿色水 1013 各绑定一次同一原生 `WaterBehavior`，双向被原生流体规则识别为同类。恢复旧名称时，两种配置均重现原异常。
- 执行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/world-load-0.99.2`。Release、完整自动回归和包校验通过。两份安装包字节一致，共 221 条目、13,037,539 字节，SHA-256 为 `9929DB4791D6BB536B4C0BE1EE686295F45BA055470B5E3CB2420F23BBF0267B`。
- Android 7723 实机打开原世界与真实联机 **待验证**。

## 2026-11-19 · 0.99.1 直升机座舱

- 从仓库根执行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/helicopter-cockpit-0.99.1`。固定环境、Release、完整自动回归和包内容校验通过。构建时为静态数据库校验补录了 x25.01.17 自带的 `Subsystem` 模板 GUID，供地质模块的现有继承项解析。
- 8,119 项直升机飞行规则和 110 项目标程序集检查通过。目标检查覆盖原生 XDB 合并、双座眼位、视线输入和俯仰侧倾、切换第三人称、离座及死亡恢复、玻璃隔离、仪表读数和既有触控布局。原生 Engine 导入 7 骨骼、6 网格，Windows Engine/OpenGL 合成渲染检查驾驶位、副驾和机身外观。
- 安装包与版本副本逐字节一致，共 221 条目、13,037,545 字节。校验了直升机 DAE、PNG、XDB 和声音文件的包内字节。SHA-256 为 `DD76184500F080A32A8B18FCA0033C6E1AD79E691EC2F0D475716DCCBA3CC79B`。
- Android 7723 触屏、真实联机、旧世界载入与长时间飞行 **待验证**。[座舱与验收步骤](HELICOPTER-COCKPIT-0.99.1.md)

## 2026-11-19 · 0.99.0 火山与地质奇景

- 从仓库根执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=E:/SCNET/SCNETx25.01.17 -o E:/Survivalcraft2/SCIE-Port/artifacts/geology-0.99.0/build --nologo`。0 警告、0 错误。复用 `Build-NetMod.ps1` 的资源暂存和压缩步骤生成安装包和字节一致的版本副本。
- 安装包 221 条目、13,063,576 字节，包含新 DLL、Geology CSV、XDB 和图集。SHA‑256 为 `2750698AD10FBBEC0B937CB11B81CB7B542DC12B6503AAD04519B1374F7D12E5`。
- 沿用用户亲自实测的安排，未运行自动测试或启动游戏。地貌出现率、跨区块接缝、水体、盐原湿光、手持与放置、多端兼容均 **待验证**。[地貌与方块](GEOLOGY-0.99.0.md)

## 2026-11-19 · 0.98.0 五种自然地形

- 从仓库根执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=E:/SCNET/SCNETx25.01.17 -o E:/Survivalcraft2/SCIE-Port/artifacts/landmarks-0.98.0/build --nologo`。0 警告、0 错误。复用 `Build-NetMod.ps1` 的资源暂存和压缩步骤生成安装包及版本副本。
- 安装包 13,036,826 字节，SHA-256 为 `2B16FEFEEC1BE6E54C64C7E1F72880D0EBE48FC54F49A0D793DC4FCCC2989112`。
- 沿用用户亲自测试的约定，本轮只编译和打包。自动测试、游戏内生成密度、水流、通行和联机均 **待验证**。[地形规则](NATURAL-LANDMARKS-0.98.0.md)

## 2026-11-19 · 0.97.0 竹制建材与竹林地标

- 从仓库根执行 `dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=E:/SCNET/SCNETx25.01.17 -o E:/Survivalcraft2/SCIE-Port/artifacts/bamboo-0.97.0/build --nologo`。编译报告 0 警告、0 错误。复用 `Build-NetMod.ps1` 的资源暂存和压缩步骤生成安装包及版本副本。
- 安装包 13,028,679 字节，SHA-256 为 `AE3D7C010B9B081F8512DFF4B2AF5C696DF4D389532792B768775F47A94658DD`。
- 按用户要求跳过自动测试与进游戏实测。合成、地标出现率、触屏和联机均 **待验证**。[合成与地标条件](BAMBOO-BUILDING-0.97.0.md)

## 2026-11-19 · 0.96.0 竹林与竹笋

- 从仓库根执行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/bamboo-0.96.0`。固定环境、Release（0 警告、0 错误）、全部回归和打包检查通过。
- 41 项竹子纯规则和 1,071,247 项固定目标植物检查通过。覆盖竹林完整高度、每区块根与竹笋上限、同种子复现、三阶段竹笋、空位阻塞、根部再生、砍断后原生掉落、世界上界与联机权限。原生 CSV 成功加载 932、933、1001。真实原版配方匹配函数接受 2×2 的四段竹竿并产出一块竹材。
- 十组 Windows Engine/OpenGL 合成预览通过。固定 Android APK 快照静态解析竹子和植物代码的 184 个外部成员，0 缺失。新增图集槽 3，其他 255 个槽位和 0.95.0 逐像素一致。
- 正式包及版本副本字节一致，218 条目、12,989,873 字节。变更包括 Bamboo CSV/PNG、统一 DLL、版本元数据和资源声明。SHA-256 为 `902CD709B3531A1EBCA748FEC40BCB2FAAC220ECFF571AB239251F0C3A9C7B58`。
- Android 7723 实机、真实旧世界与多人联机 **待验证**。[竹林和种植规则](BAMBOO-GROVES-0.96.0.md)

## 2026-11-19 · 0.95.0 四种特色树木

- 从仓库根执行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/trees-0.95.0`。固定 x25.01.17 环境、Release（0 警告、0 错误）、全套回归和包内容校验通过。
- 1,056,083 项固定目标植物检查通过。在 384 个新树种合成区块中按栖息地分别生成 23 棵高棕榈、34 棵椰子树、18 棵猴面包树、17 棵樱花树。检查了各树高度、空间阻塞、主机与普通客户端区分、椰子两颗自然落果上限、同一果串的自然落果与采摘、支撑和再生。原生 CSV 载入验证 14 个新 ID、创造栏和食物属性，猴面包果原生腐坏间隔为苹果的 3.25 倍。
- 九组 Engine/OpenGL 合成渲染通过。`gpu/four-tree-species.png` 展示实际树形和相对高度，`gpu/special-tree-materials.png` 展示木材和果实。对固定 Android APK 快照解析 237 个相关成员，0 缺失。
- 正式包及版本副本字节一致，218 条目、12,987,207 字节。相对 0.94.0 新增 SpecialTrees 的 CSV、XDB 和图集，更新 DLL、版本元数据及资源声明。SHA-256 为 `952A0BAA0518BB10ADD65B23C4E7F1557F3C7634DA2D45EF774823CE9ED14C04`。
- Android 7723 手机实机、真实单机世界和多人联机 **待验证**。[树种专题](SPECIAL-TREES-0.95.0.md)

## 2026-11-19 · 0.94.0 苹果木与树叶

- 从仓库根执行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/apple-0.94.0`。固定 Windows 目标环境、Release（0 警告、0 错误）、全套回归和包契约通过。固定目标原生方块表读取 260 项，最高 ID 263。978–980 可用。
- 725 项苹果纯规则及 1,052,713 项固定目标植物检查通过，覆盖五类栖息地的 640 个合成区块、季节、阻塞、两种旧树迁移顺序、旧挂果和采后状态、客户端隔离、原生木材方向、脱落和采摘。原生 BlocksManager 实际载入五条 CSV，验证创造栏、碰撞、木材配方类别与木材行为绑定。
- 同字节的包内 DLL 通过七组 Engine/OpenGL 渲染，其中四组显示新苹果树和方块。Android APK 快照静态核对 206 个苹果与植物引用成员，0 缺失。构建、渲染和接口检查输出位于 `artifacts/apple-0.94.0`。
- 双份安装包字节一致，共 215 个条目、12,962,080 字节。相对 0.93.0 修改 DLL、版本元数据、Apple CSV/PNG 和资源声明。SHA-256 为 `E1D2D9D4A03B02E04C9760A16AAFC1E6E893952E8B4AEFAF99DEAF8F7F2251EA`。
- Android 7723 实机、真实旧世界和多人会话 **待验证**。[方块和迁移说明](APPLE-TREE-0.94.0.md)

## 2026-11-18 / 0.94.0：共同主线整合

完整合并本地0b9b7a0与GitHub main ba27dd0，16个冲突文件逐项解决，保留植物0.93生态、动物0.91生态、蓄力钓鱼、书典选书/JNI/EPUB/纸页/返回与空行修复、恒温床/壁炉、古建detail/home蓝图、书柜、五分类与统一书典。未纳入三个未完成骨龙文件，原件逐字节保持。

固定Windows Net_x25.01.17环境/哈希/ABI、完整net472 Release和统一包校验**已确认**；三个编译阶段均0警告/0错误。蓝图379359、植物1052680、钓鱼2526规则/40原生、动物11123规则/96原生、书典627核心/34944目标、家居496928规则/911原生、书柜40网格/5方块/4配方、五分类807规则/259原生检查及全部既有回归通过。上述为离线/原生隔离检查，非游戏房间执行。

移除废弃OnTerrainContentsGenerated Hook：植物在原生生成器第四阶段后生成，动物由原生SubsystemCreatureSpawn在更新线程生成；其余Hook、net472/API1.42/SC2.4.10.6、SCIEPort身份/旧ID/GUID/存档保持。包236仍20字节，采用完整蓄力/收线协议；各端统一0.94.0，旧版混用不支持。

218条目、单SCIEPort.dll，旧0.91.0全部216条目保留；新增两张书典纹理，206旧条目逐字节相同。212个源资产与构建快照逐字节一致；其中93个文本相对Git索引只有Windows检出行尾变化，二进制/纹理未改变。主包及0.94.0版本副本字节一致。

| 产物 | 字节 | SHA-256 |
|---|---:|---|
| 荒野探险家.netmod / 荒野探险家-0.94.0.netmod | 12989976 | `099984BD122A370BD2E59557C7529E8E149A7432A97530015AB668F30B4DB1CA` |
| SCIEPort.dll | 1055744 | `EA536B4C387FA3605C7FF83DA228EE909D9E782B743035E5502FFF98EE0DD387` |

本机留存Android三份BCL快照解析绘卷496和钓鱼87个成员，0缺失，MVID `48c195d8-4eac-4b59-aba7-9c2fd7949e3c`。这些检查不覆盖新书典完整System.Xml/平台程序集，未将远端既有Android审计记录冒充本次全量复测。Android7723、触屏/分辨率、旧世界和真实Local/Server/Client仍**待验证**。

命令、首次失败及纠正、边界和输出位置见[整合记录](MERGE-0.94.0.md)。完整构建退出0，日志`artifacts/merge-0.94.0/full-build.log`；独立包比对`package-check.json`，BCL日志`android-bcl.log`/`android-fishing.log`。源码只本地main提交，未push；该合并提交在GitHub可访问前不发布指向旧提交的Release。

## 2026-11-18 · 0.93.0 物品尺寸与植物生态

- 从仓库根执行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/plants-0.93.0`。三份固定 Windows 程序集指纹、Release 构建和完整包检查通过。编译报告 0 警告、0 错误。
- 725 项苹果规则检查和 1,052,680 项固定目标检查通过。使用原生内存 Terrain 覆盖五类合成栖息地、640 个新区块、同种子重现和单区块上限。128 个温湿草地样本生成 27 棵完整苹果树。另检查旧 DATA、支持块、阻塞、主机和客户端隔离、采后空枝、再生和掉落比例。
- 对包内同字节的 DLL 运行 `Test-PlantsGpu.ps1`，得到六组固定 Windows Engine/OpenGL 预览。对固定 Android APK 快照解析植物相关代码的 210 个外部成员，0 缺失。日志和预览在 `artifacts/plants-0.93.0`。
- 双份统一安装包字节一致，共 215 个条目、12,954,800 字节。与 0.92.2 逐项比较，更新了 DLL、版本元数据、六份植物 CSV 和 Apple XDB。SHA-256 为 `ED0F637E27372AF65869752DA8B5CF52CC29BDBDC6292A9EB0C392751AB94F5D`。
- Android 7723 实机、现有世界中的触屏种植与采摘、长期分布及真实联机同步 **待验证**。[完整种植与分布规则](PLANTS-0.93.0.md)

## 2026-11-18 · 0.92.2 云天书典段落间距

- EPUB 的 XHTML 提取会在段落和容器前后插入换行，嵌套容器和占位段落可能叠出多行空白。进入阅读页时把连续空行缩成一行，移除首尾空行，保留正文字符及普通断行。已有 EPUB、云端和缓存章节走同一显示路径。
- 0.92.1 DLL 在新增原生排版回归中仍显示额外空行。修复版通过最大字号下的中英文横屏 812×375 与竖屏 375×812 检查，夹具减少至少六行高度并保留原始章节文本。覆盖普通段落、混合换行符、空格占位和万行空白输入。
- 从仓库根运行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/codex-spacing-0.92.2`。环境、Release 构建（0 警告、0 错误）、完整回归和统一包校验通过。书典 627 项核心检查和 35,808 项固定目标检查通过，最终 DLL 对固定 Android 快照解析 533 个外部成员，0 缺失。日志见输出目录的 `full-build.log`、`android-final.log` 和 `old-reader.log`。
- 正式包与版本副本字节一致，共 215 个条目、12,952,397 字节。相对 0.92.1 只替换 `SCIEPort.dll` 和 `modinfo.json`。最终 SHA-256 为 `982A268571EEF02CDF0AEA38688F0EB078229A65600CE48A727CACCC735A6794`。
- Android 7723 实机、截图对应的 EPUB 文件与真实联机 **待验证**。

## 2026-11-18 · 0.92.1 云天书典返回书库

- 用固定 Windows SCNET Net_x25.01.17 的原生控件复现。0.92.0 在点击返回后的第一帧以临时宽度测量新建书目。原生 `LabelWidget.UpdateLines` 的省略分支在字体量得 0 个可放入字符时反复处理同一段文本。旧 DLL 在 320×240 复现，夹具等待 8 秒后终止进程。
- 修复版在同一帧完成新书目布局，根据实际宽高测量最多两行标题。原生回归覆盖 320×240、375×812、812×375 下重复返回到原书库分页，保留导入和续读入口，并覆盖 0、1、26 逻辑单位等窄宽度上的标题测量。测试只使用合成书目，无需联网或读取玩家存档。
- 从仓库根运行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/codex-back-0.92.1`。环境检查、Release 构建（0 警告、0 错误）、完整回归和统一包校验通过。书典 623 项核心检查、35,748 项固定目标检查通过。对最终 DLL 执行 `Test-CelestialCodexAndroidBcl.ps1`，固定 Android 快照解析 533 个外部成员，0 缺失。日志在同一输出目录的 `full-build.log` 与 `android-final.log`。
- 正式包和版本副本字节一致，共 215 个条目、12,952,290 字节。相对 0.92.0 仅 `SCIEPort.dll` 与 `modinfo.json` 有字节差异。SHA-256 为 `F18C6988B9F0B3A7352C16027B0E3C37E40DF5B0A3BBD2A6C9ED8287DC29577B`。
- Android 7723 实机、用户报告的闪退及真实联机 **待验证**。手机复测路径为打开书典，点击书籍进入目录，再点返回，确认书目可见且可继续操作。联机各端使用同一版本。

## 2026-11-18 · 0.92.0 蓄力抛竿

- 固定 Windows SCNET Net_x25.01.17 环境、net472 Release（0 警告、0 错误）、全量回归和统一包校验 **已确认**。仓库根执行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/fishing-0.92.0`，退出 0。日志为输出目录中的 `build-final.log`。
- 2526 项钓鱼规则和 40 项固定目标隔离检查通过。固定目标原生水域上，同一平视角轻抛 3.28 格、满力 8.49 格，满力抬高视角后 14.14 格。覆盖方位变化、水面亚格落点、岩墙拦截、浅水、遮盖水面、原生输入抬臂与甩竿、主机计时、原生掉落和背包同步。测试使用两个独立的主客实例和实际包序列化。
- 用固定 Windows Engine/OpenGL 离屏渲染实际鱼竿模型与本次姿态和鱼线代码。抬竿、出手、空中飞行三个阶段在 960×540 画面可区分，恢复后几何与基线相同。截图在输出目录的 `gpu` 中，使用合成水岸。系统无音频输出设备，声音播放效果 **待验证**。
- 对最终 DLL 执行 `Test-CelestialCodexAndroidBcl.ps1 -FeaturePrefix SCIEPort.Features.Fishing.`，Android 目标快照解析 286 个外部成员，0 缺失。结果见 `android-final.log`。Android 7723 的触屏和真实双端房间 **待验证**。
- 统一包和版本副本字节一致，共 215 条目，12,951,877 字节。SHA-256 为 `A1CC1DE2488ED1D0E6BCAFC2E1F1E2E5E92C55670AB8CA8BD76D677306097F5E`。

## 2026-11-18：0.91.0 钓鱼

- 固定 Windows SCNET Net_x25.01.17 环境、net472 Release（0 警告、0 错误）、完整回归及统一包校验 **已确认**。从仓库根运行 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release -OutputDir E:/Survivalcraft2/SCIE-Port/artifacts/fishing-0.91.0`，退出 0。日志在该输出目录 `build-final.log`。
- 2526 项规则检查覆盖等口、提竿窗口、松线、失联和大鱼的两次挣扎。28 项固定目标检查用独立主客对象、真实包序列化和背包同步，覆盖普通玩家抛竿、触屏输入路径、原版鱼肉、背包部分溢出、重复动作和断开清理。固定目标 `Content.scpak` 确认 `rawfish` 走现有熔炉配方生成一份 `CookedFishBlock`。
- Android 快照审计使用 `Test-CelestialCodexAndroidBcl.ps1 -FeaturePrefix SCIEPort.Features.Fishing.`。最终包 DLL 的 233 个外部成员全部解析，旧编译负对照检出被裁剪的 `Random.NextDouble()`，已改用可用的 `Random.Next(int)`。结果见输出目录 `android-snapshot.log`。
- `荒野探险家.netmod` 与 `荒野探险家-0.91.0.netmod` 一致，共 215 条目，12,949,372 字节，唯一运行 DLL。包 SHA-256 `5949B9A4FFA60602C8484F8027FDB4E0359EC5C77D8A56F59D7D53730DE560B1`。
- Windows 隔离游戏窗口已启动，截图工具两次报 `window capture timed out: timed out waiting on channel`。Windows 游戏内画面、Android 7723 触屏和真实双端房间 **待验证**。

## 2026-11-17：0.90.0 书典 UI

23个业务/身份文件与最新main `72ec090` 核对相同；两张原创256px纹理的源/运行哈希、透明编码与预算检查通过。增加原生导入按钮触达、CJK/混合英文/代理对/标点/原文保持检查，保留EPUB/选书JNI/清理与续读回归。六阅读/导入视图、两主题、三分辨率共36张Engine/OpenGL示例预览；六尺寸/五字号的原生测量/滚动检查通过。完整Release和包指纹见[专项](CODEX-PAPER-UI-0.90.0.md)，手机7723/触屏与真实联机仍 **待验证**。

## 2026-11-17：0.89.3 EPUB读取

补齐缺失程序集与System.Xml审计，旧0.89.2负对照检出缺失压缩程序集/ZIP成员/XPath共8项。新增EPUB ZIP/CRC/展开上限/取消/命名空间及实际编译ReaderSession导入→暂存清理→目录/章节/正文→重开会话测试，保留原JNI生命周期回归。完整Release和包指纹见[专项](CODEX-EPUB-READ-0.89.3.md)；用户系统选书可导入已记录，Android原EPUB阅读、触屏及真实联机仍 **待验证**。

## 2026-11-17：0.89.2本地导入闪退

新增实际编译JNI桥接的严格局部/全局引用夹具，旧错误释放负对照、新/已有DEX路径、每一原生边界失败清理及空句柄拦截通过；固定Android元数据17签名和FindClass内部NewGlobalRef的IL检查通过。完整Release、Android BCL及包结果见[专项记录](CODEX-PICKER-CRASH-0.89.2.md)。没有手机/Android虚拟机执行，原设备无日志闪退、7723系统选择/取消/后台恢复、触屏和真实联机仍 **待验证**。

## 2026-11-17：0.89.1系统选书与苹果食物

Release与完整旧回归通过；新增系统选书桥接的原创DEX源/嵌入资源/校验和、Java边界/取消、目标AndroidJNI接口和BCL检查，以及旧落地苹果遮面负对照、不可放置和回收测试。没有打开玩家存档或修改APK。命令、日志、产物哈希及Android待验证边界见[专项](CODEX-PICKER-APPLE-0.89.1.md)。

## 2026-11-16：0.89.0植物与果树

环境/ABI、net472 Release（0警告/0错误）、完整旧回归与包内容检查通过；725纯规则/事务故障注入、999952固定目标几何/实际内存地形/权限/采收/并发检查通过。目标Engine/OpenGL六组渲染包含原生Block.Initialize/DrawBlock、前后视角、苹果开花/青果/成熟与玉米阶段；不是实机截图。新检查已接入Build-NetMod.ps1。精确命令、指纹、安装包及未测项见[0.89.0专项](PLANTS-0.89.0.md)。

Android7723、真实单机世界/主机/普通客户端、旧存档及手机帧率 **待验证**；本地提交尚未推送时不得发布到其他提交的Release。

## 2026-11-16 main 0.88.1：合并钓鱼/创造栏/书架与睡眠修复

接手时已处于合并中，本地80b9f1b与远端6ba0cc7各保留；重新fetch确认远端三次提交为87e36fa、20c9879、6ba0cc7。解决7个冲突文件，HomeBlocks同时保留书架CreateTexture/CreateMesh与普通家居PrepareSection，保留恒温床、睡眠射线及壁炉修复；版本统一0.88.1。双方README/兼容性/测试/蓝图记录保留，新增[合并记录](MERGE-0.88.1.md)。

实际验证：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release
```

完整入口退出0，日志 `artifacts/merge-0.88.1/build.log`；环境/固定目标ABI、net472 Release 0警告/0错误、家居911/陈列器672检查、书架40网格/5方块/碰撞/4套2×2配方及包检查、五类Tab/31个CSV/80源行、钓鱼、书典、绘卷、PixelFX与全部旧回归通过。没有Android或真实游戏房间证据。

最终213条目包中SCIEPort.dll与Release DLL逐字节一致，版本0.88.1，正式包及版本副本一致：

| 产物 | 字节 | SHA-256 |
|---|---:|---|
| `荒野探险家.netmod` / `荒野探险家-0.88.1.netmod` | 12768213 | `A3579B77E8C9246F51D44D132941C14CF8432FE9BE228384C3814E83CF2F40F0` |
| `SCIEPort.dll` | 962560 | `D061B490FD78A25C3AF55563B222CD756808F983F8406B336DEC3B2C24D945A1` |

Windows环境/编译/隔离回归/包内容 **已确认**，Android7723、触屏及真实Local/Server/Client **待验证**。本轮用户明确授权普通推送main；先保留双亲合并提交并正常push，确认提交可从GitHub访问后发布同提交0.88.1预发布包，不强推、不移动旧标签、不覆盖其它资产。

## 2026-11-16 main 0.86.1：睡眠射线、恒温床与壁炉

`git pull --ff-only origin main` 已是最新，开发起点 `55e77f0`。用户反馈床在单人、房主均闪退，随后追加“床自带保温，无论温度多少都能睡着”；其它设备制作的书架按用户后续要求不处理。

修复窗帘962/963、悬浮陈列器954及非法占位DATA返回空碰撞数组，触发实际目标 `Block.Raycast` 无条件取索引0的越界。保留非实心行为。床使用原生CanSleep/Sleep，并增加失效/重复请求保护；966/970范围睡眠维持体温12，准确拦截原生低温/过热三种伤害，醒来/拆床/离开立即停止。使用世界内提前更新器及既有SubsystemUpdate/OnCreatureInjure，每睡眠加速子步更新；不改环境/衣物/湿度、其它伤害、协议或存档键。壁炉火焰按真实Engine导入顺序独立红橙自发光，点燃GetHeat=1、熄灭0，原生发光8/0；全部家居DAE/PNG不变。详细边界见[专项](HOME-SLEEP-FIREPLACE-0.86.1.md)。

实际命令（仓库根）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1
dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release --nologo -o SCIE-Port/artifacts/home-fixes-build
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-HomeNative.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/home-fixes-build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release
```

固定Windows四程序集哈希/ABI通过，net472 Release为0警告/0错误。LiteNetLib哈希正确但原带下载区域标记，首次.NET Framework加载拒绝；移除该文件区域标记后复检通过，程序集字节不变。最终完整入口退出0，日志 `artifacts/home-fixes/final-insulation-build.log`；家居911项（含原生空数组越界负对照、各4朝向×4格Local/Server原生入睡/醒来、-1000/+1000环境保温、三温度伤害拦截及其它伤害放行、解除及客户端隔离、温度求解器点燃升温/熄灭恢复、实际Engine火焰几何顺序/材质）、悬浮陈列器667项、书典、绘卷、钓鱼、PixelFX、神器/四圣兽、载具及全部旧回归通过。床脚下用具备相同SleepSuitability的原生块代替GPU模型初始化；未运行完整游戏或设备。

最终包212条目、30个CSV/75源行，包内SCIEPort.dll与最终Release DLL哈希一致、元数据0.86.1/程序集0.86.1.0；书典资源/类型保留，正式包与版本副本字节一致：

| 产物 | 字节 | SHA-256 |
|---|---:|---|
| `荒野探险家.netmod` / `荒野探险家-0.86.1.netmod` | 12763842 | `E4BDB48EFE21C2A7E9B074F97691395FB5770CF83B0A4CCEE0DB7C192895D040` |
| `SCIEPort.dll` | 951296 | `6EB2DD89FBCDC1E3D7C58530BCA49441F16BB03621010628F9481925F85D712A` |

Windows编译、原生隔离行为、整包校验 **已确认**；Android7723原闪退是否完全消失、旧世界、触屏/分辨率、完整单人/房主/普通客户端睡眠和恒温 **待验证**。未取得手机原堆栈，不把可复现的原生越界视为所有手机闪退的唯一原因。源码仅本地main提交，未执行git push；本次提交未到GitHub，故保留包，待用户推送后再发布对应预发布Release。

## 2026-11-15 / 0.91.0：Blender动物与原生生态

官方Blender MCP/5.1.1独立场景：狐狸762/兔子624/鸡604/猫722三角形，分别6/6/7/6骨与同数网格；保存Blend设计源与三面评审。没有把Blender图称作游戏截图。新猫985、鸡蛋118类型50、共享128×8色板；原实体GUID和生成器927/928/938保持。自然生成从关闭的旧区块队列切换为原生SubsystemCreatureSpawn的Surface注册；更新线程、双客户端拒绝、活体计数与合计2只/帧预算。鸡原生鸟类动画/下蛋，兔子吃草类和果蔬掉落物，猫吃鱼肉并避人，狐狸原生捕猎。

实际环境/命令（根目录；源码快照仅来自本任务索引，未纳入未完成骨龙工作）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:PATH=$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File artifacts/creature-0.91/source/SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/wildlife-0.91.0
pwsh -NoProfile -File SCIE-Port/scripts/Test-BlueprintAndroidBcl.ps1 -AndroidBclDir artifacts/celestial-audit/android-bcl -CecilPath D:/Dev/Tools/ilspy/.store/ilspycmd/9.1.0.7988/ilspycmd/9.1.0.7988/tools/net8.0/any/Mono.Cecil.dll -ModDll SCIE-Port/artifacts/wildlife-0.91.0/build/SCIEPort.dll
```

根/SCIE环境固定Windows哈希及ABI通过；完整最终Release退出0，全部旧回归和包检查通过，三个编译阶段均0警告0错误。日志 `artifacts/creature-0.91/full-build-portable.log`。2712三角形UV/法线/有限数值/绕序/非退化检查，11123生态规则断言；目标Engine.Media.ModelData.Load四模型实际导入；原生Database.xml与全部XDB实际合并后96项有效模型Class/食物/蛋/幂等注册/客户端拒绝检查。蛋表按原生有效继承树遍历，0–50无空洞，类型50恰好为鸡；原生蛋查询和IsLaid DATA往返通过。书柜40网格/五分类807规则及259目标检查/88源行、钓鱼、家居、蓝图、统一书典与其他完整旧回归通过。

初次测试发现继承的鸡蛋营养为0，补0.2后通过；旧发布脚本仍要求废弃的区块队列和立方体面数，升级为当前原生注册/导入/几何检查后重新完整构建。首次Android快照无法解析List.Exists，改普通遍历后最终DLL496个BCL成员0缺失；MVID `6262fe40-a0e0-45bb-8ea9-7a4e78042631`。mscorlib/System/System.Net.Http的哈希与0.90.0快照保持。这是元数据审计，未在Android执行，不把前述失败算通过。

最终包12805659字节、216条目、唯一SCIEPort.dll。相对0.90.0全部214旧条目保留，207逐字节相同；仅modinfo、DLL、Creatures.csv/xdb和三份动物DAE共7项变化，新增Cat.dae和WildlifePalette.png。书柜CSV、钓鱼CSV、书典XDB和已提交骨龙DAE逐字节相同；未完成骨龙改动未打包。原始/0.91.0副本及artifacts根副本四份字节一致。

包SHA256 `2cda9d8e3a039c315222091559d0b1b57a01a5cc0edf8d1495ef4ea36f7eb54b`；DLL SHA256 `1f8673f68fc0416a4bc73b1f3b4761dc43f7a3d2410523aebae665e14337d999`。独立比对记录 `artifacts/creature-0.91/package-check.json`，最终BCL记录 `android-bcl-final.log`。版本0.91.0.0/net472/API1.42保持。

交付前再次fetch origin/main，origin/main、6ba0cc7书柜、20c9879五分类及cb88081钓鱼均为当前main祖先；未覆盖共享工作。源码按规则仅本地main提交，不push；提交尚未到GitHub前不能发布指向旧提交的Release，安装包保留待用户推送。

Android7723画面、触屏图标/分辨率、真实Local/Server/Client、鸡蛋实际产出/孵化、旧鸡重载/存读档与四种动物步态仍**待验证**。兔子低头觅食和吃掉落草/果蔬，不移除地形草皮；未实现专门兔式跳跃。完整生成阈值、权重、自然/手动上限边界见[生态专项](WILDLIFE-0.91.0.md)。

## 2026-11-15：云崖书屋观景阁楼版V4（运行时仍0.90.0）

保持20×16×15，1249根格；右侧2×2玻璃观景窗、原平台门及三列书架，细化薄檐/半砖屋边，阁楼转身区2×2、边栏外移并补梁。实际0.90.0导入/逐格材料校验通过，SHA256 `816a07f319962b17055befd60ae1d2921f9facc05099ef13a09696d7c83e69a0`。固定Windows环境/ABI及测试工程Release0警告0错误；V4/V3/V2各24组角色×旋转×镜像施工/撤销、32写/帧、取消/失败回滚、默认非空气与清障恢复、高度边界和朝向还原通过。新增语义检查验证窗的位置/内侧无遮挡、平台门、书架保留、阁楼净空/栏杆及薄檐/半砖，实际Engine左右顺序保持。

运行时、版本和统一包不变，现有干净0.90.0指纹保持。main继承书柜/五分类/钓鱼/书典，三个未提交骨龙文件保留；本轮两次fetch因GitHub连接失败，最新远端待联网复核，不push。预览绑定最终JSON，Android及真实房间仍待验证。[设计、命令和发布回执](YUNYA-VIEW-LOFT-V4.md)。

V2/V3/V4重生成均与各自原JSON字节一致。生产正常管理员API新建并发布 `872df173-2101-4636-b7a3-a3b926273948` / revision1，published、匿名列表/详情及下载字节/SHA回读一致；既有蓝图保持。现有0.90.0包214条目、单DLL与包SHA核对未变。

## 2026-11-15：云崖书屋阁楼版V3（运行时仍0.90.0）

用户要求保留当前规模，右侧玻璃改门/书架，屋顶内增加阁楼。生成20×16×15、1248根格，右墙不含玻璃、右门通平台，阁楼约5×4格，五级两格宽室内楼梯，前玻璃、左茶室/月窗与L形平台保留。原生Engine屏幕X仍为左茶室-6、主屋2、右平台9.5，最终两张预览相机投影顺序一致。

固定Windows环境/ABI通过；测试工程net472 Release 0警告0错误。实际执行加载已验证0.90.0干净DLL（eef175d8cb8bb9a34798e3f47dbe0eab22b186a75581b094dfc23f25c1eeaab6），V3与V2各24组角色/旋转/镜像施工/撤销通过，最多32写/帧；取消/部分失败回滚/默认非空气/清障恢复/高度边界/四旋转/双镜像还原均通过。新增独立模型检查约束右侧无玻璃、平台门位置、楼梯在屋内、尺寸不变及阁楼入口；生成器检查木门打开情况下的两格净空连通。原V2生成字节未变。

真实导入逐格能力校验通过，正常管理员API发布新条目8d9ea9e5-4a09-440c-b3fd-54b5b67617e9 / revision1 / SHA256 fe1a5b540986858cb47f0306abd779e7a093c6f147dca1e5c9a9a32916b8e8a6，公开列表/详情与下载原字节回读一致，未覆盖V2。没有运行时代码/ABI/Mod版本变化，未生成新netmod/Release。现有0.90.0包SHA仍为8fa276dfe30aa55fa54e4165e170b5b44e994a783cdc84aef56ec474e38010c5。开始时fetch无遗漏main，已知worktree和三个未提交骨龙文件保持，源码仅本地提交。

[设计、实际命令与证据](YUNYA-LOFT-V3.md)。图像是同JSON实际古建/家具网格的Blender评审图，剖视有意移除屋顶和右墙上部；不代表游戏截图。用户对V2效果的反馈不扩大为V3人物通行、门/楼梯碰撞或Android/真实房间已验证。

## 2026-11-15 / 0.90.0：紧凑书屋、坐标与单格家具

用户确认茶室在左/前月窗/前墙后退/后墙齐平/两屋内部木门、主屋前玻璃无门、前右平台同高连通，楼梯由用户自行做。生成1175根格、20×16×15的V2。旧预览交换YZ导致行列式-1镜像，导入与施工无隐式镜像；现统一游戏到Blender(x,-z,y)，导出观看者U到游戏-X，实际Engine屏幕X茶室-6、主屋2、右平台9.5；三张实际预览投影顺序一致。

新增home白名单960/961/973/976，40允许状态，非储物/非配对；隐藏与多格/存储家居仍拒绝。978新增variant5封边坡面，979斜撑接缝闭合，29外观/232状态最多492三角形；旧款式保持。新无ID/Hook/XDB/协议/资产，net472/API1.42/单DLL保持。

根/SCIE环境固定哈希与ABI通过；从仅本任务索引导出源码构建，骨龙三个未提交文件原样保留。完整Release及全部旧包检查通过；最终实际DLL执行379358项绘卷/几何/家具/复制/原生ID7回归和24组Local/Server/Client×旋转×镜像整屋施工/撤销，32写/帧、取消/部分失败回滚/默认非空气/清障恢复/高度边界通过。486个Android BCL成员快照0缺失，不等于手机执行。首次NuGetAudit服务不可达、负例仍把新合法屋面DATA40当非法，均修复后重跑，不把失败计入通过。

最终包214条目，无丢失/重复、单SCIEPort.dll；与0.89.0比212条目字节一致，仅DLL和modinfo不同，书柜/五分类/钓鱼/统一书典保留。包SHA256 8fa276dfe30aa55fa54e4165e170b5b44e994a783cdc84aef56ec474e38010c5；DLL eef175d8cb8bb9a34798e3f47dbe0eab22b186a75581b094dfc23f25c1eeaab6；MVID 0e9c3602-4cdb-4814-beea-92cd5a183bc5。正式名/0.90.0副本字节一致。蓝图真实导入/能力矩阵校验、确定性生成与生产发布回读通过；ID a68aa002-ed37-4057-bb15-820768212628 / revision1 / SHA a360ce122fea961d4a68142cf1dd5c81783429beddaa00470b40ecdd249c5f25。

[完整命令、设计、能力、预览和机器回执](YUNYA-COMPACT-V2.md)。技能的坐标检查文档已与安装副本同步并通过quick_validate，凭据私有文件未复制入库。Android7723触摸、透明、门/坐姿/通行和真实房间待验证。源码只本地main提交；该提交未到GitHub时不创建指向旧提交的Release，包保留待用户push。

## 2026-11-15：云崖书屋整屋精修V1

在本地main的12b13b5之后独立生成SCIE-Port/blueprints/yunya-refined-v1.json：5372格，38×34×36，277347字节，SHA256 f3971d6e5ad9bb04bf746902a780f8e13a3a762bdbeeb512a3c4640e955bed79。原生/古建材料组合，没有新增运行时代码、Mod版本或安装包。重生成字节一致；六处房间目标的两格净空通路均可从石阶到达。首次草稿预览后修正脊端悬空、半砖错层、窗格密度和后树根基，最终预览绑定同一SHA。

根Test-Environment.ps1固定Windows程序集哈希/ABI通过。net472测试工程Release构建0警告/0错误，执行时加载先前校验0.89.0 DLL（d7a1cda384312be471e7530ef85204b108c85578a2c19a286ef1367244ff90f0），没有把未提交骨龙模型用于交付。Test-BlueprintJson.ps1真实导入/目录逐格校验通过；新增--blueprint模式对Local/Server/Client × 4旋转 × 2镜像共24组完整施工/撤销通过，每帧最多32次写入。另验证24处原生花卉支撑、取消/写入后失败回滚、默认非空气零写入、显式清障/建造撤销恢复原值、超高拒绝、四旋转/双镜像还原。地形与房间为既有内存替身，非手机或真实联机验收。

官方Blender MCP只读查询确认5.1.1且当前场景未改；后台CLI工具超时后确认无输出，用同一本机可执行文件独立factory-startup后台渲染。C#导出28个真实古建网格；原生形状/纹理和照明为评审近似。最终外观5372格、东立面与去顶/去阁楼/去树的主层剖视均查看并核对JSON SHA，没有用概念图替代蓝图。

正常管理员API创建新蓝图并发布：dbd55e9b-baf6-483b-8a3f-5fd6bc355d49 / revision1；匿名目录可见、published详情、下载原始字节与本地一致。未覆盖现有蓝图、未改网站或数据库结构，使用既有本机技能DPAPI登录配置；公开回执不含口令/令牌。完整命令、设计边界与机器回执见[YUNYA-REFINED-V1.md](YUNYA-REFINED-V1.md)。Android7723触屏、游戏内下载/施工/通行和真实房间待验证。

交付前再次fetch origin/main，无遗漏提交；已知worktree仍只有当前。书柜/五分类/钓鱼/书典共同主线保持继承，三个骨龙未提交文件原样保留，不纳入本次提交；源码只本地提交，不push，不生成新netmod或GitHub Release。

## 2026-11-15：数字书房蓝图发布与可复用技能

用户要求以后生成建筑JSON后默认上传数字书房，并明确授权保存现有管理员登录到技能。已创建仓库技能skills/survivalcraft-blueprints并安装到当前用户Codex skills目录；正常自动选用开启。既有登录以Windows DPAPI CurrentUser加密保存在安装技能private/credentials.dpapi.json，正文、源码、Git和报告均没有明文凭据，private/被忽略。

新增SCIE-Port/scripts/Test-BlueprintJson.ps1，调用实际0.89.0 SCIEPort.dll的BlueprintImportService/BlueprintJson及能力目录，拒绝不支持的key/f/DATA。PortableOutput由实际已展开的Cells构造独立schema3文件，再导入后逐格比较坐标、材料、族、DATA，避免网站缺少新模板时伪造family或丢弃状态。原文件不改。本次没有改游戏运行代码、ABI或版本；沿用上一条已校验0.89.0 netmod，不重新生成安装包或创建新Release。

验证：

- 根scripts/Test-Environment.ps1针对D:/Games/SCNET-x25.01.17通过，固定哈希/ABI保持。
- 展台原文件406格/18×2×21、组合源文件经解析器展开109格/12×3×8通过，报告保存在artifacts/digital-study。未知材料、非法古建款式与BOM三个负例全部拒绝且不产生成功报告。
- python -m unittest discover -s tests -p test_blueprint_publishing.py：8项服务替身测试通过，覆盖草稿→发布→公开回读、原字节SHA、重复同内容无额外创建、保存后超时恢复、元信息不符停止、公开文件损坏失败、无身份零上传、禁止重定向与文件变更使旧报告失效。
- skill-creator的quick_validate.py对仓库/已安装两份技能通过；公共5文件逐字节同步，安装时保留加密凭据。临时PyYAML仅安装在忽略的artifacts/skill-validation-deps，不改项目依赖。
- 生产通过既有网站正常管理员API上传、保存草稿、按expectedRevision发布；公开列表/详情与版本化文件回读通过。未改网站源码、鉴权、生产数据库结构、原有三条蓝图或书籍数据。浏览器控制连续超时后采用已核对契约的HTTPS API，并未绕过管理员鉴权。

已发布：古建细节展台ID 0c1e35c3-acbc-4e12-82bc-190fabe1adff / revision1 / SHA256 3e0136ee932c89b684f5f7af171ee369e736a45d757e2abf3ef0f8b7e878cb1b；书屋细节组合ID f0bf100e-c524-480d-b468-c0da6edd983a / revision1 / SHA256 337d5ffdadcc1b466e6871a3e01e14d3e0a9e90615c260b8fc7dee7cbb74424d。完整公开链接见根docs/BLUEPRINT-PUBLISHING.md；认证令牌不落盘。

实际发布命令为python skills/survivalcraft-blueprints/scripts/publish_blueprints.py，加两组--item（JSON/验证报告）、--report artifacts/digital-study/publication.json和仅指向本机加密文件的--credential-file；没有口令命令行参数。后续技能默认发现同一加密配置。云端HTTP交付已确认；手机7723、游戏内云端刷新/下载与实际施工/联机仍待验证。未提交的骨龙工作保持原样，源码仅本地提交，不push。


## 2026-11-15 / 0.89.0：古建细节套件

本地main基线7bac34b，开始时fetch origin/main（5f429e1），无遗漏远端main更新；6ba0cc7书柜、20c9879五分类及cb88081钓鱼优化均为main祖先。已知git worktree只有当前工作区，旁边同名目录为空、不是另一git仓库。保留未提交骨龙文件，构建使用git索引导出的干净源码快照（无新分支/worktree）；快照DAE的git对象8d759730655a94e4a787e908a7a1e98dbcb2f765与HEAD一致，没有把未完成模型改动纳入产物。四项已授权上游只读资产从本机提供给该快照，未提交专有程序集/上游快照。

实际命令（仓库根；日志artifacts/architecture-kit/full-build.log、android-bcl.log、package-check.json）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PATH=$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
./SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
# git add仅本任务文件；checkout-index导出索引，未更改原工作区文件
powershell -NoProfile -ExecutionPolicy Bypass -File artifacts/architecture-kit/source/SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/ancient-0.89.0
./SCIE-Port/scripts/Test-BlueprintAndroidBcl.ps1 -AndroidBclDir artifacts/celestial-audit/android-bcl -CecilPath D:/Dev/Tools/ilspy/.store/ilspycmd/9.1.0.7988/ilspycmd/9.1.0.7988/tools/net8.0/any/Mono.Cecil.dll -ModDll SCIE-Port/artifacts/ancient-0.89.0/build/SCIEPort.dll
./SCIE-Port/scripts/Test-Architecture.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/src/SCIEPort/bin/Release/net472/SCIEPort.dll -MeshOutput artifacts/architecture-meshes.json
python SCIE-Port/scripts/Preview-Architecture.py --meshes artifacts/architecture-meshes.json --output artifacts/architecture-kit
```

- 两个环境入口固定Windows哈希/ABI通过；完整Release退出0、0警告0错误。首次编译发现缺参/不存在的TwoPi常量与测试fixture引用，改正后重新编译；几何检查发现光照面法线及樱花枝底部越界，修正后224状态全部通过。失败结果未算作通过。
- 古建28外观/224状态：全部顶点和碰撞在单格，有限索引/UV/面向/无退化三角形，镜像保持正确绕序，最大480三角形。每状态8组几何旋转/镜像与DATA一致。玻璃只进独立透明网格，灯笼实际GetEmittedLightAmount=12及亮芯IsEmissive检查通过。
- 绘卷346710检查：新材料/非法款式/保留位、JSON往返、所有状态原生复制、3模板与2交付示例×8朝向、Local/Server/Client队列、32格预算、取消和写入失败回滚、完整撤销通过。7种部件的镜像DATA实际走原生ID7编码/主机Handle/广播及清除请求，仍是隔离场景，不是真实房间。
- Android留存快照审计扩大到Architecture，486个BCL成员解析0缺失；mscorlib MVID=9d0f885b-9255-4f54-bb3f-fdcb8916ab03，快照哈希沿用0.88.1；不等于APK指纹或Android运行验证。
- 共同主线：书柜40网格/5块/碰撞/4配方；家居496928规则/325原生检查；五分类807规则及32 CSV/87源行；钓鱼规则/最终DLL水格64组/队列/协议；书典461离线/16404目标检查/494成员；其余完整旧回归通过。
- 最终包214条目、无重复、唯一SCIEPort.dll；比0.88.1仅新增Architecture.csv，原213条目全部保留。206项原文件逐字节一致，TiangongBlueprint.csv、ArtifactCodex.xdb、HomeFurniture.xdb、SuspendedItem.xdb、AbyssBoneDragon.dae五项仅LF/CRLF差别，逐文件去CRLF后字节一致；其它变化仅modinfo版本和DLL。不能把换行差别说成丢失资源或未提交模型被打包。

产物SCIE-Port/artifacts/ancient-0.89.0/及SCIE-Port/artifacts/下正式/版本副本四份同哈希。12754763字节；包SHA256 `7CB1735674F2503CA61CA1B1989F33598235CCF48080A04094B22A7A15BF1EC5`；DLL SHA256 `D7A1CDA384312BE471E7530EF85204B108C85578A2C19A286EF1367244FF90F0`；DLL MVID `c0e5f9a7-c448-4f0e-8cff-4962dce4e2d0`，AssemblyVersion=0.89.0.0。

预览由实际C#网格导出并保留于docs/assets/architecture/overview.png，非游戏截图。部件只在创造栏提供，没有新增合成配方；坐垫/茶具/望远镜/植物为装饰。Android7723触屏、分辨率、玻璃内外排序、地形照明、帧耗时、存读档和真实Local/Server/Client均**待验证**。原9670格云崖书屋保持原样，交付另附部件展台和组合示例。

源码按默认规则本地main提交，由用户push；提交未到GitHub前不发布指向旧提交的Release，安装包保留待推送后发布。


## 2026-11-15 / 0.88.1：恢复完整 main，并固定多 agent 整合规范

原因：0.86.2的cb88081仅合入另一工作副本main的87e36fa，错误地把后续20c9879五分类、6ba0cc7书柜视为独立任务排除，导致交付遗漏。原提交仍在；本轮通过本地fetch并正常合并完整6ba0cc7修复，保留cb88081钓鱼优化、骨龙已提交模型、书典及双方其它已有功能，统一0.88.1。旧0.86.2交付已由本包替代。

用户要求已落实到根AGENTS.md及SCIE-Port/AGENTS.md：其他agent的main成果是共同主线，必须核对已知工作副本/可访问远端的完整历史并合入，交付检查继承关系、功能注册/资源和最终包；未完成改动保留并核对状态，不覆盖或冒充已验证成果。原有三项未提交骨龙改动经独立备份，构建仅使用索引中的已提交内容，完成后逐文件SHA256确认原样恢复，未纳入本次提交或产物。

实际命令（仓库根；完整日志artifacts/main-0.88.1-build.log）：

```powershell
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:PATH=$env:DOTNET_ROOT+';D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/main-0.88.1
./SCIE-Port/scripts/Test-FishingAndroidBcl.ps1 -AndroidBclDir artifacts/celestial-audit/android-bcl -CecilPath D:/Dev/Tools/ilspy/.store/ilspycmd/9.1.0.7988/ilspycmd/9.1.0.7988/tools/net8.0/any/Mono.Cecil.dll -ModDll SCIE-Port/artifacts/main-0.88.1/build/SCIEPort.dll -NegativeDll artifacts/fishing-0.86.2-negative.dll
```

环境与上一条0.86.2相同固定Windows三程序集哈希，net472/API1.42/SC2.4.10.6；两个环境检查入口通过，完整构建退出0，Release 0警告0错误。本次未修改游戏ABI/加载器Hook。

- 书柜最终DLL：40组网格、5方块、碰撞与4张2×2配方通过；包内Bookshelf.csv与源码字节一致，973–977全部注册。家居496928项规则、条件回滚及325项原生保存/容量/掉落/占地隔离检查通过。
- 五分类：807项规则、221项目标API及80个实际方块分类检查通过；最终包31个CSV/80源行一致。鱼竿为Gear，书柜为Structures，普通衣物/圣兽DATA隔离与主题保留。
- 钓鱼3554项检查通过；最终DLL完整水格64组解码、5种20字节包往返、有界队列/释放检查通过。Android BCL快照72成员解析0缺失，MVID=f918cb31-0ff4-4f59-a752-6b880f46d9a2；旧NextDouble负对照正确拒绝。快照哈希与0.86.2相同，日志artifacts/main-0.88.1-android-bcl.log。
- 书典461项离线、21325项目标/494成员解析，绘卷860项直接施工/协议/撤销检查及完整旧回归通过，均为Windows/隔离检查。
- 最终包213条目、无重复、唯一SCIEPort.dll；206项被打包的已跟踪资产与实际构建源码字节逐一一致（骨龙为已提交索引版本）。原0.86.2包的180项非CSV资源逐一保持字节一致，新增Bookshelf.csv；书典CSV/XDB/纹理、家居、绘卷与旧模型资源保留，无额外DLL或专有文件。

产物：SCIE-Port/artifacts/main-0.88.1/荒野探险家.netmod及荒野探险家-0.88.1.netmod，并复制到SCIE-Port/artifacts同名正式路径，四份字节一致。包 **12,746,863字节** / SHA256 `B9B9E68AB5447F03C53C467B1B01106CAE1AD99D3FAE46A2BDD32522E18F9D54`；DLL SHA256 `8096A66C37EB35BB37A73E47C072E11A7B8AC7872227E97B13A5BFF6316770F5`。机器可读核验记录位于输出目录verification.json。

已确认仅限上述Windows环境/编译/静态与隔离检查/包内容。Android7723触屏、分辨率、书柜四朝向/多格放置拆除/并发掉落、钓鱼体验与真实Local/Server/Client仍待验证，首测须用可丢弃新世界与备份。0.88.0及更早包缺主机钓鱼轮次语义，不支持混用。

完整main合并及规范默认本地提交；源码不由助手push，实际构建提交尚未发布到GitHub前不创建或冒用其它提交的Release。

## 2026-11-14 / 0.86.2 钓鱼水面、浮标与主机轮次优化

基线：本地main e5ad427与同仓库钓鱼修复87e36fa（包含远端55e77f0的0.86.0）正常合并，保留原骨龙模型优化和两端已有功能；当时错误地排除了同一main后续已有的0.87.0五分类和0.88.0书柜，导致0.86.2交付遗漏；此问题由0.88.1完整合并修正（见最新记录）。文档冲突保留双方历史，统一版本0.86.2。原有三项未提交骨龙文件单独字节备份，构建时使用索引中的已提交版本，结束后逐文件SHA核验恢复；本次不提交这三项用户改动。

修改：修正完整水格值的水位解码，DDA真实水面交点/有限向下辅助/遮挡/区块与数值预算；允许一格深水，持续8三角形浮标、鱼线与水纹，每相机最多8个/64格，收竿窗口1.35秒。主机记录随机等待/连接/序号/水格，收竿前再次校验并一次消费，早/晚失败也不能重放；连接身份复用ServerConnection。新增包236的Start/Started/Cancel语义，保持20字节布局，旧钓鱼版本混用不支持。网络回调有界入队，所有世界与背包副作用在Update，背包按容量分槽后只掉落余量。等待随机数改用已存在于留存Android Engine快照的Engine.Random构造/Float/Int；原System.Random.NextDouble在BCL快照缺失。

实际命令（Windows，仓库根；日志artifacts/fishing-0.86.2-build.log）：

```powershell
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:PATH=$env:DOTNET_ROOT+';D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
dotnet run --project SCIE-Port/tests/SCIEPort.Fishing.Tests -c Release --nologo
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release -OutputDir SCIE-Port/artifacts/fishing-0.86.2
./SCIE-Port/scripts/Test-FishingAndroidBcl.ps1 -AndroidBclDir artifacts/celestial-audit/android-bcl -CecilPath D:/Dev/Tools/ilspy/.store/ilspycmd/9.1.0.7988/ilspycmd/9.1.0.7988/tools/net8.0/any/Mono.Cecil.dll -ModDll SCIE-Port/artifacts/fishing-0.86.2/build/SCIEPort.dll -NegativeDll artifacts/fishing-0.86.2-negative.dll
```

环境：两个环境入口通过，Windows固定目标Survivalcraft.exe SHA256 3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD、Engine.dll 98F2035B98129259567E39ECAC46638226B46A842D3062D83AA934716E770694、EntitySystem.dll 7A87E6435DBC81652D610D26934BBD7594314C3D4A7DD7C765DF4F5BB67ED19C，仍net472/API1.42/SC2.4.10.6。Python子进程首次继承PowerShell7模块路径，Windows PowerShell缺Get-FileHash而失败；只在构建子进程恢复标准WindowsPowerShell模块路径后完整通过，不修改开发机配置。第一次BCL快照审计准确检出NextDouble缺失，修复后重建再审计。前两次中间包已被最终产物替代，不交付。

结果（已确认的范围）：

- 最终net472 Release编译0警告0错误；完整Build-NetMod入口退出0，旧家居/工业家具/神器/联机隔离/绘卷/书典/PixelFX与资源/包回归通过。绘卷855项隔离检查不代表真实联机。
- 钓鱼3554项检查全部通过，包括1000组解析水面交点、浅水/薄流体/负坐标/精确网格角点、非单位射线/平视辅助、遮挡/水下/超距/未加载/无效输入、每射线64格上限、主机轮次边界/单次消费/序号回绕/有界网络迟到与限流。
- 最终DLL原生探针：64组完整水格值（DATA 0–31、light 0/15）实际解码；5种语义均通过目标原生包读写器20字节往返；真实队列200次入队封顶128、消息字段复制与Dispose后拒绝入队通过。IDrawable/106注册、972分类/CSV/XDB和包内资源通过。
- 留存Android BCL三程序集内72个钓鱼系统成员解析、0缺失，最终DLL MVID 546a92bd-573d-485e-97ec-49a95eca3971。负对照DLL SHA256 6578B0AB08AAA61D84FB474EE8546D4B97B70899E0261F7E3833A0C01EF31386精确检出System.Double System.Random::NextDouble()。mscorlib SHA256 C51F1D8E4F5701F3D3DBFF9A98658D5F74B387BF5911B0F061527BE16ACAA3A3；System A109C9C23A34DA847B08771475469FF2FFD3BF6FF7CB5DBDE0B48FB82245F75E；System.Net.Http 7C42DDD0D9DD231E343C08876F8D925150B0BA4D34A7B9CF602AE55D28713132。Android Engine快照SHA256 8811109FDA2EF14AAA97DE537A686A355F32784996181C5A9FE9416ECBF314A7存在Random无参构造、Int(int,int)、Float(float,float)；全部仅元数据证据。
- 正式包与版本副本字节一致，12742214字节、212条目、无重复、唯一SCIEPort.dll。包SHA256 `26CE8E62167184EB015D24B5CEBF952896FDD7FCDC0B7E3066F75FEE20D20250`；DLL SHA256 `5A24F82A4A675E3F06B0C3DB8F57A235120843665837485B57D29D6E708D2555`。已核验书典XDB/CSV、鱼竿资源与已提交骨龙DAE；未纳入用户未提交模型、专有程序集或额外DLL。产物复制至SCIE-Port/artifacts/荒野探险家.netmod及荒野探险家-0.86.2.netmod。

待验证：未启动游戏或Android7723设备；真实Local/Server/Client端到端奖励/背包余量、触屏/不同分辨率、浮标水面遮挡/第三人称/左右手、暂停/切物品/死亡/水体改变、断线重连及高延迟/丢包仍需可丢弃新世界验证。无全房间浮标广播。上述隔离/快照检查不能标为实机兼容。

本地main提交后由用户自行push，未执行源码推送；对应提交在GitHub可访问前保留已校验包，不绑定到其它提交创建Release。


## 2026-11-14 main 0.88.0：装饰书架与书籍方块

新增纯装饰书架973（三款）、高书架974（两款）、2×2大书柜975、书堆976（四款）与隐藏占位977，全部归入`SCIEPort.Structures`。模型由`BookshelfGeometry`在运行时生成`BlockMesh`，使用1×1白色`Rgba8888`纹理，不新增PNG/DAE/XDB；高书架上格复用隐藏块963并新增bit7标识，bit6仍为窗帘；大书柜用977占位，沿用`SubsystemHomeFurniture`两格/2×2生命周期。四个2×2配方分别用木板/木棍/棉絮，运行时按`GetCraftingId`解析材料。ID 973–977经固定目标占用扫描确认空闲，无新网络包、GUID或存档键。

验证命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:NuGetAudit='false'
$env:PATH='D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志`artifacts/bookshelf-build.log`：环境/ABI、家居496928项规则与两格回滚、`Bookshelf assembly: 40 meshes, 5 blocks, collision and four two-by-two recipes verified.`、Bookshelf包内CSV字节一致、31个CSV/80源行分类一致，以及Fishing、PixelFX、书典、绘卷、军势等全部旧回归通过。包213条目（新增`Assets/Blocks/Bookshelf.csv`）。产物`SCIE-Port/artifacts/荒野探险家.netmod`与`荒野探险家-0.88.0.netmod`字节一致：**12,767,136字节**，SHA256 `AA43B49F4A69370997ADA241FCFEB59B3CD3C606B3C6DE9CEA6A3A3588B2433D`；`SCIEPort.dll` 960,000字节/SHA256 `FE5B20C0B15E6A0E6B6AE49A89DF3AD70EF232BFAF3BC434C9765D833A0CBBA8`，版本0.88.0。Windows编译/静态检查/包内容 **已确认**；Android7723触屏放置/旋转/破坏、2×2占地生命周期与真实Local/Server/Client **待验证**。

## 2026-11-14 main 0.87.0：创造栏合并为5个Tab

按用户要求把原11个分类合并为神器、装备与工具、载具、建造与家居、自然与生物5个Tab。`SCIEPort.Saints/Tools`并入`SCIEPort.Gear`，`SCIEPort.Home/Materials/Industry/Building`并入`SCIEPort.Structures`，`SCIEPort.Plants/Food/Creatures`并入`SCIEPort.Nature`；旧键退休，物品ID/DATA/创造可见性/模型/配方/槽位主题/网络包均未改动。同步更新30个CSV、圣兽衣物/书典/鱼竿`GetCategory`、分类单测、PortInventory/Fishing/Suspension/Codex脚本与文档。PixelFX冻结基线中仅`PortInventoryRules.cs`、`PortInventoryCatalog.cs`两项因本次分类合并按原归一化规则更新哈希，其余游戏机制原文不变。

验证命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:NuGetAudit='false'
$env:PATH='D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志`artifacts/tab-merge-build.log`：Inventory分类/皮肤规则807项、目标API 206项/75个实际方块分类、圣兽DATA隔离与原生标签、30个CSV/75行打包一致性、Fishing、PixelFX 1195项、书典、家居、绘卷、军势等全部旧回归通过。产物`SCIE-Port/artifacts/荒野探险家.netmod`与`荒野探险家-0.87.0.netmod`字节一致：**12,762,541字节**，SHA256 `C6EEEEC15CC3434810C74B05FD5B7BDEA82AD99E8D227C6B5897713EDB91AD6A`；`SCIEPort.dll` 948,224字节/SHA256 `C7AE8232157BF695D05301EBE23921A26CB20D10916F0B8C687D231328EA535C`，版本0.87.0。Windows编译/静态检查/包内容 **已确认**；Android7723触屏分类列表与真实联机 **待验证**。

## 2026-11-14 main 0.86.1：钓鱼水位与手持模型修复

按实测反馈修复两处：`FluidBlock.GetLevelHeight` 的参数是 0–15 流体等级而非整格方块值，改为 `GetLevelHeight(GetLevel(ExtractData(value)))` 后满水（level 0，高度0.875）可正常起竿；鱼竿网格原沿局部 +Z 延伸，而第一人称相机前向为局部 -Z（`Matrix.Forward = -(M31..M33)`），杆身伸向眼后并被近裁剪面裁掉，现整体翻转为沿 -Z 前伸并居中。物品/配方/包236/XDB/ID 均未改动。

验证命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:NuGetAudit='false'
$env:PATH='D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志 `artifacts/fishing-fix-build.log`：Fishing 原生API/资源/包检查与规则单测、全部旧回归通过，包212条目。产物 `SCIE-Port/artifacts/荒野探险家.netmod` 与 `荒野探险家-0.86.1.netmod` 字节一致：**12,762,667字节**，SHA256 `A16E26863F04BFA0A7D9D3EC9B4EBF054EA603D6D472D83A0BDA9BE9EF9348FA`；`SCIEPort.dll` 948,736字节/SHA256 `E2A2FE8F201886A2358CE1CA7629D37B1AFC0A9B4C1DE4ECCC15505EB46B2D50`，版本0.86.1。Windows编译/静态检查 **已确认**；Android7723 触屏实际垂钓与真实联机 **待验证**。

## 2026-11-14 main 0.86.0：钓鱼玩法

新增不可放置物品「鱼竿」972/DATA0（`SCIEPort.Tools`），程序化2×2合成（木棍1+线2，运行时按 `GetCraftingId` 解析材料）。玩法为抛竿-咬钩-收竿时机判定：射线≤12格需命中表层水且下方仍是水，等待2–5秒，0.9秒窗口内再次点击成功；过早/超时失败并冷却1秒；奖励原版生鱼1–3条（70/25/5%）。联机走新包236（Request/Result，20字节负载），客户端判定时机、主机复验手持鱼竿/水格/距离≤16格及0.8秒与每分钟18次限流后写背包并回执，鱼获经原生槽位同步。新增 `FishingBehavior` XDB子系统与 `SubsystemFishing`；ID 972、包 236 经固定目标占用扫描确认空闲。

验证命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:NuGetAudit='false'
$env:PATH='D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志 `artifacts/fishing-build.log`：环境/ABI、Fishing 原生API/资源/包检查与规则单测、书典、PixelFX、家居、Poseidon、Excalibur、绘卷、军势、DeathAuthority 及全部旧回归通过；包212条目（新增 `Assets/Blocks/Fishing.csv`、`Assets/Database/Fishing.xdb`），CSV 30文件/75源行。产物 `SCIE-Port/artifacts/荒野探险家.netmod` 与 `荒野探险家-0.86.0.netmod` 字节一致：**12,762,705字节**，SHA256 `24E0E58F9A04441E5E1432B1CE5C738397480D08A38840AABEB995C293AD2DFA`；`SCIEPort.dll` 948,736字节/SHA256 `FC532266ED6CAAE7348329CC7D12C6DBF815B1D87FF047C934C693FC4D6A1A24`，版本0.86.0。Windows编译/静态行为/包内容 **已确认**；Android7723真机、触屏垂钓与真实Local/Server/Client鱼获同步 **待验证**。

## 2026-11-14 main 0.85.0：回退刻尔柏洛斯24骨模型

用户实测新三头犬外观不满意，按整提交`git revert 7646d10`恢复0.84.0之前版本：旧7骨`AbyssCerberus.dae`/旧贴图/旧XDB、旧`ComponentCerberusModel`与四足步态重新生效；移除`GetMaxInstancesCount()=24`重写、Kind 11/12/13与Action 19、6.5秒登场冻结/跳过暗幕、三段咬合、尾击、冥府怒吼与低血狂暴，删除24骨Blender设计源与生成脚本。0.84.1“图谱免真名”改动保留。冲突仅`SCIEPort.csproj`/`modinfo.json`/`TEST-RESULTS.md`，版本定为0.85.0；DAE/PNG/XDB与0.83.1包内逐字节一致。

验证命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:NuGetAudit='false'
$env:PATH='D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志`artifacts/cerberus-revert-build.log`：环境/ABI、书典461项、PixelFX、家居、星门、军势、DeathAuthority、7骨Cerberus兼容检查与210条目包全部通过。产物`artifacts/荒野探险家.netmod`与`artifacts/荒野探险家-0.85.0.netmod`字节一致：**12,757,365字节**，SHA256 `3891FDDD8015139348263E1414D68147A0FB47F19DFDD000B6E6219296BFCCCC`；`SCIEPort.dll` 939,520字节/SHA256 `860CD3827A71E8A2FA5CD8E14BFC43ACAC7E41CEF39FA647FA9FBCC9BAD0B32E`，版本0.85.0。Windows编译/静态行为/包内容 **已确认**；Android7723真机、触屏与真实Local/Server/Client **待验证**。

## 2026-11-14 main 0.84.1：神器图谱改为纯介绍，取消真名门槛

按用户要求神器不再需要解放真名即可使用，图谱只保留介绍信息。`SubsystemArtifactCodex.Allowed/MayHold` 恒为可用，`Update` 不再清空 Hit/Dig/Aim/Interact，也不再显示“尚未解放真名”提示；图谱对话框移除“解放真名”按钮、封印状态和 ✓/◇ 标记，只显示条目、3D预览与资料文本。全知之眼/吞噬之眼及任意神器的持有移速+20%、近战攻速+10% 直接生效。`TrueNames` 存档键、254同步包与解锁请求处理保留，仅供旧客户端/旧世界使用，不再参与任何使用判定；ArtifactCodex/DevouringEye/OmniscientEye 物品描述与Codex资料文本同步改写。

验证：`Test-Codex` 原生探针改为断言无真名时输入直通、原生挖掘/攻击钩子不削弱、任意玩家直接可用且解锁记录仍按玩家隔离；`AbyssMultiplayerNativeProbe` 改为断言普通客户端无真名仍可命中；蓝图测试原有“无需真名”断言继续通过。首次完整构建因两处旧门槛断言失败，均按新规则修正后重跑。

实际命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:NuGetAudit='false'
$env:PATH='D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志 `artifacts/codex-open-build.log`：环境/ABI、书典461项、PixelFX、家居、星门、军势、DeathAuthority、24骨兼容与包内容全部通过。产物 `artifacts/荒野探险家.netmod` 与 `artifacts/荒野探险家-0.84.1.netmod` 字节一致：**13,676,510字节**，SHA256 `5E7C503F8CC123B2AED64E4B09DC8B2864674F11F155F924DD8ED1FF0A8953B0`；`SCIEPort.dll` 953,856字节/SHA256 `908356C9056ECDE6B8F70AA5359E7E95A671AC4C1C06696BC77F5CE9498564A7`，版本0.84.1。Windows编译/静态行为/包内容 **已确认**；Android7723真机、触屏图谱与真实联机 **待验证**。

## 2026-11-13 main 0.84.0：刻尔柏洛斯24骨史诗重构

将7骨三头犬占位模型替换为24骨冥府守门巨兽：三套独立颈/头/颌、蛇鬃与背部蛇群、TailA–C蛇尾链+尾首/尾颌、胸腔呼吸、十态动画、6.5秒登场（主机冻结AI、主人可跳过、Action 19同步结束）、三段咬合18伤害/1.6秒、尾击30伤害/6秒、≤35%低血狂暴、Kind 8/11/12/13网络演出与重连补发。加载器注册并返回 `GetMaxInstancesCount()=24`；未注册时仍为7并会在24骨绘制时抛 `Invalid instances count.`。

资产最终版：DAE 4,722,277字节/SHA256 `2F62D2B4E6FB4276AE41A7D9C42283FA68C0CC107AF95ECCBE6C214D691B6BAB`，24骨/24闭网格/17,830三角/53,490导出顶点，包围3.43×3.16×5.67格；贴图1024×512 RGB/SHA256 `B4F2F3BABD4ECAA8A8C0FFBE2A13664D28CEC5781BE3509BEC15813D926941DE`。最终一轮修形（肋板贴合、TailA根部落臀、SnakeC舌内收、胸板融入、后腿肌与跗折、背部小蛇颈根）后重跑全部校验：0边界/0非流形/正体积。

实际命令（仓库根；`git`/`node` 需在PATH）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:NuGetAudit='false'
$env:PATH='D:/Dev/Tools/MinGit/cmd;D:/Dev/Tools/node-portable/node-v20.18.0-win-x64;'+$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志 `artifacts/cerberus-final-build.log`：环境/ABI、家居325项、Poseidon、PixelFX 1195项、Excalibur 806项、DeathAuthority、24骨兼容检查（`design/cerberus/render-compatibility.json`，`fits_native_shader: true`）及最终包校验全部通过。首次运行因PATH缺node、第二次缺git失败，均为环境问题，不计为通过证据。

产物 `artifacts/荒野探险家.netmod` 与 `artifacts/荒野探险家-0.84.0.netmod` 字节一致：**13,676,964字节**，SHA256 `A48CAF5E0D72A9B1B5B3C0B11B3B7BAAAC42221B644A6BE147A071BFBC00165E`；包内 `SCIEPort.dll` 954,880字节/SHA256 `EDE72517D2DF89896406AC45F25F7DE1BEC97D9173D73295894823E5BEFFAAF2`，`AbyssCerberus.dae`/`.png`/`.xdb` 与源一致。Windows/包内容/静态ABI **已确认**；Android7723真机与GLES驱动、触屏暗幕按钮、真实Local/Server/Client的登场/跳过/三段命中/尾击/狂暴同步、骑姿贴合 **待验证**。

## 2026-11-13 main 0.83.1：清障默认开启与区域预清空

按用户要求将天工绘卷清障开关默认开启，并把清障语义改为先清空蓝图包围盒内（含门上半格、家具占地）所有非空气方块，再按32格/帧放置。清空与放置共用逐格写前快照与撤销/失败回滚；新增包围盒≤262144格、清空≤32768格上限，超限拒绝。Build-NetMod（D:/Games/SCNET-x25.01.17，Release）退出0：853项蓝图直接施工/隔离检查（新增11项清障顺序、覆盖与内部空间测试）、全部旧回归和210条目包通过；Tiangong包内DLL/CSV/XDB/PNG与源字节一致。包`荒野探险家-0.83.1.netmod` 12757948字节/SHA256 `EB5B86588C6FD007B43EAC28D6A599BB34542CC8D0F5137ADCFE3BC332BB9052`；DLL SHA256 `6A526A2A93712F5040AAD8117CA4360A4E874F6922BD16D7D706A7D99E640906`，MVID `51fb42b1-bcc6-47af-9eaa-4b9e03281251`，版本0.83.1。Windows/包范围 **已确认**；Android7723、触屏与真实Local/Server/Client **待验证**。

## 2026-11-12 / 0.84.0 Blender骨龙优化

用户要求用Blender skill优化现有骨龙。干净main基线`5f429e1`，官方Blender MCP / Blender5.1.1实际建模、分区UV、渲染、导出；未启动游戏或设备。本轮仅修改原创骨龙DAE及统一版本/来源声明，不改C#行为、XDB、贴图、Hook、协议、存档或玩法数值。

结果：原7674→5862三角形（-23.61%），7骨/7网格不变。七网格全部0边界边、0非流形边、0零面积面且有向体积为正；逐面所有UV角点落在本面调色板区域；游戏Y_UP与BlenderZ_UP双向还原，完整保留7个轴心/父级/顺序、鞍座、`0,2.1,0.16`骑乘点和`2.1,2.7,5.8`碰撞。实际多角度渲染和现有振翅公式12相位检查通过，全模型预览无裁切；头部单列特写。两次导出DAE哈希一致。

执行命令及结果：

1. `scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17`与`SCIE-Port/scripts/Test-Environment.ps1`均通过。首次SCIE检查缺FrameworkPathOverride，补上已有`D:/Dev/Tools/net472/build/.NETFramework/v4.7.2`后通过；DOTNET_ROOT指向本机Microsoft/dotnet、ROLL_FORWARD=Major，保持net472。
2. `SCIE-Port/scripts/Read-BoneDragonResources.ps1 -GameDir D:/Games/SCNET-x25.01.17`：真实Engine导入7骨/7网格/5862三角形，原生32字节顶点、各轴心/骑乘/碰撞及XDB验证通过；新增预算与变换守卫。报告保留目标Game/Engine SHA，未创建实体/GPU。
3. `SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release`：完整Release及内置回归通过（含家居494104条件撤销、24模型40232三角形、PixelFX1195资源/493播放器、神器/联机/书典及包检查）。更新来源声明后重新完整构建，退出码0；最终日志根`artifacts/bone-dragon-0.84.0-release-final.log`。
4. `python SCIE-Port/scripts/Complete-BoneDragonDesign.py`：210条目无重复，中文规范包与版本副本完全一致。相对0.83.0仅`Assets/Models/AbyssBoneDragon.dae`、`SCIEPort.dll`、`modinfo.json`和`THIRD-PARTY-NOTICES.md`四条目变化，其余206条目（含书典、家居、模型贴图和所有其它资源）字节一致。没有加入Blender文件、脚本、游戏DLL或额外依赖。

正式本地产物`SCIE-Port/artifacts/荒野探险家-0.84.0.netmod`，12733637字节，SHA-256 `602E935D1D9CCC0667903ED1D1B0F066469B48844FA520E6059792ECA357D72A`；DAE SHA-256 `52F7AFBF0E93D6857FC24C76E2EE96947CD4AAD2330F97BB3D06ECE5B2812141`。Blender工程与姿态原始帧在忽略目录`SCIE-Port/artifacts/bone-dragon-blender/`；原图集已打包进blend。源码/预览/坐标/UV/几何/视图/姿态/原生导入/包对比证据见[制作记录](../design/bone-dragon/BUILD_NOTES.md)。

固定WindowsABI/构建/包 **已确认**。Android7723单人/主机/普通客户端、模型实际显示、低光与遮挡、人物/衣物骑姿、触屏升降/降落及保存重进 **待验证**；Blender渲染不作为游戏实测证据。现有翼尾装饰外伸和刚性头颈尾限制保留。没有方块/DATA/蓝图能力变化，已同步根能力清单。提交本地main后按项目规则由用户推送；GitHub提交可访问前不发布为其它提交的Release。

## 2026-11-12 main 0.83.0：直接建造与全部主线整合

按用户指令取消绘卷自定义客户端/主机票据和真名门槛，确认即在本机分批执行；客户端预测并通过原生ID7请求同步，停用237。正常合并远端bdc1072与本地家居/优化/网络BCL修复，书典新版界面/导入迁至统一工程，并适配两个新裁剪接口。最终完整Release/全部旧回归和210条目包通过；842绘卷隔离/原生同步、461书典离线/21315目标检查，Android快照绘卷474/书典319成员均0缺失。最终DLL公网目录3项/154162字节下载/保存/离线通过。包SHA256 `76BDA701ADFA15903F4F25F83379B9D8A13D457703D542D156C9245C43AB753C`；Android与真实房间仍 **待验证**。命令、边界、全部指纹与本次推送授权见[0.83专项](TIANGONG-DIRECT-0.83.0.md)。

## 2026-11-12 main 0.82.0：天工绘卷按建筑助手成功方案修复

将远端绘卷独立合入当前本地0.81主线，保留家居/书典/多人修复。按建筑助手0.25.2切回验证过的HTTP策略及文件/缓存实现，绕开用户日志缺失的TcpClient.Close和同通道另两项裁剪成员。绘卷/施工与家居占号冲突解决为971/237，旧绘卷957需在旧包移除后重新领取，不能自动改写所有957物品。

完整Build-NetMod（D:/Games/SCNET-x25.01.17，Release）退出0：770绘卷原生/模拟联机、412书典离线/13907目标、全部旧回归与210条目包通过；最终DLL的508个绘卷成员在三份Android快照解析为0缺失。最终DLL读取生产目录total=3，下载154162字节/revision1、校验/保存/离线重读通过。包12753220字节/SHA256 `DF38D46AD7DA6FB79B20B5807EE752917DB2B8F6985AC34662F4DE4CC700675B`，DLL MVID `7745af7c-bde3-4860-a6bb-8580404e31d4`。Windows/元数据/包范围 **已确认**；Android7723、触屏、旧世界与真实Local/Server/Client **待验证**。详细命令、指纹、首次失败/负对照、安装和待发布边界见[专项](TIANGONG-BCL-0.82.0.md)。

## 2026-11-08 main 0.81.0：合并远端本地书库和PixelFX

用户要求更新GitHub并合入本地书源；先后取得远端main `956d507` 和更新后的 `6a6f715704cb12bc8f3f9860f495506d727b1e1e`。后者新增独立版0.2.0本地TXT/EPUB、云端切换和测试；本次按既有统一工程约定重定位到 `Features/CelestialCodex` 并调整命名空间，保留本地0.1.4 Android HTTP和0.80.1多人修复。远端PixelFX特效/资源/署名与本地家具均保留，旧独立书典源码发布工作流退休，避免误产独立包。由双方0.78/0.80.1不同版本线统一升为0.81.0。

首次完整构建发现远端PixelFX导出在本机Node 24与原构建环境不同：两个PNG相差压缩内容，RGBA比较有21像素的RGB通道相差1、alpha相同；现有原始图集和清单哈希不变。导出回归保留原图集精确哈希和全部帧检查，对重导出要求alpha一致、RGB逐通道误差≤1且变化通道≤128；重导出的JSON必须自证对应PNG哈希，其余字段逐项一致。PixelFX冻结基线仅按本地合并前HEAD中已存在的网络鉴权及分类改动重基准，继续检查其余机制原文哈希。随后原生书典审计检出远端 `List<string>.Sort` 与既有Android裁剪接口约束冲突，改为最多64本的有界插入排序并加顺序检查；没有跳过该守卫。

成功命令（仓库根，目标目录本机提供）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PATH=$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
pwsh -NoProfile -File SCIE-Port/scripts/Test-CelestialCodexAndroidBcl.ps1 -AndroidBclDir artifacts/celestial-audit/android-bcl -CecilPath D:/Dev/Tools/ilspy/.store/ilspycmd/9.1.0.7988/ilspycmd/9.1.0.7988/tools/net8.0/any/Mono.Cecil.dll -ModDll SCIE-Port/artifacts/build/SCIEPort.dll
```

完整入口退出0：环境/ABI与net472 Release、书典412项及本地TXT/EPUB/恶意路径测试、目标13839项/412成员、PixelFX 1195资源及493池/时序检查、家居325项、星门608项、军势455项和最终包检查通过。留存三份Android BCL快照267个书典成员解析通过，但不含System.IO.Compression/System.Xml，不能证明EPUB在手机可运行。实际日志为 `artifacts/merge-local-books-final.log` 和 `artifacts/merge-local-books-android-audit.log`；首次失败保留于任务过程，非通过证据。

输出主包/版本副本一致：207条目，12583165字节，SHA256 `A74DC9DBF37B8D0A30FD7F30337825D2567DC13BED90981561FBEF9B26A12545`；DLL SHA256 `87A29C8F11AA20758B1367804B4134C0E00241AA1B3E520C380CF3E7C9C3A82A`，FileVersion `0.81.0.0`、ProductVersion `0.81.0`，未嵌入误导性的未合并HEAD提交号。包内只有SCIEPort.dll和单一modinfo，书典CSV/XDB/纹理及PixelFX图集/许可存在。Windows固定目标编译与隔离回归 **已确认**；Android7723、Imports映射/访问、TXT/EPUB/触屏及真实Local/Server/Client **待验证**。本地提交未推送前不能将包关联到错误的GitHub提交；GitHub Release状态以实际上传结果为准。

## 2026-11-08 main：荒野探险家/云天书典长期统一开发与成品复核

用户要求两者整合安装包、今后持续合并开发并直接在main工作。检查确认书典自0.77.0已内置，当前0.80.1也保留整合；本轮将永久统一源码/测试/版本/产物、共用一个工程/加载器/modinfo/DLL、常规任务直接main开发提交、不再拆分书典包写入根及移植AGENTS.md。同步打包规则、整合文档和两份README，根Build-CelestialCodex仅移除过时0.77.0提示，继续转发统一构建。Builder Assistant等独立工程边界保持；没有运行时功能、ID/GUID、协议或资源改动，因此沿用现有0.80.1产物，不重复改版或重打包。

实际命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PATH=$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-CelestialCodex.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -Package SCIE-Port/artifacts/荒野探险家-0.80.1.netmod
```

两入口均退出0。书典408项Core/Network检查、12302项目标检查、348成员解析通过；目标检查包含编译类型归属SCIEPort、单加载器、唯一956、原生CSV/XDB/GUID/PNG及包内源码/DLL比对。检查入口连带执行net472 Release项目引用构建，0警告0错误；实际验证指向上次完整构建保留且与交付包字节一致的 `artifacts/build/SCIEPort.dll`。日志 `artifacts/unified-codex-environment.log`、`artifacts/unified-codex-check.log`。另以PowerShell Parser检查修改的根构建脚本，语法通过，没有重复执行完整打包或公网探测。

Python ZipFile额外核验：唯一DLL为SCIEPort.dll、唯一modinfo在根目录、PackageName=SCIEPort/Version=0.80.1；书典CSV/XDB/Book.png分别与当前源码一致，包内DLL与保留Release DLL一致，主包和版本副本字节一致。**204条目、11641359字节**，SHA256仍为 `DE3EDE70EBFF7241F2EC854DF2F7584222BEBBBEB769B3C26156A0FC161A52B3`。

上述构建/隔离检查和包整合 **已确认**；Android7723、触屏及实际Local/Server/Client仍 **待验证**。本轮没有启动游戏、修改玩家安装目录/缓存或推送。安装只保留当前荒野探险家一份包，移除旧独立书典包但保留阅读缓存，联机各端统一版本。

## 2026-11-08 main 0.80.1：普通玩家神器、星门与骨龙同步

用户反馈加入者在图谱点击解放真名无反应、无法使用星门、仅加入者骨龙无法起飞。固定目标原生SyncList创建共享NetPeer的两份主机Client，解包From使用Clients[0]，旧移植却要求与Server同一对象。新增登记主机/实际连接/会话校验及真名副本重连清理，保留全部技能/骑乘算法、权限、协议布局和资产。[具体取证、修改与手机复测](MULTIPLAYER-CONNECTION-0.80.1.md)。

实际成功命令（仓库根；本机路径仅用于复现，没有写入运行代码）：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROOT='C:/Users/85196/AppData/Local/Microsoft/dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PATH=$env:DOTNET_ROOT+';'+$env:PATH
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

完整入口退出0，日志 `artifacts/multiplayer-full-build.log`。入口执行本工程Test-Environment（固定三程序集及新增LiteNetLib指纹/ABI）、net472 Release、既有完整离线/目标程序集隔离回归、分类/数据库/模型/资源及包检查。开发中首次直接编译缺少LiteNetLib编译引用，补为游戏目录Private=false引用；第一次完整入口发现新的原生网络fixture被纯net9规则工程误收录，已显式Compile Remove后重跑完整入口成功。这两次失败不作为通过证据。

| 检查 | 实际结果/边界 |
|---|---|
| 原生入房复现 | 原生ClientPackage压缩流往返与SyncList.Handle；确认Server与From登记对象不同且共用NetPeer，无网络连接或游戏进程 |
| 图谱原生权限/存档/输入/同步 | 459项通过；含完整请求入口、登记主机快照、伪造相同ID/GUID/Token/Peer的非登记对象拒绝、重连旧包丢弃、新会话低修订号恢复 |
| 星门原生操作/协议/完整快照/传送 | 基础13项、网络608项通过；完整共享列表改为通过原生入房后真实包入口，不再直接跳过来源检查 |
| 军势/近战/契约/网络及骨龙 | 455项通过；含原生入房后的世界握手、真实骨龙移动组件接收起飞/降落模式、重连前排队起飞拒绝。没有运行飞行物理 |
| 原空间/重击、断界斩、虚夜 | 26040、890、991项通过；12项大范围执行隔离通过。冻结资源/算法守卫仅对250主机来源谓词增加精确归一化，其余仍核对原哈希 |
| 物品/家居/陈列器 | 795物品规则、208目标分类API、325家居库存/存档/占位、665陈列器原生检查通过；24家居模型Engine导入/40232面，73分类行保持 |
| 旧0.80.0负对照 | 同样的新测试分别在真名主机回执、完整星门快照、骨龙前置世界握手断言失败，三个进程均退出1；日志multiplayer-negative-codex/portal/flight.log |

负对照实际命令（均期望失败，输出保存至忽略目录）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Codex.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/home-interaction-build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-AbyssHost.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/home-interaction-build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-DeathAuthority.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/home-interaction-build/SCIEPort.dll
```

固定目标指纹沿用专项表；新增LiteNetLib.dll 1.0.0.0 SHA256 `D9C49444639102021EC6141C66E61B35F57493D3393CF2A737F68195C362D25A`。产物 `artifacts/荒野探险家.netmod` 与 `artifacts/荒野探险家-0.80.1.netmod` 字节一致：**11641359字节、204条目**，SHA256 `DE3EDE70EBFF7241F2EC854DF2F7584222BEBBBEB769B3C26156A0FC161A52B3`；包内DLL SHA256 `CC251A51C068C3644D68C3F6C615A9B4BD20E906EDE20B36F06F374BDB0D1C2F`。额外用Python ZipFile逐项比较旧0.80.0包：条目集合一致，仅SCIEPort.dll及modinfo.json字节变化，全部模型/纹理/CSV/XDB/音频/署名保持；唯一DLL为SCIEPort.dll，无游戏/网络依赖库。记录为 `artifacts/multiplayer-package-check.json`。

Windows固定目标ABI/构建/隔离回归/包内容 **已确认**。真实单机Local、房主Server、加入者Client、Android7723/触屏多分辨率、完整飞行/跨门传送及保存重进 **待验证**；本轮未启动游戏或设备，不继承旧版本运行结论。各端统一0.80.1并完全退出重启后，先在可丢弃备份测试世界复测。仅提交本地main，不推送、不上传产物。

## 2026-11-08 main 0.80.0：家具互动，用户自行实机测试

新增沙发/餐椅坐姿、起身触屏入口和主机座位分配；壁炉开关接入原生热量与方块光照。保留全部旧家居/容量/存档键/ID/DATA/GUID，新增独立座位包238与OnModelAnimate Hook，旧239/其它既有包布局保持。用户明确“无需验证，亲自测试”，本轮没有运行环境检查、自动测试、包内容验收、游戏或手机；没有推送。下方0.79的通过记录只属于旧版本，不能当作0.80运行结果。

实际编译命令（仓库根，本机开发路径）：

```powershell
$env:DOTNET_ROOT='C:\Users\85196\AppData\Local\Microsoft\dotnet'
$env:DOTNET_ROLL_FORWARD='Major'
$env:FrameworkPathOverride='D:\Dev\Tools\net472\build\.NETFramework\v4.7.2'
& 'C:\Users\85196\AppData\Local\Microsoft\dotnet\dotnet.exe' build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir='D:\Games\SCNET-x25.01.17' -o SCIE-Port/artifacts/home-interaction-build --nologo *>&1 | Tee-Object -FilePath 'SCIE-Port/artifacts/home-interaction-build/build.log'
```

首次13.71秒编译0错误/0警告；随后修正认证会话重连序号归属、退出后的原生位置插值缓存和强制释放的邻近落点选择，再次同命令编译成功（5.09秒，0错误/0警告）。这只是编译，不代表坐姿或联机已运行。另执行ILSpy静态读取目标人形模型、身体、骑乘、输入、热量等接口，输出位于忽略目录 `artifacts/home-interaction-abi/`；读取39个原生包getter的IL常量，238未占用且无未知getter。没有运行测试套件或实体fixture，也没有重新测三程序集哈希。

打包复用已保留0.79.0的授权资产，使用.NET ZipArchive.Update替换5个精确条目：SCIEPort.dll、modinfo.json、THIRD-PARTY-NOTICES.md（相同署名）、Assets/Blocks/HomeFurniture.csv、Assets/Blocks/HomeExtension.csv。没有新模型/图集/XDB，无需转换资产；没有调用会自动执行测试的Build-NetMod/Build-WithPinnedSdk入口。实际增量写包命令如下（元数据统计仅作产物记账）：

```powershell
Add-Type -AssemblyName System.IO.Compression.FileSystem
$taskRoot=(Resolve-Path 'SCIE-Port').Path
$baseline=Join-Path $taskRoot 'artifacts/荒野探险家-0.79.0.netmod'
$versioned=Join-Path $taskRoot 'artifacts/荒野探险家-0.80.0.netmod'
$pending=$versioned+'.pending'
Copy-Item -LiteralPath $baseline -Destination $pending -Force
$payload=@{
 'SCIEPort.dll'=Join-Path $taskRoot 'artifacts/home-interaction-build/SCIEPort.dll'
 'modinfo.json'=Join-Path $taskRoot 'src/SCIEPort/modinfo.json'
 'THIRD-PARTY-NOTICES.md'=Join-Path $taskRoot 'THIRD-PARTY-NOTICES.md'
 'Assets/Blocks/HomeFurniture.csv'=Join-Path $taskRoot 'src/SCIEPort/Assets/Blocks/HomeFurniture.csv'
 'Assets/Blocks/HomeExtension.csv'=Join-Path $taskRoot 'src/SCIEPort/Assets/Blocks/HomeExtension.csv'
}
$archive=[IO.Compression.ZipFile]::Open($pending,[IO.Compression.ZipArchiveMode]::Update)
try{
 foreach($name in $payload.Keys){$old=$archive.GetEntry($name);if($old){$old.Delete()};[void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$payload[$name],$name,[IO.Compression.CompressionLevel]::Optimal)}
 $entryCount=$archive.Entries.Count
}finally{$archive.Dispose()}
Move-Item -LiteralPath $pending -Destination $versioned -Force
Copy-Item -LiteralPath $versioned -Destination (Join-Path $taskRoot 'artifacts/荒野探险家.netmod') -Force
```

产物 `artifacts/荒野探险家-0.80.0.netmod` 及主包 `荒野探险家.netmod`（复制生成），**11670760字节、204条目**。SHA256 `824DE5D77E8F25523ED00B985CACB9FDE5D6F605EC848755648D81539DC7DEA5`；本次用于写包的DLL SHA256 `8E01292966547A7994AAC336193F6248639BE0F58C2599A21CAD2428CEC18B7D`，项目/元数据版本0.80.0/0.80.0.0。0.79历史版本副本保留。没有在打包后运行解包比对或包内容验证。

本机Release编译 **已确认**；包验收、Android7723/触屏、第一/第三人称/衣物/持物、起身碰撞、原生取暖与照明、完整存读档、Local/Server/Client/晚加入/重连均 **待验证**。其它Mod可能占238或覆盖人形动画/体型；强制释放无安全落点时依靠原生碰撞处理。联机旧包混装 **不支持**，各端统一0.80.0。[实现、参数与风险](HOME-INTERACTIONS.md)。

## 2026-11-08 main 0.79.0：现代科技家居V2与五类扩展打包

用户本轮明确要求“打个netmod”，本次授权构建覆盖前两轮“不构建/不运行自动测试”的开发阶段限制；仍未启动游戏、未推送。Release包含全部V2美术、自有家居8格写入/16槽保留、964–968五类扩展及969/970隐藏占位。版本元数据统一0.79.0/0.79.0.0，旧ID/DATA/GUID/存档键、net472和协议239/240–254保持。

实际命令（仓库根）：

```powershell
$env:FrameworkPathOverride='D:\Dev\Tools\net472\build\.NETFramework\v4.7.2'
$env:PATH='C:\Users\85196\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;'+$env:PATH
.\SCIE-Port\scripts\Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\SCIE-Port\scripts\Test-HomeNative.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -AssemblyPath .\SCIE-Port\artifacts\build\SCIEPort.dll
```

首次完整入口通过环境/ABI后，在山峦挂画的一处共线轮廓检出零面积三角面，已停止；未跳过守卫。将谷点从+.09微调为+.105，使用原Blender/MCP重新导出/保存HomeWallArt1并查看最终渲染。24模型几何/分区UV/独立索引/不透明PNG随后通过，再从入口完整执行成功。模型数量/总三角面仍为24/40232，各模型目标Engine实际导入1骨骼，PNG512×512。

完整入口日志 `artifacts/home-release-0.79.0/build-attempt-2.log`，退出0；失败取证保留在attempt-1.log。固定三程序集哈希/API/保留ID、494104项家居DATA/条件撤销规则、所有既有规则/原生隔离/资源/XDB/分类/品牌及包守卫通过。实际分类73行，24家居模型与28个家居资源逐字节对照包内源文件；239真实注册/注销及原生压缩读写往返保持。net472 Release成功，0警告、0错误。

补充 `home-native.log`：**325项**，针对同一实际DLL与目标原生数据库/组件/原生槽包，通过真实实体保存/重载保留16槽和完整value/count、后8槽拒绝新增/增长/负数移除/溢出、Local及Server普通移动/拖放拒绝且不扣源物品、满背包拒绝/部分及全部取出/取空后禁止回填、Client接收原生旧槽快照、部分取出后再次保存重载、原版容器不减容、拆除一次返还16堆共136件且释放注册；实际新几何方法检查四朝向、各格碰撞边界、床垫/床头/桌面/椅面采样接触及坐标溢出。全为内存隔离fixture，没有打开玩家存档或运行游戏。该检查已加入今后完整构建流程；本轮在主构建后针对相同DLL单独执行通过，没有为纯测试/文档变化重复打包。

产物：主包 `荒野探险家.netmod` 与同字节版本副本 `荒野探险家-0.79.0.netmod`，**11664085字节，204条目**。SHA256 **`0EB07B82270328176EAE2F131036D39497074F53516A9391BA3872F7E4613170`**；内嵌DLL SHA256 `11997297D03E7207D519C545E6880F5C7119B4B9F75C47B68599A4E84FDCA3CA`，AssemblyVersion `0.79.0.0`，MVID `ce3d3cd2-045a-4be7-9496-baabc5e0f193`。未携带游戏DLL/PDB/APK，工具、预览和可编辑场景不打包。

Windows上述编译/原生导入/隔离检查及包完整性**已确认**。完整世界多格放置/取消/异常撤销/跨区块、睡眠/唤醒/双人、触屏/图标、Android7723、真实Local/Server/Client并发与同步**待验证**；原生加工包绕过UI和其它Mod直接写公开槽位的边界仍见V2专项。不可把隔离测试称为手机或真实多人兼容。构建生成的无关abyss-eclipse/validation.json仅有浮点尾差，已恢复构建前内容，没有丢弃用户修改。

## 2026-11-08 本地家居扩展964–970：未执行构建/自动测试/游戏

按用户沿用限制未运行Test-Environment、dotnet构建、测试程序、Engine导入器、打包器或游戏；没有新DLL/netmod/发布哈希。维护了保留ID范围903–970、24模型及两份来源清单/共享PNG/新增CSV的检查逻辑，以及新根DATA/模型覆盖规则用例，这些修改没有运行，不报告通过。

实际执行仅包括源文件读取与编辑、原生260个方块Index及Sleep API静态取证、Blender MCP几何/UV导出、8个前视与5类背面预览和独立编辑场景保存。新增模型导出记账10988三角面；预览做了目检，没有原生导入、Android或实际联机执行。只读目标EXE哈希与固定记录一致，不能继承为本轮功能实测。

新增壁炉、2×2一桌两椅、2×2双人床、8格床头柜、三款贴墙挂画，分类及协议格式保持。四朝向/空格拒绝/部分写入撤销/拆除一次掉落/跨区块、真实睡眠/唤醒/双人、旧槽保护/保存重进、触屏和服务端同步全部**待验证**；旧V1/V2记录各有边界，详见[扩展说明](HOME-EXTENSION.md)。

## 2026-11-08 本地现代科技家居 V2：未执行构建/自动测试/游戏

按本轮用户明确限制，未运行Test-Environment、dotnet构建、任何自动测试或游戏进程；没有新的DLL/netmod与发布哈希。Blender官方MCP执行了真实几何/UV/颜色图集导出、离线预览和编辑场景保存；这些是美术制作，不是SCNET导入、设备或联机测试。V2来源记录中的29244三角面/16模型为导出器记账，不能继承下方V1的实际Engine导入/491535断言/Release通过结论。

当前源码增加自有库存的8格写入限制，保留16格旧数据和原生同步，历史槽使用点按普通移动到背包；没有裁剪/清空数组或改协议。编译、旧16格满箱/部分取出/保存重进/拆除掉落、背包满拒绝、真实服务端存入拒绝、多玩家并发及触屏分辨率均**待验证**。已知原生加工回填风险通过本面板禁止历史槽拖放规避，不扩展为恶意原生包安全已确认；剩余阻塞见[专项说明](HOME-FURNITURE-V2.md)。

## 2026-11-08 main 0.78.0：六类原创家居

新增957–963、独立家居Tab、原生16格储物、龙头/窗帘/冰箱门状态和有界两格生命周期；未修改旧物品身份或Builder Assistant实现。新增请求239，旧240–254保持。造型通过已安装的Blender技能链与官方MCP执行，工具链实际安装并完成只读场景查询、建模、渲染和保存；不是仅写了未执行的Blender脚本。

本机Windows工具链：Blender5.1.1（build b70da489d7f4），官方发行zip SHA256 `307123CAA3BAD0C1D04EC373A2F22F622C403EECB34B9C646EDE104906B04CED`；官方Blender MCP1.0.2源码提交`dbbf836ad4b1025f14a2b3b504c43903f39e0b04`，独立venv与127.0.0.1:9877。Codex连接名blender已写入本机配置并由`codex mcp get blender`回读。MCP实际返回工具列表、默认场景与建模结果；持久场景使用独立后台会话，避免短命令结束造成场景丢失。

实际命令（仓库根；均为本机开发路径，不编入游戏逻辑）：

```powershell
$env:FrameworkPathOverride='D:\Dev\Tools\net472\build\.NETFramework\v4.7.2'
$env:PATH='C:\Users\85196\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;'+$env:PATH
.\SCIE-Port\scripts\Test-Environment.ps1 -GameDir 'D:\Games\SCNET-x25.01.17'
.\SCIE-Port\scripts\Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
python .\SCIE-Port\scripts\Test-HomeGeometry.py
.\SCIE-Port\scripts\Test-HomeFurniture.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -AssemblyPath '.\SCIE-Port\artifacts\build\SCIEPort.dll' -Package '.\SCIE-Port\artifacts\荒野探险家.netmod'
```

前两次模型导出暴露默认UVMap串图和极薄倒角退化三角形，均在本轮图集激活与倒角上限修正后重新导出。16个最终模型均由目标`Engine.Media.ModelData.Load`实际导入为1骨骼，合计30000三角面，单模型728–2924；PNG512×512/完全不透明、几何/独立索引/分区UV/源哈希检查通过。补充目检修正吊柜多余底座与转角沙发同面接缝；预览来自最终Blender网格，不当作游戏画面。

`SCIEPort.Home.Tests`通过491535断言：非法DATA清理、全部旋转/模块/状态、掉落闭包、上下配对、取消/陈旧/占用拒绝、权限拒写、提交后异常条件回滚、撤销失败分类与第三方替换保留。直接测试真实PackageManager的255项容量（255不能索引），39个原生ID空闲审计及239注册/注销；两种动作均经原生压缩写流/解压读流往返，未压缩载荷17字节。原生读写流测试不代表真实多人。

完整Release构建、旧回归、原生数据库验证、分类枚举、打包禁带二进制和本批19个资源的包内/源SHA一致性检查通过；保留初稿255越界及修正过程，最终守卫实际注册239。本机正式输出为`荒野探险家.netmod`与同字节`荒野探险家-0.78.0.netmod`。最终文件指纹以本次构建日志与`artifacts/home-furniture/release-summary.json`为准。回归脚本重写了阿比斯设计验证JSON的浮点尾数，已检查为生成噪声并恢复，不混入家居提交。

范围结论：Windows指纹/编译/导入/隔离规则/包**已确认**；Android7723、完整世界放置/拆除/库存保存、触屏多分辨率及真实Local/Server/Client**待验证**。没有在手机、主机或普通客户端执行本轮功能，不继承旧版反馈。人工步骤见[家居验收](HOME-FURNITURE.md)。

## 2026-11-04 main 0.77.0：整合云天书典0.1.4

基线7eb3ddf。用户本会话反馈独立0.1.4“测试通过”并授权合入荒野探险家；只把该反馈记为独立版本次功能验收，不推定整合包已在手机测试。源码/资源/测试迁入SCIE-Port，独立工程及ModLoader退休，只有SCIEPort.dll；保留956、GUID、缓存/进度格式和HTTP适配。新实用工具Tab与独立槽位主题，不改其它神器逻辑或Builder Assistant。

实际命令（仓库根目录；以下PATH/Framework均为本机依赖，不写入运行时代码）：

```powershell
$env:PATH = 'C:\Users\85196\AppData\Local\Microsoft\dotnet;C:\Users\85196\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;' + $env:PATH
$env:DOTNET_ROOT = 'C:\Users\85196\AppData\Local\Microsoft\dotnet'
$env:DOTNET_ROLL_FORWARD = 'Major'
$env:FrameworkPathOverride = 'C:\Users\85196\.nuget\packages\microsoft.netframework.referenceassemblies.net472\1.0.3\build\.NETFramework\v4.7.2'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:\Games\SCNET-x25.01.17
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:\Games\SCNET-x25.01.17 -Configuration Release
# PowerShell7，读取本机已提取快照；这些取证文件不提交。
./SCIE-Port/scripts/Test-CelestialCodexAndroidBcl.ps1 -AndroidBclDir artifacts/celestial-audit/android-bcl -CecilPath D:\Dev\Tools\ilspy\.store\ilspycmd\9.1.0.7988\ilspycmd\9.1.0.7988\tools\net8.0\any\Mono.Cecil.dll -NegativeDll artifacts/celestial-audit/CelestialCodex-0.1.3-negative.dll
./SCIE-Port/tests/SCIEPort.CelestialCodex.TargetTests/bin/Release/net472/SCIEPort.CelestialCodex.TargetTests.exe D:\Games\SCNET-x25.01.17 (Get-Location).Path (Join-Path (Get-Location) 'SCIE-Port/artifacts/build/SCIEPort.dll') --https-probe
git diff --check
```

结果：最终环境/完整构建/快照审计及最后公网重试exit0，Release零警告/零错误，固定Windows三程序集SHA匹配。较早整合DLL的公网三阶段检查成功；最终打包DLL补测先后在详情、目录请求触发12秒预算的TaskCanceledException，第三次完整探测三次200。其间同来源curl也出现0字节超时，bin/Release DLL复测成功，两个构建147个阅读方法的规范IL指令体相同；未放宽预算或增加产品自动重试，公网稳定性仍待验证。最初完整构建因默认PATH缺Python与net8运行时中断；给当前进程提供已安装Python和SDK9 Major roll-forward后通过，没有降低/跳过守卫或改TargetFramework。完整日志保存在忽略的`SCIE-Port/artifacts/celestial-integration-build.log`。美术验证生成的validation.json仅有本机浮点末位差异，已恢复，未混入提交。

| 范围 | 实际结果 |
|---|---|
| 阅读Core/Network | 408项通过，含离线/容量/缓存/进度/严格JSON/revision、取消/超时/关闭迟到结果、真实loopback禁跳转/无Cookie、裁剪HTTP结构模拟与诊断。 |
| 实际整合DLL书典目标检查 | 12286项/348条外部成员，唯一956、单一既有ModLoader、XDB类名/GUID、原生CSV/XDB/PNG、零武器伤害、DATA0、SCIEPort.Tools、本地UI异常边界/释放、书典namespace无地形/生命/移速/房间协议调用、0.1.3重建负对照通过。当前目标目录已装包0个；不能据此宣称未知第三方Mod均无冲突。 |
| Android BCL元数据 | 231个书典直接方法/字段引用可解析，0缺失；核验实际快照的HTTP私有策略布局与ToString重写。旧0.1.3重建DLL检出4个缺失成员。作用域仅书典及其嵌套状态机，非整个SCIEPort DLL；同一快照三哈希/MVID见[独立0.1.4取证](../../docs/CELESTIAL-CODEX-HTTP-0.1.4.md)。 |
| 实际最终DLL HTTPS/解码 | 本轮较早bin/Release DLL及最终artifacts/build DLL最后复测均读取目录20本、clouds-and-stars详情/c1正文三次200，4279/362/6211字节，正文2097 UTF-16单位，revision `1ab420b0764a28b0916d0708089e48de3a171f28e96c8c031324f5ad5e61f55e`。保留中间两次12秒超时记录，公网稳定性待验证。只读，没有部署/写生产内容。 |
| 分类/主题 | 794条规则、173项原生分类/翻译/幂等/衣物隔离，26 CSV/59行逐字节分类检查通过；书典独立主题，新工具Tab，原神器/圣兽主题保持。 |
| 旧功能完整回归 | 原离线规则/美术与音频/数据库守卫全过；神器图谱437、GUID/整DLL解析27、原解析与设置1347、悬浮陈列器651、圣剑522、空间26038、死亡军势449、共享星门605、断界890、虚夜989及既有载具/植物/圣兽套件通过。均为Windows隔离与资源检查，未运行完整游戏/实际网络房间。 |
| 包 | 176条目，只有SCIEPort.dll，新CSV/XDB/Book.png与最终DLL逐字节核对，原品牌/内部身份/版本一致，禁带独立DLL。最终正式包与版本副本完全相同。 |

最终两个包均为 **10577715字节**，SHA-256 **`B7EDFAA0A8C4314B43BA801664D15CDD5F8717C8086700BF8912C1F348C86CC4`**。SCIEPort.dll程序集/FileVersion **0.77.0.0**，最终DLL MVID **`46d502e021664666ab7f7fc63633f198`**。正式包`SCIE-Port/artifacts/荒野探险家.netmod`，版本副本`荒野探险家-0.77.0.netmod`；产物不提交，源码/测试/文档仅本地main提交，不推送。

整合包Android7723分类/背景/触屏、缓存续读及旧世界升级、真实Local/Server/Client仍 **待验证**；同装独立CelestialCodex和混版联机 **不支持**。安装/验收见[书典说明](CELESTIAL-CODEX.md)。
## 2026-11-06 main 0.78.0：其它神器PixelFX与共用预算

基线`db11fe8`/0.77.1。按开发规范先检查并记录候选，再为圣剑/昆古尼尔/波塞冬/阿比斯接入6种固定MIT效果；工具类双眼/图谱评估后不加召唤光柱。选型分别写入四神器专项与[本轮总记录](PIXELFX-ARTIFACTS-0.78.0.md)。九效果共用1024×2048/186帧/8MiB图集、单世界池/三档总预算，补晚包剩余帧与定长精灵事件门。原3D、伤害/冷却/默认属性、权限、存档、物品身份、Hook和240–254协议保持。

实际命令（仓库根，SDK9.0.314、Windows PowerShell5.1、net472目标；Node内置模块、Python3.11/Pillow）：

```powershell
node SCIE-Port/tools/pixelfx/export.mjs
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17
dotnet run --project SCIE-Port/tests/SCIEPort.PixelFx.Tests -c Release --nologo
python SCIE-Port/scripts/Test-PixelFxAssets.py
dotnet msbuild SCIE-Port/src/SCIEPort/SCIEPort.csproj /restore /t:Build /p:Configuration=Release /p:SCNetGameDir=E:/SCNET/SCNETx25.01.17 /nologo /verbosity:minimal
$env:PYTHONUTF8='1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release *> artifacts/pixelfx-0780-build.log
# 首次全量回归在原Corn测试启动时出现主机OutOfMemoryException，未跳过该项。
dotnet build-server shutdown
dotnet run --project SCIE-Port/tests/SCIEPort.Crops.Tests -c Release --nologo
$env:MSBUILDDISABLENODEREUSE='1'
$env:DOTNET_CLI_USE_MSBUILD_SERVER='0'
$env:UseSharedCompilation='false'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release *> artifacts/pixelfx-0780-build-retry.log
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-PixelFxGpu.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/pixelfx-0780-gpu-final
git diff --check
```

首轮全量命令退出1，仅报原玉米规则测试启动时OOM；当时主机可用物理内存约1.65GiB、虚拟提交余量约1.51GiB。关闭SDK构建服务器后原Corn26项独立通过，关闭本轮子进程的构建服务器复用/共享编译后，完整构建重跑退出0、无warning/error；未修改玉米源码或跳过规则。其余列出命令通过，最终DLL再执行完整GPU夹具通过。固定Windows三程序集SHA与既有x25.01.17记录一致，API1.42/SC2.4.10.6/net472保持。

| 检查 | 结果 |
|---|---|
| 播放器/事件门 | 493项：九clip的帧/UV，late Age不回退世界时钟、不清掉其它效果，过期拒绝，owner/cast/family/phase隔离、重复/租约/回退/饱和/清理及空间cue合并。10万池/帧/UV循环207ms/0字节，另10万去重事件0字节；主机CLR数据，非手机性能承诺。 |
| 资源、来源及原实现 | 1193项：31固定blob/SHA、186个非空帧/透明留边、关掉splash石头、3坏清单负对照，PNG/JSON/两份C#/完整MIT逐字节重导出；旧78帧RGBA逐格一致；原35文件及新增32文件剥离明确表现接入行后匹配各自原基线。 |
| 最终Engine/OpenGL | 1351项：九效果×三档、动画/减闪/遮挡/侧视/20:9/屏幕边缘/覆盖及quad；调用真实四神器适配器，验证圣剑重复/晚包/取消无未来爆发、海神0.3秒和阿比斯1.25秒旧时点、神枪cue合并、全神器同池压力、多相机不重复、因饱和丢弃后不补播、清理重接。 |
| 旧视觉对照 | 与0.77.1同名29张原生GPU画面逐像素一致，0张变化；新六效果及四神器适配器场景已另行检查。 |
| 原规则/资源/原生隔离与包 | 751项雷神、389项神枪、3397项海神、806项圣剑规则及521项圣剑原生、449项死亡权柄、26038项空间、890项断界斩、775/170项库存纯/原生等全量回归通过；原模型/纹理/图标/音效、数据库、品牌和包检查通过。最终BCL审计3024方法/23777调用点，无直接BCL TryParse或Guid/UInt32 Parse引用。 |

包 `SCIE-Port/artifacts/荒野探险家.netmod` / `荒野探险家-0.78.0.netmod`：**11,490,593字节、176条目**，版本副本逐字节相同。

- 包SHA-256：`D876AE69E98C098AE29DA6E44F12528E3C273ECCED6841D4D63D58A83A63A077`。
- DLL SHA-256：`560B633B1A4E9EC29F6F35A9365F3DD9278B254769525AEF4AC9E7201E066E7A`；MVID `1c7eafff-c7fb-4fed-82de-181e9d19a2e8`。
- PNG936,298字节，SHA-256：`0A5F6ECB559BCFF0027A833AAD1ABCD0F2E996C4B9FE7149B12A4F1A82BD1BE8`，运行纹理8MiB，无mipmap。
- 与0.77.1无新增/移除包条目，仅DLL、modinfo、THIRD-PARTY-NOTICES、PixelFxStormhammer PNG/JSON五项字节变化。原模型/图标/音效/CSV/XDB及完整MIT不变；不带JS/工具/源码/专有程序集。

[离线帧预览](assets/pixelfx-v0.2/contact.png)及[四神器目标原生合成图](assets/pixelfx-v0.2/engine.png)已视觉检查，非游戏/手机录屏。本轮没有启动完整游戏、Android/7723或真实网络房间；实际Local/Server/Client、触屏、8MiB资源与10分钟多人性能/设备恢复仍**待验证**，验收已单列在专项。同房统一0.78.0，旧版混装不支持。仅本地main提交，不push/上传。

## 2026-11-06 main 0.77.1：PixelFX空闲/覆盖优化与神器开发规范

基线`67ec6de`/0.77.0。新增空闲绘制门、同GameTime/同档过期检查复用、平方距离/零alpha剔除、真实ViewProjection四角屏幕外测试及1.0/1.5/2.0视口面积的三档叠加预算。原图集/清单/帧表/许可、3D雷电、伤害/冷却/默认神器属性、存档与协议保持。根AGENTS.md和SCIE-Port/AGENTS.md同步加入“新建/改造神器特效前先评估PixelFX”要求，另补[评估模板与规则](PIXELFX-DEVELOPMENT-STANDARD.md)、固定244效果索引和[优化专项](PIXELFX-OPTIMIZATION-0.77.1.md)。

实际命令（仓库根，SDK9.0.314、Mod为net472；固定Windows x25.01.17，三程序集SHA与上一条记录相同）：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17
dotnet run --project SCIE-Port/tests/SCIEPort.PixelFx.Tests -c Release --nologo
python SCIE-Port/scripts/Test-PixelFxAssets.py
dotnet msbuild SCIE-Port/src/SCIEPort/SCIEPort.csproj /restore /t:Build /p:Configuration=Release /p:SCNetGameDir=E:/SCNET/SCNETx25.01.17 /nologo /verbosity:minimal
$env:PYTHONUTF8='1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release *> artifacts/pixelfx-0771-build.log
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-PixelFxGpu.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/pixelfx-0771-gpu-final
git diff --check
```

上述均退出0，完整构建日志无warning/error。根环境及构建内移植环境检查、API1.42/SC2.4.10.6/net472和固定三SHA通过。

| 检查 | 实际结果 |
|---|---|
| 播放器 | 239项：原帧/池/优先级/清理检查，加空池0扫描、同tick复用、同tick切档不跳过、回退及过期后空闲；最终构建10万池/帧/UV循环192ms、稳态0字节（独立首轮226ms，非Android性能证据）。 |
| 资源与机制保留 | 512项及3个坏清单负对照通过；35文件仍以原7b77b7c逐字节校验，未覆盖基线，仅剥离明确绘制门/矩阵接入；22上游blob/哈希、PNG/JSON/C#/许可离线重导出一致。 |
| 最终DLL目标Engine/OpenGL | 601项：原动画/三档/减闪/遮挡/侧视/20:9/压力及新增覆盖预算、屏外不占预算、边缘可见不误删、近处重叠减少quad、空场景/仅符文/仅精灵/过期/清理绘制门。测试生成GPU帧，已目视检查屏幕边缘结果。 |
| 原规则及全量Release/包 | 751项雷神、775项库存纯规则与170项目标库存API通过；原其它神器/载具/生态/数据库/协议/存档隔离回归和包检查全部通过。最终DLL解析审计3008方法/23670调用点，无直接BCL TryParse或Guid/UInt32 Parse引用。 |
| 与0.77.0包对比 | 176条目集合相同；只有SCIEPort.dll和modinfo.json字节变化，全部资源及署名文件不变。主包与0.77.1版本副本字节一致。 |

另外比较0.77.0/0.77.1原生GPU夹具的25张同名既有场景PNG，逐像素全部一致（0张变化）；新增屏幕边缘与近处覆盖压力场景另验收。

最终 `SCIE-Port/artifacts/荒野探险家.netmod` / `荒野探险家-0.77.1.netmod`：**10,884,588字节、176条目**。

- 包SHA-256：`45BD798D44E28B8AB316C4B6243DA3D8C06E2AADA7F0ABEF0197FF482BE64734`。
- DLL SHA-256：`AC65E0D8FBF6E5AC65A05B67DFA94C09A22475D671C03286F9A078AD686090EB`；MVID：`6a078fc4-7671-4028-b5d1-9c59e850ff02`。
- 图集SHA-256仍为 `5C98C465989513C586451574EAD260840A6F71B4290C218FFA36A825767F82F7`，4MiB运行纹理，PNG328,340字节；JSON/许可和帧数保持。

本轮未启动完整游戏世界、手机或真实房间；Android7723、触屏、实际Local/Server/Client、多人P95帧耗/内存/发热及设备恢复仍**待验证**，详见优化专项单列清单。同房统一0.77.1，旧版混装不支持。仅本地提交，不push或上传。

## 2026-11-05 main 0.77.0：PixelFX × SCIE-Port V0.1

基线main `7b77b7c`。参考固定MIT源码`patch-gg/pixelfx@a84159688af3ca37a4be05a0d422b94451b2e24e`，三种技能演出离线导出78帧PNG/JSON与C#表。固定池及TexturedBatch3D层接入原LightningScene，只加现有去重事件的表现调用。原3D雷电、数值/冷却、神器默认属性/库存、存档和所有包的代码保留。具体源帧、档位、生命周期和**单列实机验收**见[PixelFX V0.1](PIXELFX-V0.1.md)。

实际命令（仓库根，Windows PowerShell 5.1、.NET SDK9.0.314，目标Mod仍为net472；Node内置模块、Python3.11/Pillow；未安装npm依赖）：

```powershell
node SCIE-Port/tools/pixelfx/export.mjs
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17
dotnet run --project SCIE-Port/tests/SCIEPort.PixelFx.Tests -c Release --nologo
dotnet run --project SCIE-Port/tests/SCIEPort.Stormhammer.Tests -c Release --nologo
dotnet msbuild SCIE-Port/src/SCIEPort/SCIEPort.csproj /restore /t:Build /p:Configuration=Release /p:SCNetGameDir=E:/SCNET/SCNETx25.01.17 /nologo /verbosity:minimal
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-PixelFx.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/src/SCIEPort/bin/Release/net472/SCIEPort.dll
$env:PYTHONUTF8='1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release *> artifacts/pixelfx-0770-build.log
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-PixelFxGpu.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/pixelfx-gpu-final
git diff --check
```

上述均退出0。Release与完整打包日志无warning/error。根/移植环境核对三程序集SHA：Survivalcraft.exe `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`；Engine.dll `98F2035B98129259567E39ECAC46638226B46A842D3062D83AA934716E770694`；EntitySystem.dll `7A87E6435DBC81652D610D26934BBD7594314C3D4A7DD7C765DF4F5BB67ED19C`。版本2.4.0.0/API1.42/SC2.4.10.6/net472保持。

| 检查 | 结果 |
|---|---|
| PixelFX纯播放器 | 229项通过：非法输入/溢出、帧期/提前过期、缩放蓄力窗口、UV、优先级、三档、降档、时钟回退、引用释放。主机10万池/帧/UV循环150–205ms、稳态0字节；不是手机性能结论。 |
| 图集/重导出/原代码保留 | 512项通过：22固定源码Git blob/SHA、78非空帧/透明留边、3个坏清单负对照、PNG/JSON/C#/许可逐字节重导出一致；35原文件剥离明确接入行后与基线一致。 |
| 目标ABI/导入与包 | 真实Quad签名/顶点字段、PNG原生RGBA、DLL帧表与包内PNG/JSON/完整MIT字节一致；JS/工具/基线不入包。 |
| 最终DLL原生Engine GPU | 461项通过：三种动画×三档、帧推进、减闪、墙体遮挡、侧/高视角、20:9、0.28秒蓄力可见与终止、200次生成压力的池/quad/顶点/索引上限、距离/背后剔除、清理/重接。 |
| 原雷神规则与库存 | 751项雷神、775项分类/主题纯规则及170项目标库存API通过；原+20%自有移速/+10%相乘攻速与专属主题保持。 |
| 完整Release/既有回归 | 构建强制调用的新专项，以及原世界/空间/死亡权柄、载具、海神/圣剑、图谱、陈列器、四圣兽、生态、资源和数据库全部通过。最终整DLL扫描3001方法/23623调用点，无直接BCL TryParse或Guid/UInt32 Parse引用；这不等于所有Android BCL已实测。 |

最终产物：`SCIE-Port/artifacts/荒野探险家.netmod`，**10,883,956字节 / 176条目**；`荒野探险家-0.77.0.netmod`逐字节一致。

- 包SHA-256：`B9B6059C850B4E91CE529E68F8389C750D6E34D8A47D87D243E9556E95EB0347`。
- SCIEPort.dll SHA-256：`9FC92509B100888B6C43F6FC06B130D59B602D52C25B3E3059D86DDEF018AED2`；MVID：`5285becc-77a7-4bc6-a4e4-b50679451f27`。
- 图集：328,340字节/1024×1024；SHA-256 `5C98C465989513C586451574EAD260840A6F71B4290C218FFA36A825767F82F7`。
- 新运行条目仅PNG（328,340字节）、JSON（6,392字节）、完整MIT许可（1,093字节）；THIRD-PARTY-NOTICES同步署名。

原生GPU工具首次编译暴露测试夹具把顶点字段写成TextureCoordinates；回到目标反射取证后修正为实际TexCoord，重新编译/执行及最终DLL复测通过，未为通过检查伪造接口。

离线[帧预览](assets/pixelfx-v0.1/contact.png)与[真实目标Engine合成绘制](assets/pixelfx-v0.1/engine.png)已视觉检查；它们不进入运行包，不是Android或完整游戏录屏。

**Android/7723、实际单机/主机/普通客户端/旁观者、延迟/晚加入、触屏分辨率、设备恢复及10分钟多人性能全部待验证。** 本轮未启动完整游戏/网络或玩家存档；手机重打包必须另取程序集证据。实机检查不得用上述隔离结论替代。只本地提交，不push、不建远端Release或上传。

## 2026-11-03 main 0.76.2：阿比斯普通玩家攻击与释放反馈

基线`a53d5f2`/0.76.1。用户报告联机提示需要主机确认并要求所有玩家可用。确认重击“主机确认中”只是自动回执文案、无人工审批入口，且收到成功事件未即时清除文字；另确认虚空普攻仍有V0.1直接排除Client及Server非主玩家的真实限制。现将两种形态的普攻输入统一送入既有252 Action5，由主机自动认证/定段/结算，复用原虚空目标选择、基础伤害与保护逻辑。重击/空间/领域文案精简，成功重击即时清除等待反馈。见[原因与实现](ABYSS-MULTIPLAYER-0.76.2.md)。

实际命令（仓库根，SDK9.0.314，Mod为net472）：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-DeathAuthority.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-AbyssSpaceV2.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-WorldCut.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
$env:PYTHONUTF8='1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release > artifacts/abyss-multiplayer-0762-build.log 2>&1
```

环境、最终专项和完整Release/规则/资源/数据库/包校验均退出码0。固定Windows x25.01.17三程序集SHA匹配，API1.42/SC2.4.10.6/net472保持。

- 军势/双形态/普通玩家原生隔离 **449项通过**，原423项保留，新增26项。Local与认证普通客户端均产生原生22/22/34基础伤害调用，第三段恢复期间下一轮首击22可正常到达；重复序号、过快请求、跨世界/伪造Caster/旧连接、NaN/后向/未归一方向、封印/卸下武器均拒绝；伪造Target/A不能指定段数/伤害，墙体和契约友军保护通过。Local/房主/Client真实输入入口均先提交请求，Client不直接结算。原生AttackBody记录器停止后续游戏副作用，这些不是实机伤害或真实网络会话。
- 空间/重击隔离 **26038项通过**：普通客户端原有重击、折跃准备/提交/确认、失败回滚与权威检查保持；补测重击仅提交请求、收到成功事件自动开始客户端表现并立即清除待回执文字。断界斩原生 **890项**、主机瞄准/星门 **13项**、领域协议/生命周期 **989项**回归通过。领域本次只改两处提示，冻结守卫逐字还原这两处后仍匹配原基线，不更新基线或放行算法变化。
- 圣剑806规则/521原生、陈列器650、图谱436、库存775规则/170原生及其余完整回归通过。解析1347及GUID/调用检查27项通过，扫描2975方法/23492调用点，无直接BCL TryParse或Guid/UInt32 Parse引用。原神器持有移速/攻速/专属背景与资源守卫通过。
- `.netmod` **10,554,576字节 / 173 entries**；ZIP完整、通用包/版本副本字节一致、DLL与Release一致。对0.76.1条目集合相同，**170份Assets逐字节不变**，只改变`SCIEPort.dll`与`modinfo.json`。圣剑、陈列器、图谱、骑士资源保持；没有打包游戏程序集或PDB。忽略目录机器记录为`artifacts/abyss-multiplayer-0762-verification.json`。

```text
netmod SHA-256 E7751EBE2E8E2F52482148D328BD3524B364EB7FDE06617438EE196F26C61FDD
DLL    SHA-256 D2F346C6E64900C7E6412116F4E25EC7A7BA4C93354636BFD94C11F607507A07
```

固定Windows环境、离线组件/规则和Release/包检查 **已确认**。没有运行完整游戏、手机或真实双端联机；Android7723触屏、多分辨率、真实单人/房主/普通客户端/晚加入及延迟下的普攻/重击/技能反馈 **待验证**。既有图谱解放真名、角色/目标/冷却验证仍适用于所有玩家，不是人工房主权限。旧服务器不处理虚空Action5，旧版混装 **不支持**，各端统一0.76.2。无字节布局、Hook/加载器入口、存档、物品ID或蓝图能力变更；只提交本地main，不推送。

## 2026-11-03 main 0.76.1：拉取最新代码并在本机重新打包

用户要求“查看Git，拉取我的最新代码，打个netmod包”。本地与远端main均为`644aa47`；执行`git pull --ff-only origin main`返回`Already up to date`。构建代码保持该提交及0.76.1版本，不改功能、ID或协议；保留原有未跟踪的工作记录。

实际命令（仓库根`E:/Survivalcraft2`，.NET SDK 9.0.314，Mod仍为net472）：

```powershell
git pull --ff-only origin main
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:/SCNET/SCNETx25.01.17
$env:PYTHONUTF8='1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release > artifacts/latest-main-0761-20261103-build.log 2>&1
```

上述命令均退出码0。固定Windows x25.01.17三程序集哈希匹配，net472/API1.42/SC2.4.10.6保持；完整Release、规则/原生组件隔离、资源/品牌/数据库和包检查通过。圣剑806规则/521原生、陈列器650原生、图谱436原生、军势423、库存775规则/170原生、解析1347及GUID/调用审计27项通过；审计2974方法/23488调用点，无直接BCL TryParse或Guid/UInt32 Parse引用。没有运行完整游戏、Android或真实网络会话。

成品包含圣剑953、悬浮陈列器954、神器图谱955及其六份CSV/XDB；骑士与随机召唤/60秒冷却保持。ZIP完整性、173条目无重复、170份Assets与打包暂存区逐字节一致；其中166份直接位于src的资源亦与源码字节一致。DLL与Release输出一致，主包与版本副本一致；不含游戏DLL、EXE、APK或PDB。验证结果另存忽略目录`artifacts/latest-main-0761-20261103-verification.json`。

本机新产物`SCIE-Port/artifacts/荒野探险家-0.76.1.netmod`及`荒野探险家.netmod`：**10,554,483字节 / 173 entries**。以下指纹对应本次重新构建，不沿用上一环境的包指纹：

```text
netmod SHA-256 8820A0BB0BB80F40C806269A508C7488CE9511E791DD059992DD1072D6368DCE
DLL    SHA-256 3E1FABDF81BC406DE127FA0CED8C397BEF0B518D705A3BDC0B52AF91ADAE00AC
```

固定Windows环境/离线检查 **已确认**；Android7723、新旧世界、触屏多分辨率及实际单人/房主/普通客户端 **待验证**。同房统一0.76.1，旧版混装不支持。此次只将构建记录提交本地main，不推送。

## 2026-11-03 main 0.76.1：合并最新远端并准备推送

用户明确要求“帮我推送到远端”。初始本地main `d14cd06`工作区干净；远端main已新增`f1c2279`，双方分别有10/1条独有提交。因此先fetch并真正合并，完整保留两边历史；本轮推送授权是根AGENTS默认仅本地提交规则的当次例外，不修改长期规则。

保留本地圣剑953、悬浮陈列器954、神器图谱955/254与Android解析修复，合入远端最新随机召唤/60秒CD和异常实体Dispose修正。0.76.0手选行为由远端最新规则替代：单次5/10/15/20/30/20分桶，依次三头犬/骨龙/骑士/战马/猎犬/失败；有效尝试先扣CD，不重抽。252字节布局保持，Action4忽略Target、Kind1 D支持60秒，253/254和旧身份/存档保持。冲突保留本地Codex Actor门控、私有Summon的Authority检查、两边测试文件与历史文档；版本统一0.76.1，图谱移除过时的指定类型介绍，界面维持简短“召唤”。

实际命令（SDK9.0.300，Mod仍为net472）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PYTHONUTF8='1'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
```

两条命令均退出码0；完整Release/回归/资源/包校验通过，日志`artifacts/merge-0761-release.log`。固定三程序集SHA匹配原记录，net472/API1.42/SC2.4.10.6保持。

| 检查 | 实际结果与范围 |
|---|---|
| 军势、骑士、模式与随机召唤 | **423项通过**。保留双方战斗/存储/模式/网络认证测试，远端100个分桶穷举及失败、唯一冲突、容量、60秒边界、重放、跨世界、旧连接、伪造Target与Client禁结算检查通过。旧手选专项由新随机专项替代。 |
| 图谱与随机召唤交叉 | 在上述423项中，封印阿比斯拒绝召唤和动作16–18；额外确认封印时抽签次数与CD均为0，解放阿比斯后可管理自由模式。图谱原生**436项**保持通过。 |
| 本地功能与库存 | 圣剑**806规则/521原生**，陈列器**650原生**，库存**775规则/170原生**通过；圣剑、陈列器和Compatibility源码与本地父提交无差异。 |
| Android解析适配 | **1,347**解析/实际设置与**27**GUID/调用检查通过；扫描**2,974方法/23,488调用点**，无直接BCL TryParse、Guid/UInt32 Parse引用。不能由桌面隔离结果推定手机运行时全部兼容。 |
| 资源与包 | 骑士原生导入**7骨/7网格/4,924三角**；其余资源/品牌/数据库/冻结源码守卫均通过。对0.76.0条目集合相同，**170份Assets逐字节不变**，只有DLL和modinfo改变；六份圣剑/陈列器/图谱CSV/XDB齐全。正式包和版本副本字节一致，DLL与Release相同。 |
| 实机边界 | 未打开完整游戏、Android7723或真实多人；新旧世界、单机/主机/普通客户端/晚加入、触屏多分辨率及性能 **待验证**。同房统一0.76.1，旧版混装不支持。 |

包`荒野探险家-0.76.1.netmod`：**10,554,519字节**，SHA-256 `7A99126A5249C0A88343747F4794B02BEFF334EE77E7C3CB898AB8600AF9A844`。指纹及比较结果见[机器记录](assets/merge-0761/validation.json)。构建生成的无关旧美术统计恢复父提交，未打包/提交游戏程序集或生成物。


## 2026-11-02 main 0.76.0：本地与远端功能合并

合并本地`68e1c93`/0.75.2与远端`84f13d6`/0.71.0，共同祖先`903afcd`；初始工作区干净。使用`git fetch --no-tags origin main`读取远端，再`git merge --no-ff --no-commit FETCH_HEAD`，保留双方完整历史。冲突逐项合并：美术字节规则/历史文档取双方内容，项目版本统一0.76.0，军势采用远端面板/模式/骑士与本地Codex权限及解析修复，保留双方测试入口和本地特殊资产/源文件打包。

**召唤规则由用户明确确认**：远端实际上是手选五种，没有概率表；用户最终选择“保留远端手选五种”。因此本版用远端0–4类型选择替代0.75.0的随机召唤/概率说明，成功才进30秒CD，已有唯一契约/其它失败不扣CD。旧随机专项替换为类型选择/非法类型/鉴权/容量/冷却/重放测试，没有以随机旧断言限制用户新决定。

实际命令（SDK9.0.300，Mod保持net472）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PYTHONUTF8='1'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 --output (Join-Path (Get-Location) 'SCIE-Port/artifacts/build') --nologo
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-DeathAuthority.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
```

根环境/ABI、合并专项、完整Release和最终包检查均退出码0。日志`artifacts/merge-076-compile.log`、`artifacts/merge-076-release.log`。固定Windows三程序集SHA匹配，net472/API1.42/SC2.4.10.6、内部SCIEPort身份/旧物品ID和旧字段布局保持。252保留远端新增动作16–18、Kind3 D模式/C骑士姿态及Kind10挥剑语义；253圣剑、254图谱不回退。v2契约可选新字段缺省保持远端规则，陈列器/图谱原存储不迁移。

| 验证 | 实际结果与边界 |
|---|---|
| 军势/模式/骑士/召唤 | **350项通过**：双方原战斗/存档/认证、护卫/自由/攻击模式、近身停步/悬崖走廊、模式持久化/联机快照、骑士加速增量/贴身剑击/一次结算/冷却/收纳/身份同步；新手选测试覆盖0–4类型与非法类型、容量/唯一性、冷却/重放/跨世界/旧连接及Client禁直接生成。隔离原生组件，不是实际NPC游戏运行。 |
| 图谱与新命令交叉 | 新增5项断言纳入上述350：封印阿比斯时，选骑士及三种模式请求在分派前拒绝；只解放阿比斯后可切换自由模式。图谱整体**436**项仍通过，权限未被远端无门控Actor覆盖。 |
| 本地功能保持 | 圣剑**806规则/521原生**、悬浮陈列器**650原生**、图谱436原生通过；圣剑、陈列器、Compatibility及Loader源码相对本地父提交无差异，图谱只更新军势介绍。库存**775规则/170原生**、其它神器/载具/品牌/数据库/冻结源码守卫均通过。 |
| Android解析修复保持 | **1,347**解析/实际设置、**27**GUID/调用审计通过；扫描**2,973个方法/23,483个调用点**，无直接BCL TryParse或Guid/UInt32 Parse引用。不是手机BCL仿真，不能据此承诺完整Android兼容。 |
| 骑士模型/资源 | 实际目标Engine导入**7骨/7网格/4,924三角**，数据库、UV、不透明纹理与AABB预算通过；骑士三个Assets与远端父提交逐字节相同，授权说明追加保留。未重新设计模型或技能图标，现有软件/GIF为合成预览，非实机画面。 |
| 包内容对比 | 对0.75.2 **167份旧Assets逐字节相同**，无条目删除；新增骑士XDB/DAE/PNG，原条目只改变DLL、modinfo与新增原创骑士来源的THIRD-PARTY-NOTICES.md。首次比较白名单漏列来源说明，断言识别后补齐预期，不改包内容。954/955/953 CSV与XDB齐全，正式包/版本副本一致，DLL与Release相同。 |
| UI/实际游戏 | 采用远端简短手选五种/模式面板与原缩放，源码绑定守卫通过；完整单机/主机/普通客户端/晚加入、Android7723触屏/多分辨率/新旧世界和性能 **待验证**，未打开游戏或手机。 |

包：`荒野探险家-0.76.0.netmod`，10,554,597字节，SHA-256 `A72DF8C2310562E871296AFEF70363EC2386A7F12517D05E02052A382B77729F`。目标/DLL/包指纹、父提交和字节差异见[机器记录](assets/merge-076/validation.json)。同房统一0.76.0，旧版混装不支持。按用户要求完成本地main合并提交，不推送GitHub。


## 2026-11-01 main 0.75.2：UInt32及其余BCL TryParse补修

基于干净main `b30c574`。用户在上一修复后再次截图反馈`Method not found: bool System.UInt32.TryParse(string,uint&)`。该调用仍位于0.75.1图谱ReadRecords，上一轮只禁Guid系列不足。新截图未包含堆栈/MVID，未获取手机APK/BCL哈希；因此不将其身份表述为已精确匹配0.75.1，但源码/旧包确实含此缺失引用。

权限掩码改为独立十进制整数读取，完全避开UInt32.Parse/TryParse；0至uint.MaxValue有效、溢出/非数字/非零负数拒绝，原`mask & 255`语义和写入格式保持。其它15处BCL TryParse统一改用兼容适配：设置8布尔/2枚举、星门1整数/4浮点。GUID兼容保留；无新ID/Hook/协议/存档迁移，模型/技能/召唤概率及默认属性/主题保持。详见[解析修复与安装](ANDROID-GUID-LOAD-HOTFIX.md)。

实际命令（SDK9.0.300，目标仍net472；Major用于既有测试运行时）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PYTHONUTF8='1'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 --output (Join-Path (Get-Location) 'SCIE-Port/artifacts/build') --nologo
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Codex.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
```

以上环境/新DLL专项/完整Release及包检查均退出码0，三固定Windows程序集SHA匹配，目标net472/API1.42/SC2.4.10.6保持。日志`artifacts/parse-hotfix-compile.log`、`artifacts/parse-hotfix-release.log`。

| 检查 | 实际结果及限制 |
|---|---|
| 独立整数与解析/设置 | **1,347项通过**：0–255所有权限组合、uint范围/溢出/符号/空白/非法文本，固定种子1,000个有效整数与桌面原解析对照；布尔、严格整数/浮点及枚举格式对照，实际SCIEPortLoader.LoadSettings对8个布尔/2个品质应用合法值，非法输入保留原设置，结束恢复静态值。 |
| 图谱实际加载与旧回归 | **436项通过**：原权限/认证/存档/输入/加成回归保持，新增实际Subsystem.Load读取0/128/255/uint.MaxValue及非法/溢出掩码，不通过放开全部神器或重置进度绕过故障。 |
| 整DLL调用检查 | **27项GUID/审计通过**；检查**2,949个方法、23,127个调用点**，Mod没有直接System命名空间TryParse/TryParseExact或Guid/UInt32 Parse调用。适配器Int32.Parse/Single.Parse/Enum.Parse不在禁用范围；本检查不是完整手机BCL可用性证明。 |
| 负对照 | 从真实0.75.1版本包提取旧DLL至忽略目录`artifacts/parse-negative/SCIEPort.dll`，运行同一Test-Codex命令（替换AssemblyPath），按预期非零退出，首先拒绝`System.Enum.TryParse in SCIEPort.Mod.SCIEPortLoader.LoadSettings`。外层确认确实拒绝旧引用后退出0；日志`artifacts/parse-hotfix-negative.log`。 |
| 完整回归 | Build-NetMod全部旧套件/资源/数据库/禁带二进制检查通过，包含军势377、圣剑521原生、陈列器650原生、库存775规则/170原生；星门格式/XML安全及原冻结SHA保持，只规范化指定解析调用目标，不放开算法修改。 |
| 包差异 | 正式包与版本副本字节相同；与0.75.1条目名一致、**167份Assets逐字节相同**，仅SCIEPort.dll与modinfo.json变化，DLL匹配Release输出。 |
| Android/完整游戏/真实主机与客户端 | **待验证**：本次没有在手机或完整世界复测，桌面新旧存档/设置隔离及调用扫描不能替代Android实际接口、加载和同步验证。 |

包：`荒野探险家-0.75.2.netmod`，10,383,790字节，SHA-256 `B1F2072D3EBB7C4EBD58F1624FEF16BB40B7AD58E42203D9446F7BDEB973FC3D`。精确目标/DLL/包指纹见[机器记录](assets/parse-hotfix/validation.json)。只提交本地main，不推送；替换旧包后完全重启，先在可丢弃世界/备份上复测。


## 2026-11-01 main 0.75.1：Android世界加载MissingMethod热修复

基于干净main `67a09a6`。用户日志/截图证实图谱Load引用`System.Guid.TryParse(string,System.Guid&)`导致无法进入世界。日志Mod MVID `867e656d-6479-49fa-bb44-ae2fb7ed7d60`与从0.75.0版本包提取DLL的ManifestModule.ModuleVersionId一致；不是仅按显示版本推断。该用户Android运行时没有此接口，先前Windows验证未覆盖这一差异。未取得APK/BCL哈希，不推定与固定Windows程序集相同。

新增LegacyGuid兼容解析，图谱1处/星门4处统一使用Guid(string)构造器，格式/溢出/参数错误返回false，不吞其它加载故障。已有GUID文本、存档字段/真名掩码/星门链接、全部ID/协议与阿比斯随机召唤保持；不重置解锁。故障与安装说明见[Android热修复](ANDROID-GUID-LOAD-HOTFIX.md)。

实际命令（SDK9.0.300，Mod目标仍net472；Major用于已有测试运行时）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PYTHONUTF8='1'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 --output (Join-Path (Get-Location) 'SCIE-Port/artifacts/build') --nologo
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Codex.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
```

以上命令全部退出码0。根依赖/ABI与固定三程序集SHA匹配；编译日志`artifacts/guid-hotfix-compile.log`、完整日志`artifacts/guid-hotfix-release.log`。Mod保持net472/API1.42/SC2.4.10.6，无加载器/Hook/网络包或存档布局变化。

| 检查 | 实际结果及限制 |
|---|---|
| GUID解析和编译DLL调用 | **27项通过**：N/D/B/P/X、大小写/空白、空Target、null/空/非法/溢出/超长串处理；扫描**2,943个编译方法、23,112个调用点**，没有直接System.Guid Parse/TryParse系列调用，5处调用指向兼容解析器，解析器实际绑定Guid(string)。桌面检查，不是Android BCL仿真。 |
| 图谱原生 | **429项通过**：原权限/输入/存档/认证/独立加成回归保持，新增实际Subsystem.Load读取无TrueNames旧世界、已解锁世界、非法/空玩家记录混合有效记录，保留有效玩家掩码。没有通过放开全部神器来绕过故障。 |
| 星门/冻结保护 | 既有星门格式/往返/损坏拒绝/XML安全与权限检查通过。源码保护仅将指定文件中固定LegacyGuid调用目标还原后匹配原冻结SHA；原基线未更新，布局/算法超出此适配仍阻止构建。 |
| 完整回归/打包 | Build-NetMod全部套件通过，包含军势377、圣剑521原生、陈列器650原生、库存775规则/170原生及其它神器/载具/品牌/数据库/资产来源/禁带二进制守卫。 |
| 包内容对比 | 正式包与版本副本相同；对0.75.0所有条目名保持、**167份Assets逐字节相同**，仅SCIEPort.dll和modinfo.json变化。包内DLL与本次Release输出相同。 |
| Android7723/实际游戏/主机/普通客户端 | **待验证**：用户只提供了0.75.0失败证据；没有在手机运行修复包、进入世界或真实联机，不能将Windows隔离通过标为Android兼容。日志另有目录访问拒绝，本次未声称修复操作系统存储权限。 |

包：`荒野探险家-0.75.1.netmod`，10,383,327字节，SHA-256 `8C4D4205910740FE66E02CD0399778BDBBB8598CCE67C9F3FB37E1D79104CAE4`。目标程序集/DLL/包指纹及原故障身份见[机器记录](assets/guid-hotfix/validation.json)。本次提交本地main，不推送；手机先替换旧包、完整重启，在可丢弃世界/备份上复测。


## 2026-11-01 main 0.75.0：阿比斯按概率随机召唤

基于`a4909d3`，初始main工作区干净。取消军势选种按钮，改为显示概率与“随机召唤”；主机/本地权威按猎犬50%、战马25%、骨龙15%、地狱三头犬10%单次抽取，忽略Summon请求的Target/Flags选种信息。骨龙/三头犬保持各一只；抽中已拥有唯一契约不补抽、不替换，消耗原有30秒冷却。容量/基本落点拒绝发生在抽取前。旧契约、骑乘/飞行、次位面管理、其它神器与默认属性/主题保持，详见[规则](ABYSS-SUMMON-PROBABILITIES.md)。

实际命令（SDK9.0.300与net472引用；Major仅用于已有测试运行时）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
$env:PYTHONUTF8='1'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:/Games/SCNET-x25.01.17 --output (Join-Path (Get-Location) 'SCIE-Port/artifacts/build') --nologo
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-DeathAuthority.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
```

根依赖/ABI检查、专项、完整Release与包校验均退出码0。固定三程序集SHA匹配既有Windows x25.01.17；保持net472/API1.42/SC2.4.10.6，没有新增Hook/包ID/字段/物品/模板或存档迁移。编译日志`artifacts/abyss-summon-compile.log`，完整日志`artifacts/abyss-summon-release.log`（均为忽略的本机构建记录）。

| 检查 | 实际结果与限制 |
|---|---|
| 军势原生专项 | **377项通过**，包含既有死亡战斗/契约/保存/认证检查及本次随机召唤。穷举0–99四种权重精确为50/25/15/10，非法抽签值拒绝；不是可能偶然通过的统计抽样。 |
| 本地/Server隔离请求 | 实际目标组件验证死亡权柄/持有条件、主机忽略伪类型、每请求一次抽取；已有隐藏/待加载唯一契约不替换、不补抽并正确进入30秒CD；冷却中/重放/跨世界/旧连接不抽取；七只/世界24只及无安全地面预检不扣CD。 |
| Client隔离权限 | 客户端只能排队请求；直接调用召唤不抽签、不生成、不扣CD。既有主机状态/快照与真实压缩包往返检查继续通过。不是实际局域网/公网会话。 |
| UI与图标 | 源码守卫确认选种入口移除、只读概率绑定和无类型请求；复用原面板缩放与触屏按钮。四张死亡技能图标来源/目标Engine解码/alpha/包内SHA通过。没有进行本次面板GPU、Android触屏、多分辨率或不遮挡控件的实机验收。 |
| 完整旧回归 | Build-NetMod全部既有套件/保护通过：圣剑806规则/521原生、图谱426原生、陈列器650原生、库存775规则/170原生，以及其它神器/军势/载具/品牌/数据库/禁带二进制与阿比斯冻结源码守卫。 |
| 包内容 | 正式名和版本副本字节一致；与0.74.0包条目名完全一致，**167份Assets逐字节保持**，仅SCIEPort.dll与modinfo.json改变。DLL与Release输出字节一致，未加入专有程序集/PDB。 |
| Android7723/真实单机/主机/普通客户端/触屏/多分辨率/晚加入 | **待验证**。没有运行游戏世界、手机或真实多人会话；原生隔离组件不能替代真实召唤/模型显示、操作和同步验收。 |

包：`荒野探险家-0.75.0.netmod`，10,383,199字节，SHA-256 `F8AD5EBB4C6CFCD533CDCC256D7E3417C973F5ABD10FA49006AAA056E6B4223A`。精确程序集、DLL和包指纹见[机器记录](assets/abyss-summon/validation.json)。各端统一0.75.0，旧版选种语义混装不支持。本次只提交本地main，不推送。


## 2026-11-01 main 0.74.0：神器图谱与真名解放

基于e879928，初始工作区干净。新增书籍神器955/DATA0、254协议和世界权限子系统，统一限制八种既有神器。每玩家/世界分别永久解锁，无消耗、无需持续携带；旧世界无进度默认封印，物品可存取/陈列。图谱自体默认持有+20%步速、+10%近战攻速、紫蓝/古金专属主题；补齐全知/吞噬之眼相同默认属性，锁定时无神器加成。详见[规则与使用](ARTIFACT-CODEX.md)。

实际命令（用户SDK9.0.300、Python与net472引用；Major只运行既有net8套件，不改Mod目标）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-SuspensionGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/codex-gpu
```

根环境、构建内移植环境/固定三程序集SHA、全部旧回归、Release和最终包内容校验通过，退出码0。日志为artifacts/codex-release.log、artifacts/codex-gpu/stdout.txt；完整目标/包/预览指纹见[机器记录](assets/codex/validation.json)。Mod保持net472/API1.42/SC2.4.10.6，新增OnMinerDig签名及原生Dig调用门限已回到实际程序集核验，无游戏程序集/反编译源/手机资源入包。

| 验证 | 结果与边界 |
|---|---|
| 图谱原生专项 | **426项通过**：955/254对原生与全部Mod身份避冲突，真实数据库合并注册；新/旧世界默认封印、八项逐个解放、另一个玩家不继承、未持书/伪GUID/非法目录拒绝、客户端不能授予、请求Mask不能解放其它条目。原生输入组装后抑制攻击/挖掘/瞄准，实际Loader OnMinerHit/OnMinerDig拦截；原生ValuesDictionary保存XML→解析→恢复、非法记录拒绝、书本移速不累积/切换归还/死亡保留进度、实用之眼死亡归还增量；Server授予及状态包、Client晚到接收/错误身份/未知位/重放拒绝、真实压缩序列化≤40字节、独立书模预算与退出清理。隔离组件，不是游戏或真实网络。 |
| 目录/主题 | 构建自动扫描神器CSV，除图谱自体外全部须登记真名目录；库存规则**775**、目标原生库存**170**项通过，58行/25CSV。所有旧神器独立主题保持，图谱使用新Codex主题。 |
| 真实Engine GPU | **66项通过**：生产DrawItem入口渲染原始神器和新书籍模型，验证颜色/旋转/背面/遮挡/20:9/多件绘制；书本立体封皮、页层、金角/锁扣/书签合成预览已查看。没有运行图谱Dialog的实机画面/触屏，相关验收待验证。 |
| 旧战斗与存储 | 全部构建套件保留并通过；圣剑规则806/原生521、陈列器原生649、其它神器/军势/载具/品牌/数据库与禁带二进制守卫通过。旧战斗夹具显式初始化为已解放，新专项另测未解放路径，没有删除旧断言。 |
| 冻结源码保护 | 阿比斯保护脚本仅剥离固定字面量Codex权限谓词并统一文本编码/换行，再匹配原始冻结SHA；时间线/领域/传送算法的旧基线保持，超出权限改动仍拒绝。 |
| 包资产差异 | 对0.73.0，**163个旧Assets逐字节相同**；仅全知/吞噬之眼两份CSV追加默认属性说明，新增ArtifactCodex.csv/ArtifactCodex.xdb。全部旧模型/图标/音频保持，书模由原创代码和1像素白纹理构造，无新增外部美术或技能图标。 |

最终主包和版本副本字节一致，**10,382,870字节**，SHA-256 **1748F3D4380215BC7BE6FC4E262E44438C762E692884AE251F132D3C9868B9E4**。包内DLL与最终Release/GPU测试DLL相同；新注册、资料、原生目标与预览哈希在机器记录中保留。所有端统一0.74.0，旧版混装不支持。

Android7723、完整单机/真实主机/普通客户端/晚加入、图谱实际触屏/滚动/不同分辨率、第一/第三人称持书、实际存档退出重进与性能均待验证；没有启动游戏或使用主存档。首测使用可丢弃新世界与备份。新代码不发放/删除神器、不批量写地形，955不能用于Builder Assistant蓝图；材料/族/DATA/施工限制保持并已更新清单。只提交本地main，不推送。

## 2026-11-01 main 0.73.0：合并远端更新并重新打包

本地9b0f6a2与远端main 903afcd合并；仅csproj/modinfo版本和说明冲突，统一0.73.0，保留双方功能。通过本机代理fetch并合并，无push。

实际命令：`powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17`；设置既有SDK/Python PATH、FrameworkPathOverride和DOTNET_ROLL_FORWARD=Major后，运行`powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -OutputDir <工作区绝对路径>/SCIE-Port/artifacts/latest-main`。根环境与构建内全部回归、Release、数据库/分类/资源和最终包校验通过，退出码0。日志artifacts/rebuild-main-073.log。

主包与0.73.0版本副本一致，10374720字节，SHA-256 `64C881B4A7389314598752FD5644E2901A20A907E054ACC21C731758A45AA28A`；包内DLL与本次Release DLL一致，包含圣剑与悬浮陈列器。固定Windows x25.01.17三程序集哈希与既有登记一致，net472/API1.42/SC2.4.10.6保持。本次未运行GPU或游戏/手机；Android7723、完整游戏和真实多人待验证，所有端须统一0.73.0。无Builder Assistant材料/族/DATA能力变化。

## 2026-11-02 main 0.72.0：随机召唤与60秒冷却

基线 `84f13d6` / 0.71.0。移除类型选择，按用户指定的5%三头犬/10%骨龙/15%骑士/20%战马/30%猎犬/20%失败抽取。Local/Server在有效请求中先记60秒冷却，再均匀抽签一次；失败、重复唯一生物、无安全落点均不重抽。满名额或无效请求在抽签前拒绝，不消耗冷却。机制与边界见[随机召唤说明](ABYSS-RANDOM-SUMMON.md)。

实际命令（仓库根，Windows PowerShell）：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-DeathAuthority.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 > artifacts/random-summon-0.72.0-build.log 2>&1
```

两套环境/ABI检查均exit 0；固定Windows x25.01.17三程序集SHA与0.71.0记录一致，net472 Release、完整离线回归及打包exit 0。本次没有运行游戏或连接设备/真实联机。

- 死亡权柄原生隔离夹具 **415项通过**（前版270项保留，新增145项）。穷举100个抽签值与各段端点，精确得到5/10/15/20/30/20；越界随机值拒绝。20%失败无实体/名额变化、反馈精简，立即记60秒；59.99秒重试不抽签、60秒可再次抽签。满个人/世界名额、未切死亡权柄/持物失效不消耗冷却；三头犬/骨龙次位面及待加载冲突不重抽、保持冷却；未加载安全落点不创建实体并保持冷却。
- 主机夹具中，认证普通客户端传入Target 0/1/2/3/4/65535均无法指定结果，发布与本人绑定的D=60状态；重放、跨世界及旧连接Token不能触发新抽签。客户端接受60秒并扣除1.5秒包年龄；旧状态不能清除冷却，61/负数/NaN/无穷拒绝，客户端命令不执行本地随机/创建。
- 新原生夹具仍用Windows CodeDOM和实际游戏组件隔离执行，已从无游戏依赖的纯规则工程排除。未把模拟原生对象当成真实Local/Server/Client游戏会话。
- 完整回归通过：Gungnir389、Poseidon3397、Inventory739、Stormhammer751；Space V2原生26033、WorldCut原生890及共享星门原生603；22 XDB、22 CSV/55行、GUID/类名和品牌/资源检查通过。骑士原生模型仍为7骨/7网格/4924三角，资源字节保持。
- UI源码几何复核：删除类型按钮后16个按钮均在540×586面板内，按钮矩形互不重叠；1920×1080、1280×720、812×375、640×480、375×812按现有Measure公式缩放后均在24单位留边内。结果保存在忽略目录 `artifacts/random-summon-0.72.0-verification.json`；这不证明实际字体渲染、触屏可达性或原生控件遮挡已通过。
- 生成通用与版本包逐字节一致，**9,596,630字节 / 159 entries**。对比0.71.0仅`SCIEPort.dll`和`modinfo.json`改变，其余157项内容哈希一致，无新美术/模板或专有二进制。

产物：`SCIE-Port/artifacts/荒野探险家.netmod`、`荒野探险家-0.72.0.netmod`。

```text
netmod SHA-256 80A8322133BF6FBB254DDA790954111972E7786AF6A633B8173BAAB18E7FC1A5
DLL    SHA-256 6CC038966A418B97C8B5547521EF76AE470E323C55551C1E2AF1EF497DCCA97C
```

固定Windows环境/离线检查 **已确认**。Android7723真实触屏、不同分辨率/控件遮挡、真实单人/房主/普通客户端召唤同步及长时间运行 **待验证**。旧版30秒状态校验不能接收完整新冷却，混装 **不支持**，各方需统一0.72.0。契约仍读v1/v2、写v2，无模型/模板/Hook/ID/地形或Builder Assistant蓝图能力变化。按用户规范只提交本地main，不推送。

## 2026-11-02 main 0.71.0：夜魇骑士常规骑兵

基线 `da6f715` / 0.70.1，用户确认70生命、15伤害/1.2秒、8/10普通/冲锋速度、快速接敌后持续贴身砍杀、一个名额/共享生命/可重复召唤。新增原创马/铠甲骑士/剑七骨组合与模板，不拆分NPC骑手/坐骑实体；沿用模式、归队、次位面、治疗、七只/世界24只和30秒新召唤冷却。面板新增「夜魇骑士」名字，无机制提示。详见 [实现、模型与待验收](ABYSS-NIGHTMARE-KNIGHT.md)。

实际命令（仓库根，Windows PowerShell，引用目录 `E:/SCNET/SCNETx25.01.17`）：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1
python SCIE-Port/scripts/New-NightmareKnightAssets.py
python SCIE-Port/scripts/New-NightmareKnightTemplate.py
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-NightmareKnightResources.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -ModAssembly SCIE-Port/artifacts/build/SCIEPort.dll
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1
```

固定三个游戏程序集SHA与 [军势模式记录](ABYSS-ARMY-MODES.md#验证状态) 一致；根/独立移植环境与ABI均exit 0。最终net472 Release、完整规则/原生夹具回归、数据库及包校验均exit 0，0警告0错误。新增原生夹具按既有模式由Windows CodeDOM单独编译，已从无游戏依赖的纯规则工程排除。

- 原创模型/UV：目标Engine实际导入 **7骨/7网格/4924三角**，32字节顶点、正确父子关系/模板类及资源绑定，256×256不透明PNG。静态原生及软件动画采样范围落在1.8×3.65×3.8 Body内；无Mount/Rider/Steed玩家组件、生成蛋-1，模板GUID `740568e9-bb43-529c-9495-bc4da4e2ca98`。只读核查继承组件没有原生ComponentFourLeggedModel专属字段依赖；参考安装端马声音路径，不分发游戏资源。原生元数据报告及软件预览在`design/nightmare-knight/`，不是实际游戏/GPU渲染。
- 死亡权柄原生隔离夹具 **270项通过**，保留旧219项并覆盖骑士70/8配置、可重复且单名额、冲锋10且反复更新不漂移/外部增量保持；转弯/缺地/墙/水/空中/距离/玩家靠近取消加速，近战停止且不主动后退；挥剑前摇、下劈时命中、1.2秒间隔、一次原生15基础伤害、自由模式取消/目标逃离/帧预算耗尽/友军及玩家/死亡保护；退出归还速度、模板识别/生命/剩余攻击间隔保存和重绑定、1.2秒浮点上限的立即保存/读取边界、次位面、非法存档原样保护、主机C=2/3复制、非法同步拒绝、动作年龄与去重及客户端拒绝造伤害。
- 既有完整回归通过：Gungnir389、Poseidon3397、Inventory739、Stormhammer751；Space V2原生26033、WorldCut原生890及共享星门原生603。22 XDB、22 CSV/55行、GUID/类名及打包资源守卫通过。神器、原召唤、星门和蓝图能力保持。
- 最终 **9,596,602字节 / 159条目**；固定名及版本名两包一致，SHA-256 `CE5C084EA3D3336681F6F5EF77FF0FCE50B237AC9B4947A705D2F8F4B2BEDEAD`。内嵌DLL与Release输出一致，DLL SHA-256 `3241016A8FD6A03D610958482EB59FF4FF2916A64DF288703528F78B7B32E788`，程序集版本0.71.0.0。
- 与0.70.1包逐条比较：只新增骑士DAE/PNG/XDB三项，只改变DLL/modinfo/署名三项，其余153项旧条目相同，没有删除旧资源；根`.gitattributes`为新DAE/XDB设置`-text`，保证Windows检出后资源字节及哈希不变。构建前后强制执行`Test-NightmareKnightResources.ps1`核验原文件/包内字节，比较报告已保存在`design/nightmare-knight/package-comparison.json`。

日志位于忽略的`artifacts/knight-environment-root.log`、`knight-environment-port.log`、`knight-native-regression.log`及`nightmare-knight-0.71.0-build.log`。最终270项结果以完整构建日志为准。252不改变字节布局，扩展Kind3非骨龙C=2/3和Kind10演出，v2增加可选KnightCooldown；247/249/250/251、旧模板身份、星门与v1/v2读取保持，无新Hook/方块/物品/生成蛋ID或地形写入，根蓝图能力清单已更新。

Android7723模型/UV/骑姿/剑击、复杂地形与手机性能、不同分辨率触屏、实际单人/房主/普通客户端、实体创建/保存重进及真实多人同步 **待验证**。未运行游戏、真实GPU场景或联机会话，不将静态导入、软件动画和隔离AttackBody夹具当作兼容已确认。各方统一0.71.0，混装旧版 **不支持**，含新实体降级须使用对应备份。按规范只提交本地main，不推送。

## 2026-11-02 main 0.70.1：军势面板精简与探索规范

基线 `b3afc0e` / 0.70.0。根及 SCIE-Port 的 AGENTS.md 写入用户原话「不要那么多的提示性文字，让玩家自己探索」。军势面板移除常驻模式讲解、类型数值、唯一/飞行说明和“点按切换”；仅保留简短名称、当前状态、必要操作回执及解除确认。召唤按钮固定为“召唤”，冷却时禁用。原源码未含“随机召唤/随即召唤”字样，此次统一常态和冷却态名称；精简召唤成功、模式切换、收回/召出回执及模组描述。按钮几何、生命列、战斗和契约规则保持。

实际执行：`powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1`、`powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1`、`powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`。工作目录仓库根，目标默认 `E:/SCNET/SCNETx25.01.17`，三个程序集哈希同 [0.70说明](ABYSS-ARMY-MODES.md)。环境/ABI及完整构建均exit 0，net472 Release 0警告0错误；原有全套构建检查通过，含军势原生219、Gungnir389、Poseidon3397、Inventory739、Stormhammer751、21 XDB/22 CSV与包内容守卫。本次为可逆文案改动，没有新增重复实现的字符串测试。

最终 `荒野探险家.netmod` 和 `荒野探险家-0.70.1.netmod` 字节一致，9,426,145字节/156条目，SHA-256 `F2534FE5A766D4E0B7DE8923BB1BE515848B327A83ABADE4E7A39DCE2B847E48`。内嵌DLL与Release输出一致；与0.70.0包逐条比较仅DLL及modinfo变化，其余154条目相同。日志：忽略的 `artifacts/army-panel-0.70.1-environment-root.log`、`artifacts/army-panel-0.70.1-environment-port.log`、`artifacts/army-panel-0.70.1-build.log`、`artifacts/army-panel-0.70.1-package-report.json`。

协议、Hook、包ID/布局、v1/v2契约、模板及星门保持0.70.0；无地形写入或蓝图能力变化，已更新根能力清单。Android7723不同分辨率触屏、冷却禁用与反馈、真实单人/房主/普通客户端 **待验证**，本次未运行游戏或真实联机。仅提交本地main，不推送。

## 2026-11-02 main 0.70.0：军势行动模式与高处让路修复

基线 `903afcd` / 0.69.0，本次仅本地 main 提交。取消未骑乘召唤物靠近玩家时的向外让路目标，改为停步及水平刹车；每只契约增加护卫/自由行动/攻击模式，设置覆盖现世/次位面/待加载，旧 v1/v2 默认护卫。自由漫游检查完整身体支撑和沿途空气，不跟随/自动归队/自动攻击；攻击模式纳入中立生物并保留玩家、友军、玩家承载体与领地排除。界面在军势列表下新增模式按钮，坐标/字号与面板一起缩放。详细规则见 [使用说明](ABYSS-ARMY-MODES.md)。

实际执行（Windows PowerShell，工作目录仓库根，目标目录 `E:/SCNET/SCNETx25.01.17`）：

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-DeathAuthority.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll
```

- 根环境与独立移植环境/ABI检查均 exit 0，固定三个程序集 SHA 与 [本次说明](ABYSS-ARMY-MODES.md) 一致。
- 完整 Release / net472 构建 exit 0，0警告0错误，所有构建脚本强制规则、实际目标程序集夹具和资源/包校验通过。
- 死亡权柄原生隔离夹具最终 **219项通过**（完整打包时217项，补充中立生物实际AttackBody调用及Target=0拒绝后，单独重跑得到219项；生产代码和包保持相同）。本次覆盖悬崖边靠近只停步、无外移目标/推力；自由模式清除旧目标/待咬合/骑乘追击、忽略威胁及不自动回主人身边；真实短程安全漫游、路径中间缺口、宽身体侧边缺地、墙、区块未加载、长路径/高度变化和检查预算；攻击中立生物但保护玩家/友军/玩家承载体；旧 v1/v2 缺省、实体重绑定、次位面设置和未知模式原样保护；普通客户端经主机设置、所有者/世界/重放检查、Kind3 D同步以及NaN/无穷/小数/越界/过时同步拒绝。
- 既有回归包括 Gungnir 389、Poseidon 3397、Inventory 739、Stormhammer 751；Space V2原生26033、WorldCut原生890、共享星门原生603、军势219均通过。包检查覆盖21 XDB、22 CSV、55物品行，技能图片/原模型及来源哈希保持。
- 最终包 **9,427,141字节 / 156条目**，`荒野探险家.netmod` 与 `荒野探险家-0.70.0.netmod` 字节一致；两者SHA-256 `6436DFEF0D4AFA6D140C281115D7226BCD25B1BFA5774628E90D37AB643D6EE9`。内嵌DLL与Release输出一致，DLL SHA-256 `2FA1A0E383EBCC751E1E2CAFE1EE8E8AC8C242868BD14585D0A44910D6702111`，版本0.70.0。与0.69.0包逐条比较，只改变 `SCIEPort.dll` 和 `modinfo.json`，其余154条目相同。

日志（忽略的生成物）：`artifacts/summon-modes-environment-root.log`、`artifacts/summon-modes-environment-port.log`、`artifacts/summon-modes-0.70.0-build.log`、`artifacts/summon-modes-package-report.json`、`artifacts/summon-modes-native.log`。离线检查使用真实目标组件/地形及攻击拦截记录，不启动游戏或真实网络。

252字段布局不变，新增Kind3 D=0/1/2和Action16/17/18语义；契约v2可选Mode字段，v1/v2读取保持，未改Hook/包ID/其他网络包/星门/模板身份。Android7723山地物理、实际单人/主机/普通客户端、不同分辨率触屏/骑乘/保存重进 **待验证**；混装旧版 **不支持**，同房统一0.70.0。无地形写入或蓝图能力变化，已更新根 `docs/blueprint-block-reference.md`。

## 2026-11-01 main 0.69.0：合入神器第三技能分支

用户要求把 `codex/triple-skill-artifacts` 合入 main 并解决冲突。分支基于 0.56.x，main 已到 0.68.0，落后 23 / 领先 5。

冲突 4 个文件：

- `SCIEPort.csproj`、`modinfo.json`：两边各自递增版本号，合并后统一 **0.69.0**，Description 合并两条线。
- `GungnirHud.cs`：main 已改用共享排布器 `Artifacts.ArtifactSkillHud.Arrange`，分支保留旧的自绘布局。取 main 的排布器，并把三颗按钮一起传入。
- `StormhammerSkillHud.cs`：main 改为原生锚定 + `ArrangeWithStatus` + `Status` 容器 + `ArtifactSkillHitTarget`，分支用固定角落布局。取 main 的结构，新增 `Dominion` 按钮（72 单位）并把第三个按钮交给同一个排布器；不再手写 `SetPosition`。

另有一处**与合并无关的既有问题**：`tests/SCIEPort.Abyss.Tests/space-v2-protected.json` 里 `VoidPortalPackage.cs` 的哈希是 LF 版本的字节哈希，而 Windows 上 `core.autocrlf=true` 检出的工作文件是 CRLF，`Test-AbyssSpaceV2.ps1` 因此失败。本次把该文件的本地工作副本规范为 LF 后通过（内容与 `origin/main` 完全一致，git 看不到内容变更），**未修改守护清单**。根因是这类"按字节哈希守护"的文件没有在 `.gitattributes` 里标 `-text`，建议后续单独修。

验证（离线）：合并后 Release 构建 exit 0，Gungnir 389 / Stormhammer 751 / Poseidon 3397 / Inventory 739 项规则与布局检查全部通过，21 XDB、22 CSV 与包内容校验通过。包 `荒野探险家-0.69.0.netmod`：9,425,745 字节，SHA-256 `9364258FD487F8463564C1688D87118A45CA8137A382E98DA732E12A19AB199D`。

Android 7723 与真实联机未运行；阿比斯与两把神器的大招/领域同时生效时的结算顺序需要实机确认。

## 2026-11-01 main 0.72.0：悬浮陈列器

基于本地main `73a87f3`，开始时工作区干净。新增954/DATA0、独立SCIEPortSuspendedItem实体/子系统、SlotsCount1的ComponentChest子类。放入真实物品后隐藏空槽标记，复用原物品模型/材质和图标居中，悬浮旋转；无底座、碰撞、阴影或光衰减。原生触屏面板/库存转移/实体持久化和SCNET包负责存取同步。全局16个最近可见装置/48格范围，原神器资产、数值和自定义协议保持。使用和边界见[悬浮陈列器](SUSPENDED-ITEMS.md)。

实际执行（用户SDK9.0.300、Python和net472引用；Major仅运行既有net8套件，Mod目标不变）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-SuspensionGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/suspension-gpu
```

根环境、构建内移植环境/ABI、Release和完整包校验均通过，退出码0。精确目标仍为Windows Net_x25.01.17/net472/API1.42/SC2.4.10.6；三程序集SHA与既有登记一致。记录在`artifacts/suspension-release.log`、`artifacts/suspension-gpu/stdout.txt`，指纹及预览SHA见[机器可读记录](assets/suspension/validation.json)。

| 验证 | 结果与边界 |
|---|---|
| 新功能原生组件 | **649项通过**：954对原生/全部Mod方块身份避冲突；实际完整原生数据库合并后创建自定义实体、原生单格库存注册/坐标/owner；真实InventorySlotWidget转移、整组只入1/余39、已满拒绝、负移除拒绝、DATA/损耗原样取回；原生EntityDataList保存XML→解析→加载、原生库存包实际压缩往返/客户端Handle；Client不结算/不掉落，Server重复拆除只返还1件/注销实体和库存/后续存档无残留，重复玩家放置不重复创建；非碰撞选择框、72三角标记、浮动无漂移与计时循环连续。全部为隔离组件，无游戏世界。 |
| 原生触屏UI绑定 | 原生Content.scpak只读解码确认ChestWidget首标题与ChestGrid/InventoryGrid命名；复用原生面板/背包/拖放，只改本装置单格/标题。不同分辨率、多指、左右手及不遮挡原控件尚未操作手机，待验证。 |
| 生产物品绘制/目标Engine GPU | **61项通过**：使用生产DrawItem与原生导入的真实神器模型/材质/CSV居中，7种神器和空标记、原生立方材料/平面物品绘制、颜色可见/旋转/背面/20:9、前景墙遮挡、16次混合绘制及UI上下文隔离。原生立方/平面项目使用原创测试色板；截图为合成场景，不是游戏/Android。 |
| 既有回归 | 全部构建套件保留并通过；库存规则758、原生库存168（57实际物品行/24CSV）、圣剑规则806/原生519、其它神器/军势/载具/数据库/品牌/禁带二进制守卫通过。圣剑原生计数比0.71多1仅因全Mod方块ID审计新增954。 |
| 包资源比较 | **0.71.0的163个Assets条目全部逐字节相同**，仅新增Blocks/SuspendedItem.csv和Database/SuspendedItem.xdb。没有新外部美术/技能图标，没有复制游戏UI/数据库/纹理/DLL。 |

构建前核验新增Chest父GUID7312ec8c-10c7-4133-85b4-4a35bd44c956和BlockEntity父GUID09a85cba-d94e-41b8-9497-f20ed942c17e，并加入数据库白名单；真实原生合并后的类/槽数/坐标与创建结果已核验。只复用GuiUpdate、IDrawable和原生容器/实体ABI，无新Hook/自定义包ID或240–253布局变更。所有端须统一0.72.0，旧版混装不支持；降级前取回内容、拆除装置并备份。

最终`artifacts/荒野探险家.netmod`与`artifacts/荒野探险家-0.72.0.netmod`字节一致，**9,867,246字节**，SHA-256 **9A2DEC60F7B9357ADE884AC8C4123755859B3928486F25411758ADC41A28AD5D**。包内DLL与通过GPU检查的最终Release DLL相同，内部版本0.72.0.0/net472；新增CSV/XDB与工作区原件逐字节一致。

Android7723、完整单机、真实主机/普通客户端/晚加入、实际安装/交互/触屏/选择范围、所有外部Mod物品、存读档与大量陈列手机性能全部**待验证**。未打开游戏或玩家存档；首测使用可丢弃新世界和备份。新代码无地形写入/伤害调用；954带库存实体，不能由Builder Assistant蓝图生成。蓝图材料/族/DATA/施工限制保持并已更新清单。本轮只本地提交main，不推送。

## 2026-11-01 main 0.71.0：圣剑下劈、余光与附魔偏左修复

本地main基线`62e4bc0`（0.70.0），工作区起始干净。附魔金光改绑实际剑刃局部矩阵；第一人称独立举剑/下劈曲线适配固定目标的CSV旋转和双重ItemOffset，巨型光剑连续下斩。二技能1.75秒落下90点、2.45秒收势、余光6秒每秒45点，最后2秒平滑淡出/CD35；一技能CD15。阿瓦隆接受时瞬回20%最大生命，之后每秒1点至75秒CD结束，保留3秒个人庇护；回血点数沿用原生Health0.1/点的现有显示口径。换武器保留周期回血，死亡/断开/世界退出清除。具体规则与取消范围见[圣剑V3](EXCALIBUR-V3.md)。

实际执行（Windows PowerShell；用户SDK9.0.300、Python、net472引用；Major仅运行现有net8离线套件，不改变Mod目标）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-ExcaliburGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/excalibur-v3-gpu
```

根环境、构建自动运行的移植环境/ABI、所有既有回归、Release及包内容校验通过，退出码均0。构建记录在`artifacts/excalibur-v3-release.log`，图形记录在`artifacts/excalibur-v3-gpu/stdout.txt`。仍为固定x25.01.17三程序集，SHA与本工程既有登记一致，完整指纹保存在[机器可读记录](assets/excalibur-v3/validation.json)。无新Hook、加载器类型或TargetFramework变化，没有复制/提交游戏程序集或反编译来源。

| 验证 | 结果与边界 |
|---|---|
| 圣剑规则/布局 | **806项通过**：15/35/75冷却、90/45伤害、6秒余光/2秒单调平滑淡出、连续下劈、20%瞬回/固定每秒回血、旧附魔范围/序号/去重与十组逻辑分辨率/左右手安全布局。 |
| 目标原生组件/网络 | **518项通过**：253新尾部字段的原生压缩读写/非法值/队列/身份，原生AttackBody落下90及边缘同值；每秒只一次、重复身体/多帧去重、离开/进入路径、长帧跳过与最终脉冲清理、Client禁伤害。新增瞬回/固定回血/满血不储存/重复更新/换装/75秒到期/死亡不复活；Client回血禁写、余光晚到快照/独立时钟、同一动画/余光不重复占全局名额、重复包不续租、近战确认保留余光及空快照清理。既有墙体、3格Miner.Hit、15圣光、庇护与默认持有属性检查保留。 |
| 目标Engine/OpenGL合成 | **1307项通过**：直接导入真实Excalibur模型/贴图与CSV，用生产Pose输出合成第一人称举过头顶→下劈；三种朝向/两种缩放下，附魔流光全部顶点逆变换后均在剑刃局部范围内。三档世界演出/下斩/6秒余光与淡出、遮挡/侧后方/20:9及预算检查保留。不是游戏/Android画面，也不是实机双臂验收。 |
| 原有套件与资源 | 原有套件均通过：库存规则758、原生库存166项；雷锤/波塞冬/阿比斯/军势/载具/品牌/数据库与禁带二进制守卫保留。原模型1骨/88网格/1040三角、全部既有生图来源/PNG/PCM与包内哈希通过。 |
| 对0.70.0包比较 | **162个既有Assets逐字节相同**，唯一变化为Excalibur.csv技能说明，无新增资产。原一技能图标SHA仍为574F10D61CE946982EF14C1D53500E81ACB8935A327A6EDBCD84D27C41CDC56C。其它神器资源保持。 |

伤害通过实际原生入口调用，Hook记录后截停；生命恢复使用隔离真实组件。它们证明规则/调用/权限，不替代真实游戏战斗和网络传输。253原字段后新增Regen、BeamId/Age/Origin/Direction，保守压缩载荷上限128字节；同房须全为0.71.0，旧版混装不支持。240–252、953/DATA0、XDB GUID和旧存档身份保持。

最终`artifacts/荒野探险家.netmod`与`artifacts/荒野探险家-0.71.0.netmod`字节一致，**9,862,780字节**，SHA-256 **92503E534D2E70F5162006FA1C07739F656859EAE72D25492CE8420F8FDFA0DA**。包内DLL与通过测试的Release DLL相同，内部版本0.71.0.0/net472；内部SCIEPort品牌身份及第三方许可记录守卫通过。

Android7723、完整单机、真实主机/普通客户端、实际持剑/双臂/金光位置、触屏多指与不同分辨率、持续伤害/生命同步、取消/死亡/重进及手机性能均**待验证**。没有启动游戏世界或操作手机；首次安装用备份和可丢弃新世界。无地形写入、材料/族/DATA/蓝图能力变化，相关清单已同步。只提交本地main，不推送或上传产物。

## 2026-11-01 main 0.70.0：圣剑附魔、快速解放与阿瓦隆

基线为本地main `881fbaa`（0.69.0），工作区开始时干净，按用户要求原地开发并仅提交本地main。一技能图标保留，库存改暖金/象牙金；湖光附魔8秒/CD25、近战2→3格、成功近战后独立15点圣光；二技能接原三技能，动作时间线4→2.2秒、1.54秒释放、原35格/宽8格/55与25伤害、CD35；大招为0.6秒展开后3秒个人庇护、12%最大生命恢复、4.2秒演出/CD90，施法禁攻。完整阿瓦隆比圣剑珍贵十倍，此技能为短暂投影，不添加独立阿瓦隆物品。设计/限制见[圣剑V2](EXCALIBUR-V2.md)。

仍针对`D:/Games/SCNET-x25.01.17`固定哈希三程序集，net472/API1.42/SC2.4.10.6；原生身体近战最终2格门限、SubsystemBodies.Raycast、ComponentMiner.Hit/m_lastHitTime、Injure、ComponentHealthPackage与FirstPerson/HumanModel的DrawBlockEnvironmentData均回到实际程序集核验。`Injure`的Hook先于ignoreInvulnerability，原生Heal上限1不适合四圣兽，因此恢复采用既有四圣兽已验证的Health属性/生命包方式，按1/1.5/2上限和独立累计预算处理。没有复制/提交反编译的游戏代码或二进制；本机取证输出仅在忽略的artifacts内。

实际执行（与0.69.0相同的用户安装SDK9.0.300、Python与net472引用路径；Major只用于运行已有net8离线测试，Mod目标框架不变）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Excalibur.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -Package SCIE-Port/artifacts/荒野探险家-0.70.0.netmod
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-ExcaliburGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/excalibur-v2-gpu
```

根环境检查、构建脚本自动执行的移植环境/ABI、全部既有回归、Release和包守卫均通过，0警告/0错误。记录日志为`artifacts/excalibur-v2-release.log`。原模型实际1骨/88网格/1040三角、原三枚图标、两段音效仍通过目标Engine解码/来源哈希校验；新增Avalon图标有内置image_gen原图、完整提示词、仅缩放/圆形alpha的运行资源和SHA。模型文件未改，新增暂态金色发光BlockMesh只绑定当前持有者的原生绘制上下文，库存不会借用他人的附魔状态。

| 验证 | 结果与边界 |
|---|---|
| 圣剑规则/布局 | 605项通过：新冷却、附魔/基础15伤害/3格、二技能范围与压缩关键帧、3秒庇护边界/12%累计恢复、序号、去重和十组逻辑分辨率/左右手安全布局。 |
| 目标原生组件/网络 | 471项通过：既有真实序列化/ID/队列/Dispose/墙体/Client禁伤害；新增3格射线→实际Miner.Hit→AttackBody记录、主机去重/攻速和确认包；实际伤害下降后15/resilience独立Injure记录、无伤不追加、非近战不递归、客户端不排伤害；庇护的实际Loader AttackBody/OnCreatureInjure拦截、无永久IsInvulnerable修改、3秒到期、12%预算/重复更新/上限、过期客户端租约、模型上下文绑定。 |
| 真实Engine/OpenGL合成 | 117项通过：旧解放按0.55比例压缩，三档阶段/预算、侧后方/20:9/深度遮挡/结束；新阿瓦隆展开/庇护/淡出、附魔金光、遮挡与结束清理。只渲染实际特效代码的合成棋盘场景，无游戏世界、角色动画实拍或手机设备。 |
| 原有套件 | 全部保留并通过；库存主题758项、目标库存API166项、真实56类/23CSV与24XDB注册检查；雷锤/波塞冬/阿比斯/军势/载具/品牌/包内容和禁带二进制守卫通过。 |
| 包资源差异 | 对0.69.0包：161个已有Assets条目字节相同，唯一已有资源变化是Excalibur.csv描述；只新增ExcaliburAvalon.png。原一技能图标SHA为574F10D61CE946982EF14C1D53500E81ACB8935A327A6EDBCD84D27C41CDC56C，保持不变；原模型/贴图及其它神器资产保持。 |

伤害夹具用Hook记录后截停，原生Hit使用配置好的隔离组件以避开音频/世界副作用；这是调用、权限和计量证据，不表示真实战斗扣血或联网同步已测试。253字段布局与≤64字节上限保持，Kind2/3和Blessing/Age语义扩展，240–252/旧存档/953身份与XDB GUID不变。同房必须统一0.70.0，旧版混装不支持。

最终包`artifacts/荒野探险家.netmod`与版本副本`artifacts/荒野探险家-0.70.0.netmod`字节一致，**9,861,099字节**，SHA-256 **8FB2C96C7085B0D12ED34E0FA9B0B09EA2BF9EC853D0595CF5EFE0948F5185F1**。DLL内部版本0.70.0/net472，模型/图标/PCM/CSV/XDB与包内哈希、内部品牌身份和禁止专有DLL/PDB守卫通过。[机器可读验证记录](assets/excalibur-v2/validation.json)保留目标指纹和资源差异。

Android7723/完整游戏/真实主机与普通客户端、库存金色观感、持剑/双臂/附魔视觉、长按/多指/不同分辨率、3格命中及15附伤、阿瓦隆恢复/免伤与取消、长时手机性能全部**待验证**。首次使用可丢弃新世界和备份，没有使用玩家主存档。本轮无地形写入或Builder Assistant材料/DATA/族/蓝图能力变化，相关清单同步说明953仍不能用于建筑蓝图。

## 2026-11-01 main 0.69.0：圣剑·Excalibur

从远端main `ab5e0274473902ef0b11f6f5303fa4c743e41cab`切换至本地main直接开发；未合并port分支。先只读核对现有真雷神之锤：近战40+25、雷霆万钧110/CD8、万劫天诛220+4×18/CD55、12秒雷神与雷电×2。圣剑普通近战24，一技能18/CD10，加护额外攻速×1.15/8秒/CD35，大招55/25/CD65、35格/宽8格，保留用户技能数值；两项名义技能伤害/冷却均低于锤对应技能20%。阿瓦隆珍贵程度为圣剑十倍，圣剑不提供雷神增幅或防御能力。

固定目标为本机`D:/Games/SCNET-x25.01.17`，三程序集SHA-256与根兼容矩阵既有登记一致。独立953/DATA0、独立XDB子系统和253协议；未改240–252、旧存档布局、其它神器数值或Builder Assistant。新增1骨/88网格/1040三角原创剑体、银白刃/金护手/深蓝握柄/双面金铭文、两段原创合成音效、内置image_gen图标原图/完整提示词/运行资源/哈希。4秒解放包含双臂和剑体抬起、光芒汇聚、巨型光剑、下挥与三层金白洪流。

实际执行（Windows PowerShell，用户目录SDK9.0.300；本机仅有9.0运行时，Major仅用于现有net8离线套件，不改变Mod的net472目标）：

```powershell
$env:PATH="$env:LOCALAPPDATA\Microsoft\dotnet;$env:USERPROFILE\.cache\codex-runtimes\codex-primary-runtime\dependencies\python;$env:PATH"
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
$env:DOTNET_ROLL_FORWARD='Major'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Excalibur.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -Package SCIE-Port/artifacts/荒野探险家-0.69.0.netmod
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-ExcaliburGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/excalibur-gpu
```

根/移植环境和ABI检查通过；完整Release及全部构建守卫通过（最终无警告/错误）。构建脚本已永久接入圣剑规则、原生资产/协议/伤害与包哈希校验。修正Windows PowerShell5在含空格输出目录末尾反斜杠吞并后续MSBuild参数的问题；`.gitattributes`固定新模型字节和既有冻结VoidPortalPackage的LF字节，未更改该协议源码或降低冻结哈希检查。授权上游本机另一工作区干净快照`4864d956793b6e670413019f1f6b1cc5c8bb0970`经忽略的upstream目录联接只读使用，没有加入Git或修改上游。

| 检查 | 结果与证据边界 |
|---|---|
| 新圣剑规则/强度/触屏逻辑布局 | 591项通过：精确范围/核心边缘/非有限值、去重/64命中上限、序号、姿态和十组逻辑分辨率/左右手及无安全位置隐藏；不是手机操作。 |
| 新圣剑目标程序集隔离 | 443项通过：全部原生/本Mod ID、真实压缩序列化及<=64字节有效载荷、坏快照、32项队列/Dispose、Local/Server原生AttackBody与Client禁入、墙体/不改地形、重复/异常不重试、冷却/8秒加护/移速归还、双臂姿态清理及切换其它神器不覆盖其姿态。伤害由记录Hook截停，不代表实际扣血/同步。 |
| 新圣剑实际场景GPU合成 | 69项通过：真实目标Engine/OpenGL调用ExcaliburScene；三档质量/预算，举剑/光剑/洪流/尾段、侧后视角、20:9、前景深度遮挡、4秒清理。合成棋盘场景，无游戏世界/玩家动画实拍。 |
| 既有回归 | 完整脚本保留并通过所有原有套件，包括雷锤671、波塞冬3397、神器主题757、直升机8119、原生断界890、虚夜988/湮灭12、空间26034、星门604、死亡权柄179及数据库/XDB/品牌/类名/禁带二进制/包内容守卫。 |
| 旧资源比对 | 对本机已留存0.68.0包：151个已有Assets条目逐字节相同；骨龙DAE/XDB仅换行差异；0项内容变化。仅新增9个Excalibur资源条目，既有神器资产原样保留。 |

最终包`artifacts/荒野探险家.netmod`与`artifacts/荒野探险家-0.69.0.netmod`字节一致：**9,681,602字节**，SHA-256 **31BF7AD1F4B91930DF2123D718BA4142E1A4813B2D56CEEDE0CBBCE86425D036**。最终打包DLL为0.69.0/net472；模型、图标、音效、CSV/XDB、内部SCIEPort身份、包内资源哈希与禁止游戏DLL/PDB守卫通过。日志`artifacts/excalibur-release.log`；机器可读证据与两张明确标记的合成图位于[资源验证记录](assets/excalibur/validation.json)。

Windows完整游戏、Android7723、真实主机+普通客户端、手机多指/不同分辨率、第一/第三人称握持动作、4秒演出观感和性能全部**待验证**；本轮没有启动游戏世界或操作手机。同房统一0.69.0，旧版混装新953/253**不支持**。首次使用可丢弃新世界/备份，详见[圣剑使用与验收](EXCALIBUR.md)。代码、测试、资源和文档仅提交本地main，由用户自行推送。

## 2026-11-01 main 0.67.0：骨龙骑乘飞行候选

基线`942b614` / 0.66.0，初始工作区干净，回退点`backup/abyss-0.66.0-before-bone-dragon`，旧包保留。用户确认生命444、伤害37、间隔1秒、地速7、飞速16；新增第四种召唤，唯一性按每位主人现世/次位面/待加载共同校验，继续占七只/世界24名额，继承0.66治疗/单只管理与世界存档。

原创长吻双角龙颅、开放肋骨/脊尾、四足爪、双翼骨架和翼膜及鞍具，7骨/7网格/7674三角，512×256不透明原创UV；软件模型/振翅预览位于`design/bone-dragon/`，不是游戏画面。目标Engine.ModelData.Load和真实GameDatabase合并确认原生32字节顶点、7矩阵预算、正确Model/Locomotion类、贴图、MountOffset`0,2.1,0.16`、444/7/16和无生成蛋索引；`native-import.json`记录目标Game/Engine SHA。没有创建游戏实体或GPU设备。

原生ComponentLocomotion.Update支持FlySpeed/FlyOrder并在该帧关闭重力；原生SCNET由实际骑手客户端驱动骑乘身体，主机仍处理近战和契约。自定义override生成世界向量飞行输入、悬停/受控下降、区域与高度边界，原生Pilot用于自动追击；起飞/降落经主机Action15鉴权，升降是骑手本地移动输入，未增加客户端伤害。252布局保持，Kind3 Flags128/C和Action15扩展既有语义，v2可选DragonFlight默认false，247/249/250/251/星门保持。文本控件复用查看锚点和避让，原生Clickable子控件提供按住；修正旧骑乘HUD传空Label导致空引用，骑乘时隐藏不可用阿比斯技能按钮。

沿用用户亲自测试安排，未执行自动化行为套件、GPU、游戏、Android或多人会话。使用`Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <0.66.0包> -AssetUpdates @('Assets/Models/AbyssBoneDragon.dae','Assets/Textures/AbyssBoneDragon.png','Assets/Database/AbyssBoneDragon.xdb')`，编译与资源导入日志`artifacts/bone-dragon-0.67.0-package.log`。首次编译发现BevelledButton本身没有IsPressed，改读实际原生Clickable子控件；最终Release结果和包哈希见本节补充及`design/bone-dragon/package-comparison.json`。

最终Release **0警告0错误**。包8,919,294字节/156条目，SHA256 `4652C3F2992A51FA15D37899D4C4C76BD0AE09D7AEEFE415EF045FB79774575D`；DLL SHA `6F686D8EC0388E185319F85E176A2423321B8326208B6F364F4BFC8129E55C51`。新增3项骨龙资源，只变更DLL/modinfo/署名，其余150项旧条目逐字节保持；原生物资产和模板不变，源/包内容及通用名/版本副本一致，新XDB参数GUID与其他资产不冲突，纹理512×256且完全不透明。此为包/资源完整性，不是运行行为验证。

**待用户实测**：Android模型、上下马/骑姿/衣物、上升/下降/悬停/降落、区域边缘及高空、自动追击与手动优先、主机/普通客户端一次伤害/唯一性、隐藏与读档以及死亡/断线/退出清理。翼/尾端不独立参与躯干AABB碰撞，可能穿入墙边，未虚称复合碰撞。静态资源/编译不能代替Android/多人兼容验收，详见[骨龙说明](ABYSS-BONE-DRAGON.md)。

## 2026-11-01 main 0.66.0：三头犬骑乘、军势追击和恢复候选

基线`1af697e` / 0.65.3，初始工作区干净，回退点`backup/abyss-0.65.3-before-cerberus-riding`，旧0.65.3包保留。用户确认骑乘自动模式应自动追击并攻击，手动操作优先。新增Mount/自定义原生Steed子类、背部座位与侧向下马坐标、人物/衣物宽背腿部变换、约4格跳跃校准及坐骑/骑手落地耐受。骑乘文字开关和军势面板底部开关共用每契约模式，默认关闭并保存。详情及实机边界见[骑乘说明](ABYSS-RIDING-0.66.md)。

主机选择目标/结算伤害，骑手客户端按原生SCNET骑乘物理归属执行主机限时计划；0.25秒发送，过期停驻，本地移动/转向/跳跃立即优先，约0.85秒恢复自动。252保留字节布局，扩展Kind9、Action11/12及友军Flags64；请求保留来源/世界/角色/实际骑手/主人/序列校验，计划只从当前主机接收并校验修订/时限/坐标，无客户端伤害调用。旧247/249/250/251及星门保持。契约v1/v2继续读、v2可选RidingAuto缺省false；已有存档/次位面使用同模板GUID。

后续用户要求已纳入同一候选：现世契约限制净回血；次位面按世界游戏时间每2秒恢复1点，保存不足2秒的余数，现身不丢回血，关闭世界不计离线现实时间。死亡蔓延保留原一次结算标记，只将每只己方治疗从满血改为97点并封顶，现世/隐藏/待加载均覆盖，不复活死亡生物。面板新增选中单只召出/收回，保留批量按钮，底行两个244宽按钮均在540×590逻辑面板内；主机按主人和所选键过滤，键0拒绝，待加载/有乘客保持保护。252沿原Target增加Action13/14，不改布局；契约v2新增可选RegenCarry/PendingHeal，旧值0，旧HealOnReturn迁移为一次97点。

只读原生代码确认ComponentHealth.Update对NPC默认Heal(世界时间增量/900)，Heal非虚且不在客户端执行；实际SubsystemUpdate在所有IUpdateable.Update完成后调用已注册的ModLoader.SubsystemUpdate。复用该已有Hook只处理最多24只当前契约，不修改原生玩家/野生生物/恢复系数，不新增Hook或替换Health组件。每帧净增长被限制，97点治疗/隐藏现身显式更新允许生命，生命同步沿用原生健康包和已有军势Kind3。接口可编译不代表游戏内回血/同帧伤害/存档迁移已经验证，具体边界见骑乘说明。

已定位旧AI每次重选只保留主人24格内目标，以及骑乘分支直接跳过攻击。现在初次搜索24格、保留目标至64格/20秒（攻击/护主威胁刷新），每帧128候选和24次伤害预算、轮转处理。安全/友军/领地条件继续每次重检。空闲9格才跟随、约7.5格停止、后侧目标分位；近身逐帧刹车/让路并对未挂接友军临时软化碰撞质量，主机/客户端均归还自有修改。仍保留实体碰撞，狭窄空间推挤缓解效果待验证。关闭自动时清除待攻击及旧AttackOrder；下马/断线/退出清理路径、HUD与临时属性。

只读目标程序集确认：ComponentMount MountOffset/DismountOffset；ComponentRider默认男性偏移Y=-0.71及原生上/下马；SteedBehavior默认仅启用`_Saddled`命名，本子类Load显式启用；骑乘客户端承担移动物理，主机处理伤害。实际GameDatabase合并与Engine.ModelData.Load导入7骨/7网格，Mount类/座位`0,2.08,0.5`、下马`1.8,0.3,0`、自定义Steed类、生命444/跳速名义10/落地耐受12正确；接口映射确认Game.IUpdateable.Update实际指向ComponentCerberusSteed.Update。报告`design/death-army/riding-resources-0.66.0.json`。未创建游戏实体或GPU设备。

跳跃按实际重力-10、纵向AirDrag0.25和原生积分顺序计算，14次有界二分，目标4.05格，变化不明显时复用。CPU换算在假设10/20/30/60/120FPS下给出约4.0500–4.0506格；`design/death-army/jump-calculation-0.66.0.json`仅为CPU数学说明，不是执行原生物理，更不是Android平台跃上证据。地形、顶棚、水中、帧率变化仍需实机。

设置`FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2`，执行`Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <0.65.3包> -AssetUpdates @('Assets/Database/AbyssCerberus.xdb')`；最终日志`artifacts/army-0.66.0-package.log`：Release退出0，**0警告0错误**。按用户亲自测试安排，**未运行自动化行为套件、GPU、游戏、Android或多人会话**。

包8,588,898字节/153条目，SHA256 `9422B99E4A6B62D371E3CEF52D62E73434A2DB4D9E6EE17CA8858E7BFC3D0507`；DLL SHA `F17FC5155E1A0BF576BFD0AC920BBB509D87E107165008C6595F0B45F342F2E3`。仅XDB/DLL/modinfo变化，其余150条逐字节保持，无新增/删除；原模板/参数GUID全部保留，新坐骑参数使用确定性新GUID，模型/贴图不变，源资源与包内一致，通用名与版本副本字节相同。见`design/death-army/package-comparison-0.66.0.json`。

实际Android人物融合/衣物与骑乘UI、4格平台、让路不挤人、房主/普通客户端自动追击与手动优先、逃跑后追击、现世无净回血/次位面每2秒1点/三技能97点、单只操作与旧档迁移及保存/收纳/断线清理均 **待验证**；静态导入与Release不代表兼容已确认。同房统一0.66.0。0.65.3的平视重击故障仍等待用户提供新提示/日志，本轮未宣称解决该旧问题。

## 2026-11-01 main 0.65.3：生命调整与断界斩故障反馈

基线`05765e0` / 0.65.2，工作区干净，回退点`backup/abyss-0.65.2-before-life-adjustment`和旧包保留。战马局部生命基准44、刻尔柏洛斯模板与局部基准444；赋刃转化成功后使用接管后的韧性换算1点生命，补发原生健康包与友军生命行。原生Health=1表示满血，已替换这一赋值；换算移除一百万上限，避免高生命目标多于1点。已有召唤升级保留生命百分比，已有友军不追溯降到1点。攻击/移速、生命面板、死亡蔓延和旧契约保持。

用户补充虚空形态、未用其他技能、平视空旷处重击仍显示通用失败。旧代码将Unavailable、Invalid与执行异常合并，并在重击异常捕获中不记日志，**实际故障根因未确定，未复现或宣称修复平视故障**。本版细分失败提示，补全两处异常堆栈；本地失败释放清除残留蓄力并取消，服务端蓄力建立失败补发拒绝。独立修正水平视线投影过短时改用主机身体朝向，该已知近垂直视角问题不能解释用户的平视情况。247只追加Reason10–13，旧0–9常量值及字节布局保持，权限/令牌/主机蓄力/伤害归属不改。249/250/252和存档格式保持。

执行设置`FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2`，直接调用`Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <0.65.2包> -AssetUpdates @('Assets/Database/AbyssCerberus.xdb')`。最终`artifacts/army-0.65.3-package.log`：Release退出0，**0警告0错误**。只读编译常量核对44/444与未改的37伤害/1秒/移速7，及旧/新错误枚举值；报告`design/death-army/compiled-values-0.65.3.json`。实际目标数据库静态合并读取新Cerberus AttackResilience444、AttackPower37、WalkSpeed7，模板身份保持。以上为资源/编译检查，不是运行行为测试。

包8,581,093字节/153条目，SHA256 `69452FCE6BC7AE1E2B2AFEE9B56831BDFA2CD65D9238A4FE6AD334008255ABA2`；DLL SHA `99E7315140ADCCF24E065B5FEFFD2C223F9DBCEB382ED5143DA5C75BA717CC62`。仅XDB/DLL/modinfo变化，其余150条逐字节保持；无新增/删除，模型/贴图与0.65.2一致，XDB容器/模板/参数GUID不变，源资源与包内相同，通用名和版本副本字节一致。详见`design/death-army/package-comparison-0.65.3.json`。

沿用用户亲自测试安排，**未运行自动化行为套件、GPU、完整游戏、Android或多人会话**。转化1点、升级/次位面恢复、重击蓄力及主机/客户端反馈均 **待验证**。平视重击需要用户提供新提示或执行异常日志继续定位；未将新增诊断当作实际故障已解决。同房统一0.65.3，其他神器/材料/蓝图能力保持。

## 2026-11-01 main 0.65.2：军势数值和生命列，仅编译/资源检查

基线`4aef004` / 0.65.1，工作区干净；回退点`backup/abyss-0.65.1-before-army-balance`及旧包保留。按用户要求：刻尔柏洛斯37基础伤害/1秒间隔/WalkSpeed7；专属猎犬37生命基准/17基础伤害/WalkSpeed5；战马37生命基准/WalkSpeed10，伤害12保持。旧召唤绑定/现身同样应用，保留生命百分比；自有速度和韧性增量不逐帧叠加，不修改普通转化生物及野生模板。详情见[军势说明](ABYSS-ARMY-0.65.2.md)。

面板七行新增独立生命列，名字截断，低血量变色，面板/字体仍沿用原有自适应尺寸；普通客户端显示房主Kind3健康元数据，房主每0.5秒仅检查最多24个现存契约，值变化才发。次位面记录生命，旧隐藏快照只读恢复信息，待加载无记录显示待同步。252字节布局/原249/250保持；契约读v1/v2写v2，增加可选健康字段，旧0–4秒咬合剩余值读入后截到1秒，不让健康元数据损坏导致契约丢失。

执行设置`FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2`，直接运行`Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <0.65.1包> -AssetUpdates @('Assets/Database/AbyssCerberus.xdb')`。最终`artifacts/army-0.65.2-package.log`：Release退出0，**0警告0错误**。初次缺少TextAnchor的Engine.Graphics命名空间已修正。读取实际编译程序集常量确认新数值（`design/death-army/compiled-values-0.65.2.json`）；原生数据库静态合并确认新Cerberus模板37/7/300，原狼/马模板原值仍为25/4、30/6.7，强化由契约局部运行时实现。原生Steed等接口只读检查不代表骑乘行为通过。

包最终8,580,656字节/153条目，SHA256 `68AC99867F5BEA637DEA92969DB104220D5C6BFEC22CD9F0DDC818ADF229DF9A`；DLL SHA `96CA652B1D032EDCEE554608EBC1D6B3C3761134D2293E6C4E885F488475AD06`。仅XDB/DLL/modinfo三条变化，其余150条逐字节保持，无新增或删除；模型/贴图与0.65.1一致，模板GUID及继承身份保持，源文件与包内资源相同，通用名和版本副本字节一致。详见`design/death-army/package-comparison-0.65.2.json`。

沿用用户亲自测试的安排，**未运行自动化行为套件、GPU、真实游戏、Android或多人会话**。主机/普通客户端骑乘速度、受伤/回血时面板刷新、长名称触屏布局、旧存档及次位面恢复、37点基础伤害/1秒间隔均 **待验证**，未继承旧版本测试通过结论。各方统一0.65.2，其他神器/方块ID/星门/七只及唯一性机制保持。

## 2026-11-01 main 0.65.1：三头犬不可见及同批模型绘制修复

基线`8649582` / 0.65.0，开发前工作区干净；回退分支`backup/abyss-0.65.0-before-render-fix`和旧包保留。用户确认召唤有记录并显示成功但看不到三头犬，并补充多只猎犬只显示一头。只读审计固定目标：`Game.ModLoader.GetMaxInstancesCount()`返回7，本工程未覆盖；`SubsystemModelsRenderer.DrawInstancedModels`按实体设置`ModelShader.InstancesCount`，超过`Transforms.MaxWorldMatrices`会抛`Invalid instances count.`。旧DAE实际9骨，属于确定资源不兼容，且可打断同一批次后续模型绘制；猎犬症状是否完全由此造成仍待用户复测。

修复为Body/Head/Jaw/Leg1–4共7骨，三副下颚共用同一X转轴，保留原形状和6,628三角形。软件三视图和动作GIF生成后字节未变，但它们不是游戏画面证据。模型加载时增加七骨骼保护，资源不匹配在创建阶段失败。新增`Read-CerberusRenderCompatibility.ps1`并接入模型资源变更打包：从实际Mod继承方法读原生容量，用固定Engine导入检查非空网格、骨骼索引及POSITION/NORMAL/TEXCOORD的32字节布局；对照旧包9/7失败、新资源7/7通过。报告`design/cerberus/render-compatibility.json`含目标游戏/Engine哈希；原有数据库静态合并记录`native-import.json`同步为7骨/7网格，模板GUID、BoxSize及无Mount保持。

执行：设置`FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2`，直接调用`Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <0.65.0包> -AssetUpdates @('Assets/Models/AbyssCerberus.dae')`。最终日志`artifacts/cerberus-0.65.1-package.log`，Release退出0，**0警告0错误**。沿用用户亲自测试的要求，**未运行自动化行为套件、GPU、游戏、Android或联机会话**；原生资源/数据库解析及包完整性检查不替代它们。

最终包8,578,863字节/153条目，SHA256 `5F094F42E7091BB46663F750448C8869DF666402623A3B20AEEA3B2657F275CD`；仅DAE/DLL/modinfo三条变化，其余150条逐字节保持，无新增/删除。源资源与包内资源一致，通用名和版本副本字节一致，旧0.65.0包SHA仍为`A851C43B9311B9D79244F6F90E8586C604BD4663A7C5465ED45E8A376BA29282`。差异见`design/cerberus/package-comparison-0.65.1.json`。

无战斗规则、模板名/GUID、军势数量、召唤唯一性、249/250/252布局或契约v1/v2格式变更。已召唤和次位面实体仍引用同一路径，更新双方模组并重进世界后使用新模型。Android显示、同场多猎犬、保存重进、收回现身和真实联机 **待验证**，未声称实测通过。骑乘仍留第二阶段。

## 2026-10-31 main 0.65.0：刻尔柏洛斯第一阶段，编译/资源构建

基线 `d412283` / 0.64.1。初始工作区干净，fetch结果origin/main没有新提交，本地面板修复保留；回退分支 `backup/abyss-0.64.1-before-cerberus` 和旧0.64.1包保留。唯一性采用每位主人一头，现世/隐藏/待加载共同占用；原猎犬和战马、每人七只/世界24只保持。详见[三头犬实现](ABYSS-CERBERUS.md)。

用户此前要求亲自测试，本轮**未运行自动化行为测试、原生战斗夹具、GPU、完整游戏或联机会话**。只进行了原创资产生成、只读ABI/模型/数据库解析和Release编译/包完整性检查；0.63及其他旧测试数字不能继承到本版。

资源构建：`New-CerberusAssets.py` 生成原创DAE/UV，9骨/9网格/6,628三角形、长3.6宽1.8高2.5格；`New-CerberusTemplate.py` 生成独立模板，仅引用原生Rhino组件参数结构。固定目标Engine.ModelData.Load实际导入9骨/9网格和正确节点平移，记录 `design/cerberus/native-import.json`；原生ModsManager.CombineDataBase + XmlDatabaseSerializer静态解析确认新模型类/路径、1.8×2.5×3.6碰撞体、EggTypeIndex=-1、无Mount。发现原CreatureEggData是ParameterSet，已按真实类型生成，避免误当无Class组件。模型/贴图未读取、复制或放大原生狼/犀牛资源；声音仅引用已安装WolfBark/WolfGrowl路径。软件预览和动作GIF不是游戏证据。

编译/打包：设置FrameworkPathOverride为本机net472引用目录后，直接运行 `Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <0.64.1包> -AssetUpdates @('Assets/Models/AbyssCerberus.dae','Assets/Textures/AbyssCerberus.png','Assets/Database/AbyssCerberus.xdb')`。退出0，Release **0警告0错误**；日志 `artifacts/cerberus-0.65.0-package.log`。该脚本只允许显式列出的新/改资源，保留其余基线资源；不调用Test脚本。早期编译发现目标Matrix无Backward，改为-Forward后最终编译通过。

包内容只新增上述3个资源，修改DLL/modinfo/署名，其余147条旧条目逐字节保持。最终153条目；SHA256 `A851C43B9311B9D79244F6F90E8586C604BD4663A7C5465ED45E8A376BA29282`，正式名与版本副本一致。完整大小、DLL/资源SHA及差异见 `design/cerberus/package-comparison.json` / `manifest.json`。

35基础伤害/3格/4秒的主机一次结算、关闭原军势每秒攻击/×2倍率、关闭模型自带冲撞命中、唯一性/收纳后不能再召、保存冷却防重载绕过等均为**代码实现，运行待验证**。252保持布局并新增演出Kind8/Flags16；v1/v2契约读取保持，v2可选BiteCooldown，249/250及其他神器不改。新实体模板要求同房统一0.65.0；含新实体的世界降级须恢复世界备份。骑乘按需求留第二阶段，当前不支持。

## 2026-10-31 main 0.64.1：军势菜单溢出及无响应修复，仅编译打包

基线 `07af4ff` / 0.64.0，工作区干净。用户安卓截图确认旧面板背景与子控件边界失配、两个底部按钮溢出，并报告管理操作无反应。只读反编译Widget/CanvasWidget/Dialog/DialogsManager等实际目标类型，确认LayoutTransform缩放未对ActualSize做反向补偿，故改用MeasureOverride按父可用区域统一重排尺寸/坐标/字体，Identity变换并裁剪在面板内。

管理操作从禁止骑乘的战斗Actor拆出；仍验证本人、武器、状态及服务器来源，允许骑乘时提交，但不得移除/收纳/强制传送载人坐骑。添加同步等待/本地拒绝/队列满/冷却秒数/服务器结果反馈，防止无提示返回；管理节流使用实际时间。未取得真实运行日志，不把骑乘判断称为用户无响应的唯一触发条件。

按用户此前“我亲自测试”要求，**没有运行测试套件、GPU、游戏或多人测试**。仅运行 `Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <保留0.64.0包>`，退出0，Release 0警告0错误；日志 `artifacts/army-0.64.1-package.log`。候选SHA256 `961BFFD403EF71427AE70598CBF7A4653BC1A45BE5E3D19AD454DEB068633329`。0.64.0旧包、`backup/abyss-0.64.0-before-dialog-fix`保留。无新美术/协议布局/保存格式；真实触摸边界、手机UI比例和房主/普通客户端骑乘管理待用户验收。

## 2026-10-31 main 0.64.0：仅编译打包，用户亲自测试

基线 `f6dbd71` / 0.63.0，初始工作区干净。用户明确“**不用测试，我亲自测试**”，本轮没有运行自动化套件、Test-Environment、GPU、游戏或多人测试，也没有借用0.63.0的177/198项结果宣称本版通过。常规规则/回归脚本保留；已有契约上限、解除行为、保存版本及契约键断言按新需求调整，未运行。

仅Release编译和候选包组装：`Build-ManualTestCandidate.ps1 -GameDir D:/Games/SCNET-x25.01.17 -BaselinePackage <0.63.0包>`，FrameworkPathOverride指定本机net472引用，退出0、0警告0错误；日志 `artifacts/army-0.64-package.log`。脚本不调用Test或游戏，旧包资源原字节复用，只替换DLL/modinfo/署名；全量包脚本不改成默认跳过测试。无新增图像/模型文件；马和狼引用已安装游戏模板。早期候选脚本遇到Windows PowerShell编码及只在授权上游存在的资源，修正BOM与源资源规则后打包成功，未当作测试通过。

最终候选包SHA256：`ED82DE16F998463C459A6EA711F507C84051807B2B346D509F599010A3A46085`；正式名与0.64.0版本副本保持同字节，0.63.0未覆盖。

新增逻辑：每人七只、重复召唤猎犬和带鞍黑马（夜魇战马170%速度）、死亡蔓延回满己方存活军势、次位面快照收纳/安全现身、解除直接消失及待加载删除标记；手机Hold维持与房主缺失起始消息时补足蓄力后断界斩。只读核实原生EntityDataList/SaveEntities/publicLoadEntity，以及Mount/Steed/Locomotion和ProjectNet原生实体增删同步；特别避开Id=0的ProjectNet.LoadEntities跳过组件Load行为。没有执行实体往返、骑乘或伤害验证。

0.63.0包与 `backup/abyss-0.63.0-before-army-upgrade` 保留。新版军势保存v2可读v1；旧版只保留v2原数据、不能操作其中次位面。联机各方须0.64.0；所有新增运行行为及Android7723均待用户验证。功能、限制及用户验收清单见[军势升级](ABYSS-ARMY-0.64.md)。

## 2026-10-31 main 0.63.0：双权柄与契约军势

基线main `611d98a` / 0.62.0，初始干净；fetch重试后成功，ff-only确认最新。回退点 `backup/abyss-0.62.0-before-death-authority` 与旧0.62.0包保留。仅本地提交。功能/数值及待验步骤见[死亡权柄](ABYSS-DEATH-AUTHORITY.md)。

完整命令：`FrameworkPathOverride=D:/Dev/Tools/net472/build/.NETFramework/v4.7.2`，PATH包含Python；`powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release`。最终退出0；日志 `artifacts/death-0.63.0-final-build.log`。独立net472 Release为0警告/0错误，完整包ABI/模型/纹理/数据库与全部原有规则检查通过。

新增177项真实目标组件隔离断言：切换、12秒赋能、首击Health=1/Resilience、次击Health=1并接管AI、上限与满额不杀目标、原生寻路继续进攻到近战距离、AttackBody钩子记录敌人、玩家/友军伤害拒绝、换形/卸装保留、保存/重新绑定/延迟加载不丢契约、恢复野生行为与所有权限制；死亡领域260目标按128候选/帧分批且不重复结算；服务器连接Token/Nonce/重放校验、客户端无法直接伤害、迟到状态校时、重复/过期领域及快照中删除优先。网络为隔离队列与真实压缩流，非实际UDP/双机证明。

既有原生回归通过：虚夜987 + 实际HP/128预算12、WorldCut890、空间26,033（含大量顶点有限性检查）、房主输入/星门13、共享星门598；其他神器、物品栏、载具及生态套件全部通过。未修改其他神器逻辑；只在公共伤害钩子加入契约友军保护。

GPU命令：`Test-AbyssSpaceGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/death-gpu`，退出0。198项原生Engine/OpenGL像素检查 + 2项CPU HUD导出；其中60项为死亡领域三个质量、四个朝向、0.15/0.6/1.25/1.45秒及1.6秒零残留。原生GPU合成预览与DLL/Scene SHA见 `design/abyss-death/render-preview/`；**不是游戏截图或Android画面**。

包回归：`Compare-AbyssSpacePackage.py artifacts/荒野探险家-0.62.0.netmod artifacts/荒野探险家-0.63.0.netmod --death-authority --report design/abyss-death/package-comparison.json`，仅新增4张image_gen运行图；仅DLL/modinfo/署名变更，143个旧条目字节不变（含武器模型/纹理、旧技能全部资源、XDB/CSV、其他神器）。最终包8,299,945 bytes / 150 entries，SHA256 `69510DBE2BB526A3E743BA6F27450B99F9041102B23BF9887AD6B4209BF361AB`；DLL SHA256 `050CCF970187D78427553DD07B303BB9D4984388F52396D6242D016129355760`。正式名与0.63.0副本一致；0.62.0回退包SHA `DCA7107F9232EAC82D47BAB14B3CD1A492256A0284D14EE4C396FB0EBBEF052B`。

四张内置image_gen图原图/提示词/运行图/SHA均保留，目标Engine实际PNG解码256RGBA/角落透明及包内哈希校验通过。测试编写初期修复脚本未加载Xml.Linq，以及夹具错误地改变PlayerData而非真实PlayerGuid；未降低契约归属检查来迎合夹具。审计发现DrawExtra在实际模型绘制之后，改用已核实的ModelShaderParameter预绘制Hook；友军停止距离和未加载契约超时丢失亦在交付前修正。首次GPU调用早于完整构建生成DLL，失败后等待完成重跑198项通过，未将缺DLL当渲染失败或通过。

**待验证**：未启动完整游戏、无Android设备/真实多人会话。实际Wolf_Gray创建、黑紫着色/赋刃亮度、复杂地形AI、触屏管理、断线/死亡/换世界与真实存档重开、队友观察、长时帧耗时需按文档验证。无新原创猎犬模型；引用原生狼体。死亡形态大招暂共用虚夜；水生/飞行/第三方Boss不能仅凭夹具声明兼容。

## 2026-10-31 main 0.62.0：69/3/36冷却与蓄力断界斩

基准main`226fd0f` / 0.61.1，工作区干净、fetch+ff-only确认最新；回退分支`backup/abyss-0.61.1-before-heavy-rebalance`和旧包保留。本轮仅阿比斯，原AbyssCombo/模型/图标/数据库/星门保持。[实现和复现命令](ABYSS-COMBAT-0.62.md)。

完整Release命令 `Build-WithPinnedSdk.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release`退出0；日志`artifacts/heavy-rebalance-0.62.0-final-build.log`。先前静态IL回归因输入移到UpdateMeleeInput而找不到直接Input调用，已改为检查Capture先执行FourSaints锁、再调用适配器、适配器再调用原Combo.Input；目标程序集IL验证通过，未降低动作锁要求。

26,032项原生夹具通过（含大量网格顶点有限性检查）：新的真实蓄力输入转接不留下旧近战Impact；100初击＋60残隙各一次，无旧52/40；正在按钮CD时仍可重击且不重置CD；再次完整蓄力可继续释放；主机独立等待蓄力时长；4/8取消、重复释放、无开始记录、旧Token重连均覆盖；普通客户端只发送6/7命令不自行造伤害。36秒观察者回执和3秒房主折跃CD通过。测试初期发现夹具Identity四元数朝-Z，已将目标朝向改为原生+Z旋转，未修改生产瞄准逻辑来迎合夹具。录制Hook停止AttackBody原生副作用，名义攻击记录不是实际HP/护甲或真实网络证明。

原890项WorldCut原生协议/触控/资源、986虚夜协议/生命周期/免伤、12真实HP/600 NPC预算、597共享星门回归均通过；纯规则367 WorldCut/1401 HUD/994技能等通过。247真实80组压缩往返扩展覆盖0..8类型，字节布局不变，未知类型/伪造发件人拒绝；原249/250与v1不改。HorizonRuntime/Scene/Rules/249、250和Registry受保护文件哈希保持，只有VoidSkillRules实际大招CD按用户要求变更。

最终DLL的**138项原生Engine/OpenGL合成GPU检查＋2次CPU HUD导出**通过，包括新增三段普攻在0.35/0.48/0.65相位超过2500个像素变化的实体刃面、0.9相位逐像素恢复；保留三技能宽裂界、观察者遮挡、转头不粘屏、1.8秒恢复等检查。已查看[普攻/残隙图](../design/abyss-combat-0.62.0/combat-stages.png)。这是原生GPU原创合成场景，非GameWidget运行、非游戏/Android实拍；重击飞行/伤害由原生运行夹具证明，不用残隙截图冒充整个飞行实测。

包和版本副本一致，**7,748,568字节，146项**，Version0.62.0；SHA-256 `DCA7107F9232EAC82D47BAB14B3CD1A492256A0284D14EE4C396FB0EBBEF052B`，DLL `51459725A08C972ED4D51AB9EF97CBCF7ED0FEB4063EF6EA695A46D79B44F896`。GPU测试DLL与包内一致；相对0.61.1只DLL/modinfo变化，其他144项逐字节保持。旧0.61.1包SHA仍`428A6B8BFA8A3CB137DB887BF5D4DC9E93F9E10CD069664EC05A7CF4FDE0114C`。源码/文档本地main提交，不自动推送或发布。

**待验证**：Android7723实际载入、触屏长按/拖动、普攻斩痕/重击飞行、手机帧率，真实单机/房主/普通客户端、延迟/丢包/乱序/多人连续重击、取消/换武器/死亡/断线清理。各方须0.62.0；普通客户端平A伤害仍为原未支持状态，本轮优化其本地特效，重击才新增主机伤害路径。大招共享给队友的领域功能未在本轮实现。

## 2026-10-31 main 0.61.1：万象破碎前方裂界扩大

基准`83e43fa` / 0.61.0，开发前工作区干净、fetch+ff-only确认最新；已建`backup/abyss-0.61.0-before-wide-shatter`，旧版本包保留。仅生产文件VoidShatterScene与版本信息变化；战斗Runtime/Damage/Rules/Package未改。完整实现与复现命令见[ABYSS-WIDE-SHATTER.md](ABYSS-WIDE-SHATTER.md)。

`Build-WithPinnedSdk.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release`完整退出码0，日志`artifacts/wide-shatter-0.61.1-build.log`；包括Test-Environment、数据库、其他神器/四圣兽/载具与资源打包检查。五技能HUD1401、原986虚夜协议/生命周期/免伤、12原生HP/600 NPC、890断界斩协议/资源/触控、26,018空间技能原生夹具、597共享星门回归通过。新旧247/249/250/251、星门v1及受保护源码SHA保持；没有客户端伤害或新协议。

最终包DLL另跑`Test-AbyssSpaceGpu.ps1`：**126项目标Engine/OpenGL GPU检查 + 2次CPU HUD导出通过**。低/中/高12/20/28片、16:9/20:9投影与垂直FOV65°/85°的12组前景覆盖率在0.3秒均为100%（960×540离屏像素对比）；0.15秒仍保留80%以上原场景。旁观者路径保留受地形遮挡的近景；正/侧/背面可见，固定位置转头背向裂面时没有粘屏；各档1.8秒与原场景逐像素一致。几何预算仍<1300，没有增加片数、粒子或每帧大数组。首次net472编译0警告0错误，最终Release与目标FppCamera类型检查通过。

已查看并保存[新旧范围与阶段图](../design/abyss-wide-shatter-0.61.1/wide-shatter-stages.png)，含原0.61.0真实GPU旧帧；图上标注合成场景/非游戏/非Android。直接调用同一前景/旁观绘制入口验证GPU状态，不是运行中的GameWidget/FppCamera或真实世界验收。仍为放大的黑紫三维几何，未实现真实场景像素切片。

正式包与版本副本字节一致，**7,747,054字节，146项**，Version=0.61.1；包SHA-256 `428A6B8BFA8A3CB137DB887BF5D4DC9E93F9E10CD069664EC05A7CF4FDE0114C`，DLL SHA-256 `3C831E96FC7EBD23BD63870E7E28F40E910EBBCD00878CC0306655BB3A743A6B`。GPU使用的DLL与包内DLL一致。`Compare-AbyssSpacePackage.py --visual-only`确认相对0.61.0只变DLL/modinfo，其余144条目逐字节保持，无增删；全部图标、模型、音频、数据库和CSV保持。回退0.61.0包SHA仍为`D1AA2FBC42B5C6C91AA70C6F031B09A7E76E5B893CDCC735E6AC01C154C6C376`。

**待验证**：Android7723实际画面、第一/第三人称切换、近墙及空中朝向、手机真实宽屏/FOV设置、真实单人/房主/普通客户端和多人同时施放、取消/换武器/断线恢复、手机填充率/帧率。视觉范围扩大，攻击仍为瞄准15格、半径10格、160名义攻击、1.35秒一次、CD22秒、总长1.8秒；不得将视觉覆盖100%解释为全视野致死或真机场景实拍。只本地main提交，未推送/发布。

## 2026-10-31 main 0.61.0：阿比斯空间权柄 V2

基准本地main `ac2abd6` / 0.60.0，开发前fetch+ff-only确认远程`9ff150a`无新提交；工作区原先干净。回退分支`backup/abyss-0.60.0-before-space-v2`和0.60.0版本包保留。范围为前三技能、专属五按钮HUD和三张imagegen图标；未推送/发布。完整设计、修改文件与验收清单见 [ABYSS-SPACE-V2.md](ABYSS-SPACE-V2.md)。

最终命令：

```powershell
$env:FrameworkPathOverride='D:/Dev/Tools/net472/build/.NETFramework/v4.7.2'
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-AbyssSpaceGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/space-v2-gpu
python SCIE-Port/scripts/Render-AbyssSpacePreview.py SCIE-Port/artifacts/space-v2-gpu --assembly SCIE-Port/artifacts/build/SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-VoidHorizonGpu.ps1 -GameDir D:/Games/SCNET-x25.01.17 -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/space-v2-horizon-regression
python SCIE-Port/scripts/Compare-AbyssSpacePackage.py SCIE-Port/artifacts/荒野探险家-0.60.0.netmod SCIE-Port/artifacts/荒野探险家-0.61.0.netmod --report SCIE-Port/artifacts/space-v2-package-report.json
```

本机使用固定SDK包装器、Python工具目录加入PATH；构建日志`artifacts/space-v2-0.61.0-final-build.log`。整个Release流水线退出码0，包含原Test-Environment ABI、数据库、授权资源、分类/槽位背景、其他神器、四圣兽、车辆和原回归；新Test-AbyssSpaceV2已接入源资源/编译后夹具/包内三处检查。五技能HUD纯布局1401项覆盖40组左右手/视口（包括640×360），圆形原生命中仍通过原890项WorldCut夹具。

新原生隔离夹具 **26,018项通过**（大量为每个网格顶点有限性检查，数量不代表同等数量独立场景）。实际调用目标Terrain/Body碰撞、空间查询、PackageStream压缩、AttackBody Hook与运行状态：平视/向上/向下/空中18格、脚部障碍/天花板/墙前余量/加载与领地截停、无空间失败CD0、双门75共享账本、100初击+60残隙各一次且没有40、4秒后不再命中、1.35秒160结算/10格半径/墙体视线、死亡/保护区/未加载目标排除。280个NPC分帧完成且每帧≤128候选；两名施法者同序号独立伤害/取消，不伤玩家及承载体。首次落地仅清Y冲量、原生跌落原因仅保护一次、火/攻击不免疫、4秒上限通过。取消、死亡、换武器、Entity移除、Dispose清理通过。

服务端和拥有者客户端两半状态机离线执行：Prepare前不移动/CD0，Ready/Commit等Ack，Ack后原生Position/NetPosition一致并开启8秒CD；重复Ack和Finish幂等，不重建伤害/延长CD/拉回正常移动；重复Reject按主机Stamp计算剩余CD。目标不由客户端传入坐标决定；路径新增墙、旧Token请求、2秒超时回退、迟到成功、超时后立即重试、客户端死亡均覆盖。观察者事件要求主机校时，过期/重复/取消及更旧序号不会重播；客户端呈现不进入AttackBody。此处NetNode是无socket的包队列，**不是实际网络通信**，记录Hook在名义攻击力处阻止副作用，**没有以它证明实际HP/护甲结算**。

原986项虚夜协议/生命周期/免伤、12项真实原生HP与600 NPC/权威/预算、890项断界斩原协议/资源/触控、13项房主输入/星门、597项共享星门协议/权限/快照/传送回归均通过。6个受保护文件SHA-256与0.60.0一致：领域Scene/Runtime/Rules/249包、250包与Registry；VoidSkillRules仅改技能枚举及旧Blink别名，所有Horizon常量/视觉函数/音效时序保持。真实旧247/249/250读写继续通过，v1存档不变；新增251先遍历原生+本模组IPackage排除冲突，真实20组压缩往返通过、测试载荷<128字节。旧版混装新251技能不支持，同房须0.61.0。

最终DLL原生Engine/OpenGL合成场景 **78项GPU像素检查 + 2次CPU布局导出** 通过：三档12/20/28裂片开裂/分离/收缩/冲击波、双裂隙与断界残痕、侧/后视角、1.8/3/4秒像素完全恢复。原虚夜GPU45项距离侵蚀/水面/建筑/收缩爆炸/结束恢复回归亦通过。已查看 [关键阶段](../design/abyss-space-v2/previews/native-key-stages.png) 与 [左右手HUD](../design/abyss-space-v2/previews/hud-schematic.png)；前者为原生GPU上的原创合成地形，后者为真实Place函数坐标+示意控件的CPU图，均明确标注**非游戏、非Android**。没有声称裂片含真实场景截图，几何近似限制见设计文档。

三张内置image_gen生成图分别保留原始图/完整提示词/哈希，仅做透明RGBA与256尺寸转换；原生Image.Load解码、透明角、HUD资源路径及包内字节校验通过。包/版本副本字节一致：**7,746,828字节，146项**，Version=0.61.0；SHA-256 `D1AA2FBC42B5C6C91AA70C6F031B09A7E76E5B893CDCC735E6AC01C154C6C376`。DLL SHA-256 `73FE449BFD43F57996146C733B8DDF0F43DC26AA8B64A9A298B6B3ECCB02A5D4`，GPU测试和包内DLL一致。对比0.60.0：新增仅3张图标；变更仅DLL/modinfo/署名；140项旧条目逐字节保持，包括全部旧模型、音频、贴图、CSV和数据库。0.60.0回退包SHA仍为 `164BA73E8A1806B3CA7B71DD3941789DF9BDE8C4D5D9F4C58C531B7FF9D39F31`。

**待验证**：Android7723实际加载/触屏、画面震撼程度和侧面观感、手机帧率与密集实体服务器耗时、实际HP/护甲与其他Mod Hook、真实单机/房主/普通客户端、原生移动旧包竞争、延迟/丢包/乱序/重连和输入恢复。离线规则、无socket夹具、CPU图和合成GPU不能替代这些验收。无游戏方块、实体或存档写入以制造视觉。只进行本地main提交，未推送或发布。

## 2026-10-31 main 0.60.0：真实场景深度侵蚀与坍缩爆发

开发前本地与fetch后的origin/main均为9ff150a/0.59.1，工作区干净；建立本地回退分支`backup/abyss-0.59.1-before-distance-erosion`。只改阿比斯大招视觉、对应纯规则、测试及文档，不更改其它神器、星门、伤害/免伤参数或协议。完整方案和逐项真机验收见 [VOID-HORIZON.md](VOID-HORIZON.md)。

实际反编译固定目标的SubsystemDrawing、ViewWidget、TerrainRenderer、ModelsRenderer、Sky、Particles、FirstPersonModel、BasePerspectiveCamera以及Engine的RenderTarget/DepthStencil/Blend/FlatBatch。深度附件是renderbuffer，无法直接当深度纹理；使用原生只读LessEqual深度球面连续向内推进。天空与景物原生绘制保留至各自深度被边界越过；开场不画环境，3.1秒才完整虚夜。固定施法世界位置的黑洞复用暗核/盘/透镜，3.7秒坍缩、3.92秒有形冲击波扩张，4.2秒零网格恢复。全程无真实方块/地形/存档修改，无自定义Shader、运行FBO或实体删除；伤害仍由主机4.2秒的原更新入口执行。

实际执行（本机Python加入PATH、FrameworkPathOverride指向net472引用程序集）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-VoidHorizonGpu.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -AssemblyPath SCIE-Port/artifacts/build/SCIEPort.dll -OutputDir SCIE-Port/artifacts/distance-gpu
```

完整Release exit 0、针对性net472编译0警告0错误；环境/ABI、所有既有资产与规则、994项视觉时序/距离规则、64项权威/免伤/重放、985项原生领域/几何/世界锚点检查、12项原生实际HP湮灭检查（600 NPC）、596项星门原生检查、890项断界/区块检查、21 XDB及22 CSV/55行、成品包守卫通过。记录为忽略目录`artifacts/void-distance-0.60.0-build.log`。249包仍33–47字节、249/250无新冲突、v1星门往返及旧记录回归通过，原协议/持久化实现未改。

新增Windows原生Engine/OpenGL测试程序实际运行，**45项GPU像素检查通过**：三档下开场三种深度物体不变，远→中→近依次消失，16/24位深度均可；透明混合且写深度的水面像素数量逐阶段递减；同一栋建筑先保留、再部分切入、最后消失；森林与近模型的距离顺序正确；转身时黑洞仍在背后；黑洞黑色像素面积在收缩阶段减少，爆发明亮波前横向扩展超过100像素；4.2秒与原场景逐像素一致。预览实际检查发现原生AlphaBlend为预乘色约定，改用已验证NonPremultiplied，避免晕光/裂隙过曝。此程序只绘制合成几何，没有加载Project/真实游戏世界/存档或使用网络，**不能称为游戏实拍或Android验收**。

另以`-Animation`实际输出0..4.2秒的127帧960×540原生GPU记录；`Render-VoidHorizonGpuPreview.py`加上明确标签后输出关键帧、全时间轴和MP4（`artifacts/distance-gpu/`）。已查看黑洞原世界遮挡、侵蚀建筑/水面、收缩和爆发关键帧。相机四方向、±80°及天顶/天底截图已输出。CPU导出/投影独立位于`artifacts/distance-cpu/`，有单独CPU标签：中档1692/6300/2844/3480三角形，结束0三角形；全领域七方向0露底像素。三档上限4608/6912/9216，运行批处理缓存有界，不每帧分配大型数组/扫描地图。

正式包及版本副本字节一致，7,358,197字节、143项、Version=0.60.0；包SHA-256 `164BA73E8A1806B3CA7B71DD3941789DF9BDE8C4D5D9F4C58C531B7FF9D39F31`，DLL SHA-256 `918B0B51C88DCAD4D2FE78438A8144C2BD539FF9DB220F0C5181F51862203FAE`。包内DLL与GPU测试DLL逐字节一致。相对0.59.1仅DLL/modinfo变化；全部模型、音频、贴图和数据库保持。旧0.59.1包保留，SHA-256仍为`B4B5A04120A85C6BAD657B9CFE5155001BCA3D22F91D4948FD2C014C17135911`。

Android7723真实山峰/湖泊/建筑/生物、真实单人/房主/普通客户端、手机帧率/密集实体网络吞吐、取消/换武器/掉线恢复均 **待验证**。没有声称合成GPU或CPU预览可替代这些项目。无深度第三方绘制/部分粒子无法保证按自身距离切分，水下叠色/特殊透明层与侵蚀边缘的网格深度近似误差需实机观察。没有实现原场景像素折射；几何透镜与空间形变的限制已记录。只本地提交，不自动推送/发布。

## 2026-10-31 main 0.59.1：永久星门建门无响应修复

旧0.59.0原生DLL夹具已复现：打开列表发出Sync后，同一更新帧的Create被共享0.15秒限流静默吞掉。另有平视射线无法命中地面、普通客户端自动快照覆盖建门回执的问题。新逻辑为读取/修改独立限流并返回拒绝提示；平视/仰视时最多6个身前候选点，明确瞄准地面则保留该落点的安全判定；自动选址保留名称。面板620×488随视口缩放，在列表上方单列反馈。原生Widget反编译确认子树仍可命中、子控件先于Dialog更新；未把面板IsHitTestVisible=false误判为屏蔽按钮。

实际命令（本机Python加入PATH，FrameworkPathOverride指向net472引用程序集）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

完整Release exit 0；环境/ABI、全部既有规则/资源、星门原生596项、房主攻击/交互13项、领域原生714项、600生物湮灭夹具12项、断界/区块890项、21 XDB、22 CSV/55行及包守卫通过。星门新增32项断言覆盖Local、Server房主、认证普通玩家的Sync紧跟Create、名称保留、快速点击限流回执、无效名称、刷新独立限流、瞄准坐标、重复位置拒绝、无空地零残留及客户端快照不抹掉建门结果。直接net472针对性编译0警告0错误。日志位于忽略目录 `SCIE-Port/artifacts/portal-create-0.59.1-build.log`。

正式包与版本副本字节一致：7,356,891字节、143项、Version=0.59.1，SHA-256 `B4B5A04120A85C6BAD657B9CFE5155001BCA3D22F91D4948FD2C014C17135911`；DLL与构建字节一致，SHA-256 `8BE7C06D1872056CB73C96EAD824B73EA8A19CD8F8DC6A9757D097E2440806E3`。相对0.59.0只有DLL/modinfo变化；250包字段、v1存档、物品/模板ID、模型和4.2秒虚夜保持，不写地形。

以上为固定Windows x25.01.17/net472离线原生夹具，不是实机点击或真实网络。Android7723各分辨率触屏/消息换行、真实单人/房主/普通客户端建门与存读档仍 **待验证**；建议所有联机参与者使用0.59.1，按 [共享星门验收步骤](SHARED-VOID-PORTALS.md) 在备份/新世界复测。本次只提交本地main，不推送。

## 2026-10-31 main 0.59.0：黑洞扩张、立即退场与大范围湮灭

实际检查用户9.29秒参考MP4，抽样19帧确认黑洞形成、空旷领域、紫/青晕光和退场；参考视频不入包。按本次需求改为0–0.5秒入领域、0.5–1.3秒形成黑洞、1.3–4.2秒从黑洞中心拓展，4.2秒同一截止点恢复原世界并提交湮灭。旧8秒停留/收闭、12/180攻击力、被动动物过滤和24/512目标截断由新规则替代。128格已加载水平范围、高差256格；玩家、直接载有玩家的承载体和原生保护区保持排除，取消墙体视线限制。环境型原生Injure使用当前标准化生命值计算致死量并忽略普通无敌，不逐目标触发攻击者经验球。实体极多时按每帧128检查预算在接续数帧完成，领域不延长。

实际完整构建命令（本机Python加入PATH，FrameworkPathOverride指向net472引用程序集）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

完整Release exit 0，环境/ABI、既有全部资源与规则、126项领域时序/几何规则、64项权威/免伤/重放规则、714项领域原生协议/生命周期/几何检查、12项新的湮灭原生检查、共享星门564项、原生断界/区块890项、21 XDB和22 CSV/55行以及包内容守卫通过。日志在忽略目录 `SCIE-Port/artifacts/void-annihilation-0.59.0-build.log`。

新增原生夹具直接调用目标程序集的Injure并验证实际HP归零，未用录制攻击力或直接改写HP冒充：600只普通/敌对生物均设置百万抗性和IsInvulnerable=true，4.199秒前不受伤，4.2秒开始有界结算并清除领域/免伤，接续更新全部HP=0。112格远处、128格边界和210高度目标死亡；128.1格外目标、施法者、捕食者标签的队友以及载有玩家的承载体HP保持。最底层Execute也排除玩家、拒绝Client调用；VisualOnly不提交伤害；队列处理完成或Dispose后引用释放。此为目标程序集隔离内存夹具，未加载真实游戏世界或使用实际网络。

导出实际编译网格并作CPU投影：形成阶段中档3816三角形、拓展阶段5112，高档6816不超过6912预算，顶点有限。正、侧、背、±80°及天顶/天底的完整领域均0露底像素，4.2秒Queue输出0三角形，立即恢复世界视口。导出/投影脚本已更新到新时间轴，结果位于忽略目录 `SCIE-Port/artifacts/annihilation-preview/`，不称为游戏截图或手机画面。

两份正式包字节一致，7,356,647字节、143项，Version=0.59.0；SHA-256 `9E6DEF513B460768198F13E579FC11545D6E87BE00B625482E8AF667642339B7`，包内DLL与构建一致，DLL SHA-256 `DEEFED6FDA0BAC2A1CEA657504F2BE354BB44D63EE564A876E3F6B15F74D9894`。相对0.58.0只有DLL/modinfo变化，模型、贴图、音频、数据库和星门记录格式保持。

Android7723、真实单人/房主/普通客户端、实际GPU、帧率、实体死亡掉落和健康包吞吐仍 **待验证**。双方须0.59.0。原生第三方伤害否决Hook及非原生生命系统不作强杀保证，未加载世界不受影响；范围和保护区规则见 [VOID-HORIZON.md](VOID-HORIZON.md)。仅提交本地main，不推送GitHub。

## 2026-10-31 main 0.58.0：共享永久星门与普通客户端传送

用户最终规则：所有星门永久存在、可命名/删除并随世界存档；所有联机玩家同等管理权限；目的地从已记录门中选择，按玩家独立，支持随处施法建立永久出发门与操作已有门。没有远程坐标放置或临时入口。具体交互、数量限制与真机步骤见 [SHARED-VOID-PORTALS.md](SHARED-VOID-PORTALS.md)。

实现新增250包，240–249及v1存档不改；保留世界身份/星门身份，Owner只作来源记录。主机验证请求连接、当前实体、序号及空间，在更新线程写记录；客户端完整接收一个版本后替换共享列表，半份快照不覆盖。传送采用源/目标区块租约、客户端准备/提交/确认、原生位置及速度插值重置；客户端预加载不向主机广播错误的原生玩家位置。死亡、断线、删除源门/目标门、超时和Dispose释放会话。不会修改地形，神器攻击/伤害及8秒虚夜保持。

实际构建命令（本机Python加入PATH，FrameworkPathOverride指向net472引用程序集）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

针对性net472 Release编译0警告0错误。传送纯规则30项通过，新增两人同源不同目的地、旧全局链接无干扰、删除一门仅取消对应玩家、拒绝自身目的地和存读档。原生星门夹具564项通过：250无包ID冲突、32组实际编码往返、文本长度/UTF-8拒绝、非创建者普通客户端改名/删除、队列处理时身份及原始连接Token重检、请求重放、逐包快照原子替换、同编号伪造主机、错误/重复提交、客户端加载/输入锁/回退/清理、主机等待拥有者确认、旧NetPosition重置、目标删除取消、同时抵达的落点包围盒预留和私有加载位置回收。原生房主普攻/星门13项继续通过。

ABI取证来自目标程序集：PackageManager从当前NetNode.Clients中取得From；Client的==仅比较ID，所以新包使用ReferenceEquals验证主机。NetNode统一ReliableOrdered发送；ComponentBody.Server更新读取netPosition，传送同时重建NetPosition/NetVelocity并重置SendPosition/SendVelocity。TerrainUpdater.SetUpdateLocation在客户端会自动发送PlayerDataPackage，新的受信预加载只写其已审计的待处理位置，避免提前移动原生玩家区块范围。

首次完整构建发现旧“区块已加载”夹具没有玩家上下文，却调用了新版包含玩家握手的DestinationLoaded；已改为直接验证ChunksReady，新增完整星门夹具验证实际玩家路径。另一次同编号伪造客户端测试发现Handle在检查主机身份之前读取未绑定的PlayerData；已把玩家资料读取限制在通过状态检查的服务端请求分支，并加入原始连接Token快照保护。修复后针对性检查通过。无真实游戏/设备证据冒充。

最终完整Release exit 0：环境/ABI、全套既有规则和资源、705项领域原生回归、890项断界/区块/原生触控回归、13项房主及564项共享星门原生检查、30项传送规则、21 XDB、22 CSV/55行与包校验通过。日志位于忽略目录 `SCIE-Port/artifacts/shared-portals-0.58.0-build.log`。两份正式包字节一致，7,356,706字节、143项，Version=0.58.0，SHA-256 `C5E91FD3D1BFF031F991E4B57D47A51906AF3A79056A5AD7D0AEE1F3AE64AB34`；包内DLL与本次构建一致，SHA-256 `2765F9907D98B3934050B1DF09C1A756076D0C7AEDD7A3061CC7B0DB3246358C`。相对0.57.1只有DLL与modinfo变化，游戏资源字节保持。

Android7723实际加载、UI字号/触屏、真实物理落点、远距离区块网络传输、延迟/掉线/重连及真实多用户并发均 **待验证**。所有联机参与者须同为0.58.0；普通客户端的普攻与瞬狩支持范围不扩大。本次仅提交本地main，不推送GitHub。

## 2026-10-31 main 0.57.1：房主阿比斯伤害、星门与8秒大招

用户确认故障发生在联机房主。定位到普攻采集触摸射线但结算忽略其方向、AllowPassive默认False使主动瞄准的普通生物也被跳过、手机原生Tap同时填充Hit/Interact而旧星门判断要求无攻击输入、星门球形选区小于可见门面的下沿。未把这些已确认的代码缺陷当作用户设备上所有故障原因的证明。

修复：起手锁定瞄准方向；直接瞄准非捕食者可受击，被动生物范围波及仍受原设置约束；星门交互优先于普攻，选区匹配可见椭圆并检查墙体。虚夜17→8秒，2秒建立完整空间，2–6秒保留六次12攻击力侵蚀，7.2秒180攻击力终击，8秒结束及撤销免伤，180秒冷却。演出包络压缩映射，音效、牵引、快照、租期和清理跟随同一时间基准。

实际完整构建命令（本机Python加入PATH，FrameworkPathOverride指向net472引用程序集）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

针对性net472 Release编译0警告0错误。纯规则检查：29项领域几何/时序/去重、57项权威/免伤/重放，既有普通连斩、距离、星门记录和传送规则继续通过；新增六脉冲计数和压缩演出边界。终击的绝对截止比较避免7.2秒相减的浮点边界误差。

新增13项真实x25.01.17程序集隔离检查，WorkType=Server：偏离相机朝向的非捕食者目标收到22正攻击力的原生AttackBody调用；默认玩家和未瞄准的被动生物排除；Hit+Interact可进入星门管理且忙碌时拒绝；真实Terrain上创建两座门、连接及重命名，门下沿可选中、墙体遮挡拒绝、普通客户端禁止改主机记录、原地形保持。攻击通过测试Hook记录并截停，以免离线触发图形/音频/网络副作用，**未以真实HP下降作证据**；也没有模拟打开真实字体/图形对话框。

完整Release exit 0，环境/ABI、既有全套规则和资源、21 XDB、22 CSV/55行与包内容守卫通过，领域原生回归704项通过。日志：忽略目录 `SCIE-Port/artifacts/abyss-host-0.57.1-build.log`。两份正式包字节一致，7,348,017字节、143项，Version=0.57.1；SHA-256 `2FD6EA62C0B79B2316D327C773E260D7A113841371A5B89A35DDB81191FFDA64`。包内DLL与本次构建一致，SHA-256 `EE2CCFD3AB27467354FCB2637F7770718D10250E821531BA5A3CD3A80B77AEB4`；相对0.57.0仅DLL与modinfo变化，所有资源保持原字节。

手机、实际联机房间、真实触屏与实际HP结算仍 **待验证**。复测：房主主动点中牛等普通生物和捕食者，对比HP；在3格宽地面/4格空气处建两门并设置目标，手机轻点门面打开管理后步入传送；检查第7.9秒免伤、第8秒后恢复伤害及操作。主机与客户端统一安装0.57.1。本次只提交本地main。

## 2026-10-31 main 0.57.0：神器统一触屏技能区

已从 origin/main 拉取最新代码，起点为 `8742b6b`，fast-forward 检查显示已是最新。昆古尼尔、海神三叉戟、阿比斯、觉醒雷神之锤和四圣兽入口统一使用公共布局器；默认在查看左侧沿弧线排列，普通72、大招88、单圣兽76逻辑单位，左手模式镜像。保留原技能身份、冷却及主机裁定路径。阿比斯操作提示和雷神状态条跟随技能组并避让原生触控区，圆形命中保留透明角落的世界操作。

实际构建命令（Python加入PATH，FrameworkPathOverride指向本机net472引用程序集）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

新增96组公共布局检查：640/960/1280/1920 × 480/720/1080逻辑视口、左右手、1–4技能，验证查看左右关系、快捷栏避让和技能间不重叠；过小视口拒绝显示。这些是纯坐标测试，不是手机截图或真实触屏测试。完整Release包含环境/实际ABI、既有神器规则及资源回归、数据库与包内容检查。最终构建日志位于忽略目录 `SCIE-Port/artifacts/skill-layout-0.57.0-build.log`。

最终完整构建exit 0。两份正式包字节一致，7,347,426字节、143项，Version=0.57.0，SHA-256 `BC324979844F4730226DD825C8766E9DC573F57D0D875C9207614945098B4C65`；包内DLL与本次 `artifacts/build/SCIEPort.dll` 一致，DLL SHA-256 `37E55567D56F631C4AA29071079E276B84EC1CEB410F237C3FA9CB5C7F1DF926`。相对0.56.0，DLL和元数据变化，NOTICE仅换行变化，所有游戏资源字节相同。独立包检查通过。

昆古尼尔新生图 **未完成**：内置image_gen连续两次连接失败，无图片输出；提示词已保存到 `design/gungnir-skills-imagegen-prompt.md`，旧图集保持原字节，无新图片哈希。未用程序图或通用符号替代。CLI备用方式需要OPENAI_API_KEY，未自动切换。

Android7723实际加载、触屏可达性、多指移动与施法、切武器、四圣兽与神器同时显示、真实单人/主机/客户端运行均 **待验证**；按 `docs/ARTIFACT-SKILL-LAYOUT.md` 验收。本次仅提交本地main，不推送GitHub。

## 2026-10-30 main 0.56.0：虚夜领域与大招免伤

实现与设备步骤见 [VOID-HORIZON.md](VOID-HORIZON.md)。并入 origin/main `be4e312`，保留海神0.55.3–0.55.5和神器基准。阿比斯领域使用独立末尾视口绘制，期间原生伤害统一拦截，攻击护甲损耗/击退/眩晕一起保护；所有玩家排除于伤害和牵引。新协议249由主机裁定，字段上限、身份、队列、超时、终止标记和冷却隔离检查已纳入构建。阿比斯持有移速+20%、近战频率+10%及专属背景满足最新规范。

实际命令（隔离工作树、本机Python已入PATH，FrameworkPathOverride使用net472引用程序集）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

完整Release exit 0，环境/ABI、全套既有规则/资源回归、21 XDB、22 CSV/55行、包内容与冻结武器资产校验通过。领域57项纯规则及701项真实程序集隔离检查通过：包含48组原生压缩协议往返（33–47字节）、原生与已有模组48个包ID无249冲突、实际伤害Hook在ignoreInvulnerability真假与不同原因下的拒绝、17秒边界、换武器/移除/结束/Dispose、玩家目标排除、输入保留转向、队列洪泛、客户端自然结束后的迟到快照、各档实际顶点有限性/三角形预算。移速连续100帧不累乘，外部增量保留，卸装仅归还自身增量。

成品IL证明原生网络RequestInjure的实体回调最终进入Injure；Loader三个拦截路径调用实际Protects。早期测试脚本遗漏编译器生成回调，后已改为追踪真实IL。另一次测试实例化原生VR drawable触发无GPU上下文异常，已移除该不适合离线环境的构造操作，不以此当成实机失败或画面验证。

对真实编译网格做CPU投影预览（非游戏截图），t=4/10/15中档3816三角形；正/侧/背/±80°和±90°视角覆盖检查均为0露底像素。展开/收闭阶段允许原世界从裂口外显露。发现并修复撕裂端点分数幂导致NaN；有限顶点守卫纳入原生回归。GPU着色、真实相机、触屏、音效与设备帧率不由此证明。

最终产物 `荒野探险家.netmod` / `荒野探险家-0.56.0.netmod` 字节一致，7,347,453字节、143项，SHA-256 `CDE6C07E4463994E5DCB8175DEDB0A819F7F580C26D1D66E84A63763FBF6A9AE`。包内Version=0.56.0，包内DLL等于已验证DLL。日志保存于忽略目录 `SCIE-Port/artifacts/void-horizon-0.56.0-build.log`，预览与覆盖报告在 `SCIE-Port/artifacts/void-domain-preview/`。

Windows固定x25.01.17编译、原生API与上述离线检查 **已确认**。单机/本地主机/普通客户端的真实游戏运行、Android7723兼容性、所有画质和其他模组组合 **待验证**；未运行游戏或手机。请按领域文档的可丢弃世界验收步骤验证，不能把离线测试或网格预览当成真机兼容证明。遵循最新规范，仅提交本地main，不执行git push。

## 2026-10-30 main 0.56.4：合并上游阿比斯虚夜领域

用户要求拉取最新代码并打包。`git fetch` 后 `origin/main` 前进到 `8742b6b`（阿比斯虚夜领域重做：展开新空间、远方巨型黑洞、连续撕裂面，大招期间免伤、范围伤害与牵引排除全部玩家、主机裁定客户端施法同步），本地三技能分支落后 3、领先 4，执行 `git merge origin/main`。

- 仅两个文件冲突，且都是版本元数据：`SCIEPort.csproj` 与 `modinfo.json` 的 Version（两边都写了 0.56.0 系列）。解决方式：合并后统一为 **0.56.4**，AssemblyVersion/FileVersion 同步，`Description` 合并两条线的说明。
- 代码、脚本与测试全部自动合并，`Build-NetMod.ps1` 的昆古尼尔/妙尔尼尔守卫与阿比斯守卫共存；全库无冲突标记残留。

验证（离线）：合并后 Release 构建 exit 0；Gungnir **389**、Stormhammer **751**、Poseidon **3397** 项规则/布局检查全部通过；21 XDB、22 CSV/55 行与包内容校验通过。最终包 `荒野探险家-0.56.4.netmod` / `荒野探险家.netmod` 字节一致：7,856,134 字节、143 项，SHA-256 `FC419AA21036F6B52CD0CF9D9AC5283B914657350A10598F5A0831B1CAF5B260`；包内 Version=0.56.4、程序集 0.56.4.0，`SCIEPort.dll` SHA-256 `38152BDA850043FD2A983E4A7CDB757104E6549F5A765D554777112407DBE87A`。

Android 7723 与真实联机仍未运行；阿比斯的虚夜领域与两把神器的第三技能是否互相干扰（尤其大招免伤与领域伤害的叠加顺序）需要实机确认。

## 2026-10-30 main 0.56.3：永恒裁决恢复距离衰减

用户要求"我要衰减"。0.56.2 曾把永恒裁决改成半径内固定 341，现在恢复线性衰减，但以 341 为基准：

- `JudgmentPower=341`、`JudgmentRadius=7`、`JudgmentEdgeFactor=0.5`，公式 `341 * (1 - 0.5 * d / 7)`：中心 341、半径中点 255.75、边缘 170.5，7 格外仍为 0。
- 边缘保留 50% 的强度比例，与最初 300→150 的形状一致，只是整体抬高了基准。

验证（离线）：Gungnir 规则 386 → **389** 项，新增中心/中点/边缘三点断言、单调递减、球外为 0 与三个常量断言。Release 构建 exit 0。

最终包 `荒野探险家-0.56.3.netmod` / `荒野探险家.netmod` 字节一致：7,849,404 字节、143 项，SHA-256 `864DDE9E9D748E705E20A785F29B149BA4004945A496EF7B20A04BA344605FF1`；包内 Version=0.56.3、程序集 0.56.3.0，包内 `SCIEPort.dll` SHA-256 `5BA6991093F6DBCD8CE79F546D12D3245E3F2350F6CB7C14193BFF05855C575E`；相对 0.56.2 只有 `SCIEPort.dll` 与 `modinfo.json` 变化。

Android 7723 与真实联机未运行；341→170.5 的实际手感待验证。

## 2026-10-30 main 0.56.2：昆古尼尔数值调整

用户要求：一技能冷却 6 秒、持续 9 秒；二技能伤害改为 10~100 随机；大招伤害 341。

- 卢恩神佑：`BlessingCooldown` 8→6，新增 `BlessingDuration=9` 并由子系统与 HUD 共用（原先硬编码 15）。
- 神王敕令：`FatalismPower=79` 换成 `FatalismPowerMin/Max=10/100` 与 `FatalismRoll(roll)`（越界自动夹紧），权威端用 `System.Random.Next(0,91)` 为每个目标单独掷点。
- 永恒裁决：`JudgmentDamage` 取消 300→150 线性衰减，改为半径 7 格内固定 `JudgmentPower=341`，半径外仍为 0。

验证（离线）：Gungnir 规则 381 → **386** 项，覆盖 6 秒冷却、9 秒持续、掷点上下界与夹紧、341 平伤与球外 0 伤害；构建守卫同步改为校验新常量。Release 构建 exit 0。

最终包 `荒野探险家-0.56.2.netmod` / `荒野探险家.netmod` 字节一致：7,849,362 字节、143 项，SHA-256 `AC756DE109235D1EDDAA0693A73E3351130C2EB0BDC86AAE044CFC966AF9D350`；包内 Version=0.56.2、程序集 0.56.2.0，包内 `SCIEPort.dll` SHA-256 `0F75A9FC7B886EBB33C1AB26ECB9E921117D8AD2B2DBB34CFB6EA4C761C27FFA`；相对 0.56.1 只有 `SCIEPort.dll` 与 `modinfo.json` 变化。

Android 7723 与真实联机未运行，随机伤害的实际手感与客户端数字表现待验证。

## 2026-10-30 main 0.56.1：雷神之锤大招冷却缩减与雷域，修复王域不结算

用户要求：大招期间所有技能 CD 减少、一技能降到 5 秒；一定范围内所有生物每秒 7 点持续伤害，大招结束消失；修复二技能没有伤害的 bug，持续伤害改为 17 点雷电伤害。

- **不结算伤害的根因**：`TickDomain` 直接在 `SubsystemBodies.Bodies` 的活动集合上边遍历边 `AttackBody`。被打死的生物会在迭代过程中从集合里移除，`foreach` 随即抛 "Collection was modified"，异常把整个 tick 打断，所以领域看起来完全不掉血。现改为先把候选快照进 `m_domainTargets`，再逐个结算；同一跳内仍按实体去重。
- 雷霆王域每跳 12 → **17** 点雷电攻击威力（水中等其它倍率不参与）。
- 雷神降世窗口（12 秒）新增：所有技能冷却按 **0.625** 缩短（雷霆万钧 8→5 秒、雷霆王域 24→15 秒，大招 55 秒不变），开启时把正在转的王域冷却压到 15 秒内并同步客户端；窗口内每秒对身边 8 格内所有生物造成 **7 点**雷域攻击威力，最多 12 跳，结束帧先补齐剩余跳数再关闭，关闭后不留状态。包 243 新增 `UltimatePulse=17` 事件用于客户端每跳的雷环脉冲。

验证（离线）：`Stormhammer.Tests` 671 → **751** 项，新增 17 点每跳、7 点/8 格/12 跳雷域、0.625 冷却换算（8→5、24→15）、多帧率 tick 上限、`ThunderGodTicksDue(12)==12` 收尾补齐。Release 构建 exit 0，环境/ABI、21 XDB、22 CSV 与包内容校验通过。

最终包 `荒野探险家-0.56.1.netmod` / `荒野探险家.netmod` 字节一致：7,849,326 字节、143 项，SHA-256 `4CA83372F2EEC0432CB804CF005EA51786529A402B91577601852D4C288D2789`；包内 Version=0.56.1、程序集 0.56.1.0，包内 `SCIEPort.dll` SHA-256 `334647B33DC6E1C14BCEEFEE8E0291658447860A93A904335D33E7C07F447304`，与构建输出一致；相对 0.56.0 只有 `SCIEPort.dll` 与 `modinfo.json` 变化。

未在 Android 7723 或真实多人世界运行；雷域的实际观感、冷却数字在客户端 HUD 的刷新与联机表现均待验证。

## 2026-10-30 main 0.56.0：妙尔尼尔与昆古尼尔第三技能

按用户要求为两件神器各新增第二个主动技能，双双升级为三技能 HUD，并保留原有技能、被动、伤害、冷却、模型与包编号。

- 昆古尼尔 **神王敕令·命运裁断**：命令 5（1~4 不变），固定 79 点、39 秒冷却；0.15 s 冻结目标名单、0.45 s 统一结算、0.9 s 结束；只打已加载的 `LandPredator`/`WaterPredator`，排除玩家/自身/中立与驯养动物/死亡实体；不读距离、不做视线、不建投射物、不加载区块；每实体一次，重复包与多帧不二次扣血；不吃卢恩神佑倍率。包 244 只在尾部追加 `FatalismCooldown`，`Kind=4` 承载起手/结算事件。
- 妙尔尼尔 **雷霆王域**：技能枚举追加 `Dominion=3`（1/2 不变），冷却 24 s、持续 7 s、半径 8 格、每跳 12 点、共 7 跳；中心每跳跟随施法者；跳数由整秒推导，帧率不影响总跳数；雷神降世只改演出不加伤；7 秒/死亡/换武器/离开世界/Dispose 全部收敛，客户端另有超时兜底。
- HUD：昆古尼尔 768×256 三格图集 + 显式命令映射 `[1,5,2]`；妙尔尼尔启用第 4 格 image_gen 图标 + 三按钮。构建脚本同步把"必须两技能"改为"必须三技能"、四格图集全非空、并把雷霆王域从"已移除技能"黑名单移除。

验证（离线，未启动游戏或 Android 设备）。构建命令：

```text
SCIE-Port/scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release
```

构建 exit 0：环境/ABI、net472 Release、全部既有回归（含 Gungnir 381 项、Stormhammer 728 项）、21 XDB、22 CSV/55 行与包内容校验通过；日志 `SCIE-Port/artifacts/artifact-0.56.0-build.log`。最终包 `荒野探险家-0.56.0.netmod` / `荒野探险家.netmod` 字节一致：7,849,011 字节、143 项，SHA-256 `5A59C8E7B7F324D0F6A9E180F25DD5F48F5E9879F4D6BE7F23F702B465FEAB64`；包内 Version=0.56.0、程序集 0.56.0.0，包内 `SCIEPort.dll` SHA-256 `3CF46D6256908A26F9333467A796251728597AE3E2E75267BD57F1F7E38BF27A`，与构建输出一致。逐项比对 0.55.5：只有 `SCIEPort.dll`、`modinfo.json`、`GungnirSkills.png`（512×256→768×256）与 `StormhammerAwakenedSkills.png`（第 4 格合成）变化，其余 139 项字节不变。

未在 Android 7723 或真实多人世界运行，三按钮触控、领域跟随手感、命运裁断远端演出与断线清理均标记**待验证**。

## 2026-10-30 main 0.55.5：神器默认属性规范与两件神器补齐

用户要求：以后开发的神器若无特殊标注，默认 +20% 移速、+10% 攻速，并必须有该神器专属的物品栏背景；同时给海神三叉戟补陆地 +20% 移速（水中不变）与 +10% 攻速，给雷神之锤补 +20% 移速与 +10% 攻速。另要求助手不再推送 GitHub，只负责解冲突与提交。

修改内容：
- 规范：根 `AGENTS.md` 新增"神器默认属性与物品栏基准"章节，并把原来的"默认提交并推送"改为"默认只提交，`git push` 由用户执行"；`SCIE-Port/AGENTS.md` 与 `docs/INVENTORY-STANDARD.md` 同步登记三项要求（移速 +20%、攻速 +10%、专属背景），缺一不得标记完成。
- 海神：`SpeedDelta(base,water)` 拆成陆地 +20%（`LandSpeedBonus`）与水中 +500%（`WaterSpeedBonus`）两条互斥增量，`ApplyPassive` 先归还再按当前状态重算；`AttackSpeedFactor=1.1` 在 `OnMinerHit` 里把 `m_lastHitTime` 前移 `0.66*(1-1/1.1)`，与四圣兽攻速相乘。
- 雷神之锤：新增 `HoldsHammer`（942 与 943 都算持有），普通形态也获得 ×1.20 移速；`OnMinerHit` 对 943 同样按 ×1.10 缩短门限。觉醒形态原有数值不变，不与四圣兽的 1.1 重复叠乘。
- 顺带修正 0.55.4 遗留：`AttackBody` 里水中近战倍率仍硬编码 `*2f`，改为 `PoseidonRules.MeleeMultiplier(true)`（×3），与文档的 55→165 一致。

验证（离线）。实际构建命令：`SCIE-Port/scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release`，exit 0，环境/ABI、net472 Release、全部既有回归、21 XDB、22 CSV/55 行与包内容校验通过；日志 `SCIE-Port/artifacts/poseidon-0.55.5-build.log`。海神纯规则与布局检查 2402 → 3397 项，新增陆地 +20% 与水中 +500% 两条增量各 1000 帧不累积、攻速常量与近战倍率断言。静态契约新增/保留 `locomotion.WalkSpeed+=s.WalkDelta` 等守卫。

未在 Android 7723 或真实多人世界运行。装机后需确认：陆地行走是否略快于原来、游泳仍为约 6 倍、近战间隔是否缩短约 10%、普通雷神之锤是否同样加速。

最终包 `荒野探险家-0.55.5.netmod` / `荒野探险家.netmod` 字节一致：7,341,120 字节、143 项，SHA-256 `22D05B96FBBFDAE27D6810FEB9ED1D68AA6BCAA4CE3DA8A296C96CDAA3DB5322`；包内 Version=0.55.5、程序集 0.55.5.0，包内 `SCIEPort.dll` SHA-256 `1497A94F07733B80222EE5C84F60E5F5675854FBA939B7E269F0B412E5D372AC`，与构建输出一致。按用户 2026-10-30 要求，本次只做本地提交，未推送 GitHub。

## 2026-10-30 main 0.55.4：海神三叉戟数值强化与水龙卷持续伤害

用户要求：水中伤害两倍改三倍；水中移速太慢，200% 改 500%；大招水龙卷范围内要造成 52 点持续伤害，且只有蓝色水龙卷范围有（不是全屏）；二技能范围太小，要一道巨浪扑过去，加宽加高。

修改内容：
- 伤害倍率：`WaterDamageMultiplier` 2→3（一技能 14→42、二技能 44→132、普攻 55→165）；水盾吸收倍率单独保留为 `WaterShieldMultiplier=2`，不与伤害倍率耦合。
- 移速：`WaterSpeedMultiplier` 3→6（+500%），仍是 `WalkSpeed` 自有增量、浸水 >0.5 触发、退出归还。
- 大招改为环带持续伤害：`InVortex(radial,height)` 只判定半径 4.5–11.5 格、高 10 格的环带（与 5 座水龙卷的实际位置对齐），`DomainTickInterval=1` 秒、`DomainTickDamage=52`（水中 ×3=156）。`Cast.Ticks` 保存每个目标的下次可命中时间，`Prune` 在跟踪数达 96 时清理到期项；水龙卷改为向心拉扯（4 点内向冲量 +1.2 格抬升）把目标留在环内。扩散到 18 格的潮涌现在只是演出，不再造成伤害；边界潮纹改画在 11.5 格，与实际伤害带一致。
- 二技能：`WaveWidth` 8→15、`WaveHeight` 4→8，演出高度 3.7→7.2 并把水墙细分从 7 行提到 8 行，射程 24 格不变。

验证（离线，未启动游戏或 Android 设备）。实际构建命令（仓库根）：

```text
SCIE-Port/scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release
```

构建 exit 0：环境/ABI、net472 Release、全部既有回归、21 XDB、22 CSV/55 行与包内容校验通过；日志 `SCIE-Port/artifacts/poseidon-0.55.4-build.log`。海神纯规则与布局检查 2320 → 2402 项：新增水中三倍伤害、每跳 52/156、环带内外沿（4.4/11.6 拒绝）、72 方位环内外等价、15×8 巨浪边界与潮涌半径单调。静态契约新增 `PoseidonRules.InVortex(flat,delta.Y)`、`PoseidonRules.TickDamage(c.Water)`、`PoseidonRules.DomainTickInterval` 三条守卫；包 248 仍为 78 字节、66 字段往返不变，协议无改动。

最终包 `荒野探险家-0.55.4.netmod` / `荒野探险家.netmod` 字节一致：7,341,084 字节、143 项，SHA-256 `80916119A44F481306F1967C2C547B9B7617A4E99D3BC3A8B6A14D3A5DD4F21E`；包内 Version=0.55.4、程序集 0.55.4.0，包内 `SCIEPort.dll` SHA-256 `1966E997392D01DB1B37B4D5FD7F5E7029F9A29737EBEEE43CF882249CF171BE`，与通过检查的构建输出一致。逐项比对 0.55.3 的 143 项，只有 `SCIEPort.dll` 与 `modinfo.json` 变化，模型、贴图、数据库、音频字节相同。

未在 Android 7723 或真实多人世界运行，不声称手机验收完成。装机后重点确认：环带内是否每秒掉血且离开即停、领域中心与 18 格潮涌边缘不掉血、游泳速度是否 6 倍且高速下不穿墙。

## 2026-10-30 main 0.55.3：海神三叉戟全向水龙卷与水中提速修复

用户反馈两点：大招水龙卷应覆盖四面八方（旧版只朝施法朝向在正前方放两座水龙卷，判定用 `along/across` 的前向扫掠加两个偏移涡团）；持有三叉戟水中移速+200% 没有生效。第二点经目标程序集确认是真实缺陷：`Game.ComponentLocomotion` 只在 `SwimSpeed > 0 && SwimOrder.HasValue` 分支读取 `SwimSpeed`（x25.01.17 反编译 `NormalMovement`），玩家输入从不写入 `SwimOrder`（只有 `ComponentPilot` 写），所以旧实现改 `SwimSpeed` 对玩家完全无效。

修改内容：
- 领域判定改为纯半径：`PoseidonRules.InVortex(radial,height,radius)` 只读取目标与领域中心的水平距离和高度，`DomainRadiusAt(age)=18*sqrt(saturate((age-0.3)/2.2))` 在 2.2 秒内由 0 扩散到 18 格后恒定；`Strike` 的候选查询中心从 `Origin+Direction*16` 改为 `Origin`，半径 19。前后左右斜向完全等价，仍保留施法者头部到目标的墙体检查，不隔墙伤害。
- 演出改为闭合潮涌水墙（`Surge`，2.2 秒扩散后收束）+ 环绕水龙卷（Low 3 / Medium 4 / High 5 座，按圆周均布并随时间旋转）+ 中心涡眼 + 18 格边界潮纹；旧的 `Wave(...,large)` 前向巨浪与 `DomainWaveDuration` 分支删除，二技能方向浪不变。
- 移速改为 `WalkSpeed` 增量：`ApplyPassive` 先归还自己上次的增量再按 `SpeedDelta(base)=base*2` 重算，`SwimSpeed` 增量同时保留给 AI 路径；游泳判定为 `WaterBlock` 且浸水比例 >0.5（与原生游泳分支一致），浅滩浸水不足一半不加速。增量在离水/换物品/离开世界/Dispose 时归还，反复进出不叠加。

验证（离线，未启动游戏或 Android 设备）。实际构建命令（仓库根，Framework 引用与 Python 均用本机已装版本）：

```text
SCIE-Port/scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release
```

构建 exit 0：环境/ABI、net472 Release、全部既有回归、21 XDB、22 CSV/55 行与包内容校验通过；日志 `SCIE-Port/artifacts/poseidon-0.55.3-build.log`。海神纯规则与布局检查由 2004 项增至 2320 项：新增 72 个方位（每 5 度）等距等价性、领域外沿 18 格边界、潮涌半径单调且收敛到 18、`SpeedDelta` 精确为 +200% 且 1000 帧不累积、零/负速度不产生增量。静态契约新增 `PoseidonRules.InVortex(flat,delta.Y,next)`、`locomotion.WalkSpeed+=s.WalkDelta`、`Swimming(p)` 三条守卫，`ComponentLocomotion.WalkSpeed` 写入能力纳入 ABI 检查。66 字段压缩往返与 41/78 字节包布局未变，网络协议无改动。

最终包 `荒野探险家-0.55.3.netmod` / `荒野探险家.netmod` 字节一致：7,340,593 字节、143 项，SHA-256 `18DEEE1B98E3BB75DB0E3B757216FA2D904765607BD8E03B5530E4CA5705168E`；包内 Version=0.55.3、程序集 0.55.3.0，包内 `SCIEPort.dll` SHA-256 `A4E0BFD1047E1257997F141F9E38D61FEC6D53C4634AB4B0DA478CED8766714B`。相对 0.55.2 只改 `SCIEPort.dll` 与 `modinfo.json`，模型、贴图、数据库、音频保持原字节。

未在 Android 7723 或真实多人世界运行，因此不声称手机验收完成。装机后需实测：站在领域中心朝四个方向各放一次确认全向覆盖且同一目标不重复受伤；游泳速度约为此前 3 倍、浅滩不加速、反复出水入水无叠加、卸下即恢复。若速度仍无变化，需确认是否处于浸水 >0.5 的游泳状态而非浅滩行走。

## 2026-10-30 main 0.55.2：星门 XML 兼容性再修复

用户在 0.55.1 继续遇到 `XmlWriter.WriteStartElement(string)` 缺失，证实上一轮只改 Create 重载不足。保存现已完全移除 XmlWriter/XmlWriterSettings，使用固定 XML v1 编码；名称校验去掉 XmlConvert。读取只用固定 EntitySystem.dll 的 XmlUtils 原生加载链已引用的 XmlReader factory/settings，再交给 XElement.Load，提前限制长度并拒绝 DTD。解析方法禁止内联，外层仅捕获 MissingMemberException/TypeLoadException；运行时缺失接口时保留原始 VoidPortalRecords 并停用星门，不让该类解析错误阻断加载，不吞保存失败。

实际最终构建命令（仓库根，本机 Python 加入 PATH，FrameworkPathOverride 指向 net472 reference assemblies 1.0.3）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

最终构建 exit 0：环境/ABI、net472 Release、全部既有回归、21 XDB、22 CSV/55 行及包内容校验通过。208 项星门检查包含独立旧版 XmlWriter 生成的存档、空/64 星门、特殊字符/换行/emoji/Unicode 边界、fr-FR 坐标、损坏/重复/外部实体/无效链接拒绝；890 项原生隔离检查包含实际子系统 Save 和 ValuesDictionary 的存读档及损坏原文保留。成品 IL 扫描整个注册表（含辅助方法），确认没有 XmlWriter/XmlWriterSettings/XmlConvert 调用，reader 调用限定为已核实的原生解析入口；该守卫已在旧 0.55.1 DLL 上实际失败。最终 DLL 另核实 ReadDocument 标记 NoInlining。完整日志：本机忽略目录 `SCIE-Port/artifacts/hotfix-0.55.2-build.log`。

最终包 `荒野探险家-0.55.2.netmod` / `荒野探险家.netmod` 字节一致：7,340,371 字节、143 项，SHA-256 `5140F51E3C2B15978D88AE78EB7424A52BC7DD47DD8253FBDC7B80383272A9FF`。包内 Version=0.55.2，程序集版本0.55.2.0；包内 DLL 与通过检查的 DLL 字节一致。对比 0.55.1 仅 DLL 和 modinfo 改变，模型/贴图/数据库全部保持。

未运行 Android 7723 或真实多人世界，不能据离线结果声称已完成手机验收。替换旧包并完全重启游戏后，先在新建世界和旧世界副本检查“进入 → 保存 → 退出 → 重进”；已有星门名称/坐标/链接应保持。遇到“记录不可用”时原文仍保留，禁止通过删存档解决。`Child widget not present in container` 的堆栈位于退出保存异常之后，可能是连锁错误；用户日志起始部分缺失，若仍无法进入世界，需要新的完整日志中第一次 ERROR 来判断是否有独立的加载异常。

## 2026-10-30 main 0.55.1：Android 星门存档 MissingMethod 紧急修复（不完整，已由 0.55.2 替代）

用户日志显示 `SubsystemAbyssReaper.Save` 调用 `XmlWriter.Create(StringBuilder, XmlWriterSettings)` 时抛出 `Method not found`。Windows 固定程序集隔离夹具原先通过，不能据此推断 Android/Mono 的 System.Xml API 表面。本次改为 `StringWriter(StringBuilder, InvariantCulture)` + `XmlWriter.Create(TextWriter, settings)`；仍写 `VoidPortalRecords`、XML version=1，不迁移或清空记录，不吞掉保存异常。

回归守卫直接解码成品 DLL 的 `VoidPortalRegistry.Serialize` IL 并要求 TextWriter 重载：在修改前的 0.55.0 DLL 上实际运行失败，准确拒绝旧问题签名。纯规则新增空注册表、64 个星门、中文/emoji/XML 特殊字符、fr-FR 小数环境与全部坐标字段往返；原生 Windows 夹具新增实际 `SubsystemAbyssReaper.Save` 的空记录和正常记录路径，保留损坏输入原样保存测试。

实际构建命令（仓库根目录，使用本机 net472 NuGet reference assemblies；本地 SDK/Python 加入 PATH）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release
```

构建 exit 0，net472 Release、环境/ABI、全部既有离线回归、21 XDB、22 CSV/55 行和包内容校验通过；新包 IL 确认为 TextWriter 调用，152 项星门纯规则与 890 项目标程序集隔离检查通过。与 0.55.0 逐条解压比对，143 项中仅 `SCIEPort.dll` 和 `modinfo.json` 改变，所有资源及数据库字节相同。完整日志：本机忽略目录 `SCIE-Port/artifacts/hotfix-0.55.1-build.log`。

产物 `荒野探险家-0.55.1.netmod` / `荒野探险家.netmod` 字节一致，7,339,987 字节 / 143 项，SHA-256：`BA23942419BCA039939F106E7FFE7140F3D84DB61DDB951FB149AA0D88F9BF7A`。包内 Version=0.55.1，AssemblyVersion/FileVersion=0.55.1.0；成品 DLL 与通过隔离检查的 DLL 字节一致。

Android 7723 真机本轮未操作。安装后应在存档副本验证：无星门世界进入/手动保存/退出/重进；已有星门世界保存重进后名称、目标和坐标保持；重复切世界不再出现 MissingMethod。日志中的 `Child widget not present in container` 位于退出保存异常后，可能是连带错误，需在主错误修复后复测；`m.schub.top` DNS 失败不由 XML 写入导致，本修复不宣称解决网络服务问题。

## 2026-10-30 main 0.55.0 海神三技能、配色与Look技能按钮

实际环境：`D:/Games/SCNET-x25.01.17` 固定哈希Windows公开程序集；目标net472。没有启动游戏、Android设备或真实多人会话。

执行（仓库根目录，先把本地dotnet/Python加入PATH，FrameworkPathOverride指向net472 targeting pack，旧测试运行时使用DOTNET_ROLL_FORWARD=Major）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1 -GameDir D:/Games/SCNET-x25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:/Games/SCNET-x25.01.17 -Configuration Release
```

最终构建exit0；Release 0警告/0错误。完整日志在忽略目录外的本机`D:/Dev/Tools/scnet-audit/poseidon-v2-release.log`。

- `Test-Poseidon.ps1`：真实Engine导入1根identity/83网格/1504三角形；Y_UP、UV、不透明色板、原生API/39个原生包ID与内部ID查重通过。
- 2004项纯规则与布局：15/11/60和领域7/5秒、14/44/55与水中翻倍、5/10盾、溢出伤害、入水不刷盾、3倍游速不累乘与恢复、20秒期限、波浪扫掠/双龙卷、42种窗口安全布局及圆形边角检查通过。
- `Test-PoseidonRuntime.ps1`：真实压缩器66个字段值往返、246的41字节旧格式与248的78字节新格式、队列32上限/释放/迟到回调、原生护盾/蓝色叠层API和实际圆形控件HitTest通过。
- `Test-PoseidonV2Assets.ps1`：三张内置image_gen原创图的源文件与运行图哈希、原生PNG解码/透明角/中心可见和包内哈希通过。完整提示词、原图及SHA-256见`docs/assets/poseidon-v2/icons.json`。
- 阿比斯/断界斩/星门、昆古尼尔、四圣兽、妙尔尼尔、载具、植物/生态、独立分类以及21份XDB/22CSV/55行既有回归与包守卫通过。Builder Assistant未改。
- `git diff --check`通过。软件配色图为现有真实生成器的正面/3/4预览，非游戏截图；图标为实际生图输出缩小并绑定，未程序重绘。

产物：`SCIE-Port/artifacts/荒野探险家-0.55.0.netmod`，7,339,972字节，143项，SHA-256：
`7ED64ECD7DEFC87094F41ED2892F9CECA3ABB6244C3BF06E94FF681F7FB8E304`。
与未带版本名`荒野探险家.netmod`内容相同。

本轮联机V2要求双方0.55.0。Windows游戏内、Android7723、真正服务端/普通客户端的水盾减伤与领域快照、多指触控、世界染色和GPU开销全部待用户验收；完整清单见`docs/POSEIDON.md`。

## 2026-10-29 main 0.54.0 阿比斯圆形技能与挥镰

- `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1`：固定 Windows x25.01.17、net472 与已知程序集哈希通过。
- `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`：Release、完整自动回归、资源分类/数据库及 .netmod 内容校验通过。原 DAE、武器 PNG、CSV 持握字段、ID、原三连斩状态机保护哈希通过。
- `dotnet run --project SCIE-Port/tests/SCIEPort.Abyss.Tests/SCIEPort.Abyss.Tests.csproj -c Release`：圆形布局、镜像、避障、位移/旋转、4.5/5.5 格边界与有限值检查共 1590 项通过，含原生 `10*dt` 插值后的摆动幅度检查；断界斩纯规则 359 项、目标程序集隔离夹具 887 项通过，后者新增实际圆形 Widget 的中心、边缘和透明角命中检查。原始三连斩、技能去重/取消与星门测试保持通过。
- `Test-AbyssHud.ps1`（随构建运行）：目标 Engine PNG 读取、1254 方形图集、四格透明度、图源与包内 SHA-256、虚拟 HitTest 和模型位移 API 验证通过。图集为内置 imagegen 原始输出，未改绘。
- 软件预览：`dotnet run --project SCIE-Port/tests/SCIEPort.Abyss.Tests/SCIEPort.Abyss.Tests.csproj -c Release -- --preview E:/Survivalcraft2/SCIE-Port/artifacts/abyss-feel-preview.json`，然后 `python SCIE-Port/scripts/Preview-AbyssCombat.py`；浏览器检查左右手和蓄力视图，4 个图标、零页面脚本异常。页面使用实际规则导出的坐标/轨迹和原 A3 几何，是软件模拟，非游戏截图。见 [预览页](assets/abyss-reaper/preview-controls.html)。
- `荒野探险家-0.54.0.netmod` SHA-256 `A7E63CC9FB7C3D5A9AD7DD952C6F32055FF4410629A5F1BABB83061CB8772FC7`；与正式命名包一致。
- 单人、本地主机实际挥动、墙体/移动方块遮挡和传播、设备图标可读性、Android 7723 触屏与 GPU/帧率均待验证；普通客户端普攻和三项新技能权威同步仍不支持。完整 V1 视觉验收尚未完成。

## 2026-10-29 main 0.53.0 虚影瞬狩动作与视听

- `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1`：Windows x25.01.17、net472 和 ABI 检查通过。
- `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`：Release、资源及原有阿比斯模型与物品参数校验通过；两段原创音效经目标 Engine 解码，包内哈希与源码一致。
- `dotnet run --project SCIE-Port/tests/SCIEPort.Abyss.Tests/SCIEPort.Abyss.Tests.csproj -c Release`：虚空技能规则 27 项通过，涵盖动作时间、取消和普攻输入排空；断界斩 441 项纯规则、883 项目标程序集隔离夹具通过。实际动画恢复、移动及命中效果未在游戏进程验证。
- `荒野探险家-0.53.0.netmod` SHA-256 `DD8115D81A71C5695A1B0619215D5079914F74B84FE25FACC392C234A2A13F7B`；与正式命名包一致。
- 单人、本地主机的触屏、动作、听感、落点和性能，以及 Android 7723 实机均待验证；普通客户端折跃同步不支持，真实联机待验证。

## 2026-10-29 main 0.52.0 终焉坍缩音效

- `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1`：Windows x25.01.17、net472 和 ABI 检查通过。
- `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`：Release、包内容与原模型保护校验通过；4 个原创 1 秒单声道音效由目标 Engine 解码且包内 SHA-256 与源码一致。
- 阿比斯技能纯规则 23 项通过，包含音效阶段一次触发、跳帧跳过旧音效、静默期和时间倒退；断界斩目标程序集隔离夹具 883 项通过。音效异常由呈现层捕获；这些结果不代表真实游戏播放。
- `荒野探险家-0.52.0.netmod` SHA-256 `9B05128484F04F5DF70494344F90EA421F8227F3F25E180DFC1067F4B0550F9B`；与正式命名包一致。
- Windows 游戏内、Android 7723 单人和主机的实际听感、音量与性能待验证；普通客户端终焉同步不支持，联机待验证。

## 2026-10-29 main 0.51.0 终焉坍缩视觉预览

- `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1`：Windows x25.01.17 程序集、net472 和 ABI 检查通过。
- `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`：Release、完整自动回归与 .netmod 资源、数据库、原模型及物品参数校验通过。视觉收缩边界与三级预算纯规则测试通过；已有技能时序与命中去重回归通过。目标程序集检查确认独立绘制类已编入，扫描未发现地形写入或球形粒子调用。
- `荒野探险家-0.51.0.netmod` SHA-256 `5C6E3FB7F9734F22EAACAC0E774023130C004D9AC610B67683D07C7A3567106A`；与正式命名包一致。
- 本轮未运行游戏画面；视觉效果、性能、音效、Android 7723 触屏与普通客户端联机均待验证。普通客户端的新技能同步仍未完成。

## 2026-10-29 main 0.50.0 星门区块加载

- `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1` 和 `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`：固定 Windows x25.01.17、net472、Release、资产/数据库和包校验通过。
- 目标程序集原生隔离夹具共 883 项，新增临时更新位置的申请、排队前取消、应用后删除与分配刷新、其他写入者不被删除、客户端拒绝、到达后保留和释放，以及已经加载区块的回退、区块状态降级拒绝。四圣兽动作锁经目标程序集 IL 检查。离线测试不运行真实区块生成线程。
- `荒野探险家-0.50.0.netmod` SHA-256 `95414893EBB07F8C16148C26563F69C82DAEA9D2C541EB4BE5C358FAE4367D1A`；与正式命名包一致。
- 单人/主机的真实远距离加载、10 秒超时、取消、保存重开、到达后区块保留、性能及 Android 7723 实测均待验证。普通客户端新技能位置与状态同步不支持；完整 V1 视觉/音效尚未完成。


## 2026-10-29 main 0.49.0 阿比斯预览整合

- `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1`：固定 Windows x25.01.17、net472 和程序集哈希通过。
- `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`：完整 Release 构建、数据库、分类、资源保护及 `.netmod` 校验通过。普通攻击 38、断界斩 441、星门记录 21、模拟传送 23、技能规则 16、目标程序集原生夹具 868、四圣兽 37、库存目标 API 164 项检查通过；为离线/静态验证。
- 附加 `Test-AbyssRuntime.ps1` 检查四圣兽动作锁先于阿比斯普攻、断界斩服务端授权也检查动作锁、天空合成保留妙尔尼尔和昆古尼尔。
- 包 `荒野探险家-0.49.0.netmod` SHA-256 `B80CB031906763EA3A0A5E240CBD2369599DDD3D891B388FB604CAFCD028EBC9`；与 `荒野探险家.netmod` 字节一致。
- 原主线 A3 模型、贴图、物品 ID、持握字段及主线神器保留；新增包 247，不改变 240–246。
- 单人、主机、普通客户端、Windows 游戏内、Android 7723 均待验证。远距离星门主动加载及普通客户端新技能不支持；视觉和音效仍是开发预览。详见 [V1 技能状态](ABYSS-V1-SKILLS.md)。


## 2026-10-29 四圣兽强化 0.48.0

- `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1`：固定 Windows x25.01.17、net472、版本及哈希检查通过。
- `powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1`：完整离线回归、目标程序集 API 检查、四圣兽 37 项规则断言、Release 编译、数据库、分类及 netmod 内容校验通过。衣物 `.clo` 四个 Sturdiness 值另以 XML 检查。
- 产物：`荒野探险家-0.48.0.netmod`，SHA-256 `7A4D559F2C210CFD4D8922A4D15546AA11361A82D7B3DB776FAEE71C6AD76297`。
- Windows 游戏内、Android 7723 单人、主机及普通客户端均待验证；实际伤害、四件修复和库存同步、20 格生命条、觉醒移动/跳跃、多神器组合及存读档必须实测。原生衣物损伤分档，修复零头只在运行时保留；见四圣兽记录。


## 2026-10-29 main 0.47.0：合并冲突解决 / 阿比斯 V0.2 A3

合并输入为 main `6b33598` 和 port `dcbe228`。原工作区已有 22 个冲突文件；先备份到
`artifacts/merge-backup-20261029`，再按模块解决。Builder Assistant 的源码、测试、家具文档及
重复的全知之眼实现保留 main；模组入口和构建脚本保留 main 全部功能/守卫并加入 port 新增项，
没有回退到旧品牌或 0.16.x 版本。用户已发起合并中的独立遗迹工程/吞噬之眼新文件原样保留，
它们的旧版本验证结论不作为阿比斯或本轮 Android 证据。

阿比斯 A3 正式资源、0.47.0 元数据、专属神器分类/主题以及四圣兽锁定组合均已接入。
正式 DAE/PNG 与原创设计生成源逐字节校验；为审计生成物固定 Git 换行行为，避免 Windows checkout
改变 SHA-256。只对 JSON/DAE 的确定字节做约束，不改变 API、ID、战斗数值或游戏资源来源。

实际命令（从仓库根执行，Windows PowerShell / 本机既有 .NET SDK，目标为固定哈希 Windows x25.01.17）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Environment.ps1
python SCIE-Port/scripts/New-AbyssReaperAssets.py
python SCIE-Port/scripts/Test-AbyssGeometry.py
python SCIE-Port/scripts/Preview-AbyssReaper.py
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/design/abyss-eclipse/Test-NativeImport.ps1 -GameDir E:/SCNET/SCNETx25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -Configuration Release
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-AbyssRuntime.ps1 -GameDir E:/SCNET/SCNETx25.01.17 -AssemblyPath E:/Survivalcraft2/SCIE-Port/artifacts/build/SCIEPort.dll
dotnet run --project tests/BuilderAssistant.Tests/BuilderAssistant.Tests.csproj -c Release
```

结果与边界：

- 根与 SCIE-Port 环境检查均通过，目标三程序集哈希匹配登记值；没有升级 TargetFramework。
- 真实 Engine 导入 1 bone / 32 meshes / 9,260 triangles；拓扑/法线/绕序/正体积/UV/透明度检查通过。
- 正式资源软件预览通过横屏 2772:1280、假设垂直 FOV65/85 的静止刃片视锥检查；未验证实际相机和动作。
- 阿比斯 38 项战斗断言、原生 IL 采样顺序 -9 检查、编译后四圣兽锁定先于 combo Input 检查通过。
- 全部既有离线套件通过，包括直升机 8,119 项、四圣兽 37 项、波塞冬 1,561 项、全知之眼 27 场景、
  吞噬之眼 75 项安全/故障事务检查；主线坦克额外组件安全拒绝，不扩大五组件白名单。
- 独立分类/主题 739 项、真实目标分类/翻译/背景 ABI 164 项通过；22 CSV / 55 行；数据库 21 XDB 检查通过。
- net472 Release 与包守卫通过；包内无游戏 DLL/PDB/上游 DLL、Builder Assistant 或遗迹工程。
- Builder Assistant 源码和测试与合并前 main 无差异；离线 2,061 项检查全部通过。
- 首次完整构建拦住了吞噬之眼旧脚本对变量名/空白的逐字匹配；修复为归一化后仍核对 Hit/Dig 清理和 Interact 路由，
  保留原有安全断言，随后完整构建通过。

最终包指纹：4,010,467 bytes / 133 entries，SHA-256 `192704A9DE6D2A2E25549EFF65A660F3DF6708366B179CF40FA6206A9E22B26E`。
主包 `SCIE-Port/artifacts/荒野探险家.netmod` 与 `荒野探险家-0.47.0.netmod` 字节一致；
包内 modinfo Version=0.47.0、DLL AssemblyVersion/FileVersion=0.47.0.0、PackageName/AssemblyName=SCIEPort。
本机完整日志 `SCIE-Port/artifacts/merge-build-0.47.0.log`；Builder 测试日志 `artifacts/merge-builder-tests-20261029.log`。

Windows 游戏内、Android 7723 渠道哈希/触控/左右手/多分辨率/低光/动画裁切、A3 移动端性能、
单机和主机实际伤害及联机传播仍待验证；普通客户端阿比斯战斗不支持，四个技能仍锁定。
新模型三角形为旧版 3.73 倍，离线检查不能代替设备帧耗时与视觉验收。


## 2026-10-28 合并 origin/main（四圣兽 V3 0.44.1）→ 本地直升机 HUD 主线 / 0.46.0

本地 main（含 `feature/helicopter-hud` 合并，原 0.45.0，tip `23d08b6`）与 origin/main 新增提交 `5d36821`（四圣兽 V3 独立装甲/骨骼附件/装备图标/装备页人物预览修复，原 0.44.1）自 `6fb084e`（v0.44.0）分叉，形成 ahead 5 / behind 1。执行 `git merge origin/main` 后 4 个文件冲突，均为元数据/变更日志：

- `src/SCIEPort/SCIEPort.csproj`、`src/SCIEPort/modinfo.json`：版本统一升到 **0.46.0**（两处一致以满足构建守卫），modinfo Description 合并直升机 HUD 与四圣兽 V3 两条主线；保留品牌契约 Name=荒野探险家、PackageName/AssemblyName/RootNamespace=SCIEPort。
- `README.md`、`docs/COMPATIBILITY.md`：保留双方历史条目，顶部新增 0.46.0 合并说明。
- `docs/TEST-RESULTS.md`：三方自动合并双方历史记录，并新增本 0.46.0 条目。
- 四圣兽 V3 源码/资源（`Features/FourSaints/FourSaintsArmorRenderer.cs`、`QinglongCrownRenderer.cs`、`FourSaintsClothingPreview.cs`、`ClothingBlock.cs`、`FourSaintsVisuals.cs`、`Assets/Models/*V3.dae`、`Assets/Textures/FourSaintsArmorV3.png`/`QinglongCrown.png`、`scripts/New-*V3*.mjs`、`scripts/Test-FourSaintsArmorV3.ps1` 等）与直升机 HUD 源码/脚本三方自动合并，无文本冲突；`Build-NetMod.ps1`、`Test-Environment.ps1` 自动合并双方新增守卫。

实际命令（本机游戏目录 `D:\SC`，固定 SDK 9.0.300 包装器）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir 'D:\SC'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\SC' -Configuration Release
```

结果：两条命令均 exit 0。`Test-Environment` 同时输出 “Helicopter V0.5 per-finger touch and coordinate-transform ABI passed” 与 “Native clothing-preview ModelWidget.Draw, bone arrays, shader and owner/child replacement ABI passed”（四圣兽 V3 装备预览/骨骼附件 ABI）。Release 编译无错误；`DATABASE VALIDATION PASSED`、独立 Tab 守卫（20 CSV / 53 行）、专用分类 CSV/命名守卫（53 行）全部通过。

产物：`artifacts/荒野探险家.netmod` 与字节一致的 `artifacts/荒野探险家-0.46.0.netmod`，**3,742,075 bytes / 125 entries**，包内 `SCIEPort.dll` AssemblyVersion/FileVersion=**0.46.0.0**、modinfo Version=`0.46.0`、内部 PackageName=`SCIEPort`，SHA-256 `385DEAAA0A0797A683598CE0A32410ED0A035DB205B2F4A3704A8C9E262BA6F0`。包内同时含直升机资产（`Helicopter.dae`/`Helicopter.xdb`/`Helicopter.png`/`SCIEPortHelicopterLoop.wav`）与四圣兽 V3 资产（`BaihuLegArmorV3.dae`/`XuanwuArmorV3.dae`/`ZhuqueBootsV3.dae`/`QinglongCrown.dae`/`FourSaintsArmorV3.png`/`QinglongCrown.png`），确认两条主线内容均在合并包中。（`.netmod` 的 SHA 每次构建因 zip 条目 mtime 而变，字节数/条目数稳定，以提交后重建包为准。注：`src/SCIEPort/bin/Release/net472/SCIEPort.dll` 为早期直接构建遗留的 0.31.0.0 陈旧副本，非包装器产物；打包 DLL 取自包装器输出，版本正确。）

Windows 游戏内、Android 7723（直升机 HUD 触控全项 + 四圣兽 V3 装备页人物预览/装甲实显）、两台真实客户端联机 **均待验证**。本轮仅执行 ABI 检查、离线数据库/分类守卫、编译与包校验，未启动游戏或连接设备。

## 2026-10-28 合并 feature/helicopter-hud → main / 0.45.0

将长期分支 `feature/helicopter-hud`（merge-base `a2adeca`，v0.27.x 时代；tip `abbd36a`）合并进 main（`6fb084e`，v0.44.0）。5 个冲突文件均为元数据/变更日志：

- `modinfo.json`、`SCIEPort.csproj`：取 main 品牌契约（Name=荒野探险家、PackageName/AssemblyName/RootNamespace=SCIEPort），丢弃分支旧 “SCIE-Port 移植集合 (Audit Build) / 0.28.0”，版本统一升到 **0.45.0**（两处一致，满足构建守卫），并把直升机 HUD 摘要并入 Description。
- `README.md`：取 main 现行品牌版，新增 0.45.0 条目；分支旧标题块不重复保留（其技术细节在 `HELICOPTER-HUD-V0.5-AUDIT.md`）。
- `COMPATIBILITY.md`、`TEST-RESULTS.md`：保留双方历史条目（main 现行 + 分支 0.27.x 直升机 HUD 记录），并在顶部新增本 0.45.0 合并记录。
- 直升机 HUD 代码/资源/脚本（`Features/AirVehicles/Hud/*`、`HelicopterFlightInput.cs`、`HelicopterHoverController.cs`、`ComponentHelicopterDrive.cs`、`HelicopterFlightRules.cs`、`Helicopter.xdb`、`Test-HelicopterHud.ps1`、`Build-NetMod.ps1`、`Test-Environment.ps1`、`HELICOPTER-HUD-V0.5-AUDIT.md`、AirVehicles 测试）三方自动合并，无文本冲突。

合并后核查：最终 HUD 为纯程序化矢量控件，`grep` 确认 `Features/AirVehicles/Hud/` 与新增飞行代码**无任何 `ContentManager.Get`/`Textures/`/`.png`/`Texture2D` 引用**，早期 v0.27.x 的 `HeliArrow.png` 方案已被分支 tip 取代，故包内无该贴图属预期，不是丢失资源。

实际命令（本机游戏目录 `D:\SC`，固定 SDK 9.0.300 包装器）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir 'D:\SC'
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\SC' -Configuration Release
```

结果：两条命令均 exit 0。`Test-Environment` 输出含 “Helicopter V0.5 per-finger touch and coordinate-transform ABI passed”。Release 编译 **0 warning / 0 error**；直升机 HUD 源码守卫（`HelicopterFlightHud.cs` 的 `m_layer` 定位层断言）、720 条分类/配色断言、独立 Tab 守卫（20 CSV / 53 行）、Gungnir/Poseidon/Stormhammer/Skywrath/Four Saints/Eye/植物/生态/载具/堡垒等既有离线套件、`DATABASE VALIDATION PASSED` 全部通过。

产物：`artifacts/荒野探险家.netmod` 与字节一致的 `artifacts/荒野探险家-0.45.0.netmod`，**3,672,324 bytes / 119 entries**，modinfo Version=`0.45.0`、内部 PackageName/DLL=`SCIEPort`/`SCIEPort.dll`、AssemblyVersion/FileVersion=`0.45.0.0`，SHA-256 `A677BAA5F6486B0E2064B167CE6C11D4A3DA4189762BAD68C2C24B27AEBF5A50`。（`.netmod` 的 SHA 每次构建因 zip 条目 mtime 而变，字节数/条目数稳定，以提交后重建包为准。）

Windows 游戏内、Android 7723（HUD 附加/按钮命中/持续按压/双手多点与左摇杆并用/松手悬停/换驾驶员无残留/多分辨率与 UIScale 安全区/与快捷栏菜单不重叠）、两台真实客户端联机（仅授权驾驶员出键、乘客隐藏、垂直输入经主机校验随一元位置包同步）**均待验证**。本轮仅执行 ABI 检查、离线规则测试、编译与包校验，未启动游戏或连接设备。

## 2026-10-28 独立物品 Tab、专属背景与中文文件名 / 0.44.0

基线 main `99afb97`。根/SCIE-Port AGENTS 与 PACKAGING-RULES 已写入长期规则，
详细分类、背景与 Android 清单见 [INVENTORY-STANDARD.md](INVENTORY-STANDARD.md)。
未修改 Builder Assistant 实现；CSV 基线逐字段比较确认 53 行仅 DefaultCategory 改变，
所有名称、Behaviors、DATA、配方/ID 与其它配置不变，隐藏物品没有变为可创造物品。

实际命令（仓库根，Windows PowerShell 5.1，现有 SDK 9.0.314）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:\SCNET\SCNETx25.01.17
dotnet run --project SCIE-Port/tests/SCIEPort.Inventory.Tests -c Release --nologo
dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release --nologo --no-restore
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-PortInventory.ps1 -BuiltAssembly E:\Survivalcraft2\SCIE-Port\src\SCIEPort\bin\Release\net472\SCIEPort.dll
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release
git diff --check
```

最终全部 exit 0，Release **0 warning / 0 error**。固定 Windows x25.01.17 哈希与
0.43.0 记录相同（Survivalcraft.exe `3D14B8...C74A7AD` / Engine.dll `98F203...770694` /
EntitySystem.dll `7A87E6...7ED19C`；完整 SHA-256 见下方 0.43.0 记录），版本 2.4.0.0 /
API 1.42 / SC 2.4.10.6 / net472。未更改 ABI、Hook 签名或网络包布局。

- 720 条纯分类/配色断言：命名空间/标签唯一性、普通物品隔离、四圣兽四种背景、
  所有神器/伪锤独立主题、昆古尼尔/妙尔尼尔原有配色、脉动边界与 NaN 处理。
- 160 项真实目标程序集检查：53 个编译后的 Block 类及 50 个可创造值的 GetCategory，
  45 个衣物索引/颜色/损耗组合（含普通衣物），10 个中文标签，2 个既有翻译键保留；
  另外验证分类重复注册无重复且原版/外部分类次序不变，槽位颜色属性为真实可读写 ABI。
  这些是未加载世界的检查，不是实际触控/渲染结果。
- 包内 20 份 CSV / 53 行分类逐一与源码一致；正式构建拒绝原版分类、杂项兜底、
  缺失 CSV 或神器通用主题，包后再检查中文固定文件名及版本副本哈希。
- 原有 Gungnir 306、Poseidon 1561/原生序列化 27、Stormhammer 671、Four Saints 37、
  植物/生态/载具/堡垒全部既有套件、Eye 27 布局、真实模型导入、19 XDB、品牌/禁带资源通过。
- 曾被旧“伪锤不可染色”/旧源码位置守卫阻止，已按本次用户要求替换为统一主题注册、
  明确伪锤独立背景和真实规则测试；不是删除所有背景检查来放行。新中文 PS 脚本采用
  UTF-8 BOM，解决 Windows PowerShell 5.1 把中文产物名误读的问题。

最终产物 `artifacts/荒野探险家.netmod` 与 `artifacts/荒野探险家-0.44.0.netmod` 字节一致：
**3,666,729 bytes / 119 entries**，modinfo Version **0.44.0**，
内部 PackageName/DLL 为 **SCIEPort / SCIEPort.dll**，AssemblyVersion/FileVersion **0.44.0.0**。
SHA-256：`70E720D54F0234E20BEBA70EE88A2B80E4F815C9A5AA5BB0512359390B2308FA`。
完整日志为忽略目录 `artifacts/Inventory-build.log`。历史英文文件名的旧包保留，不作为新交付。

Windows 游戏内、Android 7723 独立分类/中文文件加载、图标和数量可读性、拖放/穿戴槽、
关闭面板无残色与跨世界 UI 清理、Local/房主/普通客户端各自本地 UI **均待验证**。
安装只保留一份该模组；Tab 命名空间不解决其它模组 Block/衣物 DATA/网络 ID 的占号冲突。

## 2026-10-28 波塞冬 V1 / 荒野探险家 0.43.0

基线 main `fd0f653`，仅实现独立海洋神器，不改 Builder Assistant 源码或存档格式。
变更/操作/局限与 Android 7723 清单见 [POSEIDON.md](POSEIDON.md)。

实际命令（仓库根；环境/模型脚本使用 Windows PowerShell 5.1，SDK 9.0.314）：

```powershell
python SCIE-Port/scripts/New-PoseidonAssets.py
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:\SCNET\SCNETx25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Test-Poseidon.ps1 -GameDir E:\SCNET\SCNETx25.01.17
dotnet run --project SCIE-Port/tests/SCIEPort.Poseidon.Tests -c Release --nologo
dotnet build SCIE-Port/src/SCIEPort/SCIEPort.csproj -c Release --nologo --no-restore
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release
git diff --check
```

结果：全部 exit 0，Release 0 warning / 0 error，119 包条目、19 XDB 验证通过。

- 固定 Windows 目标程序集/API/哈希检查通过：Survivalcraft 2.4.0.0、API 1.42、
  SC 2.4.10.6、net472。三份 SHA-256 分别为
  `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`（Survivalcraft.exe）、
  `98F2035B98129259567E39ECAC46638226B46A842D3062D83AA934716E770694`（Engine.dll）、
  `7A87E6435DBC81652D610D26934BBD7594314C3D4A7DD7C765DF4F5BB67ED19C`（EntitySystem.dll）。
- Block 951 经 260 个原生常量及本工程全部索引检查；port 分支的 950 保留未使用。
  网络 246 经 39 个原生包 getter IL 和本工程 240–245 审计；没有覆盖注册。
- 模型用目标 `Engine.Media.ModelData.Load` 导入为 1 bone / 83 meshes / 1504 triangles；
  实际 bounds Y=-1.31..1.84；烘焙 Y_UP、UV、256×16 全不透明 PNG 与图标范围通过。
  原创生成器重跑成功，正面/3/4 软件预览已检查；不是游戏内或 Android 截图。
- Poseidon 1561 条纯规则/布局断言通过：冷却、范围、波浪推进、冲锋扫掠距离、
  防重放/序列回绕、速度增量不叠乘/撤销、分辨率/左右手基础布局。它们不是战斗实测。
- 编译后 `Test-PoseidonRuntime.ps1` 使用真实原生压缩读写器，3 类包的 27 个字段值
  往返一致，未压缩载荷 41 bytes；实际编译子系统的队列 100 次入队被限制到 32，
  Dispose 清空、拒绝迟到回调。这些检查没有加载世界或执行真实伤害。
- 静态守卫验证权限/命中去重/预算/地形遮挡/退出清理代码、无地形/持久实体写入；
  不能以此宣称主机/客户端战斗已通过。施放逻辑只在游戏 Update 中处理队列。
- Gungnir 306、Stormhammer 671、Four Saints 37、Kelly 11、ATV 35、Off-road 20、
  Watercraft 16、Helicopter 41、Ecology 53、Corn 26、Bamboo 25、Flax 29、Sunflower 33、
  Apple 49、Vehicle activation 22、Portable fortress 319、Tank 既有规则及 Eye 27 布局全通过。
- 品牌、禁带 DLL/资源、CSV/XDB/必需条目、包内 DLL 与刚测试的构建字节一致等检查通过。

最终 `artifacts/SCIEPort.netmod` / 同字节 `artifacts/SCIEPort-0.43.0.netmod`：
Version 0.43.0、FileVersion/AssemblyVersion 0.43.0.0，**3,664,589 bytes / 119 entries**，
SHA-256 `ECA33F211BA7CB8D6896AF8E76A06DDE1B73DC47A323995F5FEED4445BED115B`。
构建日志保存在忽略目录 `artifacts/Poseidon-build.log`。

环境尝试说明：根 ABI 脚本在 pwsh 7 下因不支持 ReflectionOnlyLoadFrom 失败，改用
Windows PowerShell 5.1 后通过；Build-WithPinnedSdk.ps1 因缺少它要求的 per-user SDK
路径退出，使用 Build-NetMod.ps1 与本机现有 9.0.314 后通过。未更改全局 SDK 配置。

Windows 游戏内、Android 7723 模型/触屏/帧率、Local/房主/普通客户端实际战斗与同步
均为 **待验证**；未声称真机通过。基础水浪视觉、冲锋碰撞和被动已实现，但手感参数仍需
按真机清单测量后校准。外部 Mod 的 ID/网络冲突未因本工程审计而自动排除。

## 2026-10-28 main 合入全知之眼 / 荒野探险家 0.42.0

基线 `a856ced`（main 0.41.0），整合功能提交 `896469b`。
保留 main 既有功能、品牌、网络包、四圣兽 0.41.0 调整与全部构建守卫；
本次只导入全知之眼功能提交，没有导入开发分支上的其它工程。

实际执行命令（仓库根）：

```powershell

## 2026-10-28 吞噬之眼 V1 / SCIE-Port 0.15.0（port 分支）

基线 `896469b`，目标 `Net_x25.01.17`；不代表 main 版本。
实际命令（仓库根）：

```powershell
python SCIE-Port/scripts/New-DevouringEyeAssets.py
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:\SCNET\SCNETx25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release
```

结果：根/SCIE-Port ABI 与固定程序集哈希检查通过；ID 949 在原生与主线物品中无重复；
模型实际导入 1 bone / 25 meshes / 784 triangles；不透明 PNG/UV/只读守卫通过。
Gungnir 306、Stormhammer 671、Four Saints 37、Kelly 11、ATV 35、Off-road 20、
Watercraft 16、Helicopter 41、Ecology 53、Corn 26、Bamboo 25、Flax 29、Sunflower 33、
Apple 49、Vehicle activation 22、Portable fortress 319、Tank 既有规则及 Eye 27 布局
场景全部通过。18 XDB、品牌契约、资源打包、net472 Release 全部通过，无编译警告/错误。

最终包 `artifacts/SCIEPort.netmod`，版本 0.42.0 / AssemblyVersion 0.42.0.0，
112 entries，3,522,668 bytes，SHA-256
`C750C09FDDF0F9F69042E464E6BEE64DF16791E1ED6B12C3CE2709873443D74F`。
另存同字节版本包 `artifacts/SCIEPort-0.42.0.netmod`。
Windows 游戏内、Android 7723 与多人仍待验证；没有把离线结果升级为真机结论。
Builder Assistant 源码未改；方块参考清单只更新“949 不可用于蓝图”的说明。

# 0.40.6 四圣兽衣物补注册兜底（2026-10-27）

- 背景：0.40.4（稀疏衣物索引空值）与 0.40.5（`ComponentClothing.CanWearClothing` 的 `incoming.Layer > current.Layer`，四件统一 Layer=10）已修掉创造栏崩溃与无法穿戴；但 `.clo` 合并本身仍可能整份失效——x25.01.17 在 `ClothingBlock.Initialize` 里把各 Mod 的 `.clo` 合并进原版衣物 XML，`GetFiles` 对每个文件的异常只记日志后继续（`获取文件[...]失败`），一旦合并被丢弃，四件衣物不会注册，创造栏与世界中都看不到。
- 本轮：新增 `FourSaintsClothing.EnsureRegistered()`，在 `BlocksInitalized` 钩子里按 200～203 逐个补注册，**已存在（.clo 已成功）则跳过**，绝不覆盖 .clo 数据；每件单独 try/catch，单件贴图或数据异常不会连累其它三件；贴图加载失败会记录完整路径并回退到同套装内能加载的贴图，保证物品仍然存在。
- 未改：方块索引、衣物数据号 200～203、.clo 内容、穿戴层级、能力数值、网络包与存档结构。
- 验证：Four Saints 29 项（含稀疏衣物规则）、Gungnir 306、Stormhammer 671、Ecology 53 及全部既有套件、17 XDB、net472 Release 0 warning / 0 error；构建守卫要求补注册方法与调用点同时存在。
- 包 3,500,765 bytes / 108 entries，SHA-256 `EF58D05EC73587EE1E45A8EE8896C88DC2B9C86EC91CFBE53FF7C877ABADD909`；modinfo `0.40.6`、AssemblyVersion `0.40.6.0`。
- Android 7723 仍待真机确认：创造栏四件是否出现、能否逐件穿上、贴图是否正确显示。

# 0.40.5 四圣兽穿戴层 / 昆古尼尔图标与投掷准心（2026-10-27）

- ABI 根因：反编译 x25.01.17 `ComponentClothing.CanWearClothing`，确认非空槽只接受 `incoming.Layer > current.Layer`；原玄武/白虎 Layer 4、朱雀 Layer 1 可被普通同层衣物拒绝，青龙因头部槽通常为空而单独可穿。四件统一为 `IsOuter=True, Layer=10`，并新增打包期四件数量/外层/层级守卫。
- 准心根因：原生 `SubsystemThrowableBlockBehavior.OnAim(InProgress)` 每帧调用 `ComponentAimingSights.ShowAimingSights`；0.40.0 为可靠性绕过 `OnAim` 后没有等价调用。现由 `UpdateThrowInput` 在 `PlayerInput.Aim` 有值时补回该显示请求，空 `OnAim`、0.15 秒最短蓄力、3.2 秒租约和包 244/245 均不变。
- HUD：删除两枚徽记的 `NamePlate`/`Caption` 和 21 单位 `NameBandHeight`；图标、就绪光、冷却数字、底部 3 单位能量条与触摸命中区保留。构建守卫拒绝技能名或旧铭牌控件回归。
- 环境：`scripts/Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'` exit 0；程序集 2.4.0.0、API 1.42、SC 2.4.10.6、net472 ABI 检查通过。
- 完整构建：`scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0；Gungnir **306**、Four Saints **29**、Stormhammer 671 及全部既有套件通过；17 XDB、资源复现、品牌与包结构校验通过；net472 Release 0 warning / 0 error。
- 产物：108 entries，SHA-256 `78ED809C55782309FC6D5C0192E57F02A43E20685AF45DAABEA0A347AFEEBE51`，版本 0.40.5。Android/7723 四件模型、触屏长按准心、连续投掷与双机均为`待验证`，未标记兼容。

# 0.40.4 四圣兽衣物加载空引用修复（2026-10-27）

- 目标 ABI：反编译 x25.01.17 `ClothingBlock.LoadClothingData/GetCreativeValues`，确认数据数组会扩到索引 203，而原实现会在 null 检查前求 `DisplayIndex` 排序键。
- 故障二分：删除 `FourSaints.clo` 时不报错；单独保留 200、201、202 或 203 均必现；索引 38 + 四圣兽纹理不报错，索引 200 + 原版 `IronHelmet` 纹理仍必现，排除单张 PNG、字段和 Cenozoic 冲突。
- 回归：新增稀疏序列测试，断言 null 项不会执行 selector 且非空项仍按 DisplayIndex 稳定排序；Four Saints 从 28 增至 29 项并通过。
- Release：全部既有规则套件、17 XDB、资源生成/结构检查、品牌契约与 net472 Release 通过，0 warning / 0 error；包 108 entries，SHA-256 `89A68B89BE3EF5A8ABA56BE57696187406BE180ABF8D2F0AD1EC3557554AC441`。
- 运行冒烟：同一台 x25.01.17 Windows 环境，修复前日志稳定出现 `Object reference not set to an instance of an object`；安装 0.40.4 后衣物加载完成、错误消失并进入 MainMenu。未冒充 Android 验证；真机世界进入、四件创造栏显示及与 Cenozoic ERA 并装仍待验证。

# 0.40.3 `.netmod` 品牌打包契约（2026-10-27）

- 契约内容写入 `docs/PACKAGING-RULES.md` 与 `AGENTS.md`：游戏内显示名固定「荒野探险家」（Wilderness Explorer，作者 zyan）；`SCIE-Port` 只作工作区目录名与内部标识，`PackageName`/`AssemblyName`/`RootNamespace` 恒为 `SCIEPort`，方块索引、衣物数据、GUID、网络包与存档逻辑不得随品牌改名；物品名禁止追加移植/预览状态后缀。
- 构建期新增两处校验：打包**前**读取 `modinfo.json` 与 `SCIEPort.csproj`，逐项比对显示名、作者、内部标识、版本一致性、简介中英名、署名文件存在与 CSV 名称；打包**后**从 `.netmod` 内重新解析 `modinfo.json` 再核一次 `Name`/`Author`/`PackageName`/`Version`，防止暂存阶段被改写。
- `modinfo.Description` 改为以「荒野探险家 / Wilderness Explorer ——」开篇，明确内部标识不变，再列版本要点。
- 守卫首次运行即抓到真实违规：`Watercraft.csv` 的 `AirshipBlock`/`RailBlock`/`TrainBlock`/`CarriageBlock` 四个显示名带有「（授权移植预览）」后缀，已按规则移除（存档按方块索引，改名不影响兼容）。
- 版本 0.40.3，无代码逻辑变更；Ecology 53、Gungnir 307、Stormhammer 671、Four Saints 28 及全部既有套件、17 XDB、net472 Release 0 warning / 0 error。
- 完整构建：包 3,498,377 bytes / 108 entries，SHA-256 `73BC0D92D8E162782D1750B562FF3DB8F21A8538CA6EE3303B1EF08DD97346D3`；包内 modinfo `Name=荒野探险家` / `Version=0.40.3` / `Author=zyan` / `PackageName=SCIEPort`；构建日志首行输出 `Brand contract: 荒野探险家 / Wilderness Explorer / author zyan / PackageName SCIEPort (internal)`。

# 0.40.2 关闭自然生物刷新以定位世界加载卡死（2026-10-27）

- 背景：0.40.1 修掉 `Int(0,16)` 越界后，真机仍报告卡在世界加载界面。自然生物刷新是**唯一**在区块生成期间运行的 Mod 代码，且长期标记为待验证，因此本轮先整体关闭它（`NaturalSpawnEnabled = false`），用于二分定位。
- ID 审计（用户怀疑四圣兽套装与其它 ID 重复）结论：**没有重复**。Block 静态 `Index` 去重后为 903–946、948、995–1000 共 51 个，与 CSV 51 行一一对应；`ClothingData` 200–203 远超原版衣物上限 37；17 份 XDB 的容器/模板 GUID 复用均为既有共享模板（`TwoSeatManager` 等），通过构建期校验；CSV 中 `DisplayOrder` 908/909 各重复一次，但该列只影响创造栏排序，不参与 `Block.BlockIndex` 赋值（索引来自类的 `public static int Index`，见 x25.01.17 `ModEntity.LoadDllLogic`）。
- 构建期「reserved ID checks」与 17 XDB 校验、Ecology 53、Gungnir 307、Stormhammer 671、Four Saints 28 及全部既有套件均通过；net472 Release 0 warning / 0 error。
- 包 3,498,409 bytes / 108 entries，SHA-256 `84E1254BD385B9C78F107AF22BD45E1C45F1A76D7F14BFE2D19F98D58FE01B27`；modinfo `0.40.2`、AssemblyVersion `0.40.2.0`。
- 这是定位用的过渡版本，不是最终形态：确认世界可进入后需重新开启自然刷新并继续真机验证。

# 0.40.1 新世界加载时自然生物刷新越界崩溃（2026-10-27）

- 根因：`Game.Random.Int(min, max)` 为**闭区间**，`Int(0, 16)` 约有 1/17 概率返回 16；x25.01.17 区块数组索引为 `y + x * 256 + z * 256 * 16` 与 `x + z * 16`，因此 `GetTopHeightFast(16, 15)` 读到 `Shafts[256]`、`GetCellValueFast(16, y, 15)` 读到 `Cells[65536 + y]`，抛 `IndexOutOfRangeException`。该代码只在**新生成区块**时执行，所以新世界必现、旧存档（区块已生成）不触发。
- 同类错误：生成概率用 `Int(0, 100)`，而 `ChanceMet` 只接受 0..99 的 roll；100 被判定为非法输入直接返回 false，约 1/101 概率静默不生成。
- 修复：坐标改用 `EcologyRules.LastChunkCellIndex`(15)、概率改用 `LastChanceRoll`(99)；`FindSurface`/`IsAir` 先 `ClampChunkCell` 再读，并对 y 做 1..254 限定与 try/catch；`HasNearbyLeaves` 复用 `IsInsideChunk`。
- 生成时机：区块钩子只做校验并入队，真正的 `SubsystemCreatureSpawn.SpawnCreature` 移到 `SubsystemUpdate`，等区块状态达到 `TerrainChunkState.InvalidLight` 后每帧最多生成 2 只；队列上限 32，按最旧淘汰。连续异常 5 次后本会话自动禁用刷新，探针异常日志限流 3 条，避免刷屏或拖死加载。
- 未改动：生物实体模板、生成概率/上限、生态位判定、方块 ID、网络包与存档结构。
- 验证：Ecology 53 项（原 47 + 新增 6 项坐标/概率域断言）、Gungnir 307 项、Stormhammer 671 项、Four Saints 28 项及全部既有套件通过；17 XDB 通过；net472 Release 0 warning / 0 error；构建脚本新增闭区间回归守卫（禁止 `Int(0, 16)`/`Int(0, 100)`，要求队列与状态门存在）。
- 完整构建：包 3,498,461 bytes / 108 entries，SHA-256 `3C4C4A721007F2B97C33D6CE2AE8DE761E4B5719A630D7DCCBED192D25833784`；modinfo `0.40.1`、AssemblyVersion `0.40.1.0`。
- 仍未在 Android 7723 实测：新世界加载、洞穴/海洋区块、连续探索数百万格后的稳定性与联机同步均为待验证。
# 0.40.0 昆古尼尔技能名铭牌 / 投枪可靠性 / 天降巨枪（2026-10-27）

- ABI 取证：x25.01.17 `ComponentPlayer.Update` 的瞄准门限为 `GameTime - m_lastActionTime > 1.4`，每次 Completed 都会写 `m_lastActionTime`；`InProgress` 返回 `true` 会立即 `Cancel` 并置 `m_isAimBlocked`。据此判定「投几次后无法投掷」来自引擎瞄准通路重新武装与锁定，而非伤害或相位数据。
- 实现：`Update` 直接采样 `PlayerInput.Aim` 自建蓄力时钟；`OnAim` 改为空实现；`Launch` 不再以相位为门（飞行中再次投掷=召回旧枪）；新增 `ThrowLease 3.2s` 看门狗；`MinThrowCharge 0.15s` 并同步 `CanCompleteThrow`。包 244/245 布局未改。
- HUD：技能名刻入徽记内部 21 单位铭牌带（`GungnirHudLayout.NameBandHeight`），`Visual` 恢复为 `size × size`，布局结果与既有四组分辨率断言完全一致；能量条上移到铭牌之上，冷却数字居中于图标区。
- 裁决：时间轴纯函数化为 `SpearHeight/SpearScaleFactor/SpearAlpha/SpearFalling`；1.4 秒伤害时点、9 秒生命周期、`SkyBlend/ImpactFlash` 未改。
- `SCIEPort.Gungnir.Tests`：**307 项通过**（原 150 + 新增 157），覆盖蓄力窗口、双端容差、飞行租约、铭牌尺寸、巨枪高度单调性/埋地高度/可见窗口/俯冲窗口与三档预算。
- 全部既有套件通过：Stormhammer 671、Four Saints 28、KellyPlants 11、ATV 35、Offroad 20、Watercraft 16、Helicopter 41、Tank、Ecology 47、Corn 26、Bamboo 25、Flax 29、Sunflower 33、Apple 49、VehicleActivation 22、PortableFortress 319；17 XDB `DATABASE VALIDATION PASSED`；net472 Release 0 warning / 0 error。
- 完整构建：`scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0。包 3,497,393 bytes / 108 entries，SHA-256 `1F7EAE1C5EB91D4D6F82302A748E81906313D836FC984C0C821910587787A0E1`；modinfo `0.40.0`、AssemblyVersion `0.40.0.0`。
- 构建新增源码守卫：`OnAim` 必须空实现、必须存在 `UpdateThrowInput` 与 `ThrowLease`、必须存在铭牌常量与铭牌子控件，防止回退到引擎瞄准通路。
- Windows 离线结果不能证明 Android 实际手感与观感；7723 真机触摸节流、连续投掷、巨枪帧率与双机联机仍为待验证。

# 0.39.0 四圣兽神装 V2 外观重构（2026-10-27）

- 目标 ABI：固定 x25.01.17 反编译确认衣物以完整 UV 合成到玩家皮肤同尺寸 RenderTarget、`PointClamp` 采样；内置人物/原生衣物均为 64×64。`ComponentOuterClothingModel` 逐帧复制人物 Head/Body/Leg1/Leg2 骨骼；第一人称空手只使用 inner clothed texture，outer clothing 不单独显示。
- 资源：四件 64×64 原生 UV 贴图、96×96 白虎 HUD 图标和 256×64 四符纹图集均由 `New-FourSaintsAssets.ps1` 原创生成；`Test-FourSaintsAssets.ps1` 对临时重生成结果逐文件 SHA-256 比较，并检查 PNG 尺寸、透明覆盖和材质色阶，全部通过。
- 视觉：青龙真实回血 0.8 秒、玄武有效免疫/减伤 0.55 秒（0.35 秒节流）、白虎现有五秒状态、朱雀现有一秒状态驱动骨骼跟随符纹。低/中/高最大 5/9/12 个符纹，32/48 米裁剪；没有改包245字段或任何能力数值。
- 四圣兽规则/布局/视觉预算：28 项断言通过。环境 ABI、Gungnir 150、Stormhammer 671 及全部既有离线套件通过；17 XDB 通过；net472 Release 0 warning / 0 error。
- 完整构建：`scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0。包 3,496,154 bytes / 108 entries，SHA-256 `66C7064C0E7759B7722DD3DF4E29EB73F3A80ED171CCE5288BED14C1E74241A9`；modinfo/AssemblyVersion `0.39.0`/`0.39.0.0`。
- 未进行 Windows 游戏进程、Android 7723 或双机联机实测；正背侧贴图、动作跟随、第一人称限制、实际帧率和主客机符纹均为待验证。未在缺少运行画面的情况下加入立体龙角/龟甲/膝甲/羽翼。详见 [V2 外观审查](FOUR-SAINTS-V2-ART-AUDIT.md)。

# 0.38.2 昆古尼尔物品格黑曜石/古金配色（2026-10-27）

- 昆古尼尔中心色范围为 RGB `(34～40, 37～43, 45～51)`，呼吸中点约 `#252830`；边框范围为 `(197～205, 153～161, 81～89)`，中点约 `#C99D55`。原周期保留，RGB 波动分别压低到 6/8；妙尔尼尔分支及槽位原色缓存、恢复、清理逻辑未改。
- 新增打包期源码守卫，要求黑曜石/古金公式存在并拒绝旧绿色通道公式回归。
- `Test-Environment.ps1` 通过；Gungnir 150 项、Stormhammer 671 项及完整构建中的全部既有离线套件通过；17 XDB 通过；net472 Release 编译 0 warning / 0 error。
- 完整隔离构建：`scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0。包 3,482,966 bytes / 107 entries，SHA-256 `2F7FE982607FFB76238374DB309E9DE309FB7A3E8BE2201C3D6D2104DA92CF3E`；modinfo/AssemblyVersion `0.38.2`/`0.38.2.0`。
- Windows 离线检查不能证明 Android 实际渲染观感；7723 真机背包/快捷栏亮度、呼吸幅度、换槽恢复仍为待验证。

# 0.38.1 四圣兽 V1.1 玄武严寒免疫（2026-10-27）

- x25.01.17 实际路径：`ComponentVitalStats.UpdateTemperature` 在体温≤0时以 `fName,25` 调用 `ComponentHealth.Injure(1f,...)`，体温<3时每10秒以 `fName,26` 调用 `Injure(0.05f,...)`；两者均进入现有 `OnCreatureInjure` 权威入口。过热为 `fName,35`，流感为独立 `ComponentFlu.fName,4`，均未加入免疫。
- 实现：玄武 ID 201 的现有溺水判断扩为三个精确相等原因；没有模糊文本匹配，没有修改 Temperature/Wetness/天气/季节，也没有改变衣物 200～203 或包 245 格式。
- 四圣兽离线套件扩为 25 条断言，增加严寒双路径、卸装装备门、非目标原因、青龙/白虎/朱雀常量回归；完整构建结果见本节最终包记录。
- 完整构建：环境 ABI、全部既有离线套件、17 XDB、net472 Release（0 warning / 0 error）和 107 条目包通过。包 3,482,940 bytes，SHA-256 `D1E1F8E6393740C9DE46F72172650A89CDF9AF74054C8A28BD90EB181325FED3`；modinfo/AssemblyVersion `0.38.1`/`0.38.1.0`。
- Android 7723 雪地穿脱、湿身降温、流感保留及主客机权威行为仍为待验证。

# 0.38.0 四圣兽神装 V1（2026-10-27）

- ABI 取证：目标 `ComponentHealth` 为 1.0=10 点、原生 `Heal` 与生命条均硬限 1.0；衣物块 203 的数据号为 8 位，原版最高 37。本模块用衣物数据 200～203 和包 245。
- 四圣兽离线套件：玄武减伤边界、白虎 1.2/2.0 攻频与一次 1.5 倍伤害、妙尔尼尔乘法组合、+1 格跳高公式、1280×720/1920×1080/1.35 UI 缩放布局全部通过。
- 完整构建：`scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0；全部既有套件、17 XDB、net472 Release 与新增衣物/纹理/包内容通过。
- 包：3,482,760 bytes / 107 entries，SHA-256 `56F9690086BD2B9988B41C0F68221CDF32233ED4CC6BA2AF8BB49AD32AC7FA05`；modinfo/AssemblyVersion `0.38.0`/`0.38.0.0`。
- Android 7723、真机触控、伤害路径和双机联机均为待验证；没有把离线结果标记为真机成功。详见 [四圣兽 V1 审查](FOUR-SAINTS-V1-AUDIT.md)。

## 0.37.0 双神器操作与强化（2026-10-27）

- ABI 取证：x25.01.17 `ComponentPlayer` 明确在 `AimState.InProgress` 收到 `true` 时取消瞄准；原生投掷物返回模式已逐分支比对。
- Gungnir：150 项通过；新增 8/50 秒冷却、0.4 秒二段间隔和长按不消费输入断言。既有 1280×720、1920×1080、1.25×/1.5× UI 布局均无 Look/快捷栏碰撞。
- Stormhammer：671 项通过；新增移动 ×1.20、攻击频率 ×1.10、0.66→0.60 秒门限及时间戳调整断言。
- 完整构建：环境/ABI、资源/模型、全部既有离线套件、16 XDB、net472 Release 和打包均通过。
- 包：3,469,440 bytes / 100 entries，SHA-256 `A99251BCC465BED727EE8D4E53AA4DAA076AED5FE47953088DE58A05A412D494`；modinfo/AssemblyVersion `0.37.0`/`0.37.0.0`。
- 未启动 Android 或双客户端；真机触控、数字颜色、属性手感和联机权威结果均为待验证。

## 0.35.0 昆古尼尔 V5.2（2026-10-27）

- 环境/资源：固定 x25.01.17 哈希/API/net472 检查通过；真实 Engine 导入 Gungnir 1 bone / 41 meshes / 1176 triangles，透明图集/UV/音频/CSV 通过。
- Gungnir：146 项通过，覆盖九秒生命周期、7–9 秒平滑恢复、减少闪光、雷暴+神王天空并存、到期/断线/死亡清理、三档预算及可靠投枪三态。
- Stormhammer：单独运行 667 项通过；其伤害、技能和雷暴状态未修改。
- 完整回归：构建脚本内全部既有套件通过；16 XDB 通过；net472 Release 0 warning / 0 error。
- 打包：3,468,275 bytes / 100 entries，SHA-256 `F82C8F4309BD412FB6A0866B35ED72346ECABE293FFCEA2BD12CAE1A95B20A94`；modinfo `0.35.0`，AssemblyVersion `0.35.0.0`。
- Windows 游戏、Android 7723、白天/夜晚/雨天观感、普通客户端投枪与双神器并发仍为待验证。

## 0.34.0 主线合并复验（2026-10-27）

- 合并范围：保留昆古尼尔 V5.1/V5.1b、妙尔尼尔 V6/展示反馈，以及该功能分支历史中的便携堡垒美术更新；唯一文本冲突 `modinfo.json` 已合并为共同描述。
- 规则测试：Gungnir 130 项、Stormhammer 667 项、Portable Fortress 319 项通过；构建脚本中的其余既有离线套件全部通过。
- 环境/构建：固定 `E:\SCNET\SCNETx25.01.17` 哈希与 ABI 检查通过；16 XDB `DATABASE VALIDATION PASSED`；net472 Release 0 warning / 0 error。
- 合并包：`SCIEPort.netmod` 3,465,578 bytes / 100 entries，SHA-256 `40C79967AE3FEEFF3785F4036BC934F53030BA88A8FB006E582AA944A9C70969`；modinfo `0.34.0`，AssemblyVersion `0.34.0.0`。
- Windows 游戏运行、Android 7723 和双机联机仍为待验证；本次复验没有启动游戏或连接设备。

## 0.34.0（2026-10-26）

- 15 组离线套件全绿（Stormhammer 667）；net472 Release 0 error 0 warning；15 XDB PASS。
- 包：3,021,714 B / 92 条目，SHA-256 `C6DDD1462E0D8B596D149EF05430A976365199F05B85C89427C5367A63526502`，modinfo 0.34.0。
- 构建期间修了两个守卫自身的问题：V3.2 战斗常量表仍要求 12f（V6 已改 8f）；新守卫块引用了后文才定义的 `$awakenedBehavior`（改为块内自读）。
- 真机观感待验证。
## 0.33.0 雷神之锤·妙尔尼尔 V6（2026-10-26）

- 环境：已确认。`Test-Environment.ps1` exit 0：三程序集 SHA-256 与 x25.01.17 一致，API 1.42 / SC 2.4.10.6 / net472。
- 离线规则：已确认。`tests/SCIEPort.Stormhammer.Tests` **667 断言**通过（V5 为 580）。新增覆盖重雷层：数量、时间排序、窗口边界、距离带 8–18、锥角 ±34°、`Great` 标记、同 cast id 逐位复现、不同 cast id 改变节奏、零数量与空窗口返回空、天幕落雷不得被标记为 `Great`。
- 编译：已确认。net472 Release **0 警告 / 0 错误**。
- 模型契约：已确认。`Models/StormhammerAwakened.dae` 条目已从 `Build-NetMod.ps1` 删除（该文件不再有加载点）；`ThunderSpear.dae` 契约保留。
- 数据库：已确认。`DATABASE VALIDATION PASSED`，两个 Stormhammer XDB 均通过父级/内部 GUID 校验。
- 构建守卫新增：`JudgmentCooldown = 8f`、`MainStrikeTime = 0.28f`、`BuildGreatBoltSchedule`（规则层与视觉层）存在、重雷层由 `state.MainSpawned` 门控、觉醒块必须加载 `Models/Stormhammer`、`DriveCorona` / `GetScene` 存在、HUD 不得含技能名与描边、CSV 中文名正确。
- 打包：已确认。`artifacts/SCIEPort.netmod` **3,020,616 字节 / 92 条目**，SHA-256 `A5CCED971D76F30B3132A66AF8913DD2127B6AA62A15FE19B786E2AEA45D0142`，modinfo `0.33.0`；包内已不含 `Models/StormhammerAwakened.dae`。
- Windows 游戏运行：待验证。未启动游戏。
- Android 7723：待验证。未真机运行：锤体光环、电弧密度、低画质帧率、0.28 s 落雷手感、重雷负载、HUD 精简后的可读性。
- 联机：待验证。未做双设备测试。
## 0.32.0 便携堡垒美术重构与入口修复（2026-10-26）

- 环境：已确认。`Test-Environment.ps1` exit 0：三程序集 SHA-256 与 x25.01.17 一致，API 1.42 / SC 2.4.10.6 / net472，260 个原生方块常量、最大 ID 263。
- 资产生成：已确认。`python scripts/New-PortableFortressArt.py` → 387 部件 / 11 网格 / 13470 三角面；图集 1024×1024（16 区）、`FortressGlass.png` 与 `FortressGlow.png` 各 64×64（含真实半透明像素）。
- 模型导入：已确认（目标程序集）。`Test-PortableFortressModel.ps1 -GameDir E:\SCNET\SCNETx25.01.17` 打印 `PASS`；真实 `Engine.Media.ModelData.Load(Stream)` 得 1 骨骼 / 11 网格 / 13470 三角面；包围盒 X `-5.5..5.5`、Y `0..9`、Z `-6.5..6.5`。
- 离线规则：已确认。`tests/SCIEPort.PortableFortress.Tests` **319 断言**通过，其中入口相关新增：地板代理不得越过 `DoorInnerZ`、最后一级踏面与 `DeckTop` 齐平、玻璃代理存在且厚度 ≤ 0.09、入口条带目标高度为 0.36 且限门宽、抬高后不再返回目标。
- 编译：已确认。net472 Release 0 error / 0 warning。
- 构建守卫新增：图集尺寸/不透明度/颜色数、玻璃与暖光贴图透明度、`StairRise=0.435`、`DoorInnerZ=6.20`、`FortressZone.Glazing`、`EntrySillMaxZ=RearFaceZ`、`MaxRiseSpeed=4.5`、`DoorHalfClearanceX`、`BlendState.AlphaBlend`、`DepthStencilState.DepthRead`、诊断开关存在、`EmissionColor` 存在。
- Windows 游戏运行：待验证。未启动游戏。
- Android 7723：待验证。未真机运行：入口无需跳跃、外观材质、玻璃可读性、夜间可读性、楼梯与竖井手感、帧耗时、存读档。
- 联机：待验证。未做双设备测试。
- 预览：`docs/portable-fortress/previews/` 共 7 张，由生成器软件渲染产出（非游戏截图）。
- 打包：已确认。`artifacts/SCIEPort.netmod` **3,047,028 字节 / 93 条目**，SHA-256 `45C82E53CA318EECF3909B6315AA4024161D2AA54CB0F9EA648733DE280C19A0`，modinfo `0.32.0`；包内含 `PortableFortress.csv`、`PortableFortress.xdb`、`PortableFortress.dae`、`FortressCore.dae`、`PortableFortress.png`、`FortressGlass.png`、`FortressGlow.png`、`FortressCore.png`。


## 0.34.0 昆古尼尔 V5.1 / V5.1b（2026-10-27）

- 环境/ABI：固定 `E:\SCNET\SCNETx25.01.17` 哈希、版本 2.4.0.0、API 1.42、SC 2.4.10.6、net472 与保留 ID 检查通过。
- HUD/视觉规则：Gungnir 130 项通过；1280×720、1920×1080、1.25×/1.5× UI 与左手镜像均无 Look/快捷栏碰撞。新增低/中/高拖尾、螺旋、符文、环预算和提示生命周期断言。
- 资源：脚本可复现；真实 Engine 导入 1 bone / 41 meshes / 1176 triangles；透明技能图、8 字形透明符文图集、UV/音频/CSV 检查通过。
- 完整回归：`Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0；全部既有规则套件、16 XDB 通过；net472 0 warning / 0 error。
- 打包：3,094,805 bytes / 99 entries，SHA-256 `CE23FA8C6933E1953D60DF7BD3009BFF157E6A76389E76533A9E7620B141B447`；modinfo `0.34.0`，AssemblyVersion `0.34.0.0`。
- Android 7723、真机多点触控/截图/帧率、主机与普通客户端演出仍为待验证；详见 `docs/GUNGNIR-V5.1-AUDIT.md`。

## 0.33.0 昆古尼尔 HUD / 符文演出重构（2026-10-27）

- ABI/原生布局：`Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'` exit 0；固定 Windows x25.01.17、API 1.42、SC 2.4.10.6、net472。只读取证真实 `GameWidget.xml` 与 `ComponentGui/Widget/ComponentInput`，确认 Look 160×160 逻辑容器、左右手镜像、GlobalBounds/ScreenToWidget 以及 ViewWidget 攻击输入链。
- HUD/规则：Gungnir **105** 项通过。日志坐标：1280×720 → 神佑 `(962,609.3,72,72)`、裁决 `(1022,513.3,88,88)`；1920×1080 → `(1602,969.3,72,72)` / `(1662,873.3,88,88)`；1.25× UI（1024×576 逻辑）→ `(706,422,72,72)` / `(766,326,88,88)`；1.5× UI（1280×720 逻辑）同首组。四组 Look/快捷栏重叠均 false，左手镜像断言通过。此为离线逻辑检查，不是 Android 截图。
- 资源：`New-GungnirAssets.py` 可复现；`Test-GungnirAssets.ps1` 用真实 Engine 导入 1 bone / 41 meshes / 1176 triangles，并通过透明 512×256 技能图、透明 1024×256 八字形图集、UV/CSV/音频存在性检查。
- 完整回归：`Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0；Kelly、ATV、越野车、水上载具、直升机、坦克、生态、作物、激活、堡垒与 Gungnir 测试全绿；16 XDB `DATABASE VALIDATION PASSED`；net472 0 warning / 0 error。
- 打包：`SCIEPort.netmod` **3,091,265 bytes / 99 entries**，SHA-256 `B451A23802425F83B68B53C7B1E0DE09C6A69FE965B55A8874FB9C7F86295830`；modinfo `0.33.0`，AssemblyVersion `0.33.0.0`。
- Windows 游戏内 / Android 7723 / 双机联机：待验证。本轮未启动游戏、未连接设备，不将离线结果写成真机兼容。截图、触控、性能、清理与联机清单见 `docs/GUNGNIR-HUD-VFX-0.33-AUDIT.md`。

## 0.32.0 合并候选（苍穹之怒 V5.0 + 昆古尼尔 V4，2026-10-27）

- 环境/ABI：已确认。执行 `scripts/Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'`，程序集 `2.4.0.0`、API `1.42`、SC `2.4.10.6`、目标框架 `.NET Framework 4.7.2` 与保留 ID 检查通过。
- 规则测试：已确认。昆古尼尔 **88/88**、苍穹之怒 V5 **580/580**；完整构建中 Kelly、ATV、越野车、水上载具、直升机、坦克、生态、作物、载具激活与移动堡垒等既有离线套件全部通过。
- Release / 数据库 / 包：已确认。执行 `scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0；net472 编译通过，16 份 XDB 验证通过；`.netmod` **3,009,161 字节 / 98 条目**，SHA-256 `12830CC3B0D43D77582B96DA720E727703DE627595B5E43BCF3B66760C9CF5B8`；modinfo `0.32.0`，DLL AssemblyVersion `0.32.0.0`。
- Android 7723 / 联机：待验证。本轮未执行真机触屏、帧率或双机同步测试，不据此标记兼容。

## 0.31.0 苍穹之怒 V5.0「雷神降世」（2026-10-26）

- 状态机：已确认。`ActivateThunderGod` 在 `StartUltimate` 内授予 12 s 状态并按实体 id 覆盖（不累加）；`UpdateThunderGod` 每帧校验 `IsAddedToProject / Health>0 / IsEquipped`，到期或失效即广播 `ThunderGodEnd`；`Dispose` 清空 `m_thunderGod / m_pendingJudgment` 与视觉状态。
- 伤害通道：已确认。`DealElementalPower(base, multiplier)` 与 `DealAttackPower(base, multiplier = 1)` 为唯一入口；普攻雷电与雷霆万钧传 `ThunderGodPowerMultiplier`，物理 / 反伤 / 主雷 / 余震传 `1f`。`DiagnosticDamage` 改为输出 `base / x / final / health before->after`。
- 冷却：已确认。仅刷新雷霆万钧（`SetCooldown(id, ThunderousJudgment, 0f)`）并广播 `Accepted(Value=0)`；大招自身 55 s 不变。
- 视觉：已确认（源码）。超载电弧间隔 0.42×、芯 0.13 / 辉光 0.36、双条跨身电弧；0.42 s 足迹雷纹；锤头 `IsOverchargedNear` 2.5 格检测 → 白蓝高亮 ×1.45；首次雷霆万钧 `Step=1` 触发 14 条 / 芯 0.70 / 辉光 1.95 / 额外 10.5 格符文；主雷芯 2.45 / 辉光 5.6 / 分叉 7 / 寿命 1.05 s + 两圈纯视觉冲击波环。
- 天幕：已确认（580 断言）。五段密度 1.15–11.60 s，高画质 145 道（27 近 + 118 远），中/低 ×0.62/×0.34；断言覆盖总数、排序、窗口边界、高潮 > 屏息×4、长尾跨过 10.5 s、确定性、`DueStrikes` 跨阶段计数、null/空 phases 容错。
- 天地异变：已确认（源码）。`StormReleaseTime = 12.0f` + 1.6 s 淡出尾；`GetStormBlend` 仅 `LocalCaster`；`GetFlash` 受 `ReducedFlashes` 压制。
- 新增构建守卫：已确认。6 条 V5 守卫（12 s / ×2 / 只刷雷霆万钧 CD / 物理 x1 / 反伤 x1 / 主雷与余震不得引用倍率 / 天幕与超载与 HUD 存在）。
- 全量回归：已确认。Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / Helicopter 41 / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 / Apple 49 / VehicleActivation 22 / PortableFortress 291 / **Skywrath V5 580**。
- 编译/数据库：已确认。net472 Release **0 warning / 0 error**；15 个 XDB `DATABASE VALIDATION PASSED`。
- 打包：已确认。`artifacts/SCIEPort.netmod` **2,650,795 字节 / 91 条目**，SHA-256 `B3C5FFBC508F343A800ACF4E9A4E2AF5E3DCECCDD0175420E07AF9390593F3F5`；modinfo `0.31.0`。
- Windows 游戏运行：待验证。未启动游戏。
- Android 7723：待验证。强势期手感、超载密度、HUD 计时、低画质帧率均未执行。
- 双机联机：待验证。旁观者天空、主雷同步、两端伤害一致性均未执行。
- 伤害实测：未验证。仅静态日志格式与离线数值表已确认，未在真机观察 `health before->after`。

## 0.30.0 苍穹之怒 V4.0（2026-10-26）

- 审计：已确认。定位旧版"蓝色光团"根因为 `StormhammerParticleSystem.CreateArc`（18–44 个 0.035–0.075 相机朝向粒子）与 `EmitSkyBolt` 同源粒子弧；并逐项取证 `SubsystemDrawing`/`IDrawable`/`TexturedBatch3D.QueueQuad`/`BlendState.Additive`/`DepthStencilState.DepthRead`/`RasterizerState.CullNone`/`SubsystemSky.CalculateFog`/`ComponentBody.ApplyShaking`/`SubsystemAudio.PlaySound`。
- 几何：已确认。新增 `LightningRules`（相干值噪声路径、端点锚定、xorshift32 确定性、寿命/宽度/伤害/天幕调度）与 `LightningScene`（48 条池化、芯+辉光双层带、主雷交叉面、角宽下限、雾融合、符文、爆闪、每帧四边形预算）。
- 离线规则：已确认。`tests/SCIEPort.Stormhammer.Tests` **277 断言**通过：路径端点/连续性/位移上限/同 seed 复现/异 seed 变化、寿命曲线、宽度收细、两张伤害表边界、天幕数量与分带范围与排序与 `DueStrikes` 跳过语义。
- 资源：已确认。`LightningBeam.png`(128×16)、`LightningRune.png`(256×256)、`Strike.wav`(1.65 s)、`Rumble.wav`(3.30 s)，均可由 `scripts/New-StormhammerV4Assets.py` 重建；构建脚本校验贴图尺寸与 RIFF/WAVE 头。
- 新增构建守卫：已确认。拦截 `UltimateTarget` 与 `EmitSkyBolt` 回潮，强制 `QueueRibbon`/`LightningRune`/`BuildStormSchedule`/`UpdatePendingJudgment`/`LightningRules.TribulationDamage` 存在。
- 全量回归：已确认。Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / Helicopter 41 / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 / Apple 49 / VehicleActivation 22 / PortableFortress 291 / **Skywrath V4 277** 全部 exit 0。
- 编译/数据库：已确认。net472 Release **0 warning / 0 error**；15 个 XDB `DATABASE VALIDATION PASSED`。
- 打包：已确认。`artifacts/SCIEPort.netmod` **2,648,230 字节 / 91 条目**，SHA-256 `D2EE8300C12BC21DC69A5EBC0D5516B2EC8B0ADE146D738CC18B1A21CEDA3BFA`；modinfo `0.30.0`。
- Windows 游戏运行：待验证。未启动游戏，未观察实际渲染。
- Android 7723：待验证。主雷宽度/亮度、天幕密度与帧率、爆闪舒适度、镜头抖动、触屏 HUD 均未真机执行。
- 双机联机：待验证。主雷同步、旁观者天空不受染色、天幕不外泄、余震不重复结算均未实测。

## 0.29.0 便携堡垒（2026-10-26）

- 环境：已确认。`Test-Environment.ps1` exit 0：三程序集 SHA-256 与 x25.01.17 公开包一致，API 1.42 / SC 2.4.10.6 / net472，260 个原生方块常量最大 ID 263。
- 模型：已确认（目标导入）。`scripts/New-PortableFortressModel.ps1` 重新生成 `Assets/Models/PortableFortress.dae`（11 网格 / 1248 三角面 / 104 部件）；`scripts/Test-PortableFortressModel.ps1` 打印 `PASS`，真实 `Engine.Media.ModelData.Load(Stream)` 得到 1 骨骼 / 11 网格，包围盒 11 × 13 × 9。
- 资产：已确认。`scripts/New-PortableFortressAssets.ps1` 生成 `FortressCore.dae`（14 部件）与 `PortableFortress.png` / `FortressCore.png`。
- 离线规则：已确认。`tests/SCIEPort.PortableFortress.Tests` **291 断言**通过，覆盖：代理数量与尺寸上限、代理不越出外壳、地板顶面恒为 0.36、门洞/观察窗/楼梯井/舱口/屋顶通道不被封死、四向旋转群律、143 格占地唯一、锚点七格偏移、预检七种拒绝、体素重叠与安全边距、楼梯与竖井目标高度、抬升速率与跳跃豁免、回收门控与事务限额。
- 全量回归：已确认。Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / Helicopter 41 / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 / Apple 49 / VehicleActivation 22 / **PortableFortress 291** 全部 exit 0。
- 编译/数据库：已确认。net472 Release **0 warning/0 error**；15 个 XDB `DATABASE VALIDATION PASSED`。首轮校验曾报两处真实缺陷并已修正：三个目录未复用原版 GUID；`SimpleModel` 的 `InheritanceParent` 误写为 `...ecb5a2b7baf4`（正确为 `...ecb5a2a7baf4`）。
- 新增构建守卫：已确认。构建脚本校验三个方块行的分类/碰撞/可放置标志、类名在全仓 CSV 中唯一、944–946 编号未漂移、`FloorTop = 0.36`、`MaxSegmentHalfDiagonal = 4`、地形容量 4 格、`WorkType.Client` 拒绝、预检先于事务创建。
- 打包：已确认。`artifacts/SCIEPort.netmod` 为 **2,323,919 字节 / 87 条目**，SHA-256 `89FCCE29A77224F98D915D3D645DF6BEDBA3D80903964296DF008CA54C4159CB`；包内含 `PortableFortress.csv`、`PortableFortress.xdb`、`PortableFortress.dae`、`FortressCore.dae`、`PortableFortress.png`、`FortressCore.png`；modinfo Version=`0.29.0`。
- Windows 游戏运行：待验证。未启动游戏。
- Android 7723：待验证。展开、进门、走楼梯、上屋顶、存读档、帧耗时均未真机执行。
- 联机：待验证。未做双设备测试。
## 0.27.1 直升机 HUD「点上按钮不能起飞」热修复（2026-10-25）

- 真机现象：Android 7723 上点击上升按钮无法起飞。用户能看到并点击按钮，说明附加与授权门（`authorizedPilot`）均通过，问题在按钮命中定位。
- 根因（反编译实证 x25.01.17）：`ComponentPlayer.GuiWidget => PlayerData.GameWidget.GuiWidget`，而 `GameWidget.GuiWidget` 以 `Children.Find<ContainerWidget>("Gui")` 取得——它是**普通 `ContainerWidget`**（同文件里 `ControlsContainer` 才用 `Find<CanvasWidget>` 取得，对照可证）。`CanvasWidget.SetPosition(widget,pos)` 的实现是 `(widget.ParentWidget as CanvasWidget)?.SetWidgetPosition(...)`：父节点非 Canvas 时该转换为 null，`?.` 使调用**静默空操作**。于是 `m_root`/`m_hit` 的绝对定位全部失效，四个控件（两根视觉根 + 两个命中面）按默认 `WidgetAlignment.Near` 全部堆叠到左上角原点；命中反编译确认 `HitTestGlobal`/`UpdateWidgetsHierarchy` 对子节点**逆序**遍历（最后加入者最上层），而加入顺序为 ascent.Root→descent.Root→ascent.Hit→descent.Hit，故最上层的命中面是 **descent.Hit（下降）**，点「上」永远命中不到 ascent。另确认 `WidgetInput.UpdateInputFromTouch` 在 `Pressed/Moved` 时**会**写入 `Press`（受输入宿主 `Widget.HitTest` 全屏守卫），`ClickableWidget.Update` 依赖 `input.Press.HasValue && HitTestGlobal(Press)==this`——即触摸通道本身工作正常，先前「触摸不写 Press」的假设被推翻，真因是定位。
- 修复：在 `HelicopterFlightHud` 内新增自持有的**全屏 `CanvasWidget m_layer`**（`HorizontalAlignment/VerticalAlignment=Stretch` 撑满 GUI，`IsHitTestVisible=false` 使按钮以外的触摸仍穿透到原生摇杆/视角/快捷栏），将两个按钮的 `Root` 与 `Hit` 改为挂到 `m_layer` 下，再把 `m_layer` 挂到宿主 `GuiWidget`。父节点变为真 Canvas 后 `SetPosition` 生效，按钮落到右下计算坐标，上升命中面不再被下降遮挡。附带：`Refresh` 优先用 `m_layer.ActualSize`（回退宿主尺寸）并在尺寸未测量（≤0）时跳过布局，避免首帧退化坐标；`Detach`/`FlightButton.Dispose` 改为从 `m_layer` 摘除且**不再销毁可复用控件实例**，杜绝换驾驶员重挂载时复用已释放控件。
- 回归守卫：`Build-NetMod.ps1` 新增源码断言，要求 `private readonly CanvasWidget m_layer = new CanvasWidget()`、`m_layer.AddChildren(m_ascent.Hit)`、`m_layer.AddChildren(m_descent.Hit)`、`container.AddChildren(m_layer)` 均在 `HelicopterFlightHud.cs` 中存在，缺失即构建失败，防止定位图层被再次改回而静默回归。
- 规则单测：已确认。`SCIEPort.AirVehicles.Tests` 直升机 **73 断言**全绿（纯逻辑未改），exit 0。
- 全量回归：已确认。环境 ABI + Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / Helicopter 73 / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 / Apple 49 / VehicleActivation 22 全绿。
- Release/数据库/编译：已确认。`Build-WithPinnedSdk.ps1 -GameDir 'D:\SC' -Configuration Release`，本机 9.0.300 SDK（net8 测试 Major roll-forward），net472 主工程 **0 warning / 0 error**（`SCIEPort -> artifacts\build\SCIEPort.dll`），12 个 XDB `DATABASE VALIDATION PASSED`。
- 打包：已确认。`artifacts/SCIEPort.netmod` **521,782 字节 / 65 条目**，本次交付 SHA-256 `15BF222634C8C20F04267B31D009BAE7036426334136AD859FEEA9359B34DE45`（含 `Assets/Textures/HeliArrow.png`，modinfo=`0.27.1`，DLL Assembly/FileVersion=`0.27.1.0`）；`.netmod` 的 SHA 每次构建都会变（zip 条目存文件 mtime），字节数与条目数稳定，故以「提交后重建」的包为准。
- Android 7723 真机：**待验证**。本次为定位链路修复，未在真机复测——上升按钮是否可点并按住持续爬升、下降按钮俯冲、双按归悬停、按钮出现在右下且不遮挡摇杆/快捷栏、按钮以外区域触摸穿透正常、`ImageWidget.RotateAngle` 箭镞朝向、换驾驶员/下机/断线后无残留或幽灵按压、多分辨率/横屏/UIScale 安全区，均需真机执行后方可判定；未通过前一律不声称修复成功。
- Windows 游戏运行 / 两台真实客户端联机：**待验证**，同上。

## 0.27.0 双人直升机移动端飞行控制 HUD（2026-10-25）

- 来源审查：已确认（反射实证）。控件类型全部在 `Game.*`（`Survivalcraft.exe`）而非 `Engine.Widgets.*`；逐一确认 `Widget.DesiredSize/ActualSize/Margin/IsVisible/IsHitTestVisible`、`WidgetAlignment{Near/Center/Far/Stretch}`、`ContainerWidget.AddChildren/RemoveChildren/ClearChildren`、`CanvasWidget.SetPosition(Widget,Vector2)` 为静态、`ClickableWidget.IsPressed{get;set}`（持续按压+多点触摸原生通道）、`BevelledRectangleWidget`（程序化圆角半透明）、`ImageWidget.RotateAngle`+`Subtexture(Texture2D,Vector2,Vector2)`、`ComponentGui.ControlsContainerWidget`、`ComponentPlayer.GuiWidget`（本身即 ContainerWidget）、`SettingsManager.UIScale`（公开静态 Single）、`ButtonWidget` 无公开构造函数。`ContentManager.Get<Texture2D>` 沿用 HelicopterBlock 既有范式。
- 分层实现：纯逻辑 `HelicopterControlSurface`（意图仲裁/可见性/响应式布局，零引擎依赖）；控件 `HelicopterFlightHud`（CanvasWidget 根 + BevelledRectangleWidget 面板 + ImageWidget 箭镞 + ClickableWidget 命中，一次构建、仅在几何变化时重排、全程 try/catch 回退）；接入 `ComponentHelicopterDrive`（本地授权驾驶位 Attach/Refresh/读键，与视角/跳跃/潜行经 `ResolveIntent` 合并入既有物理，Dispose/下机/断线 Detach）。
- 规则单测：已确认。`SCIEPort.AirVehicles.Tests` 由 44 增至 **73 断言**（新增 29 条 HUD 意图/可见性/布局断言：双按对冲归 Hover、按键优先于视角、乘客/远端/销毁隐藏、尺寸 Min96/Max190 夹取、上升居下降之上、间隙与右下边距、右侧避开左摇杆、UIScale 零值兜底与下限）；exit 0。
- 全量回归：已确认。环境 ABI + Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / Helicopter 73 / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 / Apple 49 / VehicleActivation 22 全绿。
- 打包守卫：已确认。`Build-NetMod.ps1` 加入 `Assets/Textures/HeliArrow.png` 必需条目，以及三个 HUD 源文件存在性与源码字符串断言（意图枚举/ResolveIntent/ComputeLayout；组合控件/`m_hit.IsPressed`/`Textures/HeliArrow`/异常回退；驱动 Attach/Refresh/IsClimb/IsDive/ResolveIntent/Detach），任一缺失构建即失败。
- Release/数据库：已确认。`Build-WithPinnedSdk.ps1 -GameDir 'D:\SC' -Configuration Release`，本机 9.0.300 SDK（net8 测试 Major roll-forward），net472 主工程 **0 warning/0 error**（首轮 3 处编译错误已修：GuiWidget 容器类型、静态 SetPosition、缺 XML 注释与 cref 解析），12 个 XDB `DATABASE VALIDATION PASSED`。
- 素材：已确认（文件）。`Assets/Textures/HeliArrow.png` 为透明底 64×64 白色上指箭镞（System.Drawing 绘制），下降键经 `ImageWidget.RotateAngle=π` 复用同图。
- 打包：已确认。`artifacts/SCIEPort.netmod` 为 **521,449 字节 / 65 条目**，SHA-256 `2CEEAA02429B5A7747E212999EDBB7065C8F7CB18244995EF982356EB60A8E80`；包内含新增 `Assets/Textures/HeliArrow.png`，modinfo=`0.27.0`，DLL AssemblyVersion/FileVersion=`0.27.0.0`。
- Windows 游戏运行：待验证。未启动游戏，不能声称 HUD 渲染、按住升降、悬停手感、原生 UI 还原或保存重载通过。
- Android 7723：待验证。控件层是否真正附加到驾驶位 `ControlsContainerWidget`、圆角半透明与箭镞朝向、`ClickableWidget.IsPressed` 持续按压与双手多点触摸、`ImageWidget.RotateAngle` 是否绕中心、不同分辨率/横屏/UIScale 边距安全区、与快捷栏/菜单是否重叠，均未真机执行；若不可用将按 try/catch 回退到视角升降通道。
- 两台真实客户端：待验证。仅授权驾驶员出按键且可操控、乘客隐藏且不可控、垂直输入经主机校验并随既有一元位置包同步、切换驾驶员清除旧输入无抖动/重复、远端表现，均未执行。

## 0.26.0 双人直升机 V0.4（2026-10-25）

- 前置环境：直接运行 `Test-Environment.ps1` 首先因机器遗留 `SCNET_GAME_DIR=E:\...`（该盘不存在）失败；显式使用 `-GameDir 'D:\SC'` 后发现 PowerShell 7 的 byte-array Assembly load 无法解析同目录 Engine 依赖，脚本改为对已完成哈希校验的绝对路径使用 `Assembly.LoadFrom`。修正后环境检查 exit 0。
- ABI：已确认。固定三程序集哈希、API 1.42、SC 2.4.10.6、net472、260 个原生方块常量继续通过；新增反射确认 `SubsystemAudio.CreateSound/CalculateListenerDistance/CalculateVolume` 及 `Sound` 的状态、音量、音调、循环、Stop/Dispose 生命周期。
- 规则：已确认。`SCIEPort.AirVehicles.Tests` 从 28 增至 **41 断言**，新增四状态、正负/多圈角回绕、最短 yaw 差、前后俯仰符号、侧倾限幅、阻尼和 rotor blur 阈值；exit 0。
- 全量回归：已确认。Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / Helicopter 41 / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 / Apple 49 / VehicleActivation 22 全绿。
- Release/数据库：已确认。命令为 `$env:PATH='C:\Users\85196\AppData\Local\Microsoft\dotnet;'+$env:PATH; $env:DOTNET_ROLL_FORWARD='Major'; .\SCIE-Port\scripts\Build-NetMod.ps1 -GameDir 'D:\SC' -Configuration Release`；使用本机 9.0.300 SDK（测试目标 net8 以 Major roll-forward 运行），net472 主工程 **0 warning/0 error**，12 个 XDB `DATABASE VALIDATION PASSED`。
- 模型：已确认。`Helicopter.dae` 为 758 triangles；目标 `Engine.Media.ModelData.Load` 实际导入 **6 bones/5 meshes**，骨骼和枢轴名全部通过构建守卫。96×16 PNG 为全不透明十二色。静态正交/斜视诊断图用于检查轮廓与部件位置，但不计作游戏渲染通过。
- 音频：已确认（文件/目标解码）。`SCIEPortHelicopterLoop.wav` SHA-256 `842D8FF3D950813E85A6F5CD2E3C0639EA69070CA01766AD47184BEFD309B8EC`；真实目标 `SoundData.Load(Stream)` 解码为 1 channel / 22050 Hz / 22050 samples。Android OpenAL 播放未执行。
- 打包：已确认。`artifacts/SCIEPort.netmod` 为 **520,065 字节 / 64 条目**，SHA-256 `23060B72D8D959265E32B8F3A9A86C73F6977CE4201575FDD7CE1276D5177DD1`；包内含新增 WAV，modinfo=`0.26.0`，DLL AssemblyVersion/FileVersion=`0.26.0.0`。
- Windows 游戏运行：待验证。未启动游戏，不能声称创造栏、世界渲染、声音、飞行或保存重载通过。
- Android 7723：待验证。模型/贴图/旋翼/姿态/触屏飞行/声音生命周期、昼夜和帧率都未真机执行。
- 两台真实客户端：待验证。位置、座位、运动、乘客权限、远端旋翼/姿态/声音、上下机、断线重连均未执行。

## 0.25.0 双人直升机 V0.1（2026-10-25）

- 审计：已确认。先完成 `docs/HELICOPTER-V0.1-AUDIT.md`，逐项取证 Block+CSV+XDB+Spawn 注册、Body 驱动/碰撞/保存、单 Mount 双座、`SetBoneTransform` 动态部件、原生父 Body 网络路径及其非严格服务器权威边界，再进入实现。
- 独立实现：已确认（源码/编译）。新增 `Features/AirVehicles`，未复制坦克/越野车接地推进；ID 941、实体 `SCIEPortHelicopter`、新 GUID、一个 Mount、双座管理、可配置飞行 Drive、Local/Server 自动降落与深水副作用均通过源码和 XDB 守卫。
- 离线规则：已确认。`tests/SCIEPort.AirVehicles.Tests` **28 断言**通过，覆盖平滑积分、旋翼加减速、显式重力/悬停、上升/下降、自动降落、水平前后限速、高度限制和座舱包围盒。
- 模型/贴图：已确认（文件/目标导入）。`Helicopter.dae` 为 `Y_UP`、恰好三个命名骨骼和 17 个 clean-room cuboid；目标 x25.01.17 `Engine.Media.ModelData.Load` 实际结果 **3 bones/17 meshes**。`Helicopter.png` 为 48×8、全不透明、六个调色板颜色。资源可由 `scripts/New-HelicopterAssets.ps1` 重建。
- 环境/全工程构建：已确认。运行 `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'D:\Dev\Survivalcraft2\SCIE-Port\scripts\Build-WithPinnedSdk.ps1' -GameDir 'D:\SC' -Configuration Release`，其先执行 `Test-Environment.ps1`；目标程序集哈希保持兼容记录值，260 个原生方块常量最大 ID 263，ID 941 未占用。
- 全部测试/数据库：已确认。Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / **Helicopter 28** / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 / Apple 49 / VehicleActivation 22 全绿；net472 Release **0 warning/0 error**，12 个 XDB `DATABASE VALIDATION PASSED`。
- 打包：已确认。最终 `artifacts/SCIEPort.netmod` 为 **506,514 字节 / 63 条目**，SHA-256 `C424E021AD2DA65E255FD796EA77B47E0E2E7C7F5BEE5856CDF6833BB35F1736`，含 Helicopter CSV/XDB/DAE/PNG；包内 modinfo Version=`0.25.0`，DLL AssemblyVersion/FileVersion=`0.25.0.0`。
- Windows 游戏运行：待验证。未启动游戏验证创造栏、生成、驾驶和保存。
- Android 7723 单机：待验证。创造模式生成、触屏起飞/升降/悬停/移动/降落、双座、乘客不可控制、安全上下机、碰撞、退出重进均须在可丢弃新世界实测。
- 两台真实 Android 客户端：待验证。须用相同最终 SHA-256 包测试房主/客户端互换 Driver/Passenger、第三人拒绝、位置/座位/运动、跨区块、驾驶员离开自动降落、断线重连。未通过前不得标记联机已实现。
- 严格服务器权威：不支持。V0.1 沿用原生驾驶员父 Body 状态源。

## 0.22.3 车厢不可见修复（2026-10-24）

- 根因复现：已确认。固定 `D:\SC` 的 `Engine.Media.ModelData.Load` 直接读取授权上游
  `Minecart.dae`，在 `Engine.Media.Collada.LoadPolygons` 抛出
  `ArgumentOutOfRangeException`。源 polylist 的 `VERTEX/NORMAL/TEXCOORD` 全为
  `offset=0`，且 6540 个顶点引用只给出 6540 个共享索引，不符合目标加载器要求的交错输入。
- 派生模型：已确认。打包脚本保持忽略区上游文件字节不变，只在 staging 生成兼容派生：输入
  offset 固定为 `0,1,2`，每个共享索引按三输入展开，最终 19620 个索引。派生 DAE 为
  492,888 字节，SHA-256
  `526F18CE199D6682D4FD8DA254FFA279761CDB6E51A2D7A1A93BF21AA237CD76`。
- 目标引擎导入：已确认。构建守卫用 x25.01.17 的真实 `ModelData.Load` 导入包内派生模型，结果
  为 3 bones/1 mesh，mesh 名 `obj1`，低于七骨骼世界渲染预算；导入异常或布局回退会直接中止打包。
- 物品路径：已确认（源码/编译）。`RailVehicleBlock.Initialize` 改为枚举 `model.Meshes` 并逐个
  烘焙其父骨骼绝对变换，不再依赖单一 `FindMesh`；火车和车厢共用该安全路径。
- 环境与全量回归：已确认。根目录及 SCIE-Port 的 `Test-Environment.ps1 -GameDir D:\SC`
  通过固定三程序集哈希、API 1.42、SC 2.4.10.6 与 net472 检查；Kelly 11、ATV 35、越野车 20、
  快艇 16、Tank、Ecology 47、Corn 26、Bamboo 25、Flax 29、Sunflower 33、Apple 49 全部通过。
- Release / 数据库 / 包：已确认。在隔离的干净 worktree 中仅带入车厢修复执行
  `Build-NetMod.ps1 -GameDir D:\SC -Configuration Release`，exit 0，net472 0 warning/0 error，
  11 份 XDB 验证通过，59 个包条目；产物 429,800 字节，SHA-256
  `75978D899701EF3B7670B2EB31206C1031B418A0D44D766AFE0A16E8D7147770`。DLL
  Assembly/FileVersion 为 `0.22.3.0`，构建时 ProductVersion 为
  `0.22.3+2963a91e684062416779e6cd88fe54602b8acf79`。
- Windows 游戏运行：待验证。未启动游戏。
- Android 7723：待验证。需删除旧包、冷启动后分别确认创造栏车厢图标与生成后的世界实体可见，
  再测试日照/阴影/室内、上车驾驶、保存重进、区块重载以及房主/普通客户端观察一致性。

## 0.22.2 坦克武器与耐久修复（2026-10-24）

- 目标取证：已确认。固定 `D:\SC` x25.01.17 的 `Content.scpak` 中原版 Damage 模板声明 `Hitpoints` 为 0..1、默认 1，并提供 `AttackResilience`；环境脚本反射确认 `ComponentDamage.Hitpoints`、`AttackResilience`、`Damage(float)` 与 `Save(...)`。
- 发射顺序：已确认（源码/编译）。主驾驶更新先完成推进/抓地，再处理开火；成功创建炮弹后立刻施加 `RecoilSpeed=1.25`。普通客户端不创建炮弹，只在发送服务器验证请求时预测同一后坐。
- 炮弹生命周期：已确认（源码/编译）。只有独立首次命中回调调用爆炸；取消所有飞行距离/发射车辆包络门槛，近距与远距共用路径。`ProjectileRemoved` 只删除状态，生命周期/区块卸载不会爆炸或重复爆炸。
- 炮管与耐久规则：已确认。纯规则新增 `-5°/+25°` 限位与 `1.25` 后坐断言；XDB/打包守卫要求 Damage 父 GUID、`Hitpoints=1`、`AttackResilience=600`，并禁止 `OnFire`。
- 全量离线回归：已确认。Kelly 11、ATV 35、越野车 20、快艇 16、Tank、Ecology 47、Corn 26、Bamboo 25、Flax 29、Sunflower 33、Apple 49 全部通过。
- Release / 数据库 / 包：已确认。执行 `Build-NetMod.ps1 -GameDir D:\SC -Configuration Release`，exit 0，net472 0 warning/0 error，11 份 XDB 验证通过，59 个包条目；产物 427,650 字节，SHA-256 `94B1FFF3D9BBC9140FC2F2E7AF7D748B0331087B9454A52B481FD0BF24C3FD49`。DLL Assembly/FileVersion 为 `0.22.2.0`，构建时 ProductVersion 为 `0.22.2+79d231d5ec93fb15b20837d5fa307c6372aba0cd`。
- Windows 游戏运行：待验证。未启动游戏。
- Android 7723：待验证。必须验证发射当帧后坐而非等命中、炮管五向限位/视觉弹道一致、贴墙与远距都只爆一次、非命中消失不爆、耐久保存与归零报废、不可点燃，以及房主/普通客户端开火一致性。

## 0.22.1 双座输入与座位稳定化（2026-10-24）

- 目标环境：已确认。`Test-Environment.ps1 -GameDir D:\SC` 通过三程序集固定哈希、API 1.42、net472，并新增确认 `PlayerInput` 动作字段、公开 `m_playerInput`、`LookOrder`、可写父体偏移、`SubsystemUpdate` 注册接口以及 `-10 < -5 < 0` 调度顺序。
- 双座规则：已确认。ATV 规则由 32 增至 35 条，新增“稳定挂载才维护座位、动画中不抢写、脱离后不拉回”三项；ATV 35、越野车 20、快艇 16 及其余 Kelly 11、Tank、Ecology 47、Corn 26、Bamboo 25、Flax 29、Sunflower 33、Apple 49 全部通过。
- Release / 数据库 / 包：已确认。执行 `Build-NetMod.ps1 -GameDir D:\SC -Configuration Release`，exit 0，net472 0 warning/0 error，11 份 XDB 验证通过，59 个包条目；产物 427,897 字节，SHA-256 `2A3A7FE7534E9A7E07D2D0395B339383600FA5B3C4354B4A4390EC60A430F919`。DLL Assembly/FileVersion 为 `0.22.1.0`，构建时 ProductVersion 为 `0.22.1+fdddd79898c4646a177ce647d67017510ecd569f`。
- 输入隔离：已确认（源码/编译）。驾驶 Move 在原生 Player 更新前缓存；骑手个人移动/跳跃清零，水平观察转给各自 LookOrder；Aim/Dig/Hit/Interact 与物品栏/下车输入保持原样。
- 联机架构：已确认（源码/编译）。保留 v0.22 驾驶员首子 Body、普通客户端乘客父车回声抑制及本机驾驶员原生父体同步；未访问私有 `NetNode.PendingPackages`。
- Windows 游戏运行：待验证。未启动游戏。
- Android 7723：待验证。必须验证双人持续乘坐和前进、双方自由转向视角、乘客射箭/挖掘/放置/交互、驾驶角色互换、第三人拒绝、下车及断线重连。

## 0.22.0 全载具联机稳定化（2026-10-23）

- 目标 ABI：已确认。`Test-Environment.ps1 -GameDir E:\SCNET\SCNETx25.01.17` 复核三程序集固定哈希、net472、API 1.42、原生包 ID 0–38、`Client.PlayerData`、公开 `ComponentBody.m_childBodies`，并确认保留包 ID 240/241 无原生冲突。
- 驱动覆盖：已确认（源码守卫/编译）。ATV、双人快艇、双人越野车、飞艇、火车、车厢和坦克均要求本机 `PlayerData.IsMainPlayer` 才运行驾驶输入，不再保留 Local-only 或 Client 直接返回的驱动门。
- 双座回声保护：已确认（源码/ABI）。驾驶员被稳定移到 `ChildBodies[0]`；座位组件在 `UpdateOrder.CreatureModels` 运行，普通客户端若为乘客则清除父 Body 的 `SendPosition/SendRotation/SendVelocity`，避免插值状态回传。
- 坦克远程主炮：已确认（代码/规则）。新增包 ID 241；服务端验证包发送者、Rider 实体、Mount、ParentBody、16 位回绕序号、冷却与浸水门。新增 4 条序号规则断言（递增、重复、过期、回绕）；炮弹仍只由 Local/Server 的原生 `FireProjectile` 创建。
- 全量离线回归：已确认。Kelly 11、ATV 32、越野车 20、快艇 16、Tank（含新增序号断言）、Ecology 47、Corn 26、Bamboo 25、Flax 29、Sunflower 33、Apple 49 全部通过。
- Release / 数据库 / 包：已确认。提交 `daced50` 后再次执行 `Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release`，exit 0，net472 0 warning/0 error，11 份 XDB 合并验证通过，59 个包条目；产物 427,108 字节，SHA-256 `25F698A9A2DAF718E09700B1B3ABCE92E88906788174331EEBE2A2FA0F429F39`。DLL Assembly/FileVersion 均为 `0.22.0.0`，ProductVersion 为 `0.22.0+daced50baf63fd2699ed2ce27f44237e62cafce8`。
- Windows 游戏运行：待验证。本机未启动游戏。
- Android 7723：待验证。单机回归、房主驾驶、普通客户端驾驶、双座两种角色互换、断线重连、跨区块及坦克炮塔/爆炸一致性均未实测。
- 多人兼容结论：待验证。源码已覆盖全部现有载具，但在双 Android 实测通过前不得标记“联机正常”。移动同步继承原生驾驶员客户端信任边界；严格服务器权威为不支持。

已确认：目标三项程序集固定哈希、API 1.42/net472、原生 260 常量及本分支物品无 950 冲突；
模型实际导入 1 bone / 27 meshes / 816 triangles，Y_UP、identity 根、不透明 128×16 PNG/UV。
75 项映射/颜色/方向/最近遮挡/边界/权限/满包/故障注入测试；异常移除、异常发放、
提交失败后不重试补发，回滚失败锁定；重进待处理日志不自动补偿。
真实目标 API 隔离探针验证：Project.RemoveEntity 不再进入 Save.Entities、重复删除不重复通知、
恢复重新加入恰好一次；原生背包满额拒绝/回滚、创造槽、Terrain 数据/邻格往返；原生 JSON
序列化/结构化回执反序列化往返。探针使用无组件的原生实体夹具，**不是完整坦克场景**。
原生邻域 fixture 使用 Terrain 内存 API，**不是已测试带行为 Hook 的游戏地形操作**。

保留失败证据：最初额外 JSON 探针在 PowerShell 缺游戏 binding redirects，找不到
System.Buffers 4.0.2.0；隔离探针现从目标 GameDir 解析其真实依赖后通过，没有改游戏配置或
打包这些 DLL。CodeDom 编译替代不能正确引用 EXE 的 Add-Type -Path 路径。
输入复查发现长按原生 Dig 可能绕过确认，已新增 UpdateInput 定向转换及零攻击/挖掘能力守卫。

既有 Kelly 11、ATV 32、Off-road 20、Watercraft 16、Tank、Eye 27 布局测试保留；
8 XDB、Release 与包资源验证见本次构建。模型软件预览已经检查，不是游戏截图。
Windows 完整坦克回收、正常退出重进、Android 7723、保护区/容器实际场景与双机全部待验证。
V1.1/V1.2 功能未实现。完整边界、事务恢复流程和真机清单见 [DEVOURING-EYE.md](DEVOURING-EYE.md)。

最终 Release：0.15.0 / AssemblyVersion 0.15.0.0，0 warning / 0 error；48 条目，
448,872 bytes；`artifacts/SCIEPort.netmod` SHA-256
`6DCFF85CA8F7D00791ADDF6BFA9ECC9991970EB3BAA1300E6BAF28B7C581C51B`。
同字节版本包：`artifacts/SCIEPort-0.15.0-EyeOfOblivion.netmod`。

## 2026-10-28 全知之眼 V0.1 / SCIE-Port 0.14.0

分支 `port/scnet-x25.01.17`；固定程序集目录 `E:\SCNET\SCNETx25.01.17`。

执行命令（PowerShell，仓库根目录）：

```powershell
python SCIE-Port/scripts/New-OmniscientEyeAssets.py
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-Environment.ps1 -GameDir E:\SCNET\SCNETx25.01.17
powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release
```

已确认：根与 SCIE-Port 依赖/ABI 检查；目标原生 260 Block 常量无 949，SCIE-Port
全部 Block 常量无重复；真实 Engine 导入 1 bone / 25 meshes / 784 triangles；
128×16 全不透明 PNG、Y_UP、identity 根变换、UV 范围；只读调用守卫；
Kelly 11、ATV 32、Off-road 20、Watercraft 16、Tank 规则测试及 Eye 27 组布局测试；
7 XDB 结构/父模板检查；net472 Release 与 44 条目 `.netmod` 检查。

最终包 `artifacts/SCIEPort.netmod`：420,293 bytes；SHA-256
`BB5676F22433FD66A151AC1095D1D76DBB334033A3D24E6A5F402935CB5E4A08`。

首次小屏布局测试在 854×480 / 1.5× UI 发现固定宽 HUD 与两侧控件挤占，已改为
保持字号、收窄底板（248–340 逻辑单位）。修正后全部 27 组布局通过。
初次失败的测试进程曾被 Windows 错误报告锁住 apphost；测试工程已使用
`UseAppHost=false`，修正后的 DLL 测试运行通过。未掩盖失败记录。

模型正面与斜侧软件预览已人工检查（`artifacts/OmniscientEye-preview.png`），
该预览不是游戏截图。不新增游戏资源依赖，不依赖透明材质或发光着色器。
Windows 游戏内、Android 7723 和主机/普通客户端均 **待验证**；未连接真机。
真机清单与生命周期审查见 [OMNISCIENT-EYE.md](OMNISCIENT-EYE.md)。

日期：2026-10-19
目标：`Survivalcraft NET 2.4 Net_x25.01.17`
本机仓库目录：`E:\Survivalcraft2\SCIE-Port`
本机游戏程序集目录：`E:\SCNET\SCNETx25.01.17`

## 结果矩阵

| 项目 | 状态 | 证据/说明 |
|---|---|---|
| 上游 SHA 固定 | 已确认 | `git rev-parse HEAD` = `4864d956793b6e670413019f1f6b1cc5c8bb0970`；工作树干净 |
| SCIE 许可文件检查 | 已确认 | 固定树没有 LICENSE/COPYING；用户声明已获明确许可，车辆资源及公开发布留档边界见第三方声明 |
| x25 Windows 程序集指纹 | 已确认 | 三项 SHA-256 与 `Test-Environment.ps1` 固定值一致 |
| 目标 ABI 检查 | 已确认 | 版本 2.4.0.0、API 1.42、SC 2.4.10.6、net472；ModLoader/CSV/ID 及 Boat/Mount/Rider/SpawnCreature 签名检查通过 |
| 原 SCIE 工程原样构建 | 不支持 | 旧 csproj 硬编码 `D:\Survivalcraft`；缺引用时产生 1378 错误，不能作为目标构建方式 |
| 旧源码直接引用 x25 编译 | 不支持 | target probe 暴露 56 个第一层兼容错误：PluginLoader、几何、UpdateOrder、交互、配方、类型冲突等 |
| SCIE-Port Release 编译 | 已确认 | `dotnet build`：0 warning，0 error |
| 0.3.0/0.3.1 世界加载 `Database not loaded` 根因 | 已确认（机理） | 反编译 `ModsManager.CombineDataBase`：合并按 `LocalName + Guid` 匹配。0.3.1 的 `Watercraft.xdb` 三个原版文件夹用了自定义 GUID（Entities `3ea62aa2…`、Gameplay `fa264e34…`、BlockBehaviors `36e1b3bf…`），与游戏真实原版文件夹 GUID 不一致，导致合并时追加“同名不同 GUID”的游离 `<Folder>`，蒸汽船内容被放进非标准容器而非并入原版 `Entities`。**旧的“根节点造成嵌套 DatabaseObjects”是误诊**：能正常运行的 Builder Assistant `Speedboat.xdb` 恰恰以 `<DatabaseObjects>` 为根且使用正确原版文件夹 GUID。 |
| 0.3.2 修复 | 已确认（编译+静态） | 仅把三个文件夹 GUID 改回原版值（Entities `5fcdf35f…`、Gameplay `d3d4b692…`、BlockBehaviors `00c97f0f…`）；保留 `<SCIEPortWatercraft>` 容器根、全部模板、GUID、InheritanceParent、ProjectTemplate。Release 0 warning / 0 error。 |
| 真实合并验证 harness | 已确认（本机 Windows 程序集） | 反射调用 `D:\SCNET\Survivalcraft.exe` 的 `ModsManager.CombineDataBase`，对合成原版 `<DatabaseObjects>` 分别合并修复前/后 xdb：修复后每种原版文件夹各 1 个、`SCIEPortSteamBoat` 并入真实 `Entities(5fcdf35f…)`；修复前各 2 个（含 rogue），蒸汽船被隔离在游离文件夹。见 `outputs/merge-evidence.txt`。 |
| 完整反序列化端到端 | 已确认（本机 Windows 程序集真实代码路径） | 用游戏自身的 `SurvivalCraftModEntity.GetDecipherStream` 解出 `Content.scpak`（明文即标准 ZIP，head `50 4b 03 04`，987 个条目），从中取到真实原版 `Assets/Database.xml`（463,610 字节，含 `<DatabaseObjectTypes>`，10 个类型定义），再调用游戏真实的 `Game.DatabaseManager.LoadDataBaseFromXml`（正是加载界面 `b__16_8` 里被 try/catch 吞成 `Warning(e.Message)` 的那一步）跑端到端。结果：**0.3.1(BROKEN)** 首条真异常为 `System.InvalidOperationException: Another database object with name "Entities" is already nested in database object "Root".`（栈：`DatabaseObject.set_NestingParent` ← `XmlDatabaseSerializer.LoadDatabase:77` ← `DatabaseManager.LoadDataBaseFromXml:42`）——即 rogue 同名 `Entities` 文件夹让两个同名 Folder 同时挂到 Root，反序列化器直接抛异常，`m_gameDatabase` 保持 null，进世界时 `get_GameDatabase()` 才补刀 `Database not loaded.`。**0.3.2(FIXED)** 与**阳性对照 Builder Assistant Speedboat(手机已知能跑)** 均 `LoadDataBaseFromXml: SUCCESS`。对照通过同时反证 harness 忠实还原了手机加载路径。见 `outputs/MergeHarness-v2-evidence.txt`。注：本机为桌面 .NET Framework 构建；Android 同源代码，最终仍以手机实测为准。 |
| `Test-Database.ps1` 校验脚本 | 已确认 | 新增脚本并接入 `Build-NetMod.ps1`：禁止“同名不同 GUID 的原版文件夹”“单文件内同名不同 GUID 重复文件夹”“悬空/未知 InheritanceParent”。对修复后 xdb PASS(0)，对 0.3.1 rogue 版 FAIL(1) 并精确点出三处 GUID。 |
| `.netmod` 内容校验 | 已确认 | 0.3.3 包含 DLL、modinfo、两块 CSV、修复后的 Watercraft XDB、**朝向修正后的**蒸汽船模型（Y_UP）/授权纹理及第三方声明；打包级校验强制模型 `up_axis=Y_UP` 且顶点数组保持 98 顶点（294 float）+ `Cylinder` 节点 |
| `.netmod` 大小 | 已确认 | 0.3.3：20,975 字节（较 0.3.2 变化源于打包模型由上游 Z_UP 原文件换成项目内修正后的 Y_UP 资产，且 zip 时间戳非确定性 ±若干字节） |
| `.netmod` SHA-256 | 已确认 | 0.3.3：`B86B9B152BE738697FB2AE9A4A901208FD0EBD577C9F93BA20B5344CDDCDBCCA`（20,975 字节）。历史：0.3.2（世界加载修复）`E0C3568E…` / 首次构建 `AC22833A…`；0.3.1 旧值 `78E44A1C…`（进入世界报 `Database not loaded`）。 |
| `.netmod` 内容校验 | 已确认 | 0.5.1 包含 DLL、modinfo、CSV、Watercraft XDB、四种载具/铁轨代码、三份 Y_UP 派生模型、车厢模型、纹理及第三方声明 |
| `.netmod` 大小 | 已确认 | 0.5.1：136,966 字节；DAE 等文本资源经 ZIP 压缩 |
| `.netmod` SHA-256 | 已确认 | 0.5.1：`68DD8F38C7962953C655BC84A3CECD542F7E2063E21E22CF70D06E036A1070A6` |
| 0.6.0 Kelly 源码迁移 | 已确认 | 三个实现文件已移至 `src/SCIEPort/Features/KellyPlants`，命名空间及 XDB 类名改为 `SCIEPort.Features.KellyPlants`；Builder Assistant 不再包含或注册 Kelly 功能 |
| 0.6.0 Kelly 资源 | 已确认 | 14 条 CSV、`KellyPlants.xdb`、`KellyFruits.dae` 与授权 WebP 源文件均位于 SCIE-Port；模型 SHA-256 `C35D3B5DDD7D42464F9DA55C88A5A87AEE832FDB1E91B8864B6F1E4E4A6B40A9`，WebP 源文件 SHA-256 `E4C99B07E7F4D2FEB8420D889C3CC0559DC835B951D1AC56CA5FDD87320CE0` |
| 0.7.1 Kelly 创造栏崩溃日志 | 已确认（缺陷） | 用户 Android 日志在 `KellyFruitBlock.DrawBlock` → `KellyPlantTextures.Atlas` 明确报 `未能找到资源[Textures/KellyExpansion][Engine.Graphics.Texture2D]`；0.7.0 包只有 WebP |
| 0.7.1 Kelly PNG 修复 | 已确认（文件/打包级） | WebP 以 512×512 RGBA、无缩放方式转换为 PNG；构建包必须含 PNG 且拒绝 WebP。Android 翻页复测待验证 |
| 0.7.2 资源引用审计 | 已确认（静态/打包） | 所有 Mod 自有 `ContentManager.Get`、Watercraft XDB `ModelName`/`TextureOverride` 均可映射至包内 DAE 或 PNG；唯一原版依赖为 `Textures/Creatures/Jaguar`，已从目标 `Content.scpak` 确认存在。包内不存在非 PNG 的 `Assets/Textures/*` |
| 0.7.2 飞艇黑色根因 | 已确认（代码/ABI） | XDB 中原先没有 `TextureOverride`；`ComponentAirshipDrive.Load` 虽写入运行时白贴图，却可能早于 `ComponentSimpleModel.Load`，后者按空值重设为 null。物品图标走 `DrawMeshBlock` 的独立白贴图，故不受影响 |
| 0.7.2 载具世界颜色修复 | 已确认（编译/静态） | 飞艇 XDB 改为包内 `Textures/Airship.png`；蒸汽船、飞艇、火车、车厢统一设置白色 Diffuse 与 `0.12` 低强度 Emission，保留原贴图颜色并避免低地形光压成纯黑 |
| 0.7.2 Release/包检查 | 已确认 | `Test-Environment.ps1` 与 `Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release` 通过；net472、程序集 `0.7.2.0`、0 warning、0 error，XDB 与资源守卫通过 |
| 0.7.2 `.netmod` | 已确认 | 361,213 字节；SHA-256 `A1E1F4A683120049250117168FB5AC5CF465B32E8E515943C35ED764B34F2FB2`；包含 `Airship.png` 与 `KellyExpansion.png`，不包含 Kelly WebP 或游戏 DLL |
| 0.7.2 Android 运行 | 待验证 | 未在本机或设备启动游戏；需验证植物第三页及后续翻页不退出，以及飞艇/火车/车厢/蒸汽船在昼夜和室内外均非纯黑 |
| 0.8.1 ATV 源码审计 | 已确认 | SteamBoat 仅复用 Mount/Rider/Body/Spawn 实体模式；Train/Carriage 仅复用单人触屏读取与实体物品部署模式。船浮力/水面驱动和轨道居中均未迁入 ATV。真实 `ComponentBody` 反编译确认负责碰撞、重力、存档 Velocity/ParentBody 和 `MaxSmoothRiseHeight` 平滑上台阶 |
| 0.8.1 ATV ID/XDB/资源 | 已确认 | ID 923 未被 260 个目标原版 Block 常量占用；`LandVehicles.xdb` 的三原版 Folder GUID、模板继承、实体和 Project 成员均通过 `Test-Database.ps1`。项目创建的 Y_UP `ATV.dae` 含车身与四个车轮节点；包内 `ATV.png` 为项目白色基础纹理 |
| 0.8.1 ATV 离线规则测试 | 已确认 | `tests/SCIEPort.LandVehicles.Tests` 共 13 项通过：接地/浸水门控、前进、后退、反向刹车、双向限速、松油滑行、正反向转向和 0.35 格台阶上限 |
| 0.8.1 Release/包检查 | 已确认 | `Test-Environment.ps1 -GameDir E:\SCNET\SCNETx25.01.17`、Kelly 11 项规则测试、ATV 13 项规则测试、net472 Release（0 warning/0 error）、三份 XDB 和包资源守卫全部通过 |
| 0.8.1 `.netmod` | 已确认 | 366,804 字节；SHA-256 `A88675F576BBE4638F9C13E2F7FB5D3B70C700780EBFF240AEE38CB244C65577`；包含 `LandVehicles.csv`、`LandVehicles.xdb`、`ATV.dae`、`ATV.png`，不包含游戏 DLL、PDB 或上游 DLL |
| 0.8.1 ATV Windows/Android/多人运行 | 待验证 | 本机没有启动游戏，也没有部署设备。需要验证生成、骑乘、第三人称、地形碰撞、0.35 格台阶、刹车、存档重载；本版本不支持多人自定义物理/输入同步 |
| 0.8.2 ATV 根因审计 | 已确认 | 目标 `ComponentBody` 反编译确认接地 `6*dt` 原生阻力与 v0.1 自定义阻力叠加；源码确认离地调用 `7*dt` 水平归零、横向抓地固定每帧 0.35、物品重复反向面、共享单 cube geometry 和 1×1 白纹理。Android 共享实例行为仍标待验证 |
| 0.8.2 ATV 规则测试 | 已确认 | `tests/SCIEPort.LandVehicles.Tests` 23 项通过：地形/实体支撑隔离、浸水门控、0.35 秒离地状态、前后驱动、反向刹车、松油不过零、双向限速、高低速转向和 1.05 格 smooth-rise clearance |
| 0.8.2 ATV 模型/纹理守卫 | 已确认 | 九个独立 Y_UP geometry/node、identity 矩阵、每件 24 position floats/12 triangles/法线/UV；32×8 PNG 恰好四种 Alpha=255 色，模型边界完整落在 `1.7,1.15,2.1` Body 内 |
| 0.8.2 Release/包检查 | 已确认 | `Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release` 通过；固定程序集哈希/ABI、Kelly 11 项、ATV 23 项、net472 Release 0 warning/0 error、三份 XDB 与全部包守卫通过 |
| 0.8.2 `.netmod` | 已确认 | 368,782 字节；SHA-256 `BFB90D40D17BE7E500BB6FB44688629D5CD7C1287846BC7B6C26DE79BE132DC9`；内置 `SCIEPort.dll` 版本 `0.8.2.0`，不含游戏 DLL/PDB/上游 DLL |
| 0.8.2 Windows 游戏运行 | 待验证 | 按用户此前要求未启动本机游戏；物品/世界渲染、实际速度、相机、骑乘、碰撞和旧实体恢复均未运行验证 |
| 0.8.2 Android 7723 | 待验证 | 尚未安装到手机；模型、触屏手感、一格越障、狭窄道路、净空和保存重载必须按 `ATV-V0.2-AUDIT.md` 验收 |
| 0.8.2 多人 | 不支持 | 驱动仍只在 `WorkType.Local` 执行，没有服务端权威输入或状态纠偏 |
| 0.8.2 Android 世界模型 | 已确认（缺陷） | 用户实测创造栏图标可见、生成到世界后无模型；目标 `ModLoader.GetMaxInstancesCount()` 返回 7，0.8.2 DAE 经目标 `Engine.Media.ModelData.Load` 实际导入为 10 bones/9 meshes，超过世界实例模型的默认变换预算；物品栏路径因预先烘焙网格而不受影响 |
| 0.8.3 ATV 单骨骼模型 | 已确认（目标 Engine 导入） | 九个独立 geometry 统一挂到一个 identity `ATV` 节点；目标 x25.01.17 `Engine.Media.ModelData.Load` 实际返回 1 bone/9 meshes。打包脚本新增同一真实导入断言，防止模型骨骼预算回归 |
| 0.8.3 Release/包检查 | 已确认 | 固定程序集 ABI、Kelly 11 项、ATV 23 项、net472 Release 0 warning/0 error、三份 XDB、单骨骼导入和全部资源守卫通过 |
| 0.8.3 `.netmod` | 已确认 | 2026-10-20 文档回归构建为 368,658 字节；SHA-256 `11B261B33D4CF30BA649F0E599AA14170A44A39C4716A37A503952E4E1907A53`；内置 `SCIEPort.dll` 版本 `0.8.3.0`，不含游戏 DLL/PDB/上游 DLL。ZIP 时间戳使重打包哈希可变化，功能内容由包内守卫校验 |
| 0.8.3 Android 世界渲染 | 已确认 | 2026-10-20 用户在 Android 7723 客户端确认单骨骼修复包测试通过；ATV 物品栏和生成后的世界模型均可见。该结论仅覆盖模型显示，不自动覆盖驾驶手感、一格越障、保存重载或多人同步 |
| 0.6.0 Kelly 原名守卫 | 已确认 | 14 个名称按 CSV 顺序拼接的 UTF-8 SHA-256 为 `5b868dfafcb2fd858f71f73d0997c16779a2cbf7f5696848c1df341651cb3656`；无中英文括号，构建脚本会拒绝改名或追加括号移植标注 |
| 0.6.0 原版 ID 扫描 | 已确认 | `Test-Environment.ps1 -GameDir D:\SC` 通过；目标程序集读出 260 个原生方块常量，903–916 与 995–1000 均未冲突 |
| 0.6.0 Release 编译 | 已确认 | 使用已安装 .NET SDK 8.0.400 的 MSBuild 直接构建 net472，`TreatWarningsAsErrors=true`，成功生成 `SCIEPort.dll`，无错误或警告 |
| 0.6.0 XDB 静态校验 | 已确认 | `KellyPlants.xdb` 与 `Watercraft.xdb` 同时通过 `Test-Database.ps1`；原版文件夹 GUID、内部继承与已知原版父级均可解析 |
| 0.6.0 `.netmod` 完整打包 | 待验证 | 本机缺少被 Git 忽略的 `upstream/SCIE` 固定快照；自动获取固定提交时 GitHub 443 不可达，因此既有 SCIE 三个授权资源无法重新取入，本轮未生成新的完整 `.netmod`，不得伪报包哈希 |
| 0.6.0 Android Kelly 运行 | 待验证 | 尚未在 7723 客户端验证原名显示、贴图/模型、播种成长、生态生成、雨后蘑菇、存读档与性能 |
| 0.7.0 工业家具来源 | 已确认 | 固定 SCIE commit `4864d956...` 的 Gear、Wheel、GearMould、WheelMould、Piston、Cylinder 六个模型；源文件与派生文件 SHA-256 已记录在 `THIRD-PARTY-NOTICES.md` |
| 0.7.0 工业家具 ID | 已确认 | 真实 x25.01.17 程序集反射读出 260 个原生方块常量，917–922 未占用；与本工程 903–916、995–1000 无内部冲突，外部 Mod 冲突仍待安装检查 |
| 0.7.0 工业家具模型转换 | 已确认 | Gear、Wheel、两种 Mould、Piston 的 positions/normals 已用 `Convert-DaeToYUp.ps1` 从 Z_UP 转为 Y_UP；Cylinder 原生 Y_UP；构建逐个校验节点与 position float 数 |
| 0.7.0 Release 编译 | 已确认 | `Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17`：net472、程序集版本 0.7.0.0、0 warning、0 error；真实 x25 程序集哈希与 ABI 检查通过 |
| 0.7.0 XDB 校验 | 已确认 | `KellyPlants.xdb` 与 `Watercraft.xdb` 均通过 `Test-Database.ps1`；家具不新增 XDB，不改变已确认文件夹 GUID |
| 0.7.0 `.netmod` | 已确认 | 339,693 字节；SHA-256 `520FAA575C7100F4942C1EDB1652978A0DA445631790D54B010517F03B2EF03B`；包内含六件家具 CSV/模型，不含游戏 DLL、旧 Mod DLL、PDB 或 Jint |
| 0.7.0 Windows 家具运行 | 待验证 | 尚未启动游戏验证创造栏、模型比例/颜色、四向放置、碰撞、拆除和保存重载 |
| 0.7.0 Android/7723 家具运行 | 待验证 | 尚未部署手机；Windows 编译与包检查不能替代真机渲染和存档验证 |
| 0.7.0 多人家具同步 | 待验证 | 静态方块理论上走原生地形同步，但尚未分别测试主机和普通客户端，不能继承单机结论 |
| 蒸汽船物品/组件编译 | 已确认 | ID 999；独立实体、原生 Boat/Mount/Body/Damage 和本地推进组件均以 Release 0 warning/0 error 编译 |
| SCIE 蒸汽船模型 | 已确认 | 上游授权源模型（保持不动、仅溯源）：`upstream/SCIE/IndustrialMod/Models/SteamBoat.dae`，25,178 字节，SHA-256 `E3C2F54513D10486FA14927418E6ABB76CB7AC270B947A57C338A2423911C4F8`，`up_axis=Z_UP`。**实际打包的模型**（项目内朝向修正资产）：`src/SCIEPort/Assets/Models/SteamBoat.dae`，25,042 字节，`up_axis=Y_UP`，仍含 `Cylinder` 节点与 98 顶点（294 float）。 |
| 蒸汽船“竖着”朝向修复 | 已确认（文件/打包级）/ Android 待实测 | 现象：手机进世界能加载，但船竖直立着。根因：SCIE 的 `SteamBoat.dae` 是 Blender 导出的 `Z_UP`（把高度放在 Z 轴），而 SCNET 的 `SimpleModel` 按游戏约定直接读原始坐标、把 Y 当上、Z 当前——于是 Z_UP 模型的高度轴被当成“前后”，船就竖起来；对照能正常横放的 Builder Assistant `Speedboat.dae` 是手写的 `Y_UP`。修复：对 `Cylinder-mesh-positions-array`（98 顶点）与 `Cylinder-mesh-normals-array`（135 法线）逐三元组烘焙绕 X 轴 −90° 旋转 `(x,y,z)->(x,z,-y)`（右手系不翻转），并把 `<up_axis>` 改为 `Y_UP`；不改 `SimpleModel` 参数、不动 `Body` 的 `BoxSize`、不动模板/GUID。结果包围盒由（宽 X±1.06 / 高 Z0.06..1.56 / 长 Y−2.74..2.35）变为（宽 X±1.06 / 高 Y−0.13..1.56 / 长 Z−2.35..2.74），与 `BoxSize=2,0.5,4.5`（Z 为船长）一致。**边界**：本机只能在文件与打包级验证几何已旋转、`up_axis=Y_UP`、顶点数未丢，且已确认随包模型确为 Y_UP；手机里船是否真正平放仍须实机确认，不提前宣称已修复。 |
| SCIE 蒸汽船纹理 | 已确认 | 64×64 PNG，6,036 字节；SHA-256 `BB0CC5F9886E30BA9DE12D79F1C7724CBF9C6341DCE7606C65906441ABE8F6A4` |
| 飞艇物品/实体/飞行组件编译 | 已确认 | ID 998；独立实体、Mount/Body/Damage、触屏输入和本地限速飞行均为 Release 0 warning/0 error |
| 0.5.0 Android 飞艇缺陷 | 已确认 | 用户实测飞艇竖直且无法骑乘；源模型 Z_UP，且 9 格宽物理体让玩家无法进入原生 2.5 格座位搜索范围 |
| 0.5.1 SCIE 飞艇派生模型 | 已确认 | Y_UP、926 顶点，范围 X `-4.628..4.628`、Y `0..11.162`、Z `-15.925..16.054`；145,775 字节，SHA-256 `E1A4DD77D02334607A88349472471B711FE1B1DEE5EE75DF510DB38DCAC3664A` |
| 0.5.1 飞艇骑乘参数 | 已确认（静态/编译） | Body `3,2,6`、Mount `0,1,-0.8`、Dismount `1.75,0.5,0`，生成点为命中点上方 0.1 格；Android 实际上船待验证 |
| 铁轨/火车/车厢编译 | 已确认 | ID 997/996/995；轨道几何、邻接形状、实体生成、骑乘及本地沿轨组件为 Release 0 warning/0 error |
| SCIE 火车模型/纹理 | 已确认 | 0.5.1 派生 `Train.dae` 为 Y_UP、220 顶点、49,781 字节，SHA-256 `9269DC2A0047EDC7A68D93F6C88236B81BA26292DA74723520B4C5244185A29D`，`Cylinder` 节点通过；`Train.png` SHA-256 `413E44943BA96517FB0B1712EB0ACC157CE60E14BE7B96C7D0B3FB37C3A5CD57` |
| SCIE 车厢模型 | 已确认 | `Minecart.dae` 432,139 字节，SHA-256 `CDB55F28AA29BAB7067DF8D68217953BB70EB8D3544BC10A337C2BDD639D88F5`，`obj1` 节点检查通过 |
| Watercraft XDB 静态结构 | 已确认 | 自定义根 `SCIEPortWatercraft`；109 个 XML 节点、108 个 GUID、无重复 GUID |
| Windows 游戏加载 | 待验证 | 本次没有启动游戏进程 |
| Windows 创造栏显示材料 | 待验证 | 必须在新建可丢弃单人世界确认 |
| Windows 蒸汽船生成/骑乘/驾驶 | 待验证 | XDB、内置模型路径、触屏输入和实体运行行为必须在游戏中确认 |
| 世界加载（进入世界） | 已确认（桌面真实反序列化 + 手机实测） | 桌面 harness 已用真实 `DatabaseManager.LoadDataBaseFromXml` 证明：修复后首异常 `Another database object with name "Entities" is already nested in database object "Root".` 消失、加载成功，且阳性对照同样成功。手机实机反馈“经过测试可以了”——能进世界，不再报 `Database not loaded`，仅剩“船竖着”的外观问题（见“蒸汽船朝向修复”行）。0.3.3 未改 XDB（只换模型），故该世界加载结论直接继承。 |
| 0.5.1 Android 四种载具 | 待验证 | 蒸汽船、修复后飞艇、修复后火车、车厢的姿态、生成、骑乘、驾驶和保存恢复均需实机复测 |
| 0.5.1 铁轨运行 | 待验证 | 直轨、四种弯轨、四种坡轨、自动形状更新及沿轨转向未启动游戏验证 |
| Windows 保存/重载 | 待验证 | 仅创造物品也需验证存档不报错 |
| Android 7723 实测 | 待验证 | 尚未部署到手机，Windows 指纹不能替代 Android 证据 |
| 多人主机/客户端 | 不支持 | 四种载具的自定义推进/飞行/轨道物理仅启用 `WorkType.Local`；尚无服务器权威输入同步 |
| 火车蒸汽燃料、车厢编组/货箱 | 不支持 | 依赖尚未迁移的工业机器、库存、父体同步和存档链；0.5.1 未以占位实现冒充完成 |

## 执行命令

```powershell
cd E:\Survivalcraft2\SCIE-Port
.\scripts\Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'
.\scripts\Test-Database.ps1                 # 单独运行数据库静态校验
.\scripts\Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'   # 构建时会自动再跑一次 Test-Database.ps1
```

以上三条命令在修复后的 0.3.2 代码树上都应成功。`Build-NetMod.ps1` 在打包前会自动调用 `Test-Database.ps1`；一旦出现“同名不同 GUID 的原版文件夹”或悬空 `InheritanceParent`，构建即失败，防止本类缺陷再次进入 `.netmod`。

## 包清单

```text
Assets/Blocks/SCIEPort.csv
Assets/Blocks/Watercraft.csv
Assets/Blocks/KellyPlants.csv
Assets/Blocks/IndustrialFurniture.csv
Assets/Database/Watercraft.xdb
Assets/Database/KellyPlants.xdb
Assets/Models/Airship.dae
Assets/Models/KellyFruits.dae
Assets/Models/Cylinder.dae
Assets/Models/Gear.dae
Assets/Models/GearMould.dae
Assets/Models/Minecart.dae
Assets/Models/Piston.dae
Assets/Models/SteamBoat.dae
Assets/Models/Train.dae
Assets/Models/Wheel.dae
Assets/Models/WheelMould.dae
Assets/Textures/SteamBoat.png
Assets/Textures/Train.png
Assets/Textures/KellyExpansion.png
modinfo.json
SCIEPort.dll
THIRD-PARTY-NOTICES.md
```

包内未发现：`Survivalcraft.exe`、`Engine.dll`、`EntitySystem.dll`、`Jint.dll`、`System.Reflection.TypeExtensions.dll`、SCIE 音频/旧 XDB/配方/翻译。

## 下一轮运行测试步骤

1. 备份并使用新建单人世界。
2. 把 `artifacts/SCIEPort.netmod` 放入该精确客户端的 `NetMods`。
3. 启动后保存完整加载日志，确认 `SCIEPort` 被发现且无 CSV/Block 初始化警告。
4. 进入创造模式，搜索并拿取 `SCIE Port Test Alloy`；检查图标、名称、描述、堆叠、丢弃、拾取。
5. 搜索 `SCIE 蒸汽船（原型）`，对水面使用；确认只生成一艘实体且物品减少。
6. 验证上船、触屏前进/后退/转向、松手减速、下船、碰撞损坏及附近最多 4 艘限制。
7. 保存退出并重进，确认玩家库存、船实体和位置可恢复且日志无实体模板错误。
8. 搜索 `SCIE 飞艇（授权移植预览）`，在开阔地生成；验证乘坐、触屏前后推进、视角控制升降、转向、下船、浸水损坏和附近 2 艘限制。
9. 保存退出并重进，确认飞艇位置和状态可恢复。
10. 搜索并铺设 `SCIE 铁轨（授权移植预览）`：分别验证直线、四向弯道和一格高坡道是否自动成形。
11. 把 `SCIE 火车（授权移植预览）` 放到轨道上，验证非轨道拒绝生成、乘坐、触屏前后驾驶、弯道和坡道。
12. 对 `SCIE 车厢（授权移植预览）` 重复生成和独立低速试乘；当前不应期待自动编组或货箱。
13. 保存退出并重进，确认铁轨 data、两种轨道实体位置/方向恢复且日志无模板错误。
14. Android 上重复 2–13，并记录 APK/程序集指纹、设备、Android 版本和日志。
15. 在 Furniture 分类逐一拿取钢齿轮、钢轮、齿轮模具、车轮模具、工业活塞、钢瓶；每件按四个朝向放置，核对不竖直、不沉地、不越格、碰撞可接受。
16. 逐件拆除并确认掉落原物品；保存退出并重进，核对类型与朝向 data 均保持。家具仅为静态装饰，不应出现机器 UI、库存或配方行为。
17. 搜索 `SCIE 越野摩托`，仅在新的可丢弃单人创造世界对实体顶面/地面使用：确认一次消耗一件、附近超过 4 辆时拒绝生成，且不会改变任何地形方块。
18. 靠近驾驶座使用原生上车操作：确认可上车/下车，第一和第三人称都跟随载具，不出现玩家被碰撞体卡住或无限下落。
19. 在平地分别验证前进、松手滑行、后退、行驶中反向输入先刹车再倒车、左右转向；确认最大前进和倒退速度受限，进入深水会停驱动并下车。
20. 对半格坡、完整一格方块、两格墙、实体墙和低顶棚一格台阶重复低速和全速测试：一格应由原生 smooth rise 连续抬升；两格、其它实体和净空不足必须发生原生碰撞，绝不穿透、飞越、瞬移或改写方块。
21. 撞墙、从一格高落下、跨区块边缘后保存退出并重进：确认 ATV 位置/朝向/速度可恢复，日志没有 `SCIEPortATV`、`LandVehicles`、模板、模型或 XDB 异常。多人主机和普通客户端不在本阶段测试范围，不能把单人结果外推为联机兼容。

## Android (SCNET x25.01.17 / 7723) 安装、卸载旧包、隔离测试步骤

这一步是判断 `Database not loaded` 是否真正解决的唯一权威证据；本机 Windows 合并验证不能替代它。

1. 记录当前包（用于回滚定位）：在手机上删除旧版前先确认 NetMods 目录里存在的是 0.3.1 的 `SCIEPort.netmod`。0.3.1 与 0.3.2 的 `PackageName` 都是 `SCIEPort`，同名会互相遮蔽，**必须先彻底卸载旧包**。
2. 卸载旧包：进入 Survivalcraft 的 Mod/NetMods 管理界面删除 `SCIEPort`，或直接用文件管理器删掉 `NetMods` 内的旧 `SCIEPort.netmod`（`PackageName=SCIEPort`，文件名可能是 `SCIEPort.netmod` 或安装器改写过名字，以 `modinfo.json` 里 `PackageName` 为准）。确认目录内不再残留任何 `SCIEPort` 相关文件。
3. 确认真实 NetMods 路径：Survivalcraft 在 Android 上读取应用私有目录下的 `NetMods`（典型为 `Android/data/<包名>/files/NetMods`，部分版本在 `.../Documents/NetMods`）。以游戏内“已加载 Mod 列表”能显示的路径为准；放错目录不会报错，只会“看不到 Mod”。
4. 部署 0.3.3：把 `artifacts/SCIEPort.netmod`（或交付的 `SCIEPort-0.3.3.netmod`，内容相同）拷进上述 `NetMods`，确保**目录里只有这一个 `SCIEPort`**。核对 SHA-256 = `B86B9B152BE738697FB2AE9A4A901208FD0EBD577C9F93BA20B5344CDDCDBCCA`（20,975 字节），与本次构建一致。0.3.1/0.3.2/0.3.3 的 `PackageName` 都是 `SCIEPort`，同名互相遮蔽，务必先按步骤 2 彻底卸载旧版再放入 0.3.3。
5. 冷启动游戏：完全退出进程后重开（避免旧 DLL/DB 缓存残留），进入 Mod 管理确认 `SCIE Industrial Era Port (Audit Build) 0.3.3` 已启用。
6. 隔离世界测试：新建一个可丢弃的**单人创造世界**（不要用会污染主存档的世界）。本轮重点：①世界仍能正常进入、无 `Database not loaded`（0.3.3 的 XDB 与已实测通过的 0.3.2 完全相同，只换了模型，理论上不会回归）；②生成蒸汽船后**船是否平放在水面**、不再竖着——这是本次朝向修复要验证的核心。
7. 抓加载期 WARNING：真实首异常只以 `Warning(e.Message)`（只有文字、无堆栈）出现在**读条/加载阶段**，晚一点才会在进世界时报 `Database not loaded`（那只是下游症状）。已在本机复现出 0.3.1 的确切首异常原文是 `Another database object with name "Entities" is already nested in database object "Root".`。请在日志里翻到**第一次进 `GameLoading` 之前/期间的 WARNING 行**：如果看到的仍是这条（或同类的“…is already nested…”“…already present…”），说明手机加载的还是旧包；如果 0.3.3 确实已加载却换了**别的** WARNING 文字（例如某个具体模板/父级 GUID），把那条原文+设备/Android 版本/完整日志回传，据此继续定位，不宣称已修复。
8. 若船已平放：继续蒸汽船功能实测（搜索/拿取、放置、上船、驾驶、下船、存档重载），全部通过后才可把“蒸汽船朝向修复”行从“Android 待实测”改为“已确认”。若仍竖着或躺倒方向不对（如侧翻/上下颠倒），记录实际朝向并把 `src/SCIEPort/Assets/Models/SteamBoat.dae` 与 `modinfo.json` 版本回传，据旋转方向继续调整，不提前宣称已修复。

只有以上证据完成后，才能把相应运行项目从“待验证”改为“已确认”。

## 0.8.1 T-34 风格坦克第一阶段（2026-10-19）

### 已确认的构建/静态证据

| 检查 | 结果 |
|---|---|
| 独立分支/工程 | `codex/t34-tank` 的独立工作树；只改 `SCIE-Port`，未改 Builder Assistant、Watercraft、Rail 或 Kelly 源码 |
| 目标程序集 | `E:\SCNET\SCNETx25.01.17`；`Test-Environment.ps1` 校验已记录的 `Survivalcraft.exe`、`Engine.dll`、`EntitySystem.dll` SHA-256、2.4.0.0、API 1.42、SC 2.4.10.6 与 net472 |
| 真实 ABI 守卫 | `ComponentBody` 地面物理属性、Mount/Rider/原生下车、`ComponentPlayer → ComponentInput → PlayerInput.Move`（`Move` 为目标程序集公开字段）、`ComponentCreatureModel.EyeRotation`、生成接口与模型贴图接口均通过反射检查 |
| 纯规则测试 | `dotnet run --project tests/SCIEPort.Tanks.Tests/SCIEPort.Tanks.Tests.csproj --configuration Release --nologo`：通过；覆盖前进、倒车、松油、反向制动、两方向限速和 0.3 格台阶上限 |
| 完整构建 | `scripts/Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release`：通过；Kelly 11 条既有规则测试、Tank 规则测试、net472 Release、全部 XDB 验证和包清单检查均通过，构建输出无 warning/error |
| 数据库/资源 | `Tanks.xdb` 的原版文件夹 GUID、父模板、`SCIEPortT34Tank` 的 Body/Mount/Spawn/Damage/TankDrive、`T34Tank` Y_UP、三个各自独立的 `TankHull`/`TankTurret`/`TankGun` geometry/node、法线、UV、包内 PNG 均由构建脚本验证 |
| 产物 | `artifacts/SCIEPort.netmod`，366,736 字节，SHA-256 `6A62471E9BCE317B1CC9E38B6F185D2A946BF1B3FC3DC2180262D4A2E13FBD2C`；内置 `SCIEPort.dll` 版本 `0.8.1.0`；不含游戏 DLL/PDB/旧 Mod DLL |

### 未进行的运行测试

| 环境 | 状态 | 说明 |
|---|---|---|
| Windows 游戏运行 | 待验证 | 本次未启动游戏；没有生成、骑乘、第三人称、碰撞、坡度、离水、退出保存或重载的运行结论 |
| Android 7723 | 待验证 | 本次未安装/启动手机端；Windows 编译、数据库合并和资源包检查不能证明 Android 兼容 |
| 多人联机 | 不支持 | 本阶段仅在 `WorkType.Local` 改写驱动速度；没有服务器权威、复制、重连或纠偏实现 |

### Android 7723 单人创造世界测试清单

1. 备份现有包，在 `NetMods` 中只保留本轮 `SCIEPort.netmod`；冷启动游戏，确认加载信息显示 `0.8.1`。
2. 新建可丢弃的单人创造世界，搜索 `T-34 坦克`，确认图标、名称和拿在手上的模型不黑屏、不缺资源。
3. 对平坦固体地面使用物品，确认实体生成在地面上方、物品扣除、不会写入或覆盖地形。
4. 靠近车体并上车；分别验证前进、倒车、左右转向、松手减速和下车，且离地/落水时不继续获得地面推力。
5. 对 0.3 格以内小台阶、1 格墙、斜坡边缘、建筑墙和悬崖逐项测试：只应由原生 Body 碰撞/重力处理，不得穿墙、穿地或飞行。
6. 保存退出并重进，确认实体模板、位置、车体方向及日志正常；本阶段 `TurretYaw`/`GunPitch` 只是持久化预留字段，尚无操控/动画。
7. 若失败，回传首次 `Warning/Error` 原文、完整日志、设备型号、Android 版本、7723 客户端版本/文件指纹与复现步骤；不要仅凭后续的“Database not loaded”判断根因。

## 0.9.0 坦克 v0.2 稳定化（2026-10-20）

- 环境检查：已确认。`E:\SCNET\SCNETx25.01.17`，`Survivalcraft.exe` 2.4.0.0，API 1.42，SC 2.4.10.6，net472。
- 规则测试：已确认。坦克推进、倒车、滑行、反向制动、限速、转向及接地许可测试通过。
- 模型导入：已确认。目标 `Engine.Media.ModelData.Load` 实际结果为 3 骨骼、20 网格；Y_UP、层级、法线、UV、三角形和 64×8 八色不透明 PNG 均通过构建守卫。
- 数据库：已确认。`Tanks.xdb` 的 Body/Mount/Spawn/Damage/TankDrive 继承与内部 GUID 校验通过；ID 924 保持不变。
- Release 编译：已确认。0 warning、0 error。
- `.netmod`：已确认从 `main` 重新生成并完成包内容检查。路径 `artifacts/SCIEPort.netmod`，SHA-256 `5B2625728D76D39B4DA060FB36F7259D16B2AB2A0F4B9DF4E7CF1ADA676E0A67`。
- Windows 游戏运行：待验证；本轮未启动游戏。
- Android 7723 实机：待验证；不得依据 Windows 编译结果标记兼容。
- 多人联机：不支持；本阶段驱动只在 `WorkType.Local` 运行。

详细根因、参数和实机清单见 `docs/TANK-V0.2-AUDIT.md`。

## 0.9.1 坦克 v0.3 主炮、尺寸与越障（2026-10-20）

- Android 基础坦克：已确认。用户反馈“坦克测试通过”，同时明确旧包无法开炮、无法跨越完整一格、占地太小。
- 目标 ABI：已确认。`PlayerInput.Hit`、`SubsystemProjectiles.FireProjectile`、`BulletBlock.Index=214`、`ProjectileRemoved`、`SubsystemExplosions.AddExplosion` 与 `ComponentModel.SetBoneTransform` 均由固定 x25.01.17 程序集守卫确认。
- 规则测试：已确认。新增冷却、输入射线、深水禁射、弹速、爆炸压力及 1.05 格 smooth-rise 检查，全部通过。
- 模型：已确认（离线）。坐标放大 35%，目标 Engine 仍实际导入 3 骨骼/20 网格；世界 Body、座位与下车偏移同步扩大。
- Release 编译与数据库/包校验：已确认，0 warning、0 error。
- `.netmod`：`artifacts/SCIEPort.netmod`，SHA-256 `4ECB3BFDD070CEBC444CC4B09C8B5F1E2BCE67699C725FB145523B35CE5CAEEB`。
- Android 新功能：待验证。攻击触屏开炮、炮塔朝向、炮弹命中爆炸、后坐、一格越障和尺寸满意度必须重新实测。
- 多人联机：不支持。主炮和驾驶当前只在 `WorkType.Local` 执行。

## 0.9.2 坦克 v0.3.1 炮塔与炮口安全修复（2026-10-20）

- Android v0.3：已确认缺陷。用户实测炮塔不转，第一次开炮会炸到坦克。
- 根因：已确认。目标程序集 `FireProjectileNet` 会依据传入 owner 的玩家包围盒重写起点；骑手位于坦克内，导致车外炮口被拉回车体碰撞箱。
- 修复：炮塔持续读取活动摄像机方向；发射使用限制后的炮管方向；炮口从车体 AABB 求出口并外移 0.75 格；弹丸创建后恢复伤害 owner；1.5 格内不解锁爆炸。
- 规则测试：已确认。新增 AABB 前向/侧向出口、炮口净距和引信距离边界测试并通过。
- Release 构建：已确认。目标 x25.01.17 环境检查、Kelly 11 项、ATV 23 项、Tank 规则测试、net472 编译、XDB 与包内容校验均通过。
- `.netmod`：`artifacts/SCIEPort.netmod`，SHA-256 `79495495B2BFB4AA2CFBDF2777F22F73A8280BB5D0F07C110A1D668830CDC5A3`。
- Windows 游戏运行：待验证，本轮未启动游戏。
- Android v0.3.1：待验证，必须复测炮塔转向、第一炮安全、贴近障碍开炮、远距离命中爆炸。
- 多人联机：不支持。

## 0.10.0 ATV 双座越野摩托 v0.3（2026-10-20）

- 技术审计：已确认。目标 `ComponentMountPackage` 无座位编号，同实体双 Mount 不可寻址；原生 Body 碰撞只排除直接父子，故放弃会让乘客碰撞祖父车体的多层锚点方案。详见 `ATV-V0.3-DUAL-SEAT-AUDIT.md`。
- 座位架构：已确认（代码/ABI）。ATV 保持 ID 923、`SCIEPortATV` 和实体 GUID；两名骑手直接挂载 ATV Body，主机/Local 分配驾驶员与乘客，乘客不被 Drive 读取。临时玩家 ID 不写存档，角色由保存的原生座位偏移恢复。
- 联机包：已确认（ABI/编译）。自定义 `IPackage` ID 240 只由服务器下发离散座位事件；目标原生包实际占 ID 0–38。服务器忽略客户端伪造的同类包，普通客户端不改车辆速度。
- 模型与贴图：已确认（静态/目标导入）。项目脚本生成 Y_UP 单骨骼、12 meshes 的双座越野摩托和 32×8 四色不透明 PNG；目标 `Engine.Media.ModelData.Load` 导入为 1 bone / 12 meshes，模型范围落在 `1.1,1.25,2.6` Body 内。
- 规则测试：已确认。`SCIEPort.LandVehicles.Tests` 共 32 项通过，其中新增 9 项覆盖驾驶优先、乘客分配、满员拒绝、重新占座、驾驶权限和固定独立偏移。
- Release/包检查：已确认。`Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17 -Configuration Release` 通过；固定程序集/包 ID ABI、Kelly 11 项、ATV 32 项、Tank 规则、net472 Release 0 warning/0 error、XDB、模型和包内容守卫全部通过。
- `.netmod`：已确认。`artifacts/SCIEPort.netmod`，381,492 字节，SHA-256 `3818392DD24BEECF834080C56CAD73DC0E147BB29F70B18231630BE04C8AB3AA`，版本 0.10.0。
- Windows 游戏运行：待验证。遵照用户要求，本机未启动游戏。
- Android 7723 单人：待验证。新模型显示、驾驶、一格越障、上下车及保存重载尚未实测。
- Android 多人：待验证。目标仅为主机驾驶员 + 普通客户端乘客；双人移动、自由观察、上下车、第三人拒绝、死亡/断线及重载需双机测试。
- 普通客户端驾驶：不支持。原生骑乘 `BodyUpdate` 会同步父车辆状态，必须另做服务器输入、预测和纠偏协议后才能安全开放。

## 0.11.0 双人快艇（2026-10-20）

- 目标环境检查：已确认。`scripts/Test-Environment.ps1` 对 `E:\SCNET\SCNETx25.01.17` 验证
  `Survivalcraft.exe` 2.4.0.0、API 1.42、SC 2.4.10.6、net472 及所需载具 ABI。
- Release 编译：已确认。`scripts/Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17
  -Configuration Release` 完成，0 warning、0 error。
- 规则测试：已确认。Kelly 11 项、ATV 32 项、快艇 16 项及坦克规则全部通过。快艇覆盖模型
  边界、座位间距、上下船位置、水面门控、推进限速和首人驾驶/次人乘客/第三人拒绝。
- 数据库：已确认（静态）。四份 XDB 验证通过；快艇保留 ID 999、实体名/GUID与唯一原生 Mount，
  含共享双座管理器且不含会接受所有骑手输入的原生 Boat。
- 模型：已确认（静态/目标导入）。Y_UP、`Cylinder`、98 顶点和 2.3×1.75×5.6 边界守卫通过；
  目标 `Engine.Media.ModelData.Load` 实际导入为 1 bone/1 mesh。派生模型 SHA-256
  `E399E94FCEE8ABBEB8BCEFA04369E8A57C8ED31B72A6A5A9B38C3D71D5B1EBCF`。
- `.netmod`：已确认（打包级）。`artifacts/SCIEPort.netmod`，382,932 字节，SHA-256
  `25442AD084930955B6E8458EE5DD7860066D71A94C53C7D1A723C6E9A73EB852`，内置版本 0.11.0；
  包清单、PNG 限制和禁止游戏 DLL 规则通过。
- Windows 游戏运行：待验证。遵照用户要求，本机未启动游戏。
- Android 7723 单人：待验证。生成、显示、驾驶、两座上下车、沉没及保存重载尚未实测。
- Android 双人联机：待验证。支持目标为主机驾驶员 + 普通客户端乘客；普通客户端驾驶员不支持。

详细设计和十项 Android 验收步骤见 `docs/SPEEDBOAT-V0.4-DUAL-SEAT-AUDIT.md`。

## 0.12.0 双人越野车 v0.1（2026-10-20）

- 目标环境：已确认。`Test-Environment.ps1` 验证固定 `E:\SCNET\SCNETx25.01.17` 的
  `Survivalcraft.exe` 2.4.0.0、API 1.42、SC 2.4.10.6、net472 和所需载具 ABI；ID 925
  未被 260 个原生方块常量占用。
- Release 编译：已确认。`scripts/Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17
  -Configuration Release` 通过，0 warning、0 error。
- 回归与规则：已确认。Kelly 11 项、ATV 32 项、双人越野车 20 项、快艇 16 项和坦克规则
  全部通过。新测试覆盖尺寸、座位、地面/实体/深水门控、加速、倒车、制动、滑行、限速、
  转向和驾驶权限。
- 数据库：已确认（静态）。五份 XDB 验证通过；`SCIEPortOffroadCar` 含唯一原生 Mount、共享
  双座管理器、独立 Drive、SimpleModel、Spawn、Body 和 Damage，且 `AutoDespawn=False`。
- 模型与贴图：已确认（静态/目标导入）。项目原创 `OffroadCar.dae` 为 Y_UP、单 identity node、
  24 个独立 cuboid geometry；目标 Engine 实际导入为 1 bone/24 meshes。可见范围完整落入
  2.4×1.55×4.0 Body；40×8 PNG 含五种不透明颜色。
- `.netmod`：已确认（打包级）。`artifacts/SCIEPort.netmod`，390,558 字节，SHA-256
  `D4090670D2B5F7390A8BCD990A7EF9FC268D36974CDE33A0C46A648C27BF29A2`，版本 0.12.0；
  包资源映射、模型导入、PNG、XDB、重复类名和禁带游戏 DLL 检查全部通过。
- Windows 游戏运行：待验证。遵照用户要求，本机未启动游戏。
- Android 7723：待验证。物品栏、世界模型、驾驶、一格台阶、碰撞、双座、下车和保存重载待实测。
- Android 多人：待验证。支持目标为主机驾驶员 + 普通客户端副驾驶；普通客户端驾驶员不支持。

尺寸依据、原创资源说明和 Android 验收步骤见 `docs/OFFROAD-CAR-V0.1-AUDIT.md`。

## 0.12.1 坦克点击自爆二次修复（2026-10-20）

- Android 反馈：已确认缺陷。用户确认安装含 v0.3.1 炮口修复的后续移植包后，坦克点击开炮仍会自爆。
- 源码根因：已确认。既有引信只要求弹丸从炮口移动 1.5 格；42 格/秒弹丸可在一个物理步内越过该阈值，而爆点仍位于压力 18 能覆盖坦克的近地/近墙区域。
- 修复：已完成源码。保留 AABB 外炮口和创建后恢复 owner；爆炸格中心到坦克当前 AABB 还必须至少为 8 格，否则炮弹只消失且记录一次安全抑制日志。
- 纯规则测试：已确认。Kelly 11 项、ATV 32 项、双人越野车 20 项、快艇 16 项及 Tank 测试均通过；Tank 新增车旁已解锁弹、远处未解锁弹、8 格边界与点到 AABB 最近距离断言。
- `git diff --check`：已确认，通过。
- 环境检查：已确认。Windows PowerShell 下 `Test-Environment.ps1 -GameDir D:\SC` 验证三份固定哈希、程序集 2.4.0.0、API 1.42、SC 2.4.10.6、net472、260 个原生方块常量及载具 ABI。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir D:\SC -Configuration Release` 完成全部规则、net472 编译、五份 XDB、模型/PNG/清单与禁带 DLL 守卫；`artifacts/SCIEPort.netmod` 为 390,766 字节，内置程序集版本 0.12.1.0，SHA-256 `228E3DFC3F15439C97023794684161423F3DC4336F231942A6F43B9825C4D63F`。
- Windows 游戏运行：待验证。
- Android 7723：待验证。需卸载旧同名包并冷启动后复测第一炮、连续点击、近地/贴墙发射，以及 8 格外命中爆炸。
- 多人联机：不支持，结论不变。

## 0.12.2 坦克炮塔、无限耐久与破坏性主炮（2026-10-21）

- 固定内容包取证：已确认。只读解包 `E:\SCNET\SCNETx25.01.17\Content.scpak`（SHA-256
  `13A86223C791D23093D9DF15D9E424F8ADF5BEB0FE1BE8DFB7AC62ECC07E6C34`），`Assets/BlocksData.txt`
  记录 ID 107 `LargeGunpowderKegBlock.DefaultExplosionPressure=2160`；小/中型桶分别为 60/360。
- 炮塔规则：已确认（源码/规则测试）。活动摄像机连续给出目标角，炮塔以 1.2 rad/s、炮管以
  0.65 rad/s 逐步追随；点击只触发开火，炮弹方向由当前保存的 `TurretYaw/GunPitch` 计算。
  新测试覆盖转速上限、跨 ±π 最短转向、俯仰速率及无过冲。
- 无限耐久：已确认（XDB/打包守卫）。`SCIEPortT34Tank` 不再包含 `ComponentDamage`；完整构建会在
  Damage 被重新加入时失败。此结论只表示原生生物/爆炸耐久不可扣减，不包括强制移除实体或乘员免伤。
- 爆炸：已确认（源码/固定内容包/编译）。主炮压力由 18 提升为 2160，继续复用原生
  `SubsystemExplosions.AddExplosion`，因此具备原生方块破坏链；发射载具安全包络由 8 扩至 12 格。
- 自动测试：已确认。Kelly 11 项、ATV 32 项、双人越野车 20 项、快艇 16 项、Tank 规则全部通过；
  `git diff --check` 通过。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17
  -Configuration Release` 完成 ABI、net472、五份 XDB、模型/PNG、包清单和禁带 DLL 校验，0 warning、
  0 error。`artifacts/SCIEPort.netmod` 为 390,936 字节，SHA-256
  `F23737C1570216553446B14A43047F7D1108D34A50D43D24AF887FD6A5AB2924`，版本 0.12.2。
- Windows 游戏运行：待验证。遵照用户要求，本机未启动游戏。
- Android 7723：待验证。必须在可丢弃世界验证炮塔可见转动、炮弹沿炮管、方块破坏、12 格近爆
  抑制、狼连续攻击不消失、乘员是否受爆炸波及，以及保存重载。
- 多人联机：不支持。驾驶、瞄准和开火仍仅在 `WorkType.Local` 执行。

## 0.12.3 大型黑色炮弹与首次命中爆炸（2026-10-21）

- 原生机理：已确认。目标 `SubsystemProjectiles.Update` 在碰撞后仍会按命中面把速度乘以
  `-0.3/0.3` 形成反弹；`ProjectileStoppedAction.Disappear` 只在速度低于停止阈值后执行，不能保证命中即爆。
- 炮弹外观：已确认（源码/编译）。新增内部 ID 926 `TankShellBlock`，复用目标运行时
  `Models/Snowball`/`Snowball` 网格，不复制或打包游戏模型；纯黑绘制，使用原生 0.3 投射物尺寸的
  3.5 倍比例，并从创造栏枚举中隐藏。
- 命中处理：已确认（代码/ABI/XDB）。新增 `SCIEPortTankShellBehavior`，在首次 terrain/body 碰撞
  回调中按命中格触发已有引信、安全包络和压力 2160 爆炸，随后从所有权表移除并标记 projectile 删除；
  `ProjectileRemoved` 不会重复爆炸。
- 数据守卫：已确认。ID 926 未与 260 个原生方块常量或本工程 ID 冲突；完整构建要求行为已挂入
  Project，并固定 `DisintegratesOnHit=TRUE`、`IsStickable=FALSE`、`ProjectileDamping=1`。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir E:\SCNET\SCNETx25.01.17
  -Configuration Release` 完成 Kelly 11、ATV 32、越野车 20、快艇 16、Tank 规则、net472、五份 XDB、
  模型/PNG/清单及禁带 DLL 校验，0 warning、0 error。`artifacts/SCIEPort.netmod` 为 392,066 字节，
  SHA-256 `946D2E35BF197B9A4234CFCCD7C6FF8698CA8A655DC6242FA5BA30C215215F2D`，版本 0.12.3。
- Windows 游戏运行：待验证。遵照用户要求，本机未启动游戏。
- Android 7723：待验证。需验证黑色球形炮弹尺寸和可见性，并分别命中石头、木材、玻璃、斜面、
  实体及水面，确认首次碰撞爆炸且无可见反弹、无重复爆炸。
- 多人联机：不支持，结论不变。

## 0.13.0 首个狐狸生物移植验证（2026-10-21）

- 上游基线：已确认。`SurvivalcraftTemplateModForAPI` 固定为
  `a8a9f09aea2ede595b2d677f10907772a2a716c3`；`AdvancedGltfFoxModForSC`
  固定为 `82c1ea541751045804968a71216f9153e2dd400e`。两个仓库 LICENSE 均为 MIT。
- 素材许可：已确认/部分待验证。模板 `Fox.gltf` 自述为 CC BY 4.0
  第三方模型；高级 `Fox2.glb` 没有内嵌原始出处。本轮均未复制或打包，包内
  `Fox.dae`/`Fox.png` 为项目脚本从零生成。
- 目标 ABI：已确认。`Test-Environment.ps1` 对固定 SHA-256 的
  x25.01.17 程序集反射确认 `ComponentCreature`、
  `ComponentFourLeggedModel.SetModel`、`ComponentCreature.ConstantSpawn` 和
  `SubsystemCreatureSpawn.SpawnCreature(string, Vector3, bool)`；260 个原生
  Block.Index 中未占用 927。
- XDB：已确认（静态）。`Test-Database.ps1` 扫描六个 XDB 通过；
  `Creatures.xdb` 使用真实原版 Entities/BlockBehaviors GUID，实体继承目标
  Wolf GUID，生成行为正确挂入 Project，没有声明 `CreatureEggData`。
- 模型/贴图：已确认（离线）。目标 `Engine.Media.ModelData.Load` 实际导入
  `Fox.dae` 为 6 bones/13 meshes，必需骨骼均存在；`Fox.png` 为 32×8、四种
  全不透明颜色，包内引用与 UV 结构检查通过。
- 自动回归：已确认。Kelly 11、ATV 32、越野车 20、快艇 16、Tank 规则测试
  全部通过；`git diff --check` 待提交前复核。
- Release / `.netmod`：已确认。执行
  `Build-NetMod.ps1 -Configuration Release` 完成环境、net472、XDB、目标模型
  导入、PNG、包清单和禁带 DLL 校验，0 error。最终产物 398,264 字节，SHA-256
  `0440DFFF7B960B346D87C4DB3ED3F2E72575D8AA921C465CDC44E9A68995D47D`，版本 0.13.0。
- Windows 游戏运行：待验证。遵照用户要求，本机未启动游戏。
- Android 7723：待验证。需验证创造栏图标、生成、模型比例、UV、四足动画、
  AI、碰撞、死亡和退出重进恢复；不得因编译或离线导入通过标记为兼容。
- 自然生成：不支持。第一阶段没有添加任何自然生成注册或地形 Hook。
- 多人联机：不支持。普通 Client 不会在本地创建狐狸，但尚未实现请求、服务端
  确认、实体复制和断线状态专项协议。

## 0.14.0 玉米作物垂直切片（2026-10-21）

- 自动回归：已确认。离线规则测试全绿——Kelly 11、ATV 32、越野车 20、快艇 16、
  Tank 规则、Ecology 25，新增 **Crops 26**（尺寸掩码往返、掩码外位保留 0x40、
  成熟阈、生长间隔干 8/水利 6/水肥 4/低温 12/高温 3、放置需顶面土壤、收获 1 棒
  + 2 种、权限闸 `!isClient`）。Crops.Tests 与 Ecology.Tests 均已接入
  `Build-NetMod.ps1`（修正兔子阶段遗留的 Ecology.Tests 未接线空档）。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 0
  compile warning/error（`TreatWarningsAsErrors` 开启），DATABASE VALIDATION
  PASSED，44 条目（新增 `Assets/Blocks/Crops.csv`、`Assets/Database/Crops.xdb`、
  `Assets/Textures/Corn.png`），产物 406,085 字节，SHA-256
  `77376DC4506B0891F0F0B524C2DD1C2FD7D2F1FAC3B146F8932EBA903C12DAD2`。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.14.0.0`，
  `ProductVersion` = `0.14.0+c325d213e5bd133b52c0f54db3d5466e3103ea9d`。
- 图集取证：已确认（原生资产，非自证）+ 待验证（自绘渲染）。方块面网格 slot→
  像素公式（每行 16 格 / 32×32，容量 256）已从游戏自带 `Blocks.png`（512×512
  RGBA）对 5 个原生方块语义颜色取样确认；自绘 `Corn.png` 结构断言（尺寸/格式/
  各 slot 不透明像素/留空 slot）通过，但实际加载采样待真机验证。
- Windows 游戏运行：待验证。遵照要求本机未启动游戏；种植、逐阶段生长轮询、
  成熟收获掉落、存读档均未运行。
- Android 7723：待验证。玉米三块渲染、贴图、alpha 测试、创造栏图标、生长动画、
  收获与退出重进恢复均需真机新世界验证，不得因编译或离线测试通过标记为兼容。
- 多人联机：待验证。轮询行为已在 `WorkType.Client` 直接返回，仅权威端推进，
  但真实主机/客户端同步与生长一致性未实测。

## 0.15.0 竹子作物垂直切片（2026-10-21）

- 自动回归：已确认。离线规则测试全绿——Kelly 11、ATV 32、越野车 20、快艇 16、
  Tank 规则、Ecology 25、Crops 26，新增 **Bamboo 25**（基段位往返/幂等、掩码外
  位 0x40 与基位共存、上段判定、`CanExtend` 上下界、间隔干暖 3/水利 2/低温 6/
  水寒 5、放置需顶面有效基座、砍伐每段掉 1、权限闸 `!isClient`）。
  Bamboo.Tests 已接入 `Build-NetMod.ps1`。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 0
  compile warning/error（`TreatWarningsAsErrors`），DATABASE VALIDATION PASSED，
  45 条目（新增 `Assets/Blocks/Bamboo.csv`、`Assets/Database/Bamboo.xdb`、
  `Assets/Textures/Bamboo.png`），产物 SHA-256
  `CDABF44485DEA3BEC017BA80FE490C3820E60C7FA618BF45B67CFCD239BA40EA`。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.15.0.0`，
  `ProductVersion` = `0.15.0+758712cc...`（玉米 commit c325d21 之后）。
- 实心立方体 API 取证：已确认。反射 x25.01.17 实测
  `GenerateCubeVertices(...,TerrainGeometrySubset[])` + `DrawCubeBlock(...,Texture2D)`
  重载存在，`SoilBlock/SandBlock/DirtBlock` 均有公开静态 `Index`。
- 自绘图集：结构已确认（打包断言 512×512 RGBA、slot 0..2 有像素、slot 2 全 1024
  不透明、slot 5 全透明）；真机采样/alpha/图标 待验证。
- Windows 游戏运行：待验证。本机未启动游戏；种植、逐段堆叠、砍伐塌落、建材放置、
  存读档均未运行。
- Android 7723：待验证。两方块渲染、生长、塌落、建材碰撞与退出重进均需真机新世界
  验证，不得因编译或离线测试通过标记为兼容。
- 多人联机：待验证。轮询已在 `WorkType.Client` 直接返回，仅权威端堆叠，真实同步
  一致性未实测。

## 0.16.0 亚麻作物垂直切片（2026-10-21）

- 自动回归：已确认。离线规则测试全绿——Kelly 11、ATV 32、越野车 20、快艇 16、
  Tank 规则、Ecology 25、Crops 26、Bamboo 25，新增 **Flax 29**（尺寸掩码往返、
  掩码外位 0x40 保留、成熟阈、间隔干 7/水利 5/水肥 3/低温 13/高温 6/理想 2、
  放置需顶面土壤、收获 2 纤维 + 1 种子、权限闸 `!isClient`）。Flax.Tests 已接入
  `Build-NetMod.ps1`。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 0
  compile warning/error（`TreatWarningsAsErrors`），DATABASE VALIDATION PASSED，
  47 条目（新增 `Assets/Blocks/Flax.csv`、`Assets/Database/Flax.xdb`、
  `Assets/Textures/Flax.png`），产物 SHA-256
  `6A9C19EDE0692B7DED34DEF2E0AF7E0F83FE1F70FF88FA409170FC66F3CF798B`。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.16.0.0`，
  `ProductVersion` = `0.16.0+13b7579f...`（竹子 commit 之后）。
- 自绘图集：结构已确认（打包断言 512×512 RGBA、slot 0..8 有像素、slot 12 全透明；
  生成器自检阶段 0..7 不透明像素单调增长）；真机采样/蓝花渲染/图标 待验证。
- Windows 游戏运行：待验证。本机未启动游戏；种植、逐阶段生长、成熟收获（纤维 +
  可重种种子）、掉落、存读档均未运行。
- Android 7723：待验证。两方块渲染、贴图、种植交互、生长轮询、收获与退出重进恢复
  均需真机新世界验证，不得因编译或离线测试通过标记为兼容。
- 多人联机：待验证。轮询已在 `WorkType.Client` 直接返回，仅权威端推进，真实同步
  一致性未实测。

至此第一批资源（玉米、竹子、亚麻 + 前置的狐狸/兔子）基础功能全部落地并单独提交，
均处于「静态/离线已确认、真机待验证」状态，等待统一联网/真机验证阶段。

## 0.17.0 自然生成 spawner 垂直切片（2026-10-21）

- 自动回归：已确认。离线规则测试全绿——Kelly 11、ATV 32、越野车 20、快艇 16、
  Tank 规则、Crops 26、Bamboo 25、Flax 29，Ecology 由 25 增至 **37**（新增 12 条：
  几率单调/上下界、`FoxSpawnChancePercent<RabbitSpawnChancePercent`、每块预算到限/越限）。
  本阶段实测发现 `ChanceMet(-1,100)` 因 `chance>=100` 短路先于 roll 越界守卫而误判命中，
  已将 roll 越界守卫置于短路之前并补断言，重跑 Ecology 37/37 通过。
- 静态 ABI 取证（先取证再动手）：已确认。反射 x25.01.17 实测
  `TerrainChunk.GetTemperatureFast/GetHumidityFast→Int32`、`Coords.X/Y`、`Origin.X/Y`、
  `GetTopHeightFast/GetCellValueFast`、`SubsystemGameInfo.WorldSeed→Int32`、
  `SubsystemCreatureSpawn.SpawnCreature(string,Vector3,bool)` 均存在；`Game.Random(seed).Int`
  沿用 Kelly 已验证用法；实体类型与狐/兔生成器一致全限定 `GameEntitySystem.Entity`，
  `Random` 全限定 `Game.Random` 规避 Engine/Game 二义。
- 生成器接线：已确认（代码）。复用已验证的 `OnTerrainContentsGenerated(TerrainChunk)`
  块生成钩子，未新增地形写入路径；`CreatureWorldSpawn` 不注册独立 XDB/CSV/GUID，
  改由狐/兔 `Subsystem...SpawnBlockBehavior.Load` 各调 `SetProject(Project)` 缓存子系统。
  加载器内植物散布与生物生成各自 `try/catch` 并 `Log.Error` 记录（不吞异常）。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 0 compile
  warning/error（`TreatWarningsAsErrors`），DATABASE VALIDATION PASSED，51 条目（本阶段
  无新增包内文件，复用 `Assets/Database/Creatures.xdb`、`Creatures.csv`），产物
  SHA-256 `9F12EF87A85C6304B1103EBCB0F1F1C7AB0B2BEF6CF4DF094EAD744A03153B90`
  （413,808 字节）。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.17.0.0`，
  `ProductVersion` = `0.17.0+719fa2b7...`（亚麻 commit 之后、本阶段提交前工作树）。
- 生成器决策（离线纯逻辑）：已确认。种子确定性 `GetChunkSeed(WorldSeed, Coords.X/Y)`、
  权限闸 `!isClient`、每块预算 2、狐上限 3/兔上限 6、栖息度（温度/湿度/自然地面/树冠）
  全部委托 `EcologyRules`。
- 实体生成激活（生成期 `SpawnCreature`）：**待验证**。静态 ABI 与纯规则已确认，但在块生成
  回调内造实体能否在 Windows/Android 7723 稳定成功、不崩、不阻塞生成、不产生未同步实体
  尚未观测；按要求不提前宣称已修复。
- 已知缺口：生物死亡回收（存活计数递减）未接线，计数只增不减并钳到上限——最坏是过早停止
  生成（保守安全）而非过度繁殖；死亡事件接线留待后续阶段。
- Windows 游戏运行：待验证。本机未启动游戏；自然生成时机、生成实体存活、存读档、卸载均未运行。
- Android 7723：待验证。低端机性能、上限表现、与原生生物群系共存、退出重进恢复均需真机新世界
  验证，不得因编译或离线测试通过标记为兼容。
- 多人联机：待验证。已拒普通客户端生成，主机权威生成后向客户端的实体同步、房主/加入者一致性
  未实测。
- 生态互动（狐追捕兔）：待验证（未接线）。`IsEligiblePredation` 纯谓词已测，实际追捕仍委托
  原生 Wolf 衍生 AI，本阶段不接线，留作独立阶段。


## 0.18.0 生态互动：狐追捕兔（数据式委托原生 Wolf AI，2026-10-22）

- 自动回归：已确认。离线规则测试全绿——Kelly 11、ATV 32、越野车 20、快艇 16、
  Tank 规则、Crops 26、Bamboo 25、Flax 29，Ecology 由 37 增至 **47**（新增 10 条
  捕食接线断言，核心不变量「狐 `AutoChaseMask` 必须覆盖兔 `Category`」「狐
  `ChaseNonPlayerProbability` 必须高于狼基线 0.03」，另含 `IsCategoryChased`
  对 `"0"`/null/空/大小写/逐段 trim 的边界）。
- 捕食机制取证（先取证再动手）：已确认。反射 x25.01.17 确认原生
  `Game.ComponentChaseBehavior` 拥有 `FindTarget()`/`ScoreTarget(ComponentCreature)`/
  `IsTargetInAttackRange`，字段 `m_autoChaseMask : Game.CreatureCategory`；
  `Game.CreatureCategory` 为 `[Flags]`。再用 `Game.SurvivalCraftModEntity.GetDecipherStream`
  解出 `Content.scpak` 内真实 `Assets/Database.xml`（463,610 字节，987 条目）实测：基类
  `ChaseBehavior`(`31894441-…`) 默认 `AutoChaseMask="LandOther, Bird"`、
  `ChaseNonPlayerProbability=0`；`Wolf`(`49a9845c-…`，狐继承父) 只覆写
  `ChaseNonPlayerProbability=0.03`；`Alpaca`(`8e62c6e4-…`，兔继承父) `Category="LandOther"`。
  据此狐本就把 LandOther 列为可追对象、兔本就在其猎物集合内。
- 不臆造 API：已确认。`Database.xml` 基类 `ChaseBehavior` 参数集不含 `IsAttack`
  （`m_isAttack` 为运行时字段而非可序列化模板参数），本阶段未在模板里写 `IsAttack`；
  咬击伤害来自狐继承的狼 `Miner.AttackPower=1` 与追捕进入攻击距离后的原生结算。
- 数据式接线（委托原生 AI）：已确认（代码/数据）。仅在 `SCIEPortFox` `EntityTemplate`
  增加一个 `ChaseBehavior` `MemberComponentTemplate` 覆盖：`AutoChaseMask="LandOther"`
  （锁定陆生猎物，不再顺带含基类默认 Bird）与 `ChaseNonPlayerProbability="0.35"`
  （狼基线 0.03 过低几乎不主动猎非玩家动物，提高使捕食可观察）。不写任何 C# 转向/
  寻路/攻击逻辑，全部交给原生 `ComponentChaseBehavior`；匹配方式与工作区既有覆盖一致
  （`Name` 关联继承组件、`Parameter` 按 `Name` 覆写字段、各用唯一 Guid）。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 0 compile
  warning/error（`TreatWarningsAsErrors`），DATABASE VALIDATION PASSED，51 条目（本阶段
  无新增包内文件，改的是既有 `Assets/Database/Creatures.xdb`），产物
  SHA-256 `C063A77AE2E9F204154800D88001089350339F58A4CE7E7FEE8D496A098A61C8`
  （414,365 字节）。
- 打包校验：已确认。`Build-NetMod.ps1` 对 `SCIEPortFox` 断言存在 `ChaseBehavior` 覆盖、
  其 `AutoChaseMask` 逗号集合含 `LandOther`、`ChaseNonPlayerProbability` 可解析为 float
  且 > 0.03；缺失或过小即抛错。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.18.0.0`，
  `ProductVersion` = `0.18.0+c5ba1de...`（自然生成 spawner commit 之后、本阶段提交前工作树）。
- 实机捕食激活：**待验证**。静态/数据 ABI 与纯规则已确认，但狐在真机是否确实发现、追捕
  并杀死兔、0.35 概率的手感与频率、与羊群互助/逃跑行为的交互、退出重进一致性，均未在
  Windows 客户端或 Android 7723 观测；按要求不提前宣称已修复。
- Windows 游戏运行：待验证。本机存在可运行的 `Survivalcraft.exe`（x25.01.17），但本阶段
  未启动游戏实测捕食行为。
- Android 7723：待验证。低端机上捕食 AI 的开销、可见性与稳定性需真机新世界验证，不得因
  编译或离线测试通过标记为兼容。
- 多人联机：待验证。追捕/攻击由实体权威端（Local 或主机/服务端）仿真，普通客户端不本地
  生成实体；权威端捕食结果向客户端的实体状态同步、房主与加入者观感一致性未实测。

至此自然生态与资源扩展的「基础功能 + 自然生成 + 生态互动（狐→兔）」均落地并单独提交，
处于「静态/数据 ABI 与离线测试已确认、实机行为待验证」状态，等待统一的 Windows +
Android 7723 联网/真机验证阶段。


## 0.19.0 批次2首片：向日葵作物（2026-10-22）

- 自动回归：已确认。离线规则测试全绿——新增 `SCIEPort.Sunflower.Tests` **33** 条
  （DATA 位往返/钳制保外位、成熟阈值、生长间隔含“冷减速>暖加速”温季签名、光照阈值
  10>亚麻 8 且 ≤15、顶面土壤放置、收获 4 食籽+1 可重种籽、权限闸）。既有套件随全链
  构建一并通过：Kelly 11、ATV 32、越野车 20、快艇 16、Tank 规则、Crops 26、Bamboo 25、
  Flax 29、Ecology 47。向日葵测工程已接入 `Build-NetMod.ps1`。
- 复用与取证（先取证再动手）：已确认。镜像亚麻切片（Rules/Blocks/Subsystem/CSV/XDB/
  atlas/Build 校验）；枚举 `Index = 9xx` 确认作物带止于 935、936/937 空闲；从真实
  `Database.xml` 检索确认原版无 sunflower/chicken/bee/apple（批次2皆 clean-room）；
  以 `KellyFruitBlock`（实为 `Block` 子类、可食性纯由 CSV `DefaultNutritionalValue` 驱动、
  已证 Android 可跑）为对照给种子设 Food/nutr 0.12/rotPeriod 160，不臆造食性 ABI。
- XDB/CSV：已确认。Sunflower.xdb 行为模板 `SCIEPortSunflowerBehavior` 继承原生 pollable 基
  `fefb9590-…`、`Class` 绑 `SCIEPort.Features.Sunflower.SubsystemSunflowerBlockBehavior`、
  Project 成员挂该行为 Guid；三个新 Guid 由 `randomUUID()` 生成全局唯一，仅复用允许重复的
  容器根。Sunflower.csv 由 Node 按列名从亚麻模板派生（禁手抄 CJK），UTF-8 无 BOM、CRLF；
  植株 Crops/可放/slot0、瓜子 Food/可放/slot8/nutr>0。DATABASE VALIDATION PASSED。
- 自绘图集：结构已确认。`New-SunflowerAssets.ps1` 产 `Sunflower.png` 512×512
  Format32bppArgb，slot 0..7 生长阶段 + slot 8 瓜子，其余透明；打包逐格断言 0..8 非空、
  slot 12 全透明（自检 slot 计数 0..8 递增 28→118，slot12=0）。真机渲染/开花/图标 待验证。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 exit 0
  （`TreatWarningsAsErrors` → 0 warning / 0 error），54 条目（新增
  `Assets/Blocks/Sunflower.csv`、`Assets/Database/Sunflower.xdb`、`Assets/Textures/Sunflower.png`），
  产物 417,793 字节，SHA-256
  `C08B52F2ECB9E8E31C6A5C1E1EA7A9B79ABDD6E4BAE69B4A36606763EB58D8C6`（磁盘复核一致）。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.19.0.0`，
  `ProductVersion` = `0.19.0+5b793cf...`（捕食 commit 之后、本阶段提交前工作树）；二进制内
  确含五个向日葵符号（`GetTypes` 因 net472 DLL 引用 Engine/Game 无法在本机 PS 加载而抛
  ReflectionTypeLoadException，属探测方式局限，非构建问题；改用符号串扫描确认已编译进 DLL）。
- 已知缺口：批次2其余三项（鸡=新实体、苹果=树+果实新结构、蜂=飞行/群体风险最高）尚未开始；
  向日葵种子目前仅提供营养值，尚未接入“喂鸡/蜂”等跨切片互动（留待对应切片落地）。
- Windows 游戏运行：待验证。本机未启动游戏；种植、逐阶段生长、成熟收获、吃籽回饥饿、
  存读档、卸载均未运行。
- Android 7723：待验证。两方块渲染、贴图、种植交互、生长轮询、收获与退出重进恢复均需真机
  新世界验证，不得因编译或离线测试通过标记为兼容。
- 多人联机：待验证。轮询已在 `WorkType.Client` 直接返回，仅权威端推进，真实同步一致性未实测。

## 0.20.0 批次2第二片：鸡生物（复用生物切片管线，手动生成器阶段，2026-10-22）

- 自动回归：已确认（既有套件不变、全链绿）。本阶段为**生物切片**，与已验证的狐/兔同路径——
  不新增 net8 单测工程（狐/兔先例即无独立每生物测，靠 `Build-NetMod.ps1` 的**目标引擎离线导入
  `ModelData.Load`** 逐骨骼/网格校验 + XDB/CSV/打包断言兜底）。既有套件随全链构建一并通过且
  计数不变：Kelly 11、ATV 32、越野车 20、快艇 16、Tank 规则、Crops 26、Bamboo 25、Flax 29、
  Sunflower 33、Ecology 47。
- 复用与取证（先取证再动手）：已确认。逐字镜像狐/兔生物切片七件套（EntityTemplate 覆写 7 组件 /
  clean-room COLLADA 六骨骼 / 32×8 四色 PNG / SpawnBlock / SubsystemBlockBehavior / CSV 行 /
  构建校验）。反射前已从真实 `Database.xml` 检索确认原版无 chicken/hen/rooster（clean-room）。
  枚举 `Index = 9xx` 确认作物带止于 937、938 空闲、995+ 载具保留；鸡取 938、DisplayOrder 911。
  鸡继承 Alpaca（`8e62c6e4-…`）得 `Category=LandOther`，数据层天然落入狐 `AutoChaseMask`
  捕食目标集（仅记录结论，追捕仍待真机）。
- 四足 rig 适配：已确认。鸡仅两腿，但保留原生强制六骨骼完整性（Body/Head/Leg1-4）：前二骨骼挂
  可见腿、后二骨骼挂靠后短腿，读作鸟 stance。`Build-NetMod.ps1` 用目标 `Engine.Media.ModelData.Load`
  实测导入 `Chicken.dae` 为 **6 bones / 10 meshes** 并逐骨骼名校验、Y_UP 断言；`New-ChickenAssets.ps1`
  产 `Chicken.png` 32×8 四色不透明，Build 断言每像素 A=255、恰 4 种 ARGB（白/红/橙/暗）。
- XDB/CSV：已确认。`Creatures.xdb` 加 `SCIEPortChicken` 实体（覆写 7 组件、DisplayName「SCIE 鸡」、
  ModelName/TextureOverride 指向 Chicken、AutoDespawn False、不注册原生 CreatureEggData）+ 行为
  `SCIEPortChickenSpawnBehavior`（继基 `fefb9590-…`、Class 绑 `SCIEPort.Features.Creatures.
  SubsystemChickenSpawnBlockBehavior`）+ Project 成员；实体/行为/成员各用 `randomUUID()` 全局唯一，
  仅复用允许重复容器根。`Creatures.csv` 鸡行由 Node 按列名从**已验证兔行**派生（`鸡` 字直接取自
  xdb 已提交 DisplayName，禁手抄 CJK），UTF-8 无 BOM、CRLF。DATABASE VALIDATION PASSED。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 exit 0
  （`TreatWarningsAsErrors` + `GenerateDocumentationFile` → 0 warning / 0 error），54 条目（新增
  `Assets/Models/Chicken.dae`、`Assets/Textures/Chicken.png`），产物 421,326 字节，SHA-256
  `246CFD35A066D90BAE2116E293FAD4A320D9540BD45E668C991A450F434EEDC9`（磁盘复核一致）。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.20.0.0`，`ProductVersion` =
  `0.20.0+2151279...`（SourceRevisionId 取构建时 HEAD，即向日葵 commit 之后、本阶段提交前工作树）；
  符号串扫描确认 `ChickenSpawnBlock`/`SubsystemChickenSpawnBlockBehavior`/`SCIEPort.Features.Creatures`
  已编译进 DLL（`GetTypes` 因 net472 DLL 引用 Engine/Game 无法在本机 PS 加载而抛
  ReflectionTypeLoadException，属探测方式局限、非构建问题）。
- 已知缺口：本阶段鸡仅**创造栏手动生成器**，`Load` 刻意不调 `CreatureWorldSpawn.SetProject`，
  不接自然生成；不接线吃籽/下蛋等跨切片互动（避免臆造 ABI）。批次2剩余两项（苹果=树+果实新结构、
  蜂=飞行/群体风险最高）尚未开始。
- Windows 游戏运行：待验证。本机未启动游戏；图标方块渲染、使用生成、行走/群居/逃跑 AI、碰撞、
  死亡与存读档均未运行。
- Android 7723：待验证。图标、模型、UV、程序化步态、碰撞、生成与退出重进恢复均需真机新世界验证，
  不得因编译或离线导入校验通过标记为兼容。
- 多人联机：待验证。生成已在 `WorkType.Client` 直接返回，仅权威端生成实体，真实同步一致性未实测。

## 0.21.0 批次2第三片：苹果结果实植物（复用作物管线 + 野果结果位）

- 架构选型：已确认。用户选定「复用结果实植物范式（低风险）」。苹果 = 成熟前按已验证亚麻/
  向日葵的 DATA 低位分阶段生长，成熟后按已审计 `WildBerryPlantBlock` 的 Dedicated 结果位
  （DATA bit 3、`GetFruiting/SetFruiting`、季节日驱动、破坏结果丛掉果）承载可摘果实。完整
  sapling→树干体需未反编译的私有 `Game.SubsystemSaplingBlockBehavior`/Saplings ParameterSet，
  本阶段明确不支持。反射前已从真实 `Database.xml` 检索确认原版无 apple（clean-room）；枚举
  `Index` 确认作物带止 937、938 鸡、939/940 空闲、995+ 载具保留，苹果植株取 939、果实取 940。
- 温带作物签名：已确认（非向日葵换名）。基础间隔 10（木本慢于一年生 8）、水/氮各 −2、冷（≤2）+6
  硬冻停摆、普通温暖**不加速**（对照向日葵暖 ≥12 −2）；`MinLightToGrow=10` 全日照；仅秋季结果季
  且成熟方结果（`ShouldBearFruit = 成熟 && 结果季`）。
- 纯逻辑离线测试：已确认。`tests/SCIEPort.Apple.Tests`（net8，无游戏依赖，`dotnet run` exit 0）
  **49 断言**：size 0..7 往返、越界钳制且保结果位、结果位往返、结果位与 size 独立、成熟阈值、
  生长间隔（10/8/6/16 + 温带「热==温和、冷>温和」与「冷减速>暖加速」对照 + 下限 1）、光照
  （==10 且 >8、≤15）、结果季门、放置（顶面&&土壤）、收获（2 果 + 1 重种株）、权限闸 `!isClient`。
- 自绘图集：结构已确认。`New-AppleAssets.ps1` 产 `Textures/Apple.png` 512×512 Format32bppArgb、
  16×16 格 32px；slot 0..7 生长（绿芽→幼苗→木质丛→树冠）、slot 8 结果态缀红果、slot 9 单枚苹果，
  其余透明。Build 逐格像素断言 0..9 非空（自检不透明计数 slot0=30→slot7=408、slot8=425、slot9=153、
  slot12=0）、slot12 全透明。真机渲染/图标待验证。
- XDB/CSV：已确认。`Apple.xdb` 加行为 `SCIEPortAppleBehavior`（继原生 pollable 基 `fefb9590-…`、
  `Class` 绑 `SCIEPort.Features.Apple.SubsystemAppleBlockBehavior`）+ Project 成员；行为/Class/成员
  各用 `randomUUID()` 全局唯一，仅复用允许重复容器根（`00c97f0f-…`/`85023bf8-…`）。曾修一处手抄
  遗留——Project 成员 `InheritanceParent` 初指废弃 Guid，已全量替换为 `d7c6e2aa-…` 并复核。
  `Apple.csv` 初生成缺 79 列表头且为 LF，已 Node 从已验证 `Sunflower.csv` 取纯 ASCII 表头前置两数据行、
  改 UTF-8 无 BOM、CRLF（CR=行=3、每行 79 列）：植株 `ApplePlantBlock;苹果树;Crops;…;339;…slot0`、
  果实 `AppleBlock;苹果;Food;…;340;…nutr 0.13;…rot 160;…slot9`。DATABASE VALIDATION PASSED。
- Release / `.netmod`：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 exit 0
  （`TreatWarningsAsErrors` + `GenerateDocumentationFile` → 0 warning / 0 error），`.netmod` zip 实测
  **59 条目**（requiredEntry 校验清单 57 项，另有 modinfo/SCIEPort.dll/THIRD-PARTY-NOTICES 及未逐项校验的既有资产；含新增
  `Assets/Blocks/Apple.csv`、`Assets/Database/Apple.xdb`、`Assets/Textures/Apple.png`），产物 425,632
  字节，SHA-256 `30C62468FF6D58EE3734BABD6AB3AEEF57AED013658F040E82923E4DD37DE038`（磁盘复核一致）。
- DLL 版本反射：已确认。`[AssemblyName]`/`FileVersion` = `0.21.0.0`，`ProductVersion` =
  `0.21.0+8eac0a4…`（SourceRevisionId 取构建时 HEAD）。按「命名空间串 + 裸类型名分别匹配」的
  latin1 符号扫描确认 `SCIEPort.Features.Apple` 与 `AppleRules/ApplePlantBlock/AppleBlock/
  SubsystemAppleBlockBehavior/AppleTextures/ApplePlacement/GetAppleGrowthInterval/ShouldBearFruit/
  GetAppleYield/MinLightToGrow` 均已编译进 DLL（连写全名探测为假阴，因 net472 元数据将 namespace 与
  name 分列堆存储；同名 sunflower sanity 通过证探测法有效）。
- 已知缺口：本阶段苹果仅「可种植/生长/结果/摘取的静态数据切片」，未接跨切片互动（如鸡啄食苹果/籽、
  蜂授粉对结果的加成——蜂本身尚未开始）。批次2剩余一项（蜂=飞行/群体，风险最高）尚未开始。
- Windows 游戏运行：待验证。本机未启动游戏；种植、逐阶段生长、成熟转结果季、摘果/掉果、吃苹果回饥饿、
  存读档、卸载均未运行。
- Android 7723：待验证。两方块渲染、贴图、种植交互、生长/结果轮询、季节判定、收获与退出重进恢复均需
  真机新世界验证，不得因编译或离线测试通过标记为兼容。
- 多人联机：待验证。轮询已在 `WorkType.Client` 直接返回、仅权威端推进生长/结果，真实同步一致性未实测。

## 0.21.1 联机权限加固

- 权威模型取证：已确认。反射真实 `Survivalcraft.exe` 得 `Game.NetWork.WorkType` =
  `Local=0` / `Server=1` / `Client=2`，权威端为 `Local||Server`；目录含 `LiteNetLib.dll`+`MessagePack.dll`
  证实真 client/server 架构。据此把全部「改世界/生成实体」路径统一到「Client 让位」。
- 对称权限闸补齐：已确认（12 处，Release 0 warning / 0 error）。5 作物 `OnNeighborBlockChanged` 自毁
  （Apple/Sunflower/Corn/Flax/Bamboo）补 `WorkType.Client → return`；6 载具生成 `OnUse`（ATV/越野/蒸汽船/
  飞艇/轨道车/坦克）补 `WorkType.Client → return true`（镜像生物生成器）；铁轨 `OnBlockAdded` 自动连接
  `ChangeCell` 补 `Client → return`。各文件加 `using Game.NetWork;`。DATABASE VALIDATION PASSED。
- 载具联机现状：分类记录。坦克/轨道车/飞艇控制 `WorkType != Local` 硬锁单人，联机**不支持**（非未测）；
  ATV/越野/蒸汽船/双人座为联机感知代码，**待验证**。上游 Kelly 植物 neighbor 反应沿用原逻辑，本次**未**加固，
  列为同类待评估项。
- 部署约束：同一 `SCIEPort.netmod`（0.21.1）须主机与每个客户端同版本安装，否则未知 ID 缺失端报错。
- 构建 / DLL：已确认。`Build-NetMod.ps1 -GameDir 'D:\SCNET'` 全程 exit 0，59 条目，`FileVersion`=`0.21.1.0`、
  `ProductVersion`=`0.21.1+f3e4ffc`；产物 425,885 字节，SHA-256
  `0930726234B4D38092E9CA6E73C3191DE3BE35FF52DB004F731BF26E4F8C0717`（磁盘复核一致）。
- 运行时联机同步：待验证。静态审计只证明「代码仅权威端写世界」，无法证明同步包实际行为；作物 DATA/实体生成
  回同步、`OnUse`/`OnNeighborBlockChanged` 触发端、载具物理跨端一致均需主机+客户端两台实测（见 COMPATIBILITY
  0.21.1 三档实测清单）。Windows/Android 7723 联机均未开测。

## 0.23.0 荒野探索者 X1 摩托外观 V2

- 生成可复现：已确认。`scripts/New-AtvAssets.ps1 -ProjectRoot <repo>` 从纯参数化几何核（Frustum/Tube/Loft/
  Torus/ArcPlate/BoxA，内嵌 C#5）确定性产出 `src/SCIEPort/Assets/Models/ATV.dae` 与
  `src/SCIEPort/Assets/Textures/ATV.png`；不再堆叠小立方体模拟圆。旧 12 部件资产备份于
  `artifacts/backups/atv-pre-x1/`（gitignore，仅本地）。
- 部件与面数：已确认。13 个独立 geometry：FrontWheel 600 / RearWheel 600 / FrontFork 172 / Handlebar 220 /
  Headlight 60 / Frame 348 / Engine 252 / FuelTank 60 / Seat 60 / SidePanels 24 / Exhaust 136 / Swingarm 660 /
  Fenders 160，合计 **3352 三角面**（移动端预算 6000，构建断言强制）。
- 目标导入：已确认。`Build-NetMod.ps1` 反射目标 `Engine.Media.ModelData.Load` 实测 **1 bone / 13 meshes**，
  低于 SCNET 七骨骼实例着色器上限；单 identity `ATV` 场景节点、Y_UP、变换烘焙均通过断言。
- 包围盒：已确认。X [-0.371265, 0.371265]、Y [0.003218, 1.187]、Z [-1.286782, 1.286397]，完全落入
  `1.1,1.25,2.6` ComponentBody；碰撞/骑乘/联机/存档代码零改动，Block 923 与 `SCIEPortATV` GUID 不变。
- 贴图：已确认。64×64 不透明材质图集、33 色（断言上限 96），16 个带 1-texel 内缩的区域（橙/碳黑/银/铬/
  橡胶/座椅/灯等）；UV 全部位于 [0,1] 且逐区域隔离，构建断言逐 geometry 校验 accessor 步长、浮点个数、
  索引范围与 triangles count 一致性。
- 离线验收预览：已确认。`scripts/Render-AtvPreviews.ps1` 输出 7 视角 ×（白模/彩色）共 14 张于
  `artifacts/previews/atv-x1/`；目检 left/front/front45/rear45/top 均能识别为结构化越野摩托，排气管仅右侧、
  双座连续、油箱前宽后窄。
- 构建 / 打包：已确认。`Test-Environment.ps1 -GameDir D:\SC` 通过；`Build-WithPinnedSdk.ps1 -GameDir D:\SC
  -Configuration Release`（内部设 DOTNET_ROOT 指向 SDK 9.0.300 后转调 `Build-NetMod.ps1`）全程 exit 0，
  DATABASE VALIDATION PASSED，产物 **496,443 字节**，SHA-256
  `79D88624587E6AAACEB2E1BA1743A0220D7B5E4A4964F33358AE2D14B973F0A8`（提交后重建，DLL 内嵌本分支 HEAD）；
  包内 modinfo 版本 0.23.0。
- 上游资产恢复：环境备注。本工作区 `upstream/SCIE/`（gitignore 的授权第三方资产）曾被清空导致打包在
  「Missing authorized upstream asset」中断；用 `scripts/Restore-UpstreamFromPackage.ps1` 从用户自有上一版
  `SCIEPort.netmod` 还原 SteamBoat.png/Train.png/Cylinder.dae（逐字节同源）与 Minecart.dae（已归一化形态，
  构建对其 pass-through，包内结果与原版推导一致）。该目录不入库，正式环境仍应使用原始授权文件。
- Windows 游戏运行：待验证。本机未启动游戏；新外观在物品栏/世界/骑乘态的显示与旧结论不互相继承。
- Android 7723：待验证。13 部件新模型与 64×64 图集的物品栏图标、世界实体渲染、双人乘坐视觉、不同角度
  辨识度均需真机新世界验证；编译与离线预览通过不得标记为兼容。
- 多人联机：待验证。本次仅改视觉资产，未触碰座位/权威/同步代码；双人同乘显示一致性仍需双机实测。

## 0.23.1 世界绿色偏色修复

- 用户报告：缺陷复现描述。用户反馈「贴图正常，在世界里是绿色的」：物品栏图标与离线预览配色正确，
  但世界实体整车发绿。
- 机理取证：已确认。横向对比六类载具驱动组件的 `ComponentModel.DiffuseColor/EmissionColor`：越野/
  轨道/飞艇/蒸汽船均为 `Vector3.One` + 中性低自发光，坦克为近白 `(0.85,0.9,0.8)`；**仅 ATV** 沿袭旧版
  草绿 `(0.38,0.74,0.16)` + 绿自发光 `(0.04,0.06,0.02)`。世界实例渲染把绑定贴图乘以 DiffuseColor：
  橙 (0.90,0.49,0.13)×绿 → (0.34,0.36,0.02) 橄榄绿、银 (0.78)×绿 → (0.30,0.58,0.13) 中绿，与用户所见
  一致；物品栏图标烘焙进 `BlockMesh` 不乘该色，故「图标正常、世界发绿」。旧四色贴图时代该绿 tint 与
  素材配套，X1 橙/银图集下变为缺陷。
- 修复：已确认。`ComponentAtvDrive` 改 `DiffuseColor = Vector3.One`、`EmissionColor =
  (0.045,0.045,0.05,0)`（与其他载具同基线，保留夜间不纯黑保底）；Release 0 warning / 0 error。
- 构建 / 打包：已确认。`Build-WithPinnedSdk.ps1 -GameDir D:\SC -Configuration Release` 全程 exit 0，
  DATABASE VALIDATION PASSED；产物 **496,553 字节**，SHA-256
  `9AFE494D3F5E1206BAD68DDCE383E8B03DFDC011ADEC75ABB0F66EEA0F0808EB`；包内 modinfo 版本 0.23.1。
- Android 7723：待验证。需真机复验世界配色与图集一致（橙/碳黑/银可读）、夜间低光不纯黑；物品栏图标
  本就不受影响，无需复验。

## 0.24.0 载具激活密码闸（统一激活码 123456，主机校验按会话授权）

- 需求：功能落地。首次对任意 SCIE 载具「生成/驾驶/乘坐/开火」前弹触屏密码框，输入统一码 `123456`
  成功后本会话解锁全部七载具（ATV/蒸汽快艇/越野/飞艇/火车/车厢/T-34）；失败或取消**拒绝操作且不消耗物品**；
  主机与客户端都需授权、按真实玩家会话隔离、由主机校验，并覆盖已在场载具与坦克开火入口防绕过。
- UI ABI 取证：已确认（真实反射）。反射 x25.01.17 `Engine.dll` 得
  `Engine.Input.Keyboard.ShowKeyboard(String,String,String,Boolean,Action<string>,Action)`（public static、
  `passwordMode` 遮蔽）与 `Engine.Time.RealTime`（`Engine.Time` 上的 public static double 属性，作弹窗节流时基）。
  `Test-Environment.ps1` 初版用参数 `FullName` 连写串比对签名，因泛型 `Action<string>` 的 `FullName` 是
  程序集限定形式 `System.Action`1[[System.String, mscorlib, …]]` 而误判「未找到」；改为结构化逐参类型比对
  （`[Action[string]]` 等）后通过。
- 网络 ABI 取证：已确认（真实反射/编译）。原生 `IPackage` ID 连续占用 0..38，SCIE-Port 已用 240/241，
  **242** 空闲→新 `VehicleActivationPackage`；保留段断言扩为 `@(240,241,242)`。反射确认 `PackageManager.RegisterPackage`
  (public static)、`Client.GUID`、`NetNode.Server`、`NetNode.QueuePackage(IPackage)`。`PackageStreamWriter : BinaryWriter`、
  `PackageStreamReader : BinaryReader`，`Write(string)`/`ReadString()` 来自基类；环境脚本在派生类型枚举 `GetMethods`
  会因某未加载 `OpenTK` 重载解析抛异常，故改为断言基类继承+基类方法存在。
- 入口覆盖：已确认（代码/构建守卫）。六处生成 `OnUse` 在 `WorkType.Client` 早退后、`RemoveActiveTool` 前插
  `VehicleActivationService.EnsureActivated()` 拒绝闸；六处驾驶组件在主玩家判定内插同一闸（覆盖已在场载具）；
  坦克开火在 `bool wantsFire = TankRules.CanFire` 前置闸；`TankControlPackage` 服务端在 `RiderId` 校验后加
  `VehicleActivationService.IsGranted(From.GUID)` 门。`Build-NetMod.ps1` 对每处源码断言闸存在且顺序正确。
- 授权模型：已确认（代码/规则）。本地会话键 `Guid.Empty`；客户端绝不自我授权，码经 242 包发主机，主机校验、
  按 `From.GUID` 记账、单播（`To=From`）回执；客户端仅在主机肯定回执后置本地会话为已授权。弹窗包 try/catch，
  异常保持拒绝态不崩溃，节流 6.0 秒防每帧弹。
- 离线测试：已确认（net8 无游戏依赖）。`tests/SCIEPort.VehicleActivation.Tests` **22 断言**全绿（码校验/trim/null/
  空白/反序、节流首次/>/==/</零经过、间隔=6.0、授予/可操作/会话键/常量码）。打包前全工程 12 个离线套件全绿：
  Kelly 11 / ATV 35 / Offroad 20 / Watercraft 16 / Tank / Ecology 47 / Corn 26 / Bamboo 25 / Flax 29 / Sunflower 33 /
  Apple 49 / VehicleActivation 22。
- 编译修复：已确认。首编译报 `VehicleActivationService.cs` 缺 `Log`（Engine 命名空间）、`CommonLib`/`WorkType`/
  `VehicleActivationPackage`（Game.NetWork 命名空间）——服务类误只 `using Game;`；改 `using Engine;`+`using Game.NetWork;`
  后编译通过。
- 构建 / 打包：已确认。`Test-Environment.ps1 -GameDir D:\SC` 通过（含新载具激活 ABI 探测）；
  `Build-WithPinnedSdk.ps1 -GameDir D:\SC -Configuration Release` 全程 exit 0（`TreatWarningsAsErrors`+
  `GenerateDocumentationFile`→0 warning/0 error），`DATABASE VALIDATION PASSED`；产物 **498,017 字节**，SHA-256
  `C40A9C5EF5FE46C8578E4C079E7A461DEB4FBC6F9F96925885AE95D7E4D69213`；包内 modinfo Version=`0.24.0`、
  `SCIEPort.dll` AssemblyVersion=`0.24.0.0`（磁盘复核一致）。
- Windows 游戏运行：待验证。本机未启动游戏；弹窗实际出现与遮蔽、正确/错误码放行/拒绝、取消、已在场载具拦截、
  坦克开火拦截均未运行。
- Android 7723：待验证。目标真机 `Keyboard.ShowKeyboard` 弹窗可达性、密码遮蔽渲染、触屏输入与节流手感均未观测；
  编译/反射签名匹配不得标记兼容；弹窗失败按拒绝回退（安全），可用性待实测。
- 多人联机授权：待验证。主机校验+按 `Client.GUID` 隔离+单播回执为代码/ABI 结论；真实主机+普通客户端两台的
  授权隔离、越权拒绝、未授权远程开火丢弃需双机实测。
## Stormhammer 正式资源与技能（合并前构建 0.23.0，2026-10-26）

- 环境/ABI：已确认。`Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'` 识别程序集版本 2.4.0.0、API 1.42、SC 2.4.10.6、目标 .NET Framework 4.7.2，原生 block 260 个/最大 263；自定义 ID 941 未与原生或 SCIE-Port 已用 ID 冲突。
- 资产生成：已确认。`python SCIE-Port/scripts/New-StormhammerAssets.py` 输出 30 meshes / 1368 triangles，并重建 DAE、1024² diffuse、1024² glow mask、256² effects atlas、三段 44.1 kHz PCM16 WAV 和两张真实几何/UV 软件预览。
- 目标模型导入：已确认。构建内直接调用目标 `Engine.Media.ModelData.Load(Stream)`，得到 1 bone / 30 meshes；逐 geometry 验证 triangles/positions/UV，三角数必须为 1368，六挂点齐全。
- 贴图/音频校验：已确认。三张 PNG 尺寸锁定，主图集 8px 抽样必须 ≥350 色；三 WAV 文件均 >4096 bytes 且 RIFF/WAVE 签名正确。主贴图、glow、effects 均由真实 `ContentManager.Get<Texture2D>` 路径加载。
- 自动回归：已确认。Kelly 11、ATV 32、越野车 20、快艇 16、Tank、Ecology 47、Corn 26、Bamboo 25、Flax 29、Sunflower 33、Apple 49 全绿；DATABASE VALIDATION PASSED。
- Release：已确认。`Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0，0 warning / 0 error；DLL/FileVersion `0.23.0.0`，ProductVersion `0.23.0+fdddd798...`。
- `.netmod`：已确认。68 个包条目（包含 Stormhammer DAE、3 PNG、3 WAV、CSV、XDB、DLL），781,455 bytes，SHA-256 `0B2BD38528E5226802DB354D377DA92DF89130E60383EC61F4EB4E48AE799FB0`。
- 安全：已确认（代码）。召雷与链电不调用地形、爆炸或天气雷击 API；Client 不写伤害/耐久；所有粒子有固定数量和生命周期，GlowPoint 停止绘制后两帧移除。
- Windows 游戏运行：待验证。本轮没有启动客户端，软件预览不是游戏截图。
- Android 7723：待验证。库存辨识、第一/第三人称手部贴合、掉落比例、光照、音频、10 分钟性能与触屏蓄力均需真机验证。
- 多人联机：待验证。未实现技能专用请求/VFX 包；客户端召雷明确拒绝，主机执行后的生命同步和远端特效可见性需双设备验证。
# 2026-10-26 — 苍穹之怒 V2.0（合并前构建 0.24.0）

- 环境：`SCIE-Port/scripts/Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'`，exit 0；程序集 2.4.0.0、API 1.42、SC 2.4.10.6、net472，原生块常量 260 个。
- 构建：`SCIE-Port/scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release`，exit 0；Release 0 warning/0 error；全部既有离线规则测试通过；DATABASE VALIDATION PASSED。
- 资源：目标 Engine 导入觉醒锤 1 bone/39 meshes/1604 tris，雷矛 1 bone/5 meshes/108 tris；四张觉醒 PNG 尺寸、UV 基数、挂点和技能图标三槽通过。
- 产物：`SCIE-Port/artifacts/SCIEPort.netmod`，76 条目，2,198,186 bytes，SHA-256 `7AF8909F5373B5A741CDF4943C603507CAA17FDD132ED7CC8C5A2E012A5EF013`。
- Windows 游戏、Android 7723、触屏、多点触控、性能、主机/普通客户端/观察者均未运行，状态为待验证。

## 2026-10-26 — SCIE-Port 0.27.0 合并同步验证

- Git 同步：已确认。`main` 快进至远端 `a2adeca` 后，保留 0.26.0 直升机/载具激活功能并合入雷神之锤与苍穹之怒；共享加载器同时注册 `VehicleActivationPackage` 和 `StormhammerSkillPackage`，共享打包清单同时包含两组资源。
- 环境/ABI：已确认。`scripts/Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'` exit 0；程序集 2.4.0.0、API 1.42、SC 2.4.10.6、net472，原生块 260 个、最大 ID 263。为允许 PowerShell 反射加载，仅移除了三份本机目标程序集的 `Zone.Identifier`，未修改程序集内容，哈希检查通过。
- Release：已确认。系统 .NET SDK `9.0.314` 执行 `scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` exit 0；全部既有离线规则测试通过，编译 0 warning/0 error，`DATABASE VALIDATION PASSED`。
- 产物：已确认。`artifacts/SCIEPort.netmod` 共 81 条目、2,287,868 bytes，包内 `modinfo.json` Version=`0.27.0`、DLL AssemblyVersion=`0.27.0.0`，SHA-256 `497F5A94B6D5A2D755937236D68A4A6D9848A67464622059F957F2813932E4D9`。
- 固定 SDK 包装器：待验证。`Build-WithPinnedSdk.ps1` 要求 `%LOCALAPPDATA%\Microsoft\dotnet` 中存在固定 SDK，本机该位置不存在；本次使用已安装的系统 SDK 9.0.314 完成相同 `Build-NetMod.ps1` 流程。
- Windows 游戏、Android 7723 与真实多人联机：待验证。本轮仅执行 ABI、离线测试、目标 Engine 资源导入、编译和包校验，未启动游戏或连接设备。

## 2026-10-26 — SCIE-Port 0.28.0 / 苍穹之怒 V3.2

- 目标 ABI 审计：已确认。`ilspycmd 9.1.0.7988` 对 x25.01.17 `Survivalcraft.exe` 反编译确认 `ComponentMiner.Hit/AttackBody`、`ComponentHealth.Injure/NetInjure/Attacked`、HumanModel 六骨骼、`OnModelRendererDrawExtra`、`ChangeSkyColor`、`ViewFogColor` 与 `SubsystemGlow` 的准确签名和调用顺序。
- 环境：已确认。`scripts/Test-Environment.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17'` exit 0；程序集 2.4.0.0、API 1.42、SC 2.4.10.6、net472，原生块 260、最大 ID 263。
- Release：已确认。`dotnet build` 与 `scripts/Build-NetMod.ps1 -GameDir 'E:\SCNET\SCNETx25.01.17' -Configuration Release` 均 exit 0，0 warning/0 error；Kelly 11、ATV 35、越野 20、Watercraft 16、Helicopter 41、Tank、Ecology 47、Corn 26、Bamboo 25、Flax 29、Sunflower 33、Apple 49、VehicleActivation 22 全部通过；`DATABASE VALIDATION PASSED`。
- V3.2 构建守卫：已确认。觉醒 CSV `scieport-skywrath-v3`、恰好两个 HUD 按钮、旧技能标识完全移除、40/25/5 与 12/55 常量、`TargetId/CastId/ServerTime` 均由打包脚本锁定。
- 模型与资源回归：已确认。既有觉醒锤 1 bone/39 meshes/1604 tris、雷矛历史资源 1 bone/5 meshes/108 tris、1024/256/2048 PNG、UV/挂点/音频签名继续通过；V3.2 不把历史雷矛模型用于主动技能。
- 产物：已确认。`artifacts/SCIEPort.netmod` 81 条目、2,292,859 bytes，包内 Version=`0.28.0`、DLL AssemblyVersion=`0.28.0.0`，SHA-256 `B261BC031C8B26B8CBA0D463F2F81457F7D87EEF45AEB35D710B53290A19D66B`。
- Windows 游戏、Android 7723、实际伤害/反伤、触屏、多玩家观察、丢包/延迟、天空恢复和性能：待验证。本轮未启动游戏或连接设备，不能把源码常量与编译通过当作实际扣血和视觉验收。

## 2026-10-26 — SCIE-Port 0.28.1 / 整包物品消失修复

- 故障复现：已确认。将 0.28.0 临时部署至 Windows x25.01.17 后真实启动，日志首先报告 `SCIEPort.dll`“数据包存在冲突”，随后 16 份方块 CSV 全部因找不到自定义 Block 类型失败；这与 Android 上所有新增物品消失的现象一致。
- 根因：已确认。`VehicleActivationPackage` 与 `StormhammerSkillPackage` 同时使用网络包 ID 242，加载器在 `PackageManager.RegisterPackage` 第二次注册时中断 DLL 初始化。
- 次级冲突：已确认。迁移网络包后真实启动发现直升机与普通雷神之锤同占方块 ID 941。保留已发布直升机 941 与苍穹之怒 942，普通雷神之锤迁移到 943；旧测试版中值 941 无法自动判断原意，故不做危险迁移。
- 回归守卫：已确认。`Build-NetMod.ps1` 现在扫描并拒绝重复网络包 ID 和重复 `public const int Index`；`Test-Environment.ps1` 检查原生 ID 与自定义 903–943、995–1000 及网络包 240–243。
- Release / 包：已确认。完整构建 exit 0，0 warning/0 error；全部既有规则测试及数据库校验通过。产物 81 条目、2,292,868 bytes，Version/AssemblyVersion `0.28.1`/`0.28.1.0`，SHA-256 `264D1A793E9DB8F41E0DDB0AFB0A571FAA78286839BD4E496E86F949707A912D`。
- Windows 实际加载：已确认。0.28.1 临时部署后启动到主菜单，日志确认 DLL、全部 XDB 和全部 CSV 正常加载，无数据包冲突或缺失 Block 类型错误；测试结束恢复原安装包。
- Android 7723：待验证。需要用户重新导入 0.28.1，确认创造栏/武器分类和既有世界；技能、伤害、HUD 与多人仍未因本次加载验证而自动转为已确认。
## 2026-10-27 昆古尼尔 V4 候选

真实Release编译0警告0错误；根环境脚本在Windows PowerShell5.1通过；SCIE环境/模型导入/XDB/88项昆古尼尔纯规则及包内容检查通过。首次完整构建因远端基线引用但未提交`tests/SCIEPort.Stormhammer.Tests`而失败；项目所有者随后明确要求忽略该测试，构建门槛已移除并重新完整执行。Windows游戏/Android/主机/普通客户端均未测试。具体命令、实现缺口与验收步骤见[GUNGNIR-V4-AUDIT.md](GUNGNIR-V4-AUDIT.md)。

最终`SCIEPort.netmod`：3,027,538字节；SHA-256 `ADE009B962DE2935320554B6DB0ACD9212351B7C522A4A767F70AFB76B8B1793`；DLL与modinfo版本均为0.31.0。

## 2026-10-27 — SCIE-Port 0.41.0 / 四圣兽更名·耐久·移速·体温钳制

- 变更摘要：四件衣物更名为万里青龙(200)/北冥玄武(201)/镇狱白虎(202)/炽焰朱雀(203)；`Sturdiness` 统一为 500；炽焰朱雀靴 `MovementSpeedFactor` 提升到 1.5（镇狱白虎保持 1.2）；新增权威侧每帧体温钳制修复“穿整套仍会因低温感冒”的缺陷——北冥玄武把体温下限抬到 8（高于感冒发病门限 6），炽焰朱雀把体温上限压到 8（远低于过热伤害 24），同穿时体温钉在 8。`.clo` 与代码补注册两条路径同步更新，`Layer` 统一为 10。
- 环境/ABI：已确认。`scripts/Test-Environment.ps1 -GameDir 'D:\SC'` exit 0；程序集 2.4.0.0、API 1.42、SC 2.4.10.6、net472，原生块 260、最大 ID 263；加载器/方块注册/载具/网络包 ABI 与保留 ID 检查通过。
- 反射取证：已确认。`ComponentPlayer.ComponentVitalStats`（Game.ComponentVitalStats，get/set）与 `ComponentVitalStats.Temperature`（System.Single，public get/set）经 x25.01.17 `Survivalcraft.exe` 反射核实，钳制通过公开属性写入，不引用 `ComponentFlu.fName`、不触碰索引 35，构建守卫（idx25/idx26 必含、idx35/ComponentFlu.fName 必无）继续通过。
- 离线测试：已确认。`scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\SC' -Configuration Release` 内部转调 `Build-NetMod.ps1`，编译 0 warning/0 error；`SCIEPort.FourSaints.Tests` 全绿（含新增 8 条 `ClampTemperature` 断言，PASS 标签 37 条）；Gungnir 306、Stormhammer/Skywrath 671 等既有规则测试通过；`DATABASE VALIDATION PASSED`。
  - 首轮构建因单测断言 `ClampTemperature(10f,false,true)==10f` 预期错误失败（10 高于上限 8 应被钳到 8），已将“朱雀不改变凉体温”的用例输入改为 5f 后重跑通过。
- 产物：已确认。`artifacts/SCIEPort.netmod` 共 108 条目、3,501,301 bytes，包内 `modinfo.json` Version=`0.41.0`、DLL AssemblyVersion/FileVersion=`0.41.0.0`，SHA-256 `C75D3139FAC5AFA7A737F599A74D2ADB77777B328919A4D2E9DB1944F1461F5C`。
- Windows 游戏、Android 7723、触屏、实际体温/感冒/过热表现、主机/普通客户端/观察者同步：待验证。本轮仅执行 ABI 反射取证、离线规则测试、编译与包校验，未启动游戏或连接设备；体温钳制的真实手感（每帧写入与 VitalStats 自然漂移的相互作用）须真机确认。

## 2026-10-28 0.42.0 四圣兽V3第一阶段：青龙冠候选包

- 源码基线：main a856cedef936d48842acd58646a23021938fa114；上游SCIE固定4864d956793b6e670413019f1f6b1cc5c8bb0970。
- 实际命令（SCIE-Port目录）：设置 `$env:FrameworkPathOverride='D:\Dev\Tools\net472\build\.NETFramework\v4.7.2'`，运行 `scripts/Test-Environment.ps1 -GameDir 'D:\Games\SCNET-x25.01.17'`、`scripts/Test-QinglongCrown.ps1 -GameDir 'D:\Games\SCNET-x25.01.17'` 和 `scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release`，均exit 0。SDK9.0.300；独立Release编译0 warning/0 error，完整构建全部离线规则套件、17 XDB、DATABASE VALIDATION PASSED与打包守卫通过。完整本机日志：D:\Dev\Tools\scnet-audit\qinglong-build-final.log。
- 新DAE由真实目标ModelData.Load导入为1骨骼/31网格/680三角面；男女原生Head绑定基矩阵和8次合成姿态/相机往返检查通过；不将其解释为游戏内动作验证。
- 最终包：artifacts/SCIEPort.netmod；Version/AssemblyVersion=0.42.0/0.42.0.0；3,518,250 bytes / 110 entries；SHA256 `DA06D62F2E75E3D536986A7A3FB874D004670413244C897226CAC8E23F9CB5AD`。交付副本D:\Dev\SCIEPort-v0.42.0-QinglongV3-Phase1.netmod，正常穿戴万里青龙默认启用常驻网格，调试轴关闭。
- 修改范围：原创龙冠生成器/DAE/色板、独立Head附件与缓存图标、现有Hook与设置接入、资源/包检查和说明。环境脚本支持官方net472引用包路径；旧基础贴图重复生成的PNG编码在本机不同，已证实解码像素完全一致，守卫改为完整ARGB逐像素比较，未改原始贴图。
- Windows原版客户端已启动到主菜单；用户Escape停止电脑操作，随后明确要求由其自行测试。未安装候选包到正在运行的游戏、未验证穿戴/动作。Windows带Mod、Android7723、多人主机/普通客户端/观察者、性能均待验证；阶段二三四尚未实施。
- 目标三程序集哈希与既有x25.01.17记录完全一致，见FOUR-SAINTS-V3-CROWN-AUDIT.md。未变更衣物203/200–203、属性规则/技能、网络包240–245、碰撞或存档；未引入外部美术或新许可，未改Builder Assistant及其蓝图方块能力。新增风险为待实测的附件尺寸/姿态穿插、光照/裁剪/同屏开销；下一步由用户使用可丢弃备份世界验收五种动作及主客机画面。
## 2026-10-28 0.43.0 四圣兽V3整套统一验收候选

- 用户要求将其余三件一起补齐、由其自行统一实测；本轮未启动或自动操作游戏、未部署Android或联机环境。
- 新增XuanwuArmorV3.dae（1骨骼/40网格/1212三角面）、BaihuLegArmorV3.dae（3/36/804）、ZhuqueBootsV3.dae（3/30/596）及共享256x16不透明图集；加上既有青龙冠，整套3292三角面。Body/Leg1/Leg2常驻渲染、左右腿分别跟随、四件独立模型图标均接入；新模型/纹理/绑定矩阵/图标加载后缓存。完整资源及源码说明见FOUR-SAINTS-V3-FULL-ARMOR-AUDIT.md。
- 实际运行：设置FrameworkPathOverride=D:\Dev\Tools\net472\build\.NETFramework\v4.7.2后，scripts/Test-Environment.ps1 -GameDir 'D:\Games\SCNET-x25.01.17'；scripts/Test-FourSaintsArmorV3.ps1 -GameDir 'D:\Games\SCNET-x25.01.17'；dotnet build src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:\Games\SCNET-x25.01.17；scripts/Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release。均通过，Release 0 warning/0 error；完整构建全部既有规则套件、17 XDB、DATABASE VALIDATION PASSED和包检查通过。日志D:\Dev\Tools\scnet-audit\four-saints-v3-full-build.log。
- 新验证器逐三角面检查索引、非退化、法线绕序和UV；真实目标ModelData.Load核对三件骨骼/网格数及Body/双Leg分组。真实男女模型30次合成姿态/相机往返、鞋底距原生地面1cm内、静态左右腿中线5mm净空及裙摆高于髋骨2cm通过。均为离线检查，不冒充游戏动作验收。
- 最终包：artifacts/SCIEPort.netmod；Version/AssemblyVersion=0.43.0/0.43.0.0；3569616 bytes / 114 entries；SHA256 D41BD0B235A6D6E8A55CADFE8773A20250638635E56801BB21EDA9E422776F52。交付副本D:\Dev\SCIEPort-v0.43.0-FourSaintsV3-Full.netmod，复制哈希一致，四件附件默认启用，调试轴默认关闭。
- 源码基线a856cedef936d48842acd58646a23021938fa114；SCIE只读上游4864d956793b6e670413019f1f6b1cc5c8bb0970；目标三程序集哈希与上轮一致，详见整套审查文档。新增美术为原创，未增加外部许可证范围。
- 本轮未改.clo/基础贴图、衣物方块203/数据200–203、FourSaintsRules、SubsystemFourSaints、FourSaintsPackage、碰撞、GUID或包240–245；未改Builder Assistant或蓝图方块能力。未提交/push。
- Windows带Mod单件/组合穿戴和五种动作、男女/图标/卸装/死亡/读档，Android7723性能，主机/普通客户端/观察者均待验证。剩余风险为动态穿插、模型替换Mod、移动端帧率与远端衣物同步时机。下一步由用户安装唯一一份0.43.0在可丢弃备份世界一次验收四件，并集中反馈问题。
## 2026-10-28 0.43.1 装备页人物立体预览修复

- 用户已确认ComponentSAClothing加载异常由另一个Mod引起，移除后可正常加载。本轮不修改该第三方组件或用户存档。用户进一步明确旧模型出现在装备页人物预览，确认0.43.0仅接入世界模型Hook而遗漏独立UI人物路径。
- 新增FourSaintsClothingPreview，经现有GuiUpdate为原生外层PlayerModelWidget安装ModelWidget绘制扩展，原生人物基础层后提交四件缓存装甲；复用UI镜头、骨骼、旋转、DPI/布局、颜色/深度/裁剪。QinglongCrownRenderer及FourSaintsArmorRenderer增加QueuePreview，保留世界绘制逻辑；未改四件模型/贴图、衣物203/200–203、属性技能、碰撞、GUID、包240–245。
- 实际运行：Test-Environment.ps1 -GameDir 'D:\Games\SCNET-x25.01.17'；dotnet build src/SCIEPort/SCIEPort.csproj -c Release -p:SCNetGameDir=D:\Games\SCNET-x25.01.17（0 warning/0 error）；Build-WithPinnedSdk.ps1 -GameDir 'D:\Games\SCNET-x25.01.17' -Configuration Release；Test-FourSaintsArmorV3.ps1 -GameDir 'D:\Games\SCNET-x25.01.17'。均exit0；完整构建全部离线套件、17XDB与包检查通过。新ABI守卫通过；补充HumanMale/Female和OuterClothingMale/Female共60次合成姿态/相机及静态净空检查通过。日志D:\Dev\Tools\scnet-audit\four-saints-v3-preview-fix-build.log。
- 额外核查官方Android x25.01.17 APK，反编译确认ModelWidget/PlayerModelWidget/ClothingWidget字段及UI绘制与Windows相同；APK/程序集哈希见FOUR-SAINTS-V3-PREVIEW-FIX.md。官方包无ComponentSAClothing。未把官方反编译证据当作7723真机通过。
- 最终包：0.43.1/0.43.1.0；3571322 bytes / 114 entries；SHA256 438D6388B4D1480FC3F01388D54131CC9D10A3E56F4B8A8D77757572ABCB8CDD。交付副本D:\Dev\SCIEPort-v0.43.1-FourSaintsV3-PreviewFix.netmod，复制哈希一致。
- 本轮未启动/操作Windows游戏，未测试Android7723、主机/普通客户端/观察者；装备页四件穿戴、拖动旋转、卸装重开、分辨率及世界显示回归均待用户验收。新增风险是UI深度/裁剪与其他Mod自定义人物预览交互；其他Mod的自定义ModelWidget子类会跳过，不强制覆盖。
- 无新增美术许可或存档风险；Builder Assistant及蓝图能力不变。SCIE上游固定4864d956793b6e670413019f1f6b1cc5c8bb0970、Windows三程序集哈希不变。Git操作按用户要求完全停止，未创建commit或更新远程分支；不会自动恢复提交。
## 2026-10-28 0.44.1 四圣兽V3与最新main合并

- 用户重新授权合并main并推送GitHub。合入远端6fb084e（0.44.0），保留全知之眼、波塞冬、独立Tab/主题和Builder Assistant0.19.0；衣物块同时保留独立网格图标与GetCategory分类。合并版本统一0.44.1，历史四圣兽0.42/0.43候选包记录保留。
- 实际命令：设置FrameworkPathOverride=D:\Dev\Tools\net472\build\.NETFramework\v4.7.2，在SCIE-Port执行scripts/Build-WithPinnedSdk.ps1 -GameDir D:\Games\SCNET-x25.01.17 -Configuration Release。退出0，目标ABI、真实模型导入及60次合成骨骼检查、全部规则套件、160项分类ABI、19 XDB、Release与包检查通过。完整日志D:\Dev\Tools\scnet-audit\four-saints-main-0441-build.log。
- 产物artifacts/荒野探险家.netmod及同字节荒野探险家-0.44.1.netmod：3,756,925 bytes / 125 entries；SHA256 0AD2C3A880A1136682FC233639DE483F356F2D65B1F430CF1E42834CB5DA5269。仅构建产物不纳入Git。
- 没有新增ID、存档或协议变化。Android7723装备页/世界动作、帧率及单机/主机/客户端仍待用户验收，未启动游戏或连接设备。

## 2026-10-29 阿比斯V0.1 / port 0.16.0

- 基线69db2ff09eb4f7aa80e82aac0f4bad0f3f47ece6，未合并main。指定目标程序集指纹与既有x25.01.17完全一致。
- 实际命令：设置FrameworkPathOverride=D:\Dev\Tools\net472\build\.NETFramework\v4.7.2、PATH增加本机Microsoft/dotnet、DOTNET_ROLL_FORWARD=Major；Windows PowerShell运行scripts/Build-NetMod.ps1 -GameDir D:\Games\SCNET-x25.01.17 -Configuration Release。最终exit0；Test-Environment、原生导入1/32/930、两种手持动画Order API、22项连击断言、既有套件及9XDB/包检查通过。独立Release 0 warnings/0 errors。日志D:\Dev\Tools\scnet-audit\abyss-v01-final.log。
- Python生成器/几何守卫/比例预览均通过；三段厚弧刃绕序已修正且加入正体积守卫。生成物PNG与DAE可重复生成。
- 产物荒野探险家.netmod与版本副本荒野探险家-0.16.0.netmod字节一致：480669 bytes，52 entries；SHA256 DDFA9D56EBA5866D221FA1E714E90A5430C32087AE934079AAC7CBD9626F21C4。
- 未启动游戏、未测试设备或真实网络。Android7723、第一/第三人称实际持握、原生触屏冲突与主机伤害传播待验证。普通客户端战斗不支持。初次完整构建因本机缺旧.NET runtime失败，改用Major roll-forward后全部通过；不把离线检查当游戏通过。

## 2026-10-29 port0.16.1 / 阿比斯V0.1.1截图与长按修复

- 基线16d4d52。用户7723截图已证明V0.1能加载并显示，但反馈主刃朝外/碎片串累赘/材质无光泽；补充长按无法触发。这些是旧版缺陷，未把离线测试冒充用户验收。
- 重构为内向弧刃、八棱暗钢柄、银灰窄倒角、双面开放黑心紫光核心，清除原碎片长串。实际目标引擎导入1 bone / 34 meshes / 2480 triangles，256×16全不透明PNG。非退化/绕序/法线/UV、刃朝内/无旧碎片链守卫通过；能量表面积占2.87%。
- 真实Windows及官方Android（Survivalcraft.dll SHA256 3520162AFB8DCCC51DD32A2FE22114D0325DD55D270B4B922AABF16A4AA4429B）反编译确认UpdateInput Hook在Mouse函数内，早于Gamepad/Widgets。新编译DLL实际IL确认移除早期Capture，采样顺序-9严格介于Input -10与Player 0。38项规则断言通过，涵盖触屏Hold延迟、拖动持续、短按、冷却内松手与时间原点保护。
- 实际命令：FrameworkPathOverride=D:\Dev\Tools\net472\build\.NETFramework\v4.7.2，PATH增加本机Microsoft/dotnet，DOTNET_ROLL_FORWARD=Major；powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:\Games\SCNET-x25.01.17 -Configuration Release。完整构建exit0，Test-Environment、原生导入/输入顺序、既有套件、9XDB与包检查通过。独立Release 0 warnings/0 errors。最终日志D:\Dev\Tools\scnet-audit\abyss-0161-release.log。
- New-AbyssReaperAssets.py、Test-AbyssGeometry.py及Preview-AbyssReaper.py均exit0。当前preview-icon/fp/third/back.png为软件图，第一人称读取CSV并通过2772/1280横屏FOV65/85静止刃片视锥检查，不代表真实相机/动画/触屏控件验证。
- 产物荒野探险家.netmod及同字节荒野探险家-0.16.1.netmod：505858 bytes / 52 entries；SHA256 86D698A4AA7705382FEE0FA6D093A0E4F160646482C68197F01537FCDCA1DB16。DAE/PNG最新哈希及渲染材质边界见ABYSS-REAPER.md。
- 952、原有神器、战斗数值与协议未变；普通客户端仍不结算战斗。未操作Windows游戏/Android设备；新包主刃方向、材质亮度、0.65秒蓄力松手与三连斩实际触发、不同相机/UI/光线、联机/性能继续待用户复测。

## 2026-11-01 port0.67.0 骨龙正式包

- 用户要求直接构建 netmod。基线8a500d0584024655ec55bef00bee6db972fd00bc（骨龙提交后）；未修改游戏源码、资产、ID、存档或协议；目标三程序集哈希与既有x25.01.17记录一致。
- 环境：FrameworkPathOverride=D:\Dev\Tools\net472\build\.NETFramework\v4.7.2；PATH追加SDK 9.0.300、D:\Dev\Tools\MinGit\cmd（Resolve-AbyssId 需要 git）及 Python 3.12；DOTNET_ROLL_FORWARD=Major（测试项目含net8.0，本机仅9.0运行时）。实际命令：powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:\Games\SCNET-x25.01.17 -Configuration Release，exit0；Test-Environment、Abyss/Death/WorldCut 原生探针与IL、模型导入、全部规则套件、22 CSV/55 行分类、23 XDB 与包检查均通过。日志 artifacts/build-0.67.0.log。
- 为通过构建只同步了两个陈旧守卫，未改游戏行为：Test-AbyssRuntime.ps1 的 OwnerSafe 检查改为验证 OwnerSafe→OwnerFailure→IsActionLocked 调用链（1af697e 已把锁检查集中到 OwnerFailure）；DeathAuthorityNativeProbe.cs 的二次命中转化断言改为 1/AttackResilience（1af697e 已改为“保留1点生命”）。
- 产物 artifacts/荒野探险家.netmod 及同字节副本 荒野探险家-0.67.0.netmod：8917815 bytes / 156 entries；Version/AssemblyVersion 0.67.0/0.67.0.0；SHA256 D458911793DABCCC22743C76C8BB2A51A09CBDC65A1479B365CB797D5F60B997。
- 未启动游戏、未部署Android7723、未测联机。骨龙骑乘/飞行触屏、Android性能、主机/普通客户端同步仍待用户验收；不把离线检查当作真机通过。

## 2026-11-01 port0.68.0 冥界军势数值调整

- 用户指定生命基准与单次伤害：冥界猎犬25/12、夜魇战马30/12、刻尔柏洛斯300/43、骨龙170/27。只改数值与文案，未改移速（猎犬5、战马10、刻尔柏洛斯7、骨龙地速7、飞速16）、攻击间隔、召唤唯一性、回血和存档规则；普通转化生物与野生模板不受影响。
- 代码侧：DeathSummonStats 增补 HorseDamage 常量并把战马伤害从 `max(6, AttackPower)*2` 改为固定12；DeathAuthorityArmy 攻击路由显式区分骨龙/猎犬/战马，刻尔柏洛斯仍走 CerberusRules.Damage；召唤成功提示同步新数值。
- 资源侧：AbyssBoneDragon.xdb、AbyssCerberus.xdb 的 Description、Health.AttackResilience、Miner.AttackPower 同步；New-BoneDragonTemplate.py、New-CerberusTemplate.py 与 Read-BoneDragonResources.ps1 的 170 守卫一并更新。
- 环境与命令同 0.67.0 记录（FrameworkPathOverride + SDK 9.0.300 + MinGit + Python 3.12 + DOTNET_ROLL_FORWARD=Major）；powershell -NoProfile -ExecutionPolicy Bypass -File SCIE-Port/scripts/Build-NetMod.ps1 -GameDir D:\Games\SCNET-x25.01.17 -Configuration Release，exit0。Test-Environment、Abyss/Death/WorldCut 原生探针与IL、模型导入、全部规则套件（含 Death authority 178 项）、22 CSV/55 行分类、23 XDB 与包检查均通过。日志 artifacts/build-0.68.0.log。
- 产物 artifacts/荒野探险家.netmod 及同字节副本 荒野探险家-0.68.0.netmod：8917823 bytes / 156 entries；modinfo Version 0.68.0、PackageName SCIEPort；SHA256 49A91C227D028CD8715F48A0091D1BB6A17C00DAC3197E32AD041CAF406352AF。
- 未启动游戏、未部署Android7723、未测联机。新数值的实际手感、已有契约的生命百分比保留、主机与普通客户端同步仍待用户验收。
