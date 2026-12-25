# 兼容性矩阵

## 1.27.0 · 圣诞更新

合并 1.26.0 浮空主岛与圣诞分支。方块 842–844、衣物索引 204–207 和 224 号包动作 8 详见[移植兼容性记录](../SCIE-Port/docs/COMPATIBILITY.md)。Android 7723 和真实联机待验证。

## 2026-12-25 · 荒野探险家 1.23.2.3 · 圣诞礼物与圣诞袜（本地测试）

Windows Net_x25.01.17、2.4.0.0、API 1.42、net472 离线交互和奖励检查已确认。新增 842–844，包内增加一个 CSV、四个模型与一张纹理，224 号包追加动作 8 传输彩带位置。原加载器及 XDB 保持。各端须同版，外部 ID 占用、Android 7723、真实联机待验证。此构建基于 1.23.2，只用于新测试世界。[专项记录](../SCIE-Port/docs/CHRISTMAS.md)

## 2026-12-25 · 荒野探险家 1.23.2.2 · 圣诞老人套装（本地测试）

Windows Net_x25.01.17、2.4.0.0、API 1.42、net472 原生衣物合并、穿脱和模型导入已确认。沿用衣物块 203，新增低八位索引 204–207。外部模组须检查衣物索引冲突。基于 1.23.2，仅限新测试世界。云端 1.26.0 合并、Android 7723 和真实联机待验证。[专项记录](../SCIE-Port/docs/SANTA-SUIT.md)

## 荒野探险家 1.26.0 · 浮空主岛

Windows Net_x25.01.17 已确认地形分块、原生模型导入和雪橇无雪落点检查。新增 835–840，保持 Builder Assistant 和天工绘卷材料表不变。Android 7723 与真实多人联机待验证。[兼容性](../SCIE-Port/docs/COMPATIBILITY.md) · [测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-21 · 荒野探险家 1.25.1 · 杜阿特照明与回传

Windows Net_x25.01.17 已确认原生光照传播、触控模拟、单机与主机手动返回、普通客户端回传状态。沿用 221 号包、方块编号与原存档格式。Android 7723 和真实联机待验证。[兼容性](../SCIE-Port/docs/COMPATIBILITY.md) · [验证记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-20 · 荒野探险家 1.25.0 · 神话级阿米特

Windows Net_x25.01.17 已确认杜阿特半血进场、原生撕咬和神话双血条的隔离测试。新增实体 SCIEPortAmmit 和可选的 Duat.Meta.AmmitId。沿用原生网络同步及 221、222 号包。Android 7723、原存档和真实多人房间待验证。[兼容性](../SCIE-Port/docs/COMPATIBILITY.md) · [验证记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-20 · 荒野探险家 1.24.7 · 修复胜利提示与返回按钮

Windows Net_x25.01.17 完整构建与包校验通过。修复 1.24.6 实机看不到恭喜提示与「返回现世」按钮：胜利覆盖层改用原生 HUD 使用的 `ControlsContainerWidget` 画布，胜利保持态每帧自建并维护提示，杜阿特内首领消失一律进入手动退出态不再静默返回，并增加 `[SCIEPort:Duat]` 胜利提示日志。Android 7723 实机、真实联机与触屏按钮待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

## 2026-12-20 · 荒野探险家 1.24.6 · 阿努比斯技能特效与胜利手动退出

Windows Net_x25.01.17 完整构建与包校验通过。战胜阿努比斯后战利品直接落在杜阿特内，界面显示「恭喜战胜阿努比斯」与「返回现世」触屏按钮，玩家拾取完毕再手动退出；联机客户端经 `DuatPackage` 新 `KindExit=8` 向服务端请求退出，保持包号 221 与既有字段。同步优化蓄力、审判印、魂弹、冲击与狂暴光环特效。Android 7723 实机、真实联机、按钮触控与观感待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

## 2026-12-20 · 荒野探险家 1.24.5 · 杜阿特修复与金字塔巡守合并

Windows Net_x25.01.17 完整构建与包校验通过。合并 1.24.4 金字塔巡守/开棺（创造开棺、旧墓室木乃伊补充、火盆明灭）与杜阿特修复：关闭阿努比斯原版 AutoDespawn 防止引魂后约 3 秒被距离清除，调整杜阿特自发光与雾色为昏暗可见，为阿努比斯双眼增加红色脉动发光，补强联机准备/提交重发与重复确认。未改包号、方块号与存档键；Android 7723 实机、真实联机与新光照观感待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

## 2026-12-20 · 荒野探险家 1.24.4 · 金字塔巡守与开棺

Windows Net_x25.01.17 目标程序集已确认创造开棺、缺失墓室记录的巡守补充与火盆恢复。复用原有更新钩子、XDB、方块和网络号，新增可选存档行 PyramidWaves。Android 7723、用户原存档与真实联机待验证。[原生回归](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-20 · 荒野探险家 1.24.3 · 杜阿特引魂触发修复

Windows Net_x25.01.17 完整构建与包校验通过。阿努比斯半血检测脱离目标锁定与一次性标记，持续重试并记录失败原因；新旧锚点判定统一兼容 1.24.1 旧会话。未新增或修改方块、网络包与存档键；Android 7723 实机触发、加载与性能待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

## 2026-12-20 · 荒野探险家 1.24.2 · 杜阿特流畅度修复

Windows Net_x25.01.17 完整构建与包校验通过。杜阿特锚点移至 180,000–200,000 低浮点精度保留带（旧 1.24.1 远东会话锚点仍可读档），外围 15×15 区块全空气隔离带吸收原生流式窗口并跳过原生地形生成；未新增或修改方块、网络包与存档键。Android 7723 实测手感与真实联机待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

## 2026-12-20 · 荒野探险家 1.24.1 · 杜阿特与法老墓室

Windows Net_x25.01.17 的完整构建与包校验已确认。新增阿努比斯半血杜阿特口袋世界（827–834 场景方块、221 号包、远东保留带锚点、46 格区块租约、全屏黑幕文字、巨型审判天平与称心台、死亡沿用原生睡眠点、全员离场重置）。完整保留 1.24.0 法老墓室探针与改动；跨物种选敌与施法以同界过滤隔离杜阿特。Android 7723、旧存档区域重写耗时、触屏与真实联机待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [杜阿特](../SCIE-Port/docs/DUAT-1.24.1.md)

## 2026-12-19 · 荒野探险家 1.24.0 · 法老墓室

Windows Net_x25.01.17 的完整构建与包校验已确认。原生探针覆盖创造开棺、木乃伊与法老生成、原址石像苏醒、火盆明灭、单次神器陈列与阿努比斯跨物种战斗。Android 7723、实际触屏和真实联机待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-19 · 荒野探险家 1.23.2 · 阿努比斯战斗修复

Windows 完整构建与包校验已确认。修复阿努比斯在创造模式下不锁定玩家、受击后继承动物逃跑行为的问题。主动锁定和受击反击均使用 36 格追击范围。血条改为独立的非交互式顶部首领界面，锁定或反击后立即出现。Android 7723、实际战斗与真实联机待验证。[阿努比斯](../SCIE-Port/docs/ANUBIS.md)

## 2026-12-19 · 荒野探险家 1.23.1 · 裂界星门

Windows 完整构建与包校验已确认。Net_x25.01.17 的世界存档新增个人路线字段，星门 v1 与 250 号包布局保留。联机各端使用相同版本。Android 7723 和真实联机待验证。[星门](../SCIE-Port/docs/SHARED-VOID-PORTALS.md)

## 2026-12-19 · 荒野探险家 1.23.0 · 阿努比斯

Windows 完整构建与包校验已确认。新增心脏 861、生成器 891/DATA3 和服务器到客户端的战斗表现包 222。实战、Android 7723 与真实联机待验证。[移植工程记录](../SCIE-Port/docs/COMPATIBILITY.md) · [阿努比斯](../SCIE-Port/docs/ANUBIS.md)

## 2026-12-19 · 荒野探险家 1.22.11 · 法老石棺与守卫

Windows `Net_x25.01.17`、程序集 2.4.0.0、API 1.42、net472 的开棺、生成进度和守卫战斗离线检查已确认。沿用 886、原生实体同步和 234 号交互请求。Android 7723 与真实多人房间待验证。[专项](../SCIE-Port/docs/PYRAMID-GUARDIANS-1.5.0.md) · [测试](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-19 · 荒野探险家 1.22.10 · 自定义物品合成闪退修复

固定 `Net_x25.01.17`、程序集 2.4.0.0、API 1.42、net472。鱼竿和书架的 2×2 配方补齐为原生 3×3 九槽数组，保留材料顺序和结果身份。Windows 目标程序集编译、鱼竿/书架原生配方匹配夹具已确认。Android 7723、触屏合成和真实多人房间待验证。[修复记录](../SCIE-Port/docs/CRAFTING-CRASH-FIX-1.22.10.md) · [测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-19 · 荒野探险家 1.22.9

固定 `Net_x25.01.17`、程序集 2.4.0.0、API 1.42、net472。新增 19 种生物的独立待机动作，保留原生移动、进食、攻击、骑乘和网络状态；小动物头部轴向按目标模型校正。触屏技能布局、金字塔机关装饰、火山山脊与 PixelFX 面板优化一并整合。Windows 原生动作夹具和全量构建检查已通过。Android 7723、实际设备渲染与真实多人房间待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [动作专项](../SCIE-Port/docs/CREATURE-IDLE-MOTIONS.md)


## 2026-12-19 · 荒野探险家 1.22.8

Windows `Net_x25.01.17`、程序集 2.4.0.0、API 1.42、net472 的厨师选敌、躺卧、唤醒与复工离线检查已确认。沿用 227 号包、原存档字段及现有 Hook。Android 7723 和真实多人房间待验证。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md) · [程序集指纹](PROJECT-REPAIR-2026-12-12.md)

## 2026-12-14 · 荒野探险家 1.22.7

Windows `Net_x25.01.17`，程序集 2.4.0.0、API 1.42、net472。新增钢琴声音包 223，座位和动作仍用 238，保持方块、存档和包结构。单机、主机、普通客户端的原生离线夹具已确认。联机各端须统一更新。Android 7723 和真实多人房间待验证。[钢琴测试](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-12-14 · 荒野探险家 1.22.6

Windows `Net_x25.01.17`，程序集 2.4.0.0、API 1.42、net472。826 保留单格 DATA 0–3，新增同一 ID 的主格 4–7 与副格 8–11。原生放置、拆除、触控布局和 Windows 本地 MP3 静音播放离线检查已确认。联机各端使用同一版本。Android 7723、实际扬声器输出和真实联机待验证。[钢琴测试](../SCIE-Port/docs/TEST-RESULTS.md) · [程序集指纹](PROJECT-REPAIR-2026-12-12.md)

## 2026-12-12 · 荒野探险家 1.22.2、建筑助手 0.25.3、遗迹 1.0.3

Windows Net_x25.01.17 的三个独立构建及静态 API 检查已确认。遗迹在已核对的 `GameManager.ProjectDisposed` 事件处理退出存储，`ModDispose` 解除订阅。建筑助手与荒野探险家同装不支持，903、904 存在冲突。Android 7723 和真实联机待验证。[程序集哈希与验证步骤](PROJECT-REPAIR-2026-12-12.md)

## 荒野探险家 1.22.1 · 皇家喷泉

固定目标 Net_x25.01.17。875 的喷口与装饰水面沿用原有 DATA，未新增网络包、存档字段或流体。Windows 原生程序集的组合、拆分、渲染及 R15 至 R17 离线施工回归**已确认**。Android 7723 与真实联机**待验证**。[皇家喷泉](../SCIE-Port/docs/AZURE-PALACE-R15.md)

## 荒野探险家 1.22.0 · 雪怪

固定目标 Net_x25.01.17。新增实体 SCIEPortYeti，继承原生 LandAnimal，使用 HumanModel 和 ChaseBehavior。891/DATA2 为雪怪生成器，原 DATA0、1 的归属不变。沿用原生实体同步和攻击动作，无新增网络包。Windows 原生程序集的模型导入、数据库合并、自然选址与主动追击 **已确认**。Android 7723 和真实联机 **待验证**。[雪怪](../SCIE-Port/docs/YETI.md)

## 荒野探险家 1.21.4 · 双人驯鹿雪橇

固定目标 `Net_x25.01.17`。保留原生骑乘包 19 和驾驶员父车体包 13，既有双座包 240 分配前后座；224 号圣诞包增加活动到时降落消息。825/DATA0 和雪橇实体模板身份沿用原值。房间各端使用同一版本。Android 7723 实际触屏、乘坐姿势和真实联机 **待验证**。[圣诞老人和驯鹿雪橇](../SCIE-Port/docs/SANTA-VISIT.md)

## 荒野探险家 1.21.3 · 雪橇取礼与驾驶

固定目标 `Net_x25.01.17`。雪橇在原生触屏采样后读取操作，骑过的车体继续由原生骑手父车体同步，地面碰撞沿用原生体组件。取礼使用 224 号包。Android 7723 实际触控和真实联机 **待验证**。[圣诞老人和驯鹿雪橇](../SCIE-Port/docs/SANTA-VISIT.md)

## 荒野探险家 1.21.2 · 厨师与圣诞老人

固定目标 `Net_x25.01.17`。厨师按原生碰撞面确定工作位并重试自动找灶。825/DATA0 使用整张生成蛋图标，创造模式点取的地面由主机判定并安置雪橇。厨师与圣诞活动沿用 227 和 224 号包及现有实体模板。Android 7723 和真实联机 **待验证**。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 荒野探险家 1.21.1 · 图标与皇家守卫

固定目标 `Net_x25.01.17`。880–885 和 820–824 的图集在方块初始化时加载，图形设备重置后回填到原纹理对象。862、863 和 864 继续使用原实体及存档，弓箭手反击表现复用 228 号包。Android 7723 与真实联机 **待验证**。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 荒野探险家 1.21.0.2 · 琴凳与演奏动作本地测试

Windows `Net_x25.01.17`、程序集 2.4.0.0、API 1.42、net472 的离线验证 **已确认**。钢琴仍为 826/DATA 0–3，整套单格，无新增方块、存档字段或独立资源。复用现有 `OnModelAnimate`、家居座位包 238 的 38 字节布局，新增消息类型 6 和 7。旧版没有琴凳和动作语义，联机各端统一使用本地测试版。公开 Android 目标只做静态接口核对，7723 实机与真实联机 **待验证**。不覆盖云端 1.22.4。[钢琴与琴凳](../SCIE-Port/docs/PIANO.md)

## 荒野探险家 1.21.0.1 · 钢琴本地测试

固定 `Net_x25.01.17`、API 1.42、net472。Windows 环境检查读到原生方块常量 260 项，最高 263。原 820–825 后增加单格钢琴 826，DATA 0–3。保留既有家居行为、加载器、地形协议与书典 956。新增 `Assets/Blocks/Piano.csv`，扩展 DLL 内原有 DocumentPicker.dex 的本地音乐入口。Windows 原生键盘、声音数据和交互测试 **已确认**。Android 7723、音频设备输出及真实联机 **待验证**。其它模组需检查 826 冲突。此版本基于 1.21.0，不覆盖云端 1.22.4。[钢琴](../SCIE-Port/docs/PIANO.md)

## 荒野探险家 1.21.0 · 圣诞老人和驯鹿雪橇

固定目标 `Net_x25.01.17`。生成蛋使用 825/DATA0，圣诞老人和雪橇使用原生实体保存、车体与骑乘同步。224 号包承载取礼请求和演出同步。皇家弓箭手和巡逻禁卫军沿用 225、226 号包。联机各端使用同一版本。Android 7723 与真实联机 **待验证**。 [专项](../SCIE-Port/docs/SANTA-VISIT.md)

## 荒野探险家 1.20.0 · 皇家弓箭手

固定目标 `Net_x25.01.17`。新增生成器 862/DATA0、独立实体模板和 225 号弓箭表现包。阵营与命中由主机按原生碰撞和伤害接口处理。Android 7723 与真实联机 **待验证**。[皇家弓箭手](../SCIE-Port/docs/ROYAL-ARCHER.md)

## 荒野探险家 1.19.0 · 城堡巡逻与持续行礼

固定目标 `Net_x25.01.17`。新增生成器 863/DATA0、巡逻实体模板与 226 号巡逻保存请求。原皇家禁卫军继续使用 864/DATA0，229 号包增加持续行礼状态，同一房间各端使用本版。Android 7723 与真实联机 **待验证**。[巡逻与设防](../SCIE-Port/docs/ROYAL-GUARD.md)

## 荒野探险家 1.18.2 · 皇家禁卫军世界模型

固定目标 `Net_x25.01.17`。在加载器注册原生 `GetMaxInstancesCount`，世界模型容量为 14 根骨骼。沿用 864/DATA0、原实体模板和包 228/229。Android 7723 与真实联机 **待验证**。[皇家禁卫军](../SCIE-Port/docs/ROYAL-GUARD.md)

## 荒野探险家 1.18.1 · 主线合并

固定目标 `Net_x25.01.17`。厨师使用方块 820–824 和包 227，皇家禁卫军使用 864 和包 228/229。联机各端使用同一版本。Android 7723 和真实联机 **待验证**。[构建记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 荒野探险家 1.18.0 · 奇迹方块

固定目标 Net_x25.01.17，奇迹方块沿用 821/DATA0。新奇景的采集点由本地或主机在原生生成流程中写入。地标跨区块预约和神殿点位使用世界存档，联机沿用原生区块与采掘同步。Android 7723 和真实联机 **待验证**。 [奇迹方块](../SCIE-Port/docs/MIRACLE-BLOCK.md)

## 荒野探险家 1.17.0 · 厨师

目标为 Net_x25.01.17。方块 820–824、厨师实体模板和 227 号共享操作包使用固定版原生加载、配方、实体和地形接口。Android 7723、触屏与真实联机 **待验证**。 [厨师](../SCIE-Port/docs/CHEF.md)

## 荒野探险家 1.16.5 · 蓝色双人越野车

目标为 Net_x25.01.17，方块 925 使用蓝色越野车实体模型。游戏内画面、骑乘和真实联机 **待验证**。[构建记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 荒野探险家 1.16.4 · 双人越野车装甲外观

目标仍为 Net_x25.01.17。方块 925 的物品与世界实体共用新模型和贴图，继续读取原实体模板及双座挂点。目标 Engine 单骨骼、单网格导入与碰撞边界 **已确认**。Android 7723 和真实联机 **待验证**。[验收记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 荒野探险家 1.16.3 · 皇家禁卫军迎敌归岗

固定目标 `Net_x25.01.17`。原生 Pilot 和 Pathfinding 负责行进，随既有实体保存岗位。包 228 新增两字节近战表现，房间使用同一模组版本。Android 7723 和真实联机 **待验证**。[迎敌归岗](../SCIE-Port/docs/ROYAL-GUARD.md)

## 荒野探险家 1.16.2 · 皇家禁卫军守岗

固定目标 `Net_x25.01.17`。禁卫军采用独立分类位 32，原有生成器 864/DATA0、实体模板和包 229 继续使用。防卫表现与推退复用原生伤害和冲量同步。Android 7723 与真实联机 **待验证**。[守岗防卫](../SCIE-Port/docs/ROYAL-GUARD.md)

## 荒野探险家 1.16.1 · 皇家禁卫军

固定目标 `Net_x25.01.17`。新增生成器 864/DATA0 和原生保存实体 `SCIEPortRoyalGuard`。包 229 由主机发送两字节实体编号，各端以同版本演绎鞠躬。保留线上 1.16.0 的 875 喷泉样式与云端大蓝图目录。Android 7723 与真实联机 **待验证**。[角色与验证](../SCIE-Port/docs/ROYAL-GUARD.md)

## 荒野探险家 1.16.0 · 皇家喷泉与大蓝图云端

固定目标 Net_x25.01.17。875 新增 DATA 64–79 喷口与装饰水面；粒子仅表现，不生成真实流体。云端列表按容量筛选以保留旧版客户端可用性。Windows Release、蓝图导入和离线施工 **已确认**；Android 7723 粒子、持久化及真实联机 **待验证**。[喷泉](../SCIE-Port/docs/AZURE-PALACE-R15.md)

## 荒野探险家 1.15.9 · 蔚蓝城堡灯具

固定目标 `Net_x25.01.17`。865 床头柜灯和 876 皇家灯具沿用原方块编号、开关 DATA 及原生地形同步。Windows 的原生火把对照、区块光照传播及旧状态重算 **已确认**。Android 7723 夜景与真实联机 **待验证**。[宫殿灯具](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 荒野探险家 1.15.8 · 暖房花艺

固定目标 `Net_x25.01.17`。875 的 0、1、2、4、6 款更换几何，继续使用现有编号、DATA 和存档方式。目标 Windows 网格、碰撞、旋转镜像与 R12 分批施工夹具 **已确认**。Android 7723 和真实联机 **待验证**。[暖房 R12](../SCIE-Port/docs/AZURE-PALACE-R12.md)

## 荒野探险家 1.15.7 · 蔚蓝宫殿窗帘开合

固定目标 `Net_x25.01.17`。878 窗帘沿用原方块身份，DATA bit 7 保存闭合状态。通过现有 239 号家具交互请求，由房主走原生地形同步。本地材质、几何、DATA 往返和 R10 施工夹具 **已确认**。Android 7723 触控及真实房间同步 **待验证**。[R10](../SCIE-Port/docs/AZURE-PALACE-R10.md)

## 荒野探险家 1.15.6 · T-34 坦克开火与炮塔稳定性

固定目标 `Net_x25.01.17`。Windows Release、原生触控输入与炮弹夹具 **已确认**。Android 7723 的开火、炮塔表现和真实联机 **待验证**。[坦克记录](../SCIE-Port/docs/TANK-V0.2-AUDIT.md)

## 荒野探险家 1.15.5 · 云天幻境更新源

固定目标 Net_x25.01.17。安装包检查、同域版本筛选、SHA-256 与备份的 Windows 验证 **已确认**。Android 7723 游戏内下载和重启 **待验证**。[更新中心](../SCIE-Port/docs/UPDATE-CENTER.md)

## 荒野探险家 1.15.4 · 天工绘卷施工提速

固定目标 Net_x25.01.17。Windows Release、原生重算状态下的施工与撤销、包 7 联机同步夹具 **已确认**。Android 7723 和真实联机 **待验证**。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 荒野探险家 1.15.3 · 游戏内更新

固定目标为 Net_x25.01.17。用原生 OnLoadingFinished 将「更新」加入主菜单，复用 NetMods 扫描及 GameRestarter。Windows 环境、Release 和模组替换离线验证 **已确认**。Android 7723 触屏、下载、重启及系统 APK 覆盖安装 **待验证**。[更新中心](../SCIE-Port/docs/UPDATE-CENTER.md)

## 荒野探险家 1.15.2 · T-34 坦克

固定目标为 `Net_x25.01.17`。驾驶沿用原生骑手车体同步，主炮通过坦克控制包 241 请求，并由房主通过原生投射物包 28 发送炮口和驾驶员。7723 触控、游戏内画面及真实联机待验证。[坦克记录](../SCIE-Port/docs/TANK-V0.2-AUDIT.md)

## 荒野探险家 1.15.1 · 宫殿皇家陈设

固定目标 `Net_x25.01.17`。Windows Release 编译及最终包内 DLL 的蓝图导入 **已确认**。874/877/878 增加款式，沿用原 ID、存档、加载器、包布局和网络同步；无新增逐帧行为。R9 为 9,953 格，R8 精装增量 375 格。用户负责实测，Android 7723 的画面、碰撞、帧率和真实联机 **待验证**。[陈设与更新](../SCIE-Port/docs/AZURE-PALACE-ROYAL-INTERIORS-1.15.1.md)

## 荒野探险家 1.15.0 · 宫殿室内构件

固定目标 `Net_x25.01.17`。865–868 的原生 ID 检查和 Release 编译 **已确认**。865/867 复用原生库存及界面，866 为衣柜上部，868 为大厅灯控。新增一个 `SCIEPortAzureStove` 实体模板及宫殿方块 CSV 行，加载器和包布局沿用原有入口。Android 7723 的交互、存档和真实联机 **待验证**。[宫殿室内构件](../SCIE-Port/docs/AZURE-PALACE-INTERIOR-PHASE3.md)

## 荒野探险家 1.14.9 · 宫殿灯光开关

固定目标 `Net_x25.01.17`。876 使用 DATA bit 6 保存关闭状态，沿用家具请求与原生地形同步。Android 7723 与真实联机 **待验证**。[宫殿说明](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 荒野探险家 1.14.7 · 蔚蓝童话宫殿 R7

固定目标 `Net_x25.01.17`。873 新增三格尖拱款式 8–10，玻璃两面沿用原外侧透明纹理。R7 使用原有蓝图格式及原生地形同步。Android 7723 与真实联机 **待验证**。[宫殿说明](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 荒野探险家 1.14.6 · 蔚蓝窗玻璃透光修复

固定目标 `Net_x25.01.17`。873 使用原生透明批次的纹理 alpha 提供内清外蓝的透射效果。沿用原 ID、DATA、蓝图格式和存档。Android 7723 与真实联机 **待验证**。[宫殿说明](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 荒野探险家 1.14.5 · 蔚蓝童话宫殿 R6

固定目标 `Net_x25.01.17`。869–879 的 ID、DATA 和蓝图格式照旧。原生地形提交阶段恢复玻璃两面的预乘透明度。Android 7723 与真实联机 **待验证**。[宫殿修订](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 荒野探险家 1.14.4 · 宫殿阳台与围护

固定目标 `Net_x25.01.17`。869–879 的原有 ID、DATA 与蓝图格式照旧。核对原生地形透明批次的面剔除，玻璃内外分别着色。Android 7723 与真实联机 **待验证**。[宫殿修订](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 荒野探险家 1.14.3 · 蔚蓝童话宫殿实测修订

固定目标 `Net_x25.01.17`。原 869–879 编号保持，`detail` 族开放 bit 6 供新增款式使用，各材料继续按自身范围校验。Android 7723 与真实联机 **待验证**。[宫殿修订](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 荒野探险家 1.14.2 · 天工绘卷木门支撑

固定目标 `Net_x25.01.17`。门底支撑提前至预览判断，宫殿正门换成原版大理石门槛。固定版材质和原生门行为 **已确认**。Android 7723 和真实联机 **待验证**。[宫殿蓝图](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 2026-11-28 · 荒野探险家 1.14.1 日阶金字塔石构

固定目标 `Net_x25.01.17`。886 更新单格装饰网格与光照参数，新金字塔增加保存布局字段。Windows Release 编译、模型导入及生成检查 **已确认**。Android 7723 与真实联机 **待验证**。[墓室专项](../SCIE-Port/docs/PYRAMID-DECOR-PLAN.md)

## 2026-11-26 · 荒野探险家 1.14.0 蔚蓝童话宫殿

面向固定 `Net_x25.01.17`。新增建造和家居方块 869–879、天工绘卷 schema 3 可选共用落点以及水槽材质。Windows 固定程序集与施工夹具 **已确认**。Android 7723 与真实联机 **待验证**。[构件、蓝图与安装](../SCIE-Port/docs/AZURE-FAIRY-PALACE.md)

## 2026-11-26 荒野探险家 1.13.1 · 手电筒与双人庇护帐

固定目标 `Net_x25.01.17`。手电筒扣电直接刷新手持状态，庇护帐可沿露出的顶面搭建。Windows Release 与目标版离线输入、库存及地形回归 **已确认**。Android 7723 与真实联机 **待验证**。[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)

## 2026-11-26 荒野探险家 1.13.0 · 苔背巨龟和云翼巨鳐

固定目标 Net_x25.01.17。两种生物复用原生野外刷新、实体保存与同步。891/DATA0–1 为两种生成器，230 为巨龟表现。Windows 固定目标构建和离线验证 **已确认**。Android 7723 与真实联机 **待验证**。[体型与行为](../SCIE-Port/docs/LARGE-WILDLIFE.md)

## 2026-11-26 荒野探险家 1.12.0 · 野外沙蝎和招潮蟹

固定目标 Net_x25.01.17。887–889 为不可放置的物品，232 为沙蝎出招表现。Windows 目标 ABI、原生实体模板、模型导入和离线规则 **已确认**。Android 7723 与真实联机 **待验证**。[自然刷新和体型](../SCIE-Port/docs/WILD-ARTHROPODS.md)

## 2026-11-26 荒野探险家 1.11.0 · 手电筒

固定目标 `Net_x25.01.17`。手电筒使用物品 890 和主机开关请求 231，随原生库存存档与同步。Windows 目标编译、离线库存和独立 GPU 场景 **已确认**。Android 7723 和真实联机 **待验证**。[手电筒](../SCIE-Port/docs/FLASHLIGHT.md)

## 2026-11-23 荒野探险家 1.10.3 · 日阶金字塔

固定目标 `Net_x25.01.17`。新区块的金字塔从矩形底层四面逐级收至单格尖顶，北门贴地进入。墓室装饰使用 886，山地庇护帐使用 947。固定目标 Release 编译和原生新区块生成 **已确认**。Android 7723 和真实联机 **待验证**。[日阶金字塔](../SCIE-Port/docs/PYRAMID-1.10.3.md)

## 2026-11-22 荒野探险家 · 火山山脊闭合

固定目标 `Net_x25.01.17`。三种火山在未保存的区块生成闭合山脊，熔岩洞沿用山体内的洞道。方块编号和地形生成入口沿用现有实现。固定目标回归、Android 7723 和真实联机 **待验证**。[生成规则](../SCIE-Port/docs/GEOLOGY-VOLCANOES-1.1.1.md)

## 2026-11-22 荒野探险家 · 山地庇护帐观景窗

固定目标 `Net_x25.01.17`。947 新增窗帘和天窗地形状态，旧帐篷默认遮光。联机各端使用同一构建。Android 7723 和真实联机 **待验证**。[帐篷专项](../SCIE-Port/docs/MOUNTAIN-SHELTER-1.7.0.md)

## 2026-11-21 荒野探险家 1.7.0 · 双人折叠山地庇护帐

固定目标 `Net_x25.01.17`，新增 947 和主机请求包 233。两张铺位、独立帐门、内置照明及动物防护随通用地形和睡眠机制运行。Android 7723 和真实联机 **待验证**。[帐篷专项](../SCIE-Port/docs/MOUNTAIN-SHELTER-1.7.0.md)

## 2026-11-21 荒野探险家 1.6.0 · 海岸与高地奇景

固定目标 `Net_x25.01.17`。四种跨区块奇景和四种小型地标使用原有方块和新生成区块写入入口。Android 7723 和真实联机 **待验证**。[选址与形态](../SCIE-Port/docs/COAST-HIGHLAND-1.6.0.md)

## 2026-11-21 荒野探险家 1.5.0 · 奇景候选

固定目标 `Net_x25.01.17`。四种新奇景及按选址抽签的生成规则沿用已有方块、区块协议和新生成区块的写入入口。Android 7723 和真实联机 **待验证**。[新奇景与选址](../SCIE-Port/docs/WONDER-CHOICES-1.5.0.md)

## 2026-11-20 荒野探险家 1.4.0 · 地表与奇景

固定目标 `Net_x25.01.17`。三种小型地标和三种跨区块奇景复用原生地形生成入口和现有方块。Android 7723 与真实联机 **待验证**。[地形与生成条件](../SCIE-Port/docs/SURFACE-WONDERS-1.4.0.md)

## 2026-11-23 荒野探险家 1.7.0 · 石灰岩金字塔与环壁火山

固定目标 `Net_x25.01.17`。新区块使用新版金字塔预检、墓室守卫触发与火山环壁。Windows 原生地形和实体离线验证 **已确认**。Android 7723 和真实联机 **待验证**。[修复和复测点](../SCIE-Port/docs/TOMB-VOLCANO-1.7.0.md)

## 2026-11-23 荒野探险家 1.6.0 · 日阶迷宫

固定目标 `Net_x25.01.17`。新区块生成单入口三层迷宫，沿用日阶机关 1023、守卫模板及原生地形和实体同步。目标 Windows 的地形和实体离线检查 **已确认**。Android 7723 和真实联机 **待验证**。[日阶迷宫](../SCIE-Port/docs/PYRAMID-MAZE-1.6.0.md)

## 2026-11-20 荒野探险家 1.3.0 · 特殊地形

固定目标 `Net_x25.01.17`。八种新地貌在新区块使用原有地形生成入口和地质方块。固定目标原生测试通过，Android 7723 和真实联机 **待验证**。[特殊地形](../SCIE-Port/docs/SPECIAL-TERRAIN-1.3.0.md)

## 2026-11-20 荒野探险家 1.2.0 · 日阶神殿

固定目标 `Net_x25.01.17`。新增金字塔机关 1023 和机关请求包 234。主机在未保存的区块生成金字塔，复用原生地形、悬浮陈列实体和单槽库存。Android 7723 和真实联机 **待验证**。[日阶神殿](../SCIE-Port/docs/PYRAMID-1.2.0.md)

## 2026-11-20 荒野探险家 1.1.1 · 高地火山口

固定目标 `Net_x25.01.17`。火山在新区块选择高地和山脊出口，余火型用原生岩浆填充封闭盆地。沿用现有方块、存档身份及生成入口。Android 7723 和真实联机 **待验证**。[生成与验证](../SCIE-Port/docs/GEOLOGY-VOLCANOES-1.1.1.md)

## 2026-11-20 荒野探险家 1.1.0 · 水幕沉殿

固定目标 `Net_x25.01.17`。新增沉殿机关 1022 和机关请求包 235，遗迹仅由本地或主机在新区块生成。藏器室使用现有悬浮陈列器 954 和三叉戟 951。各端统一 1.1.0，Android 7723 和真实联机 **待验证**。[生成与验证](../SCIE-Port/docs/TIDE-PALACE-1.1.0.md)

## 2026-11-19 荒野探险家 0.96.0 · 竹林与竹笋

新增原生地形竹林和竹笋 1001，沿用竹子 932/竹材 933 与旧竹根数据。原生配方支持四段竹竿合成一块竹材。Android 7723 与真实联机 **待验证**。[兼容性与竹林](../SCIE-Port/docs/BAMBOO-GROVES-0.96.0.md)

## 2026-11-19 荒野探险家 0.95.0 · 四种特色树木

四种树木及其果实使用 ID 981–994，复用固定 SCNET 原版木材、地形生成与拾取物同步。旧世界的新区块可生成这些树，玩家也可以在旧区块里种植。Android 7723 与真实联机 **待验证**。[树种和兼容性](../SCIE-Port/docs/SPECIAL-TREES-0.95.0.md)

## 2026-11-19 荒野探险家 0.94.0 · 苹果木与树叶

苹果木 978、苹果树叶 979、结果的苹果树叶 980 使用原生木材与树叶类型。树苗 939 和苹果 940 保留，旧 939 树体由主机加载后逐格转换。Android 7723 实机、实际旧存档和真实联机 **待验证**。[兼容性与方块状态](../SCIE-Port/docs/APPLE-TREE-0.94.0.md)

## 2026-11-18 / 0.94.0：完整主线合并

本地动物/古建home蓝图与GitHub main植物0.93/蓄力钓鱼/书典最新修复/家居恒温合并，书柜、五分类与云天书典完整保留。移除废弃OnTerrainContentsGenerated Hook，植物用已验证的第四阶段生成器包装，动物继续原生更新线程注册；无新ID/包号/GUID/存档身份，net472/API1.42/SC2.4.10.6/单SCIEPort.dll保持。包236仍20字节但沿用最新蓄力语义，各端统一0.94.0，旧版混用不支持。

固定Windows目标哈希/ABI、完整Release（0警告/0错误）、全回归及218条目统一包**已确认**；三份留存Android BCL中绘卷496/钓鱼87成员解析通过，仅元数据证据。Android7723、触屏/分辨率、旧世界、真实Local/Server/Client及新书典完整Android审计**待验证**。完整命令、包SHA与限制见[整合记录](../SCIE-Port/docs/MERGE-0.94.0.md)及[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-18 荒野探险家 0.93.0 · 物品尺寸与植物生态

对农业产物统一手持与掉落比例，并复用固定目标的原生地形生成、方块轮询和采收。沿用既有方块编号，旧世界的新区块可生成新增植物。各联机端使用同一版本。Android 7723 与真实联机 **待验证**。[植物规则](../SCIE-Port/docs/PLANTS-0.93.0.md)

## 2026-11-18 荒野探险家 0.92.2 · 云天书典段落间距

阅读页收起重复空行。使用原书源与章节数据，Android 7723 实机与真实联机 **待验证**。[固定目标测试](../SCIE-Port/docs/TEST-RESULTS.md#2026-11-18--0922-云天书典段落间距)

## 2026-11-18 荒野探险家 0.92.1 · 云天书典返回书库

修复返回书库首帧的长书名排版卡死。使用原统一包和阅读数据，Android 7723 实机与真实联机 **待验证**。[固定目标测试](../SCIE-Port/docs/TEST-RESULTS.md#2026-11-18--0921-云天书典返回书库)

## 2026-11-18 荒野探险家 0.92.0 · 蓄力抛竿

鱼竿 972/DATA0 支持原版投矛式的蓄力、转向瞄准和松手抛投。主机用真实轨迹和地形碰撞求取浮漂落点。房主和普通玩家使用同一版本。兼容性与实测范围见 [钓鱼专项](../SCIE-Port/docs/FISHING.md)。

## 2026-11-18 荒野探险家 0.91.0：钓鱼流程与联机鱼获

鱼竿 972/DATA0 沿用。新增浮漂与鱼线、等候与提竿、按住收线、选用种子鱼饵及大鱼挣扎。主机独立判定并同步原版生鱼，装不下的部分落地。包 236 保持布局，主机和客户端需统一为 0.91.0。[钓鱼专项与验证](../SCIE-Port/docs/FISHING.md)。

## 2026-11-17 荒野探险家0.90.0：云天书典 UI

原生手绘纸页/按钮/自然角花与显示层排版统一五类界面；新增两张256px轻量PNG，不改读取/缓存/存档/网络/身份/Hook，书典相关23文件与最新main逐项保持。固定目标环境/Release/回归、原生横竖屏/五字号测量与36张GPU示例、Android快照成员检查 **已确认**；7723实体手机触屏/系统缩放/性能与真实联机 **待验证**。无蓝图能力或其它模块变化。[说明与证据](../SCIE-Port/docs/CODEX-PAPER-UI-0.90.0.md)。

## 2026-11-17 荒野探险家0.89.3：EPUB打开

移除目标Android缺失的System.IO.Compression依赖，替换被裁剪XPath接口；新增有界EPUB ZIP读取并保留原目录/章节/正文及Imports/缓存/续读。系统选书JNI修复、植物/苹果及家居保持，无Hook/包布局/身份/蓝图能力变更。环境、Windows Release/回归、Android依赖解析及旧DLL负对照 **已确认**；用户已反馈选书导入可用，原EPUB/7723手机阅读与真实联机 **待验证**。[修复证据与验收](../SCIE-Port/docs/CODEX-EPUB-READ-0.89.3.md)。

## 2026-11-17 荒野探险家0.89.2：本地导入闪退

修正系统选书桥接将目标Xamarin FindClass全局引用错误按局部引用释放的问题，补齐失败清理与空句柄拦截，并保存原生调用最后阶段。沿用已有系统选择、Imports/缓存/续读、苹果食物及植物生长，不新增Hook/包布局/方块/蓝图能力。固定目标环境、Windows Release/回归及Android引用契约取证 **已确认**；7723原闪退设备、系统窗口/生命周期/触屏及真实联机 **待验证**。[根因证据、命令与限制](../SCIE-Port/docs/CODEX-PICKER-CRASH-0.89.2.md)。

## 2026-11-17 荒野探险家0.89.1：系统选书与苹果

书典新增单SCIEPort.dll内嵌原创Android文档选择桥接，选择TXT/EPUB流复制入本地书库，保留956/GUID/缓存与续读。苹果940改为不可放置食物、旧地形邻面透明并可回收；树939与其它模块保持。Windows环境/Release/回归、官方x25 Android APK的JNI及BCL元数据 **已确认**；7723系统选择UI、授权/供应方、后台返回/进程恢复、旧世界与真实联机 **待验证**。[实现、指纹和验收](../SCIE-Port/docs/CODEX-PICKER-APPLE-0.89.1.md)。

## 2026-11-16 荒野探险家0.89.0：植物与果树

植物改为原创立体网格；苹果树939保留旧0–15树苗数据，新增树体角色/相对根坐标/采后标记，主机驱动有界多格成长及春花、夏果、秋熟、次年再生；野莓/云莓加入再生。沿用既有XDB/Hook、原生采收与ChangeCell同步，ID/GUID/旧书典与家居保持，Apple CSV启用碰撞。Windows环境、Release、725规则/999952目标隔离及六组GPU预览与旧回归 **已确认**；Android7723、触屏、性能、真实Local/Server/Client及旧世界 **待验证**。各端统一0.89.0，旧版混用 **不支持**。[精确规则与证据](../SCIE-Port/docs/PLANTS-0.89.0.md)。

## 2026-11-16 荒野探险家0.88.1：主线合并

整合远端钓鱼修复、五类创造栏、书架973–977与本地睡眠/恒温床/壁炉修复。普通家居模型导入与书架程序化模型各保留扩展点，身份、协议及存档保持；版本统一0.88.1。合并后环境/Release/包验证见[记录](../SCIE-Port/docs/MERGE-0.88.1.md)，Android7723/真实联机 **待验证**。

## 2026-11-16 荒野探险家0.86.1：睡眠射线与壁炉

修复模组窗帘/陈列器等空碰撞数组触发固定目标原生睡眠射线越界；非实心行为保持。壁炉火焰改为红橙自发光，原生热源点燃1/熄灭0；用户追加恒温床，床内睡眠维持体温12，拦截原生低温/过热伤害，醒来/拆床即停止。复用旧Hook/原生同步，新增世界内提前更新器；旧身份/协议/存档保持。Windows环境、Release编译与911项原生隔离检查 **已确认**；完整包结果见SCIE-Port测试记录，Android7723、用户原闪退、真实Local/Server/Client **待验证**。原版/其它设备书架按用户后续要求不处理。[证据与限制](../SCIE-Port/docs/HOME-SLEEP-FIREPLACE-0.86.1.md)。

## 2026-11-15 / 0.91.0：四种动物与原生生态

新增猫生成器985/DATA0、原生蛋118类型50（原生0–49后首个空闲）、共享WildlifePalette；狐狸/兔子原六骨保持，鸡用七骨ComponentBirdModel，原实体GUID保持。自然生成由原生更新线程完成，移除旧区块队列/禁用开关。无新Hook/网络包/依赖，net472/API1.42/单SCIEPort.dll保持。固定Windows目标原生模型导入、有效数据库/蛋/食品与客户端拒绝检查已确认；Android7723和真实Local/Server/Client、旧鸡实体存读档待验证。各端统一0.91.0。[专项](../SCIE-Port/docs/WILDLIFE-0.91.0.md)。

## 2026-11-15：观景阁楼版蓝图V4（0.90.0能力不变）

20×16×15、1249根格，右侧2×2细木框玻璃窗/原平台门/书架、薄檐半砖及阁楼转身区优化，全部复用0.90.0原生/detail/home能力。未改变key、DATA范围、ABI、运行时或Mod版本。固定Windows环境、实际导入/材料检查、V2/V3/V4各24组内存地形施工/撤销和原生观察左右已确认；Android7723及真实房间碰撞、通行和透明排序待验证。继续使用现有0.90.0包。[设计及发布记录](../SCIE-Port/docs/YUNYA-VIEW-LOFT-V4.md)。

## 2026-11-15：阁楼版蓝图V3（0.90.0能力不变）

20×16×15、1248根格，右侧实墙/木门/书架与内部阁楼/楼梯，均复用0.90.0现有native/detail/home能力。无运行时、ID、族、DATA、ABI或版本变化。Windows真实导入、V2/V3各24组内存地形施工/撤销/边界/预算、原生相机左右及生产公开字节回读已确认；Android7723和真实房间的新几何、门/楼梯碰撞与通行待验证。继续使用已验证0.90.0安装包，不生成新netmod。[设计与指纹](../SCIE-Port/docs/YUNYA-LOFT-V3.md)。

## 2026-11-15 / 0.90.0：紧凑书屋与家具蓝图

新增home族，仅960/961/973/976精确类型与允许DATA，均为单格非储物；不新增ID、Hook、XDB或协议。978新增variant5封边坡面/DATA40–47，979斜撑接缝调整，古建29外观/232状态。net472/API1.42/单SCIEPort.dll保持。固定Windows环境、完整Release/214条目统一包、实际导入/施工/撤销、原生ID7与相机左右、Android BCL快照检查已确认；Android7723与真实Local/Server/Client待验证。Builder Assistant不支持home/detail。完整指纹及命令见[紧凑版记录](../SCIE-Port/docs/YUNYA-COMPACT-V2.md)。

## 2026-11-15：云崖书屋整屋蓝图V1（运行时仍0.89.0）

5372格/38×34×36的原生+detail平铺蓝图，未改运行时代码、方块、ABI、Hook、包布局或版本。固定Windows哈希/环境、实际0.89.0 DLL导入/逐格能力校验、24组朝向/三角色内存地形施工/撤销、每帧32写入及取消/异常回滚/非空气保护/高度边界、生产公开JSON字节回读**已确认**。Android7723画面、碰撞/通行、游戏内云端下载及真实Local/Server/Client**待验证**。预览为实际古建网格与原生方块近似材质的Blender评审图，不能代替游戏证据。无新netmod/Release，既有0.89.0包结论保持，Builder Assistant不支持本蓝图detail材料。见[设计和精确指纹](../SCIE-Port/docs/YUNYA-REFINED-V1.md)。

## 2026-11-15 / 0.89.0：古建细节套件与绘卷detail族

新增古建978–984：屋面、木构、窗、灯笼、茶廊、园景、望远镜，28外观/224状态，均为单格原创BlockMesh、Structures分类。绘卷新增detail族（低2位朝向、bit2镜像、bits3–5款式），精确类型/程序集/ID白名单、复制、旋转、镜像及事务撤销；新增月窗/茶席/观景台模板，保留原81原版材料/10模板。原973–977及963 bit7仍不开放蓝图cells。无新Hook/XDB/协议/私有存档，net472/API1.42/SC2.4.10.6/单SCIEPort.dll保持。

固定Windows环境/ABI、Release和完整旧回归、28外观/224状态（最多480三角形）、346710项绘卷/几何/方向/原生ID7/取消/回滚/撤销检查、486项Android BCL快照成员及214条目统一包**已确认**。书柜40网格/5方块/4配方、五分类807规则、钓鱼、家居和统一书典保留。Android7723触屏、内外透明排序、照明、性能及真实Local/Server/Client**待验证**；同房统一0.89.0，不用隔离检查冒充实机。详见[古建专项](../SCIE-Port/docs/ANCIENT-ARCHITECTURE.md)和[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。


## 2026-11-15 / 0.88.1：补齐 main 书柜、五分类与钓鱼优化

纠正0.86.2整合时只取87e36fa、遗漏同仓库main后续功能的错误：完整合并6ba0cc7（含20c9879五分类和0.88.0书柜），保留cb88081的钓鱼优化、本地骨龙模型与统一云天书典。书架973、高书架974、2×2大书柜975、书堆976、隐藏占位977及963 bit7保持原实现；五分类、原ID/DATA/配方/存档与主机权限保留。沿用钓鱼包236的0.86.2轮次语义和20字节布局，同房统一0.88.1；0.88.0及更早钓鱼版本混用不支持。未新增加载器Hook/依赖/运行资源布局，仍net472/API1.42/SC2.4.10.6/单SCIEPort.dll。

固定Windows环境/ABI、完整Release、书柜40网格/5方块/碰撞/4配方、家居496928规则/325原生隔离检查、五分类807规则/221目标检查/31个CSV及80行、钓鱼3554检查和Android BCL快照72成员解析、213条目统一包内容已确认。Android7723触屏、多分辨率、实际放置/拆除及真实Local/Server/Client待验证，不以元数据或隔离测试代替实机。多agent成果保留要求已写入根与SCIE-Port的AGENTS.md。

精确命令与产物指纹见[移植工程测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-14 荒野探险家0.86.2：钓鱼水面与主机会话优化

保留0.86.1水位/鱼竿方向修复及本地main骨龙优化；水面交点逐格追踪、有限向下辅助、浅水允许、持续几何浮标/鱼线和1.35秒收竿窗口。包236仍20字节，新增Start/Started/Cancel语义，主机记录并一次消费轮次、复验遮挡/水面、限流与有界迟到；原生连接身份复用ServerConnection，全部世界/背包操作入更新线程。新增IDrawable DrawOrders106，未新增加载器Hook、ID、资源、配方、XDB/GUID或存档键，统一net472/API1.42/SC2.4.10.6/SCIEPort.dll保持。

旧0.86.0/0.86.1钓鱼协议混版不支持，同房统一0.86.2。Windows环境/ABI、完整Release、3554项钓鱼检查、原生64组水格/五类包/队列检查、212条目统一包及Android BCL快照72成员解析已确认；Android7723、触屏/分辨率与真实Local/Server/Client待验证。本条不自动继承旧功能实机结论，详见钓鱼专项及测试记录。


## 2026-11-12 荒野探险家0.84.0 / Blender骨龙

模型更新保持Net_x25.01.17、net472/API1.42、统一SCIEPort.dll和包布局。目标Windows环境与Engine导入7骨/7网格/5862三角形 **已确认**；Android7723实际显示/骑乘及真实联机 **待验证**。只替换原创模型，原动画轴心、鞍座、碰撞、XDB、ID/GUID/协议保持；不以Blender渲染作为游戏证据。详见[制作及验证](../SCIE-Port/design/bone-dragon/BUILD_NOTES.md)。

## 2026-11-12 荒野探险家0.83.0：取消绘卷主机等待、全线合并

用户要求绘卷直接使用，取消237自定义协议/注册、主机票据和真名门槛；各端直接分批施工，客户端用实际目标原生ID7/RequestChangeCell同步，原生保护和事务预算/撤销保持。家居957–970、座位/壁炉/既有多人与PixelFX优化保留，合入书典新界面/导入和工业家具回收，仍单工程/单SCIEPort.dll/net472/API1.42/SC2.4.10.6。绘卷971、书典956、原GUID/缓存保持。

完整Release/旧回归、842绘卷/原生同步、461书典离线/21315目标、Android快照474+319成员及210条目包 **已确认**；手机7723/真实联机及拒绝请求后预测纠正 **待验证**。各端统一0.83.0，旧237绘卷混版 **不支持**。[精确证据/命令/包与同步范围](../SCIE-Port/docs/TIANGONG-DIRECT-0.83.0.md)。

## 2026-11-12 荒野探险家0.82.0：天工绘卷自动建筑BCL修复

绘卷原TCP路径缺失TcpClient.Close，负对照另检出TLS/取消成员缺失；改为建筑助手0.25.2成功方案的独立HTTP与文件/缓存适配，单SCIEPort.dll保留书典/家居。新增原绘卷GuiDraw Hook、子系统与三资源；占号冲突解决为绘卷971/施工237，原冰箱957/家居239/座位238及其它原协议保持。旧绘卷957需移除后重新领取；各端统一0.82.0，旧绘卷协议混用 **不支持**。

固定Windows环境/Release/完整旧回归、770绘卷检查、508Android快照成员和210条目包 **已确认**；最终DLL生产目录3项、下载154162字节并校验/保存/离线重读 **已确认**。手机7723、触屏、旧世界与真实Local/Server/Client **待验证**。精确指纹、命令和安装/发布边界见[移植专项](../SCIE-Port/docs/TIANGONG-BCL-0.82.0.md)。

## 2026-11-09 Builder Assistant 0.25.2：Android HTTP与云端保存接口

用户明确日志来自建筑助手蓝图云端刷新，`AllowAutoRedirect` setter缺失。新增本工程独立HTTP策略适配，移除三个setter及MediaType getter直接调用；扩大留存Android BCL审计另修复七个文件/格式成员。保留net472/API1.42/SC2.4.10.6、加载器/Hook、ID/GUID、资源、蓝图能力与施工/撤销/权限；缓存改为可恢复两次重命名，不改世界存档。SCIE-Port保持本地0.81.0。

固定Windows环境/Release、3443离线回归、2023最终DLL目标检查/负对照、286 Android快照成员解析及9条目包内容 **已确认**；最终net472 DLL生产目录total=0/非缓存 **已确认**。旧0.25.1源码重建DLL精确检出11缺失成员。Android7723刷新/下载/触屏/重启离线及真实Local/Server/Client **待验证**，不以元数据或Windows请求代替手机。包与精确指纹、命令、安装及待发布边界见[0.25.2专项](BUILDER-CLOUD-HTTP-0.25.2.md)。

## 2026-11-09 Builder Assistant 0.25.1 / 云端刷新修复

移除请求路径与共用 JSON 字符串解码中的三处 `Int32.TryParse`，补充有界异常日志和 BCL/TLS/TIME/NET/DATA 错误短码；请求白名单、证书校验、响应上限、缓存、导入与施工权限入口保持。无 Hook、身份、资源布局或世界存档变更。用户原始错误尚无手机堆栈，不能断言唯一根因。见 [专项记录](BUILDER-ASSISTANT-CLOUD-V1.md)。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| Windows x25.01.17 环境、net472 编译与开发回归 | 已确认 | 三个登记 Windows 哈希匹配；Release 0 警告/0 错误；3292 项离线及 2024 项目标检查通过；实际新 DLL 的 47 个相关类型没有已知缺失接口，旧 DLL 负对照检出三处 TryParse。 |
| 实际 Mod DLL 在 Windows 读取生产 HTTPS 目录 | 已确认 | List(1) 成功，apiVersion=1、total=0、非缓存；无游戏进程、无世界。公开下载本轮没有已发布样本。 |
| Android/7723 点击刷新、下载、重启离线与桌面实际游戏 | 待验证 | 已移除已知风险调用；没有手机堆栈或设备复测，不以 Windows 成功代替 Android 兼容。 |
| Local/Server/普通 Client 实机与触屏/多分辨率 | 待验证 | 沿用原权限和施工流程；普通客户端写地形仍不支持。 |

## 2026-11-09 Builder Assistant 0.25.0 / 云端蓝图库 V1.0

只扩展 Builder Assistant 的网络、私有缓存与蓝图管理界面；不修改世界二进制存档、Hook、GUID、方块 ID、施工/撤销协议或 SCNET 权限管线。新增框架 `System.Net.Http` 引用，包仍只有 BuilderAssistant 自身 DLL/modinfo/Assets，不引用书典或 SCIEPort。详见 [专项记录](BUILDER-ASSISTANT-CLOUD-V1.md)。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| Windows x25.01.17 目标引用及 net472 Release 编译 | 已确认 | `Test-Environment.ps1` 三个登记 Windows 哈希匹配；0 警告、0 错误；目标静态 ABI 2018 项通过，含 app 虚拟目录转换；无游戏进程。 |
| 云端协议、限流响应、12 秒响应体超时、断网缓存、版本隔离、重复下载与原有核心流程 | 已确认 | 开发离线/模拟 HTTP 检查通过；不代表游戏联网或设备兼容。 |
| 桌面游戏及 Android SCNET x25.01.17/7723 | 待验证 | 下载、预览、施工、重启离线、运行时目录和原子文件替换未经过真实游戏/手机。 |
| Local/Server/普通 Client 的实机行为和触屏/多分辨率 | 待验证 | 沿用权限入口；普通客户端写地形仍不支持。 |

## 2026-11-08 荒野探险家0.81.0：合并远端本地书库

远端main `6a6f715` 的TXT/EPUB本地书库与PixelFX合入统一SCIEPort；保留本地0.80.1的家居和联机修复、书典Android HTTP修复、原有身份与进度。新增System.IO.Compression/System.Xml框架引用，手机端运行库、文件夹映射、触屏及真实Local/Server/Client **待验证**；固定Windows ABI/Release/离线回归与包内容 **已确认**。老独立书典同装 **不支持**。具体哈希、边界与安装参见[移植记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-08 荒野探险家0.80.1：普通玩家神器、星门与骨龙同步

原生入房流程中Server与Clients[0]为共享NetPeer的不同对象，移植的对象身份检查丢弃合法主机包。SCIE-Port改用登记主机及实际连接/会话校验，修复真名回执、星门、军势/飞行与空间/断界斩队列入口，同源座位回执也适配。原协议编号/字节布局、Hook/加载器、ID/DATA/GUID、资源与存档保持；仍net472/API1.42/SC2.4.10.6。新增只读LiteNetLib游戏引用，SHA256 `D9C49444639102021EC6141C66E61B35F57493D3393CF2A737F68195C362D25A`，不随包分发。

固定Windows目标原生入房复现、真名/星门/骨龙状态隔离检查及旧DLL负对照 **已确认**；实际Release/包结果见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。Android7723、触屏及真实Local/Server/Client **待验证**，各端统一0.80.1重启复测。Builder Assistant未改动，无蓝图材料能力变化。[修复与验收范围](../SCIE-Port/docs/MULTIPLAYER-CONNECTION-0.80.1.md)。

## 2026-11-08 荒野探险家0.80.0：家具互动

SCIE-Port新增沙发/双人餐椅坐下与起身，壁炉使用原生GetHeat/方块光照。新增单加载器OnModelAnimate Hook与独立座位包238（38字节）；239及其它旧协议、旧ID/DATA/GUID/存档键、net472及内部身份保持。只读目标元数据39包未占238；本机固定引用Release编译0警告0错误 **已确认**，不代表手机或游戏运行兼容。依用户“无需验证、亲自测试”指令未执行环境检查、自动测试、包内容验收或游戏，Android7723、触屏、存档和真实Local/Server/Client均 **待验证**。与旧包混装 **不支持**，各端统一0.80.0。详见[交互实现与限制](../SCIE-Port/docs/HOME-INTERACTIONS.md)和[构建/产物记录](../SCIE-Port/docs/TEST-RESULTS.md)。Builder Assistant未改动。

## 2026-11-08 荒野探险家0.79.0：现代科技家居构建

用户授权打包后，V2美术/8格存入且保留16槽、壁炉/双人餐桌/双人床/床头柜/三款挂画及969/970占位进入0.79.0。旧身份/DATA/GUID/存档键/协议保持。固定Windows目标的环境/ABI、net472 Release、完整旧检查、24模型Engine导入（40232面，各1骨骼）、494104家居规则及325原生保存/容量/取出/掉落/碰撞隔离检查与包完整性**已确认**；Android7723、触屏、完整世界施工/睡眠和真实Local/Server/Client**待验证**。未启动游戏或推送。包11664085字节/SHA256 `0EB07B82270328176EAE2F131036D39497074F53516A9391BA3872F7E4613170`；各端统一0.79.0。前期“未构建”段落保留历史，最新命令/证据见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-08 SCIE-Port 本地现代科技家居扩展：待验证

在未提交V2基础上新增964–968五类家具（壁炉、一桌两椅、双人床、床头柜、三款挂画）及969/970隐藏占位。床/餐桌2×2空格占位与条件撤销、床原生睡眠入口、床头柜8格写入/16槽保留；沿用原图集/网格、旧ID/DATA/GUID/存档键和239包布局。只读目标260个原版Block常量未占964–970；当前EXE SHA256仍`3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`。用户限制下未构建、未自动测试、未启动游戏/推送，新源码编译/Engine导入/存档/Android/实际联机全部**待验证**，无新包。[实际修改与剩余限制](../SCIE-Port/docs/HOME-EXTENSION.md)。

## 2026-11-08 SCIE-Port 本地现代科技家居 V2：待验证

本地源码/资源将六类家具与所有自定义橱柜统一现代科技色板，冰箱/四种橱柜可存入容量16→8，保留原16个底层槽及全部历史物品；旧后8格只取，取空后收起。单槽陈列器ceil(1/2)=1。954、957–963、DATA/GUID/类名/存档键/网络协议保持，无Builder Assistant源码或资产改动。用户明确要求不构建、不运行自动测试、不启动游戏，本轮遵照执行；V2编译/Engine导入/旧档/Android/实际联机全部**待验证**，不继承下方0.78.0 V1包的已确认记录。未生成新包、未提交或推送；原生加工包/其它Mod直接写槽的剩余边界见[专项](../SCIE-Port/docs/HOME-FURNITURE-V2.md)。

## 2026-11-08 荒野探险家0.78.0：家居系列

新增冰箱957、组合橱柜958、水槽959、沙发960、茶几961、窗帘962与隐藏上部963；独立SCIEPort.Home分类，16个原创DAE状态和512×512不透明PNG图集。原生Chest/BlockEntity持久化、4×4槽位和现有GuiUpdate路径；加载器类型、net472/API1.42/SC2.4.10.6与旧ID/GUID/240–254协议保持。

新请求使用239，实际目标注册表长度255、合法索引0–254；已通过39个原生协议IL常量、真实注册/注销与压缩流往返核验。初稿255越界在交付前修正，不调整或扩大原生注册表。每次两格施工只写空上格，主机处理请求与原生同步，条件撤销失败停止后续放置批次。

固定Windows三程序集指纹与本轮ABI/Release、完整旧回归、16模型实际Engine导入、DATA/配对/异常撤销及包资源比对**已确认**；Android7723显示/触屏多分辨率、完整放置/拆除/存档和真实Local/Server/Client**待验证**。与旧版本混用家居协议**不支持**；其它模组239/957–963占用**待验证**。不能把Blender预览视为游戏/手机画面。详细哈希、命令和边界见[SCIE-Port兼容性](../SCIE-Port/docs/COMPATIBILITY.md)、[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)与[家居说明](../SCIE-Port/docs/HOME-FURNITURE.md)。

## 2026-11-04 荒野探险家0.77.0：内置云天书典

用户在本会话明确反馈刚交付的独立云天书典0.1.4“测试通过”，并要求整合至荒野探险家。独立版该次功能复测 **已确认**（用户反馈，上一交付包SHA `EFEBDDCA76A57C629A8405C77A95B7C0194110B40114CC769C8E7159E23A33E3`）；未提供APK/BCL哈希、详细分辨率或多人步骤，不扩大为全部渠道/缓存/多人测试结论，也不自动继承到整合包。

原阅读源码/资源迁入SCIE-Port并直接编入SCIEPort.dll，沿用单一SCIEPortLoader；独立工程/modinfo退休，原构建入口转到荒野探险家。保留956/DATA0、三条自有XDB GUID、运行时相对缓存路径CelestialCodex、API/缓存/进度格式和Android HTTP修复。XDB Class改为`SCIEPort.Features.CelestialCodex.Mod.SubsystemCelestialCodexBehavior`；创造分类改为SCIEPort.Tools/实用工具，登记独立天蓝/古金主题。书典仍为非神器阅读工具，不加入真名图谱/属性系统。net472/API1.42/SC2.4.10.6、内部SCIEPort身份、既有物品/Hook/240–254协议与世界数据布局保持；新增包资源3条，不携带CelestialCodex.dll。

固定Windows ABI/Release、完整旧回归、阅读隔离/原生XDB及最终DLL公网目录/详情/正文三次200 **已确认**；保留中间两次12秒超时记录，公网稳定性 **待验证**。整合后的Android/旧世界/触屏及实际Local/Server/Client **待验证**；与独立CelestialCodex同装或旧荒野探险家混版 **不支持**。安装需移除独立书典、各端统一0.77.0并重启，原阅读缓存不删除。具体命令、指纹及取证边界见[整合说明](../SCIE-Port/docs/CELESTIAL-CODEX.md)与[本轮测试结果](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-04 Celestial Codex 0.1.4：Android HTTP裁剪接口适配

用户22:23:09.266日志仍报`Network BCL stage=http`，MVID `d223541dfc924976ac1f5c34dd433a83`匹配此前交付0.1.3记录。本次摘录没有异常类型/消息，不能仅凭此认定具体缺失成员。本机2026-10-28留存的Android BCL实际成员审计发现0.1.3还直接引用四个已裁剪方法：HttpClientHandler的AllowAutoRedirect、UseCookies、AutomaticDecompression三个setter及MediaTypeHeaderValue.MediaType getter。mscorlib MVID `9d0f885b92554f54bb3ffdcb8916ab03`与先前用户0.1.2日志的BCL MVID一致；本次手机全部BCL哈希仍未取得，不能自动等同两个渠道构建。

0.1.4移除四个直接引用；桌面以反射调用存在的public setter，已核验的Android后端使用`_delegatingHandler → _settings`中的三个策略字段，并回读public getter。陌生布局/字段类型或回读失败在发送前拒绝，不放行跳转/Cookie；TLS配置不变。JSON类型经现有ContentType.ToString的精确媒体类型边界检查，charset等检查保持。HTTP日志细分deadline/handler/send/headers/body，首行包含异常类型与消息。net472/API1.42/SC2.4.10.6、956/DATA0、GUID、入口、包布局及缓存/进度/SCNET协议保持。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| 本机Android BCL快照的Mod直接引用和策略布局 | 已确认 | 237个BCL成员引用可解析；0.1.3源码重建负对照检出四个缺失成员，具体BCL哈希与命令见专项。属于元数据审计，不是Android执行。 |
| 固定Windows ABI、Release、隔离与真实HTTP、包 | 已确认 | 真实目标编译、原生CSV/XDB/PNG、公开目录/详情/正文200；数量、指纹及命令见专项。 |
| 日志所示0.1.3在线阅读 | 不支持 | 用户提供匹配交付MVID的BCL错误；具体本次缺失方法在摘录中未给出。 |
| 0.1.4 Android7723阅读/缓存/TLS、触屏多分辨率及Local/Server/Client | 待验证 | 私有布局只支持已核验结构；Windows与元数据通过不代替手机或完整游戏。 |

详见 [0.1.4 HTTP修复记录](CELESTIAL-CODEX-HTTP-0.1.4.md)。World2枚举权限错误发生于书典HTTP之前，不是书典缓存路径；本轮未修改存档权限。
## Celestial Codex 0.2.0：本地 TXT/EPUB 与云端双书源（待验证）

在0.1.3源码上增加 LocalBookLibrary；云端协议、缓存、安全限制、物品956/DATA0、模组身份均保持。TXT 严格 UTF-8，EPUB 为有界 ZIP + OPF/spine + XHTML 纯文本。导入方式为 app:/CelestialCodex/Imports 文件夹扫描；未接入 Android 系统文件选择器。代码已准备合入 main，但 Windows/net472 编译、Android7723、Local/Server/Client 均**待验证**。见 docs/CELESTIAL-CODEX-V0.2.md。


## 2026-11-06 SCIE-Port 0.78.0：PixelFX其它神器

新增圣剑/昆古尼尔/波塞冬/阿比斯的圣光、水浪、紫色爆发，九效果共用186帧/1024×2048/8MiB图集和单世界预算；原78帧保留。固定Windows x25.01.17三SHA/net472/API1.42/SC2.4.10.6、493项播放器/1193项资源、1351项最终Engine GPU隔离及Release/包 **已确认**；Android7723、触屏/8MiB资源/手机性能与真实Local/Server/Client **待验证**。原3D/数值/存档/身份/协议/Hook和包路径布局保持，元数据与帧表扩展；同房统一0.78.0，旧版混装 **不支持**。见[逐神器选型及单列实机验收](../SCIE-Port/docs/PIXELFX-ARTIFACTS-0.78.0.md)与[实际测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-06 SCIE-Port 0.77.1：PixelFX绘制优化与开发选型规范

精灵层加入空闲绘制门、同tick池检查复用、屏幕外/零alpha剔除及每相机投影面积三档预算，复用原ViewProjectionMatrix/真实Vector4.Transform。原图集/JSON/C#表/许可、3D雷电、伤害/冷却、神器属性、存档、ID及协议保持，无新Hook或包布局变化。固定Windows三SHA/net472、239项播放器/512项资源/601项Engine GPU及Release/包范围 **已确认**；Android7723、触屏/手机性能、完整游戏及真实单人/主机/普通客户端 **待验证**；旧版混装 **不支持**，同房统一0.77.1。根/移植AGENTS新增“神器特效开发前先评估PixelFX”规则，见[规范](../SCIE-Port/docs/PIXELFX-DEVELOPMENT-STANDARD.md)及[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-05 SCIE-Port 0.77.0：PixelFX V0.1

妙尔尼尔仅新增蓄力/落雷/爆闪精灵叠层，原3D雷电与机制、伤害/冷却、神器属性、存档、网络字节布局保持。固定Windows x25.01.17三SHA/net472/API1.42/SC2.4.10.6、离线导出/规则、461项目标Engine GPU隔离及Release/包检查 **已确认**；Android7723、真实Local/Server/Client、触屏及手机性能 **待验证**。同房统一0.77.0，旧版混装 **不支持**；无新Hook/ID/GUID或Builder Assistant能力，包新增PNG/JSON/MIT许可，内部身份保持。见[专项与实机清单](../SCIE-Port/docs/PIXELFX-V0.1.md)及[实际测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-04 Celestial Codex 0.1.3：移除Android缺失的链接取消源

用户20:57:43.901日志已明确：`Network BCL stage=http`，缺少`CancellationTokenSource.CreateLinkedTokenSource(CancellationToken[])`，Mod MVID为`842f3895e44a4df586c2f98fbe8a7642`，与本机0.1.2交付DLL一致。其异步Get在发出请求前失败；该手机运行时使用0.1.2在线阅读 **不支持**。同段World2权限和m.schub.top DNS错误不来自书典固定来源，未据此改动世界权限/DNS。

0.1.3完全移除CreateLinkedTokenSource及CancelAfter引用，不引入Register/额外Timer接口。自有CTS以后台25ms观察调用方取消及Stopwatch单调预算；请求结束先停止/等待观察任务再Dispose，避免取消与释放竞态。基础CTS、Task.Delay、Stopwatch经固定目标程序集实际用法核对，HTTP采用原生WebManager相同的Uri重载；没有推定这些API已在所有Android渠道实测。保留HTTPS证书校验、来源/跳转/大小/12秒预算、完整日志、旧Exists防线与缓存/进度。956/DATA0、GUID、net472/API1.42/SC2.4.10.6、PackageName、5条目布局及SCNET协议保持。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| 日志对应Android运行时的0.1.2在线阅读 | 不支持 | 精确MVID匹配，缺失方法与stage=http已定位；并非服务器404。 |
| 0.1.3固定Windows ABI、取消/超时/释放/旧DLL负对照、Release与包 | 已确认 | 真正取消等待、在途HTTP取消、提前完成与溢出边界检查通过；实际命令及公网三阶段证据见专项。 |
| 0.1.3 Android实际目录/正文/缓存、TLS及Local/Server/Client | 待验证 | 已移除已证故障调用，未运行手机；不能宣称其它全部BCL成员或网络已兼容。 |

见 [0.1.3修复记录](CELESTIAL-CODEX-CANCELLATION-0.1.3.md)，保留下面的历史证据。

## 2026-11-04 Celestial Codex 0.1.2：API上线后的网络诊断

用户提供Digital-Study上线结果，随后报告游戏刷新显示“连接失败”且日志没有新增异常。已重新只读验证公开API，并通过实际Mod DLL的HTTP通道及Protocol.Decode获取page1/20、clouds-and-stars详情与c1正文：三次200、4279/362/6211字节、正文2097 UTF-16单位，未压缩、无跳转、身份与revision匹配。旧版泛化catch吞掉异常，不足以判断手机问题是TLS、DNS、BCL成员还是解码；本轮没有Android新增堆栈，不能猜定根因。

0.1.2补齐HTTP/解码/worker初始化失败的有界完整异常日志，短码BCL/TLS/DATA/NET/TIME区分状态，诊断失败本身不覆盖原错；取消/旧代数结果继续丢弃。显式请求Accept-Encoding: identity，默认TLS证书校验、允许源、禁跳转、大小/超时及缓存/权限规则保持。net472/API1.42/SC2.4.10.6、956/DATA0、PackageName、GUID及5条目布局保持，无新Hook或SCNET网络包，不改服务器或其它Mod。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| 固定Windows完整公开阅读通道及新错误分支、Release/包 | 已确认 | 实际DLL三阶段200并成功解码；错误分类、日志及原有回归通过，命令与数量见专项记录。 |
| Android使用入口 | 待验证 | 用户已反馈所装书典可以打开，但未补精确新MVID及完整多次开关验收。 |
| Android实际网络阅读/缓存、TLS/BCL、Local/Server/Client | 待验证 | 仍报连接失败；需用0.1.2捕获具体异常，不能以服务器/Windows通过代替手机验证。 |

详见 [0.1.2网络诊断](CELESTIAL-CODEX-NETWORK-0.1.2.md)。下方“生产未上线/404”为当时历史记录，不再代表当前公网状态。

## 2026-11-04 Celestial Codex 0.1.1：Android使用入口闪退修复

用户7723 Android日志19:15:27.502报告缺少 `System.Collections.Generic.List<T>.Exists(Predicate<T>)`，调用链为 `CodexDialog.Update → Widget.UpdateWidgetsHierarchy`。Mod MVID `74b90e06da8646c4bf65b617b31829cf`与本机原始0.1.0交付DLL一致；该运行时使用0.1.0 **不支持**。手机游戏MVID为`c690fa8547734ab8bc808e79264babbc`，不同于固定Windows目标；没有APK/BCL哈希，不能据此推断其它成员可用。

0.1.1以索引循环替代Exists/FindIndex/RemoveAll和委托排序，保持章节续读、关闭项清理及按时间淘汰缓存语义。补充不内联的UI更新边界：托管异常关闭并取消书典、释放玩家引用及记录完整错误，避免传播到原生屏幕更新。新增最终DLL集合接口守卫、自编译负对照及实际0.1.0 DLL负对照。net472/API1.42/SC2.4.10.6、956/DATA0、PackageName/GUID、包布局、API/缓存/进度格式保持；无新Hook/网络包，不改其它Mod。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| 用户日志对应Android运行时的0.1.0使用入口 | 不支持 | 精确Mod MVID匹配、Exists缺失及原生Update堆栈已提供。 |
| 0.1.1固定Windows ABI、Release、移除故障引用、章节/缓存/异常隔离与包 | 已确认 | 目标编译、IL守卫、故障旧DLL负对照和隔离测试通过；实际命令/结果见专项记录。 |
| 0.1.1 Android7723使用/连续打开关闭、续读、网络/缓存与真实Local/Server/Client | 待验证 | 无手机复测；移除已证缺失调用不等于全部Android接口已确认。 |

交付与复测见 [0.1.1修复记录](CELESTIAL-CODEX-ANDROID-HOTFIX-0.1.1.md)。下方0.1.0桌面证据作为历史保留，不能用于反驳本次手机失败。

## 2026-11-04 Celestial Codex 0.1.0（独立阅读工具）

新增独立 `src/CelestialCodex` / PackageName、AssemblyName `CelestialCodex`，物品956/DATA0，net472/API1.42/SC2.4.10.6，正式包 `artifacts/CelestialCodex/云天书典.netmod`。使用真实 ModLoader.__ModInitialize、SubsystemBlockBehavior.OnUse/Dispose、FlatBlock、原生Dialog/ScrollPanel/Label与Engine.Storage；无新增Hook/自定义网络包。CSV/XDB及3个新GUID经目标原生加载/合并/反序列化与冲突审计。PlayerData.IsMainPlayer限制本机UI，读书网络/缓存不访问SCNET房间协议或服务器进度，不改玩家属性/地形/存档结构。原生同包同版本握手保持。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| 固定Windows x25.01.17程序集、net472 Release、原生CSV/XDB/PNG与包 | 已确认 | 三SHA与既有固定值一致，真实编译0警告/0错误；新工具隔离及目标成员解析通过，详见专项记录。 |
| Windows HTTPS来源通道 | 已确认 | 正式Mod网络实现默认验证证书、禁跳转、容量/超时校验；实际GET返回404，生产新API未部署。 |
| Android7723加载、TLS/BCL、Storage、UI安全区；实际Local/Server/Client | 待验证 | 没有精确Android APK/程序集或真机，不能由桌面推定兼容。 |
| 异版本/缺Mod混装，SCAPI/scmod，PDF/EPUB解析 | 不支持 | 保留原生握手；只读文本V1，无认证/云进度扩展。 |

重点：此Windows ABI的 `ModsManager.UserDataPath` 是 `app:/UserId.dat` 文件，运行时取其父目录后交给Engine.Storage；不硬编码Android路径。原生WebManager.Get绕过证书校验/吞异常，故独立使用在Windows目标及实际HTTPS下验证的HttpClient成员，Android对应BCL仍待取证。API只读模块位于Digital-Study独立仓库，本轮不部署、不同步书籍。完整命令、ID/GUID、API、缓存与设备验收见 [Celestial Codex V0.1](CELESTIAL-CODEX-V0.1.md)，不替代其它Mod的兼容记录。

## 2026-11-03 SCIE-Port 0.76.2：阿比斯普通玩家普攻

修复虚空普攻排除Client/远端玩家的V0.1限制，既有252 Action5/Kind5扩为双形态普攻的自动鉴权/伤害与演出，无房主人工批准入口；精简主机确认措辞并立即清除重击成功回执的等待文字。图谱解放、冷却及目标保护保持。无新Hook、加载器ABI、字节布局、存档/ID、美术或蓝图能力变化。

固定Windows x25.01.17/net472、Release/包、449项军势/双形态、26038项空间/重击和890项断界斩隔离检查 **已确认**；Android7723、真实单人/房主/普通客户端、延迟及触屏 **待验证**。旧服务器仍不处理虚空普攻，混装 **不支持**，各端统一0.76.2。见[说明](../SCIE-Port/docs/ABYSS-MULTIPLAYER-0.76.2.md)与[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

## 2026-11-03 SCIE-Port 0.76.1：同步远端最新召唤并保留本地神器

为将本地main `d14cd06`推送至远端，合入远端`f1c2279`，保留两边完整历史。圣剑953、悬浮陈列器954、神器图谱955/254及Android解析修复保持；召唤采用该远端新增的随机规则与60秒冷却，替代0.76.0的手选入口。主机单次抽签：三头犬5%、骨龙10%、骑士15%、战马20%、猎犬30%、失败20%；通过权限/模式/容量/冷却验证的尝试先扣CD，失败与唯一冲突不补抽。详细规则见[随机召唤](../SCIE-Port/docs/ABYSS-RANDOM-SUMMON.md)。

固定Windows ABI、Release/包及原生组件隔离检查 **已确认**（仅限桌面取证与隔离范围）。固定net472/x25.01.17、API1.42/SC2.4.10.6、既有ID/GUID/Hook/存档及252字节布局保持，252 Action4忽略Target，Kind1 D上限60.1；253/254不回退。同房统一0.76.1，旧版混装不支持。保留Codex权限入口及私有Summon的Authority防线，补测封印状态不抽签、不扣CD。环境/Release/包检查与实际结果见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)；Android7723、新旧世界、触屏多分辨率及实际单机/主机/普通客户端仍待验证。本轮用户明确授权推送，属于默认仅本地提交规则的当次例外。

## 2026-11-02 SCIE-Port 0.76.0：合并本地与远端main

以本地`68e1c93`/0.75.2与远端`84f13d6`/0.71.0做真正合并，共同祖先`903afcd`。保留本地圣剑953、悬浮陈列器954、神器图谱955/254包、真名权限与无BCL TryParse解析适配；接入远端三种军势行动模式、近身安全停步、星门支撑判定修正和原创夜魇骑士模板/资源/战斗。新增骑士不分配物品/方块ID，既有身份/GUID、加载器入口、Hook、net472/API1.42/SC2.4.10.6保持。

用户在合并澄清中明确确认**保留远端手选五种召唤**；Summon的Target恢复0–4类型选择，0.75.0的随机分布/重复抽中扣CD逻辑在本版由远端规则替代。主机验证权限、类型、位置、容量/唯一性与30秒冷却；重复唯一契约/失败不扣召唤CD。新模式动作16–18、252 Kind3的D模式/C骑士姿态及Kind10挥剑事件均保留远端语义，252字段布局不变，253/254保持。存档v2新增可选模式/骑士冷却字段，旧值缺省可读；图谱和陈列器原格式保持。旧版混装不支持，同房统一0.76.0。

原随机专项按用户新决定改为手选类型/鉴权/冷却/非法选择测试，保留旧死亡战斗与双方新模式/骑士检查。新增真名与新命令交叉验证，未解放不能选择骑士或切换模式；保留陈列器、圣剑、图谱及解析专项/资产守卫。Windows隔离、Release和包指纹见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)，这些不等同Android/完整游戏或真实网络验证。

| 范围 | 状态 | 说明 |
|---|---|---|
| 固定Windows ABI、Release、资源和组件隔离 | 已确认 | 原三程序集SHA匹配，模型/数据库、权限、存储和打包守卫通过；实际命令/数量/指纹见测试记录。 |
| Android7723、实际单机/主机/普通客户端、晚加入、触屏/多分辨率及性能 | 待验证 | 没有打开游戏或手机，隔离与资源导入不能替代实机验收。 |
| 与0.71/0.75及其它旧版混装 | 不支持 | 0.76需要同时具备253/254及新军势语义/实体模板。 |

## 2026-11-01 SCIE-Port 0.75.2：UInt32与其余TryParse补修

用户在上一轮修复后提供新截图：`Method not found: bool System.UInt32.TryParse(string,uint&)`，仍无法进入世界。源码中该调用唯一位于图谱ReadRecords；0.75.1确实仍有直接引用，GUID专项不足以覆盖该手机BCL差异。截图未提供新MVID/完整堆栈或APK/BCL哈希，不能单凭截图证明手机装入的精确DLL身份；修复依据截图所缺接口与实际源码/上一包IL共同确定。

0.75.2的权限掩码使用独立十进制整数解析，不依赖UInt32.Parse/TryParse；无效、溢出数据仍拒绝，有效值保留原`mask & 255`语义。Mod内另外15个系统TryParse调用统一转入兼容适配：星门1处整数/4处浮点，设置8处布尔/2处枚举。数字/枚举适配使用已有Parse重载及格式/溢出错误处理，布尔直接比较文本；未声称手机所有BCL成员已验证。既有GUID适配保持，整DLL检查禁止全部System命名空间TryParse/TryParseExact及Guid/UInt32 Parse引用。真实0.75.1 DLL作为负对照，被新检查按预期拒绝。

保持固定Windows x25.01.17/net472/API1.42/SC2.4.10.6，以及所有ID/GUID/Hook/协议/存档格式。星门冻结守卫只还原固定解析调用目标后匹配原SHA，不改基线或算法。详见[修复说明](../SCIE-Port/docs/ANDROID-GUID-LOAD-HOTFIX.md)与[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| 固定Windows ABI、解析/实际图谱Load/设置隔离、Release与包 | 已确认 | 根环境及固定三程序集SHA匹配；1,347项解析/设置、436项图谱、27项GUID/调用审计与完整回归，具体指纹见测试记录。 |
| 用户截图中缺UInt32.TryParse的环境运行0.75.1 | 不支持 | 0.75.1仍含该直接引用；用户截图显示接口缺失，APK/精确DLL身份未知。 |
| 0.75.2 Android7723新/旧世界、星门、设置及真实主机/客户端 | 待验证 | 已移除全部Mod直接BCL TryParse调用，未在手机或完整游戏复测；仍不能以Windows通过替代Android兼容证据。 |

## 2026-11-01 SCIE-Port 0.75.1：Android缺失Guid.TryParse热修复

用户提供的7723 Android日志在2026-11-01 21:02:23报告`System.MissingMethodException: bool System.Guid.TryParse(string,System.Guid&)`，调用方为图谱Load。异常中的Mod MVID `867e656d-6479-49fa-bb44-ae2fb7ed7d60`与本地0.75.0包DLL一致；因此0.75.0在该用户运行时加载世界 **不支持**。没有取得该APK/手机BCL的程序集哈希，不能将Windows接口可用推定为Android可用；此前Windows隔离结论保留其原有范围。

0.75.1保持net472/API1.42/SC2.4.10.6与全部ID/GUID、Hook、协议和存档布局，图谱1处及星门4处GUID读取统一转到`Guid(string)`构造器与格式异常处理。无效标识继续拒绝，已有真名/星门文本不迁移、不重新授权。冻结星门源码守卫仅还原固定解析器调用目标后匹配原SHA，不更新冻结基线，也不放行算法变化；整DLL调用扫描禁止直接引用Guid.Parse/TryParse系列。详见[修复说明](../SCIE-Port/docs/ANDROID-GUID-LOAD-HOTFIX.md)。

| 范围 | 状态 | 证据/限制 |
|---|---|---|
| 固定Windows x25.01.17 ABI、存档隔离与Release/包检查 | 已确认 | 三程序集SHA沿用固定记录；图谱实际Load、旧/新存档、格式及调用扫描通过，详细命令/包指纹见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。 |
| 用户7723 Android的0.75.0加载 | 不支持 | 用户日志/截图及匹配MVID证实缺失API导致加载中断；不是存档数据格式报错。 |
| 0.75.1 Android新/旧世界、星门恢复及真实单机/主机/客户端 | 待验证 | 已移除已知缺失接口引用；没有在手机或完整游戏复测，不把Windows构建通过等同Android兼容。 |

## 2026-11-01 SCIE-Port 0.75.0：阿比斯随机召唤

基于main a4909d3。既有252请求包布局/ID、加载器入口、Hook签名、所有物品ID/模板GUID、存档版本与内部SCIEPort身份保持。只有Summon操作的Target从原类型选择改为忽略，种类由主机/本地权威在通过身份/世界/序号/冷却及容量/基本落点校验后单次抽取；其它操作的Target仍为契约键。各方统一0.75.0，旧版混装不支持。骨龙/三头犬各限一只，抽中已有唯一契约不补抽且消耗30秒冷却，旧契约与次位面记录保持。

继续使用固定Windows x25.01.17/net472/API1.42/SC2.4.10.6；概率映射、原生隔离权限/冷却回归与Release/包证据见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。这些检查不代表Android7723或实际单机/主机/普通客户端同步；手机触屏、多分辨率和实际游戏仍待验证。

## 2026-11-01 SCIE-Port 0.74.0：神器图谱与真名权限

基于main e879928，新增非放置955/DATA0、254协议和SCIEPortArtifactCodex世界子系统。固定Windows x25.01.17/net472/API1.42/SC2.4.10.6保持；新CSV/XDB按原布局打包，既有240–253字段、物品ID和模板GUID不改。新增Hook为实际目标已核验的`OnMinerDig(ComponentMiner,TerrainRaycastResult,ref float,out bool)`，用于阻止封印武器达到挖掘门限；复用OnMinerHit/AttackBody与原生更新、绘制和UI。955和254须各方统一0.74.0，旧版混装不支持。

进度以PlayerGuid分别保存于世界子系统TrueNames；旧世界无字段默认封印八种神器，图谱自体可用。持书请求认证绑定玩家/序号/条目，主机授予/保存，客户端仅接收Server状态。允许正常存取、交易、陈列；不丢弃或替换旧物品。原生ABI/Release、权限/存档与GPU证据见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。Android7723、完整游戏、实际主机/客户端/晚加入/触屏及性能待验证，不能沿用Windows隔离结论。

## 2026-11-01 SCIE-Port 0.73.0：合并远端神器更新

合并本地main `9b0f6a2`与远端main `903afcd`，保留953圣剑、954陈列器及远端雷神之锤/昆古尼尔第三技能和平衡调整。解决csproj/modinfo版本与描述冲突，统一0.73.0；net472/API1.42/SC2.4.10.6、内部SCIEPort身份和既有物品/存档GUID保持。244尾部增加FatalismCooldown，243增加第三技能相关语义，详见SCIE-Port/docs/ARTIFACT-THIRD-SKILLS.md；同房须统一0.73.0，旧版混装不支持。Android7723/完整游戏/真实联机待验证；本次Release与包检查结果见SCIE-Port/docs/TEST-RESULTS.md。

## 2026-11-01 SCIE-Port 0.72.0：悬浮陈列器

main基线`73a87f3`，新增954/DATA0、独立SCIEPortSuspendedItem实体/子系统、SlotsCount1的ComponentChest子类，归SCIEPort.Building。只读核对固定目标的SubsystemChestBlockBehavior/SubsystemBlockEntities、原生实体保存/恢复、ComponentInventoryBase与转移/库存/实体包、ChestWidget布局与DrawMeshBlock上下文；延用既有GuiUpdate/IDrawable，不新增Hook或包ID，240–253字段和原神器保持。新CSV/XDB按原布局打包，内部SCIEPort/net472/API1.42/SC2.4.10.6不改。

| 项目 | 状态 | 证据/限制 |
|---|---|---|
| 固定Windows x25.01.17 ABI与原生组件 | 已确认 | 三程序集SHA匹配既有登记；真实原生DB合并/实体创建、DATA保存XML往返、库存转移、Client禁结算与服务端拆除去重通过隔离验证。 |
| 固定目标Release与.netmod内容 | 已确认 | Release构建、全部既有回归、649项新原生检查、原生分类与新增CSV/XDB/DLL包内字节校验通过；包指纹见测试记录。 |
| 目标Engine物品绘制 | 已确认 | 生产DrawItem、真实神器模型/纹理的合成场景，含旋转/背面/遮挡/20:9与原生方块/平面物品；非游戏或手机实拍。 |
| Android7723/完整单机/主机/普通客户端/晚加入/触屏与性能 | 待验证 | 尚未打开游戏世界或手机；原生隔离与合成GPU不能替代实际同步、操作和性能验收。 |
| 与旧版混装/旧版加载含新装置存档 | 不支持 | 新954和实体类型须各方统一0.72.0；降级前取回内容、拆除并备份。 |

精确命令、Release/包检查与指纹见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)及[使用/限制](../SCIE-Port/docs/SUSPENDED-ITEMS.md)。954虽可手动放置，仍不是Builder Assistant支持材料，不新增蓝图能力。

## 2026-11-01 SCIE-Port 0.71.0：圣剑下劈、持续伤害与附魔定位

基于main `62e4bc0`。953/DATA0、全部图标/模型/纹理/音效、模板GUID、内部SCIEPort身份及net472/API1.42/SC2.4.10.6保持。按固定目标重新核验第一人称CSV旋转/双重ItemOffset和DrawMeshBlock矩阵/投影；金光改随剑刃局部矩阵，下劈/余光与回血由现有主线程子系统处理，无新Hook或加载器入口。

253保留原字段顺序并尾部追加Regen、BeamId、BeamAge、BeamOrigin、BeamDirection，压缩载荷守卫≤128字节；独立余光在收势结束后仍可快照同步。Kind0/2认证绑定玩家，Kind1/3只接受Server；240–252、旧存档和包布局不改。**同房统一0.71.0，旧版混装不支持**。一技能CD15，二技能90+6秒45/秒/CD35，阿瓦隆瞬回20%与1点/秒至75秒CD结束；旧0.70数值与一次伤害语义不适用。

| 项目 | 状态 | 证据/限制 |
|---|---|---|
| 固定Windows x25.01.17 ABI/Release/包 | 已确认 | 根与移植环境核验，三程序集SHA与既有登记一致；真实net472引用构建及包内容守卫。 |
| 规则与逻辑触屏布局 | 已确认 | 下劈曲线、落下90/每秒45、6秒/2秒淡出、15/35/75冷却、20%瞬回/固定回血量及原左右手避让检查。 |
| 原生组件隔离/协议 | 已确认 | 原生序列化、每阶段去重、Client禁伤害/回血、晚到余光快照、重复包租约、换装回血、到期/死亡清理；伤害Hook记录后截停。 |
| 目标Engine/OpenGL合成 | 已确认 | 原生导入的真实模型/贴图与生产姿态绘制，举过头顶→下劈、三朝向/两缩放下金光顶点定位及余光淡出/预算/遮挡。不是游戏或Android截图。 |
| Android7723、完整游戏、真实主机/普通客户端 | 待验证 | 安装/持剑金光定位/双臂动画、生命与伤害同步、触屏多指/分辨率及手机性能尚无实机证据。 |
| 与0.70.0及旧版混装 | 不支持 | 253尾部字段和技能状态改变，所有端须同版。 |

精确命令、断言数、包SHA与目标程序集指纹见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)及[圣剑V3](../SCIE-Port/docs/EXCALIBUR-V3.md)。953仍不可放置，无Builder Assistant材料/蓝图能力改变。

## 2026-11-01 SCIE-Port 0.70.0：圣剑附魔与阿瓦隆

基于main `881fbaa`；953/DATA0/模型/CSV分类/XDB GUID和net472/API1.42/SC2.4.10.6保持。改圣剑主题为暖金；原一技能图标字节保留，二技能复用原解放图标，新增ExcaliburAvalon.png和生成来源。复用现有更新/绘制及OnMinerHit、AttackBody、OnCreatureInjure、AttackPowerParameter，不新增Hook。253保持字段布局，Blessing改为附魔剩余、增加Kind2近战请求及Kind3确认语义；240–252和旧存档保持，modinfo字段集合与包结构不变。

| 项目 | 状态 | 证据/限制 |
|---|---|---|
| 固定Windows x25.01.17 ABI/Release | 已确认 | 三程序集哈希匹配既有登记；原生2格玩家命中门限、Miner.Hit/身体射线、Injure/生命包、模型绘制上下文接口重新核验；net472真实引用编译。 |
| 神器规则与触屏逻辑布局 | 已确认 | 605项离线检查：冷却、2.2秒压缩、35格/8格判定、3秒庇护/12%预算、逻辑分辨率/左右手避让，非手机操作。 |
| 原生组件隔离 | 已确认 | 471项：真实3格选取→Miner.Hit→AttackBody调用、主机附伤、Client禁伤害、序号/攻速/墙体、庇护Hook/恢复上限与模型上下文绑定；伤害记录Hook截停。 |
| 目标Engine/OpenGL合成 | 已确认 | 117项真实特效阶段、三档预算、遮挡、侧/后视角与20:9检查；不是游戏/Android截图。 |
| Android7723/实际游戏/多人/触屏与性能 | 待验证 | 没有打开游戏世界或操作手机；安装、近战/附伤、庇护/恢复及取消、画面、多人同步需实机验收。 |
| 与0.69.0等旧版混装 | 不支持 | 同房统一0.70.0；253技能语义改变，旧客户端不能把新增语义当作旧祝福/大招。 |

精确命令、包指纹和范围见[移植测试记录](../SCIE-Port/docs/TEST-RESULTS.md)、[圣剑V2](../SCIE-Port/docs/EXCALIBUR-V2.md)。原模型实际导入1骨/88网格/1040三角；没有新ID或Builder Assistant蓝图能力变化。

## 2026-11-01 SCIE-Port 0.69.0：圣剑·Excalibur

main基线`ab5e027`新增非放置物品953/DATA0、独立CSV/XDB子系统和253协议；真实目标原生260个Block常量、全部本Mod身份和39类原生包ID已复核。沿用现有ModLoader/net472/API1.42/SC2.4.10.6、GuiUpdate/OnMinerHit/AttackBody与原生更新/绘制接口，无新增Hook；240–252及旧存档布局保持。新增资源包路径为Assets/Models/Excalibur.dae、Textures/Excalibur*.png、Audio/Excalibur/*.wav和Blocks/Database注册，modinfo字段集合及内部SCIEPort身份保持。

| 项目 | 状态 | 证据与限制 |
|---|---|---|
| 固定Windows x25.01.17 ABI/Release | 已确认 | 本机D:/Games/SCNET-x25.01.17三程序集哈希与本文件既有登记一致，环境检查和net472真实引用构建通过。 |
| 模型与资源 | 已确认 | Engine.Media.ModelData.Load实际导入1骨/88网格/1040三角，原图/图标/模型/音效哈希与原生PNG检查通过。 |
| 规则、强度和逻辑触屏布局 | 已确认 | 591项离线断言，包含宽/高/射程、去重预算、序号、姿态、十组左右手/分辨率布局；不是触屏实测。 |
| Local/Server伤害、Client禁伤害/协议 | 已确认 | 443项目标程序集隔离检查，原生AttackBody记录Hook截停，非完整战斗或真实网络验收。 |
| 目标Engine/OpenGL演出合成 | 已确认 | 实际ExcaliburScene的69项图形/阶段/遮挡/侧后视角/20:9/预算检查，不是游戏或Android画面。 |
| Android7723/完整游戏/实际多人/手机性能 | 待验证 | 未操作手机或打开游戏世界，4秒演出、持握和主机/普通客户端同步需新建世界验收。 |
| 旧版本混装953/253 | 不支持 | 同房各方统一0.69.0；外部Mod编号冲突另查。 |

完整构建、GPU合成结果与包SHA见[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)；技能数值/安全边界见[圣剑说明](../SCIE-Port/docs/EXCALIBUR.md)。Builder Assistant材料/DATA/族与蓝图写入能力不变，953不得纳入蓝图。
## 2026-11-02 SCIE-Port 0.72.0：随机召唤与一分钟冷却

移除指定类型，主机按5%三头犬/10%骨龙/15%骑士/20%战马/30%猎犬/20%失败单次抽签；有效尝试先进入60秒冷却，失败/唯一冲突/无安全落点不重抽。固定x25.01.17三程序集/ABI、net472 Release、415项军势隔离检查及包校验 **已确认**，详见[移植规则](../SCIE-Port/docs/ABYSS-RANDOM-SUMMON.md)与[测试记录](../SCIE-Port/docs/TEST-RESULTS.md)；Android7723触屏、真实单人/房主/普通客户端 **待验证**。

252字节布局保持，Action4忽略Target类型，Kind1 D改为最多60.1秒；无新Hook/模板/资源/方块或物品ID。旧版不能接收完整新冷却，混装 **不支持**，各方统一0.72.0；旧契约、星门、其它协议及Builder Assistant蓝图能力保持。

## 2026-11-02 SCIE-Port 0.71.0：夜魇骑士

新增单实体常规骑兵，70生命、15剑击/1.2秒、8/10普通/冲锋，重复召唤占一个名额；七骨/七网格/4924三角原创马/骑士/剑及独立模板，沿用既有管理、模式和治疗。固定x25.01.17目标Engine/数据库/尺寸/模型类ABI、net472 Release、270项军势隔离检查及包校验 **已确认**，结果见[证据](../SCIE-Port/docs/ABYSS-NIGHTMARE-KNIGHT.md)和移植测试记录；Android7723渲染、物理、不同分辨率触屏、真实单人/房主/普通客户端 **待验证**。

252保持ID与字节布局，Kind3非骨龙C=2/3表示骑士/冲锋，原骨龙C和模式D保持，Kind10为主机挥剑演出；v1/v2契约读取保持、v2可选KnightCooldown默认0，不保存短暂冲锋/待命中剑击。247/249/250/251、星门、旧模板身份及Builder Assistant蓝图能力保持，无新Hook/方块/物品/生成蛋ID。各方统一0.71.0，旧版缺新模板与模型类，混装 **不支持**。

## 2026-11-02 SCIE-Port 0.70.1：军势面板文案精简

仅精简军势面板、操作回执和模组描述；召唤按钮固定为“召唤”，冷却时禁用，保留生命/模式状态、必要错误及解除确认。行动模式/伤害/寻路、Hook、252及其他协议字段、契约v1/v2、星门与资源布局保持0.70.0，蓝图能力不变。Windows固定x25.01.17环境/ABI、net472 Release、219项军势隔离检查与包校验 **已确认**，结果见[本次测试记录](../SCIE-Port/docs/TEST-RESULTS.md)；Android7723不同分辨率触屏与实际单人/联机 **待验证**。

## 2026-11-02 SCIE-Port 0.70.0：军势行动模式与高处让路修复

按契约增加护卫/自由行动/攻击，近身强制外移改停步，自由漫游只走完整支撑短路线。固定 x25.01.17 三程序集/ABI、net472 Release及219项军势隔离检查 **已确认**，证据见本次[说明](../SCIE-Port/docs/ABYSS-ARMY-MODES.md)与移植测试记录；Android7723、真实山地物理、不同分辨率触屏、真实单人/房主/普通客户端 **待验证**。

252保持字节布局，Kind3原空闲D=0/1/2，Action16–18为带Target契约键的显式模式设置，沿用鉴权/世界/序列/限流。契约v1/v2读取、v2写入，Mode可缺省0，未知值保留原存档；次位面及待加载配置保持。247/249/250/251、骨龙飞行字段、星门、模板身份和其他神器保持，无新Hook/ID/资源或Builder Assistant蓝图能力变化。各方统一0.70.0，混装旧版 **不支持**。

## 2026-11-01 SCIE-Port 0.67.0：唯一骨龙骑乘飞行

新增原创7骨龙模型、唯一契约和原生FlyOrder坐骑控制。固定目标资源/数据库导入与Release **已确认**；Android模型/骑姿/飞行/多人和保存恢复 **待验证**，未启动游戏。252保持字节布局，既有Kind3 Flags128/C和Action15扩展语义，v2可选DragonFlight，旧记录有缺省值；247/249/250/251和星门保持，无Builder Assistant/蓝图变化。各方需0.67.0，旧版缺新模板，混装 **不支持**。详见[使用、证据与视觉限制](../SCIE-Port/docs/ABYSS-BONE-DRAGON.md)。

## 2026-11-01 SCIE-Port 0.66.0：刻尔柏洛斯骑乘与军势恢复

原生坐骑/自定义Steed更新接口、7骨模型和数据库静态导入及Release **已确认**；骑乘、宽背坐姿、4格跳跃、让路和主机/普通客户端自动追击 **待验证**，未启动游戏。现世限制契约净回血，次位面每2秒1点、三技能加97、面板单只召出/收回，运行和旧档迁移 **待验证**。复用原生更新后既有Hook，252保持字节布局并扩展既有语义；契约v2可选骑乘模式/恢复余数/待治疗，旧记录有缺省值，v1/v2读取保持。原247/249/250/251及星门保持，无Builder Assistant/蓝图变化。各方需0.66.0，详见[使用和限制](../SCIE-Port/docs/ABYSS-RIDING-0.66.md)。

## 2026-11-01 SCIE-Port 0.65.3：召唤生命和断界斩诊断

战马44、刻尔柏洛斯444生命基准；两击转化后保留1点生命。重击新增明确错误和异常日志，247仅扩展既有原因字段语义，不改布局；权限、原249/250/252和契约格式保持，无Builder Assistant/蓝图能力变化。固定目标Release及包完整性 **已确认**；平视重击故障仍需设备新提示/日志定位，实际Android/多人 **待验证**。详见[0.65.3说明](../SCIE-Port/docs/ABYSS-ARMY-0.65.3.md)。

## 2026-11-01 SCIE-Port 0.65.2：军势强化与生命显示

三种专属召唤属性局部调整，冥界军势新增主机同步当前生命；252保持字节布局并启用既有Kind3空闲字段，旧契约v1/v2继续读取，添加可选生命元数据。固定目标Release和包资源检查 **已确认**；Android、真实多人、触屏和旧存档恢复 **待验证**，未运行游戏或行为测试。无Builder Assistant/蓝图能力变更，同房统一0.65.2。数值及保存限制见[军势0.65.2](../SCIE-Port/docs/ABYSS-ARMY-0.65.2.md)。

## 2026-11-01 SCIE-Port 0.65.1：三头犬召唤不可见

目标原生模型上限7，而0.65.0三头犬实际9骨；超限会中断模型批次绘制，机理 **已确认**。同步三颚合并后7骨/7网格/6628三角，Release与目标Engine资源、数据库编译 **已确认**。加入资源容量检查/加载保护，契约、实体模板身份和协议保持，无Builder Assistant/蓝图改动；Android、真实多人及多只猎犬显示 **待验证**，未运行游戏测试。同房更新0.65.1，旧0.65.0模型容量 **不支持**。详见[修复说明](../SCIE-Port/docs/ABYSS-CERBERUS.md)。

## 2026-10-31 SCIE-Port 0.65.0：原创刻尔柏洛斯

新增独立原创模型/纹理/实体模板与主机一次35基础伤害的三首噬魂；每位主人唯一，复用契约保存和管理。固定Windows x25.01.17原生静态模型/数据库解析、net472编译 **已确认**；Android/真实游戏/联机/唯一性与存档行为 **待验证**，依用户安排不运行测试。无新方块/物品ID；252布局不变、增加演出类型，契约v1/v2读取保持。旧客户端缺新模板 **不支持**；刻尔柏洛斯骑乘第二阶段，本版 **不支持**。详见[三头犬实现](../SCIE-Port/docs/ABYSS-CERBERUS.md)。Builder Assistant/蓝图材料保持。

## 2026-10-31 SCIE-Port 0.64.1：军势界面修复

用户截图确认旧面板按钮溢出；依据实际Widget/Canvas布局重排全部坐标/尺寸/字体，独立管理判定允许骑乘并补全反馈和冷却显示。乘客移除保护、252字节布局、v2军势及星门保持。固定x25.01.17/net472编译 **已确认**；依用户要求不执行测试，Android触屏/实际管理与联机 **待验证**。同房各方需0.64.1；详见[军势说明](../SCIE-Port/docs/ABYSS-ARMY-0.64.md)。Builder Assistant和蓝图能力保持。

## 2026-10-31 SCIE-Port 0.64.0：七只军势和次位面

依用户指令只编译打包、不执行测试。固定Windows x25.01.17/net472 Release **已确认**（0警告0错误）；新增七只契约、夜魇战马骑乘/170%速度、死亡蔓延回满军势、次位面快照/解除直接消失与重击修正的运行行为全部 **待验证**。252保持字节布局并扩展语义，保存v1读/v2写，247/249/250及星门格式不改；旧客户端混装 **不支持**，同房需0.64.0。API、构建、用户验收见[军势升级](../SCIE-Port/docs/ABYSS-ARMY-0.64.md)。Builder Assistant蓝图材料范围不变。

## 2026-10-31 SCIE-Port 0.63.0：阿比斯双重权柄

新增死亡形态、12秒两击契约、24格死亡领域和持久军势；新252协议仅新增功能，保留240–251与旧星门格式/952身份。新增已核实原生ModelShaderParameter预绘制Hook，原武器模型/动作保持。固定Windows x25.01.17/net472完整Release、177项实际组件隔离断言及198项GPU合成检查 **已确认**；Android7723、真实游戏/联机/触屏/复杂生物AI与长时性能 **待验证**，旧客户端混装死亡权柄 **不支持**。精确三程序集哈希与API、包SHA及限制见[移植测试记录](../SCIE-Port/docs/TEST-RESULTS.md)与[死亡权柄](../SCIE-Port/docs/ABYSS-DEATH-AUTHORITY.md)。Builder Assistant及81种蓝图材料范围保持。

## 2026-10-31 Builder Assistant v0.24.0：81种材料与地面支撑

新增18种基础地形/装饰：泥土、草地、耕地、沙、砂砾、冰、雪、高草、三种花、两种枯灌木、落叶、地毯、南瓜灯、墓碑和石堆。增加falling/grass/soil/plant/snow/groundcover/gravestone/lantern/cairn，并启用carpet，精确DATA及实际运行类型核对。旧类型、schema1/2/3、10家具模板与施工预算不变，无新Hook/ID/网络包。

| 项目 | 状态 | 证据和边界 |
|---|---|---|
| Windows固定x25.01.17/net472 | 已确认 | 固定游戏哈希、环境/ABI、原有模型导入、Release 0警告0错误及包内容/XDB守卫通过。 |
| 规则与支持范围 | 已确认 | 3193项离线检查通过；81种合法DATA穷举往返/变换、18种逐一规划/施工/即时撤销、支撑排序/悬空拒绝、Y0边界、支撑丢失和后续变化保护；旧生成器/家具/蓝图库回归通过。 |
| 原生方法隔离验证 | 已确认 | 2014项检查，含真实目标DATA getter/setter、雪/落叶/植物/地毯支撑谓词、灯的栅栏例外和雪层碰撞高度。只使用配置好的原生Block对象，不执行世界、物理线程或GPU。 |
| 环境副作用完整恢复 | 不支持 | 保留原生天气、草地扩散、水肥、幼苗生长、掉落和移动沙块；撤销不覆盖已变化格，也不回收这些跨格/异步副作用。 |
| 游戏内/Android7723/真实联机 | 待验证 | 用户暂不测试，本轮未启动游戏或操作设备。真实回调时序、融化/下落/生长、触屏/帧率、保存重进和房主/普通客户端同步需后续实测。 |

执行`powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Build-NetMod.ps1 -GameDir <本机SCNET目录>`；材料审计由同包程序集和BlocksData重新导出，165类中81类开放。包SHA-256 `4CB503EB7EA574DB9FA1E0B88814230DF49F1F286B34DD7F39E66D77C0D16732`。范围与复现见[v0.24报告](BUILDER-MATERIALS-0.24.0.md)，[示例](examples/blueprint-materials-v3.json)与[能力表](blueprint-block-reference.md)已同步。


## 2026-10-31 SCIE-Port 0.62.0：阿比斯普攻与蓄力断界斩

大招/二/三CD69/3/36；大普攻斩面、重击通过247原布局新增开始/释放/取消类型，主机核实后复用断界斩。249/250/251布局与星门v1保持，无新ID/Hook。固定Windows x25.01.17/net472与离线原生/GPU合成 **已确认**；Android/真实联机 **待验证**，普通客户端平A伤害原限制保持。详见[战斗更新](../SCIE-Port/docs/ABYSS-COMBAT-0.62.md)。Builder Assistant能力保持。

## 2026-10-31 SCIE-Port 0.61.1：三技能前方裂界扩大

仅扩大万象破碎视觉及施法者FppCamera前景绘制，不改伤害、冷却、协议/存档、其他技能/神器。固定Windows x25.01.17/net472构建、原生回归及GPU合成覆盖/恢复 **已确认**；Android7723/真实多人/手机性能 **待验证**。绘制与几何近似限制见[范围扩大](../SCIE-Port/docs/ABYSS-WIDE-SHATTER.md)，Builder Assistant能力保持。

## 2026-10-31 SCIE-Port 0.61.0：阿比斯空间权柄

仅阿比斯前三技能和五按钮HUD/图标重制；新增审计空闲251，主机权威折跃、破碎和裂隙，保留247/249/250、永久星门v1存档及0.60.0大招。固定Windows x25.01.17/net472编译、隔离身体/碰撞/协议/名义伤害夹具与原生GPU合成场景 **已确认**；Android7723及真实多人 **待验证**，旧版混装新251 **不支持**。具体范围、几何近似限制和证据见 [空间权柄](../SCIE-Port/docs/ABYSS-SPACE-V2.md)。Builder Assistant材料、DATA、族与限制不变。

## 2026-10-31 SCIE-Port 0.60.0：虚夜由远到近距离侵蚀

仅大招视觉变化：原世界中先出黑洞，再以原生LessEqual只读深度球面逐步遮蔽远→近地形/水/模型，收缩冲击波后4.2秒结束。未新增Hook/Shader/包字段，249/250与v1存档、128/256范围、180冷却、免伤和主机结算保持。固定Windows x25.01.17/net472 Release、协议/生命周期及原生GPU合成场景45项像素检查 **已确认**；Android7723游戏实拍、实际性能/多人仍 **待验证**。合成GPU证据不替代真机，详见SCIE-Port/docs/VOID-HORIZON.md。

## 2026-10-31 SCIE-Port 0.59.1：永久星门建门无响应修复

修复打开/刷新列表吞掉建门请求和限流无回执；平视时有限搜索身前安全位置，面板单独显示结果，客户端自动快照不覆盖建门回执。250包、v1存档、ID及0.59.0虚夜规则不改，不写地形。固定x25.01.17/net472离线编译及单人/房主/普通客户端原生夹具见SCIE-Port测试记录；Android7723触屏与真实联机待验证，联机各方须0.59.1。

## 2026-10-31 SCIE-Port 0.59.0：黑洞扩张与领域湮灭

249/250字段、ID及星门存档保持，领域语义变更为4.2秒覆盖后立即结束。新增原生标准化生命值湮灭入口，不经护甲/攻击力缩放；普通动物与怪物均纳入128格已加载区域，保护玩家及领地，按每帧128预算去重结算。固定x25.01.17的Injure/健康包/空间查询API已核实；离线结果见测试记录。普通客户端仅请求/呈现，双方须0.59.0；Android7723、GPU与真实网络待验证。

## 2026-10-31 SCIE-Port 0.58.0：共享永久星门

新增250号星门包；240–249及现有存档v1结构、物品ID和伤害规则保持。主机/普通客户端同等管理权限，按玩家选择目标；复制完整快照、连接重检、传送预加载和确认。新增已审计的客户端TerrainUpdater排队位置路径及原生NetPosition/NetVelocity重置，无新Hook。固定x25.01.17/net472离线构建和原生夹具记录见SCIE-Port/docs/TEST-RESULTS.md，Android7723触屏与真实单人/主机/客户端均待验证；双方须0.58.0。

## 2026-10-31 SCIE-Port 0.57.1：房主普攻、星门与8秒虚夜

修复触摸射线方向、非捕食者主动瞄准命中、手机Tap同时产生Hit/Interact的星门交互冲突和门面选区。领域时长、免伤、结算、音效及网络快照上限统一为8秒；未新增Hook、包字段、ID或存档字段。主机与客户端须同为0.57.1；普通客户端普攻/星门仍不支持。固定x25.01.17/net472与原生隔离检查见SCIE-Port/docs/TEST-RESULTS.md，Android7723和实际联机待验证。

## 2026-10-31 SCIE-Port 0.57.0：统一神器触屏技能区

统一原生LookWidget锚点、左侧弧线、72/88尺寸、圆形命中与动态避让。没有新增Hook、网络字段或ID。Windows固定x25.01.17/net472编译已确认；Android7723触屏、实际画面与联机待验证。昆古尼尔image新图标因生图服务两次连接失败未完成，保留原资源。

## 2026-10-30 SCIE-Port 0.56.0：虚夜领域

新增249领域请求/状态协议及AttackPowerParameter Hook，主机裁定17秒大招免伤，伤害和牵引排除全部玩家；施法者全景虚夜覆盖原世界，退出恢复。Windows固定x25.01.17/net472编译与原生接口 **已确认**，Android7723、实机画面和真实联机 **待验证**；详见 [移植工程兼容性](../SCIE-Port/docs/COMPATIBILITY.md) 与 [测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。Builder Assistant、蓝图材料/族/DATA和限制保持。

## 2026-10-30 Builder Assistant v0.23.0：一室一厅自动室内布局

904新增单层一室一厅，支持宽9..21、长13..25、墙高4..6、木石外墙、三种屋顶及种子；7件家具通过既有模板接口组合，独立检查入口到两房和家具旁的两格净空与地板连通。生成结果可显式交给903保存/预览。schema、63种材料、DATA、家具模板、施工预算与权限不变，无新游戏API/Hook/网络包。

| 项目 | 状态 | 证据/限制 |
|---|---|---|
| Windows固定x25.01.17/net472 | 已确认 | 哈希/ABI、1913项目标静态API、原有模型导入、Release 0警告0错误与包内容/XDB守卫通过。 |
| 生成及事务规则 | 已确认 | 3055项离线检查通过：288组参数组合、材料/种子/窗密度/高度边界、schema3往返、通行负例、四向规划/施工/撤销、取消/失败回滚。 |
| 示例和离线布局图 | 已确认 | 三份JSON由真实生成器导出，渲染器从实际结构与家具包围盒核对路线后绘图；已查看排版。图片不是游戏截图。 |
| 游戏内/Android7723/真实联机 | 待验证 | 用户暂不测试，本轮未启动游戏。工作台控件、交给903、角色实际碰撞/门、存读档/帧率及房主/客户端同步仍待实测。 |

实际执行`powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Build-NetMod.ps1 -GameDir <本机SCNET目录>`；产物SHA-256 `28921F2E8CFE87624AACB9CEA73E754D59502C9BBC35AE91879540331F6872AD`。生成机制、示例、命令与范围见 [v0.23说明](BUILDER-FURNISHED-HOME-0.23.0.md)。床榻/柜子/灯架为结构装饰；旧撤销副作用边界保留。


## 2026-10-30 Builder Assistant v0.22.0：统一蓝图规范、蓝图库和落点预览

新生成/保存统一schema3，保留schema1/2/3导入。903提供剪贴板导入、显式保存、刷新载入和确认删除；只读落点范围、占地、原点、作者前向、Y高度及冲突线框支持旋转/升降/重选/确认。门隐式上半格和家具净空纳入快照；预览到确认期间地形变化要求再次确认；覆盖仍需清障确认，施工/撤销复用既有管线。未新增材料、族、DATA、GUID、网络包或原生微体素家具。

| 项目 | 状态 | 证据和边界 |
|---|---|---|
| Windows固定x25.01.17/net472 | 已确认 | 原固定程序集哈希匹配；环境/Speedboat ABI/Portable Fortress导入、Release及包守卫通过，0警告0错误。环境检查支持微软NuGet的net472引用程序集。 |
| 规则与持久化 | 已确认 | 2130项离线检查通过；真实临时目录保存/重名/中文/删除/路径隔离、10000格导入、公开JSON、零写入预览、四向范围、地形变化/门上半格、区块恢复、标记预算和原有撤销回滚回归。 |
| 原生绘制/UI API | 已确认 | 1913项目标静态API检查通过。新增GuiDraw Hook；目标ComponentGui.Draw调用该Hook且drawOrder=9；使用原生FlatBatch3D线框、相机投影矩阵和触屏Widget，无Shader或GPU资源替换。此结论仅为编译/ABI，非实际画面。 |
| 游戏内/Android7723/真实联机 | 待验证 | 未启动游戏、未操作设备。线框可见性、颜色/布局、多指输入/相机、剪贴板/存储、窗口生命周期、帧率和真实权限/地形同步按设备清单验收；普通客户端不可施工。 |

实际执行：`powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Build-NetMod.ps1 -GameDir <本机SCNET目录>`。本机测试使用已安装.NET9运行net8规则测试（`DOTNET_ROLL_FORWARD=Major`）。正式产物`BuilderAssistant.netmod`及版本副本`BuilderAssistant-0.22.0.netmod`，SHA-256 `623D03FDF16C1F5D33A22C36DB9F20DD47BDD91C8318918A274D3420CC6AE55F`。

规范见[BLUEPRINT-SPEC.md](BLUEPRINT-SPEC.md)，实现范围和设备验收见[v0.22记录](BUILDER-BLUEPRINT-0.22.0.md)。清障/撤销仍不保证恢复物品、电路、掉落或流体连锁副作用。


## 2026-10-30 main 0.55.2：SCIE-Port 星门 XML 完整修正

0.55.1 在用户 Android 日志中继续报 `XmlWriter.WriteStartElement(string)` 缺失。0.55.2 完全移除星门保存的 XmlWriter 依赖，保留正确转义的 XML v1；读取改用在固定 EntitySystem.dll 中核实的原生解析调用，移除额外便捷方法/设置依赖。新增旧版 XML 与特殊字符回归、成品 IL 守卫。不改变星门字段、已有 ID 或协议，不涉及 Builder Assistant。Android 7723 实机与真实联机 **待验证**；详细证据见 `SCIE-Port/docs/TEST-RESULTS.md`。

## 2026-10-30 main 0.55.1：SCIE-Port Android 星门存档修复（不完整，已由 0.55.2 替代）

旧包在用户 Android 运行时的 `XmlWriter.Create(StringBuilder, settings)` 缺失已由日志确认。改为 StringWriter/TextWriter；新增实际 DLL 调用签名守卫、空/满星门与实际子系统 Save 回归。不改变 XML v1、存档字段、已有 ID 或协议，不涉及 Builder Assistant。Android7723 进入/保存/退出/重进及真实联机状态仍为 **待验证**；本机验证细节见 `SCIE-Port/docs/TEST-RESULTS.md`。

## 2026-10-30 main 0.55.0：海神三叉戟 V2

水御潮环15秒/14攻击力/刷新5点盾；方向巨浪11秒/44；海神领域60秒、20秒、55，领域内前两技能7/5秒。伤害与有效护盾水中翻倍，普通近战也翻倍，水中游速为原值3倍。蓝色世界采用限时天空/雾色与原生视口叠色，未修改地形或天气。

| 项目 | 状态 | 实际证据与边界 |
|---|---|---|
| Windows x25.01.17 ABI | 已确认 | 固定2.4.0.0/net472程序集指纹；受伤Hook、IsInvulnerable、DrawOverlay、SwimSpeed、圆形Widget及原生压缩器实际检查通过。 |
| 模型、图标与包 | 已确认 | 原模型配色调整，Engine导入仍1根/83网格/1504三角形；3张image_gen原图及RGBA256运行图有提示词/哈希记录，原生PNG解码、透明角和包内精确哈希通过。 |
| 规则与编译 | 已确认 | 2004项规则/布局检查，66个真实协议字段往返、队列生命周期与原生圆形命中通过；完整Release/既有回归/21 XDB及包校验通过。 |
| 网络布局 | 已确认 | 246旧41字节布局保留但旧入口停用；新增独立248包78字节，目标39个原生包及本工程无内部ID冲突；主机与客户端必须同版0.55.0。 |
| 游戏内/Android7723/真实联机 | 待验证 | 未启动游戏或自动操作设备；水盾伤害链、蓝色世界强度、技能动作/浪形、多指和左右手、远端快照与帧率需用户实测。 |

产物7,339,972字节/143项，SHA-256 `7ED64ECD7DEFC87094F41ED2892F9CECA3ABB6244C3BF06E94FF681F7FB8E304`。Block951/DATA0、XDB GUID、已有包240–247布局、Builder Assistant实现保持；新增技能未引入真实水方块。规则与设备步骤见SCIE-Port/docs/POSEIDON.md。

## 2026-10-29 main 0.54.0：阿比斯圆形技能与挥镰

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| Windows x25.01.17 呈现 ABI | 已确认 | 固定 Survivalcraft.exe 2.4.0.0（SHA-256 `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`），`Widget.HitTest(Vector2)` 虚方法、`Subtexture`、第一/第三人称位移/旋转命令经反编译及 Release 验证。圆形控件实际命中变换运行隔离夹具，未运行游戏。 |
| 资源与身份 | 已确认 | 新增 imagegen 四格 `Assets/Textures/AbyssSkillsV1.png`，目标 PNG 解码和包哈希检查；武器 DAE/调色 PNG、ID、GUID、持握 CSV、三连斩状态机保护检查通过，无新增 Hook 或网络包。 |
| 游戏内触屏、视野与性能 | 待验证 | 左右手、各分辨率在离线规则上检查；真实 Android 7723 及游戏画面未测。无法安全排布时隐藏技能，避免覆盖原生控件。 |
| 联机 | 待验证 | 单人/本地主机普通攻击新范围代码已构建，实际传播与动画需双端测；普通客户端普攻及三项新技能权威同步不支持。 |

## 2026-10-29 Builder Assistant v0.21.1 移除过度清障拦截

按用户要求删除903快捷放置新增的 `IsQuickClearSafe` 与六类地形白名单：不再读取邻近格，不再要求方块实体子系统存在，也不再按流体、方块实体或复杂方块类型预先拒绝。沙地、草地、植被和邻近建筑不再触发这条笼统提示。只检查实际计划位置的可读性与确认前后快照一致性；清障关闭时仍不覆盖非空气。覆盖仍需确认，实际写入继续交给原有 BuildPlanner/BuildTask、原生 ChangeCell 和 journal。

保留原有10000格/64轴/32批、区块等待、权限、撤销及失败回滚。原引擎对门等关联格的专项检查未修改。移除类型拦截不代表能完整恢复箱内物品、电路、掉落物或流体连锁等副作用；界面与文档已改为准确说明。蓝图材料、DATA和schema1/2/3支持范围不变，SCIE-Port无改动。

验证命令：`powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Build-NetMod.ps1`。Windows固定程序集Release、2082项离线检查、1909项目标静态API检查与包校验通过。包SHA-256：`CF10631DBA6D61202C38BB0BDE7286C1F5E4856EA5F0C1E32836F9A30732CBBE`。Android7723本次修正、清障与副作用仍待真机验证。建议在此前报错的沙地/草地下复测，确认邻近方块不再拦截，覆盖确认仍展示实际数量，902撤销仍可用。


## 2026-10-29 main 0.53.0：虚影瞬狩视听与动作

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| Windows x25.01.17 API 与打包 | 已确认 | 目标程序集 2.4.0.0、net472 Release 编译和资源校验；两个原创 `Assets/Audio/Abyss/Blink{Shift,Hunt}.wav` 经目标 Engine 解码、包内哈希比对。无新增网络包、ID 或 Hook。 |
| 单人与本地主机 | 待验证 | 移动与伤害规则不变；新增短时动作锁、线框残影、裂隙和弧光，实际触屏、动画、声音和性能未运行游戏验证。 |
| 普通客户端及 Android 7723 | 待验证 | 普通客户端技能同步不支持；未核验 7723 程序集或运行双端实测。 |

## 2026-10-29 main 0.52.0：终焉坍缩音效

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| Windows x25.01.17 音频接口与资源 | 已确认 | SCNET Windows 2.4.0.0、net472 Release 编译使用 `SubsystemAudio.PlaySound`；新增 `Assets/Audio/Abyss/Horizon{Wake,Rift,Collapse,Burst}.wav`，目标 Engine `SoundData.Load` 和包内哈希校验通过。 |
| 单人及本地主机音效和战斗 | 待验证 | 纯规则覆盖阶段一次触发、跳帧与静默；未运行游戏或听取实际音量。音频异常由呈现层捕获，不作为伤害条件。 |
| Android 7723 与普通客户端 | 待验证 | 未取得或验证 7723 程序集，真实设备与联机听感待测试；普通客户端的终焉技能同步仍不支持。 |

## 2026-10-29 main 0.50.0：星门目的地区块加载

星门单人/本地主机在目的地未加载时申请半径 32 的临时原生更新位置，等待最多 10 秒；仅在目标周边区块均有效且落点、碰撞及领地检查通过后移动。取消时同时处理排队中的添加和已应用的位置；成功后保留 3 秒，供原生玩家视角接管。现有已加载目的地仍可在私有 ABI 不匹配时使用；无法申请时安全拒绝。星门传送同时检查四圣兽动作锁。

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| Windows 固定 x25.01.17 API | 已确认 | 编译与原生隔离夹具验证 `TerrainUpdater.SetUpdateLocation`、`UpdateLocations` 和私有 `m_pendingLocations` 的排队/取消/外部冲突；无新增 Hook、网络包或方块 ID。 |
| 实际远距离加载与释放 | 待验证 | 隔离夹具未运行地形工作线程或游戏世界；Android 7723 重打包程序集、生成速度、切世界与内存表现必须实测。私有字段不符时主动加载安全拒绝。 |
| 普通客户端新技能 | 不支持 | 远程玩家位置权威纠偏、请求/状态及特效同步仍未实现；断界斩既有网络路径仍待实测。 |
| 设备与 V1 完整演出 | 待验证 | 单机/主机、Windows 游戏内和 Android 7723 未测试；三、四技能视觉与音效仍未完成。 |


## 2026-10-29 main 0.49.0：阿比斯技能开发预览整合

合入 `codex/abyss-v1` 的断界斩和四技能本地开发预览，保留主线紫曜巨镰 A3、四圣兽强化、全部已注册神器与独立分类。断界斩新增包 247；已有包 240–246、物品 952、GUID、持握参数和模型不变。复用主线天空 Hook，将阿比斯与妙尔尼尔、昆古尼尔天空合成；断界斩请求也检查四圣兽动作锁。新增星门存档字段和 XDB 上限/画质参数。

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| Windows 固定程序集、Release、包检查 | 已确认 | x25.01.17 / net472，环境、原生接口、A3 模型导入、资源/分类、离线测试和包校验通过。 |
| 单人、本地主机四技能预览 | 待验证 | 游戏内输入、星门存读档及传送、攻击、画面与性能未实测；视觉和音效尚不完整。 |
| 普通客户端新技能、远距离星门主动加载 | 不支持 | 尚缺权威位置纠偏、客户端状态同步和安全加载/释放；断界斩既有客户端协议仍待实际联机验证。 |
| Android 7723 / 完整 V1.0 | 待验证 | 7723 包程序集和设备尚未测试；本包是开发预览，并非 V1.0 完成版。 |


## 2026-10-29 SCIE-Port 0.48.0 四圣兽强化

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| 固定 Windows x25.01.17 API | 已确认 | 衣物磨损 4 位、SetClothes/OnSlotChange、AttackBody 与移动/跳跃计算经目标程序集检查及 Release 编译；无新 ID、包、Hook 或包布局。 |
| 规则和打包 | 已确认 | 四件耐久、伤害、跳跃、生命上限和分档修复运行离线断言；详见 SCIE-Port 测试记录。 |
| Windows 游戏内、Android 7723、单机/主机/普通客户端 | 待验证 | 实际攻击、技能触控、恢复同步、穿脱存读档和多 Mod 组合均需实测。 |


## 2026-10-29 Builder Assistant v0.21.0 蓝图管理与快捷放置

903 原生 Dialog 提供系统剪贴板导入、显式保存、文件列表、旋转、单次落点和确认。蓝图格式复用原解析器；导入只更新内存。放置清障设置独立，不更改 901/902/904 全局设置。默认开启仅覆盖计划写入格，遇非空气时确认；确认重规划并比对目标快照，每次写入前再次核验。仅接受简单地形白名单；目标或邻近流体、方块实体、复杂或未识别方块拒绝。此检查不构成完整的跨子系统副作用恢复保证。

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| 固定 Windows x25.01.17 API | 已确认 | ClipboardManager.ClipboardString、Dialog、TextBoxWidget、ScrollPanelWidget、SubsystemBlockEntities.GetBlockEntity 在 Windows 程序集反编译与 Release 编译确认；Survivalcraft.exe SHA-256 `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`。Windows 实现调用系统剪贴板，Android 的桥接不可由此推断。 |
| 离线构建、规划、撤销 | 已确认 | 复用 BuildPlanner/BuildTask/TransactionHistory；目标变化时停止并回滚测试；批次、数量、材料及旧 schema 回归随原有套件执行。 |
| Windows 游戏内及 Android 7723 | 待验证 | 903 使用、系统剪贴板权限与 JSON、中文文件名/软键盘、横竖屏滚动、返回键与窗口生命周期、目录保存与重启载入、覆盖确认、撤销及实际性能。 |
| 联机 | 待验证 | 客户端只读、房主施工和同步须双端实测。 |

实际命令：`powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Build-NetMod.ps1`；2077 项离线检查、1909 项静态 API 检查与包校验通过。包 SHA-256 `C7DE51318A2B7A84CA3BD7E96EBFC264024324E9796E5A5F11E1DD6179EE61D3`。

Android 7723 实测步骤（均待验证）：
1. 使用可丢弃单人世界安装此包，手持 903 打开和关闭窗口，检查横竖屏、滚动、返回键与重复打开。
2. 复制合法 JSON 到手机系统剪贴板，导入后确认尚未生成文件；输入中文名称并保存两次，刷新列表并确认自动编号，重启游戏后重新载入。
3. 测试非法 JSON、未知材料和 schema 1/2/3；确认失败不替换原蓝图。检查旋转及 904 工作台仍能读取同一当前蓝图。
4. 空地单次选点、含简单地形覆盖确认、取消确认、清障关闭拒绝、流体/方块实体附近拒绝；检查修改预览目标后不会覆盖，并用 902 验证撤销、取消和回滚。
5. 主机及客户端分别验证只读浏览和写入权限、区块等待、切换世界后状态释放、施工后存读档及同步。


## 2026-10-29 Builder Assistant v0.20.0 原生工作台配置窗口

904 使用入口打开独立 Builder Assistant 原生 Dialog；配置、生成和选点预览不写地形，确认时再次检查权限和规划。默认不覆盖，既有 10000 格、每批 32、单轴 64、撤销和回滚不变。导入蓝图只允许朝向。无新方块 ID、Hook、网络包或 JSON schema。改用持久随机数状态修复值类型复制：同种子稳定，不同种子可改变布局；因此旧版相同种子重新生成的布局可能不同，已导出的蓝图不变。

| 项目 | 状态 | 证据 / 限制 |
| --- | --- | --- |
| x25.01.17 Windows GUI 静态 API | 已确认 | 编译引用固定 Survivalcraft.exe，SHA-256 `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`；TextBoxWidget 获焦调用 Keyboard.ShowKeyboard，ScrollPanelWidget 支持垂直滚动；不能证明游戏中体验。 |
| 参数、预览、权限与回归 | 已确认 | 离线测试与目标静态 API 检查，确认时重新规划；不代表游戏运行。 |
| Windows 游戏窗口、Android 7723、联机 | 待验证 | 点击904、虚拟键盘、滚动、竖横屏触控、重复打开、返回键、切换世界、预览后障碍变化、施工撤销、存读档和房主/客户端同步均须实测。 |

实际命令：`powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Build-NetMod.ps1`，执行依赖检查、2072 项离线检查、1909 项目标静态 API 检查、Release 构建和包内容守卫。包 SHA-256 `858912BFE135A3AC68A49559FB2F4ABCB016CCC7FC5AB05316CE0DC1AFF49003`。测试世界应为可丢弃单人世界。


## 2026-10-29 main 0.47.0：阿比斯 V0.2 冲突解决与正式模型

SCIE-Port 在 main 0.46.0 上整合 port 阿比斯/吞噬之眼，主线版本统一为 0.47.0。
保留 main Builder Assistant 0.19.0 全部源码、家具 schema 3、精细 DATA 与蓝图支持范围；
独立遗迹工程保留合并输入，不纳入本次 SCIEPort 包和验证结论。
新增主线 Block 950/952，保留 949/951、全部既有衣物 ID、GUID 和网络包 240–246。
无新增 Hook/签名/包布局/modinfo 字段，只扩展既有 GuiUpdate/UpdateInput 的调用并更新版本描述。
目标三程序集固定哈希与 net472 环境检查已确认；A3 实际 Engine 导入为 1 bone / 32 meshes / 9,260 triangles。
完整构建和包指纹见 [SCIE-Port 测试记录](../SCIE-Port/docs/TEST-RESULTS.md)。
Android 7723、Windows 游戏内、联机和模型性能为待验证；阿比斯普通客户端战斗、吞噬之眼回收主线坦克不支持。

## 0.44.1 主线合并（2026-10-28）

将四圣兽V3独立装甲、常驻骨骼附件、网格图标及装备页人物预览修复合入 main 0.44.0；保留全知之眼、波塞冬、独立分类及主题背景。合并衣物块 DrawBlock 与 GetCategory，不改变衣物203/200–203、既有属性技能、碰撞及协议。历史0.42/0.43四圣兽候选版本号与同时期主线神器版本号曾重叠，最终统一为0.44.1。Android7723及联机由用户验收，仍待验证。


## 2026-10-28 SCIE-Port 0.44.0 独立分类与物品展示规范

SCIE-Port 所有现有/新增内容使用独立 `SCIEPort.*` Tab，神器/四圣兽主题背景统一管理，
新交付文件固定为“荒野探险家.netmod”及版本副本。包内 SCIEPort.dll/PackageName、
物品/衣物/网络 ID、GUID、存档格式和 Builder Assistant 实现均不改；未增加 Hook。
实际 ABI 为固定 Windows x25.01.17：AddCategory、LanguageControl.loadJson、GetCategory、
InventorySlotWidget.CenterColor/BevelColor，离线取证/编译已确认；Android/Windows 游戏内
分类、触屏和背景显示及多人本地 UI 待验证。详见 SCIE-Port/docs/INVENTORY-STANDARD.md。

## 2026-10-28 SCIE-Port 0.43.0 海神三叉戟·波塞冬 V1

仅 SCIE-Port 新增原创神器/模型/贴图/潮汐技能与独立网络包：Block 951、Package 246，
保持 Builder Assistant 实现、版本和蓝图支持范围不变。固定 Windows x25.01.17 ABI、
真实 Engine 导入及 net472 Release/离线检查已确认；Windows 游戏内、Android 7723、
多人同步待验证。复用现有 GuiUpdate/OnCreatureInjure Hook，方法签名不变，包 246 独立
新增，不修改既有网络包。详见 [SCIE-Port 记录](../SCIE-Port/docs/POSEIDON.md)。

## 2026-10-28 Builder Assistant v0.19.0 主线整合家具模板

将 port 分支家具提交 `69db2ff` 的功能移植到 main v0.18.0，版本统一为 0.19.0。
保留主线精细 DATA、颜色、梯子/火把、引擎关联格和依附施工顺序；家具仅使用结构块降级，
原生 FurnitureBlock 后端不支持。schema 1/2 保留，有家具时使用 schema 3。
只修改 Builder Assistant 及对应测试/文档，SCIE-Port 保持主线版本。
Android 7723、Windows 完整游戏及多人同步仍待验证。
最终主线构建、测试和包指纹记录在 docs/FURNITURE-TEMPLATES.md 的主线整合记录。

## 2026-10-28：Builder Assistant v0.18.0 精细建筑DATA与依附施工

仅适用于Builder Assistant，保留下面的0.16/0.17和其他工程历史结论。Windows公开x25.01.17三个程序集SHA-256与既有记录一致；版本2.4.0.0、目标net472、API1.42。Hook签名/包布局/modinfo字段集合未变，仅元数据版本/描述更新。

| 项目 | 状态 | 证据/限制 |
|---|---|---|
| 类型与DATA | 已确认 | 63类型；新增木梯/铁梯/火把；九种PaintedCube和楼梯/半砖/栅栏16色、合法楼梯角形、原木Y/Z/X；659离线检查及1909目标真实静态API检查通过 |
| schema1/2 | 已确认 | 旧格式读取、既有DATA含义保留；现有d足够，无schema3；新状态需新Mod |
| 事务与限制 | 已确认 | 梯子/火把依赖排序、执行再验/按批后验；同步门上半格写前快照并计入10000/32/64；回滚/撤销分批且失败停止；4419格139批建造及139批撤销通过 |
| 原生异步/跨子系统完整撤销 | 不支持 | 外部邻格、电路、掉落物、天气/生长队列不属于完整日志；楼梯/栅栏/门不宣称一般环境完整terrain恢复 |
| 活板门/栅栏门/地毯/藤蔓 | 不支持 | 已取证DATA/行为，原生电路或天气/延迟生长事务缺口，未加入白名单 |
| Release与netmod | 已确认 | net472编译与包守卫通过，XDB7/7；包SHA-256 `4067C69A35B8E36D01909D8EE3C974C829EC607D47445C5574FFC80084C4FFF6`，2382263字节；无专有程序集，原资源/独立工程未修改 |
| Windows游戏运行/Android7723/联机 | 待验证 | 未启动完整游戏或实机；7723重打包哈希、触屏/分辨率、渲染、原生事件、存读档、同步不得继承静态结论 |

精确位布局、实际命令/结果、每类型能力、事务范围和家具准入条件见 [开发报告](BUILDER-DETAIL-STATES-0.18.0.md)、[方块参考](blueprint-block-reference.md)、[机器矩阵](blueprint-block-capabilities.json) 和 [165类型审计](blueprint-block-audit-x25.01.17.md)。

## 2026-10-28 SCIE-Port 0.42.0 主线合入全知之眼

在 main 0.41.0 基线 `a856ced` 上整合全知之眼提交 `896469b`，统一版本 0.42.0，
保留现有四圣兽、武器、载具与品牌契约。ID 949 经主线完整占用和原生常量重查；
复用现有 `GuiUpdate` 注册，将 Eye.Tick 加入原有 HUD 更新序列。新模块只读、无新
网络包，Builder Assistant 源码及能力集合未改。Release/完整检查见 SCIE-Port 测试记录；
Android 7723 与联机依然待验证。

## 2026-10-28 SCIE-Port 0.43.1 装备页人物预览

修复0.43.0只覆盖世界模型Hook、未覆盖独立ClothingWidget/PlayerModelWidget UI人物的问题。沿用GuiUpdate接入外层ModelWidget绘制扩展，保留原生旋转和缩放，复用同一四件网格缓存；仅显示层改动，没有新增方块/ID或Builder Assistant能力、属性、碰撞和协议变化。目标WindowsABI/编译已确认，Android官方APK确认控件链路相同，7723显示/交互待用户验收。

## 2026-10-28 SCIE-Port 0.43.0 四圣兽V3整套

四件原生衣物200–203新增各自独立低多边形网格图标和持续Head/Body/左右Leg附件；真实目标引擎导入、男女骨骼矩阵/静态净空与Release构建已确认，Android及联机统一由用户实测，待验证。仅SCIE-Port增加模型/共享纹理与现有Hook绘制接入，未改Builder Assistant、蓝图方块能力、衣物ID、属性技能、碰撞、GUID或包240–245。资源布局与新增设置见SCIE-Port/docs/COMPATIBILITY.md及FOUR-SAINTS-V3-FULL-ARMOR-AUDIT.md。
## 2026-10-27 SCIE-Port 0.40.6 四圣兽衣物补注册

`.clo` 合并在 x25.01.17 中是弱契约（单文件异常只记日志后继续），整份被丢弃时四件衣物不会注册，创造栏与世界内均不可见。0.40.6 在 `BlocksInitalized` 按 200～203 补注册缺失项，已存在则跳过（不覆盖 .clo），逐件 try/catch 并对贴图失败做回退与日志。衣物数据号、Layer、能力数值与存档结构未改。Four Saints 29、Gungnir 306 及全部既有套件、17 XDB、net472 Release 与 108 条目包通过；包 3,500,765 bytes，SHA-256 `EF58D05EC73587EE1E45A8EE8896C88DC2B9C86EC91CFBE53FF7C877ABADD909`。Builder Assistant 未变化。

## 2026-10-27 SCIE-Port 0.40.5 四圣兽穿戴显示 / 昆古尼尔图标与投掷准心

x25.01.17 `ComponentClothing.CanWearClothing` 要求新衣物 `Layer` 严格大于当前槽最后一件；玄武铠/白虎胫甲的 Layer 4 与朱雀靴的 Layer 1 会被常见同层上衣、裤子、鞋拒绝，而空头部槽仍接受青龙冠。四件神装现统一为最外层 Layer 10；方块 203、衣物 200–203、纹理、属性、包 245 与存档值不变。昆古尼尔仍直接采样 `PlayerInput.Aim` 以保留连续投掷可靠性，同时补回原生投掷物每帧使用的 `ComponentAimingSights.ShowAimingSights`，恢复辅助瞄准准心；两个技能徽记移除名称铭牌与文字，保留冷却、就绪和能量反馈。真实 x25.01.17 环境检查、Gungnir 306 项、Four Saints 29 项、全部既有套件、17 XDB、net472 Release 与 108 条目包通过，SHA-256 `78ED809C55782309FC6D5C0192E57F02A43E20685AF45DAABEA0A347AFEEBE51`。Android/7723 实际穿戴、触屏准心、连续投掷和双机仍为`待验证`。Builder Assistant 方块能力未变化，`blueprint-block-reference.md` 已同步审计。

## 2026-10-27 SCIE-Port 0.40.4 四圣兽稀疏衣物修复

x25.01.17 原生衣物只占 0–37，四圣兽已发布衣物数据 200–203 会留下 38–199 的 null 槽；原生 `ClothingBlock.GetCreativeValues()` 在过滤 null 前读取 `DisplayIndex`，触发空引用并中断方块初始化。SCIE-Port 现在以同名、同 ID 203 的兼容子类仅替换创造栏枚举顺序，先过滤 null 再稳定排序；203/200–203、包 245、属性和存档值均不变。交叉二分与 Windows x25.01.17 启动冒烟已确认修复，全部测试、17 XDB、net472 Release 与 108 条目包通过，SHA-256 `89A68B89BE3EF5A8ABA56BE57696187406BE180ABF8D2F0AD1EC3557554AC441`。Android/7723 新包进世界与 Cenozoic ERA 并装仍待验证。Builder Assistant 方块能力未变化，`blueprint-block-reference.md` 无需修改。

## 2026-10-27 SCIE-Port 0.40.3 品牌打包契约

游戏内显示名固定「荒野探险家」（Wilderness Explorer，作者 zyan）；`SCIE-Port` 仅作工作区目录名与内部标识，`PackageName`/`AssemblyName`/`RootNamespace` 恒为 `SCIEPort`。规则落在 `SCIE-Port/docs/PACKAGING-RULES.md` 与 `AGENTS.md`，并由 `Build-NetMod.ps1` 在打包前后各校验一次（显示名、作者、内部标识、版本一致性、简介中英名、署名文件、CSV 名称后缀）。方块索引、衣物数据 200–203、GUID 与网络包 240–245 未改动，存档与联机兼容。构建守卫首次运行即发现 `Watercraft.csv` 四个显示名带「（授权移植预览）」后缀，已移除（按索引存档，不影响兼容）。包 3,498,377 bytes / 108 entries，SHA-256 `73BC0D92D8E162782D1750B562FF3DB8F21A8538CA6EE3303B1EF08DD97346D3`。Builder Assistant 未变化。

## 2026-10-27 SCIE-Port 0.40.2 诊断版（关闭自然生物刷新）

为定位「世界卡在加载界面」，暂时关闭自然生物刷新（`NaturalSpawnEnabled = false`）——它是唯一在区块生成期间运行的 Mod 代码且为待验证功能。ID 审计结论：方块索引 903–948、995–1000 共 51 个与 CSV 一一对应，衣物数据 200–203 高于原版上限 37，XDB GUID 复用均为既有共享模板，CSV 的 DisplayOrder 908/909 重复只影响创造栏排序，不存在 ID 冲突。其余功能与数值未改。Ecology 53、Gungnir 307 及全部既有套件、17 XDB、net472 Release 与 108 条目包通过；包 3,498,409 bytes，SHA-256 `84E1254BD385B9C78F107AF22BD45E1C45F1A76D7F14BFE2D19F98D58FE01B27`。Builder Assistant 未变化。

## 2026-10-27 SCIE-Port 0.40.1 自然生物刷新越界修复

`Game.Random.Int(min, max)` 为闭区间，`Int(0, 16)` 约有 1/17 概率返回 16，而区块数组索引为 `y + x * 256 + z * 256 * 16` 与 `x + z * 16`，会读到数组外并抛 `IndexOutOfRangeException`；该路径仅在新区块内容生成时执行，因此表现为新世界卡在加载、旧存档正常。生成概率同时误用 `Int(0, 100)`，与 `ChanceMet` 的 0..99 域不符。现统一改用 `EcologyRules.LastChunkCellIndex`(15) 与 `LastChanceRoll`(99)，所有区块读取先 clamp + 上下界检查，区块钩子只入队、实体在 `SubsystemUpdate` 中等区块达到 `InvalidLight` 后生成（每帧最多 2 只、队列 32、连续 5 次异常自动禁用）。生物模板、概率、上限、方块 ID 与网络包未改。Ecology 53 项、Gungnir 307 项及全部既有套件、17 XDB、net472 Release 与 108 条目包通过；包 3,498,461 bytes，SHA-256 `3C4C4A721007F2B97C33D6CE2AE8DE761E4B5719A630D7DCCBED192D25833784`。Android 7723 与双机仍待验证。Builder Assistant 方块能力未变化，`blueprint-block-reference.md` 无需修改。

## 2026-10-27 SCIE-Port 0.40.0 昆古尼尔技能名铭牌 / 投枪可靠性 / 天降巨枪

两个技能名改为刻在徽记内部 21 逻辑单位的铭牌带（`GungnirHudLayout.NameBandHeight`），徽记 `Visual` 恢复为 `size × size`，既有 1280×720 / 1920×1080 / 1.25× / 1.5× 布局、左手镜像与原生避让结果全部不变，名称不再可能被 DPI、安全区或宽快捷栏挤出可视区。投枪不再依赖 x25.01.17 `OnAim` 通路（该通路每次完成后需 1.4 秒重新武装，且 `InProgress` 返回 true 会置 `m_isAimBlocked`，是「投几次后无法投掷」的根因）：改为 `Update` 直接采样 `PlayerInput.Aim` 自建蓄力时钟、`OnAim` 空实现、`Launch` 取消相位门（飞行中再次投掷=召回旧枪），并新增 3.2 秒飞行租约看门狗与 0.15 秒最短蓄力。永恒裁决改为裂穹—40 格高空显形—俯冲—落地巨枪—消散的演出，时间轴纯函数化，1.4 秒伤害时点与 9 秒生命周期未改。方块 ID 948、包 244/245 字段与序列化、伤害/半径/冷却/移速攻速/飞行速度全部未改。Gungnir 307 项、Stormhammer 671 项及全部既有离线套件、17 XDB、net472 Release 与 108 条目包已确认；包 3,497,393 bytes，SHA-256 `1F7EAE1C5EB91D4D6F82302A748E81906313D836FC984C0C821910587787A0E1`。Android 7723 铭牌可读性、连续投掷手感、巨枪帧率与双机联机仍待验证。Builder Assistant 方块能力未变化，`blueprint-block-reference.md` 无需修改。

## 2026-10-27 SCIE-Port 0.39.0 四圣兽神装 V2 外观

四件衣物保持原生 ClothingBlock 203、数据200～203、全部属性数值与包245字节布局，按目标引擎真实 64×64 全幅 UV/PointClamp 合成路径重绘为青龙、玄武、白虎、朱雀独立像素甲。新增四符纹透明图集及 `OnModelRendererDrawExtra` 骨骼跟随反馈；白虎/朱雀复用现有快照，青龙/玄武瞬时事件只在权威结算端可精确触发。低/中/高预算为5/9/12符纹，32/48米裁剪。资源可复现、28项四圣兽测试、全部既有套件、17 XDB、net472 Release与108条目包已确认；包3,496,154字节，SHA-256 `66C7064C0E7759B7722DD3DF4E29EB73F3A80ED171CCE5288BED14C1E74241A9`。Windows游戏画面、Android 7723、多姿态正背侧、性能和双机仍待验证；未交付未经运行验证的立体挂件。Builder Assistant 方块能力未变化，`blueprint-block-reference.md` 无需修改。

## 2026-10-27 SCIE-Port 0.38.2 昆古尼尔物品格配色

昆古尼尔背包与快捷栏专用皮肤由偏绿中心改为黑曜石深灰（呼吸中点约 `#252830`），边框改为古金（中点约 `#C99D55`），并显著收窄颜色波动；妙尔尼尔蓝紫分支、原生槽位结构以及颜色缓存/恢复/世界清理逻辑未改。固定 x25.01.17 环境 ABI、Gungnir 150 项、Stormhammer 671 项、全部既有离线套件、17 XDB、net472 Release 与 107 条目包已确认；包 SHA-256 `2F7FE982607FFB76238374DB309E9DE309FB7A3E8BE2201C3D6D2104DA92CF3E`。Android 7723 真机背包/快捷栏视觉与切换恢复仍待验证。Builder Assistant 方块能力未变化，`blueprint-block-reference.md` 无需修改。

## 2026-10-27 SCIE-Port 0.38.1 四圣兽 V1.1

从固定哈希的 x25.01.17 `ComponentVitalStats.UpdateTemperature` 确认严寒直接伤害均调用 `ComponentHealth.Injure`，原因为 `ComponentVitalStats.fName` 索引 25/26；玄武铠现通过既有服务端权威 Hook 精确免疫这两类伤害。过热索引35、流感 `ComponentFlu.fName,4`、体温/湿度/天气均不修改。衣物块203、数据200～203及包245协议不变。Windows ABI、25条规则/布局、17 XDB、net472 Release 与107条目包已确认；Android 7723 和双机仍待验证。Builder Assistant 方块能力未变化，`blueprint-block-reference.md` 无需修改。

## 2026-10-27 SCIE-Port 0.38.0 四圣兽神装

新增原生衣物块 203 的数据号 200～203、独立 FourSaints 子系统和权威包 245。Windows x25.01.17 程序集已确认 `ComponentHealth` 的 1.0=10 显示点换算、伤害前 Hook、衣物槽/防护/耐久接口、输入及火焰接口；17 XDB、net472 Release、离线规则/布局与 `.netmod` 内容已确认。Android 7723 的衣物渲染、触屏、多伤害路径与主机/客户端同步均待验证。Builder Assistant 方块能力未变化，故 `docs/blueprint-block-reference.md` 无需修改。


## 2026-10-27 SCIE-Port 0.37.0 双神器操作与强化

已按目标 x25.01.17 的真实瞄准返回契约修复昆古尼尔长按自动取消，包 244 不变；新增昆古尼尔暗青/古金物品栏皮肤与延迟 0.4 秒的金色神圣二段数字，神佑/裁决冷却为 8/50 秒。真妙尔尼尔装备增益为地面移速 +20%、近战攻速 +10%，换装/死亡/骑乘/创造飞行/退出世界均撤销移动增量。Gungnir 150、Stormhammer 671、其余既有套件、16 XDB、net472 Release 与 100 条目包通过；SHA-256 `A99251BCC465BED727EE8D4E53AA4DAA076AED5FE47953088DE58A05A412D494`。Android 7723 与双机联机待验证；Builder Assistant 方块能力未变化，因此 `blueprint-block-reference.md` 无需修改。

## 2026-10-27 SCIE-Port 0.35.0 昆古尼尔 V5.2

SCIE-Port 新增九秒暗青/古金天穹审判、四阶段巨枪演出及与妙尔尼尔雷暴的显式天空/雾色混合；没有写天气、时间、地形或新增伤害。包 244 布局不变，利用现有字段补全权威长按投枪开始/完成/取消，HUD 删除矩形框。Gungnir 146、Stormhammer 667 及全部既有离线套件、资源、16 XDB、net472 Release 通过；包 3,468,275 bytes / 100 entries，SHA-256 `F82C8F4309BD412FB6A0866B35ED72346ECABE293FFCEA2BD12CAE1A95B20A94`，版本 0.35.0。Android 7723、真机视觉/触控/性能和双机联机仍为待验证。详见 [V5.2 审查记录](../SCIE-Port/docs/GUNGNIR-V5.2-SKY-JUDGMENT.md)。

## 2026-10-27 SCIE-Port 0.34.0 主线合并复验

SCIE-Port 主线已同时包含昆古尼尔 V5.1/V5.1b、妙尔尼尔 V6/展示反馈，以及合并分支历史中的便携堡垒美术更新。固定 x25.01.17 环境下，Gungnir 130、Stormhammer 667、Portable Fortress 319 项及其余既有离线套件通过，16 XDB 通过，net472 Release 0 warning / 0 error。合并包 3,465,578 bytes / 100 entries，SHA-256 `40C79967AE3FEEFF3785F4036BC934F53030BA88A8FB006E582AA944A9C70969`，modinfo/AssemblyVersion 为 `0.34.0`/`0.34.0.0`。Android 7723 与双机联机仍为待验证。

## 2026-10-27 SCIE-Port 0.34.0 昆古尼尔 V5.1/V5.1b

本记录仅属于 SCIE-Port。0.34.0 保留 0.33.0 的目标原生 Look 相对布局，增强青金/白金按钮状态，并分离投枪去程与回程视觉、增加枪体能量脊/分段符文及固定池命中/折返提示。ID948、包244/字段、数值、投枪运动、Stormhammer 与 Builder Assistant 均未改。130 项规则/布局、真实资源/模型、16 XDB、net472 Release 和 99 条目包已确认；包 SHA-256 `CE23FA8C6933E1953D60DF7BD3009BFF157E6A76389E76533A9E7620B141B447`。Android 7723、多点触控、截图、性能和双机联机仍为待验证。详见 [V5.1 审查记录](../SCIE-Port/docs/GUNGNIR-V5.1-AUDIT.md)。

## 2026-10-27 SCIE-Port 0.33.0 昆古尼尔 HUD / 特效重构

本记录仅属于 SCIE-Port。已从固定 x25.01.17 Windows 程序集与真实 `GameWidget.xml` 取证 Look/Move/快捷栏控件和 Widget 坐标变换；新增 Look 锚定两技能 HUD、透明八字形符文图集与 `TexturedBatch3D` 双层演出。ID948、包244、Hook、协议、数值与 Builder Assistant 能力未改变。105 项离线规则/布局、资源/模型、16 XDB、net472 Release 和 99 条目 `.netmod` 已确认；Android 7723、真机多点触控/截图/帧率及双机联机仍为待验证。详见 [SCIE-Port 审查记录](../SCIE-Port/docs/GUNGNIR-HUD-VFX-0.33-AUDIT.md)。

## 2026-10-27 SCIE-Port 昆古尼尔 V4 开发候选

本记录仅属于SCIE-Port。新增独立非放置物品ID948、网络包244、SCIEPortGungnir子系统；现有Hook签名不变。已确认固定Windows ABI、net472 Release编译、模型导入与`.netmod`包内容；Android/联机待验证。严格远程玩家运动物理权威当前不支持。按项目所有者明确要求，本次构建不运行仓库中缺失的Stormhammer测试工程。见[审查与缺口](../SCIE-Port/docs/GUNGNIR-V4-AUDIT.md)。Builder Assistant能力未改变。

## 2026-10-26：Builder Assistant v0.17.0 Portable Fortress Mk.I 白模

| 项目 | 状态 | 证据/限制 |
|---|---|---|
| DAE 结构 | 已确认 | Y_UP、单位 1、单根节点/静态骨骼、11 网格、1116 三角面、0/1/2 交错索引 |
| x25.01.17 Windows 引擎导入 | 已确认 | `Engine.Media.ModelData.Load(Stream)` 实际返回 1 bone / 11 meshes |
| 11 × 13 × 9 精确包围盒及真实洞口 | 已确认 | X[-5.5,5.5]、Y[0,9]、Z[-6.5,6.5]；门窗、楼梯井、屋顶舱口未封板 |
| `.netmod` 资源打包 | 已确认 | Release 构建包含 `Assets/Models/PortableFortress_Whitebox.dae`；SHA-256 `5D89A3DF7D1A87FAC85AAB766B1C8D983B5D26609519497C2565E25052EECF8F` |
| Windows 游戏内渲染/通行 | 待验证 | 本轮不接部署实体；模型网格不提供碰撞 |
| 透明玻璃、48 格储物、供暖、自由摆放 | 待验证 | 仅完成真实 API 边界与实现方案，不伪装完成功能 |
| Android 7723 / 多人 | 待验证 | 未进行真机或双设备测试；7723 重打包程序集仍须重新比对 |

详细证据与测试命令见 `docs/portable-fortress/MODEL-AUDIT.md`。本里程碑只冻结正式模型所需的主体几何与技术边界，不表示堡垒已可部署。

## 2026-10-22：Builder Assistant v0.16.0 方块能力第一阶段

本轮以公开的 SCNET x25.01.17 Windows 包为取证对象。程序集/内容证据与 Android 结论严格分开：

| 证据层 | 结果 | 状态 |
| --- | --- | --- |
| `Survivalcraft.exe` SHA-256 | `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD` | 已确认（公开 Windows 包） |
| `Engine.dll` SHA-256 | `98F2035B98129259567E39ECAC46638226B46A842D3062D83AA934716E770694` | 已确认（公开 Windows 包） |
| `EntitySystem.dll` SHA-256 | `7A87E6435DBC81652D610D26934BBD7594314C3D4A7DD7C765DF4F5BB67ED19C` | 已确认（公开 Windows 包） |
| 实际 `Block` 具体类型 / `BlocksData.IsPlaceable=TRUE` | 258 / 165 | 已确认（程序集 + 同包 `Content.scpak`） |
| 第一阶段能力目录 | 60 种；原 39 种保持，新增 21 种安全静态/竖直原木/门 | 离线已确认；Android 待验证 |
| schemaVersion 1/2 | 继续读取；未引入破坏性格式变化 | 离线已确认 |
| 7723 Android 渠道包程序集哈希、渲染、放置、存读档、撤销、联机同步 | 尚未执行 | 待验证 |

完整的 165 项清单、六组件审计和后续路线见 `docs/blueprint-block-audit-x25.01.17.md`。运行时结构改为“能力元数据 → 实际 `BlocksManager` 注册表 → 按族严格编解码”：材料键与 `materials[].block` 冲突、cell 的 `f` 与真实方块族冲突、非法 DATA、颜色/横向原木等 schema 1/2 无法无损表示的状态均明确拒绝，不再掩码或静默降级。楼梯只剥离已经程序集验证为邻接派生的 corner 位。

安全机制未改变：每事务 10000、每批 32、每轴 64、主线程写入、区块就绪检查、取消、写入前捕获撤销、失败回滚和 `WorkType.Client` 权限拒绝均沿用。容器/方块实体、电路、流体及动态世界状态未开放；它们分别需要实体子系统快照、电路队列/拓扑恢复、流体行为与级联恢复等跨子系统事务能力，不能只保存 terrain value。

## 2026-10-29 port 0.16.1 / 阿比斯V0.1.1

修正外向持镰、移除碎片长串，增加暗钢倒角方向高光与双面黑心紫光核心；修复UpdateInput Hook早于触屏输入导致长按失效，改为Input+1采样并显示蓄力百分比。952/949–951、战斗数值和权限不变，Android新包实效待用户复测。细节见ABYSS-REAPER.md与TEST-RESULTS.md。

## 2026-10-28 Builder Assistant v0.16.0 家具模板 / schema 3

仅更新 Builder Assistant，不修改当前分支 SCIE-Port 0.15.0 的版本、源码或结论。
目标 Windows 程序集位于本机 `E:\SCNET\SCNETx25.01.17`，版本 2.4.0.0、net472，
三个 SHA-256 均与下文登记值一致；不将该结论继承到 Android 7723 重打包客户端。

| 能力/环境 | 状态 | 证据与限制 |
| --- | --- | --- |
| Windows 家具 ABI | 已确认 | 对固定哈希 Survivalcraft.exe 反编译三类及 ReflectionOnly 签名检查；FurnitureBlock=227，DATA 引用世界 FurnitureDesign，设计表需独立持久化/GC，可能带设计链/电路状态。 |
| 原生铁锤家具后端 | 不支持 | 本版本不注册或放置 FurnitureDesign，不输出 227 或复用其他世界 designIndex；原生事务保活、保存和网络机制待另行实现取证。 |
| 家具模板降级后端 | 已确认 | 十模板、schema 3、元数据保留、四向/镜像、联合净空/冲突/总限额检查、结构先建、家具后建，共用 BuildTask。仅离线结果，不代表游戏运行。 |
| 旧 cells 蓝图回归 | 已确认 | schema 1/2 解码保留，纯 cells 导出继续为 2，既有生成器/树屋/施工回归与新增家具测试共 1866/1866 检查通过。 |
| net472 Release / .netmod | 已确认 | 真实游戏引用构建成功，0 警告/0 错误；入口/资源/类名唯一性/XDB 合并/无专有 DLL 守卫通过。 |
| Windows 完整游戏运行 | 待验证 | 本轮未启动游戏进程。 |
| Android 7723 家具模板 | 待验证 | 渠道程序集指纹、安装/触屏提示、导入/旋转、施工帧耗时、取消/撤销、保存重载与视觉效果待实机记录。 |
| 联机房主/普通客户端 | 待验证 | 保留既有主机权威与 Client 禁写闸；房主施工/撤销同步、远端显示未做双端实测。 |

本轮无新 Hook、加载器入口、modinfo 字段、包布局、Block ID、CSV、XDB、GUID 或网络包。
modinfo 仅版本升为 0.16.0 并更新描述，目标框架保持 net472。
每批仍 32，单事务结构+家具合计≤10000，单轴≤64，连续零进度停等≤240。
家具完整包围盒排斥结构与其他家具，门的隐式上半格也计入；盒内空隙不产生清除写入。
书架以砖块表示书，柜/床/椅无储物/睡眠/坐下功能，灯架不发光。

实际执行：`powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Test-FurnitureAbi.ps1`，
以及 `scripts/Build-NetMod.ps1`（自动执行 `Test-Environment.ps1`、`Test-Logic.ps1`，
再运行 SDK MSBuild `/restore /t:Build /p:Configuration=Release` 与包校验）。
最终产物 `artifacts/BuilderAssistant.netmod`，2,384,670 字节，SHA-256
`F83EAD86F80AF41FA2FECA0E3E6B23BD6C2E75C03C52BF130CC05939E4CCD64F`。
详细机制与真机步骤见 `docs/FURNITURE-TEMPLATES.md`；可导入的 286 格十模板示例见
`docs/examples/bookhouse-furniture-v3.json`；AI 权威清单已同步为 v0.16.0。

## 2026-10-28 SCIE-Port 0.15.0 吞噬之眼 V1（port 分支）

仅适用于 `port/scnet-x25.01.17`，不替代 main 0.42.0 的版本/测试记录。
新增独立 Block ID 950（原生 260 常量及本分支全部 ID 重查无重复），只注册
`SubsystemDevouringEye` 的标准 CSV/XDB，复用现有 `GuiUpdate(ComponentGui)` 主线程 Hook，
新增已核验 `UpdateInput(ComponentInput,WidgetInput)` Hook，把本物品普通 Hit/Dig 转为确认使用。
核实目标程序集原生领地 API、`Project.RemoveEntity(entity,false)`、ProjectNet 移除事件网络
广播/EntityMaps 清理、SubsystemSpawn 移除登记、`Project.Save`、背包 AddNetSlotItems/
RemoveNetSlotItems、`Terrain.ChangeCell` 及同步 SaveProject API。回收仅由 Local 主玩家 /
Server 本地管理员执行，Client 只识别。V1 没有自定义网络包或批量操作。
实际 Engine 导入为 1 bone / 27 meshes / 816 triangles；映射/事务故障测试与原生 API
隔离测试已确认。Windows 完整游戏、Android 7723、坦克正常退出重进和多人仍待验证。
待处理崩溃日志导致回收锁定，不能宣称已实现自动崩溃恢复或 V1.2 撤销。

## 2026-10-28 SCIE-Port 0.14.0 全知之眼 V0.1

本记录仅对应 `port/scnet-x25.01.17` 分支：新增只读神器 ID 949、原创单根骨骼观星仪
模型及“万象解析”环境/方块面板、“全知视界”本地玩家 HUD。通过目标 Windows
x25.01.17 固定哈希/ABI检查，真实 Engine 导入为 1 bone / 25 meshes / 784 triangles。
新增 `GuiUpdate(ComponentGui)` Hook，使用已验证 Widget/Dialog API 与按世界释放的
子系统，无地形/实体写入或网络包。环境数据来自真实 Terrain 柱温湿度等级（0–15），
不使用现实单位。Release、27 组布局场景、现有规则、7 XDB 和包检查已确认；
Windows 游戏画面、Android 7723 与联机均待验证。Builder Assistant 实现未修改。
见 `SCIE-Port/docs/OMNISCIENT-EYE.md`。

公开证据：

- [SCNET x25.01.17 发布页](https://github.com/survivalcraft-net/survivalcraft-net/releases/tag/x25.01.17)
- [GitHub Release API 元数据](https://api.github.com/repos/survivalcraft-net/survivalcraft-net/releases/tags/x25.01.17)（列出 Windows ZIP、Android APK、大小与 SHA-256）

状态定义：

- **已确认**：已从目标程序集或实际运行测试得到证据。
- **待验证**：有线索或已编译，但尚无目标 Android 客户端实测。
- **不支持**：加载机制不同，当前工程明确不产出对应格式。

## 运行环境矩阵

| 环境 | 包格式/目录 | 编译 | 加载 | 功能 | 证据与备注 |
| --- | --- | --- | --- | --- | --- |
| SCNET x25.01.17 Windows 公开包 | `.netmod` / `NetMods` | 已确认 | 待运行验证 | 仅加载日志 | 本地程序集检查与 Release 构建通过 |
| SCNET x25.01.17 Android 公开 APK | `.netmod` / 待设备确认 | 待验证 | 待验证 | 待验证 | 发布页确认有同标签 APK，但尚未提取/比对程序集 |
| SCNET x25.01.17 Android 7723 包 | `.netmod` / `NetMods` | Windows 引用构建已确认 | **已确认（最小 Mod）** | 仅初始化日志 | 2026-10-16 用户实机确认安装和加载；渠道程序集哈希仍待比对 |
| 其他 SCNET 2.4 版本 | `.netmod` | 待验证 | 待验证 | 待验证 | 不凭 `2.4` 主版本号推断兼容 |
| SCAPI 1.x | `.scmod` / `Mods` | 不支持 | 不支持 | 不支持 | 当前项目不构建 SCAPI 产物 |
| 官方原版 Survivalcraft | 无已确认加载器 | 不支持 | 不支持 | 不支持 | 未确认存在 SCNET ModLoader |

## x25.01.17 已验证 ABI

检查来源：本机 `D:\SCNET`，来自公开 x25.01.17 Windows 发布包。

| 项目 | 结论 | 状态 |
| --- | --- | --- |
| `Survivalcraft.exe` 程序集版本 | `2.4.0.0` | 已确认 |
| TargetFrameworkAttribute | `.NETFramework,Version=v4.7.2` | 已确认 |
| SCNET 内部 API 版本字符串 | `1.42` | 已确认（程序集字符串与日志模板） |
| SCNET 版本字符串 | `2.4.10.6` | 已确认（程序集字符串） |
| Mod 入口基类 | `Game.ModLoader` | 已确认 |
| 初始化入口 | `public virtual void __ModInitialize()` | 已确认 |
| 管理器 | 全局命名空间 `ModsManager` | 已确认 |
| Hook 注册 | `ModsManager.RegisterHook(string, Game.ModLoader)` | 已确认 |
| Mod 实体 | `Game.ModEntity` | 已确认 |
| 元数据类型 | `Game.ModInfo`，`Dependencies` 为 `List<string>` | 已确认 |
| 日志接口 | `Engine.Log.Information(string)` 等 | 已确认 |
| 目标目录 | Windows 包内 `NetMods` | 已确认 |
| 包结构 | ZIP 容器，根目录包含 `modinfo.json` 与 Mod DLL | 待 Android 实机验证 |
| 原生船组件 | `BoatBlock`、`ComponentBoat`、`ComponentMount`、`ComponentRider` | 已确认 |
| 原生触屏船控制 | `ComponentInput.PlayerInput.Move` -> `ComponentBoat.MoveOrder/TurnOrder` | 已确认 |
| GUI 更新 Hook | `GuiUpdate(ComponentGui)` / `ModsManager.RegisterHook("GuiUpdate", ...)` | 已确认 |
| 骑乘网络包 | `Game.NetWork.Packages.ComponentMountPackage` | 已确认存在；自定义载具行为待验证 |
| 骑乘包座位信息 | 仅 Rider 实体 ID、Mount 实体 ID 和 Mount/Dismount/Request 类型；无座位号，原生双座不支持 | 已确认 |
| Mount 乘员模型 | `ComponentMount.Rider` 返回船体第一个 Rider 子 Body；`ComponentRider.Mount` 从直接父 Body 实体取 Mount | 已确认 |
| 骑乘船体同步 | `ComponentPlayerPackage.BodyUpdate` 在骑乘时同步骑手的直接父 Body；`ComponentBody` 使用 `ChildBodies[0]` 参与权威判定；双座冲突待重写/实测 | 已确认 |
| 快艇 ABI 自动检查 | `scripts/Test-SpeedboatAbi.ps1` 验证 Boat/Mount/Rider/Body/生成与网络包公开签名；限上述 Windows 程序集 | 已确认 |
| 自定义方块注册 | Mod DLL 内 `Block` 子类 + 公开静态 `Index` | 已确认（反编译）；v0.3 Android 待验证 |
| 方块数据合并 | `.netmod` 内任意 `.csv` 由 `BlocksManager.LoadBlocksData` 读取 | 已确认（反编译）；v0.3 Android 待验证 |
| 实体数据库合并 | `.netmod` 内任意 `.xdb` 由 `ModsManager.CombineDataBase` 按 GUID 合并 | 已确认（反编译）；v0.3 Android 待验证 |
| Mod 资源加载 | `Assets/` 下资源加入 `ContentManager`；路径必须使用 `/` | 已确认（反编译与包检查）；Android 待验证 |

## v0.2.0 快艇原型兼容性

| 能力 | Windows 编译 | Android/7723 | 联机 |
| --- | --- | --- | --- |
| 识别原生船和骑乘状态 | 已确认 | 待验证 | 待验证 |
| 复用原生触屏移动输入 | 已确认接口 | 待验证 | 不启用 |
| 有上限的额外推进 | 已编译 | 待验证 | 主动禁用 |
| 独立快艇物品/模型 | 未实现 | 未实现 | 未实现 |

当前原型只在 `WorkType.Local` 下修改船体速度。远程客户端会显示禁用提示，避免未经确认的客户端物理写入造成回弹、不同步或反作弊问题。

## v0.3.0 独立快艇兼容性

| 能力 | Windows 构建/静态检查 | Android/7723 | 联机 |
| --- | --- | --- | --- |
| 方块编号 900 与创造栏条目 | 已确认编号未被原版 0–263 使用；已打包 CSV | 待验证 | 待验证冲突 |
| `Speedboat` 实体模板与生成子系统 | XDB 结构、GUID 和类签名已检查 | 待验证 | 主动禁用生成 |
| 自定义 DAE 模型与 PNG 贴图 | XML/三角形索引/PNG 头已静态检查 | 待渲染验证 | 不适用 |
| 原生触屏乘坐、转向和快艇推进 | 已编译；仅按实体模板名启用 | 待验证 | 主动禁用推进 |

编号 `900` 在目标原版程序集内空闲，但 SCNET 没有全局第三方 Mod 编号注册表，因此与其他 Mod 的冲突仍属于待验证项。

## v0.4.0 快艇速度与联机测试

| 能力 | Windows 构建/静态检查 | Android/7723 | 联机 |
| --- | --- | --- | --- |
| 用户贴图（1254×1254 PNG） | 已打包且包内哈希一致 | 待渲染验证 | 不适用 |
| 额外推进 `9`、水平上限 `18` | Release 编译已确认 | 待验证 | 待验证 |
| 快艇物品联机生成 | 已移除 `WorkType.Local` 限制 | 待验证 | 待主机/客户端同步验证 |
| 联机客户端持续推进 | 已移除软件禁用并保留硬上限 | 待验证 | 服务器回弹与权威边界待验证 |

“已允许联机执行”不代表“已确认联机同步”。若服务器不运行相同 Mod 或服务器保持权威物理状态，客户端速度仍可能被纠正。

## 双座快艇可行性结论（2026-10-17）

| 能力 | Windows x25.01.17 ABI | Android/7723 | 联机 |
| --- | --- | --- | --- |
| 同一船体声明两个原生 Mount | 不支持：原生协议和 Rider 查找无座位号 | 不支持 | 不支持 |
| 首位 Rider 作为主驾驶 | 字段与行为已确认；额外推进已有首位 Rider 保护 | 待验证 | 待主机/客户端验证 |
| 副驾驶座锚实体 | 所需 Body/Mount/父子引用签名存在 | 待实现与验证 | 实体顺序、同步和断线清理待验证 |
| 自定义输入/座位网络包 | `IPackage` 扩展线索存在 | 待验证 | 包 ID、双方 Mod 一致性和服务端校验待验证 |

完整接口对照、许可证边界、模型 UV 结论和分阶段方案见 `docs/SPEEDBOAT-RESEARCH.md`。

已检查文件 SHA-256：

- `Survivalcraft.exe`: `3D14B8D698546F13E66FBF49DBCFAC45A2CDDFC97709D738050DF2E1CC74A7AD`
- `Engine.dll`: `98F2035B98129259567E39ECAC46638226B46A842D3062D83AA934716E770694`
- `EntitySystem.dll`: `7A87E6435DBC81652D610D26934BBD7594314C3D4A7DD7C765DF4F5BB67ED19C`

这些哈希只描述当前已检查的 Windows 文件，不能代替 7723 Android 包的验证。

## SCIE-Port v0.7.0 静态工业家具（独立工程）

此结论只适用于 `SCIE-Port/`，不得替代 Builder Assistant 的测试证据。固定 SCIE commit
`4864d956793b6e670413019f1f6b1cc5c8bb0970` 中的钢齿轮、钢轮、齿轮模具、车轮模具、工业活塞、
钢瓶六个模型已作为独立 Block ID 917–922 接入。真实 x25.01.17 Windows 程序集环境检查、net472
Release 0 warning/0 error、模型 Y_UP/节点/顶点和 `.netmod` 包内容为已确认；Windows 游戏运行、
Android/7723 渲染与保存重载、多人地形同步均为待验证。机器、配方、库存、气体和化学功能不支持。

### SCIE-Port v0.7.1 Kelly 图集修复

用户 Android 日志已确认 v0.7.0 在创造栏绘制 Kelly 果实图标时，`ContentManager` 无法把包内
`KellyExpansion.webp` 解析为 `Texture2D`，从而退出世界。v0.7.1 改为只在运行包中携带同像素
转换的 512×512 RGBA PNG，并由打包守卫拒绝 WebP 回归。该缺陷原因与文件/打包修复为已确认；
Android 翻到植物第三页及后续页面是否不再退出仍为待验证。

### SCIE-Port v0.7.2 载具世界渲染修复

用户反馈飞艇和火车在物品栏颜色正常、生成进三维世界后变黑。已确认飞艇存在确定的加载顺序问题：
自定义驱动组件写入运行时白贴图后，`ComponentSimpleModel.Load` 仍可按空的 XDB 值覆盖贴图。
v0.7.2 将飞艇改为 XDB 明确引用包内白色 PNG，并为蒸汽船、飞艇、火车和车厢设定低强度保底自发光，
避免世界地形光照为零时成为纯黑。目标程序集编译、XDB 与包资源引用检查均已确认；Android 实机视觉结果待验证。

### SCIE-Port v0.8.1 陆地 ATV 预览

此项仅在 `SCIE-Port/` 独立工作树 `codex/atv-land-vehicle` 中开发，不改变 Builder Assistant。
新增独立 `LandVehicles` 模块、项目创建的低多边形四轮 `ATV.dae`、部署物品 ID `923`、实体
`SCIEPortATV` 及单座原生 Mount/Body/Spawn 模板。固定 x25.01.17 Windows 程序集的反射、反编译和
net472 Release 编译确认：`ComponentBody` 提供地形/body 碰撞、重力、保存的 Velocity/ParentBody、
接地状态及 `MaxSmoothRiseHeight`；ATV 仅在单人 `WorkType.Local`、接地且未浸水时读取触屏 `Move`，
限制上台阶高度为 0.35 格，支持前进、后退、转向和反向刹车。它不套用船的浮力物理、不写地形，也不套用
火车的轨道吸附。

已通过 13 项纯规则测试、XDB 合并验证、固定程序集环境检查、net472 Release 0 warning/0 error 和
`.netmod` 包资源守卫。**未启动 Windows 游戏、未在 Android 7723 实测、未进行多人联机测试**；因此
实体生成、原生上/下车与第三人称、碰撞/台阶手感、模型渲染、保存退出重进及所有联机行为均为待验证。
本阶段明确不支持燃料、多人与服务器权威输入同步、复杂悬挂。

### SCIE-Port v0.8.2 / ATV v0.2 稳定性修复

保持 Block ID `923` 和实体名 `SCIEPortATV`。已确认 v0.1 同时受到自定义滑行/抓地和原生
`ComponentBody` 接地 `6*dt` 阻力，导致速度建立受抑；v0.2 在驾驶时关闭原生接地阻力、无人时恢复，
最高前进速度仍为 11，没有通过提高限速掩盖问题。短暂离地不再强制清零水平速度。

原项目自有模型已重建为九个独立 Y_UP 网格，使用 identity 节点矩阵、完整法线/UV 和不透明四色 PNG；
物品渲染删除重复反向面。`ComponentBody` 的真实 `HandleSmoothRise` 以 `4.5*dt` 连续抬升并继续检查
地形、实体和顶部净空，故设置 `MaxSmoothRiseHeight=1.05` 支持完整一格而无需瞬移。Release 构建与
静态资源结果为已确认；Windows 游戏、Android 7723 渲染/驾驶/一格越障/保存重载仍为待验证，
多人仍不支持。

### SCIE-Port v0.8.3 / ATV Android 世界模型修复

用户 Android 7723 实测确认 0.8.2 的 ATV 物品栏图标可见，但生成到世界后实体模型为空白。目标
x25.01.17 的 `ModLoader.GetMaxInstancesCount()` 返回 7，而目标 `Engine.Media.ModelData.Load` 对
0.8.2 `ATV.dae` 的实际导入结果为 10 bones/9 meshes。物品栏路径会把各 mesh 烘焙到一个
`BlockMesh`，世界 `ComponentSimpleModel` 路径则向实例模型着色器提交全部骨骼变换，故只有世界路径
超过预算。0.8.3 保留九个独立 geometry，但将它们挂到一个 identity `ATV` 根节点；目标 Engine 的
实际导入结果降为 1 bone/9 meshes，物品栏代码同步改为枚举全部 meshes。该原因与离线导入结果为
已确认；2026-10-20 用户在 Android 7723 确认 0.8.3 测试通过，物品栏与世界模型均可见。
此实测只确认渲染修复，不自动确认驾驶手感、一格越障、保存重载或多人同步。

### SCIE-Port v0.12.1 坦克点击自爆二次修复

用户 Android 7723 反馈含 v0.3.1 炮口修复的后续移植包仍会在点击开炮时自爆。源码复核确认：
原 1.5 格引信只量炮弹从炮口起点的行程；弹速 42 格/秒时可在一个较长物理步内解锁，但爆点仍在
压力 18 能覆盖大型车体的近地/近墙区域。v0.12.1 保留车体 AABB 外炮口与创建后恢复 owner，另要求
实际整数爆炸格中心距坦克当前 AABB 至少 8 格，包络内一律不调用 `AddExplosion`。新增纯规则测试、
`D:\SC` 固定程序集环境检查、net472 Release 与 `.netmod` 包校验已通过；Android 修复结果仍为待验证。

### SCIE-Port v0.13.0 双座同时乘坐稳定性修复

用户 Android 7723 实测确认旧版双座载具的第二名乘员会在短暂乘坐后自动下车。固定 x25.01.17 IL
证明原生 `ComponentRider.Update` 每帧把所有稳定 Rider 的父体偏移重写到唯一 `MountOffset`，并在
位置偏差超过 0.4 格累计 0.1 秒后主动下车。v0.13.0 的共享座位管理器改在 Rider `Default=0`
之后、父/子 Body `2/3` 之前的 `Locomotion=1` 执行，每帧恢复驾驶员与乘客各自的父体偏移；覆盖 ATV、
快艇和双人越野车。固定程序集环境检查、纯规则、net472 Release 与 `.netmod` 包校验已通过；
Android 两人持续同时乘坐仍为待验证，普通客户端驾驶继续不支持。

### SCIE-Port v0.14.0 坦克真实触炸、后坐与耐久

项目所有者明确要求近距离实弹也爆炸，并修正“命中才后退”的体感。v0.14.0 保留已验证的车体 AABB 外
炮口和创建后恢复 owner，取消 v0.12.1 的 1.5 格/8 格近距哑弹包络：注册炮弹只有经过目标原生
`OnHitAsProjectile` 地形/实体碰撞才在移除时爆炸，贴脸命中允许触炸，生命周期/区块异常等非碰撞移除
不爆。成功发射后在同一更新帧、驾驶积分之后施加反向水平速度 `1.25`；命中爆风仍可产生独立二次推动。

早期 v0.14.0 尝试曾配置 `Hitpoints=4`、`AttackResilience=600`；后续从真实原版 Database.xml 取证确认
Hitpoints 的声明范围是 0..1，因此该数值结论已被 v0.22.2 的 `Hitpoints=1` 取代。模板不含
`ComponentOnFire`；目标爆炸 IL 只有找到该组件才调用点燃。固定 `D:\SC` x25.01.17 环境、全套规则、
net472 Release 0 警告/0 错误、五份 XDB 与包校验
已通过；`.netmod` SHA-256 为 `32239D115CC9355F2EA1ECD32B2E5353E3CFA443D8B6D60344431B8F4A10B93C`
（391,098 字节，程序集 0.14.0.0）。Android 7723 的发射帧后坐、近爆、火免、耐久保存和报废仍待验证；
多人主炮继续不支持。

### SCIE-Port v0.22.1 双座同行、自由瞄准与乘客武器

用户 Android 7723 反馈 v0.13.0 后第二人虽不再立即掉座，但仍会阻断车辆持续前进，乘坐中不能自由
水平转向，也无法可靠使用方块和弓箭。固定 x25.01.17 IL 复核确认，自定义双座载具不属于原生
Boat/Steed 分支，原生 Player 会继续给两名乘员下发个人 Walk/Jump/Turn。远端 v0.22.0 已进一步
接入原生父车 BodyUpdate 联机驾驶、保持驾驶员为首子 Body，并在普通客户端乘客侧抑制父车发送脏位。

v0.22.1 在 `ComponentInput=-10` 与 `ComponentPlayer=0` 之间加入 `-5` 输入重定向阶段：先缓存主驾驶
Move 给三种车辆 Drive，再清除两名稳定乘员的个人移动/跳跃并把 Look.X 写入各自 LookOrder。
`Locomotion=1` 辅助更新在 Rider 后、Body 前恢复两个独立座位偏移。Aim/Dig/Interact/Hit 动作、
物品栏和下车输入均保留；不访问或改写私有网络待发包队列。

固定 `D:\SC` 环境检查（含公开输入字段、可写父体偏移、辅助更新注册接口和 `-10 < -5 < 0`
顺序）、ATV 35 项及其余全套规则、net472 Release 0 警告/0 错误、11 份 XDB 与包校验均通过。
新 `.netmod` SHA-256 为 `2A3A7FE7534E9A7E07D2D0395B339383600FA5B3C4354B4A4390EC60A430F919`
（427,897 字节，程序集 0.22.1.0）。Android 主机/普通客户端互换驾驶与乘客后的连续前进、自由
瞄准、放块和射箭仍为待验证；严格服务器权威仍不支持。

### SCIE-Port v0.22.2 坦克武器与有限耐久

用户复测确认旧包仍主要在炮弹命中时表现后退。当前源码根因是开火早于同帧驾驶积分，较小后坐随后
被油门/抓地重算覆盖；v0.22.2 改为驾驶积分后成功发射并立即施加反炮口水平速度 `1.25`。普通客户端
只预测后坐并发送请求，服务器继续验证骑手/车体/序号/冷却并唯一创建爆炸炮弹。

炮管机械限位改为下俯 5°、上仰 25°，视觉、保存、网络与弹道共用同一受限角。旧 1.5 格引信和
发射车辆安全包络已按需求取消：独立首次物理命中回调无论远近都爆炸，普通移除只清理而不爆炸。
坦克恢复目标原生 `ComponentDamage`，依据真实原版模板的 0..1 Hitpoints 定义采用 `Hitpoints=1`、
`AttackResilience=600`；耐久归零由原生组件报废实体，模板继续不含 `ComponentOnFire`。

固定 `D:\SC` 环境检查、全套规则、net472 Release 0 警告/0 错误、11 份 XDB 与包校验已通过；
`.netmod` SHA-256 `94B1FFF3D9BBC9140FC2F2E7AF7D748B0331087B9454A52B481FD0BF24C3FD49`
（427,650 字节，程序集 0.22.2.0）。Android 发射帧后坐、近/远爆、俯仰显示、耐久保存/报废、火免及
房主/普通客户端开火同步仍为待验证。

### SCIE-Port v0.22.3 车厢模型导入修复

用户反馈车厢不显示。固定 `D:\SC` x25.01.17 的真实 `Engine.Media.ModelData.Load` 已复现确定根因：
授权上游 `Minecart.dae` 虽为合法 Y_UP XML，但 polylist 的 `VERTEX/NORMAL/TEXCOORD` 全声明
`offset=0` 且只给一个共享索引流；目标 `Collada.LoadPolygons` 因缺少第二、第三索引列抛
`ArgumentOutOfRangeException`，模型在进入世界渲染前即加载失败。

v0.22.3 保持只读上游文件不变，在打包 staging 生成等价兼容派生：offset 改为 `0/1/2`，6540 个
顶点引用展开为 19620 个交错索引，不改顶点、法线、UV、面数或实体参数。构建用目标 Engine 导入
并断言结果为 3 bones/1 `obj1` mesh，低于七骨骼预算；物品路径同时枚举全部 meshes。

根/SCIE 环境检查、全套规则、net472 Release 0 警告/0 错误、11 份 XDB 与 59 条包内容校验已通过；
`.netmod` SHA-256 `75978D899701EF3B7670B2EB31206C1031B418A0D44D766AFE0A16E8D7147770`
（429,800 字节，程序集 0.22.3.0）。Windows 游戏及 Android 7723 的创造栏/世界车厢显示、低光、
保存重进、区块重载和联机观察仍为待验证。

## 尚未确认的能力（Builder Assistant）

- Android 客户端是否使用与 Windows 完全相同的 `Survivalcraft` ABI。
- 7723 包内程序集是否与公开 APK 一致（最小加载成功不等于二进制完全一致）。
- 触屏 Widget 的安全挂载点与生命周期。
- 地形修改在主机、客户端和专用服务端之间的权威边界。
- `.netmod` 元数据中的版本约束是否严格比较，以及失败时的用户提示。

## v0.5.0 Builder Assistant 自动建造基础

本轮只改 Builder Assistant，不动 SCIE-Port。建造相关的游戏侧接口在 x25.01.17 真实程序集上通过 Release 编译绑定，等价于对这些成员的 ABI 取证：任何签名不符都会在编译期报 CS0117/CS1061/CS1501/CS7036，而 0.5.0 构建结果为 0 错误、0 警告。

| 能力 / 接口 | 结论 | 状态 |
| --- | --- | --- |
| 地形写入入口 `Game.SubsystemTerrain.ChangeCell(x,y,z,value[,bool][,ComponentMiner])` | 主线程、引擎自带（触发保护/网络/重网格）；已编译绑定 | 已确认（编译期 ABI） |
| 方块读回 `Game.Terrain.GetCellValue`、有效域 `IsCellValid`、按名取块 `BlocksManager.FindBlockByTypeName`、打包值 `Terrain.MakeBlockValue/ExtractContents` | 全部经编译绑定 | 已确认（编译期 ABI） |
| 区块成员 ABI `Terrain.GetChunkAtCell(x,z)`、`TerrainChunk.State`/`IsLoaded`/`Cells`/`Coords`、`Terrain.IsCellValid` | 均经编译绑定；`GetChunkAtCell` 对未生成列返回空。注意：早期把「可编辑」判据写成 `State==Valid && IsLoaded` 是**错误语义**（`IsLoaded` 是磁盘/流送态，非可写性），已于 **v0.6.2** 更正为 `State==Valid && Cells!=null`，详见下文 v0.6.2 小节 | 已确认（编译期 ABI） |
| 工具方块基类 `Game.PaintedCubeBlock(int textureSlot)` | 普通着色立方，无需朝向数据位；纹理槽 69/51 取自真实原版方块 | 已确认（编译期 ABI + 反编译） |
| 行为分发 `Game.SubsystemBlockBehavior.OnUse(Engine.Ray3, ComponentMiner)` + `HandledBlocks` | 主线程点击回调；已编译绑定 | 已确认（编译期 ABI） |
| 交互射线 `ComponentMiner.Raycast<TerrainRaycastResult>(Ray3, RaycastMode.Interaction)` -> `CellFace.X/Y/Z` | 已编译绑定 | 已确认（编译期 ABI） |
| 单人门控 `Game.NetWork.CommonLib.WorkType == WorkType.Local` | 建造/撤销/进度仅在此条件下执行 | 已确认（编译期 ABI） |
| 反馈 `ComponentGui.DisplaySmallMessage(string, Engine.Color, bool, bool)` | 主线程消息提示 | 已确认（编译期 ABI） |
| 方块编号 901/902（建造/撤销工具） | 原版 0–263 空闲；与快艇 900、SCIE-Port 编号不冲突（打包脚本校验类名唯一） | 已确认（静态/打包） |
| 数据库合并安全 `Building.xdb` 复用原版 `BlockBehaviors`(00c97f0f…) 与 `Project`(85023bf8…) GUID | 避免 SCIE-Port 曾遇到的“同名不同 GUID 生成 rogue 重复文件夹”合并异常；打包脚本强制校验 | 已确认（静态/打包） |

安全逻辑（默认不覆盖非空气、单事务 ≤10000（2026-10-20 由 2756 上调，历史 1024→2756→10000，见 v0.13.1/v0.14.0）、单批 ≤32、坐标与高度上限、区块未加载即失败、写入前抓快照、失败/取消回滚、撤销不覆盖玩家后续改动、蓝图重建确定性、旋转/镜像）由 `tests/BuilderAssistant.Tests` 以纯 C# 离线验证。这些断言不依赖游戏程序集。

尚未确认（Android 实机）：

- `.netmod` 在 7723 Android 上能否进世界、方块是否以正确材质与朝向显示。
- 分批写入在真机帧率下的可见性与耗时（32/帧）。
- 建造落点选取、二次确认与撤销在触屏上的实际操作体验。
- 与 SCIE-Port 同时安装时，两者的 CSV/XDB 合并顺序与最终世界加载。

## v0.6.0 区块未就绪诊断与生存（M1）

本轮只改 Builder Assistant，不动 SCIE-Port，也不改动快艇。本机已由用户提供官方 Windows x25.01.17 客户端目录 `D:\SC`，其 `Survivalcraft.exe` / `Engine.dll` / `EntitySystem.dll` 三个程序集 SHA-256 与既有登记的公开 Windows 发布哈希完全一致，故编译期 ABI 结论可直接引用。证据严格分级如下：

1. **Core 纯逻辑（本机已离线证明）**

   新增 `Core/Transactions/CellEditability.cs`（每格不可编辑原因枚举+结构）、`ITerrainGateway.InspectCell`、`BuildPlan` 的不可编辑明细与 `AllEditabilityFailuresRecoverable`、`BuildTask` 的延迟回滚/撤销条目与 `RetryRollback`/`RetryUndo`、`TransactionHistory.UndoLast(gateway, out pending)` 的部分撤销保留。以上均由 `tests/BuilderAssistant.Tests`（net8，仅编译 Core+Generators 源码，不引用游戏程序集）离线验证，`72/72` 断言全通过；覆盖跨区块未就绪的分类与可恢复判定、越界/高度为硬性不可恢复、部分回滚被追踪并重试、部分撤销保留待续做、以及延迟撤销遇到玩家后续改动时让位不覆盖。

2. **Features 适配层（本机已用真实程序集编译 — 已确认（编译期 ABI））**

   以 `-p:SCNetGameDir='D:\SC'` 对真实 x25.01.17 程序集 Release 编译 `net472` Mod 工程，结果 **0 错误、0 警告**。`GameTerrainGateway.InspectCell` 与 `WorldEditRuntime` 的预检/延迟回滚只用 v0.5.0 已编译绑定过的 ABI 成员（`Terrain.GetChunkAtCell`、`TerrainChunk.State==Valid`、`TerrainChunk.IsLoaded`、`Terrain.IsCellValid`、`SubsystemTerrain.ChangeCell`），未引入新签名；这次编译进一步对 M1 新增调用的游戏侧类型（`chunk.State` 枚举、`IsLoaded`）做了编译期绑定确认。随后 `./scripts/Build-NetMod.ps1 -GameDir 'D:\SC' -Configuration Release` 完成打包，通过全部包内容守卫（必需条目、CSV 类名唯一 `BuilderToolBlock/SpeedboatBlock/UndoToolBlock`、原版 GUID 断言、不含专有程序集）。

   - `.netmod`（v0.6.0，重新打包）SHA-256：`E454EC15254845DD816358DA3C3BF287CC0F443E7C3C6634D157185F408CCA67`
   - 本机程序集哈希（与公开 Windows 发布一致）：`Survivalcraft.exe 3D14B8D6…CC74A7AD`、`Engine.dll 98F2035B…E770694`、`EntitySystem.dll 7A87E643…B67ED19C`。
   - 注意：**Windows 编译+打包 ≠ 运行验证**。本结论仅证明这些接口在目标程序集上签名正确、可编译；Windows 游戏进程内加载、以及下面的 Android 实机仍各自待验证。

3. **Android 实机（待验证）**

   尚不能宣称该修复在手机上生效。有限等待是否真能在触屏上等到跨区块小屋的相邻区块加载、延迟回滚/撤销的重试提示是否按预期出现，均需 7723 Android 单人创造世界实测。

## v0.6.1 XDB 数据库 GUID / 合并冲突复核（发现并修复：Class 参数 GUID 重复）

**更正此前结论。** 上一节曾判定“Builder Assistant 无数据库缺陷、v0.6.0 不可能引入合并问题”——该结论**不完整且误导**：我据此复核时把 `<Parameter>` 的 GUID 排除在唯一性检查之外，误以为参数 GUID 可跨节点复用。用户回传的真机日志推翻了这一点，暴露出一个**随包发布即存在的真实缺陷**（v0.5.0 起就有，非 v0.6.0 引入）。

1. **真机首异常（用户日志，决定性）** — 加载 `[Builder Assistant] 加载.xdb数据库文件` 之后立刻：
   `WARNING: An item with the same key has already been added. Key: ea25b78e-7d8c-4998-85d3-2b1baad3ba34`
   随后连锁：`加载方块Game.EggBlock错误:Database not loaded.`、`加载方块Game.ClothingBlock错误:EntityTemplate "MalePlayer" not found.`，进世界时 `System.InvalidOperationException: Database not loaded.`（栈 `DatabaseManager.get_GameDatabase ← GameManager.LoadProject ← GameLoadingScreen`）。`ea25b78e` 正是 `Class` 参数的 GUID；数据库因此整体为 null，故连原版 EggBlock/MalePlayer 都解析不到。（日志里大量 `Unable to resolve host "m.schub.top"` 只是断网取 MOTD 失败，与本缺陷无关。）

2. **真实库交叉验证（本机 Windows 程序集，不采信记录值）** — 用游戏 `GetDecipherStream` 解 `Content.scpak` 得真实 `Assets/Database.xml`：原版里 `<Parameter Name="Class">` **每个实例都是各自唯一的 GUID**（全库 191 个各不相同），且 `ea25b78e` 在原版中**出现 0 次**——它不是共享的类型 GUID，而是 Builder Assistant 作者的复制粘贴。即：**文件夹/Project 容器可复用原版 GUID（合并时并入同一容器），但叶子 `<Parameter>` 的 GUID 必须全局唯一**；x25.01.17 加载器把所有 `Guid=` 值塞进一张字典，重复即抛“same key already added”。

3. **冲突节点与来源** — Building.xdb 把 `ea25b78e` 同时用于 `BuilderToolBlockBehavior` 与 `UndoToolBlockBehavior` 两个 Class 参数（Speedboat.xdb 还再用了第三次）。这也解释了此前“快艇阳性对照能加载”的矛盾：当初只单独加载 Speedboat.xdb（`ea25b78e` 仅 1 个实例，无冲突）；一旦装上含 Building.xdb 的完整包，同名键冲突即触发。根因属 Builder Assistant 自身数据，SCIE-Port 无关；历史 `already nested`（文件夹级）是另一类问题、与本次（参数级）不同。

4. **版本澄清** — 真机日志首行加载横幅写死 `v0.5.0`，说明用户手机上装的其实是**旧版 v0.5.0**（非 v0.6.0）；该 XDB 缺陷在 v0.5.0/v0.6.0 数据里**一字未改地共存**，所以“v0.6.0 没动 .xdb”属实、但“因此无缺陷”的推论错误。此前 `D:\SC\Bugs\Game.log` 那份“干净无异常”的日志不具备代表性——那次 `D:\SC\NetMods` 为空，根本没安装本 Mod。

**v0.6.1 最小修复**：只给 Building.xdb 的两个 `Class` 参数各换一个**新的、经确认不在原版库、彼此唯一**的 GUID（Builder=`ecf3ac44…`、Undo=`82d5d8fd…`），使 `ea25b78e` 在整个包里只剩 Speedboat.xdb 一处；**Speedboat.xdb 一字未改**（保持已验证可加载的快艇数据字节一致，不破坏快艇/建造/撤销）。同时把加载横幅改为按程序集版本动态输出（不再写死），并把版本号升到 0.6.1（`modinfo.json` / csproj / `AssemblyVersion`）。参数 GUID 不被存档引用，改动安全。

**守卫修正（关键：堵住上轮的盲区）**：`scripts/XdbMergeSafety.ps1` 的 `Test-XdbMergeSafety` 改为对**整包每一个 `Guid=` 值做全局唯一性校验**，仅豁免三个原版文件夹 GUID + Project GUID（合法跨文件复用）；从而能抓到 `<Parameter>` 重复 GUID。`scripts/Test-XdbGuards.ps1` 扩到 **7 项**并新增“跨文件重复 `<Parameter>` GUID 被抓”用例，全部通过；重新对真实库交叉验证 12 个原版依赖 GUID 存在且名匹配、BA 自定义 GUID 纯增量不覆盖。

**边界**：以上为“桌面结构 + 真实库交叉验证 + 修复随包产物内容核对”层面确认（重打包 `.netmod` v0.6.1 SHA-256 `C4B022D3566E4066AFB2EA15ED541D8AC68B4829903D593F207C3B3E3FF60C30`，随包 Building.xdb 已无重复 GUID、`ea25b78e` 全包仅 1 次、modinfo Version=0.6.1）。**仍不等于手机实机验证**——需把新包装上 7723 真机、确认进世界不再报 `Database not loaded`、建造/撤销/快艇均正常；若仍有报错，请回传读条阶段第一条 `Warning(...)` 原文 + 完整日志。

## v0.6.2 区块就绪误判修复（真因：把 `IsLoaded` 当成可写性把关）

装上 v0.6.1 后数据库崩溃消失、建造逻辑已跑到“区块就绪检查”，但真机回传：`区块在等待后仍未全部就绪，已停止(未改动世界) … 470 格中有 470 格不可编辑 … 示例:ChunkNotLoaded @(833,66,-28) chunk(-2147483648,-2147483648) state=9 loaded=False`。

**逐项排除红鲱鱼（均经 x25.01.17 程序集反射取证）**：
1. `chunk(-2147483648,-2147483648)` 看着像坐标算崩，实为 `CellEditability.UnknownCoord = int.MinValue` 占位符——判定“未就绪”时故意没回填真实区块坐标，是日志显示缺陷，非换算出错。
2. `state=9` = `TerrainChunkState.Valid`（枚举 0..9，Valid 是末位）——即该区块内容/光照/几何其实**已经生成完毕**，本就可编辑。
3. `GetChunkAtCell(x,z)` 与 `ChangeCell(x,y,z)`/`IsCellValid(x,y,z)` 用**同一套 cell 坐标**，不存在块↔原子尺度错配。
4. 落点 `(833,66,-28)` 来自 `ComponentMiner.Raycast(..., RaycastMode.Interaction)` 命中方块面后 `ComputeOrigin` 居中所得——就是玩家准星指着、正在渲染的那格地；且 `_terrain.IsCellValid(...)` 已返回 true（否则归为越界而非“未加载”）。

**真因**：`GameTerrainGateway.InspectCell` 把可编辑性**硬性要求 `chunk.IsLoaded == true`**。但 `TerrainChunk.IsLoaded` 是与 `State` 并列的独立字段，语义是“该区块是否已从存档/流送载入工作集”的磁盘态标志；对玩家正站立、`State` 已 `Valid`、`IsCellValid` 已通过的新生成区块它仍会是 `false`。于是眼前完全可建的落点被判成“未加载”，运行时等待 150 帧后放弃（“未改动世界”这一保守行为本身没错，但中止是误判）。该 `IsLoaded` 判据自 v0.5.0 起存在，从未在真机验证过。

**v0.6.2 最小修复**：
- 可编辑判据改为引擎自身的就绪信号：`chunk.State == TerrainChunkState.Valid && chunk.Cells != null`（`Valid` 已在内容/光照/几何全部生成后才达成，`Cells` 非空即方块数据已分配）。`IsLoaded` 仅继续写入日志诊断，**不再参与把关**。
- 把误导性的状态 `ChunkNotLoaded` 更名为 `ChunkContentsNotReady`，中文标签由“区块未加载”改为“区块内容未就绪”；`CellEditability`/`BuildPlanner`/离线测试双件同步更新。
- 诊断示例改为回填真实区块坐标（`chunk.Coords.X/.Y`，`Engine.Point2` public 字段），不再打印 `int.MinValue` 哨兵；“结论”文案改为如实告知“区块仍在生成中、请靠近后重试、并非越界”，去掉“改坐标/稍后重试即可”这类在此场景下误导的话。

**验证与边界**：`net472` 对真实 x25.01.17 程序集 Release 编译 **0 错误 0 警告**（编译期即确认 `chunk.Cells`、`chunk.Coords`、`TerrainChunkState.Valid` 签名可用）；离线逻辑 **72/72**、XDB 守卫 **7/7** 全通过。重打包 `.netmod` v0.6.2 SHA-256 `404D1798666B28ED85B611AD635760F7EAE497B3D07CFEA071F6B6E60EA11D61`（DLL 程序集版本 0.6.2.0、modinfo Version=0.6.2，Building.xdb `ea25b78e` 仍 0 次、Speedboat 仍 1 次，GUID 修复未被回退）。以上仍是“桌面取证 + 编译期 ABI + 离线逻辑”层面——**Android 7723 上能否真正落建筑材仍为待验证**，需装 v0.6.2 到单人创造测试世界实测：对准脚下地面建造应能成功；若仍失败，请回传新的诊断行（尤其 `state=` 与 `区块内容未就绪/区块状态未就绪` 计数）与完整日志。

## v0.6.3 植被可替换 + 建造中途短暂未就绪改为“有界停顿”

v0.6.2 修好“误判未加载”后，真机推进到建造落点判定，暴露两类新问题：其一，脚边草地上落建筑，旧逻辑对任何“非空气”格一律中止（默认不覆盖），可一株草/一层雪本就该让位；其二，建造自身写方块会触发引擎对区块的重新网格化（re-mesh），使该区块 `State` 短暂跌回 `Valid` 以下，旧执行器把这种**可恢复的瞬时态**当作硬失败，整栋小屋回滚。v0.6.3 针对这两点各做一处最小、可回退的放宽。

**（1）clear-soft：只替换“可穿过”的植被/积雪，绝不碰实心与建筑。**
真机取证（`D:\SC` 反射）确认：`Game.Block.IsCollidable` 是 public 实例 `bool` 字段、`Block.BlockIndex` 是 public 实例 `int` 字段、`BlocksManager.Blocks` 是 public static **属性**（返回 `Block[]`，故 `GetField('Blocks')` 取不到而 `get_Blocks` 存在）、`Game.FluidBlock : Game.CubeBlock : Game.Block`。据此在 `GameTerrainGateway` 新增 `IsCellSoftObstruction`：先 `Terrain.ExtractContents(value)` 取块号，`0`（空气）判否；经懒建静态缓存 `_idToBlock`（按 `Block.BlockIndex` 索引，非数组下标）解析出 `Block`；解析不到→判否（fail-safe，绝不清理无法归类的方块）；`is FluidBlock`→判否（水/岩浆永不被悄悄排掉）；否则返回 `!block.IsCollidable`，即只有草/花/高草/枯枝/雪层等引擎标记“不可碰撞”的可穿过方块才算 soft。`BuildPlanner` 相应把“目标非空气”细分为 **solid（实心地形/玩家建筑，硬冲突，任何模式下都不覆盖）** 与 **soft（植被）**：仅当开启 clear-soft 时才把 soft 格纳入写入清单并计入 `BuildPlan.SoftClearedCount`；纯 soft 受阻返回新失败类别 `BuildPlan.FailSoftBlocked`（`FailedBySoftObstruction==true`）。UI 侧 `WorldEditRuntime` 遵守“默认不覆盖、改动前显式确认”：默认 clear-soft 关；一旦规划因纯植被受阻，提示再点一次建造工具“确认清理植被后重建”，第二次确认才以 `clearSoft=true` 落建，且开工提示会写明“将清理 N 处植被/积雪（不影响实心方块与建筑）”。每次新落点、成功开工、硬失败、联机拦截或会话重置都会把 `_clearSoftArmed` 归零，杜绝意图泄漏。undo 沿用既有 `BlockUndoRecord` 机制：写在植被上的方块记录了原植被 packed 值，撤销时仅当现值仍等于本建造写入值才回灌原值，绝不留下空洞、也不覆盖玩家事后改动。

**（2）有界停顿：可恢复的瞬时未就绪不再回滚整栋，只有真拿不到才放弃。**
新增安全常量 `BuildSafetyLimits.MaxIdleAdvanceCallsDuringBuild = 240`（≈数秒 @30–60fps）。`BuildTask.Advance` 重写：遇到 `eco.IsRecoverableByWaiting` 的未就绪目标（ChunkMissing / ChunkStateNotReady / ChunkContentsNotReady），**不再 Fail**，而是就地暂停、保留本帧已放置的方块、留待下一 `GuiUpdate` 帧再 `Advance`；仅当“连续零前进”的调用数超过 240 才转为 `Fail` 并安全回滚（应对确实永不流入的区块）。任何一次真正写入都使 `_idleAdvanceCalls` 归零。硬错误（越界 InvalidCell、超高 InvalidY、TerrainNull）与“非空气且不允许覆盖”仍即时中止回滚，保守性不变。新增可观测属性 `IdleAdvanceCalls` / `IsStalled` / `StallReason` 供日志与后续 UI 使用。`TestRollbackOnMidBuildFailure`、`TestPartialRollbackIsTrackedAndRetried` 两处原“中途未加载即失败”用例，改为用**收缩有效范围造硬越界**来触发失败（以符合新语义：recoverable=停顿、hard=中止），语义更清晰。

**AGENTS 铁律核对**：边界（尺寸/数量/单轴上限不变）✔；最大数量（≤1024/事务、≤32/帧）✔；取消（`Cancel` 路径未改，停顿态 `Running` 仍可取消）✔；撤销（植被回灌原值、玩家事后改动不被覆盖、partial 保留重试）✔；异常中断（硬错即时回滚、瞬时未就绪有界等待后回滚，绝不谎报完成）✔；仅主线程（gateway/task 仍旧只在 OnUse 与 GuiUpdate 触碰地形）✔；单人门禁不变 ✔。

**验证与边界**：`net472` 对真实 x25.01.17 程序集 Release **0 错误 0 警告**（编译期即锁定 `Block.IsCollidable`/`Block.BlockIndex`/`BlocksManager.Blocks` 属性/`FluidBlock` 继承关系可用）；离线逻辑 **95/95**（原 72 项 + 4 个 v0.6.3 用例：`TestTransientChunkStallPausesInsteadOfAborting`、`TestStallBudgetExhaustionRollsBackSafely`、`TestClearSoftReplacesVegetationWhenOptedIn`、`TestClearSoftNeverTouchesSolidBlocks`，含植被被替换后 undo 精确复原、实心块任何模式都拒写、瞬时停顿不误回滚、超预算安全回滚）；XDB 守卫 **7/7** 全通过。重打包 `.netmod` v0.6.3 SHA-256 `D88B1E1A625490C7A91D2A3E0111B2B24BCAE4F554A252974C936755337FD7E0`（DLL 程序集版本 0.6.3.0、modinfo Version=0.6.3；Building.xdb `ea25b78e` 仍 0 次、Speedboat 仍 1 次，非豁免 GUID 重复 0，v0.6.1 数据库修复未回退）。以上仍是“桌面反射取证 + 编译期 ABI + 离线逻辑”层面——**Android 7723 上 clear-soft 实际替换植被、以及自建 re-mesh 是否确为可恢复瞬时态从而被有界停顿兜住，仍为待验证**。装 v0.6.3 到单人创造测试世界实测：①对准有草的地面建造，第一次应提示“可清理植被”，再点一次应成功落成且日志显示清理了 N 处；②建造跨区块大屋若中途出现 `state≠9`，应看到短暂停顿而非整栋回滚；若仍失败请回传新的诊断行（`IdleAdvanceCalls`、`StallReason`、soft/hard 计数）与完整 `Game.log`。

## v0.7.0 通用 JSON 蓝图导入/导出 + 复制粘贴（AI 建筑接口的桥）

本轮目标（用户明确指令）：在接入 AI 模型之前，**先确保建筑蓝图能被可靠地保存、重新导入并复现相同建筑**。交付一条从“纯数据蓝图 ↔ JSON 文本 ↔ 磁盘 ↔ 真实世界”的双向通路，且**复用既有 `Blueprint`/`BlueprintBuilder`/`BuildPlanner`/`BuildTask`/`TransactionHistory`**，不复制粘贴一份平行引擎。

**新增模块与职责**：
1. `Core/Json/Json.cs`：**零依赖**严格 JSON 解析器 + 确定性写器（net472 无 `System.Text.Json`、不引 NuGet）。递归下降解析，数值语法用 `IsValidJsonNumber` 严格校验（拒绝 `1e`、`.`、孤立符号、尾随垃圾、尾随逗号），`JsonParseException` 带字符偏移；写器按插入顺序输出成员，保证同输入同字节。纯 Core，100% 离线可测。
2. `Core/Blueprints/BlueprintJson.cs`：交换格式（`schemaVersion=1`，`kind=builderassistant.blueprint`）的 `Serialize(Blueprint)` 与 `Decode(string)→BlueprintJsonDecodeResult`（**永不抛异常**，返回结构化成功/错误）。校验覆盖：根须对象、`schemaVersion` 必填且 `≤1`（拒绝高版本静默降级）、`kind` 若存在须匹配、材料表 id→key 唯一、cells 的 x/y/z 须为**整数**且**无重复**、材料 id 不得悬空、数量 `≤1024`、归一化后单轴 `≤64`、声明 `size` 须与重算包围盒一致、cells 非空。**前向兼容但绝不静默造假**：cells 里的 `o`/`d`/`props`（朝向/数据/复杂方块属性）或顶层 `buildOps` 一律**响亮拒绝**，避免 v1 无法复现却硬凑出劣质建筑（AGENTS：不写垃圾）。
3. `Features/WorldEdit/BlueprintCopier.cs`：**两角选区读实时方块→蓝图**。只读不写，绝不损伤源结构。逐格 `TryGetCellValue`（未就绪计 `SkippedNotReady`）→ `Terrain.ExtractContents`（空气计 `SkippedAir`）→ `GameTerrainGateway.TypeNameForContents`（未知计 `SkippedUnknown`）→ 仅当类型名 ∈ `SupportedPlainCubes` 才 `builder.Set`，否则按类型计入 `SkippedUnsupported` 并在 `Describe()` 里逐类报告；`>1024` 判失败。产物是纯 `Blueprint`（用具体原生方块 CLR 类型名作 material key）。
4. `Features/WorldEdit/VanillaBlockPalette.cs`（改写）：新增保守白名单 `SupportedPlainCubes = {CobblestoneBlock, StoneBrickBlock, PlanksBlock, BricksBlock, GlassBlock}`——正是小屋已编译验证过的纯立方方块。`TryResolve` 先查逻辑键，否则当 key 命中白名单时按类型名直接解析，二者皆不中即返回 false → 规划器中止并给出清晰原因。新增 `IsResolvableKey` 供导入/粘贴前的预检。台阶/半砖/带朝向的原木/栅栏/植物/雪/水岩浆/门/箱子熔炉等**一律不复制、导入即拒**，仅在真机逐块验证后才扩列。
5. `Infrastructure/BlueprintStorage.cs`：蓝图 JSON 落盘。**基目录取 `ModsManager.UserDataPath`**（反射确认为 public static string）再拼 Mod 私有子目录 `BuilderAssistant/blueprints`，**绝不硬编码 `/sdcard/...`**——这正是第 10 步“Android 本地文件访问”的答案：优先用游戏自带的内容/路径 API。`SanitizeName` 只保留 `[A-Za-z0-9_-]`（≤48，中文名留在 JSON `name` 字段内以保跨存储可移植）；所有 IO 包 try/catch 返回清晰错误串，不崩。内容正确性由 Core 的往返测试独立证明，本类只搬不透明文本。
6. `Features/WorldEdit/WorldEditRuntime.cs`（升级）：引入 `RuntimeMode { Cottage, Copy, Paste }` 状态机。`OnBuildTool` 按模式分派；复制模式两次点选对角→`BlueprintCopier.Copy`→填剪贴板→自动 `BlueprintStorage.Save`（存盘失败也不丢内存剪贴板，本次粘贴仍可用）→切到 Paste；粘贴用 `EffectiveClipboard()`（按 `_clipboardRotation` 在纯蓝图空间 `Reorient`）定位后走 `BeginBuildBlueprint`：先 `CollectUnresolvableKeys` 预检材料，再复用与小屋**同一条** `PlanAndStart`（写前全量校验、有界区块等待、clear-soft、回滚、undo 全部一致）。新增公开入口 `ImportBlueprint`/`ExportClipboard`/`SetPasteRotation`/`CycleMode`/`SetMode`。手机无独立模式按钮，故**空闲态点撤销工具即循环 Cottage→Copy→Paste**（仅当无在途任务/无预检等待/无待确认/无可撤销时，busy 分支优先，互不干扰）。

**旋转**：`Blueprint.Reorient(0..3, mirrorX)` 早在 v0.5 已有且离线充分验证；本轮把它接进粘贴路径（`SetPasteRotation` 归一模 4），旋转只作用于蓝图空间、落地不碰地形，故无需为转向改动区块逻辑。

**AGENTS 铁律核对（第 11 步）**：改动全部落在 `src/BuilderAssistant/` 与其离线测试工程，**SCIE-Port 一字未动**；单测/守卫/编译/打包均无一处触及联机（`OnBuildTool`/`OnUndoTool` 仍先 `IsSinglePlayer` 门禁 `WorkType.Local`，复制/粘贴/导入皆经此门）；**未绕过任何区块校验**——复制只读且经 `TryGetCellValue→InspectCell`（`State==Valid && Cells!=null`）判就绪，粘贴写前仍跑 `BuildPlanner.Plan` 的全足迹预检与有界等待，默认不覆盖、显式确认、仅主线程一律保留。✔✔✔

**验证与边界**：`net472` 对真实 x25.01.17 程序集 Release **0 错误 0 警告**（编译期即锁定 `ModsManager.UserDataPath`、`Terrain.ExtractContents`、`BlocksManager.FindBlockByTypeName`、`Block.GetType().Name` 等签名可用；过程中修掉一处 CS1570（doc 注释里未转义的 `<`）与一处 CS0051（`SetMode` 与私有 `RuntimeMode` 可访问性不一致，已把 enum 提为 internal、方法降为 internal））；离线逻辑测试由 95 项扩到 **133/133 全通过**（新增 14 个 JSON/蓝图用例：往返复现同方块集、字节稳定再序列化、负坐标归一化、重复坐标拒、小数坐标拒、`schemaVersion` 999/缺失拒、`>1024` 拒、单轴 65 拒、悬空材料 id 拒、空 cells 拒、per-cell `d` 拒、非空 `buildOps` 拒、声明 size≠包围盒拒、四分之一转向一致性）；XDB 守卫 **7/7**。重打包 `.netmod` v0.7.0 SHA-256 `4B227BB59C731D02BC1724473A69ABFD1B5A5D6E440C8C761C1487C1F1F51064`（DLL 程序集版本 0.7.0.0、modinfo Version=0.7.0；随包核对 Building.xdb `ea25b78e` 仍 0 次、Speedboat 仍 1 次，v0.6.1 数据库修复未回退；不含任何专有游戏程序集）。以上仍是“桌面 + 编译期 ABI + 离线逻辑”层面——**Android 7723 上的复制读取真实方块、剪贴板粘贴、JSON 导入/导出、以及 `UserDataPath` 落盘 IO 全部为待验证**；桌面测试从未在设备上跑过一次文件读写。装 v0.7.0 到单人创造测试世界实测：①切到复制模式点两角复制一段由已知立方方块构成的建筑，应报“已捕获 N 个…/已存入蓝图库：copy_….json”，并能切 Paste 后两次点击成功原样重建；②用撤销工具一次整体回退粘贴体、且不得覆盖回退前玩家的手改；③复制选区若含台阶/植物/水，应在报告中如实列为“暂不支持”并跳过、绝不硬凑；④导入一个先前保存的 `.json` 应能再次粘贴；若失败请回传首条 `Warning/Error` 原文与完整 `Game.log`。

## v0.8.0 蓝图工具：外部 AI → 导入 → 落成 闭环

v0.7.0 有数据桥但缺游戏内触屏导入入口；v0.8.0 补上第三个手持工具——蓝图工具（item 903），闭环“外部 AI 生成蓝图 JSON → 用系统文件管理器丢进手机蓝图库 → 手持蓝图工具逐次点击浏览/载入/校验 → 建造工具两次点击落成”。全程仍走 v0.5 起既有的 `PlanAndStart`→`BuildPlanner`→`BuildTask`→`TransactionHistory` 主链，安全规则一字不改。

| 项 | 结论 | 状态 |
| --- | --- | --- |
| 触屏面仅 `SubsystemBlockBehavior.OnUse(Ray3, ComponentMiner)` + `ComponentGui.DisplaySmallMessage(...)`，**无文本框/文件选择器/对话框** | 全仓检索确认该 ABI 无文本输入接口；导入必须做成触屏逐次点击 | 已确认（编译期 ABI） |
| `BlueprintToolBlock : PaintedCubeBlock(15)`（玻璃立方），行为类 `SubsystemBlueprintToolBlockBehavior`（`HandledBlocks={903}`，`OnUse` 里 `ExtractContents(ActiveBlockValue)==903` 守卫） | 与建造/撤销工具同一注册套路，复用既有行为分发；编译期绑定 | 已确认（编译期 ABI） |
| 物品编号 903 | 高于原版 0–263，且与快艇 900、建造 901、撤销 902 不冲突（打包脚本校验类名唯一） | 已确认（静态/打包） |
| 903 与设备上**其它第三方 mod** 的编号冲突 | SCNET 无全局编号注册表 | **待验证** |
| 空库时用 `DisplaySmallMessage` 打印真实基目录 `BlueprintStorage.BaseDirectory`（取 `ModsManager.UserDataPath`，绝不硬编码），玩家据此用安卓文件管理器投递 `.json` | 路径来源与拼接逻辑离线/编译均已确认 | 已确认（编译期 ABI） |
| 安卓 scoped storage 下**系统文件管理器能否写入 `UserDataPath`** | 桌面无从判定；若不可写，逃生绳为 ADB push 到同一路径 | **待验证** |
| 载入即 `BlueprintJson.Decode` + 材料预检，非法/AI 劣质文件响亮拒绝、绝不改动剪贴板、绝不部分导入 | 拒绝语义与 v0.7.0 同一 Core 逻辑，已离线证明 | 已确认（离线）+ 待验证（真机 IO） |

**验证与边界**：本轮所有改动均落在 `src/BuilderAssistant/` 与其离线测试工程，**SCIE-Port 一字未动**；蓝图工具只读文件+校验、从不写地形；载入后落成经与小屋完全相同的写前全量校验、有界区块等待、clear-soft、默认不覆盖+显式确认、仅主线程、`IsSinglePlayer` 单人门禁，铁律核对不变 ✔。

- 离线逻辑测试由 133 项扩到 **147/147 全通过**（新增 14 项针对纯 `BlueprintLibraryBrowser` 游标：空库/负数→-1、游标 -1 首点选 0、单调前进 0→1→2、到末尾回绕 2→0、单条目恒为 0、两条目连点六次严格交替 0,1,0,1,0,1；以及 `[i/N]` 位置标签：首/末/单条目、空库/预选游标 -1/越界游标的空串防御）。这些断言不依赖游戏程序集或文件 IO。
- XDB 合并安全守卫 **7/7** 全通过，含“真实随包 `.xdb` 文件（已含新 `BlueprintToolBlockBehavior` 模板与 Class 参数）必须干净”一项——新增的三个 GUID（模板 `c1f4a9d6…`、Class 参数 `9d6b253e…`、Project 成员 `6a7b1b7f…`）经文件内唯一性 + 跨文件全局唯一性双重校验，未回退 v0.6.1 数据库修复。
- `net472` 对真实 x25.01.17 程序集（`D:\SC`）Release **0 错误 0 警告**（编译期即确认 `BlueprintToolBlock` 基类、`SubsystemBlockBehavior.OnUse`/`HandledBlocks`、`Terrain.ExtractContents`、`ComponentMiner.ActiveBlockValue`、`ComponentGui` 等签名可用）。
- 重打包 `.netmod` v0.8.0 SHA-256 `D1FD40CF4EE61DC74E3C9F96106DE101900C829F596134466BB40220581AC700`。随包核对：CSV 方块类名唯一（`BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock`）、`Building.xdb` 中 `ea25b78e` 仍 0 次 / Speedboat 仍 1 次、不含任何专有游戏程序集。

**重要**：Windows 编译 + 打包 ≠ 运行验证。以上证明接口签名正确、可编译、离线逻辑成立；蓝图工具在手机上的浏览、导入、落成，以及文件投递路径**全部为待验证**——桌面从未在设备上跑过一次文件读写。

**Android 7723 单人创造世界实测清单**：
1. 装 v0.8.0，进单人创造世界，加载横幅应显示 v0.8.0（不再写死）。
2. 手持蓝图工具点击 → 记下消息里打印的真实蓝图库目录；用安卓自带文件管理器在该目录放入一个合法蓝图 `.json`（文件名纯 ASCII，仅限字母/数字/下划线/连字符，≤48）。
3. 再点蓝图工具 → 应报“已载入蓝图 [1/1]「name」 尺寸 …”；切建造工具对准地面两次点击 → 应落成，撤销工具可整体回退。
4. 放入一个非法 JSON（含不支持方块 / 超界 / 坏语法）→ 应报“导入失败：<原因>”，且不污染剪贴板（随后建造工具应保持原有蓝图或提示空）。
5. 放入多份 `.json` → 连点蓝图工具应循环浏览、到末尾回绕到第一条，`[i/N]` 计数正确。
6. 建造或预检等待进行中点蓝图工具 → 应被“施工或等待区块就绪中…”挡下，不误触发导入。
若失败，请回传首条 `Warning/Error` 原文 + 完整 `Game.log`（尤其含 `DisplaySmallMessage` 里打印的真实路径，以判定 scoped storage 是否可写）。

## v0.8.1 剪贴板粘贴导入（免建目录 / 免手写文件）

v0.8.0 已闭环，但玩家仍须“建目录 / 起 ASCII 名 / 用文件管理器投递 `.json`”，触屏成本高。v0.8.1 增一条**零文件操作**入口：把蓝图 JSON 复制到手机剪贴板 → 手持蓝图工具(903)点一下即粘贴导入；剪贴板不像 JSON 或服务不可用时，自动**原样回退** v0.8.0 的 toast+文件浏览，不降级、不报错。落成仍走建造工具(901)两次点击 → 同一 `PlanAndStart`→`BuildPlanner`→`BuildTask`→撤销链，安全规则一字不改。

重要更正：v0.8.0 曾记“该 ABI 无文本框/文件选择器/对话框”——那只对**文档化的 SCNET Mod API**成立。反射真实 x25.01.17 Windows 程序集发现，游戏还暴露了若干 **public `Game.*` 内部类型**（非文档 Mod API）：`Game.ClipboardManager.ClipboardString`{get;set;}、`Game.DialogsManager.ShowDialog/Alert/Confirm/Promit`、`Game.TextBoxDialog`、`Game.ListSelectionDialog`、`Game.MessageDialog` 等。它们在 Windows 参考程序集上**编译通过**，但**安卓/7723 运行时行为未经证实**。故本版只用其中最简单、可优雅回退的剪贴板读取，且**一律包在 `GameInterop` 的 try/catch 里，绝不假设未验证接口一定可用**；对话框/文本框面板留作第二阶段（避免一次堆太多未验证 UI）。

| 项 | 结论 | 状态 |
| --- | --- | --- |
| `Game.ClipboardManager.ClipboardString`（读 OS 剪贴板文本） | 对真实 Windows x25.01.17 程序集编译通过；但非 SCNET 文档 API，7723 上是否可用、拿到的是否系统剪贴板文本无从桌面判定 | **待验证**（编译期 ABI + 真机未测） |
| 剪贴板不可用/抛异常时的行为 | `GameInterop.TryReadClipboardText` try/catch 兜底返回 null → 上层回退 v0.8.0 toast+文件浏览 | 已确认（离线逻辑）|
| `BlueprintImportService.FromString` 复用同一 `BlueprintJson.Decode` + 材料预检，空/非 JSON 形/超长/坏语法/未知材料/重复坐标/超限一律精确拒绝且 `blueprint=null` | 与 v0.8.0 导入同一 Core 校验语义，不重写解析器；离线证明失败绝不返回半成品蓝图（故绝不污染剪贴板） | 已确认（离线）|
| `BlueprintNamePolicy`：纯中文名→`bp_<FNV 哈希>`（不再统统塌成 `blueprint` 互相覆盖），撞名自动 `_2/_3`，词干≤48，`ResolveUnique` 永不返回已存在词干（不覆盖）；可读名仍存 JSON `name` | 纯逻辑，离线单测覆盖去重、不覆盖、CJK 不塌名、哈希确定性 | 已确认（离线）|
| `BlueprintStorage.Save` 自动建目录 + 唯一命名 + 不覆盖同名 | 目录/IO 依赖 `ModsManager.UserDataPath` 与设备文件系统 | 已确认（离线命名）+ **待验证**（真机 IO）|
| 安卓 SAF 系统文件选择器（`GameInterop.TryPickBlueprintFileText`） | 仅预留独立入口桩，恒返回“未接入”，不触碰剪贴板路径；待原生调用真机验证 | **不支持**（未接入，第二阶段）|

**验证与边界**：本轮改动全落在 `src/BuilderAssistant/` 及其离线测试工程，**SCIE-Port 一字未动**、快艇原型未动、既有事务安全策略未动；蓝图工具仍**从不写地形**；导入失败**绝不改内存剪贴板、绝不部分导入、绝不落坏盘**。

- 离线逻辑测试由 147 项扩到 **194/194 全通过**（新增 47 项：合法粘贴导入复现正确尺寸/名称/方块数；空文本(null/""/纯空白)拒；非 JSON 形（不以 `{` 开头）拒；超尺寸 blob（过 shape 门但未进 tokenizer）拒并留 NO 蓝图；坏 JSON 拒；重复坐标拒；`>1024` 方块拒（计数门先于坐标门）；材料预检拒未知块且同 JSON 在“全部支持”下成功；七种坏输入逐一验证“失败⇒blueprint=null”即剪贴板完整性；`BlueprintNamePolicy` 的 sanitize/纯中文不塌名/`ResolveUnique` 撞名 _2/_3 且结果必不在已存在集合/`StableHash` 确定性与 8 位十六进制）。这些断言不依赖游戏程序集或文件 IO。
- XDB 合并安全守卫 **7/7** 全通过（本轮未改任何 `.xdb`，`ea25b78e` 仍 0 次、Speedboat 仍 1，v0.6.1 数据库修复未回退）。
- `net472` 对真实 x25.01.17 程序集（`D:\SC`）Release **0 错误 0 警告**（编译期即确认 `Game.ClipboardManager.ClipboardString` 与 `BlueprintToolBlock/BuilderToolBlock/UndoToolBlock` 等签名可用；`GameInterop` 通过编译证明“能编”，不等于“真机能跑”）。
- 重打包 `.netmod` v0.8.1 SHA-256 `E71E73866B0DA2B3C603F875E6DB6989C6A1287A221FE20E45139891B1F1310C`（2,338,624 字节）。随包核对：CSV 方块类名唯一（`BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock`）、`Building.xdb` 中 `ea25b78e` 仍 0 次 / Speedboat 仍 1 次、不含任何专有游戏程序集。

**重要**：Windows 编译 + 打包 ≠ 运行验证。剪贴板读取在 7723 上是否可用、拿到的是否系统剪贴板文本，以及真机文件落盘，**全部为待验证**；桌面从未在设备上跑过一次剪贴板读或文件写。因剪贴板路径已优雅回退文件浏览，即便真机不支持剪贴板，可用版本也不被阻塞。

**Android 7723 单人创造世界实测清单**：
1. 装 v0.8.1，进单人创造世界，加载横幅应显示 v0.8.1。
2. 用任意 App 复制一段**合法**蓝图 JSON（或以文本编辑器全选复制 v0.8.0 清单里那类合法 `.json` 内容）到系统剪贴板 → 手持蓝图工具(903)点一下 → 应报“已导入并载入蓝图「name」 尺寸 …，已切换到粘贴模式。（已存入蓝图库：….json）”。若报的是“蓝图库是空的/仍为空…”说明剪贴板不可用、已回退浏览——据此判定 7723 是否支持 `ClipboardManager`。
3. 切建造工具(901)对准地面两次点击 → 应落成；撤销工具一次整体回退。
4. 复制一段**非法**内容（坏 JSON / 含不支持方块 / 超 1024 / 重复坐标）→ 应报“导入失败：<精确原因>”，且**不得**改动当前已载入蓝图（随后建造工具应保持上一个有效蓝图或提示空）。
5. 复制**两个同名**合法蓝图先后各导入一次 → 落盘文件名应为 `name.json` 与 `name_2.json`（或纯中文名对应的 `bp_xxxx.json` 与 `bp_xxxx_2.json`），**不得互相覆盖**；两份都可再浏览到。
6. 用**纯中文 name** 的蓝图导入 → 存档文件名应带可读的 `name` 字段（JSON 内）且磁盘名不再统统是 `blueprint`，两个不同中文名应得两个不同文件。
7. 剪贴板内容不变连点蓝图工具 → 应只重复播报“剪贴板内容未变，已载入…”，不重复生成新编号副本。
若失败，请回传首条 `Warning/Error` 原文 + 完整 `Game.log`，尤其注明第 2 步是走了“粘贴导入”还是回退成“文件浏览”，以判定 `Game.ClipboardManager` 在 7723 的可用性。

## v0.8.2 扩充可复制/可建造的纯立方石/砖方块（Phase A，只扩白名单）

本轮目标（用户明确指令「支持更多方块」，AskUserQuestion 定为“先只扩充纯立方方块”“优先石/砖类”）：把 `VanillaBlockPalette.SupportedPlainCubes` 从小屋已验证的 **5** 块纯立方扩到 **12** 块，让实时区域复制与导入/手写/AI 蓝图都能复现更多石/砖块。这是**白名单最小改动**：`schemaVersion` 仍 1、地形写值仍 `data=0/light=0`、**不含按格颜色**、`GameTerrainGateway`/`BlueprintJson`/`BlueprintCopier`/`Building.xdb` 均未改，联机/SCIE-Port/快艇/事务安全一字未动。

依据来源：反射 `D:\SC\Survivalcraft.exe` 得到立方族全谱（非猜测），据此只挑 `CubeBlock`/`PaintedCubeBlock` 中 **data=0 即可完整复现、无朝向/实体/相态数据位**的纯立方。**明确排除**含实体(Chest/Dispenser/Furnace)、相态(Fluid/Ice/Snow)、重力(Sand/Gravel)、蔓延(Grass/Soil/FallenLeaves)、不可破坏(Bedrock)、带朝向原木(Wood)、导线(WireThrough)、以及 AlphaTest 族(Leaves/WickerLamp/Window/FramedGlass，本轮不加)。

新增 7 块与状态：

| 方块（material key = CLR 类型名） | 族 | 类存在 / 编译 ABI | 7723 实机渲染 |
| --- | --- | --- | --- |
| BasaltBlock（玄武岩） | PaintedCube | 已确认（反编译+net472 编译） | **待验证** |
| GraniteBlock（花岗岩） | PaintedCube | 已确认 | **待验证** |
| MarbleBlock（大理石） | PaintedCube | 已确认 | **待验证** |
| SandstoneBlock（砂岩） | PaintedCube | 已确认 | **待验证** |
| ClayBlock（黏土块） | PaintedCube | 已确认 | **待验证** |
| LimestoneBlock（石灰岩） | Cube 固定贴图 | 已确认 | **待验证** |
| MalachiteBlock（孔雀石块） | Cube 固定贴图 | 已确认 | **待验证** |

安全保证（可确认）：把某名字加入白名单是**失败即止、绝不塞垃圾**的——`TryResolve` 经 `BlocksManager.FindBlockByTypeName` 解析，若该名字在真机不是已注册方块则返回 false，建造/导入会以精确原因**干净中止**，绝不会放错块或半块。故“加入白名单”本身不引入写坏地形风险，唯一未决问题是上表逐块的 7723 渲染表现。

“复制丢色”取舍（务必知悉）：`PaintedCube` 族的按格颜色不存于地形 value，Phase A 只写 `data=0/light=0`，因此**已上色**的源方块被复制/落成后会呈现**引擎默认色**。此现象对现有 Cobble/StoneBrick/Planks/Bricks 早已存在，新块只是扩大范围；忠实保留颜色需 Phase B 升 `schemaVersion=2` 加按材料 `color` + `IPaintableBlock`/地形上色 API，且那些非文档 API 必须先在真机验证——本轮明确不做。

已跑验证（本机，无设备）：
- 离线 `tests/BuilderAssistant.Tests` 净增至 **203/203 全通过**（在 v0.8.1 的 194 项基础上新增 9 项，专测“新具体方块类型名作 material key 经 `BlueprintJson` 序列化/解码逐字复现、`BlueprintImportService` 以 resolver 为唯一门控可放行或精确拒绝新块”）。这些断言不依赖游戏程序集。
- `net472` 对真实 x25.01.17 程序集（`D:\SC`）Release **0 错误 0 警告**（`Test-Environment` 哈希/2.4.0.0/net472/API1.42/SC2.4.10.6/快艇 ABI 均通过）。
- XDB 合并安全守卫回归 **7/7**（`Building.xdb` 本轮未改，仍 0 冲突；`ea25b78e` 复用缺陷未回退）。
- `.netmod` v0.8.2 SHA-256 `7FE91876B0C9A9AF93E750EC8DE0985E891207C2C925448C593C6C0ABDCD04AA`（2,339,153 字节，取代 v0.8.1 的 `E71E7386…`）。随包核对：`modinfo.json Version=0.8.2`、`BuilderAssistant.dll` 程序集版本 `0.8.2.0`、`Building.xdb` 中 `ea25b78e` 仍 0 次、CSV 方块类名仍唯一（`BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock`）、不含任何专有游戏程序集。

**重要**：Windows 编译 + 打包 ≠ 运行验证。以上只证明“这些 CLR 类存在于已验证的程序集、可编译、离线复现成立”；这 7 块在手机里是否按预期整块渲染，**全部待验证**——桌面从未在设备上落过任何一个新块。任何一块未实测前不得标“兼容/已确认”。

**Android 7723 单人创造世界实测清单（逐块）**：
1. 装 v0.8.2，进单人创造世界，加载横幅应显示 v0.8.2。
2. 对玄武岩/花岗岩/大理石/砂岩/黏土/石灰岩/孔雀石**逐一**准备一份只含该块的小型蓝图（`materials[].key` 用具体类型名，或从现含该块的真实结构复制），蓝图工具载入 → 建造工具(901)对准地面两次点击 → 应落成，且该块渲染为**完整整块**、无缺失/半块/紫黑/透明异常。
3. 复制一段含该块的结构再落回 → 类型保留、位置正确；若源块已上色，观察落成是否为默认色（预期“复制丢色”，非缺陷）。
4. 放非法/超界/含未支持块的蓝图 → 应“导入失败：<原因>”，且不污染剪贴板、不部分导入。
5. 撤销工具一次应整体干净回退。
若某块异常，回传首条 `Warning/Error` 原文 + 完整 `Game.log`，并注明是“落成”还是“复制/导入”阶段、具体哪个块；该块在本文保持**待验证**，不得标兼容。

## v0.9.0 支持带朝向方块：楼梯 / 半砖 / 栅栏 / 门（Phase B，蓝图 schema v1→v2）

本轮目标（用户明确指令「添加楼梯、栅栏、门、半砖等方块」，AskUserQuestion 定为“四类全做·所有变体”“改造生成器使用新方块”）：把 Builder Assistant 从只支持**纯立方**推进到支持**带数据位的朝向方块**——楼梯（stairs）、半砖（slab）、栅栏（fence）、门（door），覆盖其全部材料变体，并把中世纪小屋生成器改为**真正使用**这些新块。为此蓝图交换格式由 `schemaVersion=1` 升级到 **`schemaVersion=2`**。

这是一次**真正的 schema 迁移**，不是白名单扩充：每个格子现在可携带两个**可选**字段——`f` 族标签（`cube|stairs|slab|fence|door`，缺省=cube）与 `d` 该族**自有**的数据位。凡不属该格自有的、由引擎派生的状态（楼梯拐角接合、所有方块颜色）一律**不入库**（`BlockOrientation.Normalize` 剥离），延续“绝不塞垃圾/降级生成”的既有铁律。

### ABI 取证（依据来源：反编译 `D:\SCNET\Survivalcraft.exe` x25.01.17 Game 程序集，非猜测）

地形值打包 `Game.Terrain.MakeBlockValue(contents, light, data)`：contents 占 bit 0–9（`0x3FF`），light 占 bit 10–13，data 占 bit 14+；`ExtractData=(value & -16384)>>14`、`ExtractContents=value & 0x3FF`。各族 `data` 位语义（从 `StairsBlock`/`SlabBlock`/`FenceBlock`/`DoorBlock` 数据访问器与 `SubsystemFenceBlockBehavior`/`SubsystemStairsBlockBehavior`/`SubsystemDoorBlockBehavior` 邻接逻辑反推）：

| 族 | data 自有位 | Normalize 掩码 | 引擎派生（不入库）| 朝向变换 |
| --- | --- | --- | --- | --- |
| Stairs | rot[0–1] + upsideDown[2] | `0x7` | 拐角接合[3–4]、颜色[5+] | 随朝向变 |
| Slab | isTop[0] | `0x1` | 颜色[1+] | 不变（仅 isTop）|
| Fence | 四连接臂 [0]=+X [1]=−X [2]=+Z [3]=−Z | `0xF` | 引擎按邻块重算，仍保留授权掩码以便即时渲染 | 臂随旋转置换 |
| Door | rot[0–1] + open[2] + rightHanded[3] | `0xF` | — | 随朝向变；镜像翻铰链 |

朝向约定（与 `Block.GetPlacementValue` 一致）：`rot0=−Z, rot1=−X, rot2=+Z, rot3=+X`。一次顺时针 90°：`newRot=(rot+3)&3`；栅栏臂 `+X→+Z→−X→−Z→+X`。X 镜像：`newRot=(−rot)&3`，门的 rightHanded 位翻转，栅栏 `+X/−X` 互换而 `+Z/−Z` 不动。这些公式全部落在**纯 Core** `Core/Blueprints/BlockOrientation.cs`（无游戏依赖、离线可单测），`VanillaBlockPalette` 只负责“类型名→族→`MakeBlockValue` 打包”。

门是**双格方块**：蓝图/复制**只存下半格**，写入下半格后 `SubsystemDoorBlockBehavior.OnBlockAdded` 依下半格自动生成上半格，且要求下方为实心支撑。`BlueprintCopier` 会识别门上半格并计入 `SkippedDerived`（**只采下半**），否则粘贴时写入下半→引擎自动造上半→紧接着的计划上半写入会命中“目标已非空气”而中止——这是本轮修掉的真实设计缺陷。`BuildPlanner` 的格子按 Y 升序执行，保证“先下后上”。

新增支持变体（材料 key = CLR 类型名）：楼梯 9（Wooden/Cobblestone/Stone/StoneBrick/Brick/Basalt/Marble/Sandstone/Dirt StairsBlock）、半砖 9（同集 SlabBlock）、栅栏 5（Wooden/Stone/Brick/Basalt/Iron FenceBlock）、门 2（WoodenDoorBlock/IronDoorBlock），连同既有立方 12。`SupportedPlainCubes` 作为 `SupportedBlocks` 的 Cube 子集保留（向后兼容）。

安全模型**一字未改**：默认不覆盖非空气 + 显式二次确认、主线程分批写入、区块就绪预检、有界停等（transient re-mesh 暂停重试而非整体回滚）、撤销仅恢复玩家未再改动的格。旧 `schemaVersion=1` 文件（无 f/d）仍可解码、按纯立方载入，历史蓝图不受影响。

已跑验证（本机，无设备）：
- 离线 `tests/BuilderAssistant.Tests` 由 203 项净增至 **267/267 全通过**（新增 64 项：`BlockOrientation` 的 Normalize 掩码、旋转四次=恒等/−1≡+3 群律、楼梯朝向置换、栅栏臂置换、镜像对合+门铰链翻转；`BlueprintJson` schema v2 朝向格逐字往返、纯立方不发 `cube` 标签以保 v1 字节形、引擎派生位被剥离、非法族标签与 `props` 与负 `d` 精确拒绝；小屋**确实**产出楼梯 35/半砖 2/栅栏 2/门 1 且各朝向正确、门上半格确未被授权写入；整幢小屋旋转四次回到恒等、旋转后 JSON 往返朝向完好）。断言不依赖游戏程序集或文件 IO。
- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`Directory.Build.props` 设 `TreatWarningsAsErrors=true`，0 警告即编译期绑定成功——`Terrain.MakeBlockValue`/`ExtractData` 与各 `*Block` 族名可用）。
- XDB 合并安全守卫 **7/7**（本轮**未改任何 `.xdb`/CSV**：新块都是已存在的原版方块，经 `BlocksManager.FindBlockByTypeName` 按类型名解析，无需新增子系统/方块注册，故不引入新 GUID；`ea25b78e` 复用缺陷未回退）。
- 重打包 `.netmod` v0.9.0 SHA-256 `E9281514FB57884BE5EF63E73AC3C7C4B8A0334F7D53A97A108F208F35EDA04E`（2,342,108 字节，取代 v0.8.2 的 `7FE91876…`）。随包核对：`modinfo.json Version=0.9.0`、`BuilderAssistant.dll` 程序集版本 `0.9.0.0`（FileVersion `0.9.0.0`，ProductVersion `0.9.0+…`，无 `0.8.2` 残留）、CSV 方块类名仍唯一、不含任何专有游戏程序集。

**重要**：Windows 编译 + 打包 ≠ 运行验证。以上只证明“这些族名存在于已验证程序集、可编译、朝向数学离线成立、蓝图能无损往返”；楼梯/半砖/栅栏/门在 7723 手机上**是否按朝向正确渲染、门是否自动补上半格、栅栏是否正确接连**，**全部为待验证**——桌面从未在设备上落过任何一个朝向方块。任一变体未实测前不得标“兼容/已确认”。

**Android 7723 单人创造世界实测清单（逐族）**：
1. 装 v0.9.0，进单人创造世界，加载横幅应显示 v0.9.0。
2. 内置小屋：建造工具(901)对准平整地面两次点击 → 应整幢落成，檐口呈**楼梯斜坡**、正面有**木门**、窗下有**半砖窗台**、屋脊两端有**栅栏**；撤销一次应整体干净回退。
3. 门：落成后正面门洞应显示**完整两格门**（下半由蓝图写、上半由引擎自动生成），若只见下半而上半为空/异常，即 `SubsystemDoorBlockBehavior.OnBlockAdded` 在该机未触发——回传日志，标注**待验证**。
4. 复制往返：对一段含楼梯/半砖/栅栏/门的真实结构做两角复制 → 蓝图 JSON 应含 `f`/`d`；再落回 → 朝向、门的两格、栅栏接连应与源**目视一致**。
5. 旋转/镜像：同一蓝图切不同朝向落成 → 楼梯高边、门开向应随整体转动（不是逐格乱转）。
6. 非法/超界/含未支持块 → 应“导入失败：<原因>”，不污染剪贴板、不部分导入。
若某族/某变体异常，回传首条 `Warning/Error` 原文 + 完整 `Game.log`，注明阶段（落成/复制/导入）与具体方块；该变体在本文保持**待验证**，不得标兼容。

## v0.10.0 参数化建筑生成引擎（BuildingSpec → BuildingComposer → Blueprint）

本轮目标（用户明确指令）：把手写的固定 `MedievalCottageGenerator`（逐格硬编码坐标）升级为一个**参数化、模块化、可扩展**的建筑生成引擎——“通过修改少量 `BuildingSpec` 参数得到不同尺寸与布局的建筑，而不是继续依赖手写固定方块坐标”。本轮**只改 `src/BuilderAssistant` 纯逻辑层 + 测试 + 文档**，不动 SCIE-Port、不动快艇、不重写 `WorldEditRuntime`、不改任何 `.xdb`/CSV。

### 分层与数据流

引擎落在**无游戏依赖**的 `Core/Building/`（可离线单测），复用既有 `Core/Blueprints`（`BlueprintBuilder`/`Blueprint`/schema v2 朝向）与既有 `BuildPlanner → BuildTask → TransactionHistory` 执行链；`Features/Generators` 仅加两个薄适配器，把 `IBuildingGenerator` 契约桥到引擎，因此建造工具与注册表**接口一字未改**。

- `BuildingSpec`：可序列化的纯数据参数（`Type` 建筑类型、`Width/Length`、`Floors` 层数、`WallHeight` 层高、`Roof` 屋顶类型 Hip/Gabled/Flat、`Seed` 随机种子、`HasChimney`、`WindowDensity` 0–100、`Materials` 材料档）。几何约定：`FloorSlabY(s)=s*(WallHeight+1)`，墙基 = 板顶 +1，屋顶从 `FloorSlabY(Floors)` 起。
- `BuildingSpec.Validate()`：**生成前**逐条硬校验并汇总所有问题（绝不抛异常、绝不留半成品）：宽高 ∈ [5,64]、层数 ∈ [1,4]、层高 ∈ [2,8]、窗密度 ∈ [0,100]、估算总高 ≤ 64、每个材料槽必须在 `MaterialCatalog` 已知键内、`EstimateBlockCount()` 保守上界 ≤ 1024（每事务上限）、双层住宅需 `Floors≥2` 且 `≥7×7`。非法/超预算规格**在写任何一格之前**被拒绝，不生成蓝图、无死循环。
- `DeterministicRandom`：xorshift32 整数实现，跨 net472/net8/Android **逐位一致**（不用 `System.Random`，因其实现不保证跨运行时确定）。同一 `(spec, seed)` 输出字节级相同。
- `MaterialCatalog`：**单一事实源**（游戏无关），逻辑键 → `Entry{类型名, 族}`。`VanillaBlockPalette.KeyToTypeName` 现由它派生（新增逻辑键无需再手改调色板），离线校验器与运行时解析器**不可能漂移**。为此在 `BuildingMaterials` 追加纯新增键 `InteriorWall/SupportBeam/InteriorStairs/StoneRailing/FlatDeck`（旧键值原样保留）。
- 组件（共享一个 `BuildingContext`，按**固定顺序**运行，靠 `BlueprintBuilder` 后写覆盖先写实现“在成品墙上开门洞、在成品楼板上打楼梯井洞”）：`FoundationGenerator`（每层楼板/地面）、`WallGenerator`（逐层外墙环 + 角柱 + 顶部圈梁）、`StairGenerator`（`Floors≥2` 时的双列折返楼梯井，冲掉目标楼板留出通行洞、装侧面栅栏扶手）、`OpeningGenerator`（居中入户门**不随机**、逐层四立面窗 + 窗台半砖）、`FloorPlanGenerator`（按种子在内墙位置切十字隔墙，门列与楼梯列留洞）、`RoofGenerator`（Hip/Gabled/Flat 三式，檐口楼梯按朝向、山墙填充、平屋顶女儿墙栅栏）、`DecorationGenerator`（烟囱、屋脊饰、室内家具）。
- `BuildingComposer.Compose(spec,name)`：唯一入口 `BuildingSpec → Blueprint`。流程 = 校验 → 建上下文 → 按序跑组件 → `ToBlueprint(name, 2)` → 跑独立校验器 → 返回 `BuildingGenResult`（蓝图 + 规格结果 + QC 结果 + 族/材料计数 + `Summarize()`）。
- `BuildingValidator`：**独立 QC**，从**已产出的格子**反推事实（而非组件的意图），逐条报告：非空与预算/单轴、占地= `Width×Length`、坐标唯一、每键可解析且族匹配目录、入口门唯一且下方有支撑/上方留空/内侧可通行、每层外壳中环在中缝无缺口、内部为空腔且入口经水平洪水填充可达足够大连通房间（隔墙未封死入口）、多层每道层界都有楼梯且楼板有通行洞、整体为**单连通分量**（无孤立/悬空块）。难以自动确证的（楼梯在真机上是否可攀爬、家具人体工学）用**显式负向测试**兜底，而非乐观启发。

### 两种建筑（均经引擎产出，非硬编码坐标）

- 参数化小屋 `cottage_param`：默认 9×11、单层、Hip 屋顶——**沿用用户已熟悉的形状**；改参数即变尺寸/屋顶/窗。实测 480 格，QC 通过。
- 两层住宅 `house_two_story`：**新建筑**，默认 9×9、两层、Gabled 屋顶。实测 616 格（589 立方/23 楼梯/2 半砖/1 栅栏/1 门），**两层真能用**：逐层楼板、承重外壳 + 角柱、可通行的折返楼梯井（打开上层楼板）、四立面窗、山墙轮廓、室内隔墙 + 家具——不是两个空心盒叠放。QC 通过。

全部只用已在 v0.9 反编译取证过的族/类型（Planks/石砖/鹅卵石/砖/玻璃立方、WoodenStairs、StoneSlab、Wooden/StoneFence、WoodenDoor 双格）。不可靠特性没有伪装成完成：楼梯/半砖/栅栏/门的**在设备渲染与连通**仍标 **待验证**。

### 安全与兼容（未回退）

`BuildPlanner/BuildTask/TransactionHistory` 语义不变：默认不覆盖实心玩家方块、单事务 ≤ 1024、单轴 ≤ 64、单批 ≤ 32、区块就绪预检、取消、失败整体回滚、有界停等续跑、编辑感知撤销——生成蓝图与手写小屋走**同一条**落建/撤销路径，离线测试用 `FakeTerrain` 证明“生成 → 计划 → 分批落建 → 撤销复原”全程成立且撤销精确恢复全部格。`schemaVersion=1` 导入兼容保持（引擎只发 v2，旧文件仍按立方解码）。中世纪小屋仍是注册表 `Default[0]`，输出**逐字节不变**，新旧并存为纯**追加**。

### 已跑验证（本机，无设备）

- 离线 `tests/BuilderAssistant.Tests`：由 267 净增至 **334/334 全通过**（+67：注册表默认小屋字节级回归护栏、规格边界/总高/预算/双层前置条件的正负例、默认小屋/双层住宅生成且 QC 通过并打印族计数、改少量参数得不同尺寸且更大规格→更多方块、同种子字节级一致 / 换种子仍合法且布局不同、`BuildingMaterials↔MaterialCatalog` 双向对等且生成蓝图键全可解析、生成蓝图 JSON v2 逐字往返、生成小屋走计划→落建→撤销、以及六例**校验器负向夹具**：门被堵、外壳缺口、孤立悬空块、双层缺楼梯井、占地不符、未知材料——逐例证明规则确实触发）。断言不依赖游戏程序集或文件 IO。
- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`TreatWarningsAsErrors=true` 下 0 警告 = 调色板改由 `MaterialCatalog` 派生后仍能编译绑定）。
- XDB 合并安全守卫通过（本轮未改任何 `.xdb`/CSV，未新增任何 GUID；新逻辑键都映射到已存在的原版类型名）。方块类名仍唯一（`BlueprintToolBlock/BuilderToolBlock/SpeedboatBlock/UndoToolBlock`）。
- 重打包 `.netmod` v0.10.0 SHA-256 `823A15929970A8ADB947B7262A40C7921DB69DD9BBEC1B271A74E80E5E71D05A`。随包反射核对：`modinfo.json Version=0.10.0`、`BuilderAssistant.dll` `AssemblyVersion=0.10.0.0`、`FileVersion=0.10.0.0`、`ProductVersion=0.10.0+…`，不含任何专有游戏程序集。

**重要**：Windows 编译 + 打包 ≠ 运行验证。以上只证明“参数化引擎离线可编译、可确定复现、QC 与负向夹具成立、生成的蓝图能无损往返并走通既有落建/撤销链”。参数化小屋 / 两层住宅在 7723 手机上**是否按朝向正确渲染（楼梯、半砖、栅栏接连、门自动补上半格）并真正可上下通行**，**全部为待验证**——桌面从未在设备上落过任何一幢参数化生成的建筑。

**Android 7723 实测清单（待后续接入选择 UI 后执行）**：1) 装 v0.10.0，横幅显示 v0.10.0。2) 由 `cottage_param`/`house_two_story` 生成 → 落成，目视尺寸/屋顶/窗与参数相符。3) 两层住宅：可经楼梯井走上二层（验证设备侧楼梯连通），正面为完整两格门。4) 同 `(spec,seed)` 两次生成应完全相同；换 seed 窗/隔墙/装饰应不同但结构完好。5) 撤销 → 整体干净回退。任一异常回传首条 `Warning/Error` 原文 + 完整 `Game.log`，注明阶段（生成/落成/撤销）与具体方块；相关项在本文保持**待验证**，不得标兼容。

## v0.10.1 解除联机限制（主机可建，客户端拒绝）

本轮驱动（用户明确指令「我想要实现联机时房主装别人没装，虽然别人看不到这三个方块，但是可以看到通过这三个方块生成的建筑，所以解除联机限制，并校验」）：把建造 / 撤销 / 蓝图工具的权限从「仅单人」放宽为「单人或联机房主可自动建造，仅拒绝非权威的联机客户端」，并补校验。

代码改了什么（范围严格限定在 Builder Assistant）：`WorldEditRuntime` 的闸门方法由 `IsSinglePlayer` 改名为 `CanMutateWorld`，判定从「非 `WorkType.Local` 一律拒」改为「放行 `WorkType.Local`（单人）与 `WorkType.Server`（本机为联机房主），仅拒绝 `WorkType.Client`；未知值一律按客户端拒绝（防御）」；三个入口点（`OnBuildTool`、`OnUndoTool`、`OnBlueprintTool`）同步改调用新方法，拒绝时给出清晰提示「自动建造需在单人世界或作为联机房主时使用…」。为让该判定可离线单测，新增无游戏依赖的 `Core/Safety/TerrainAuthority`：以纯枚举 `WorldAuthority{SinglePlayer,Host,RemoteClient}` 镜像游戏角色，`IsWritable` 只对 `SinglePlayer`/`Host` 返回真；`WorldEditRuntime.MapAuthority` 把实时游戏 `Game.NetWork.WorkType` 映射进该纯枚举。加载器 `__ModInitialize` 日志与 `modinfo.json` 描述里「仅在单人」的旧措辞一并更正，版本号 `0.10.0 → 0.10.1`。

代码没改什么：计划→校验→分批执行→记录撤销的整条安全管线、`BuildSafetyLimits` 的 1024/32/64 限额与 Y∈[0,256)、v0.10.0 参数化引擎、`WorldEditRuntime` 其余逻辑、以及任何 `.xdb`/CSV/GUID 全部一字未动（本轮不新增方块或子系统，故不引入新 GUID，XDB 合并安全守卫不受影响）。

ABI 取证（非猜测）：`Game.NetWork.WorkType` 经对 `D:\SCNET\Survivalcraft.exe`（x25.01.17）反射确认为三值 `{ Local, Server, Client }`，`Game.NetWork.CommonLib.WorkType` 返回当前实例角色；`Local`=单机自持世界，`Server`=本机为世界权威房主，`Client`=已连接的非权威远端。放行 Local+Server、拒绝 Client 正是据此。

本机已跑验证（无设备）：
- 离线 `tests/BuilderAssistant.Tests` 由 334 净增至 **343/343 全通过**。新增 `TestTerrainAuthorityGate`（断言 `SinglePlayer`→可写、`Host`→可写、`RemoteClient`→拒绝）与 `TestBuildEmitsOnlyVanillaBlocks`（断言 `MaterialCatalog` 绝不会把任何材料键解析成 Mod 自定义工具方块 CLR 名 `BuilderToolBlock/UndoToolBlock/BlueprintToolBlock/SpeedboatBlock`，且默认小屋与两层住宅的**每一格** material key 都在 catalog 内可解析为原版方块——即落建只写原版方块、从不把 900/901/902/903 写进世界）。
- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`Directory.Build.props` 设 `TreatWarningsAsErrors=true`，能编译即成功绑定——`Game.NetWork.WorkType.Server`/`.Client` 两个 switch 分支可解析即为 ABI 取证）。
- 重打包 `.netmod` v0.10.1，SHA-256 `B3CE449408DD5637623AB9F91BD8BCF135E619BB8366D976D2F66A7DB1A040ED`；随包核对：解压 netmod 反射内嵌 `BuilderAssistant.dll` = `AssemblyVersion 0.10.1.0` / `FileVersion 0.10.1.0`，`modinfo.json Version=0.10.1`，方块类名仍唯一。

**核心结论与诚实边界**：本轮「房主建、未装 Mod 的人也能看到建筑」的前提在架构上是**成立**的——生成的每一格都是所有客户端本就认识的原版方块（工具方块 900–903 只是手持物品、经离线测试证明从不作为世界内容写入），因此未装 Mod 的客户端理论上应能经**普通区块同步**看到落成结构。但**房主侧直接改地形能否真正传播到未装 Mod 的客户端，尚未验证，且无法从这台 Windows 证成**：桌面从未做过两台真机联机。按 AGENTS.md「没有证据时不得假定客户端修改会同步」，主机→非装 Mod 客户端的可见性一律标注 **待验证**，在两台真机实测通过前**不得**标「兼容/已确认」。

**两台真机联机验证协议（务必先备份，用可丢弃的新建世界；禁止直接拿玩家主存档）**：
1. 主机设备：装 v0.10.1，新建单人测试世界→另存/开房，作为联机房主。加载横幅应显示 v0.10.1。
2. 客户端设备：**不装**本 Mod，正常加入主机开的房。
3. 主机权限：主机切到建造工具（901）对准平整地面两次点击 → 应能整幢落成（证明 `WorkType.Server` 已放行）。
4. 客户端拒绝：同一客户端设备若装了 Mod 后以 `WorkType.Client` 身份点建造/撤销/蓝图工具，应弹出「需在单人世界或作为联机房主时使用…」并被拒，不改动世界。
5. 可见性（本轮关键待验项）：在**未装 Mod 的客户端**上观察主机落成的小屋 / 两层住宅是否出现、是否为正确的楼梯 / 半砖 / 栅栏 / 门朝向与两格门（门上半由引擎自动补）。若客户端完全看不到 → 说明主机直写地形未经区块同步下发，须记录该结论并保持「待验证 / 不标兼容」。
6. 撤销：主机撤销 → 世界应干净回退，且未装 Mod 的客户端上该建筑应随之消失。
7. 若任一步异常或不同步，回传首条 `Warning/Error` 原文 + 主机与客户端各自完整 `Game.log`，注明阶段（落成/撤销/同步）与设备角色（Server/Client）。在本文档中，主机→非装 Mod 客户端的建筑可见性保持**待验证**，实测通过前不得升级为「已确认」。

## v0.11.0 可视化建筑工作台（Visual Building Workbench，纯追加）

本轮驱动（用户明确指令）：让玩家**不改代码**就能在触屏上「选建筑 → 调少量参数 → 设朝向 → 看占地预览 → 重新生成 / 预览 / 确认 / 取消」，把 v0.10.0 的参数化引擎接进一个可操作的游戏内入口。范围严格限定：只新增 Builder Assistant，不动 SCIE-Port、不动快艇、不破坏既有 901/902/903 工具、不改参数化引擎 / 蓝图导入复制 / schemaVersion=2 / 撤销 / 延迟回滚 / 计划→执行→撤销管线 / 1024·32·64 限额。

**分层（延续三层结构，Core 保持零游戏引用）。** 交互大脑全部落在新的、游戏无关、可离线单测的 `Core/Workbench`：`BuildingWorkbench`（状态机：选择 → 参数循环 → 生成 → 预览 → 确认闸，绝不写地形）、`BuildingSelectionService`（小屋 / 两层住宅 / 当前导入蓝图三选项的目录）、`BuildPreviewModel` + `BuildPreviewComposer`（只读占地预览，经**未改动的** `BuildPlanner.Plan` 推导）。游戏侧只加**薄适配**：`WorkbenchToolBlock`（物品 904，玻璃纹理槽 15——复用已验证槽位而非未验证槽位，因无法确认新槽位在 7723 能解析；与 903 共用玻璃外观仅是观感问题、两个不同方块索引共用一个纹理工位无害）、`SubsystemWorkbenchToolBlockBehavior`（OnUse 主线程点击 → 会话）、`WorkbenchSession`（双手势触屏驱动）。`WorldEditRuntime` **未被重写**，只追加只读闸面：`Palette`（把实时调色板作为只读解析器暴露给预览）、`ClipboardBlueprint`（把当前剪贴板蓝图作为“已导入”选项）、`IsBusy`（施工/等区块期间拒绝插入）、`CurrentAuthority()`（复用既有 `MapAuthority(Game.NetWork.CommonLib.WorkType)`）、`WorkbenchOriginFor`（复用与手动建造**完全相同**的落点算术，保证预览锚点==落成锚点）、`WorkbenchBeginBuild`（把确认后的 `BuildStartDescriptor` 直接交回既有 `BeginBuildBlueprint → PlanAndStart → BuildTask → undo` 路径——不新增第二条执行管线），并在 `ResetSession()` 里接 `WorkbenchSession.Reset()` 使新世界从第一步干净开始。

**触屏双手势（不依赖键盘 / 鼠标悬停 / 桌面专用路径）。** 手持 904：**点击天空**（交互射线未命中方块）循环当前步骤的旋钮；**点击地面**（射线命中方块）确认该步并前进。步骤序列：选择 → 宽 → 长 → 层数 → 层高 → 屋顶 → 随机种子 → 朝向 → 落点预览 → 确认建造。选为**导入蓝图**时自动跳过参数旋钮（固定形状，尺寸/层/屋顶/种子不适用，绝不伪装可用）。落点步用与建造相同的算术算出锚点，跑**只读**占地预览并播报尺寸 / 占地格数 / 高度区间 / 主门朝向 / 方块数 / 允许或被拒；确认步在放行前用**最新地形 + 当前权限**再跑一遍规划器，区块卸载或预览后被占用的格都会在此干净中止且**不写任何一格**。天空点击在预览/建造步用作「返回上一步」，无独立取消按钮也能反悔；世界层面的取消/撤销仍用 902 撤销工具。

**预览与 UI API 的取证结论（诚实边界）。** Phase-1 只读占地轮廓**已实现**且预览面积按构造恒等于最终建造面积（同一规划器、同一有效蓝图的一次推导）。Phase-2 的**透明实体投影未做**：反编译确认 x25.01.17 暴露了一整套 public UI 层（`Game.Dialog`/`DialogsManager` 的 `ShowDialog/Confirm/Alert/Promit`、`ListSelectionDialog`/`TextBoxDialog`/`MessageDialog`、widget 类、`ComponentGui.DisplayLargeMessage/DisplaySmallMessage`、`ComponentBlockHighlight`（含 `NearbyEditableCell` 与 `DrawOutlineHighlight` 轮廓高亮））——但「在引用程序集里是 public」不等于「在 7723 Mod 沙箱里可安全挂载」，按 AGENTS.md 未验证不得假定可用，故本轮**一律标待验证**，改走已验证可用的 `ComponentGui.DisplaySmallMessage` toast 回退 + 双手势，绝不把未验证的对话框/幽灵渲染伪装成已完成、也不 place-then-delete 假预览、绝不为预览改动真实世界。

**安全保证（离线逐项断言，共新增 12 个 `TestWorkbench*` 方法）。** 预览后改参或旋转会**静默失效**待确认（版本 token + stale 标志，`TryBeginBuild` 拒绝）；被拒的参数改动**不摧毁**上一个有效建筑（`RegenerateInternal` 失败时保留旧 `_blueprint`、不清 `_draftDirty`）；预览阶段与预检闸**只读**、从不调 `SetCellValue`；建造前对当前地形**重规划**，被占/卸载/越界即拒；权限未退化（`TerrainAuthority`：仅 `SinglePlayer`/`Host` 可写，`RemoteClient` 恒拒，UI 无法绕过）；同 seed 生成字节级一致、换 seed 布局变而结构完好；四向顺时针旋转为群律（四次=恒等），复杂带朝向（门）随蓝图一起旋转、四次后回原朝向；工具方块 900–904 绝不作为世界内容写入。

**构建 / 校验。** 离线逻辑测试由 343 增至 **379/379 全通过**（新增工作台选择目录 / 参数改尺寸 / 同 seed 一致·换 seed 变 / 四转恒等 / 复杂朝向旋转 / 预览面积==建造面积 / 预览绝不写地形 / 改参后确认失效 / 建造前地形变化被拒 / 非法参保留旧建筑 / 取消还原 / 权限未退化）。`net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`TreatWarningsAsErrors`+`GenerateDocumentationFile`，编译进游戏程序集即对新用到的 ABI 做编译期取证）。XDB 合并安全：为 904 新增**三个全新、全局唯一**叶子 GUID（SubsystemTemplate `ea587f51-7107-4b49-8463-94b22b19e435`、Parameter Class `e6ec1222-74be-4068-a953-463a08bfdc56`、MemberSubsystemTemplate `69311737-1b70-4ccd-a7a3-2cdc88e3c3a6`，均 `node crypto.randomUUID()` 新生成、非手抄；仍复用原版 `BlockBehaviors` 00c97f0f 与 `Project` 85023bf8），打包守卫通过；CSV 新增 `WorkbenchToolBlock`（DisplayOrder 204，CraftingId `builderassistant-workbenchtool`），方块类名仍唯一。重打包 `.netmod` v0.11.0 SHA-256 `A81703CBE442C6153078E52CD1C53DD013F1D55947916BDAC7CBD0917A67504B`（2,361,366 字节）；随包反射核对：`BuilderAssistant.dll` `AssemblyVersion=0.11.0.0`、`FileVersion=0.11.0.0`、`ProductVersion=0.11.0+…`，`modinfo.json Version=0.11.0`，随包 `Building.xdb` 含 `WorkbenchToolBlockBehavior`，不含任何专有游戏程序集。

**Android 7723 实测清单（真机验证前全部为待验证，不得标兼容/已确认）：** 1) 装 v0.11.0，加载横幅应显示 v0.11.0，能进新建单人创造世界。2) 手持 904 不与其他 Mod 的方块索引冲突（SCNET 无全局第三方索引注册表，904 是否撞车须真机确认）。3) **点击天空 vs 点击地面的射线区分**在触屏上是否可靠（`RaycastMode.Interaction` 命中/未命中判定）。4) 各步 `DisplaySmallMessage` toast 在不同分辨率下可读、不遮挡原生控件。5) 走完选择→调参→生成→预览：占地播报的尺寸/面积/主门朝向与实际落成一致（预览面积==建造面积须在真机复核）。6) 预览后改参或旋转 → 再确认建造应报「确认已失效」并要求重新预览。7) 预览通过、确认建造 → 走完整安全管线、可经 902 整体撤销。8) 生成的带朝向块（楼梯/半砖/栅栏/门双格自动补上半/栅栏接连/楼梯可攀爬）在设备侧渲染与行为同 v0.9.0/v0.10.0 一并复核。9) 联机：主机（`WorkType.Server`）可建、客户端（`WorkType.Client`）被拒；且主机经工作台生成的**原版方块**建筑能否经普通区块同步**真正显示在未装 Mod 的客户端**仍待两台真机联机实测（与 v0.10.1 同一未决项）。任一异常回传首条 `Warning/Error` 原文 + 完整 `Game.log`，注明阶段（选择/调参/预览/落成/撤销/联机）。

**本轮明确不做（及原因）：** Phase-2 透明实体幽灵投影——依赖未验证的 Android 渲染/高亮 API；原生 `Dialog`/`ListSelectionDialog`/滑块式选择器——`public-in-reference ≠ Mod 沙箱可安全挂载`，须先真机取证再上，现以 toast+双手势安全回退；独立「取消/还原」按钮——触屏无稳定原生按钮挂载点，改以天空点击回退导航 + 902 撤销覆盖世界级取消；`ComponentGui.DisplayLargeMessage` 大图预览——未真机验证。

**下一步建议：** 真机取证原生 UI 挂载点与 904 索引后，把当前 toast 双手势升级为触屏优先的选择/参数对话框（`ListSelectionDialog` 或自建 widget），并补 Phase-2 轮廓/透明投影渲染；再把工作台与蓝图库/剪贴板导入统一到一个「生成或导入 → 预览 → 落成」的单一触屏流程里。

## v0.11.1 联机连接拒绝根因取证（纯文档 + 加载器多一行说明，不动校验链）

### 用户报的错

房主装 `BuilderAssistant.netmod`，普通客户端未装该 Mod，加入时客户端弹：

```
[连接拒绝]资源包FastDebug校验不通过
[客户端]客户端没有安装服务器Mod[Builder Assistant 建筑助手:0.10.1]
```

### 反编译取证（`ilspycmd --disable-updatecheck -t <Type> D:\SCNET\Survivalcraft.exe`，x25.01.17 Windows 发布包）

**真实拒绝点在服务端**，代码路径完全在 SCNET 游戏本体里、与 Builder Assistant 无关：

- `Game.NetWork.Packages.ConnectionRequestPackage.Handle(projectNet, netNode, isServer)`（服务端处理加入请求）→ `AcceptAclient(token, netNode, ConnectionError, ...)`。
- `AcceptAclient` 里做**两组双向 for 循环**（源码引用：`Survivalcraft.exe::Game.NetWork.Packages.ConnectionRequestPackage.cs` 反编译行 ~151–~171）：
  1. `foreach (ModEntity info in modInfos)`（客户端上报的 mod 列表）：`modList.Find(x => x.Equals(info))` 找不到就 append `"服务器没有安装客户端Mod[<Name>:<Version>]"`；找到了但 `modEntity.ResourcesMd5 != info.ResourcesMd5 && info.modInfo.PackageName != "survivalcraft"` 就 append `"资源包<Name>校验不通过"` + `[服务端]<md5>` + `[客户端]<md5>`。
  2. `foreach (ModEntity item in modList)`（服务端 `ModsManager.ModList`）：客户端上报 `modInfos` 里找不到就 append `"客户端没有安装服务器Mod[<Name>:<Version>]"`。
- 后面还有一道数量硬闸：`else if (modInfos.Count != modList.Count)` → `"客户端Mod数量和服务器Mod数量不一致"` + 逐条 `[服务器]n.Name:Version` + `[客户端]n.Name:Version` dump。
- 累积错非空即 `netNode.SendWriterFromPackage(new ConnectionRejectPackage(ConnectionError.ToString()), ...)`，服务端 `Log.Information("Received connection request from <ip>, rejected -- <reasons>")`，客户端把整个 `ConnectionError` 显示出来——用户看到的两行错误正是这段代码里两条 `AppendLine` 的**逐字串**。

**Mod 元数据面**（`ilspycmd -t Game.ModInfo D:\SCNET\Survivalcraft.exe`）：

```csharp
public class ModInfo {
    public string Name;
    public string Version;
    public string ApiVersion;
    public string Description;
    public string ScVersion;
    public string Link;
    public string Author;
    public string PackageName;
    public List<string> Dependencies;
}
```

只有这九个字段。**没有** `ServerOnly` / `ClientOptional` / `Advertise=false` / `SyncMode` 之类可以让一个 mod 只对服务端加载、对客户端隐藏的标志位。`ModEntity.IsSystemMod` 是 virtual 属性，但 `AcceptAclient` 里根本没读它——即便把它 override 为 `true`，Mod 仍会进 `ModsManager.ModList`、仍会被服务端计入 `modInfos.Count` 与逐条比对。结论：**SCNET x25.01.17 的 Mod 加载/联机会话协议不存在"服务端专用 Mod"这个概念**，与 Builder Assistant 的实现无关，也不是本 Mod 可以"绕过"的（AGENTS.md 明确禁止伪造 mod 列表 / 修改校验结果 / 跳过资源完整性验证）。

**Mod 相等定义**（`Game.ModEntity.Equals`）：

```csharp
public override bool Equals(object obj) {
    if (obj is ModEntity modEntity) {
        if (modEntity.modInfo.PackageName == modInfo.PackageName)
            return modEntity.modInfo.Version == modInfo.Version;
        return false;
    }
    return false;
}
```

即 `(PackageName, Version)` 二元组。**同 Mod 名不同版本 → 视为两个不同 Mod**；两条独立错误（一条 `客户端没有安装服务器Mod[BA:x.y.z]`、另一条 `服务器没有安装客户端Mod[BA:x.y.z]`）在版本漂移时可能同时出现。

**资源包哈希**（`Game.ModEntity.ResourcesMd5` + `ConnectionRequestPackage.AcceptAclient`）：同 `PackageName+Version` 情况下若 `ResourcesMd5` 不等且非 `survivalcraft` 内置项，报 `资源包<Name>校验不通过`。

### 用户看到 `资源包FastDebug校验不通过` 的独立成因

FastDebug 是 SCNET 内置的**基础设施 Mod 实体**（`Game.FastDebugModEntity`，`ModInfo.PackageName = "com.fastdebug"`）。它在 `ModsManager` 初始化时**无条件**被塞进 `ModListAll`。`Game.NetWork.ModFileService.Utils.GetModInfoDatas()` 第一行就是：

```csharp
foreach (var fModFile in ((FastDebugModEntity)modList.Find(px => px.modInfo.PackageName == "com.fastdebug")).FModFiles) { ... }
```

即 FastDebug 承担「枚举所有 `.netmod` 文件、维护 `FModFiles` 字典」的**目录索引**角色。`AcceptAclient` 会把 FastDebug 视作**一个普通 mod** 参与 `modInfos.Count` / `PackageName+Version` / `ResourcesMd5` 三重比对。用户看到 `资源包FastDebug校验不通过` 意味着：**两台设备的 FastDebug `.netmod` 文件本身的 `ResourcesMd5` 不等**。这**与 Builder Assistant 完全无关**，最常见的两个原因：

1. 两台设备来自**不同 7723 渠道包版本**（例如一台 x25.01.17、另一台是更新的 7723 重打包），或一方是官方 APK、一方是 7723 重打包，FastDebug 的 Assets 与内置 DLL 会不同。
2. 其中一台 FastDebug 文件被改过、部分解压失败或被其他 Mod 覆盖（FastDebug 承担 `.netmod` 文件索引，被污染后其自身哈希也会漂）。

**修复路径**（属于**用户端**运维，不由 Mod 代码负责）：两台设备必须从**同一渠道包 + 同一版本**重装 SCNET（含 FastDebug），保证两端 FastDebug `.netmod` 文件**字节级相同**。Builder Assistant 依 AGENTS.md 铁律**不会**、也**不能**通过改自己或改 FastDebug 让这条校验"看起来通过"。

### 游戏自带的"客户端自动下载 Mod"通路（`Game.NetWork.ModFileService`）

x25.01.17 **确实有**原生 mod 分发能力：

```csharp
namespace Game.NetWork.ModFileService;

public static class ModFileServer {
    public static HttpListener listener = new HttpListener();
    public static List<ModInfoData> ServerModInfoList = Utils.GetModInfoDatas();
    public static string ServerModInfoData = JsonConvert.SerializeObject(ServerModInfoList);
    public static void StartServer(string address) { /* 每个 .netmod 暴露 /{modMd5}/ */ }
}

public static class ModFileClient {
    public static void DownloadModAndJoinServer(string address, IPEndPoint ep, string pwd) { ... }
    public static async void StartClient(string address, IPEndPoint ep, string pwd) {
        // GET address → 得到 List<ModInfoData>
        // Utils.ModInfoListsHaveSameMd5s(本地, 远端) 若 true 直接切 GameLoading 屏连接
        // 否则 Utils.CacheAllModFile() → 对每个不匹配的 mod CopyCachedMod 命中缓存 或 DownloadMod / MultithreadDownloadMod
        // 下载完成后 SettingsManager.WillEnterServer / WillEnterServerPwd 保存、GameRestarter.RestartGame() 让新 mod 集在下次启动加载
    }
}

public static class Utils {
    public static string ModFileDirectory = Storage.GetSystemPath(ModsManager.ModsPath);
    public static string CacheModDirectory = Storage.GetSystemPath("app:/ModsCache");
    public static bool ModInfoListsHaveSameMd5s(List<ModInfoData> a, List<ModInfoData> b) {
        if (a.Count != b.Count) return false;
        // 按 modMd5 排序后逐条比对
    }
}
```

`ModInfoData` 字段：`modName`（文件名，形如 `BuilderAssistant.netmod`）、`modMd5`（`GetModMd5(FileInfo)` = 读全文件后 `ModsManager.GetMd5(bytes)`）、`modSize`、`modUrl`、`downloadThread`（多线分片下载）。

**含义**：如果房主侧 `ModFileServer.StartServer(address)` 已被 SCNET 启动、监听端口可达，客户端**从服务器列表点加入**（走 `ModFileClient.DownloadModAndJoinServer`）会**自动**把 `BuilderAssistant.netmod` 拉进自己的 `NetMods/`，然后重启游戏再连上来——所有参与方最终都会加载同一个 Mod，`AcceptAclient` 通过。这就是「房主装、其他人不预装也能加入」的**唯一游戏内合规路径**。

**Android 7723 待验证清单**（本 Mod 无法从桌面证明）：

1. 7723 Android 客户端在房主开房时**是否**真的启动了 `ModFileServer.HttpListener`？绑定的地址是内网 IP + 端口还是 `127.0.0.1`？端口是否被 Android 系统或厂商 ROM 防火墙拦截？
2. 客户端从服务器列表点加入**是否**走的是 `ModFileClient.DownloadModAndJoinServer`，还是直接连 `IPEndPoint` 触发 `ConnectionRequestPackage`？（前者是完整 mod 分发流程、后者会直接被 `AcceptAclient` 拒。）UI 上这两个入口是否合并、是否可关？
3. `Utils.ModFileDirectory = Storage.GetSystemPath(ModsManager.ModsPath)` 在 Android scoped storage 下**能否**被应用自己写入（非 root）？`File.Copy` / `FileStream(FileMode.Create)` 是否会因权限或只读挂载失败？
4. `GameRestarter.RestartGame()` 在 7723 上能否真正重启（还是仅关闭 Activity 需玩家手动点开）？
5. `Utils.GetModInfoDatas` 依赖 `ModList.Find(px => px.modInfo.PackageName == "com.fastdebug")` 返回非 null——若客户端或房主端 FastDebug 未加载或损坏，`modList.Find` 返回 null、`FModFiles` 抛 NRE，整段 mod 分发在"获取服务器 mod 列表"阶段就失败。
6. `SettingsManager.WillEnterServer / WillEnterServerPwd` 保存 + 重启后**能否**自动重连（Android 进程被杀可能丢 Settings.xml）。

**若上述任一条不通过**，「房主独装」这条路径在 7723 上就走不通，用户必须回到方案 2：**所有参与方每台设备都手动装同一 SHA-256 的 `BuilderAssistant.netmod`**。因本 Mod 落建全是原版方块（离线 `TestBuildEmitsOnlyVanillaBlocks` 已证明），所有装了 Mod 的玩家看到的建筑完全一致、方块映射不会漂移，只是**每个玩家物品栏里都会多出 900/901/902/903/904**（这是 SCNET 架构决定的，不可回避）。

### 房主独装在当前版本是否可行（结论）

**不支持。** 依据：

| 依据 | 结论 | 状态 |
| --- | --- | --- |
| `Game.ModInfo` 无 `ServerOnly` / `ClientOptional` 字段 | 游戏协议层根本没这个概念 | **已确认（反编译）** |
| `ConnectionRequestPackage.AcceptAclient` 双向 for 循环、任一方向缺失即拒 | 服务端硬拒不对称 | **已确认（反编译）** |
| `ModEntity.IsSystemMod` 存在但校验不使用 | 即便声称是系统 Mod 也参与比对 | **已确认（反编译）** |
| 游戏**有**原生 mod 分发（`ModFileServer`/`ModFileClient.DownloadModAndJoinServer`/`GameRestarter.RestartGame`） | 「客户端预装」可由游戏代劳，但仍**要求**两端加载同一 Mod 集 | **已确认（反编译）** |
| Android 7723 上 HttpListener 可绑定 / `NetMods/` 非 root 可写 / 服务器列表 UI 触发的是下载路径 | 决定独装是否真的可行 | **待验证**（桌面无从判定） |

按 AGENTS.md："没有证据时不得假定客户端修改会同步"、"不得通过伪造 Mod 列表、修改安全校验结果或跳过资源完整性验证实现连接"——**Builder Assistant 不会**（也无法）绕过这条硬约束。

### 本轮实际修改（v0.11.1，纯文档 + 一行日志）

- `src/BuilderAssistant/Mod/BuilderAssistantModLoader.cs`：`__ModInitialize` 里**追加**一条 `Log.Information`，把上述结论原样打印到 `Game.log`（不改任何既有行为，不加任何网络侧读取，不访问 `ModsManager.ModList`——避免使用未验证的 Mod 沙箱可访问性）。
- `src/BuilderAssistant/modinfo.json`：Version `0.11.0 → 0.11.1`；`Description` **前置**一段 v0.11.1 取证段（含类/方法/字段名、错误消息模板、两条受支持路径、FastDebug 正交说明）。旧内容一律保留、纯追加。
- `src/BuilderAssistant/BuilderAssistant.csproj`：`Version/AssemblyVersion/FileVersion` 三项 `0.11.0* → 0.11.1*`。
- `README.md`：状态段与「当前功能」「尚未完成 / 待验证」两处补 v0.11.1 说明。
- `docs/COMPATIBILITY.md`：本节（v0.11.1 取证）。
- **未修改**：`WorldEditRuntime`、`TerrainAuthority`、`BuildPlanner`、`BuildTask`、`TransactionHistory`、`BuildingWorkbench`、`WorkbenchSession`、`WorkbenchToolBlock`、`SubsystemWorkbenchToolBlockBehavior`、`BuildingSpec/Composer/Validator`、`BlueprintJson`、`BlockOrientation`、`VanillaBlockPalette`、`Building.xdb`、`BuilderTools.csv`、任何 `.cs` 的既有逻辑行、任何 GUID、任何 CSV 字段、SCIE-Port、快艇、ATV、蓝图 schema、1024/32/64 限额、`TreatWarningsAsErrors`/`GenerateDocumentationFile` 约束。**未新增依赖、未新增方块、未新增子系统模板。**

### 6 场景真机验证协议（用可丢弃的新建世界 + 备份，禁止直接改主存档）

| 场景 | 主机 | 客户端 | 预期 | 状态 |
| --- | --- | --- | --- | --- |
| ① | 不装 | 不装 | 正常进；无 900–904；无自动建造 | 待验证 |
| ② | 装 v0.11.1（`modinfo Version=0.11.1`） | 装 v0.11.1 同 SHA-256 | 正常进；主机 `904` 落建 → 客户端能看到落成；`902` 撤销能同步 | 待验证 |
| ③ | 装 v0.11.1 | **不装** | 客户端拒绝 `客户端没有安装服务器Mod[Builder Assistant 建筑助手:0.11.1]` + `客户端Mod数量和服务器Mod数量不一致`；若同时报 `资源包FastDebug校验不通过`，说明两台设备 7723 渠道包不同，先重装同渠道 | 待验证 |
| ④ | **不装** | 装 v0.11.1 | 服务端拒绝 `服务器没有安装客户端Mod[Builder Assistant 建筑助手:0.11.1]` | 待验证 |
| ⑤ | 装 v0.11.1、走房主独装 + 期望自动下载 | 不预装，加入时走游戏服务器列表 UI | 若路径正确：客户端 `ModFileClient.DownloadModAndJoinServer` 显示 `正在连接至模组服务器 / 正在下载模组(1/N) xx.xx%`，完成后 `GameRestarter.RestartGame`，重启后自动重连、进入世界，落成同步；若失败：直接落回场景③。此路径**是否**在 Android 7723 上真能跑通是决定独装方案可行性的**关键待验证项** | **待验证** |
| ⑥ | 装 v0.11.1 | 装 v0.11.1 | 房主 904 建两层住宅 → 客户端**退出**、**重新加入** → 建筑仍在（`SubsystemTerrain` 从房主存档/区块流送读回） | 待验证 |

每个场景请回传：主机 `Game.log` 与客户端 `Game.log` 首屏（尤其 `Received connection request from <ip>, rejected -- <reasons>` 或 `accepted` 那行），以及若客户端报 `资源包FastDebug校验不通过` 时**两端** FastDebug 文件的 SHA-256（`Get-FileHash` / `sha256sum`）。

### 已跑验证（本机 Windows，桌面）

- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`TreatWarningsAsErrors=true`+`GenerateDocumentationFile=true` 下加载器追加的那一行 `Log.Information` 只是字符串常量、无新引用；编译通过即 ABI 无变化）。
- 离线逻辑测试仍 **379/379**（本轮**未新增/删除**任何断言；纯文档 + 一行日志）。
- XDB 合并安全守卫仍 **7/7**（本轮**未改**任何 `.xdb`，未新增 GUID；`ea25b78e` 复用缺陷未回退）。
- `.netmod` 重打包，`modinfo.json Version=0.11.1`、`BuilderAssistant.dll` 反射 `AssemblyVersion=0.11.1.0` / `FileVersion=0.11.1.0`；随包 `Building.xdb` 与 `BuilderTools.csv` 与 v0.11.0 逐字节一致（本轮未改）。
- 未新增任何对 `IPackage` / `PackageManager` / `ConnectionRequestPackage` / `ConnectionRejectPackage` / `ModEntity` / `ModsManager.ModList` / `ModInfo` / `ResourcesMd5` / `ModFileService.*` 的引用或反射调用（`grep -rn --include='*.cs'` 命中 0），符合 AGENTS.md：本 Mod 完全不参与、也不试图影响网络握手。

### 尚未确认 / 未做

- Android 7723 场景⑤（自动下载通路）是否可用——决定「房主独装」是否有合规路径。桌面无从判定，须两台真机。
- FastDebug 在两台设备的 SHA-256 差异来源（是否 7723 渠道包版本 / 是否被其他 Mod 污染）。用户端排查。
- 是否要给 Mod 加一个「房主开房时按 Mod 名清单提示『每个玩家都要装这 N 个 mod』」的 UI 按钮——**不支持**：本 Mod 无法在 Android Mod 沙箱下访问 `ModsManager.ModList`（未取证），且这属于纯信息展示，`Log.Information` 已足够；若真机确认 Mod 沙箱可读再考虑做成 904 上的一步提示。
## SCIE-Port 0.8.1 坦克原型边界

| 项目 | 状态 | 证据与边界 |
| --- | --- | --- |
| 固定 Windows x25.01.17 ABI 编译 | 已确认 | 独立 `SCIE-Port` net472 工程引用并哈希校验 `E:\SCNET\SCNETx25.01.17` 的实际程序集；不包含游戏 DLL。 |
| T-34 物品、实体、保存字段和资源包布局 | 已确认 | 新的 `Features/Tanks`、ID 924、`Tanks.xdb`、包内 Y_UP 模型、PNG 及静态守卫完成构建校验。 |
| T-34 Windows 游戏运行 | 待验证 | 本次未启动游戏；不以编译推断生成、骑乘、碰撞、坡度、第三人称或重载。 |
| T-34 Android 7723 基础实测 | 已确认 | 2026-10-20 用户确认基础坦克测试通过，并报告旧包不能开炮、不能跨越完整一格、占地偏小；因此只确认旧版模型显示、生成、骑乘和基础驾驶，不确认主炮与越障。 |
| T-34 多人同步 | 不支持 | 驱动仅在 `WorkType.Local` 运行；尚未有主机权威输入、实体状态同步或客户端纠偏。 |

## SCIE-Port 0.9.1 坦克 v0.3

| 项目 | 状态 | 证据与边界 |
| --- | --- | --- |
| 主炮 ABI 与 Release 编译 | 已确认 | 固定 x25.01.17 程序集确认 `PlayerInput.Hit`、`SubsystemProjectiles.FireProjectile`、`BulletBlock.Index=214`、`ProjectileRemoved`、`SubsystemExplosions.AddExplosion` 和 `ComponentModel.SetBoneTransform`；net472 0 warning/0 error。 |
| 主炮 Android 7723 | 待验证 | 攻击触屏射线发射弹速 42 的原版弹体，1.6 秒冷却，命中移除后产生压力 18 非燃烧爆炸；炮塔/炮管跟随瞄准。须在可丢弃世界实测。 |
| 尺寸与一格越障 | 待验证 | 模型放大 35%，Body 为 `3.6,2.1,5.9`；`MaxSmoothRiseHeight=1.05` 仅使用原生碰撞和平滑抬升，不瞬移、不改地形。 |
| 多人主炮 | 不支持 | 本阶段仍只在 `WorkType.Local` 生成炮弹和爆炸，没有服务器权威或同步验证。 |
## SCIE-Port 0.9.2 坦克 v0.3.1 炮塔与炮口安全修复

| 能力 | 状态 | 证据与边界 |
| --- | --- | --- |
| v0.3 Android 主炮 | 已确认缺陷 | 用户实机确认炮塔不转，第一次开炮会炸到坦克；不得继续沿用 v0.3“待验证”的描述。 |
| 原版火枪参照 | 已确认 | 目标程序集 `SubsystemMusketBlockBehavior.OnAim` 使用瞄准射线、`BulletBlock`、`FireProjectile`、`Audio/MusketFire`、后坐与原生命中管线。坦克保留这些机制。 |
| 自爆根因 | 已确认 | `FireProjectileNet` 会从传入 owner 的玩家包围盒重新校正弹丸起点。该逻辑适合从玩家眼睛附近发射的火枪；骑手位于坦克内部时，会把车外炮口拉回车体碰撞箱。 |
| v0.3.1 炮口修复 | 已确认（源码/编译），Android 待验证 | 从 `ComponentBody.BoundingBox` 计算瞄准射线出口并额外前移 0.75 格；创建弹丸时绕开玩家包围盒起点校正，随后恢复伤害 owner；小于 1.5 格行程的弹丸不引爆。 |
| v0.3.1 炮塔修复 | 已确认（源码/编译），Android 待验证 | 持续使用活动摄像机方向计算炮塔角度；触屏命中帧使用实际 `Hit` 射线，发射方向由限制后的炮塔/炮管角度重建。 |
| Windows 游戏运行 | 待验证 | 本轮按用户要求未启动本机游戏。 |
| 多人主炮 | 不支持 | 未实现服务器权威炮塔、炮弹或爆炸同步。 |

## v0.12.0 大型奇幻树屋「森之王庭」（M1 原版方块取证 + M2 程序化生成，纯追加）

本轮严格按任务 §7 交付里程碑 M1（原版方块支持审计）与 M2（第一个可导入的大型树屋蓝图集）。全部改动仅落在 `src/BuilderAssistant/Core/Tree`（新增）、`Core/Blueprints`（Log 族与三个键，纯追加）、`Core/Building/MaterialCatalog`（三条映射，纯追加）、`Features/WorldEdit/VanillaBlockPalette`（两条映射，纯追加）与对应离线测试；**未触碰** SCIE-Port、快艇、ATV、WorldEditRuntime、BuildPlanner、BuildTask、TransactionHistory、BuildingWorkbench、蓝图 schema v2、1024/32/64 限额、`TreatWarningsAsErrors`/`GenerateDocumentationFile`、任何 `.xdb`/`.csv`/GUID。

### M1：原版方块白名单取证（决定"什么是安全的"）

反编译 `D:\SCNET\Survivalcraft.exe`（x25.01.17 Windows 发布包）逐一验证后才纳入：

| 候选 | 结论 | 状态 | 证据 |
| --- | --- | --- | --- |
| `OakWoodBlock` | 纳入为**原木**，仅竖向 | 已确认（反编译） | `Index=9`，`Game.WoodBlock` 不透明实心立方；DATA 位对 [0-1]=切面朝哪：`GetCutFace(0)=4`＝Y 轴朝向＝竖立原木（年轮在上下顶底面）。树屋只作者化竖向原木（data 0），竖向原木对绕 Y 旋转与 X 镜像皆不变，故 `BlockOrientation` 只对 `bits==0` 定义不变、刻意**不**建模横向原木的轴映射（生成器绝不产出横向原木，见下方"不支持"）。 |
| `SpruceLeavesBlock` | 纳入为**树叶**，data 0 | 已确认（反编译） | `Index=14`，`AlphaTestCube`（半透明镂空渲染），无作者化 DATA。常青种：`DeciduousLeavesBlock` 会把季节 `TimeOfYear` 存进 DATA（存档后随游戏内季节变化而换相）→ 排除，避免蓝图烘焙引擎会重算的状态。 |
| 树叶腐坏不变式 | 纳入生成器硬约束 | 已确认（反编译） | `SubsystemWoodBlockBehavior` 仅当某树叶 Chebyshev 距离 3 内**无** `WoodBlock` 时才使其腐坏。故树冠以半径 2 的团簇贴着**已证实的原木锚点**生长（留 1 格安全余量），`TreehouseBlueprintSet.Validate` 在**最终画布**（非绘制时）逐格复核"每片叶 3 格内有原木"，离线断言 `TestTreehouseLeafDecaySafety` 证明无叶会在存读档后消失。 |
| 梯子 / 火把 / 家具 / 树苗 | 排除 | 不支持 | `LadderBlock`/`TorchBlock`/`FurnaceBlock` 等带实体或方块状态、`SaplingBlock` 会随机长成树；x25.01.17 Mod 沙箱下"可靠创建 + 存读档不丢状态"未取证，§5 允许用木/半砖/楼梯**组合件**替代，第一版树屋不强依赖家具。 |
| Builder Assistant 自有工具块 | 绝不落世界 | 已确认（离线） | 900–904 是 Mod 工具/物品，任务 §1 明令禁入建筑体。`TestTreehouseEmitsOnlyVanillaBlocks` 逐格反查每个单元都能被 `MaterialCatalog` 解析为**原版方块**，工具块绝不出现。 |

### M2：确定性程序化大型树屋生成器

新增五个游戏无关、可离线单测的 Core 生成类（任务 §3 要求的类名一一对应）：

| 类 | 职责 | 关键取证点 |
| --- | --- | --- |
| `GiantTreeGenerator` | 主树干：底部 3 格外扩树根裙→中段半径 2→上段半径 1 的收窄轮廓，rim 抖动 `rng.Chance(72)` 求自然不规则，顶端 3×3 树冠结（TrunkUpper），全部竖向原木 data 0 | 树干从 Y=0 长到 `TrunkTopY=30`，穿过每一层楼板 |
| `TreeBranchGenerator` | 6 条侧枝：整数八方位罗盘 `compX/compZ`（不依赖 `Math.Cos/Sin`，跨运行时逐位一致），基座 Y 随机、每步爬升 +1、末端记录锚点 | 枝干 spine 单元登记进 `Anchors`，供树冠在"已证实原木位"挂叶簇 |
| `TreeCanopyGenerator` | 贴着枝/冠锚点吹半径 `CanopyRadius` 的叶团，壳层变薄 `rng.Chance(78)` 去方盒子感，遇原木/已占位跳过 | `IsNearLog(...,3)` 守卫 + `SetIfEmpty`，绝不擦除树干 |
| `TreehouseGenerator` | 三层木屋：地板/墙/角柱/女儿墙/玻璃窗/窗台/歇山屋顶/室内楼梯，全用 `SetStructural` | 入口层北墙留门洞（门上方留空、内侧可通行），楼梯真实可上 |
| `TreehouseDecorationGenerator` | 门、门廊台阶、8 向楼板斜撑、前+侧露台 | 门 `if(!IsLog)` 才写，只作者化**下半格**（上半由引擎自动补） |

装配与合规：`TreehouseBlueprintSet.Build` 先在一张主 `TreeCanvas` 上按固定顺序（树干→枝→树冠→房屋→装饰）**一次性**作者化，再按阶段切成每段都满足安全包络（≤1024 单元、任一轴 ≤64）的 `TreehousePart` 蓝图；超限阶段**自动按 Y 分层**、绝不上调 1024 硬闸（任务 §6）。每格相对坐标 = 主坐标 − 该桶最小角，执行端落在 `anchor + OffsetInMaster + cell.Relative`，从而**复用**既有 `BuildPlanner/BuildTask/undo` 管线不改动。`Blueprint.Normalize` 归零 + `TreehousePreview` 输出正/侧立面、俯视、分层平面与逐阶段可导入 JSON（任务 §4 离线预览）。连通性用 **26 邻接**（楼梯/攀爬枝是棱连接，6 邻接会误判多块）。

### 默认种子产物（33×36×33，seed=20261020）

9 个阶段、合计 2765 方块，校验干净、逐字节确定：Roots 175 / Trunk-Lower 199 / Trunk-Upper 220 / Branches 37 / Canopy 488 / Floor1 650 / Floor2 395 / Floor3 519 / Decor 82。族计数 Log=631、Cube=1829、Stairs=134、Slab=48、Fence=122、Door=1。

### 本轮实际修改

- 新增：`Core/Tree/{TreehouseSpec,TreeCanvas,GiantTreeGenerator,TreeBranchGenerator,TreeCanopyGenerator,TreehouseGenerator,TreehouseDecorationGenerator,TreehouseBlueprintSet,TreehousePreview}.cs`（SDK glob 自动纳入工程）。
- 纯追加：`BlockFamily.Log`、`BlockOrientation` 的 `log` 族标签与竖向不变式、`BuildingMaterials` 三键（`LogTrunk/LogBranch/Leaves`）、`MaterialCatalog` 与 `VanillaBlockPalette` 各两映射（`OakWoodBlock→Log`、`SpruceLeavesBlock→Cube`）。
- `BuilderAssistant.csproj` / `modinfo.json`：`Version/AssemblyVersion/FileVersion` 与 modinfo `Version` `0.11.1 → 0.12.0`；`modinfo.json` 顺带修复上一轮遗留的一处非法 JSON（重复尾块），现已通过 `JSON.parse` 校验。
- `tests/BuilderAssistant.Tests`：`csproj` 纳入 Core/Tree 编译项；新增 7 组树屋测试（朝向语义、规格拒绝、确定性、安全包络、纯原版、叶腐坏不变式、结构事实）；离线 **413/413** 通过。
- `docs/COMPATIBILITY.md`：本节。

### 已跑验证（本机 Windows，桌面）

- 离线逻辑测试 **413/413** 全通过。
- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`TreatWarningsAsErrors=true`+`GenerateDocumentationFile=true`，编译通过即 ABI 无变化）。
- XDB 合并安全守卫通过；方块类名唯一性守卫输出 `BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock, WorkbenchToolBlock`。
- `.netmod` 重打包 SHA-256 `E9E3BD0260B2B1EEAB39461126EFE31BCC46D74CF73E3D38F0A047BCACB33544`（2,373,852 字节）；`BuilderAssistant.dll` 反射 `AssemblyVersion=0.12.0.0` / `FileVersion=0.12.0.0` / `ProductVersion=0.12.0`。

### 尚未确认 / 待验证（不以离线通过冒充真机成功，任务 §8）

| 项 | 状态 |
| --- | --- |
| 蓝图 JSON 能被 Android 7723 客户端**导入**（`Blueprint Tool` 903 剪贴板/库导入） | 待验证（须真机） |
| 导入后能被 Builder Assistant **逐阶段落建**（当前只有手动两按确认落建与工作台；一次点击按主锚点自动装配多阶段是 M4，尚未接入） | 不支持（执行器无一键多阶段装配，本轮只产蓝图与离线预览） |
| `OakWoodBlock` 竖向原木在 7723 的**实际渲染/朝向**、`SpruceLeavesBlock` 的 `AlphaTestCube` 半透明渲染 | 待验证 |
| 落建后**存读档**：原木保持竖向、树叶不腐坏、门自动补上半格、楼梯可攀爬连通 | 待验证 |
| 联机房主权威下这些**原版方块**能否区块同步到未装 Mod 客户端 | 待验证（理由同 v0.10.1：产出皆原版方块故应能同步，但真机双端未证） |
| 横向原木轴映射 / 家具方块 | 不支持（未取证，见 M1） |


## Builder Assistant v0.13.0 — 森之王庭 M4 一键分阶段自动装配（任务 §8 收口）

本轮把"蓝图已能离线生成并逐阶段切分、但游戏内还不能一键装配"的 §8 缺口补上：新增一个**游戏无关**的 `Core/Tree/TreehouseAssembly` 编排器，并把 `Features/WorldEdit` 追加一条 `RuntimeMode.Treehouse` 驱动。**纯追加，未改**快艇 / ATV / SCIE-Port、未改五个生成器、未改 `BuildPlanner/BuildTask/TransactionHistory`、未改 schema v2、未改 1024/32/64 安全闸、未改 xdb/CSV/GUID。

### M4 执行器设计（复用既有管线，绝不上调任何上限）

| 要点 | 实现 |
| --- | --- |
| 落点合成 | 每阶段绝对格 = `anchor + part.OffsetInMaster + cell.Relative`；因蓝图已按最小角归一化，把逐段偏移折进 `BuildPlanner.Plan` 的单个 `origin` 参数即可，**规划器零改动** |
| 严格串行 | 同一时刻只有一个在途 `BuildTask`，阶段间绝不交错写入；`Advance` 每次至多写 32 格（`MaxBlocksPerBatch`，未上调） |
| 逐段撤销 | 每个完成阶段 `_history.Record(task)` 进共享撤销栈，撤销工具逐段回退 |
| 默认不覆盖 | `allowOverride` 恒 `false`；实心/玩家建筑硬阻碍 → 规划硬失败即**停止后续批次**，绝不级联半截写入 |
| 取消语义 | `Cancel()` 只回滚在途阶段，已完成阶段留在世界且仍可逐段撤销；延迟回滚（区块未就绪）由后续 `Advance` 续跑 |
| 阻塞分类 | 规划失败区分：全可恢复（区块未就绪）→ `WaitingChunks` 不写世界；仅植被/积雪且未授权清理 → `BlockedBySoft`；否则硬失败 |

### Features 触屏接入（`RuntimeMode.Treehouse`，模式循环 小屋→复制→粘贴→树屋）

- 对准地面**两按**确认落点（第一次选点、第二次装配）；落点按**整片主包围盒**水平居中、底部落在地面上方一格，玩家无需手叠 Y 偏移。
- `Tick` 每帧至多推进一段（≤32 格），主线程分批写入。
- 逐阶段区块等待镜像小屋 preflight（≤150 帧上限，等待期间**绝不写**）；超时即取消装配。
- 某阶段仅被植被/积雪挡 → 停帧等待，需**再次点击建造工具**显式确认"清理植被后继续"（默认永不清理）。
- 装配中点击**撤销工具**取消（与撤销已建成区分）；`IsBusy` 现也纳入树屋，工作台绝不与之交错。
- `ResetSession` 清理在途树屋与等待预算；确定性蓝图集缓存（无世界状态）保留复用。

### 默认种子产物

同 v0.12：33×36×33，seed=20261020，9 阶段共 2765 方块（Log 631 / Cube 1829 / Stairs 134 / Slab 48 / Fence 122 / Door 1），校验干净。执行器把这 9 段从**一个**主锚点逐段装配进世界。

### 本轮实际修改

- 新增 `Core/Tree/TreehouseAssembly.cs`（游戏无关分阶段编排器）。
- `Features/WorldEdit/WorldEditRuntime.cs`：追加 `RuntimeMode.Treehouse` 及 `_treehouse/_treehouseWaitFrames/_treehouseAwaitSoft` 与确定性蓝图集缓存；`OnBuildTool`/`OnUndoTool`/`Tick`/`CycleMode`/`SetMode`/`IsBusy`/`ResetSession` 各追加树屋分支，**不改动**原小屋/复制/粘贴/工作台路径。
- `BuilderAssistant.csproj` / `modinfo.json`：`Version/AssemblyVersion/FileVersion` 与 modinfo `Version` `0.12.0 → 0.13.0`；modinfo 描述追加 v0.13.0 段（仍 `JSON.parse` 通过）。
- `tests/BuilderAssistant.Tests`：`csproj` 纳入 `TreehouseAssembly.cs`；新增 6 组 M4 测试；离线 **413 → 444/444** 通过。

### 已跑验证（本机 Windows，桌面）

- 离线逻辑测试 **444/444** 全通过（含 6 组 M4 证明：整体落建世界并集==主画布且零越界/零多余写入、阶段严格串行、单帧写入≤32、中途取消只留完成段、实心阻碍中止且后续阶段零改动、逐段撤销不覆盖玩家改过的块、同种子装配逐位一致）。
- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`TreatWarningsAsErrors=true`+`GenerateDocumentationFile=true`，编译通过即 ABI 无变化）。
- 方块类名唯一性守卫输出 `BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock, WorkbenchToolBlock`；XDB 合并安全守卫通过。
- `.netmod` 重打包 SHA-256 `34EBBE28B755DC425147110EA423807FE8C5FC08F7F9C15288BB806E7587873C`（2,377,568 字节）；`BuilderAssistant.dll` 反射 `AssemblyVersion=0.13.0.0` / `FileVersion=0.13.0.0` / `ProductVersion=0.13.0`。

### 尚未确认 / 待验证（不以离线/编译通过冒充真机兼容，任务 §8）

| 项 | 状态 |
| --- | --- |
| Android 7723 上两按确认落点、天空/地面射线区分、建造/撤销工具手势触达树屋分支 | 待验证 |
| 真机区块流式加载下 ≤150 帧等待能否让跨多区块的 2765 格逐段落建不中断 | 待验证 |
| 2765 格分批写入在 Android 上的**帧耗时/卡顿** | 待验证 |
| 竖向原木/常青树叶渲染、门自动补上半格、楼梯可攀爬、存读档不腐坏 | 待验证（沿用 M1 结论，须真机复核） |
| 联机房主权威下树屋原版方块能否区块同步到未装 Mod 客户端 | 待验证 |
| 横向原木 / 家具方块 | 不支持（未取证，见 M1） |


## Builder Assistant v0.13.1 — 上调单事务方块上限 1024 → 2756

本轮由项目所有者 2026-10-20 明确指令，只做**一处**行为改动：把 `Core/Safety/BuildSafetyLimits.MaxBlocksPerOperation` 由 `1024` 上调为 `2756`，以放宽单次导入/建造事务的方块数量闸门（让单份扁平蓝图能容纳更大的结构）。

### 未改动（逐条核对 AGENTS 铁律）

| 项 | 状态 |
| --- | --- |
| `MaxBlocksPerBatch`（每帧/每批写入）= 32 | 不变 ✔ |
| `MaxSelectionAxisLength`（任一轴上限）= 64 | 不变 ✔ |
| `MaxIdleAdvanceCallsDuringBuild`（有界停等）= 240 | 不变 ✔ |
| `allowOverride`（默认不覆盖非空气） | 恒 `false` ✔ |
| 计划→校验→分批执行→记录撤销管线 | 一字未改 ✔ |
| 蓝图 `schemaVersion=2`、坐标/高度上限、撤销/延迟回滚、权限闸 | 不变 ✔ |
| 工具块 900–904 永不落进世界 | 不变 ✔ |
| 快艇 / ATV / SCIE-Port / 参数化引擎 / 树屋生成器 | 未触碰 ✔ |
| `.xdb` / `.csv` / 任何 GUID | 未改动、无新增（不引入新方块/子系统） ✔ |

### 树屋阶段数不因上调而合并

默认大型树屋为 `2765` 方块，**仍略高于新上限 2756**，故它继续走 `TreehouseAssembly` 的逐阶段装配（9 段，每段各自远低于 2756）。阶段切分规则未变，阶段数**不因此减少**。上调只影响「单份扁平蓝图 JSON 导入」可接受的最大格数。

### 本轮实际修改

- `Core/Safety/BuildSafetyLimits.cs`：`MaxBlocksPerOperation` `1024 → 2756`，并补注释说明由来与仍受 batch/axis 约束。
- `tests/BuilderAssistant.Tests/Program.cs`：适配 3 个越界夹具——`TestPlanRejectsCountCap` 用 `FillBox 33×3×33 = 3267` 触发计数上限；`TestBlueprintJsonRejectsOverCap` 改按 `BuildSafetyLimits.MaxBlocksPerOperation` 动态生成 39×39×2 网格越界；超高用例改以 `Floors=4 × (WallHeight=16+1) = 68` 触发**轴上限**而非计数上限。
- `docs/blueprint-block-reference.md`：AI 权威清单的 cells 上限、安全限制表、机器可读 JSON `maxCells` 三处 `1024 → 2756`，并补「树屋 2765 仍超单事务、走分阶段装配」说明；`modVersion` `0.13.0 → 0.13.1`。
- `BuilderAssistant.csproj` / `modinfo.json`：`Version/AssemblyVersion/FileVersion` 与 modinfo `Version` `0.13.0 → 0.13.1`。

### 已跑验证（本机 Windows，桌面）

- 离线逻辑测试 **444/444** 全通过（越界夹具按新上限重新触发计数/轴两类拒绝，撤销/管线/仅原版方块等断言不变）。
- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**。
- `.netmod` 重打包 SHA-256 `237D9480DF2913FCF951C35909C5190A421CC1B97B2CBC6570C2DDCF0580B836`（2,377,969 字节）；`BuilderAssistant.dll` 反射 `AssemblyVersion=0.13.1.0` / `FileVersion=0.13.1.0` / `ProductVersion=0.13.1`。方块类名唯一性守卫输出 `BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock, WorkbenchToolBlock`；XDB 合并安全守卫通过。

### 尚未确认 / 待验证

| 项 | 状态 |
| --- | --- |
| 真机一次导入 >1024 且 ≤2756 格蓝图的分批写入帧耗时/卡顿 | 待验证 |
| 新上限下真机存读档、撤销、有界停等表现 | 待验证（机制未改，但更大事务未实机测过） |
| 联机房主权威下更大单事务同步 | 待验证 |


## Builder Assistant v0.15.0 — 一键清障模式（显式、默认关闭；纯串接 allowOverride）

本版本把「一键清障」功能合并到 v0.14.0 的单事务上限 10000 之上，是对项目所有者 2026-10-20 指令「优化生成器，生成时不要出现太多限制，生成直接清除周围所有障碍方块」的实现。既有、且已在离线证明可无条件覆盖整份 blueprint footprint 的 `allowOverride` 形参（`BuildPlanner`/`BuildTask` 自早期即支持），此前在**建造、粘贴、树屋一键装配、工作台**四条落建路径里一律写死 `false`。本轮只是把这个已有形参**串接**到一个新的、显式、默认关闭的运行模式开关上——不新增方块、不新增子系统、不上调任何限额（沿用 v0.14.0 的 10000 上限）、不改管线。三条设计决定（项目所有者确认）：清除范围 = **占用格内无条件全清（含流体，不做流体保护）**；周边留白 = **不留，只清 footprint**；触发方式 = **显式模式开关，默认 OFF**。

### 行为定义

| 开关状态 | 行为 |
| --- | --- |
| 清障 OFF（默认） | 与 v0.14.0 **逐字节相同**：默认不覆盖非空气；footprint 内遇实心/流体即规划拒绝，并写明“实心方块”冲突，一格不写。 |
| 清障 ON | footprint 内**每一格无条件替换**：实心方块与水/岩浆流体一并清除；**不留周边留白**（footprint 外一格不动）；开启后不再逐格中止、也不再走软清除的重复两按确认（开关本身即“显式二次确认”）。 |
| 撤销 | 两种状态下写入前都先捕获原值进 `BlockUndoRecord`；清障覆盖掉的实心方块与流体都能经 `902` 逐段/逐事务精确还原。 |

### 触屏触发（`RuntimeMode` 循环由 4 步扩为 6 步，无新增工具块）

沿用撤销工具 `902` 的空闲点击循环，避免新增 905 方块带来的 `.xdb`/GUID/打包风险。循环：`Cottage → Copy → Paste → Treehouse`（`SetMode`）；到 `Treehouse` 后再点一次即 `_clearObstaclesArmed = true`（**装填清障**，仍留在 `Treehouse`，toast 前缀 `[清障模式]`）；装填态下再点即 `_clearObstaclesArmed = false` 并回 `Cottage`。开关**跨模式切换持久**，`SetMode` 结束时若仍开启会 toast 提醒。装填/解除均受上游 `CanMutateWorld` 权限闸约束（非权威联机客户端拒绝）。

### 未改动（逐条核对 AGENTS 铁律）

| 项 | 状态 |
| --- | --- |
| `MaxBlocksPerOperation`（每事务）= 10000（沿用 v0.14.0）、`MaxBlocksPerBatch` = 32、`MaxSelectionAxisLength` = 64、`MaxIdleAdvanceCallsDuringBuild` = 240 | 不变 ✔ |
| 坐标/高度边界、写入前先抓撤销快照、失败/取消回滚、撤销不覆盖玩家后续改动 | 不变 ✔ |
| 仅主线程分批写入、区块就绪预检、有界停等 | 不变 ✔ |
| 计划→校验→分批执行→记录撤销管线、`schemaVersion=2` | 一字未改 ✔ |
| 权限闸（单人或房主可建，拒绝 `WorkType.Client`）、`TerrainAuthority` | 不变 ✔ |
| 工具块 900–904 永不落进世界 | 不变 ✔ |
| 快艇 / ATV / SCIE-Port / 参数化引擎 / 树屋五个生成器 | 未触碰 ✔ |
| `.xdb` / `.csv` / 任何 GUID | 未改动、无新增（复用既有 `902`，不引入新方块/子系统） ✔ |

### 本轮实际修改

- `Core/Tree/TreehouseAssembly.cs`：新增 `public bool ClearObstacles { get; set; }`，把 `BuildPlanner.Plan(..., ClearObstacles, ClearSoft)` 与 `new BuildTask(..., ClearObstacles, ClearSoft)` 里原先写死的 `false` 换成该开关。
- `Features/WorldEdit/WorldEditRuntime.cs`：新增会话级 `_clearObstaclesArmed`（默认 false）与 `_preflightClearObstacles`；`ResetSession` 归零；`PlanAndStart`/`AdvancePreflight`/`StartBuild`/`BeginTreehouse` 把该开关透传给规划器/执行器/树屋装配器；`CycleMode` 扩为 6 步以装填/解除清障；`SetMode` 结束时若开启则 toast 提醒；新增只读闸面 `internal static bool IsClearObstaclesActive`。
- `Core/Workbench/WorkbenchStage.cs`：`BuildStartDescriptor` 增 `readonly bool AllowOverride`（默认 `false`）。
- `Core/Workbench/BuildingWorkbench.cs`：`PreviewAt(..., bool allowOverride = false)` 透传至 `BuildPreviewComposer.Compose`；`_previewOverride` 字段随预览记录、`ClearPreview` 归零；`TryBeginBuild` 用 `_previewOverride` 跑权威规划并写进 `BuildStartDescriptor`。
- `Features/WorldEdit/WorkbenchSession.cs`：预览调用接 `WorldEditRuntime.IsClearObstaclesActive` 作 `allowOverride`，保证预览允许判定与最终建造同一口径。
- `BuilderAssistant.csproj` / `modinfo.json`：合并版本 `Version/AssemblyVersion/FileVersion` 与 modinfo `Version` 定为 `0.15.0`；modinfo 描述追加 v0.15.0 段并把 v0.14.0 保留为历史（仍 `JSON.parse` 通过）。
- `tests/BuilderAssistant.Tests/Program.cs`：合并保留 v0.14.0 的动态越界夹具与本轮新增 5 组清障夹具；离线 **474/474** 通过。
- `docs/COMPATIBILITY.md` / `docs/blueprint-block-reference.md` / `README.md`：本节与对应清障/上限合并说明。

### 已跑验证（本机 Windows，桌面）

- 离线逻辑测试 **474/474** 全通过（v0.14.0 动态越界夹具 + 本轮 5 组清障断言：覆盖实心+流体且撤销可还原、OFF 仍维持 v0.14.0 默认不覆盖、footprint 外一格不动、树屋分阶段越过障碍装配到底、预览与建造同一 `allowOverride` 口径）。
- `net472` 对真实 x25.01.17 程序集（`D:\SCNET`）Release **0 错误 0 警告**（`TreatWarningsAsErrors=true`+`GenerateDocumentationFile=true`，编译通过即 ABI 无变化）。
- `.netmod` 重打包 SHA-256 `BF63A814AB3B3AC1A41C6594C3FC6CBC547455E356E90AD1A9DAE9F8E8A05912`（2,379,816 字节）；`BuilderAssistant.dll` 反射 `AssemblyVersion=0.15.0.0` / `FileVersion=0.15.0.0` / `ProductVersion=0.15.0`，打包 DLL 与构建产物逐字节一致。方块类名唯一性守卫输出 `BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock, WorkbenchToolBlock`；XDB 合并安全守卫通过。

### 尚未确认 / 待验证（不以离线/编译通过冒充真机兼容）

| 项 | 状态 |
| --- | --- |
| Android 7723 上 6 步模式循环手感、`[清障模式]` 前缀与“仍开启”提醒 toast 的分辨率可读性/不遮挡 | 待验证 |
| 真机清障是否**确实**无条件替换 footprint 内实心方块与**水/岩浆流体**、footprint 外是否一格未动 | 待验证 |
| 被清除的原版方块与**流体**经 `902` 撤销**精确还原**（尤其流体在真机存档回到原样） | 待验证 |
| 树屋分阶段越障装配到 `AllCompleted` 的真机帧耗时/卡顿、有界停等表现 | 待验证 |
| 联机房主权威下清障写入与撤销能否同步到未装 Mod 客户端 | 待验证（产出皆原版方块故应能同步，但真机双端未证） |
| 关闭开关后回到 v0.14.0 默认不覆盖行为 | 待验证（离线已证，真机复核） |

## Builder Assistant v0.14.0 — 再次上调单事务方块上限 2756 → 10000

本轮由项目所有者 2026-10-20 明确指令（「解除限制到 1 万个方块」），只做**一处**行为改动：把 `Core/Safety/BuildSafetyLimits.MaxBlocksPerOperation` 由 `2756` 再上调为 `10000`，以放宽单次导入/建造事务的方块数量闸门。

### 未改动（逐条核对 AGENTS 铁律）

| 项 | 状态 |
| --- | --- |
| `MaxBlocksPerBatch`（每帧/每批写入）= 32 | 不变 ✔（10000 格分 ≈313 批、每批 32 格逐帧写入，**绝不**单帧写万格，符合 AGENTS「分批处理、禁止单帧写入数万方块」） |
| `MaxSelectionAxisLength`（任一轴上限）= 64 | 不变 ✔（空间范围仍受限，10000 只是聚合数量闸） |
| `MaxIdleAdvanceCallsDuringBuild`（有界停等）= 240 | 不变 ✔（语义是「连续**零进度**帧」计数，任何一次真实写入即归零，故上调事务上限**不会**拉长它，也不会误判大建筑超时） |
| `allowOverride`（默认不覆盖非空气） | 恒 `false` ✔ |
| 计划→校验→分批执行→记录撤销管线 | 一字未改 ✔ |
| 蓝图 `schemaVersion=2`、坐标/高度上限、撤销/延迟回滚、权限闸 | 不变 ✔ |
| 工具块 900–904 永不落进世界 | 不变 ✔ |
| 快艇 / ATV / SCIE-Port / 参数化引擎 / 树屋生成器 | 未触碰 ✔ |
| `.xdb` / `.csv` / 任何 GUID | 未改动、无新增（不引入新方块/子系统） ✔ |

### 树屋可单层导入（不再被迫分阶段）

默认大型树屋 `2765` 方块现已**落在单事务 10000 上限之内**，因此可作为一份扁平蓝图 JSON 直接导入。出厂默认的 `TreehouseAssembly` 逐阶段（9 段）装配路径**保持不变且仍可用**——阶段切分是为真机分步可读/逐阶段撤销，而非受限于上限。每轴 ≤64 约束仍在。

### 本轮实际修改

- `Core/Safety/BuildSafetyLimits.cs`：`MaxBlocksPerOperation` `2756 → 10000`，补注释记录 1024→2756→10000 由来与仍受 batch/axis 约束。
- `tests/BuilderAssistant.Tests/Program.cs`：把 `TestPlanRejectsCountCap` 与 `TestBlueprintJsonRejectsOverCap` 两个越界夹具改为**按 `MaxBlocksPerOperation` 动态计算**刚好超一点的结构，未来再调上限无需改测试。
- `docs/blueprint-block-reference.md`：cells 上限、安全限制表、机器可读 JSON `maxCells` 三处 `2756 → 10000`，树屋注释改为「2765 现可单层导入」；`modVersion`/页脚 → `0.14.0`。
- `BuilderAssistant.csproj` / `modinfo.json`：`Version/AssemblyVersion/FileVersion` 与 modinfo `Version` `0.13.1 → 0.14.0`；modinfo 描述追加 v0.14.0 段并把 v0.13.1 降为历史。

### 已跑验证（本机 Windows，桌面）

- 离线逻辑测试 **444/444** 全通过（动态夹具在新上限下仍正确触发计数/轴两类拒绝）。
- `net472` 对真实 x25.01.17 程序集（`D:\SC`）Release **0 错误 0 警告**。
- `.netmod` 重打包 SHA-256 `046AC0C803AE962110DE8DA655DD96ABB7C9DEC48D4AE44309EBE8D52FDCC0FB`（2,378,314 字节，取代 v0.13.1 的 `237D9480…`）；解压内嵌 `BuilderAssistant.dll` 反射 `AssemblyVersion=0.14.0.0` / `FileVersion=0.14.0.0` / `ProductVersion=0.14.0+4b2ad3e…`，`modinfo.json Version=0.14.0`，无任何 `0.13.1` 残留。方块类名唯一性守卫输出 `BlueprintToolBlock, BuilderToolBlock, SpeedboatBlock, UndoToolBlock, WorkbenchToolBlock`；XDB 合并安全守卫通过。

### 待验证（Android 7723 真机，实测前不得标兼容/已确认）

| 项 | 状态 |
| --- | --- |
| 真机一次导入 >2756 且 ≤10000 格蓝图的分批写入帧耗时/卡顿 | 待验证 |
| 10000 格单事务下存读档、撤销、有界停等表现 | 待验证（机制未改，但更大事务未实机测过） |
| 联机房主权威下单事务 10000 格原版方块同步到未装 Mod 客户端 | 待验证 |

## SurvivalcraftRuins SCNET x25.01.17 专项移植（独立工程）

此结论只适用于 `SurvivalcraftRuins-Port/`，不替代 Builder Assistant 或 `SCIE-Port/`
的任何证据。上游固定为 `godblessmezyan-art/SurvivalcraftRuins` 提交
`53425779dc499c6f08b94f4b973f329217f92765`，许可证为 Mulan PSL v2。

| 项目 | 状态 | 证据/限制 |
| --- | --- | --- |
| x25.01.17 Windows 目标程序集 | 已确认 | `E:\SCNET\SCNETx25.01.17` 三程序集 SHA-256 与本文件登记值一致 |
| `net472` Release | 已确认 | 0 警告、0 错误；真实引用 `Survivalcraft.exe`/`Engine.dll`/`EntitySystem.dll` |
| Hook 与网络角色 ABI | 已确认 | `OnTerrainContentsGenerated(TerrainChunk)` 位于 pass3 后/pass4 前；`SubsystemUpdate(float)`；`WorkType={Local,Server,Client}` |
| 23 种结构/方块 Index/data 静态审计 | 已确认 | 87/87 测试通过；未知 BlockName/非法方向 data 硬拒绝，不写 Air；五组重复战利品池的顺序与数量有专门回归测试 |
| `.netmod` 1.0.2 内容 | 已确认 | 335569 字节；SHA-256 `10350CBF9127BC43D1CB2F56C2E690E4103F73CA95A06C8C9BC2E44CC36A1FD1`；DLL、modinfo、LICENSE、13 个精确模板路径、loot 均存在；最终 DLL 无 `System.Linq.Enumerable` 方法引用 |
| Android 7723 包导入与 Mod 初始化 | 已确认 | 2026-10-21 用户真机日志已进入 `[Ruins]` 运行路径；渠道程序集哈希仍待比对 |
| Android 7723 世界生成（1.0.0） | 不支持 | 真机日志确认 `Enumerable.Repeat<T>` 缺失，`World bind failed` 持续重试，故不会生成遗迹 |
| Android 7723 世界生成（1.0.1） | 不支持 | 真机确认 `Repeat` 问题消失，但按扩展名遍历资源未加载 `sky_fortress`，世界绑定仍失败 |
| Android 7723 世界生成（1.0.2） | 待验证 | 改为精确读取全部必需资源、移除所有运行时 LINQ 引用并抑制重复绑定刷屏；须真机看到 `Loaded 13...`、`Bound to world` 并在新区块发现结构后确认 |
| Server/房主同步 | 待验证 | 代码允许有效 Server 角色写入；区块、箱子、生物同步需真机验证 |
| Client 主动写入 | 不支持 | 有效 Client 或角色不确定均拒绝地形、实体、守卫和持久化写入 |
| SCAPI `.scmod` | 不支持 | 专项端口只生成 `.netmod`，不重命名或复用 SCAPI DLL |

完整变更、命令、遗留问题和 Android 测试步骤见 `docs/SCNET-X25-PORT.md`。


## 2026-10-29 阿比斯 V0.1 / port 0.16.0

指定port分支新增原创立体战镰952（自动扫描生成分配）、三连斩/蓄力重斩、四槽锁定UI。949/950及主线951保持不变，无地形/天气修改。真实手持动画API、编译与离线检查见SCIE-Port/docs/ABYSS-REAPER.md及测试记录；Android和联机实测待验证，普通客户端战斗不支持。
