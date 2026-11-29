# 蔚蓝童话宫殿 · R7 旧格处理表

适用于已经建好的 R7。按场地原落点、旋转、镜像和高度换算坐标。表中坐标为 R7 默认朝向下的宫殿坐标。先核对旧方块及朝向，玩家自行改过的位置逐格判断。

先根据表格腾退或替换旧格，再以原落点载入空格增量。施工预览关闭「清障」。清障会处理整段蓝图包围盒内的旧建筑。

最后正常摆放需要库存实体的家具。衣柜上格由摆放操作派生。已手动摆过的家具先核对位置和朝向。

| 房间 | 坐标 XYZ | R7 旧格 | R8 目标 | 用途 |
| --- | --- | --- | --- | --- |
| B | `(22,15,29)` | `AzureSalonBlock` DATA 16 | 留空 | 腾退原陈设 |
| B | `(22,15,30)` | `CarpetBlock` DATA 3 | `AzureSalonBlock` DATA 96 | 1.15.0 宫殿构件 |
| B | `(21,15,31)` | `AzureSalonBlock` DATA 3 | `AzureSalonBlock` DATA 72 | 1.15.0 宫殿构件 |
| B | `(22,15,31)` | `CarpetBlock` DATA 5 | `AzureSalonBlock` DATA 80 | 1.15.0 宫殿构件 |
| B | `(23,15,31)` | `AzureSalonBlock` DATA 1 | `AzureSalonBlock` DATA 76 | 1.15.0 宫殿构件 |
| B | `(18,17,27)` | `AzureLightingBlock` DATA 34 | `AzureLightingBlock` DATA 35 | 连廊后侧壁灯 |
| B | `(26,17,27)` | `AzureLightingBlock` DATA 34 | `AzureLightingBlock` DATA 33 | 连廊后侧壁灯 |
| H1 | `(27,4,9)` | `AzureSalonBlock` DATA 16 | 留空 | 腾退原陈设 |
| H1 | `(9,4,10)` | `AzureCabinetryBlock` DATA 41 | 留空 | 腾退原陈设 |
| H1 | `(10,4,10)` | `AzureSalonBlock` DATA 24 | 留空 | 腾退原陈设 |
| H1 | `(11,4,10)` | `AzureSalonBlock` DATA 33 | 留空 | 腾退原陈设 |
| H1 | `(30,4,10)` | `AzureSalonBlock` DATA 69 | 留空 | 腾退原陈设 |
| H1 | `(31,4,10)` | `AzureCabinetryBlock` DATA 19 | 留空 | 腾退原陈设 |
| H1 | `(9,4,11)` | `HomeSinkBlock` DATA 1 | 留空 | 腾退原陈设 |
| H1 | `(10,4,11)` | `AzureSalonBlock` DATA 24 | 留空 | 腾退原陈设 |
| H1 | `(30,4,11)` | `AzureSalonBlock` DATA 65 | 留空 | 腾退原陈设 |
| H1 | `(31,4,11)` | `AzureCabinetryBlock` DATA 3 | 留空 | 腾退原陈设 |
| H1 | `(9,4,12)` | `AzureCabinetryBlock` DATA 33 | 留空 | 腾退原陈设 |
| H1 | `(10,4,12)` | `AzureSalonBlock` DATA 34 | 留空 | 腾退原陈设 |
| H1 | `(31,4,12)` | `AzureCabinetryBlock` DATA 19 | 留空 | 腾退原陈设 |
| H1 | `(9,4,13)` | `AzureCabinetryBlock` DATA 33 | 留空 | 腾退原陈设 |
| H1 | `(31,5,10)` | `AzureCabinetryBlock` DATA 11 | 留空 | 腾退原陈设 |
| H1 | `(31,5,11)` | `AzureCabinetryBlock` DATA 11 | 留空 | 腾退原陈设 |
| H1 | `(31,5,12)` | `AzureCabinetryBlock` DATA 11 | 留空 | 腾退原陈设 |
| H1 | `(31,6,11)` | `AzureCabinetryBlock` DATA 11 | 留空 | 腾退原陈设 |
| H1 | `(10,6,16)` | `AzureLightingBlock` DATA 33 | 留空 | 腾退原陈设 |
| H1 | `(30,6,16)` | `AzureLightingBlock` DATA 35 | 留空 | 腾退原陈设 |
| H1 | `(10,6,20)` | `AzureLightingBlock` DATA 33 | 留空 | 腾退原陈设 |
| H1 | `(30,6,20)` | `AzureLightingBlock` DATA 35 | 留空 | 腾退原陈设 |
| H1 | `(31,7,11)` | `MarbleBlock` DATA 0 | 留空 | 旧炉位装饰衬石 |
| H2 | `(12,11,9)` | `AzureStoneworkBlock` DATA 42 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(13,11,9)` | `AzureStoneworkBlock` DATA 42 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(27,11,9)` | `AzureStoneworkBlock` DATA 42 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(28,11,9)` | `AzureStoneworkBlock` DATA 42 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(11,11,10)` | `AzureStoneworkBlock` DATA 43 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(29,11,10)` | `AzureStoneworkBlock` DATA 41 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(11,11,11)` | `AzureStoneworkBlock` DATA 43 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(29,11,11)` | `AzureStoneworkBlock` DATA 41 | 留空 | 移开原转角内侧栏杆 |
| H2 | `(14,14,21)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| H2 | `(26,14,21)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K1 | `(32,4,35)` | `AzureSalonBlock` DATA 1 | `AzureSalonBlock` DATA 3 | 壁炉茶座 |
| K1 | `(34,4,35)` | `AzureSalonBlock` DATA 16 | `AzureSalonBlock` DATA 96 | 带描金茶具的茶桌 |
| K1 | `(36,4,35)` | `AzureSalonBlock` DATA 3 | `AzureSalonBlock` DATA 1 | 壁炉茶座 |
| K1 | `(31,6,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K1 | `(37,6,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K2 | `(30,11,34)` | `BookshelfBlock` DATA 11 | `BookshelfBlock` DATA 19 | 单格书架墙 |
| K2 | `(30,11,35)` | `BookshelfBlock` DATA 19 | `BookshelfBlock` DATA 11 | 单格书架墙 |
| K2 | `(34,11,35)` | `AzureSalonBlock` DATA 40 | `AzureSalonBlock` DATA 34 | 书桌椅 |
| K2 | `(30,11,36)` | `BookshelfBlock` DATA 3 | `BookshelfBlock` DATA 19 | 单格书架墙 |
| K2 | `(34,11,36)` | `AzureSalonBlock` DATA 34 | `AzureSalonBlock` DATA 40 | 书桌 |
| K2 | `(38,11,36)` | `BookshelfBlock` DATA 8 | `BookshelfBlock` DATA 17 | 单格书架墙 |
| K2 | `(31,11,37)` | `BookshelfBlock` DATA 0 | `BookshelfBlock` DATA 8 | 后墙短书架 |
| K2 | `(37,11,37)` | `BookshelfBlock` DATA 0 | `BookshelfBlock` DATA 8 | 后墙短书架 |
| K2 | `(30,12,36)` | `BookshelfBlock` DATA 0 | `BookshelfBlock` DATA 11 | 单格书架墙 |
| K2 | `(38,12,36)` | `BookshelfBlock` DATA 16 | `BookshelfBlock` DATA 9 | 单格书架墙 |
| K2 | `(31,13,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K2 | `(37,13,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K3 | `(31,18,33)` | `AzureCabinetryBlock` DATA 25 | 留空 | 腾退原陈设 |
| K3 | `(32,18,35)` | `AzureLightingBlock` DATA 40 | 留空 | 带独立灯的床头柜 |
| K3 | `(35,18,35)` | `AzureLightingBlock` DATA 40 | 留空 | 带独立灯的床头柜 |
| K3 | `(37,18,36)` | `AzureCabinetryBlock` DATA 56 | 留空 | 腾出功能家具根格 |
| K3 | `(32,18,37)` | `AzureCanopyBlock` DATA 0 | 留空 | 腾出功能家具根格 |
| K3 | `(35,18,37)` | `AzureCanopyBlock` DATA 0 | 留空 | 腾出功能家具根格 |
| K3 | `(37,19,36)` | `AzureCabinetryBlock` DATA 56 | 留空 | 腾出衣柜派生上格 |
| K3 | `(31,20,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K3 | `(37,20,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K4 | `(33,25,37)` | `AzureLightingBlock` DATA 48 | 留空 | 腾退原陈设 |
| K4 | `(35,25,37)` | `AzureLightingBlock` DATA 48 | 留空 | 腾退原陈设 |
| K4 | `(31,26,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K4 | `(37,26,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| K4 | `(31,26,37)` | `AzureFinialBlock` DATA 58 | `AzureFinialBlock` DATA 56 | 后墙星月饰 |
| K4 | `(33,26,37)` | `AzureFinialBlock` DATA 58 | 留空 | 腾退原陈设 |
| K4 | `(35,26,37)` | `AzureFinialBlock` DATA 58 | 留空 | 腾退原陈设 |
| K4 | `(37,26,37)` | `AzureFinialBlock` DATA 58 | `AzureFinialBlock` DATA 56 | 后墙星月饰 |
| R1 | `(6,4,35)` | `AzureBotanicalBlock` DATA 48 | 留空 | 腾退原陈设 |
| R1 | `(8,4,35)` | `AzureBotanicalBlock` DATA 8 | 留空 | 腾退原陈设 |
| R1 | `(10,4,35)` | `AzureBotanicalBlock` DATA 24 | 留空 | 腾退原陈设 |
| R1 | `(12,4,35)` | `AzureBotanicalBlock` DATA 40 | `AzureBotanicalBlock` DATA 32 | 花房低花艺 |
| R1 | `(4,4,37)` | `AzureBotanicalBlock` DATA 48 | 留空 | 腾退原陈设 |
| R1 | `(8,4,37)` | `AzureBotanicalBlock` DATA 24 | `AzureBotanicalBlock` DATA 0 | 花房低花艺 |
| R1 | `(10,4,37)` | `AzureBotanicalBlock` DATA 40 | `AzureBotanicalBlock` DATA 8 | 花房低花艺 |
| R1 | `(5,6,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| R1 | `(11,6,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| R2 | `(6,11,35)` | `AzureSalonBlock` DATA 9 | `AzureSalonBlock` DATA 11 | 蔷薇休闲座 |
| R2 | `(8,11,35)` | `AzureSalonBlock` DATA 16 | `AzureSalonBlock` DATA 96 | 带描金茶具的茶桌 |
| R2 | `(10,11,35)` | `AzureSalonBlock` DATA 11 | `AzureSalonBlock` DATA 9 | 蔷薇休闲座 |
| R2 | `(6,11,36)` | `AzureSalonBlock` DATA 56 | `AzureSalonBlock` DATA 59 | 蔷薇脚凳 |
| R2 | `(10,11,36)` | `AzureSalonBlock` DATA 56 | 留空 | 腾退原陈设 |
| R2 | `(5,13,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| R2 | `(11,13,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| R2 | `(5,14,36)` | `AzureLightingBlock` DATA 16 | 留空 | 腾退原陈设 |
| R2 | `(11,14,36)` | `AzureLightingBlock` DATA 16 | 留空 | 腾退原陈设 |
| R3 | `(5,18,33)` | `AzureCabinetryBlock` DATA 25 | 留空 | 腾退原陈设 |
| R3 | `(6,18,35)` | `AzureLightingBlock` DATA 40 | 留空 | 带独立灯的床头柜 |
| R3 | `(9,18,35)` | `AzureLightingBlock` DATA 40 | 留空 | 带独立灯的床头柜 |
| R3 | `(11,18,36)` | `AzureCabinetryBlock` DATA 56 | 留空 | 腾退原陈设 |
| R3 | `(6,18,37)` | `AzureCanopyBlock` DATA 0 | 留空 | 腾出功能家具根格 |
| R3 | `(9,18,37)` | `AzureCanopyBlock` DATA 0 | 留空 | 腾出功能家具根格 |
| R3 | `(11,19,36)` | `AzureCabinetryBlock` DATA 56 | 留空 | 腾退原陈设 |
| R3 | `(5,20,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| R3 | `(11,20,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| R4 | `(8,25,35)` | `AzureSalonBlock` DATA 16 | `AzureSalonBlock` DATA 96 | 带描金茶具的茶桌 |
| R4 | `(10,25,35)` | `AzureSalonBlock` DATA 8 | `AzureSalonBlock` DATA 9 | 花冠观景座 |
| R4 | `(10,25,37)` | `AzureBotanicalBlock` DATA 0 | 留空 | 腾退原陈设 |
| R4 | `(5,26,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |
| R4 | `(11,26,26)` | `AzureLightingBlock` DATA 34 | 留空 | 腾退原陈设 |

## 功能家具

| 房间 | 根格 XYZ | 方块与 DATA | 预留上格 XYZ |
| --- | --- | --- | --- |
| K3 | `(32,18,37)` | `AzureStorageBlock` DATA 17 | — |
| K3 | `(35,18,37)` | `AzureStorageBlock` DATA 19 | — |
| R3 | `(6,18,37)` | `AzureStorageBlock` DATA 25 | — |
| R3 | `(9,18,37)` | `AzureStorageBlock` DATA 27 | — |
| K3 | `(37,18,36)` | `AzureStorageBlock` DATA 8 | `(37,19,36)` |
| R3 | `(12,18,36)` | `AzureStorageBlock` DATA 8 | `(12,19,36)` |
| H1 | `(9,4,14)` | `AzureStorageBlock` DATA 3 | — |
| H1 | `(9,4,16)` | `AzureStorageBlock` DATA 3 | — |
| H1 | `(9,4,18)` | `AzureStorageBlock` DATA 3 | — |
| H1 | `(9,4,17)` | `AzureStoveBlock` DATA 3 | — |
| R2 | `(12,11,35)` | `AzureStorageBlock` DATA 33 | — |
