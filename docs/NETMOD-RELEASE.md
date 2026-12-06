# 统一.netmod发布

自荒野探险家 1.15.5 起，统一安装包通过云天幻境「生存战争助手 → 模组更新」发布。每次面向玩家的功能或修复完成后，按以下流程交付。[云天幻境模组更新](https://wxhappylife.top/digital-study/index.html#mod-updates)

1. 核对线上最新版本和共同主线，递增 `SCIEPort.csproj`、`modinfo.json` 的统一版本，在 README 和测试记录写明改动。确认构建对应的源码提交。
2. 运行 `SCIE-Port/scripts/Build-NetMod.ps1`，通过环境检查、Release 编译、回归与安装包校验。使用网站管理员身份上传 `荒野探险家-<版本>.netmod`。Android 待验证的版本勾选「预发布」。
3. 回读公开目录及完整下载文件，核对版本、大小和 SHA-256，并确认从前一版能发现该版本。把构建提交、验证结果和下载信息写入仓库的测试记录，按用户授权同步到 GitHub。

PowerShell 7 可用 `scripts/Publish-WildernessExplorerRelease.ps1 -Package <安装包> -Notes <更新说明>` 发布。脚本使用网站登录，核对公开目录以及实际下载文件的 SHA-256。若当前电脑的系统代理中断连接，支持用 `-Direct` 让本次命令直连站点。

## GitHub 发行历史

源码与发行记录使用 `godblessmezyan-art/Survivalcraft2` 的 `main`。以下是转到云天幻境前的 GitHub Release 历史流程。

原 GitHub 工作流使用统一 Build-NetMod 入口。旧 Fast 构建脚本名称只保留转发兼容。书典与荒野探险家共用安装包。

上传前核对版本/目标仓库/实际构建提交及可访问性；没有推送的提交不得冒用其它提交发布。本次用户明确授权正常push main；其它任务默认边界见AGENTS.md。禁止force push、移动历史标签或覆盖他人资产。

已有同版本只在标签指向相同提交后核对资产SHA256，下载验证后复用；缺资产时可补传。不同提交/资产失败停止，不clobber远端。上传后再次核对远端digest。Android及真实房间未测试则保持预发布/待验证，不把Windows成功称为手机兼容。

GitHub传输名称说明：GitHub会规范化上传资产名中的中文字符，因此发布脚本同时使用中文label识别安装包，下载核验使用API返回的实际name，不按本地中文文件名猜测URL。显示标签保持“荒野探险家-<版本>.netmod”，本地正式输出仍为中文；GitHub实际下载名可为WildernessExplorer-<版本>.netmod，内部SCIEPort身份、字节与SHA256完全一致。不移动版本标签或覆盖无关资产。
