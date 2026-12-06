using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Engine;
using Game;

namespace SCIEPort.Features.Updates
{
    internal static class UpdateMenuButton
    {
        private const string WidgetName = "SCIEPort.UpdateCenter";
        private const string Explorer = "荒野探险家";
        private const string OtherMods = "其他模组";
        private const string GameUpdate = "游戏本体";
        private const string ExplorerPackage = "SCIEPort";
        private static bool running;

        internal static void AddToMainMenu()
        {
            MainMenuScreen menu = ScreensManager.FindScreen<MainMenuScreen>("MainMenu");
            ButtonWidget online = menu?.Children.Find<ButtonWidget>("Online", false);
            if (!(online?.ParentWidget is StackPanelWidget row) ||
                row.Children.Find<Widget>(WidgetName, false) != null)
                return;

            var button = new BevelledButtonWidget
            {
                Name = WidgetName,
                Text = "更新",
                Size = online.Size,
                Margin = online.Margin,
                HorizontalAlignment = WidgetAlignment.Center,
                VerticalAlignment = WidgetAlignment.Center
            };
            button.m_clickableWidget.OnClick += Open;
            row.Children.Add(button);
        }

        private static void Open()
        {
            if (!running && ScreensManager.CurrentScreen is MainMenuScreen)
                Select("更新", new[] { Explorer, OtherMods, GameUpdate }, action =>
                {
                    if (action == GameUpdate) SelectGameSource();
                    else if (action == Explorer) SelectExplorer();
                    else SelectOtherMod();
                });
        }

        private static void SelectExplorer()
        {
            List<ModEntity> installed = InstalledMods();
            ModEntity explorer = installed.Find(mod => mod.modInfo.PackageName == ExplorerPackage);
            if (explorer == null)
                Notice("找不到已安装的荒野探险家包");
            else
                CheckMod(explorer);
        }

        private static void SelectOtherMod()
        {
            List<ModEntity> installed = InstalledMods();
            installed.RemoveAll(mod => mod.modInfo.PackageName == ExplorerPackage);
            if (installed.Count == 0)
            {
                Notice("没有其他可更新的模组");
                return;
            }
            ShowList("其他模组", installed, mod => (mod.modInfo.Name ?? mod.modInfo.PackageName) +
                "  " + mod.modInfo.Version, mod =>
                Select("发布源", new[] { ReleaseUpdates.CloudRealmName, "其他发布源" }, source =>
                {
                    if (source == ReleaseUpdates.CloudRealmName)
                        CheckMod(mod);
                    else
                        EnterRepository(ReleaseUpdates.Repository(mod.modInfo.Link), repository => CheckMod(mod, repository));
                }));
        }

        private static List<ModEntity> InstalledMods()
        {
            var result = new List<ModEntity>();
            foreach (ModEntity mod in ModsManager.ModListAll)
            {
                if (mod?.modInfo != null && !mod.IsSystemMod &&
                    !string.IsNullOrEmpty(mod.ModFilePath) &&
                    mod.ModFilePath.EndsWith(".netmod", StringComparison.OrdinalIgnoreCase))
                    result.Add(mod);
            }
            return result;
        }

        private static async void CheckMod(ModEntity mod, string repository = null)
        {
            string package = mod.modInfo.PackageName ?? "";
            Version version = ReleaseUpdates.ReadVersion(mod.modInfo.Version);
            if (!ReleaseUpdates.IsPackageName(package) || version == null)
            {
                Notice("无法识别已安装模组的标识或版本");
                return;
            }

            bool explorer = package == ExplorerPackage;
            if (InstalledMods().FindAll(item => item.modInfo.PackageName == package).Count != 1)
            {
                Notice("存在多个同标识模组，请先在模组管理器处理");
                return;
            }

            string source = repository ?? ReleaseUpdates.CloudRealmName;
            await Run("检查更新…", TimeSpan.FromSeconds(30),
                token => repository == null
                    ? ReleaseUpdates.CheckCloudAsync(package, version, ModsManager.APIVersion, ModsManager.SCVersion, token)
                    : ReleaseUpdates.CheckAsync(repository, version, false, false, token),
                assets =>
                {
                    if (assets.Count == 0)
                        Notice("未找到可用的新版本");
                    else if (explorer)
                        ConfirmMod(mod, source, package, version, assets[0]);
                    else
                        ShowList("选择更新包", assets, asset => asset.ToString(),
                            asset => ConfirmMod(mod, source, package, version, asset));
                });
        }

        private static void ConfirmMod(ModEntity mod, string repository, string package, Version current, ReleaseAsset asset)
        {
            Confirm((mod.modInfo.Name ?? package) + "  " + current + " → " + asset.Version,
                repository + (asset.Preview ? "\n预发布" : ""), "更新并重启", async () =>
                await Run("下载模组…", TimeSpan.FromMinutes(8), async token =>
                {
                    string root = Storage.GetSystemPath(ModsManager.ModsPath);
                    string installed = ModUpdateFiles.InstalledPath(root, Storage.GetSystemPath(mod.ModFilePath));
                    string work = ModUpdateFiles.WorkDirectory(root);
                    string temporary = Path.Combine(work, Guid.NewGuid().ToString("N") + ".download");
                    try
                    {
                        await ReleaseUpdates.DownloadAsync(asset, temporary, token).ConfigureAwait(false);
                        token.ThrowIfCancellationRequested();
                        ModUpdateFiles.Install(temporary, installed, work, package, current, asset.Version);
                        return true;
                    }
                    finally { File.Delete(temporary); }
                }, updated => RestartGame()));
        }

        private static void RestartGame()
        {
            try { GameRestarter.RestartGame(); }
            catch (Exception error) { Log.Warning("[SCIEPort] Game restart: " + error.GetType().Name); }
            Notice("已更新，请退出并重新打开游戏");
        }

        private static void SelectGameSource()
        {
            if (typeof(Window).GetProperty("Activity") == null)
            {
                Notice("游戏本体更新需要 Android 客户端");
                return;
            }

            const string upstream = "SCNET 发布源";
            Select(GameUpdate, new[] { upstream, "其他渠道" }, item =>
            {
                if (item == upstream)
                    CheckGame(ReleaseUpdates.GameRepo);
                else
                    EnterRepository(null, CheckGame);
            });
        }

        private static async void CheckGame(string repository)
        {
            await Run("检查游戏更新…", TimeSpan.FromSeconds(30),
                token => ReleaseUpdates.CheckAsync(repository, ReleaseUpdates.ReadVersion("25.01.17"), true, false, token),
                assets =>
                {
                    if (assets.Count == 0)
                        Notice("该渠道没有更新的 Android 安装包");
                    else
                        ShowList("选择游戏版本", assets, asset => asset.ToString(), asset => ConfirmGame(repository, asset));
                });
        }

        private static void ConfirmGame(string repository, ReleaseAsset asset)
        {
            Confirm("更新游戏本体", repository + "\n升级后模组需要适配新版游戏", "下载", async () =>
            {
                AndroidGameUpdate installer;
                try
                {
                    installer = new AndroidGameUpdate();
                    if (!installer.CanUseKnownRelease(asset))
                    {
                        Notice("该版本使用新的应用包名，请选择原安装渠道");
                        return;
                    }
                }
                catch (Exception error) { PresentError(error); return; }
                await Run("下载游戏…", TimeSpan.FromMinutes(12), async token =>
                {
                    string temporary = Path.Combine(installer.CachePath(), Guid.NewGuid().ToString("N") + ".apk");
                    try
                    {
                        await ReleaseUpdates.DownloadAsync(asset, temporary, token).ConfigureAwait(false);
                        token.ThrowIfCancellationRequested();
                        return installer.Publish(temporary, asset.Version);
                    }
                    finally { File.Delete(temporary); }
                }, file => Confirm("安装游戏", "在系统下载目录打开\n" + file, "打开下载", () =>
                {
                    try { installer.OpenDownloads(); }
                    catch (Exception error)
                    {
                        Log.Warning("[SCIEPort] Could not open system downloads: " + Innermost(error).Message);
                        Notice("请在文件管理器的 Download 目录打开\n" + file);
                    }
                }));
            });
        }

        private static void EnterRepository(string initial, Action<string> use)
        {
            DialogsManager.ShowDialog(null, new TextBoxDialog("GitHub 发布仓库（所有者/仓库）",
                initial ?? "", 160, text =>
                {
                    if (text == null)
                        return;
                    string repository = ReleaseUpdates.Repository(text);
                    if (repository == null)
                        Notice("发布仓库地址无效");
                    else
                        use(repository);
                }));
        }

        private static async Task Run<T>(string title, TimeSpan timeout, Func<CancellationToken, Task<T>> work, Action<T> done)
        {
            if (running)
                return;
            running = true;
            var dialog = new BusyDialog(title, null);
            DialogsManager.ShowDialog(null, dialog);
            try
            {
                using (var cancellation = new CancellationTokenSource((int)timeout.TotalMilliseconds))
                {
                    T result = await Task.Run(() => work(cancellation.Token)).ConfigureAwait(false);
                    Dispatcher.Dispatch(() =>
                    {
                        Finish(dialog);
                        done(result);
                    });
                }
            }
            catch (Exception error)
            {
                Dispatcher.Dispatch(() =>
                {
                    Finish(dialog);
                    PresentError(error);
                });
            }
        }

        private static void Finish(Dialog dialog)
        {
            DialogsManager.HideDialog(dialog);
            running = false;
        }

        private static Exception Innermost(Exception error)
        {
            while (error.InnerException != null)
                error = error.InnerException;
            return error;
        }

        private static void PresentError(Exception error)
        {
            Exception cause = Innermost(error);
            // HTTP exceptions may contain private CDN URL query parameters.
            if (cause is OperationCanceledException)
                Notice("更新请求超时");
            else if (cause is InvalidDataException)
                Notice(cause.Message);
            else
            {
                Log.Warning("[SCIEPort] Update failed: " + cause.GetType().Name);
                Notice("更新失败，请检查网络和存储");
            }
        }

        private static void Select(string title, string[] options, Action<string> chosen) =>
            ShowList(title, options, option => option, chosen);

        private static void ShowList<T>(string title, IEnumerable<T> options, Func<T, string> label, Action<T> chosen)
        {
            DialogsManager.ShowDialog(null, new ListSelectionDialog(title, options, 64f, item => label((T)item), item =>
            {
                if (item is T selected)
                    chosen(selected);
            }));
        }

        private static void Confirm(string title, string detail, string button, Action accepted)
        {
            DialogsManager.ShowDialog(null, new MessageDialog(title, detail, button, "取消", result =>
            {
                if (result == MessageDialogButton.Button1)
                    accepted();
            }));
        }

        private static void Notice(string message) =>
            DialogsManager.ShowDialog(null, new MessageDialog("更新", message, "确定", null, null));
    }
}
