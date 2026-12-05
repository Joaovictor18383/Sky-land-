using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace SkyLand
{
    public partial class App : Application
    {
        internal static string VersionText => "1.0.5";

        internal static string VersionDisplay => "1.0.5";

        /// <summary>Canal de automação de QA (ativo somente com o argumento --uicmd).</summary>
        internal static bool UiCmdMode { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ApplyTheme(SettingsStore.Current.Theme);
            AppPaths.EnsureFolders();

            if (e.Args != null && e.Args.Contains("--selftest"))
            {
                var ignored = SelfTest.RunAsync();
                return;
            }

            UiCmdMode = e.Args != null &&
                Array.Exists(e.Args, a => a.Equals("--uicmd", StringComparison.OrdinalIgnoreCase));

            _ = EnsureDependenciesAndStartAsync(e);
        }

        private async Task EnsureDependenciesAndStartAsync(StartupEventArgs e)
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var splash = new Window
            {
                Title = "SKY LAND - Preparando dependências",
                Width = 500, Height = 220,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                Background = System.Windows.Media.Brushes.Black
            };
            var text = new System.Windows.Controls.TextBlock
            {
                Text = "Verificando dependências…",
                Foreground = System.Windows.Media.Brushes.White,
                FontSize = 14, Margin = new Thickness(24),
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            splash.Content = text;
            using var cancellation = new CancellationTokenSource();
            splash.Closed += (_, _) => cancellation.Cancel();
            splash.Show();
            try
            {
                await Task.Run(async () =>
                {
                    Action<string> progress = msg => splash.Dispatcher.Invoke(() => text.Text = msg);
                    var ct = cancellation.Token;
                    if (!NetInstaller.IsNet8Installed()) await NetInstaller.InstallNet8Async(progress, ct);
                    if (!NetInstaller.IsNet6Installed()) await NetInstaller.InstallNet6Async(progress, ct);
                    if (!NetInstaller.IsWebView2Installed()) await NetInstaller.InstallWebView2Async(progress, ct);
                    if (!NetInstaller.IsVcInstalled("x64")) await NetInstaller.InstallVcAsync("x64", progress, ct);
                    if (!NetInstaller.IsVcInstalled("x86")) await NetInstaller.InstallVcAsync("x86", progress, ct);
                }, cancellation.Token);
                cancellation.Token.ThrowIfCancellationRequested();
                StartMainWindow(e);
                MainWindow = MainWindowRef;
                ShutdownMode = ShutdownMode.OnMainWindowClose;
                splash.Close();
            }
            catch (OperationCanceledException) { Shutdown(0); }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível preparar as dependências:\n\n" + ex.Message +
                    "\n\nVerifique sua conexão e abra o aplicativo novamente.",
                    "SKY LAND", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(1);
            }
        }
        private void StartMainWindow(StartupEventArgs e)
        {
            var win = new MainWindow();
            MainWindowRef = win;
            win.Show();
            win.StartUiHarness();

            // Auto-update automático ao iniciar (se ativado)
            if (SettingsStore.Current.AutoUpdateCheck)
            {
                _ = Task.Run(async () =>
                {
                    await Task.Delay(3000); // Espera 3 segundos para não travar a inicialização
                    try
                    {
                        var info = await UpdateService.CheckAsync(CancellationToken.None);
                        if (info.CheckedOk && info.HasUpdate)
                        {
                            await win.Dispatcher.InvokeAsync(() =>
                            {
                                win.Toast("Atualização disponível",
                                    "Nova versão v" + info.LatestVersion + " disponível no GitHub.\nVá em Configurações para atualizar.",
                                    ToastKind.Info);
                            });
                        }
                    }
                    catch { }
                });
            }
        }

        internal static MainWindow MainWindowRef { get; set; }

        public static void ApplyTheme(string themeName)
        {
            var file = "Theme." + themeName + ".xaml";
            var dict = new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/Themes/" + file, UriKind.RelativeOrAbsolute)
            };
            var app = Current;
            if (app != null && app.Resources.MergedDictionaries.Count > 0)
            {
                app.Resources.MergedDictionaries[0] = dict;
            }
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                File.AppendAllText(AppPaths.LogFile,
                    Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + e.Exception);
            }
            catch { }

            try
            {
                MessageBox.Show(
                    "Ocorreu um erro inesperado no SKY LAND.\n\n" + e.Exception.Message,
                    "SKY LAND", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch { }

            e.Handled = true;
        }
    }
}
