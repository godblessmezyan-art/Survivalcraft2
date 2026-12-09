# 蔚蓝童话宫殿 R17 · 湖畔庭园

面对城堡，右侧是蓝瓦凉亭、浅色石桥和景观池，花坛与树列沿两翼延伸到后庭。正面拱门、四座蓝顶角塔和石栏围成庭院。池面使用 875 的装饰水面款式，原有中轴喷泉仍使用 1.16.0 的喷口。参考图背面的布局由侧园步道延伸成环，后庭加两座花坛。

## 下载和落点

需要荒野探险家 1.16.0。正面朝 −Z。两份 R17 JSON 的包围盒原点均为设计坐标 `(-22, 0, -37)`，共用 R16 的设计落点 `(20, 0, -2)`。归一化后的 `placementAnchor` 为 `(42, 0, 35)`。

| 用途 | 蓝图 | 尺寸和格数 |
| --- | --- | --- |
| 从空地新建 | [R17 湖畔庭园完整版](https://wxhappylife.top/digital-study/api/game-blueprints/v1/blueprints/800858d3-40c5-4893-9316-988997a65e9b/json?revision=17) | 71 × 45 × 82，20,352 格 |
| 已按 R16 蓝图建成 | [R17 湖畔庭园增量](https://wxhappylife.top/digital-study/api/game-blueprints/v1/blueprints/eb37d47f-8a43-4f16-83e0-ff17aea3de2e/json?revision=1) | 71 × 16 × 82，8,066 格 |

补建时保持 R16 的旋转、镜像和落点，关闭「清障」。如果原来选中的地块被 R16 铺地盖住，选同一列的铺地，在预览中点一次「降低」。确认庭园铺地与原步道齐平再施工。首测用新建平地世界。

## 复现与验收

- `python SCIE-Port/scripts/Export-AzurePalaceR17.py` 以仓库保存的 R16 发布版为基线，生成两份 JSON。逐格核对了 12,286 个旧格和 14 个原生门上半格的占位。重复导出与交付文件字节一致。
- 根目录及 SCIE-Port 的 `Test-Environment.ps1` 均对 Net_x25.01.17 固定 Windows 程序集通过。与 1.16.0 `.netmod` 内字节一致的 `SCIEPort.dll` 对两份文件运行 `Test-BlueprintJson.ps1`，通过实际导入和材料、族及 DATA 校验。
- `SCIEPort.Blueprints.Tests.exe --blueprint-assembly` 在八种旋转与镜像组合下，依次施工 R16 和增量，验证与完整版逐格一致。单独撤销增量后，原建筑地形恢复至施工前。完整版还通过单机、主机和普通客户端的 24 组分批施工，以及取消、写入失败回滚、不覆盖和高度越界夹具。
- 几何复核覆盖原前庭及室内走线、拱门、步道、桥面和凉亭前后两组台阶。Blender 预览采用最终蓝图和宫殿运行时网格，原版草坪等材料为预览配色。景观池使用装饰水面。
- 数字书房保留城堡条目并推进到修订 17，庭园增量为新条目。1.16.0 安装包的绘卷云端解析器读取公开第一页及两份原始附件，核对元信息、SHA-256 及字节。Android 7723 和真实房间待验证。[发布回执](../blueprints/azure-palace/r17/publication.json)
