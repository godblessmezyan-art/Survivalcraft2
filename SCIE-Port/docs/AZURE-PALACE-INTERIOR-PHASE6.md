# 蔚蓝童话宫殿 R8 · Android 实测交付

2026-11-29 后续反馈：用户确认自动回滚问题已解决，但室内仍显空旷。后续采用[逐件家具与房间增补](AZURE-PALACE-INTERIOR-ITERATION.md)，不再把既有宫殿的每次装修都当作整栋重建。本页保留原 R8 交付记录，不代表室内美术已验收。

使用 SCNET `Net_x25.01.17` Android 联机版和荒野探险家 **1.15.0**。房主和客户端安装同一份包后重启游戏，包内包含天工绘卷、云天书典和宫殿所用方块。导入可从数字书房或本地 JSON 开始。[1.15.0 本地实测安装包](../artifacts/azure-palace-interior-6/荒野探险家-1.15.0.netmod) · [数字书房](https://wxhappylife.top/digital-study/index.html#blueprints)

| 蓝图 | 用途 | 根格数 |
| --- | --- | ---: |
| [R8 整合版](../blueprints/azure-palace/azure-fairy-palace-r8.json) | 新建。在绘卷「云端」刷新，选择 R8 完整室内 | 9,578 |
| [R7 空格增量](../blueprints/azure-palace/azure-palace-r7-interior-additions.json) | 原址升级。先按旧格表腾退 76 格、替换 30 格，再用原落点施工并关闭「清障」 | 103 |

[安装及坐标换算](AZURE-PALACE-INTERIOR-PHASE5.md) · [旧格处理与功能家具坐标](../blueprints/azure-palace/upgrade-r7-to-r8.md) · [设计剖视图](../artifacts/azure-palace-interior-4/index.html)

## 方块依赖

最低版本为 1.15.0。两份蓝图都使用这个版本新增的大厅灯控 868、会客家具 874 新款式和床幔 878 的侧梁接头。整合版共用到 20 种材料。望远镜、书架、书堆和水槽均来自同一安装包。76 个腾退格及 30 个替换格记录于旧格表。

完工后正常摆放 10 件储物家具（865）和 1 台皇家灶台（867）。两件衣柜各派生一格上部（866）。柜面和床头灯罩有各自的点按区域，衣柜的上下部共用一个库存。[实际用到的方块 ID、DATA 及文件指纹](../blueprints/azure-palace/r8-test-delivery.json) · [新增构件说明](AZURE-PALACE-INTERIOR-PHASE3.md)

## Android 实测清单

在可丢弃的新世界或 R7 副本记录结果。先完成单人施工和交互，再在同版本的联机房间用房主及普通客户端复测。

| 项目 | 操作与预期 |
| --- | --- |
| 施工与回滚 | 云端预览应显示 R8、9,578 格以及完整双塔。保持附近区块加载直至施工完成。在测试副本上分别验证中途取消和完工撤销，核对门上半格、墙和楼板。 |
| 门窗与动线 | 从正门经双翼楼梯走到二层前后廊，从两侧进入塔楼，再走过空中客厅。沿两塔楼梯到四层，正常进出两间卧室及阳台。关门后核对门垛、连廊接缝与一层花房围护。 |
| 大厅与房间灯 | 从大厅入口操作整组开关，六个发光部件应一同熄灭或点亮。再点单个发光部件、壁灯和床头灯罩，核对照明及重进世界后的亮灭状态。 |
| 坐卧 | 分别从空中客厅的两个端座入座、起身。两人联机同时坐两端。两间卧室各从床侧进出，在游戏允许睡眠时使用原生睡眠入口，核对床幔净空和下床路径。 |
| 储物与衣柜 | 用不同物品标记两间卧室的柜具。检查台柜、床头柜和衣柜交互。衣柜的上下部应打开同一库存。重进后核对物品数量和灯态。 |
| 水槽与烹饪 | 点按厨房及花房水槽，检查开闭和操作面。用已知热配方在皇家灶台试点火、领取产物并查看余料。点火及熄灭时应保留皇家灶台外形，重进检查槽内物品。 |
| 联机同步 | 房主和普通客户端分别使用门、灯、座椅、储物与灶台，另一端观察同步。退出重进后复核同一房间的地形、库存和灯态。 |
| 美术 | 从正面、侧面、背面、俯视和室内夜景观察。检查屋面和门窗接缝、家具穿模、灯具和屋顶装饰的接点，并按六项标准记录实机得分。 |

记录问题时附玩家角色、房间或坐标、触发步骤、预期和实际结果。自动回滚优先保留回滚前第一条施工提示。

## 交付证据

本地 Release 编译为 `SCIEPort.dll` 1.15.0.0。安装包有 274 个条目、14,087,133 字节。核对了宫殿方块表、库存模板、书典与其它保留资源。使用从此包取出的 DLL，真实绘卷导入器和方块能力表均通过两份 JSON。公开列表只有 R8 整合版，修订 8 的下载字节与本地相同。Android 施工、交互、存读档和真实联机待实测。[正式回执](../blueprints/azure-palace/publication-r8.json) · [本地实测包及校验记录](../blueprints/azure-palace/r8-test-delivery.json)

本地实测包以已核对的 1.14.8 保留包为资源基线。重新编译 1.15.0 代码，逐字节核对其余项目资源，显式换入当前版本的宫殿方块表与家居 XDB。GitHub Release 等待实际构建的源码提交在远端可访问。

```powershell
$env:FrameworkPathOverride = Join-Path $env:USERPROFILE '.nuget/packages/microsoft.netframework.referenceassemblies.net472/1.0.3/build/.NETFramework/v4.7.2'
$assets = @('Assets/Blocks/AzureArchitecture.csv','Assets/Database/HomeFurniture.xdb')
& SCIE-Port/scripts/Build-ManualTestCandidate.ps1 -GameDir 'D:/Games/SCNET-x25.01.17' `
  -BaselinePackage 'SCIE-Port/artifacts/azure-details-1.14.8/release/荒野探险家-1.14.8.netmod' `
  -AssetUpdates $assets -OutputDir 'SCIE-Port/artifacts/azure-palace-interior-6'
```
