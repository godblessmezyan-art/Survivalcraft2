### 1.27.0 圣诞礼物与圣诞袜

842 圣诞礼物（DATA0）仅手动放在支撑面上。843 圣诞袜仅手动挂墙，低两位表示朝向，DATA 0–3 为空袜，4–51 含一件奖励。844 拐杖糖（DATA0）是不可放置的食物。三者均未加入蓝图施工白名单，不得写入 cells、材料或族映射。原施工范围和限制不变。

### 1.27.0 圣诞老人套装

原生衣物块 203 的衣物索引 204–207 分别对应绒帽、外套、绒裤、雪靴，均为不可施工的穿戴物品。不要用这些值生成蓝图单元。可施工方块、族、DATA 范围和限制保持 1.26.0 的规则。

### 1.26.0 浮空主岛

835 云绒草地、836 风蚀岩、837 浮空晶矿、838 风铃花、839 羽翼蕨、840 星光菇仅在荒野探险家内使用 DATA 0。两套蓝图导入器均未为它们增加材料键或族标签，禁止直接用编号或显示名写入 cells。星羽鸟、晶甲兽、雷羽鹰、圣诞老人是实体，不能作为蓝图方块。现有云石与云晶规则不变。[专项](../SCIE-Port/docs/SKY-ISLAND-1.26.0.md)

### 1.25.1 杜阿特照明与地形

杜阿特专用方块 827–834 仍禁止写入蓝图 cells。冥界光源 829 和审判天平 834 的发光等级调整，DATA 范围仍为 0–3 和 0–8。材料、族标签、导入与施工范围不变。[场景说明](../SCIE-Port/docs/DUAT-1.24.1.md)

### 1.25.0 杜阿特的阿米特

`SCIEPortAmmit` 是杜阿特战斗实体，`AmmitId` 是会话字段。两者都不能写入蓝图 cells。没有阿米特生成器，891 未新增 DATA。场景专用 827–834、材料表、族标签及可施工范围不变。[杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

### 1.24.4 金字塔巡守与开棺

仅调整运行时交互、灯火状态和生物行为。墓葬装饰 886、日阶机关 1023、悬浮陈列器 954、守卫实体和开棺进度仍禁止写入蓝图 `cells`。新存档行 PyramidWaves 不属于方块 DATA。材料、族标签及可施工 DATA 范围不变。[墓室](../SCIE-Port/docs/PYRAMID-GUARDIANS-1.5.0.md)

### 1.24.1 杜阿特与法老墓室

本版本新增 827–834 八个杜阿特场景方块，仅供阿努比斯口袋世界使用，全部不可放置、不可破坏、无掉落、无创造栏物品，不属于天工绘卷蓝图可施工材料，禁止写入蓝图 `cells`。[杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

同时保留 1.24.0 墓室：墓葬装饰 886 的火盆明灭和雕像苏醒、日阶机关 1023 的照明、悬浮陈列器 954 的神器库存均由世界运行逻辑处理。以上方块、实体与奖励同样禁止写入蓝图 `cells`。可施工材料、族标签、DATA 范围不变。[墓室记录](../SCIE-Port/docs/PYRAMID-GUARDIANS-1.5.0.md)

### 1.23.2 阿努比斯战斗修复

本版本只修改阿努比斯实体行为和首领 HUD，不新增、移除或改变可施工方块。阿努比斯的心脏仍为 861/DATA0，阿努比斯生成器仍为 891/DATA3，二者均不可放置。

> 1.0.0 合并后的现行 ID：古建 1014–1020，猫生成器 1021；以下历史记录中的旧 ID 不适用于当前版本。

2026-12-19 · 荒野探险家 1.23.1 起的裂界星门与个人路线由世界子系统保存。星门及阿比斯 952 不能写入蓝图 `cells`，可施工方块、族标签和 DATA 范围不变。[星门](../SCIE-Port/docs/SHARED-VOID-PORTALS.md)

2026-12-19 · 荒野探险家 1.23.0 源码新增阿努比斯的心脏 861/DATA0 与阿努比斯生成器 891/DATA3。861 和 891 的所有 DATA 都是物品，不得写入蓝图 `cells`。可施工方块和族标签保持不变。[阿努比斯](../SCIE-Port/docs/ANUBIS.md)

2026-12-19 · 荒野探险家 1.22.11 的开棺遭遇只在天然墓穴原址触发。墓葬装饰 886（包括种类 9 的法老石棺）仍不支持写入蓝图 `cells`。方块、族标签与 DATA 范围不变。[守卫](../SCIE-Port/docs/PYRAMID-GUARDIANS-1.5.0.md)

2026-12-19 · 荒野探险家 1.22.10 仅修复合成。鱼竿 972 仍不可写入蓝图，书架等家居 973–976 沿用原有族、DATA 和占位规则，977 仍不能作为独立物品使用。蓝图材料范围不变。

2026-12-19 · 荒野探险家 1.22.8 仅调整厨师行为，方块、族与 DATA 范围不变。厨师仍用聘书在游戏里安置，不将厨师或聘书写入 `cells`。厨房建议留出一排三格等高地面，地面上方留两格净空，方便厨师夜间躺卧。[厨师](../SCIE-Port/docs/CHEF.md)

2026-12-14 · 荒野探险家 1.22.7 的两格钢琴须在游戏中手动摆放。为宽琴预留横向 2×1 空地和正面落座空间。禁止将主格 826/DATA 4–7 或副格 8–11 写入 `cells`，清障遇到任一半需先手动移走整琴。既有 `PianoBlock`（族 `home`，DATA 0–3）仍生成单格琴和琴凳。本版增加联机旁听，方块和 DATA 范围不变。歌曲、琴声与琴座状态不写入蓝图。[家居矩阵](../SCIE-Port/docs/home-blueprint-capabilities.json)

2026-12-12 · 荒野探险家 1.22.2 和建筑助手 0.25.3 保留各自材料、族、DATA 及 JSON 版本。清障时不能用方块值撤销的旧门、原生家具、箱柜及方块实体须先移走。天工绘卷同时检查整个包围盒内的家居主体和关联格，包括冰箱上半格、床和餐桌占位格。蓝图中的留空位置也可能触发清障检查。建筑助手只按目标格处理。不要把 903、904 当成可跨工程交换的方块。

荒野探险家 1.22.1 沿用 875 `AzureBotanicalBlock`、族 `detail`。DATA 64–71 为喷口，72–79 为装饰水面。同一高度独立的 2×2 喷口自动拼盘，四边不要再紧贴其他喷口。宫殿用 8×8 水面，中央上方铺 2×2 大理石，再放四个喷口。每格仍独立写入和撤销。[皇家喷泉](../SCIE-Port/docs/AZURE-PALACE-R15.md)

荒野探险家 1.22.0 新增 891/DATA2 雪怪生成器，保留 DATA0 苔背巨龟、DATA1 云翼巨鳐。891 全部 DATA 均为不可放置物品，禁止写入蓝图 `cells`。[雪怪](../SCIE-Port/docs/YETI.md)

荒野探险家 1.21.4 的双人驯鹿雪橇仍为世界实体，通过 825/DATA0 生成蛋在创造模式安置。825 全部 DATA 禁止写入蓝图 `cells`。[圣诞老人和驯鹿雪橇](../SCIE-Port/docs/SANTA-VISIT.md)

荒野探险家 1.21.2 修复厨师工作和 825/DATA0 的圣诞老人生成蛋。820–825 的编号和 DATA 沿用原值，仍排除在天工绘卷蓝图 `cells` 之外。[厨师](../SCIE-Port/docs/CHEF.md) · [圣诞老人](../SCIE-Port/docs/SANTA-VISIT.md)

荒野探险家 1.21.1 修复 880–885 的奇景建材和 820–824 的厨师物品图集加载。编号和 DATA 沿用原值，这些方块仍不属于天工绘卷蓝图 `cells` 的材料白名单。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

2026-12-14 · 荒野探险家 1.22.5 支持 `PianoBlock`（826），族 `home`，单格，款式 0。DATA 只允许 0、1、2、3，依次朝 −Z、−X、+Z、+X。可旋转和镜像。琴凳位于琴键一侧，已包含在该格，禁止另加琴凳占位。为落座和起身，在正面预留站立空间。仅保存朝向，不含乐曲、路径、座位占用或演奏状态。1.22.4、旧版及独立 Builder Assistant 不使用此键。[家居矩阵](../SCIE-Port/docs/home-blueprint-capabilities.json)

2026-12-11 · 1.21.0 新增圣诞老人生成蛋 825/DATA0，可开启雪橇偶遇。825 的全部 DATA 均排除在蓝图 `cells` 之外。 [圣诞老人](../SCIE-Port/docs/SANTA-VISIT.md)

荒野探险家 1.20.0 的皇家弓箭手生成器为 862/DATA0。物品通过游戏内使用生成实体，全部 DATA 排除在天工绘卷蓝图 cells 之外。[皇家弓箭手](../SCIE-Port/docs/ROYAL-ARCHER.md)

荒野探险家 1.19.0 的城堡巡逻禁卫军生成器为 863/DATA0，皇家禁卫军生成器为 864/DATA0。两者通过游戏内物品生成实体，全部 DATA 排除在天工绘卷蓝图 cells 之外。[巡逻与设防](../SCIE-Port/docs/ROYAL-GUARD.md#1190-城堡巡逻禁卫军)

2026-12-11 · 荒野探险家 1.18.2 修复皇家禁卫军的世界渲染。生成器依旧为 864/DATA0，全部 DATA 排除在天工绘卷蓝图 cells 之外。[皇家禁卫军](../SCIE-Port/docs/ROYAL-GUARD.md)

2026-12-11 · 荒野探险家 1.18.1 合并厨师和奇迹方块。820 为聘书，821/DATA0 为可采集摆放的奇迹方块，822–824 为三道菜。820–824 均未列入天工绘卷蓝图 cells 的材料族。[奇迹方块](../SCIE-Port/docs/MIRACLE-BLOCK.md)

2026-12-10 · 双人越野车 `OffroadCarBlock`（925）是载具部署物品，所有 DATA 均排除在蓝图 `cells` 之外。1.16.5 蓝色越野车外观使用实体模型，车辆由游戏内载具物品部署。

2026-12-09 · [蔚蓝童话宫殿 R17 湖畔庭园](../SCIE-Port/docs/AZURE-PALACE-R17.md)使用荒野探险家 1.16.0 的现有能力。庭园将 `GrassBlock`（`grass`、DATA 0）与原版云杉、宫殿阶梯、栏杆及 `AzureBotanicalBlock`（`detail`、DATA 72）组合为草坪、亭桥和装饰池。R17 的整包和补建包共用 R16 锚点。已有铺地覆盖选点时，可选原柱位的铺地并在预览中「降低」一格。所用材料、族、DATA 与施工上限沿用现有契约。

2026-12-09：荒野探险家 1.16.0 的 AzureBotanicalBlock（875）增加款式 8 喷泉喷口和款式 9 装饰水面，族为 detail，DATA 64–79；喷射为有预算的客户端视觉粒子，不创建真实流体。

2026-12-10 · 荒野探险家 1.16.3 的皇家禁卫军通过实体保存岗位坐标和朝向。禁卫军生成器 864/DATA0 依旧在游戏里使用，全部 DATA 均排除在蓝图 cells 之外。[迎敌归岗](../SCIE-Port/docs/ROYAL-GUARD.md)

2026-12-10 · 荒野探险家 1.16.2 的禁卫军守岗防卫由实体运行。生成器 864/DATA0 为手动使用物品，所有 DATA 均不进入蓝图 cells。[皇家禁卫军](../SCIE-Port/docs/ROYAL-GUARD.md)

2026-12-09 · 荒野探险家 1.16.1 的皇家禁卫军生成器 864/DATA0 是不可放置物品，所有 DATA 均不可用于蓝图 cells。保留 1.16.0 的 `AzureBotanicalBlock`/875 喷泉喷口和水面，`detail` 合法 DATA 0–79。款式 8/9 分别为 DATA 64–71/72–79，低三位沿用旋转与镜像。水面是装饰构件。[皇家禁卫军与喷泉](../SCIE-Port/docs/ROYAL-GUARD.md)

2026-12-07 · 荒野探险家 1.15.8 重做 `AzureBotanicalBlock`/875 的 0、1、2、4、6 款网格，仍为 `detail`，DATA 0–63。0 是蔷薇长槽，1 是奶油玫瑰长槽，2 是藤编吊篮，4 是蓝紫绣球，6 是暖房蕨。地面花件保留底部承托，2 需有实接的上方挂点。R12 花房以相同款式的现成蓝图单格构件组成花床。[R12](../SCIE-Port/docs/AZURE-PALACE-R12.md)

2026-12-07 · 蔚蓝宫殿 R11 已核对普通书架 `BookshelfBlock`/973（`home`）及皇家藏书柜 `AzureCabinetryBlock`/877 款式 8、9（`detail`）。两个模型的书脊都在默认局部 −Z。低两位 0、1、2、3 的书脊世界方向分别为 −Z、−X、+Z、+X。上下段同向，检查底格前实际可到达的站位。[R11 复核记录](../SCIE-Port/docs/AZURE-PALACE-R11.md)

2026-12-06 · 荒野探险家 1.15.7 的 `AzureCanopyBlock`/878 使用 `detail`。原 DATA 0–103 为默认状态，窗帘款式 5–8、11–12 可加 128 预设闭合，闭合 DATA 为 168–199、216–231。旋转位和镜像位沿用原编码。R10 默认收拢窗帘，同窗布置使用同朝向、同色、同顶标高，帘后保留实际玻璃或封墙。[R10 构件、布局和增量](../SCIE-Port/docs/AZURE-PALACE-R10.md)

2026-12-06 · 荒野探险家 1.15.4 优化天工绘卷施工。每次 32,768 格、单轴 128、清障包围盒 262,144 格。单机施工每帧最多 96 格，联机施工、撤销和回滚每帧最多 32 格。沿用现有蓝图材料、族标签、DATA 范围及家具模板。已有蓝图可直接导入。[验证记录](../SCIE-Port/docs/TEST-RESULTS.md)

2026-12-02 · 荒野探险家 1.15.2 的 924 为坦克部署物品，926 为内部炮弹。两者全部 DATA 均不可作为蓝图 cells；坦克通过游戏内载具部署生成。

2026-11-29 · 荒野探险家 1.15.1 的 `detail` 扩展：`AzureSalonBlock`/874 款式 0–13、DATA 0–111；`AzureCabinetryBlock`/877 款式 0–15、DATA 0–127；`AzureCanopyBlock`/878 款式 0–12、DATA 0–103。编码仍为 `(款式<<3)|rotation|mirrorBit4`，新窗帘 5–8、11–12 支持 A/B；帘后必须保留实际墙窗，不以无碰撞帘布替代外围护。新增藏书柜、吊柜和岛台为装饰，不支持库存。865/867 仍手动摆放，866 仍为派生格。R9 与 R8 375 格精装增量需要 1.15.1；增量沿原落点并关闭清障。[款式、坐标与逐房间导出](../SCIE-Port/docs/AZURE-PALACE-ROYAL-INTERIORS-1.15.1.md)

2026-11-29 · 荒野探险家 1.15.0 的 `detail` 支持大厅灯控 `AzureLightingControllerBlock`/868 DATA 0–7、会客家具 874 现 DATA 0–103、床幔 878 现 DATA 0–39。865/867 带库存实体，866 为派生衣柜上格，三者均排除在绘卷 cells 之外。[构件与放置坐标](../SCIE-Port/docs/AZURE-PALACE-INTERIOR-PHASE3.md)

2026-11-29 · 荒野探险家 1.14.9 的 `AzureLightingBlock`/876 使用 `detail` DATA bit 6 表示关闭，清零为点亮。其他位和旋转镜像规则不变，DATA 0–127。款式 3 吊链没有光源。1.15.9 起其余款式开启发出 15 级地形光，关闭为 0。手动放置的 865 床头柜灯（款式 2、3）使用相同亮度。[宫殿说明](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

2026-11-29 · 1.14.8 更新蓝釉屋面 870、石作栏杆 872、灯具 876 和楼梯栏柱 879 的外观。沿用现有 `detail` 款式、旋转和镜像 DATA，阳台直栏沿局部 −Z 外沿，转角另沿 −X。R7 蓝图可直接使用。[构件清单](../SCIE-Port/docs/azure-blueprint-capabilities.json)

2026-11-29 · 荒野探险家 1.14.7 扩展 `AzureGlazingBlock`/873 的 `detail` DATA 到 0–87。新增款式 8 下肩、9 上肩、10 中心拱冠。左右肩同款翻转，拱冠用于奇数格居中。旋转与镜像编码沿用 1.14.3。[宫殿构件](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

2026-11-29 · 荒野探险家 1.14.6 修复 873 实机黑窗。窗面改用原生透明批次读取的纹理 alpha。869–879 的 `detail` 编码仍沿用 1.14.3，蔚蓝童话宫殿 R6 的玻璃透光需要 1.14.6。[构件与施工说明](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

2026-11-29 · 荒野探险家 1.14.4 调整蔚蓝栏杆、扶手和玻璃几何。869–879 的 `detail` 编码与取值范围沿用 1.14.3。需要格边栏杆和双面玻璃效果的蓝图应随 1.14.4 或更新版本交付。[构件与施工说明](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

荒野探险家 1.14.2 的绘卷在预览阶段检查 `door` 下方是否为不透明的非门方块。蓝图仅写门下半格，上半格预留为空并由原版门行为生成。宫殿的正门使用 `MarbleBlock` 门槛。[宫殿蓝图与修订](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

2026-11-28 · 荒野探险家 1.14.1 调整墓葬饰物 886 的模型尺寸、光照和新区块摆放。所有款式继续使用原有 DATA，禁止作为蓝图 cells。[墓室专项](../SCIE-Port/docs/PYRAMID-DECOR-PLAN.md)

2026-11-28 · 荒野探险家 1.14.3 的蔚蓝建筑方块 869–879 使用 `detail` 族。DATA 低两位朝向、位 2 镜像、位 3–6 款式。870、872、874、879 分别支持 DATA 0–103、0–127、0–71、0–55，其余仍按原有材料范围。1.14.0 起另支持 `HomeSinkBlock`/959 的 `home` DATA 0–3（闭合四朝向）。schema 3 的可选 `placementAnchor` 是蓝图归一化后的共用落点，每轴整数范围为 `size-1-128..128`，随蓝图一起旋转与镜像。绘卷用选中地块的上方格对齐该点，载入时默认关闭清障。[材料、款式与示例](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

2026-11-26 · 1.13.1 修复手电筒 890 的手持表现及庇护帐 947 的搭建交互。两者的物品和地形 DATA 沿用现有编码，均不支持写入蓝图 `cells`，无蓝图族标签。

2026-11-26 · 荒野探险家 1.13.0 的 891/DATA0–1 为苔背巨龟和云翼巨鳐生成器，均为不可放置物品，不支持蓝图 cells。[大型野生生物](../SCIE-Port/docs/LARGE-WILDLIFE.md)

2026-11-26 · 荒野探险家 1.12.0 的招潮蟹饵 887、沙蝎生成器 888、招潮蟹生成器 889 只使用 DATA0，均为不可放置物品，不支持蓝图 cells。[野外生物](../SCIE-Port/docs/WILD-ARTHROPODS.md)

2026-11-26 · 荒野探险家 1.11.0 的 890 为不可放置的手电筒。物品 DATA 0–600 保存电量与开关，仅用于库存和物品实体。890 不支持写入蓝图 `cells`，无蓝图族标签。[手电筒](../SCIE-Port/docs/FLASHLIGHT.md)

2026-11-24 · 1.10.5 的 886 新增墓室专用种类 9–12（法老石棺、守护像、火盆和方尖碑）。第 10 位以上保存多格部件位置，位 7 保存可互动造型的根格状态。886 的各类装饰均不支持作为蓝图 cells。[墓室装饰](../SCIE-Port/docs/PYRAMID-DECOR-PLAN.md)

2026-11-23 · 荒野探险家 1.10.4 重制墓室装饰模型与命中盒。886 沿用原 DATA 和可放置范围，仍不支持作为蓝图 cells。[墓室装饰](../SCIE-Port/docs/PYRAMID-DECOR-PLAN.md)

2026-11-23 · 荒野探险家 1.10.3 将墓室装饰注册为 886。DATA 位 0–4 表示种类 0–8，5–6 表示卡诺匹斯罐变体，7 表示石棺或火盆的状态，8–9 表示朝向。886 与 947 均不支持写入蓝图 cells，无蓝图族标签。[日阶金字塔](../SCIE-Port/docs/PYRAMID-1.10.3.md)

2026-11-22 · 荒野探险家 1.10.2 调整峰林与坡地瀑布的自然生成。892–894 的编号、楼梯 DATA 与蓝图材料能力沿用 1.10.0。[单道宽瀑](../SCIE-Port/docs/CLOUDFALL-1.10.2.md)

2026-11-22 · 荒野探险家 1.10.0 新增叠纹石英砂岩 892/DATA0、崖苔岩 893/DATA0 和峰纹石阶 894。石阶使用原生楼梯的朝向、倒置、拐角和染色 DATA。蓝图 cells 暂无这三个 ID 的材料或族标签。[材料与生成](../SCIE-Port/docs/CLOUDFALL-1.10.0.md)

2026-12-11 · 荒野探险家 1.18.0 允许从新生成的奇景采集并正常摆放奇迹方块 821/DATA0。821 以及厨师聘书 820、菜品 822–824 均排除在蓝图材料白名单之外。 [奇迹方块](../SCIE-Port/docs/MIRACLE-BLOCK.md)

2026-11-22 · 荒野探险家 1.9.0 新增贝纹礁岩 895/DATA0、冰纹蓝冰 896/DATA0 和层纹灰岩 897/DATA0，可在游戏内正常挖取与放置。蓝图 cells 暂无这三个 ID 的材料或族标签。[材料与生成](../SCIE-Port/docs/TERRAIN-GUIDE-1.9.0.md)

2026-11-22 · 荒野探险家 1.8.0 新增盐晶 898/DATA0 和盐晶灯 899/DATA0。盐晶是不可放置的材料，盐晶灯通过游戏原生放置。蓝图 cells 暂无这两个 ID 的材料或族标签。[盐晶工艺](../SCIE-Port/docs/TERRAIN-REVIEW-1.8.0.md)

2026-11-22 · 火山山脊闭合仅影响自然地形。地质方块 1005–1013 沿用现有编号和 DATA，仍不支持蓝图 cells。[现行火山规则](../SCIE-Port/docs/GEOLOGY-VOLCANOES-1.1.1.md)

2026-11-22 · 双人折叠山地庇护帐 947 的地形部件新增窗帘和天窗状态，947 的全部 DATA 禁止作为蓝图 cells。 [帐篷部件状态](../SCIE-Port/docs/MOUNTAIN-SHELTER-1.7.0.md)

2026-11-21 · 荒野探险家 1.7.0 新增双人折叠山地庇护帐 947。DATA0 是背包工具，部署 DATA 编码部件、朝向、门和灯。947 的全部 DATA 禁止写入蓝图 cells，使用游戏内完整搭建流程。[帐篷布局与部件](../SCIE-Port/docs/MOUNTAIN-SHELTER-1.7.0.md)

2026-11-21 · 荒野探险家 1.6.0 的奇景复用原生方块、钙华石 1008、彩岩 1009、岩溶灰岩 1010 和蓝冰 1011。地质方块 1005–1013 未纳入蓝图 cells 支持，原生地形材料按本清单的已有条目使用。[海岸与高地奇景](../SCIE-Port/docs/COAST-HIGHLAND-1.6.0.md)

2026-11-23 · 荒野探险家 1.7.0 使用新版金字塔与火山环壁。石灰岩、砂岩、玄武岩和大理石沿用本清单的原生材料。1023/DATA10–12、954、岩浆与矿色湖，以及守卫实体继续依照世界生成契约使用，禁止写入蓝图 cells。[地形和材料](../SCIE-Port/docs/TOMB-VOLCANO-1.7.0.md)

2026-11-23 · 荒野探险家 1.6.0 使用日阶迷宫布局。1023/DATA10–12 分别用于藏器坛、石灯、浮雕，DATA0–9 用于旧神殿。1023、悬浮陈列器 954、木乃伊及法老均禁止写入蓝图 cells。[日阶迷宫](../SCIE-Port/docs/PYRAMID-MAZE-1.6.0.md)

2026-11-23 · 荒野探险家 1.5.0 新增日阶神殿的木乃伊和法老实体。它们没有方块 ID 或 DATA，不可写入蓝图 cells。坐标点位由神殿存档管理。[日阶神殿守卫](../SCIE-Port/docs/PYRAMID-GUARDIANS-1.5.0.md)

2026-11-20 · 荒野探险家 1.3.0 的新地貌复用原生方块和已有地质方块。黑沙 1007、柱状玄武岩 1006、彩岩 1009 和蓝冰 1011 仍仅供世界生成，禁止写入蓝图 cells。原生地形材料按本清单的已有条目使用。[特殊地形](../SCIE-Port/docs/SPECIAL-TERRAIN-1.3.0.md)

2026-11-20 · 荒野探险家 1.2.0 新增日阶机关 1023/DATA0–12，仅供金字塔世界生成。1023 与悬浮陈列器 954 禁止写入蓝图 cells。蓝图材料、DATA 范围和族标签沿用本清单。[日阶神殿](../SCIE-Port/docs/PYRAMID-1.2.0.md)

2026-11-20 · 荒野探险家 1.1.1 调整火山口自然生成。余火型沿用原生岩浆 ID 92 和原生流体 DATA，火山岩、黑砂及矿色水沿用现有编号。蓝图可用材料、DATA 范围和族标签沿用本清单。[火山口](../SCIE-Port/docs/GEOLOGY-VOLCANOES-1.1.1.md)

2026-11-20 · 荒野探险家 1.1.0 新增沉殿机关 1022/DATA0–18，仅供世界生成。1022、陈列器 954 和不可放置的波塞冬 951 均禁止写入蓝图 cells。机关进度与陈列实物需要原生世界状态和库存实体，蓝图材料与族标签无变化。[水幕沉殿](../SCIE-Port/docs/TIDE-PALACE-1.1.0.md)

2026-11-20 · 荒野探险家 1.0.1 只调整植物物品显示比例，蓝图材料、方块 ID 和 DATA 范围不变。

# Builder Assistant 蓝图方块能力清单 v0.25.2

2026-11-22：荒野探险家 1.4.1 新增沉船、飞艇、浮空岛地形和 880–885 六个场景方块（云石、沉船船板、飞艇蒙皮、云晶、飞艇铜件、破帆布），飞艇与浮空岛的随机神器使用悬浮陈列器 954。它们由地形生成且可放置，但**不属于蓝图 cells 材料**，禁止写入蓝图 JSON；Builder Assistant 仍为独立 0.25.2、81 材料/10 模板，schema1/2/3、10000格/单轴64及原预算/取消/撤销保持。[专项](../SCIE-Port/docs/SCENERY-1.4.1.md)。

2026-11-19 · 荒野探险家 0.99.2 的矿色水 1013 绑定到目标原生 `WaterBehavior`。作为世界生成水体，1013 禁止写入蓝图 cells。[地质方块](../SCIE-Port/docs/GEOLOGY-0.99.0.md)

2026-11-19 · 荒野探险家 0.99.1 的直升机 941 是载具部署物品，禁止写入蓝图 cells。[直升机座舱](../SCIE-Port/docs/HELICOPTER-COCKPIT-0.99.1.md)

2026-11-19：荒野探险家 0.99.0 新增地质方块 1005–1013，均未加入蓝图 cells 支持。彩岩 1009 的 DATA 低两位为岩层颜色，矿色水 1013 的 DATA 低五位为原版水位和液面标志，bit 5–6 对应矿色。[地质方块与生成](../SCIE-Port/docs/GEOLOGY-0.99.0.md)

2026-11-19：荒野探险家 0.98.0 的五种自然地标由种子在新区块生成，使用现有石材、水、木质半砖和樱花树。蓝图 cells 沿用本清单的材料和 DATA 约束，生成的流水和樱花树仍由原生水体及植物逻辑管理。[自然地标](../SCIE-Port/docs/NATURAL-LANDMARKS-0.98.0.md)

2026-11-19：荒野探险家 0.97.0 新增竹栅栏 1002、竹栅栏门 1003 和竹编屏风 1004，均不支持写入蓝图 cells。竹栅栏低四位系原生连接位，竹门低四位系原生旋转、开合与铰链，竹编屏风低两位系朝向。竹林地标由新区块地形生成。[建材与地标](../SCIE-Port/docs/BAMBOO-BUILDING-0.97.0.md)

2026-11-19：荒野探险家 0.96.0 的竹笋 1001、竹子 932 和竹材 933 均不列入蓝图 cells 支持材料。竹根高度与竹笋苗龄由地形轮询管理。 [竹林方块和状态](../SCIE-Port/docs/BAMBOO-GROVES-0.96.0.md)。

2026-11-19：荒野探险家 0.95.0 新增高棕榈、椰子树、猴面包树、樱花树及椰子和猴面包果。981–994 禁止写入蓝图 cells。树苗发育和挂果归属由世界轮询产生。 [树种方块清单](../SCIE-Port/docs/SPECIAL-TREES-0.95.0.md)。

2026-11-19：荒野探险家 0.94.0 新增苹果木 978、苹果树叶 979、结果的苹果树叶 980。苹果木的低两位为原生朝向，自然树基使用 bit 2。树叶的树冠归属与采收状态由游戏生成。978–980 与苹果树苗 939、苹果 940 均禁止写入蓝图 cells。 [方块状态与迁移](../SCIE-Port/docs/APPLE-TREE-0.94.0.md)。

2026-11-18 / 荒野探险家0.94.0共同主线：保留本地0.90.0起新增的detail/home能力，不能用下方另一开发线历史记录中的整段家具禁令覆盖当前矩阵。允许home的960款式0/2、961、973、976精确状态及detail的1014–1020；其余多格/隐藏/储物家居继续拒绝。940苹果、939树体、956书典、972鱼竿、1021猫生成器和118鸡蛋均不属于cells材料。植物新生长DATA只用于运行时，不新增蓝图族/key或DATA白名单；Builder Assistant独立0.25.2的81原版材料/10模板保持。精确范围以本页后续现行home/detail矩阵及SCIE-Port/docs相应JSON为准。

2026-11-18：荒野探险家 0.92.2 调整云天书典正文空行。书典 956/DATA0 仍是手持阅读工具，禁止写入蓝图 cells。蓝图材料、族标签、DATA 范围与模板沿用 v0.25.2 的清单。

2026-11-18：荒野探险家 0.92.1 修复云天书典返回书库。书典 956/DATA0 仍是手持阅读工具，禁止写入蓝图 cells。蓝图材料、族标签、DATA 范围与模板沿用 v0.25.2 的清单。

2026-11-18：荒野探险家 0.92.0 为鱼竿 972/DATA0 加入蓄力抛投和弹道碰撞。鱼竿仍为手持物品，禁止写入蓝图 cells。浮漂和鱼线没有新增蓝图材料、方块、族标签或 DATA 范围。[钓鱼专项](../SCIE-Port/docs/FISHING.md)。

2026-11-18：荒野探险家 0.91.0 扩展鱼竿 972/DATA0 的钓鱼交互。鱼竿仍是不可放置物品，禁止写入蓝图 cells。鱼线、浮漂和鱼出水表现仅在当前会话绘制，无新增蓝图材料、方块、族标签或 DATA 范围。[钓鱼专项](../SCIE-Port/docs/FISHING.md)。

2026-11-17：荒野探险家0.90.0仅统一云天书典UI与显示排版，23个阅读/导入/网络/缓存/身份文件保持。没有新增或移除蓝图方块、族标签、DATA范围、模板或限制；956/940及939树体仍不得作为cells材料。Builder Assistant独立0.25.2、81材料/10模板与预算/取消/撤销保持。[UI专项](../SCIE-Port/docs/CODEX-PAPER-UI-0.90.0.md)。

2026-11-17：荒野探险家0.89.3修复已导入EPUB的解压/XML依赖，不新增或移除蓝图材料、族标签、DATA范围或模板。书典956、苹果940及939树体仍不支持写入cells；Builder Assistant独立0.25.2、81材料/10模板与原预算/取消/撤销保持。[专项](../SCIE-Port/docs/CODEX-EPUB-READ-0.89.3.md)。

2026-11-17：荒野探险家0.89.2仅修复书典系统选书JNI引用释放和失败清理，保留0.89.1苹果不可放置/旧格邻面修复。没有新增或移除蓝图方块、族标签、DATA范围、模板或施工能力；956、940及939树体仍不得作为cells材料。Builder Assistant独立0.25.2、81材料/10模板与原预算/取消/撤销保持。[修复记录](../SCIE-Port/docs/CODEX-PICKER-CRASH-0.89.2.md)。

2026-11-17：荒野探险家0.89.1修复本地书典系统选书，并将苹果940改为不可放置食物；已有940格仅修邻面遮挡并允许原生挖掘回收，不批量修改世界。940、939树体及书典956仍不属于蓝图cells材料；没有新增支持方块、族标签、DATA范围或模板，Builder Assistant仍独立0.25.2及81材料/10模板，原数量/预算/取消/撤销规则保持。[专项](../SCIE-Port/docs/CODEX-PICKER-APPLE-0.89.1.md)。

2026-11-16：荒野探险家0.89.0重做植物模型并为苹果939增加树根/树干/树冠、相对根坐标及采后DATA，野莓903/云莓915增加再生状态。上述模组植物及果实均**不支持**作为蓝图cells材料；不能把939的结构位16/32/48、偏移位或8192采后位直接写进蓝图来绕过生长/占地检查。没有新增、移除或放宽受支持材料/族标签/DATA范围；Builder Assistant独立0.25.2、81材料/10模板、schema1/2/3、10000格/单轴64及原预算/取消/撤销保持。[植物规则与精确DATA](../SCIE-Port/docs/PLANTS-0.89.0.md)。

2026-11-16：荒野探险家0.88.1合并钓鱼修复、五类创造栏、书架973–977与睡眠/恒温床/壁炉修复；不新增蓝图材料/族标签/DATA能力。954、956–977模组物品/家具及963高书架bit7占位不得写入cells。Builder Assistant仍独立0.25.2，81材料/10模板、schema1/2/3、10000格/单轴64与预算/取消/撤销保持。新增书架不代表支持外部设备家具或直接写入2×2占位。[合并记录](../SCIE-Port/docs/MERGE-0.88.1.md)。

2026-11-16：荒野探险家0.86.1修复家居/悬浮陈列器原生睡眠射线安全，壁炉964的点燃热源为1、熄灭0；用户追加966/970床内睡眠恒温12，醒来/拆床即停止。没有新增/移除蓝图材料、族标签、DATA范围或模板；954、956–972仍不得写入cells。Builder Assistant版本、81材料/10模板、schema1/2/3、10000格/单轴64及预算/取消/撤销保持。其它设备制作的书架本轮不处理。详见[修复专项](../SCIE-Port/docs/HOME-SLEEP-FIREPLACE-0.86.1.md)。

2026-11-15 / 荒野探险家0.91.0：新增985/DATA0为猫生成器，属于不可放置物品，**不支持**写入蓝图cells。鸡蛋沿用原生118/蛋类型50，仍是不可放置物品，不新增建筑族或材料白名单。狐狸/兔子/鸡生成器、全部81原生材料与home/detail范围保持。Builder Assistant版本与能力不变。

## 2026-11-15：观景阁楼版示例V4

新增[观景阁楼版书屋](../SCIE-Port/docs/YUNYA-VIEW-LOFT-V4.md)：1249根格、原20×16×15规模。右侧局部观景窗用AncientWindowBlock款式0的侧向玻璃窗，保留门和书架；屋边改现有WoodenSlabBlock上半砖DATA51，茶室屋顶复用平檐/封边坡面，阁楼转身区加宽。仍需荒野探险家0.90.0，无新key/族/DATA范围/生命周期；Builder Assistant仍不支持home/detail，多格/储物/隐藏家居仍禁止。

## 2026-11-15：阁楼版示例V3

新增[阁楼版书屋](../SCIE-Port/docs/YUNYA-LOFT-V3.md)：20×16×15、1248根格，复用0.90.0的WoodenDoorBlock、WoodenStairsBlock（直梯DATA2按原生镜像/旋转编码）和既有detail/home材料，未新增/移除key、族或DATA范围。仅将右侧玻璃替换为门/墙/书架并在既有屋顶内加阁楼；保留V2字节和外包围盒。Builder Assistant仍不支持home/detail，储物/多格家居和隐藏占位仍未开放。

## 2026-11-15 / 荒野探险家0.90.0

独立绘卷新增home族，只允许BookshelfBlock973三款、BookPileBlock976四款、HomeSofaBlock960款式0/2、HomeCoffeeTableBlock961；DATA=variant×8+rotation，rotation0..3、bit2禁止，严格按材料矩阵。只有973/976由原禁止转为支持；974/975/977及963 bit7、储物/多格家居仍禁止。978 variant5/DATA40–47为新增封边坡面，旧0..4保持；979斜撑接缝改变。详见[home精确能力](../SCIE-Port/docs/home-blueprint-capabilities.json)、[古建矩阵](../SCIE-Port/docs/architecture-block-capabilities.json)和[紧凑版](../SCIE-Port/docs/YUNYA-COMPACT-V2.md)。Builder Assistant原版能力表与版本不变。-Z正面看左侧为较大游戏X；预览必须用(x,-z,y)而不是交换YZ。

2026-11-15：新增荒野探险家整屋示例[云崖书屋V1](../SCIE-Port/docs/YUNYA-REFINED-V1.md)：5372格/38×34×36，schema3平铺cells，0.89.0真实导入/材料校验、24组朝向/三角色模拟施工/撤销和数字书房字节回读通过。仅组合现有原生与detail能力，无新key/族/DATA/模板；Builder Assistant不支持detail，973–977及963 bit7仍禁止写入。Android及真实房间待验证。

2026-11-15：用户要求蓝图生成并验证后默认发布到数字书房。遵循[生成/发布技能](../skills/survivalcraft-blueprints/SKILL.md)及[发布契约与记录](BLUEPRINT-PUBLISHING.md)。网站当前仍最多10000格/每轴64，仅认识旧10模板；新古建模板需用实际绘卷解析器展开成cells上传副本，不能篡改family或DATA。此条不改变两工程的方块能力。

2026-11-15：荒野探险家0.89.0的独立绘卷新增古建部件978–984、28外观与`detail`族，`d=rotation|(mirrorX?4:0)|(variant<<3)`按材料限制款式；支持复制、旋转、镜像、保存和分批施工/撤销。精确key/DATA见[专项](../SCIE-Port/docs/ANCIENT-ARCHITECTURE.md)和[机器矩阵](../SCIE-Port/docs/architecture-block-capabilities.json)。**Builder Assistant不支持这些部件或detail族**，本页81原版材料矩阵不变；973–977及963 bit7仍不支持绘卷cells。

2026-11-15：荒野探险家0.88.1完整合入书柜与五分类，保留钓鱼优化。973–977及963 bit7仍不支持蓝图cells，972仍不可放置；Builder Assistant独立版本与材料能力不变。

2026-11-14：荒野探险家0.88.0新增纯装饰书架973（三款）、高书架974（两款）、2×2大书柜975、书堆976（四款）及隐藏占位977。它们**不支持**作为蓝图材料，禁止写入蓝图JSON的cells；963仅bit6窗帘有效，新增的bit7高书架上格同样不得写入。Builder Assistant仍独立0.25.2，81材料/10模板、schema1/2/3及施工限制保持。书架不提供储物或交互，蓝图也不能通过直接写ID创建2×2占位。

2026-11-14：荒野探险家0.87.0把创造栏合并为神器、装备与工具、载具、建造与家居、自然与生物5个Tab，仅改分类键，不改变任何方块/物品ID、DATA、模型、配方或蓝图能力。鱼竿972仍归装备与工具、不可放置、不得写入蓝图cells；书典956、绘卷971及家居957–970同样不得作为蓝图材料。Builder Assistant仍独立0.25.2，81材料/10模板、schema1/2/3及施工限制保持。

2026-11-14：荒野探险家0.86.2只优化钓鱼交互/会话/表现。鱼竿972仍不可放置，禁止作为cells材料；无新方块、族标签、DATA范围、家具模板或蓝图能力变更。Builder Assistant仍独立0.25.2；绘卷维持已纳入main的32768格/单轴128、32格/帧与原施工/取消/撤销。
2026-11-14：荒野探险家0.86.0新增不可放置物品「鱼竿」972/DATA0（SCIEPort.Tools，程序化2×2合成，联机包236）。972不是地形方块，**禁止写入蓝图JSON的cells/材料**，也不新增族标签、DATA范围或家具模板；Builder Assistant仍81材料/10模板、schema1/2/3、10000格/单轴64及原边界/预算/覆盖/取消/撤销。钓鱼不写地形、不改原版水块行为，旧蓝图可继续使用。

2026-11-12：荒野探险家0.84.0只优化骨龙模型（5862三角形/七骨骼），无方块、族标签、DATA、蓝图schema、材料能力或施工规则变更。81材料/10家具模板及绘卷971/书典956/家居957–970不作为cells材料的限制保持。见[模型记录](../SCIE-Port/design/bone-dragon/BUILD_NOTES.md)。

2026-11-12：荒野探险家0.83.0绘卷971取消自定义客户端/主机237握手及真名门槛，确认即本机分批施工，客户端使用目标原生地形ID7请求同步。保留32格/帧、10000格/单轴64、schema1/2/3、81材料/10模板、原DATA/支撑、默认不覆盖/清障确认及取消/撤销。合入家居/优化、书典新UI/导入和工业家具回收，无新增cells材料；不得将绘卷971、书典956或家居957–970写入蓝图cells。Builder Assistant仍独立0.25.2，无源码Link/项目依赖。[0.83验证/同步范围](../SCIE-Port/docs/TIANGONG-DIRECT-0.83.0.md)。

2026-11-12：荒野探险家0.82.0整合天工绘卷并按建筑助手0.25.2修复BCL。SCIEPort绘卷971/DATA0、施工237，保留原家居957–970、家居239和座位238；旧远端测试绘卷957不能作为新版绘卷使用，须先移除再升级重新领取。绘卷971、书典956及SCIEPort家居均不支持作为蓝图cells材料；Builder Assistant与绘卷继续各自按81材料/10家具模板、schema1/2/3、10000格/单轴64及原DATA/支撑/权限/预算/取消/撤销校验。两工程无ProjectReference或源码Link，Builder Assistant版本不变。Android/实际联机待验证，见[专项](../SCIE-Port/docs/TIANGONG-BCL-0.82.0.md)。

2026-11-09：[云崖书屋参考图蓝图](YUNYA-BOOKHOUSE.md)新增9670格、52×47×48的schema3示例，包含左侧独立半屋顶偏屋。仅使用既有25种材料，无新增方块、族、DATA范围或家具模板；81材料/10模板及施工限制保持。真实导入、8组朝向/镜像重载和模拟施工撤销/取消通过，Android及游戏实际效果待验证。

2026-11-09：Builder Assistant 0.25.2适配Android裁剪HTTP及云端缓存/本地文件接口。无支持方块、族标签、DATA、schema或材料能力变更；仍81种材料、10家具模板、10000格/单轴64及原预算/取消/撤销/权限。云端下载仍通过原导入与材料校验，不能把SCIE-Port家具954/957–970加入蓝图JSON。手机/实际联机待验证，见[修复记录](BUILDER-CLOUD-HTTP-0.25.2.md)。


2026-11-11 / 荒野探险家 0.80.0：新增不可放置神器「天工绘卷」957/DATA0，将本清单的 schema1/2/3、81种原版材料、10家具模板及原有DATA/族规则独立适配至 SCIEPort。JSON 的 `kind` 仍是 `builderassistant.blueprint`，旧蓝图可交换；不新增可写入材料或族标签，957本身及954/955/956、其它神器/载具/模组方块依然不能写入蓝图。普通联机玩家可提交蓝图，由主机验证与施工、原生同步；客户端不直接写地形。单轴64、每事务10000格、施工/回滚/撤销每帧32格、复制扫描每帧256格；清障默认关闭并二次确认，只覆盖可安全还原的白名单方块，拒绝容器/实体/未知/流体与无权领地。撤销按发起者隔离且只保存于本次世界会话。Android7723与真实房间待验证；建筑助手原有的普通客户端写入限制不因本次移植而改变。见[天工绘卷专项](../SCIE-Port/docs/TIANGONG-BLUEPRINT.md)。


2026-11-09：Builder Assistant 0.25.1 仅替换云端路径/JSON 转义的数值解码并补充网络诊断；不改变支持材料、族/DATA、schema 1/2/3、81 种材料、10 个家具模板、10000 格/单轴 64 或施工/权限/撤销限制。原始云端蓝图仍经 BlueprintImportService.FromString；Android 刷新和实机流程待复测。

2026-11-09：Builder Assistant 0.25.0 新增云端蓝图库 V1.0，下载复用原导入与材料校验；schema 1/2/3、81 种材料、10 个家具模板、族/DATA、10000 格/单轴 64 和施工/权限/撤销能力保持。新导出仍 schema 3，不因来自网站而允许额外材料。云端缓存/存储不写世界二进制存档；Android 与联机真实验收待验证。见 [专项记录](BUILDER-ASSISTANT-CLOUD-V1.md)。

2026-11-08：SCIE-Port 0.81.0合并远端PixelFX和书典本地TXT/EPUB书库，无新增方块/族/DATA或蓝图能力。书典956不可放置，954及957–970仍不得用于蓝图JSON；Builder Assistant现有81材料/10模板、schema及施工限制保持独立。

2026-11-08：将荒野探险家与内置云天书典长期统一开发/版本/产物、直接在main维护写入开发规范，复核现有0.80.1统一包。未改变方块、族标签、DATA范围或蓝图生成能力；书典956不可放置，仍不得用于蓝图JSON。Builder Assistant原81材料/10模板、schema及施工安全限制保持，与移植工程保持独立。

2026-11-08：SCIE-Port 0.80.1仅修复普通玩家主机来源及会话校验，涉及真名回执、星门和骨龙状态等同步；不新增/移除方块、族标签、DATA范围或蓝图能力。Builder Assistant原81材料/10模板、schema与安全限制保持；954、957–970仍不支持作为蓝图材料，不得直接写入JSON，无跨工程源码/资产引用。Android与真实联机待验证。

2026-11-08：SCIE-Port 0.80.0新增运行时沙发/餐椅坐姿与壁炉原生取暖/照明，仅Release编译并增量打包，按用户要求未运行自动测试或游戏，实机待验证。无新增方块、族、DATA或蓝图生成能力；954、957–970仍**不支持**作为Builder Assistant蓝图材料，禁止直接写入其JSON。原81材料/10模板、schema和安全限制保持，没有跨工程源码/资产引用。

2026-11-08：SCIE-Port现代科技家居/扩展已构建为荒野探险家0.79.0，Windows导入/离线与原生隔离检查通过，Android/真实世界和联机待验证。954、957–970仍**不支持**作为Builder Assistant蓝图材料，禁止直接写入其JSON；储物和多格结构不能跳过移植工程生命周期。Builder Assistant原81材料/10模板、族/DATA/schema及边界/预算/覆盖/取消/撤销不变，无跨工程源码或资产引用。

2026-11-08：SCIE-Port本地新增壁炉964、双人餐桌965、双人床966、床头柜967、挂画968及隐藏占位969/970。这些均**不支持**作为Builder Assistant蓝图材料或族标签，禁止直接在蓝图JSON写入964–970及其DATA；床/餐桌占位、储物和睡眠需走移植工程生命周期。Builder Assistant原81材料/10模板/合法DATA/schema/边界/预算/覆盖/取消/撤销保持，没有跨源码/资产引用。本轮未构建/自动测试/启动游戏，运行待验证。

2026-11-08：SCIE-Port本地现代科技家居V2只修改954/957–963美术和自有储物可存入上限（16→8，旧后8槽保留只取）；ID/DATA/GUID/协议、家居配对与碰撞保持。它们仍**不支持**写入Builder Assistant蓝图JSON，无新材料、族或DATA范围；原81材料/10模板及安全限制保持。本轮按用户要求未构建/未运行自动测试/未启动游戏，V2运行状态待验证。

2026-11-08：SCIE-Port 0.78.0新增家居957–962及隐藏上部963。它们**不属于Builder Assistant支持材料**，不得在蓝图JSON使用这些ID、家居DATA或新增对应族标签；储物与两格结构必须走移植工程本身的实体/配对生命周期，直接写ID不能替代。Builder Assistant仍支持原有81种材料、10个结构家具模板，族/DATA/schema/边界/预算/覆盖/取消/撤销能力保持。两个工程没有跨源码或资产引用。

2026-11-04：荒野探险家0.77.0内置云天书典，956/DATA0迁入SCIEPort.dll、归SCIEPort.Tools并新增工具槽位主题；该物品仍不可放置，不属于蓝图材料，不得写入蓝图JSON。81种材料、10家具模板、族/DATA/schema、边界/批量预算/覆盖/取消/撤销能力均保持，未引入跨Builder Assistant源码或资源引用。

2026-11-04：CelestialCodex 0.1.4仅适配客户端Android HTTP裁剪接口、补充诊断与成员审计；956/DATA0仍不可放置且不得用于蓝图，无新材料/族/DATA/家具或地形能力。81种材料、10家具模板、schema、边界/预算/覆盖/取消/撤销限制保持。
2026-11-06：SCIE-Port 0.78.0仅为948/951/952/953神器叠加PixelFX并扩展离线图集；无新方块/物品ID、族、DATA、地形/施工能力或跨工程资源引用。神器仍不可放置、不可写入蓝图，81材料、10家具模板、schema及边界/数量/覆盖/取消/撤销限制保持。

2026-11-06：SCIE-Port 0.77.1仅优化PixelFX空闲/屏外/覆盖预算并增加神器特效选型md规范；无新资源身份、方块/物品ID、族、DATA或地形操作。942/943神器仍不可放置、不可写入蓝图，81材料、10家具模板、schema与施工限制保持。

2026-11-05：SCIE-Port 0.77.0 / PixelFX V0.1只增加妙尔尼尔场景精灵播放器和PNG/JSON，不改变方块ID、族标签、DATA、地形或施工能力。942/943神器仍不可放置、不可写入蓝图；现有81材料、10家具模板、schema与边界/数量/覆盖/取消/撤销限制保持。

2026-11-04：CelestialCodex 0.1.3仅替换客户端HTTP取消/超时机制及验证守卫。956/DATA0、GUID、分类/资源保持，无地形或蓝图能力变化；956仍不可放置且不得用于蓝图。81种材料、10家具模板、族/DATA/schema与施工限制保持。

2026-11-04：CelestialCodex 0.1.2补充客户端网络诊断及未压缩请求头，不改变956/DATA0、GUID、分类或资源身份，不写地形。956仍不可用于蓝图；现有81种材料、10家具模板、族/DATA/schema及施工限制保持。

2026-11-04：CelestialCodex 0.1.1仅修复Android阅读界面的集合接口闪退及异常隔离。956/DATA0、分类、GUID、资源身份保持，不新增/移除蓝图材料、族标签或DATA范围。书典不可放置、不得写入蓝图；81种材料、10种家具模板和施工限制保持。

2026-11-04：独立阅读工具 CelestialCodex 新增物品 **956 / DATA0**，不可放置，不属于 Builder Assistant 蓝图材料。不得在蓝图 JSON 使用956或新增书典方块族；现有81种材料、10种家具模板、族标签、合法DATA、schema及施工限制保持。该 Mod 不写地形、无跨工程源码/资产引用。

2026-11-03 SCIE-Port 0.76.2仅修复阿比斯普通玩家普攻同步与释放反馈，无新方块、物品ID、族标签、DATA或地形写入。Builder Assistant的81种材料、10家具模板、schema及边界/预算/覆盖/取消/撤销限制保持；神器与954带库存陈列器仍不能作为蓝图材料。

2026-11-03 从最新main `644aa47`重新构建SCIE-Port 0.76.1，仅生成安装包与记录验证结果，未修改功能。Builder Assistant的81种材料、族标签、合法DATA、10家具模板、schema及施工限制保持；953/955神器和954带库存陈列器仍不能作为蓝图材料。

2026-11-03 SCIE-Port 0.76.1合并远端随机召唤/60秒冷却，保留圣剑953、悬浮陈列器954与图谱955。无新增/移除方块、族标签或地形写入；954带库存实体仍不能用蓝图JSON创建，953/955不可放置且不属于Builder Assistant材料。81种材料、合法DATA、10家具模板、schema及边界/预算/覆盖/取消/撤销限制保持。

2026-11-02 SCIE-Port 0.76.0合并两边main：保留不可放置神器953/955及带库存陈列器954，新增内容仅为夜魇骑士实体与军势管理；这些均不属于Builder Assistant蓝图材料。81材料、10家具模板、族/合法DATA/schema和边界/覆盖/取消/撤销限制保持，无新增蓝图或批量地形写入能力。

2026-11-01 SCIE-Port 0.75.2仅适配图谱权限、星门与设置的解析接口；无新材料/方块ID/族/DATA、家具、schema或地形写入。神器和带库存954仍不能加入Builder Assistant蓝图；81材料、10家具模板与边界/覆盖/取消/撤销限制保持。

2026-11-01 SCIE-Port 0.75.1仅修正图谱/星门存档的GUID解析运行时依赖，无新方块/族/DATA/材料/家具或地形写入能力。952/955等神器及带库存954仍不能用于Builder Assistant蓝图；81材料、10家具模板、schema与边界/覆盖/取消/撤销限制保持。

2026-11-01 SCIE-Port 0.75.0仅将阿比斯军势改为主机随机召唤，不新增方块、物品ID、族、DATA、实体模板或地形写入能力。952仍为不可放置神器，不能用于Builder Assistant蓝图；81材料、10家具模板、合法DATA/schema、边界/覆盖/取消/撤销限制保持。

2026-11-01 SCIE-Port 0.74.0新增不可放置神器图谱955/DATA0及世界内真名权限，不新增建筑能力。955/既有神器/带库存954均不能写入Builder Assistant蓝图；81材料、10家具模板、族、合法DATA、schema、边界/覆盖/取消/撤销限制保持。

2026-11-01 SCIE-Port 0.73.0合并远端雷锤/昆古尼尔技能更新，保留953/954；这些物品与带库存陈列器仍不能写入Builder Assistant蓝图。81材料、10家具模板、族/DATA/schema及施工限制保持。

更新于2026-10-31。支持 **81种**原版材料、10种结构块家具模板；本轮新增18种地形和装饰材料。格式见[统一规范](BLUEPRINT-SPEC.md)，精确合法DATA见[代码生成矩阵](blueprint-block-capabilities.json)，提示词见[AI生成提示](AI-BLUEPRINT-PROMPT.md)。schema1/2/3继续可读，新输出使用schema3。

Windows固定哈希x25.01.17的ABI及隔离规则验证与Android7723实机分开记录；真实游戏、手机行为和联机同步均待验证。SCIE-Port是独立工程，神器/载具及其ID不能用于蓝图。

2026-11-01 SCIE-Port 0.72.0新增悬浮陈列器954/DATA0，为带单件库存的方块实体，归SCIEPort.Building。**不属于Builder Assistant支持材料**：仅写954不能创建/保存其库存实体，因此不得在蓝图JSON内使用954或创建陈列器族标签。81种材料、合法DATA、10家具模板、schema、覆盖/边界/取消/撤销限制保持，无跨工程源码或资产引用。

2026-11-01 SCIE-Port 0.71.0只修正圣剑953的附魔定位、下劈/余光持续伤害和阿瓦隆恢复，不增加地形写入。953/DATA0仍为不可放置神器，不能加入蓝图；81种材料、族标签、合法DATA、10家具模板、schema及施工限制均保持。

2026-11-01 SCIE-Port 0.70.0仅重设圣剑953的金色展示、附魔/快速解放/阿瓦隆技能。953仍为不可放置神器，DATA0不代表可用于蓝图；无新增材料/族标签/DATA范围/家具/地形写入，81种原版材料与10家具模板、schema和施工限制不变。

2026-11-01 SCIE-Port 0.69.0新增神器圣剑·Excalibur（物品953，创造DATA=0、不可放置），仅技能与视觉/战斗用途。953不属于蓝图支持材料，不得生成该ID或神器族标签；81种材料、合法DATA、10家具模板、schema与施工限制保持不变。圣剑不新增地形写入能力。
2026-11-02 SCIE-Port 0.72.0仅调整运行时军势随机召唤、60秒冷却及面板入口，无新方块/物品/生成蛋ID，无地形写入；81种材料、族标签、DATA范围、家具模板及施工限制保持。

2026-11-02 SCIE-Port 0.71.0新增运行时召唤实体SCIEPortNightmareKnight及原创模型；不是蓝图材料或生成蛋，不新增方块/物品ID，不写地形。81种材料、族标签、DATA范围、家具模板及施工限制保持。

2026-11-02 SCIE-Port 0.70.1仅精简军势面板和操作文案，无新方块/物品/生成蛋ID与地形写入；81种材料、族标签、DATA范围、家具模板及建造限制保持。

2026-11-02 SCIE-Port 0.70.0仅增加契约生物护卫/自由行动/攻击模式及取消强制向外让路，不新增方块/物品/生成蛋ID，不写地形；81种蓝图材料、族标签、DATA范围、家具模板和建造限制保持。

2026-11-01 SCIE-Port 0.67.0仅增加唯一骨龙召唤/骑乘飞行及控制控件，无蓝图材料、族、DATA、地形或建筑写入能力变化，无新方块/物品/生成蛋ID。

2026-11-01 SCIE-Port 0.66.0仅增加契约生物骑乘/追击/让路、治疗与次位面单只管理，无蓝图材料、族、DATA、地形或建筑写入能力变化。

2026-11-01 SCIE-Port 0.65.3仅调整军势生命、转化与断界斩反馈/朝向，无蓝图材料、族、DATA或建筑操作能力变化。

2026-11-01 SCIE-Port 0.65.2仅调整军势生物属性和生命面板，无可建造材料、族、DATA或蓝图施工能力变化。

2026-11-01 SCIE-Port 0.65.1仅修复契约实体模型骨骼超限和增加资源检查；无蓝图材料、族、DATA或建筑能力变更。

2026-10-31 SCIE-Port 0.65.0新增运行时契约实体SCIEPortCerberus及原创模型，不是可建造材料/生成蛋，不新增方块ID；蓝图81种材料、族、DATA、建筑限制全部保持。

2026-10-31 SCIE-Port 0.64.1仅修复军势面板和管理请求判定/反馈，无材料、DATA、族、建筑或蓝图写入能力变更。

2026-10-31 SCIE-Port 0.64.0只改阿比斯军势/技能，夜魇战马为运行时原生实体，次位面保存非建筑能力；81种材料、族、DATA与蓝图限制保持，不新增可建造方块。

2026-10-31 SCIE-Port 0.63.0双权柄：阿比斯952、DATA及所有蓝图材料/族规则不变；新增死亡技能、运行时契约生物和252协议不属于可建造方块，不能写入蓝图JSON。无新增地形/建筑写入能力。

## v0.24.0 新增材料

| 类型 | f | 精确d | 支撑与自然行为 |
|---|---|---|---|
| DirtBlock | cube | 0 | 泥土；邻近草地可自然扩散到泥土 |
| IceBlock | cube | 0 | 冰；天气或其他原生机制可破坏/改变，不冻结环境 |
| SandBlock / GravelBlock | falling | 0 | 沙/砂砾；Y>0需下方完整顶面或耕地，按依赖先建支撑，完工复核 |
| GrassBlock | grass | 0/1 | 0普通、1积雪边缘标记；由上方积雪和光照等环境重算，不是颜色 |
| SoilBlock | soil | 0..7 | 位0湿润，位1..2肥力0..3；会受踩踏、覆盖、灌溉等影响 |
| SnowBlock | snow | 0 | 固定1/8格薄雪，不能用DATA改变厚度；支撑用原生CanSupportSnow |
| TallGrassBlock | plant | 0/8 | 0成熟高草，8幼草；下方需泥土/草地/沙/耕地，幼草可长大 |
| RedFlowerBlock / PurpleFlowerBlock / WhiteFlowerBlock | plant | 0/1 | 0成熟花、1幼花；土类支撑规则同上，幼花可长大 |
| DryBushBlock / LargeDryBushBlock | plant | 0 | 枯灌木；土类支撑规则同上，拒绝幼草/幼花的DATA |
| FallenLeavesBlock | groundcover | 0 | 固定1/16格落叶；需不透明支撑，受季节/天气影响 |
| CarpetBlock | carpet | 0..15 | 颜色索引；需不透明支撑，降雨可使其消失 |
| GravestoneBlock | gravestone | 0..15 | 低3位造型0..7，位3轴向0/1；每90°切换轴向，镜像保持轴向 |
| JackOLanternBlock | lantern | 0..3 | 南瓜灯四向；下方需不透明顶面或栅栏，保留原生发光 |
| CairnBlock | cairn | 0 | 石堆；本工具要求不透明地基，只开放0，不复制原生掉落变种DATA |

所有依附材料的支撑可来自蓝图，也可来自已加载世界；清障不绕过支撑要求。不透明地基不等于任意碰撞形状，沙/砂砾的活板门等特殊支撑暂不接受。不可悬空生成沙柱；Y=0按原生世界底边视为沙/砂砾隐式支撑。

**自然材料可以导入和建造，但不会被永久定格。** 本版不拦截天气、随机轮询、移动沙块、自然生长或掉落。撤销只对仍匹配已写值的格子执行，已自然变化/被玩家修改的格子保留；不保证回收移动方块、掉落物或撤回周围自然传播。`environmentMutable=true`、`undoTerrain=false`记录这一边界，并非禁用已有撤销。

[18种材料展台JSON](examples/blueprint-materials-v3.json)可直接导入；不需要新schema。该展台没有真实水、岩浆、电路、容器或实体状态。

## 家具模板（v0.19.0 / schema 3）

原生 `FurnitureBlock`（227）仍不支持写入 `cells`；不接受设计 ID 或原始家具 DATA。
`furniturePlacements` 是独立的模板调用接口，当前全部降级为本清单已支持的结构块。
不会产生家具实体、世界设计表条目或新方块族，不新增可作者化 DATA 范围。

```json
{
  "schemaVersion": 3,
  "kind": "builderassistant.blueprint",
  "name": "书屋布局",
  "cells": [{"x":0,"y":0,"z":0,"key":"PlanksBlock"}],
  "furniturePlacements": [
    {"templateId":"TallBookshelf_A","x":1,"y":1,"z":1,"rotation":0},
    {"templateId":"ReadingDesk_A","x":1,"y":1,"z":4,"rotation":0},
    {"templateId":"WoodChair_A","x":2,"y":1,"z":6,"rotation":2}
  ]
}
```

`templateId` 必须精确匹配（区分大小写）。`x/y/z` 是相对联合蓝图原点的整数，
表示旋转后包围盒最小角；`rotation` 必填且为 0/1/2/3，对应几何旋转 0/90/180/270 度，
一次旋转 `(dx,dz)→(-dz,dx)`。模板默认前向为 -Z，依次转向 +X、+Z、-X。
这不是原生方块 DATA 的方向编码。`mirrorX` 可省略，若提供必须为布尔值，在旋转后镜像 X。
`color` 可省略或为 `"natural"`；`variant` 可省略或为 `"default"`；其他值明确拒绝，
不会悄悄忽略颜色请求。家具蓝图相对坐标须在 ±1000000 内以防溢出。

| 精确模板 id | 名称 | 未旋转尺寸 X×Y×Z | 实际写入格数 |
| --- | --- | --- | --- |
| TallBookshelf_A | 高书架 | 3×4×1 | 12 |
| WideBookshelf_B | 宽书架 | 5×3×1 | 15 |
| CornerBookshelf_C | 转角书架 | 3×4×3 | 20 |
| ReadingDesk_A | 阅读桌 | 3×2×1 | 5 |
| WritingDesk_B | 写字桌 | 4×2×1 | 6 |
| WoodChair_A | 木椅 | 1×2×2 | 3 |
| Bench_A | 长椅 | 3×2×2 | 9 |
| Cabinet_A | 木柜 | 2×4×1 | 8 |
| Bed_A | 床榻 | 2×2×3 | 12 |
| LampStand_A | 灯架 | 1×4×1 | 4 |

所有模板支持四向旋转；奇数 rotation 交换 X/Z 尺寸。占地包围盒为
`[x,x+旋转尺寸X-1] × [y,y+尺寸Y-1] × [z,z+旋转尺寸Z-1]`（含端点）。
家具的整个包围盒不能与结构 cells、门隐式上半格或其他家具包围盒重叠，清障模式也不能放宽
蓝图内部重叠。世界中包围盒空隙也做施工前净空检查；开启原有覆盖/清软障规则时按该规则校验，
但空隙不产生写入，原有物体不会被清掉。执行中仍对每个实际写入格重新检查。

`cells: []` 可用于纯家具布局；结构和展开家具合计 **≤10000 格、每轴≤64**，仍每批≤32，
全局归一化后同时平移结构和家具坐标，先结构、后家具，共享一次取消、失败回滚和撤销。
JSON 导出保留模板引用；整份蓝图旋转/镜像也保留引用。
书架中的“书”用砖块表示，床不能睡觉，木柜不储物，灯架不发光，椅子不提供原生坐下功能。
这些是整格尺度的装饰组合，精细度低于原生铁锤微体素家具；**Android 7723 效果待验证**。
完整取证和后续原生后端条件见 [FURNITURE-TEMPLATES.md](FURNITURE-TEMPLATES.md)。


## JSON 格式与兼容性

继续读取 schemaVersion 1/2/3，新生成和保存统一导出 3（包括纯 cells）。`d` 是该类型/族的原生 DATA 整数，已经能够无歧义表达颜色、角形、轴向和朝向，家具模板以独立 furniturePlacements 列表使用 schemaVersion 3，精细方块仍沿用原有 DATA 编码。旧文件中的合法值含义不变；新状态文件不能由旧 Mod 完整重建，应升级 Mod，不能删掉 `d` 降级。

```json
{
  "schemaVersion": 3,
  "kind": "builderassistant.blueprint",
  "name": "painted-sample",
  "size": {
    "x": 1,
    "y": 1,
    "z": 1
  },
  "materials": [
    {
      "id": 0,
      "key": "BricksBlock",
      "block": "BricksBlock"
    }
  ],
  "cells": [
    {
      "x": 0,
      "y": 0,
      "z": 0,
      "m": 0,
      "d": 7
    }
  ]
}
```

- `cells` 最多 10000 格，任何轴最多 64 格；引擎生成的门上半格也计入事务、尺寸和批次限制。每批最多 32 格，撤销和回滚也分批。
- 坐标必须是整数、唯一；规范化后最小角为 (0,0,0)。`size` 若提供必须与计算结果一致。
- 材料可用 `materials`+`m`，也可用 cell 的 `key`。`materials[].block` 若提供，必须与材料映射一致。
- `f` 缺省为 `cube`，`d` 缺省为 0；任何非 cube 材料必须显式写对应 `f`（见机器矩阵）。非字符串 `f` 拒绝。
- 非法 DATA、无颜色标志但带颜色负载、未定义的楼梯 corner=3、原木别名 3 和未知高位全部拒绝，不做掩码截断。
- `props`、复杂实体状态、可执行 `buildOps` 继续拒绝。不得写数字方块 ID、Mod 工具 ID 或未开放类型。

## DATA 精确定义

颜色 `c` 为 0..15 的调色板索引；未染色与染色 0 是不同状态，必须保留颜色存在标志。下列公式中的“未染色”只存几何值 `g`；不要把有间隙的合法集合当连续范围。

| f | 未染色/基础 DATA | 染色 DATA | 状态含义 |
|---|---|---|---|
| cube | 0 | 仅九种 PaintedCube：`1+2*c` | 其他 cube 包括 Window/FramedGlass 只能为 0 |
| stairs | `g=0..23` | `g+32+64*c` | rot=g&3；upsideDown=(g&4)!=0；corner=(g>>3)&3，只允许 0/1/2 |
| slab | `g=0..1` | `g+2+4*c` | g=1 为上半砖 |
| fence | `g=0..15` | `g+16+32*c` | 位0=+X、1=-X、2=+Z、3=-Z；连接由引擎重算，颜色不变 |
| door | 0..15 | 不支持染色 | 低2位旋转，位2开合，位3铰链；JSON 只放下半格 |
| log | 0/1/2 | 不支持染色 | 0=Y轴竖直，1=Z轴，2=X轴；3虽可被 getter 别名解读，但 setter 不生成，拒绝 |
| ladder | 0..3 | 不支持染色 | 安装面编号，背面需不透明支撑面 |
| torch | 0..4 | 不支持染色 | 0..3 为侧面，4 为地面；5 天花板不允许 |

九种 PaintedCube：`CobblestoneBlock`、`StoneBrickBlock`、`PlanksBlock`、`BricksBlock`、`BasaltBlock`、`GraniteBlock`、`MarbleBlock`、`SandstoneBlock`、`ClayBlock`。例如 Bricks DATA=7 是染色索引3；WoodenStairs DATA=995 是旋转3、普通直楼梯、颜色15；WoodenSlab DATA=63 是上半砖、颜色15。

坐标旋转 `(dx,dz)->(-dz,dx)`；旋转编号每次减1 mod4。镜像反转 X；普通朝向编号 `(-r)&3`；楼梯角形镜像为 `(1-r)&3`；门镜像还切换位3。横向原木每次90度互换1/2，X镜像不变。所有颜色位保留。

## 支持的具体类型（由当前机器矩阵列出）

### cube

`CobblestoneBlock`, `StoneBrickBlock`, `PlanksBlock`, `BricksBlock`, `GlassBlock`, `BasaltBlock`, `GraniteBlock`, `MarbleBlock`, `SandstoneBlock`, `ClayBlock`, `LimestoneBlock`, `MalachiteBlock`, `CoalBlock`, `CoalOreBlock`, `CopperBlock`, `CopperOreBlock`, `DiamondBlock`, `DiamondOreBlock`, `GermaniumOreBlock`, `IronBlock`, `IronOreBlock`, `SaltpeterOreBlock`, `SemiconductorBlock`, `SulphurOreBlock`, `FramedGlassBlock`, `WindowBlock`, `WickerLampBlock`, `SpruceLeavesBlock`, `TallSpruceLeavesBlock`, `DirtBlock`, `IceBlock`

### stairs

`WoodenStairsBlock`, `CobblestoneStairsBlock`, `StoneStairsBlock`, `StoneBrickStairsBlock`, `BrickStairsBlock`, `BasaltStairsBlock`, `MarbleStairsBlock`, `SandstoneStairsBlock`, `DirtStairsBlock`

### slab

`WoodenSlabBlock`, `CobblestoneSlabBlock`, `StoneSlabBlock`, `StoneBrickSlabBlock`, `BrickSlabBlock`, `BasaltSlabBlock`, `MarbleSlabBlock`, `SandstoneSlabBlock`, `DirtSlabBlock`

### fence

`WoodenFenceBlock`, `StoneFenceBlock`, `BrickFenceBlock`, `BasaltFenceBlock`, `IronFenceBlock`

### door

`WoodenDoorBlock`, `IronDoorBlock`, `CellDoorBlock`

### log

`OakWoodBlock`, `BirchWoodBlock`, `SpruceWoodBlock`, `MimosaWoodBlock`, `PoplarWoodBlock`

### ladder

`WoodenLadderBlock`, `IronLadderBlock`

### torch

`TorchBlock`

### falling

`SandBlock`, `GravelBlock`

### grass

`GrassBlock`

### soil

`SoilBlock`

### snow

`SnowBlock`

### plant

`TallGrassBlock`, `RedFlowerBlock`, `PurpleFlowerBlock`, `WhiteFlowerBlock`, `DryBushBlock`, `LargeDryBushBlock`

### groundcover

`FallenLeavesBlock`

### carpet

`CarpetBlock`

### gravestone

`GravestoneBlock`

### lantern

`JackOLanternBlock`

### cairn

`CairnBlock`

## 逻辑材料键

| key | 真实类型 |
|---|---|
| `StoneBase` | `CobblestoneBlock` |
| `StoneWall` | `StoneBrickBlock` |
| `WoodWall` | `PlanksBlock` |
| `WoodTrim` | `PlanksBlock` |
| `Roof` | `BricksBlock` |
| `Glass` | `GlassBlock` |
| `Floor` | `PlanksBlock` |
| `RoofStairs` | `WoodenStairsBlock` |
| `InteriorStairs` | `WoodenStairsBlock` |
| `EntryDoor` | `WoodenDoorBlock` |
| `WindowSill` | `StoneSlabBlock` |
| `FlatDeck` | `StoneSlabBlock` |
| `GardenFence` | `WoodenFenceBlock` |
| `StoneRailing` | `StoneFenceBlock` |
| `InteriorWall` | `PlanksBlock` |
| `SupportBeam` | `PlanksBlock` |
| `LogTrunk` | `OakWoodBlock` |
| `LogBranch` | `OakWoodBlock` |
| `Leaves` | `SpruceLeavesBlock` |

## 支撑、施工与撤销

梯子/火把沿用既有安装面规则；新地面依附材料使用正下方一格。BuildPlanner按依赖先放支撑，BuildTask在写前和完工阶段分批复核；撤销按逆依赖移除，恢复失败保留队列。门关联格限制、10000格事务/64格单轴/32格批次、区块等待、主机权限和保护后续修改不变。

`preserveData`表示JSON/复制/旋转编解码无损，不保证引擎永不重算状态。原生楼梯/栅栏连接、草地积雪标记、幼苗生长、天气和耕地变化仍由游戏管理。没有全子系统撤销承诺。

## 逐类型能力矩阵

放置、复制、旋转、镜像和保存均为规则支持；手机实际效果待验证。完整allowedData数组、requiresSupport和environmentMutable由代码导出。

| 类型 | f | 支撑 | 自然变化 | terrain完整恢复保证 | 全子系统恢复保证 |
|---|---|:---:|:---:|:---:|:---:|
| `CobblestoneBlock` | cube | 否 | 否 | 是 | 是 |
| `StoneBrickBlock` | cube | 否 | 否 | 是 | 是 |
| `PlanksBlock` | cube | 否 | 否 | 是 | 是 |
| `BricksBlock` | cube | 否 | 否 | 是 | 是 |
| `GlassBlock` | cube | 否 | 否 | 是 | 是 |
| `BasaltBlock` | cube | 否 | 否 | 是 | 是 |
| `GraniteBlock` | cube | 否 | 否 | 是 | 是 |
| `MarbleBlock` | cube | 否 | 否 | 是 | 是 |
| `SandstoneBlock` | cube | 否 | 否 | 是 | 是 |
| `ClayBlock` | cube | 否 | 否 | 是 | 是 |
| `LimestoneBlock` | cube | 否 | 否 | 是 | 是 |
| `MalachiteBlock` | cube | 否 | 否 | 是 | 是 |
| `CoalBlock` | cube | 否 | 否 | 是 | 是 |
| `CoalOreBlock` | cube | 否 | 否 | 是 | 是 |
| `CopperBlock` | cube | 否 | 否 | 是 | 是 |
| `CopperOreBlock` | cube | 否 | 否 | 是 | 是 |
| `DiamondBlock` | cube | 否 | 否 | 是 | 是 |
| `DiamondOreBlock` | cube | 否 | 否 | 是 | 是 |
| `GermaniumOreBlock` | cube | 否 | 否 | 是 | 是 |
| `IronBlock` | cube | 否 | 否 | 是 | 是 |
| `IronOreBlock` | cube | 否 | 否 | 是 | 是 |
| `SaltpeterOreBlock` | cube | 否 | 否 | 是 | 是 |
| `SemiconductorBlock` | cube | 否 | 否 | 是 | 是 |
| `SulphurOreBlock` | cube | 否 | 否 | 是 | 是 |
| `FramedGlassBlock` | cube | 否 | 否 | 是 | 是 |
| `WindowBlock` | cube | 否 | 否 | 是 | 是 |
| `WickerLampBlock` | cube | 否 | 否 | 是 | 否 |
| `SpruceLeavesBlock` | cube | 否 | 否 | 是 | 否 |
| `TallSpruceLeavesBlock` | cube | 否 | 否 | 是 | 否 |
| `WoodenStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `CobblestoneStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `StoneStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `StoneBrickStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `BrickStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `BasaltStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `MarbleStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `SandstoneStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `DirtStairsBlock` | stairs | 否 | 否 | 否 | 否 |
| `WoodenSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `CobblestoneSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `StoneSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `StoneBrickSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `BrickSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `BasaltSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `MarbleSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `SandstoneSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `DirtSlabBlock` | slab | 否 | 否 | 是 | 否 |
| `WoodenFenceBlock` | fence | 否 | 否 | 否 | 否 |
| `StoneFenceBlock` | fence | 否 | 否 | 否 | 否 |
| `BrickFenceBlock` | fence | 否 | 否 | 否 | 否 |
| `BasaltFenceBlock` | fence | 否 | 否 | 否 | 否 |
| `IronFenceBlock` | fence | 否 | 否 | 否 | 否 |
| `WoodenDoorBlock` | door | 否 | 否 | 否 | 否 |
| `IronDoorBlock` | door | 否 | 否 | 否 | 否 |
| `CellDoorBlock` | door | 否 | 否 | 否 | 否 |
| `OakWoodBlock` | log | 否 | 否 | 是 | 否 |
| `BirchWoodBlock` | log | 否 | 否 | 是 | 否 |
| `SpruceWoodBlock` | log | 否 | 否 | 是 | 否 |
| `MimosaWoodBlock` | log | 否 | 否 | 是 | 否 |
| `PoplarWoodBlock` | log | 否 | 否 | 是 | 否 |
| `WoodenLadderBlock` | ladder | 是 | 否 | 是 | 否 |
| `IronLadderBlock` | ladder | 是 | 否 | 是 | 否 |
| `TorchBlock` | torch | 是 | 否 | 是 | 否 |
| `DirtBlock` | cube | 否 | 是 | 否 | 否 |
| `IceBlock` | cube | 否 | 是 | 否 | 否 |
| `SandBlock` | falling | 是 | 是 | 否 | 否 |
| `GravelBlock` | falling | 是 | 是 | 否 | 否 |
| `GrassBlock` | grass | 否 | 是 | 否 | 否 |
| `SoilBlock` | soil | 否 | 是 | 否 | 否 |
| `SnowBlock` | snow | 是 | 是 | 否 | 否 |
| `TallGrassBlock` | plant | 是 | 是 | 否 | 否 |
| `RedFlowerBlock` | plant | 是 | 是 | 否 | 否 |
| `PurpleFlowerBlock` | plant | 是 | 是 | 否 | 否 |
| `WhiteFlowerBlock` | plant | 是 | 是 | 否 | 否 |
| `DryBushBlock` | plant | 是 | 是 | 否 | 否 |
| `LargeDryBushBlock` | plant | 是 | 是 | 否 | 否 |
| `FallenLeavesBlock` | groundcover | 是 | 是 | 否 | 否 |
| `CarpetBlock` | carpet | 是 | 是 | 否 | 否 |
| `GravestoneBlock` | gravestone | 是 | 否 | 是 | 否 |
| `JackOLanternBlock` | lantern | 是 | 否 | 是 | 否 |
| `CairnBlock` | cairn | 是 | 否 | 是 | 否 |

## 尚未开放

- 容器/库存/文本/方块实体：箱子、熔炉、发射器、告示牌等。
- 原生FurnitureBlock设计注册与设计表、复杂交互家具。
- 流体传播、火、爆炸物、活塞、电路与电控门类（活板门、栅栏门等）。
- 树苗长成整树、农作物跨格改土、季节落叶树冠和藤蔓延迟扩展等尚未逐类接入的生长方块。
- 未知自定义Mod方块。未进入本清单的类型仍拒绝，不能把“除超复杂都想扩展”理解为直接放开全部原版ID。

详细取证、验证和设备清单见[v0.24报告](BUILDER-MATERIALS-0.24.0.md)与[165类审计](blueprint-block-audit-x25.01.17.md)。批量生成前以当前机器矩阵为准。
