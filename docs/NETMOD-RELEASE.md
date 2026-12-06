# 统一.netmod发布

自荒野探险家 1.15.5 起，统一安装包在[云天幻境「模组更新」](https://wxhappylife.top/digital-study/index.html#mod-updates)发布。用 `SCIE-Port/scripts/Build-NetMod.ps1` 完整校验安装包，再以网站管理员身份上传版本副本，填写更新说明。Android 待验证的版本勾选「预发布」。

PowerShell 7 可用 `scripts/Publish-WildernessExplorerRelease.ps1 -Package <安装包> -Notes <更新说明>` 发布。脚本使用网站登录，核对公开目录以及实际下载文件的 SHA-256。若当前电脑的系统代理中断连接，支持用 `-Direct` 让本次命令直连站点。

## GitHub 发行历史

目标仓库为git origin对应的godblessmezyan-art/Survivalcraft2，主线main。当前荒野探险家0.83.0包含家居、天工绘卷、云天书典及现有优化，只有SCIEPort.dll和一个modinfo。

原 GitHub 工作流使用统一 Build-NetMod 入口。旧 Fast 构建脚本名称只保留转发兼容。书典与荒野探险家共用安装包。

上传前核对版本/目标仓库/实际构建提交及可访问性；没有推送的提交不得冒用其它提交发布。本次用户明确授权正常push main；其它任务默认边界见AGENTS.md。禁止force push、移动历史标签或覆盖他人资产。

已有同版本只在标签指向相同提交后核对资产SHA256，下载验证后复用；缺资产时可补传。不同提交/资产失败停止，不clobber远端。上传后再次核对远端digest。Android及真实房间未测试则保持预发布/待验证，不把Windows成功称为手机兼容。

GitHub传输名称说明：GitHub会规范化上传资产名中的中文字符，因此发布脚本同时使用中文label识别安装包，下载核验使用API返回的实际name，不按本地中文文件名猜测URL。显示标签保持“荒野探险家-<版本>.netmod”，本地正式输出仍为中文；GitHub实际下载名可为WildernessExplorer-<版本>.netmod，内部SCIEPort身份、字节与SHA256完全一致。不移动版本标签或覆盖无关资产。
