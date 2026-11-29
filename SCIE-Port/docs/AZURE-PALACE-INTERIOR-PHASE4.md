# 蔚蓝童话宫殿 · 全室内布局

步骤 4 把四处室内样板、1.15.0 美术构件及其余房间的装修合成到 R7 坐标系。共 209 个坐标变更，合成后有 9,578 个绘卷根格。建筑外包 41×41×45 格，正面朝 −Z，沿用 R7 落点 `(20,0,-2)`。此文件的坐标使用 `(X,Y,Z)`。[完整布局源文件](../design/azure-palace/interior-layout.v1.json) · [生成器](../scripts/New-AzurePalaceInterior.py) · [离线剖视图集](../artifacts/azure-palace-interior-4/index.html)

| 区域 | 楼板 Y | 装修与动线 |
| --- | ---: | --- |
| H1 皇家共享殿堂 | 3 | 正门进大厅，左侧壁炉和蓝金地毯茶席，右侧五格厨房和双人餐桌。备餐带朝 +X，后侧通向两塔。入口附近设整组吊灯控制器。 |
| H2 二层环廊 | 10 | 双翼楼梯到后廊，两侧均可沿转角平台走到前廊。临空边使用贴边栏杆，两侧由封闭联络厅接入塔楼。 |
| B 空中观景客厅 | 14 | 三格组合双座沙发与茶桌居中。玻璃、低位花盆、两端短梯共同构成观景空间，保留 Z29 的双塔通路。 |
| K1 壁炉茶室 | 3 | 壁炉和茶桌组成中心，两座面向桌侧。两边书架朝内，壁灯贴后墙。 |
| K2 云天藏书室 | 10 | 两侧双层书架朝过道，后方用深木书架和书堆收尾。阅读椅和书桌位于后窗前的中央区。 |
| K3 蓝金卧室 | 17 | 蓝金四柱床、两侧收纳灯、靠墙书桌和衣柜。床侧与衣柜前各有站位，后阳台门保持可达。 |
| K4 星空观测室 | 24 | 望远镜朝后窗，配观测笔记桌、座位、星月饰和低位灯。 |
| R1 室内花房 | 3 | 水槽与花艺台沿侧墙布置，粉蔷薇、陶盆和花箱围合后窗区域。 |
| R2 午后休闲室 | 10 | 蔷薇色座椅、描金茶桌、边几、窄边收纳柜和吊灯组成下午茶区。 |
| R3 蔷薇卧室 | 17 | 粉色四柱床、两侧收纳灯、梳妆区和独立衣柜。家具与后阳台通道分开。 |
| R4 花冠观景室 | 24 | 对坐茶席、沿窗花箱和成对壁灯。由后门通往顶部观景阳台。 |

## 二层转角

前廊原先隔在两侧可达区之外。两端各加一片 3×3 平台，范围为 `X12..14` 与 `X26..28`、`Y10`、`Z10..12`。原内侧栏杆腾退，直栏与转角栏移到新临空边，两侧同步处理。外围退台石垛保留原位，平台下方复核了现有楼梯净空。

## 功能家具

布局源文件的 `manualRoots` 记录 11 个需要用游戏放置流程安装的家具根格。它们使用库存实体，衣柜上格由原生放置流程触发本 Mod 的派生逻辑。绘卷部分预留其根格与派生空间，离线剖视以完成摆放后的模型呈现。DATA 为默认朝向下的方块值。[构件交互与 ID](AZURE-PALACE-INTERIOR-PHASE3.md)

| 区域 | 方块 | 根格及 DATA |
| --- | --- | --- |
| H1 | 皇家台柜 865 | `(9,4,14)`、`(9,4,16)`、`(9,4,18)`，DATA 3 |
| H1 | 皇家灶台 867 | `(9,4,17)`，DATA 3 |
| K3 | 蓝金床头柜灯 865 | `(32,18,37)` DATA 17，`(35,18,37)` DATA 19 |
| K3 | 皇家衣柜 865 | `(37,18,36)` DATA 8，派生上格 `(37,19,36)` |
| R2 | 窄边收纳柜 865 | `(12,11,35)`，DATA 33 |
| R3 | 蔷薇床头柜灯 865 | `(6,18,37)` DATA 25，`(9,18,37)` DATA 27 |
| R3 | 皇家衣柜 865 | `(12,18,36)` DATA 8，派生上格 `(12,19,36)` |

入口吊灯控制器 868 位于 `(17,5,8)`，DATA 2。它通过绘卷构件写入，联动大厅现有灯组。

## 交接与复现

`operations` 保存每格的 R7 原值、目标值与所属模块。目标值为 `null` 表示腾退旧格。步骤 5 可据此导出整合版，并从确定为空的格子生成可放置增量。既有存档的替换及腾退需要独立处理，功能家具在绘卷完工后放置。

生成器对合成结果检查门槛与门上格、楼梯净空、关门围护、连廊正背对称和 102 个通行与家具操作点。其中 `interactionStands` 使用人物脚部所在格坐标。剖视使用 1.15.0 DLL 的构件网格与水槽 DAE，原版方块、玻璃和光照采用离线表现。Android 的人物体积、交互、柜具存读档和联机同步由实机验收。

```powershell
python SCIE-Port/scripts/New-AzurePalaceInterior.py

$review = 'SCIE-Port/artifacts/azure-palace-interior-4'
New-Item -ItemType Directory -Force -Path $review | Out-Null
powershell.exe -NoProfile -File SCIE-Port/scripts/Export-AzureReviewMeshes.ps1 `
  -GameDir $env:SCNET_GAME_DIR -AssemblyPath 'SCIE-Port/artifacts/azure-interior-1.15.0/build/SCIEPort.dll' `
  -Output "$review/review-meshes.json" -IncludeInteriorFurniture
python SCIE-Port/scripts/New-AzurePalaceInterior.py --preview-meshes "$review/review-meshes.json" --preview-dir $review
```
