using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;

// Executado pelo .NET Framework do Windows, antes do aplicativo .NET 8.
internal static class Launcher
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        try
        {
            if (HasRuntime()) { Launch(args); return; }
            if (MessageBox.Show("O .NET 8 Desktop Runtime não está instalado.\n\nDeseja baixar e instalar agora para abrir o SKY LAND?",
                "SKY LAND - Dependência necessária", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var form = new Form { Text = "SKY LAND - Instalando .NET 8", Width = 480, Height = 160,
                StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ControlBox = false };
            var status = new Label { Dock = DockStyle.Top, Height = 48, Padding = new Padding(16), Text = "Preparando download…" };
            var progress = new ProgressBar { Dock = DockStyle.Top, Height = 24 };
            form.Controls.Add(progress); form.Controls.Add(status);
            form.Shown += async delegate
            {
                try { await InstallRuntime(status, progress); Launch(args); }
                catch (Exception ex) { ShowError(ex); }
                finally { form.Close(); }
            };
            Application.Run(form);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private static bool HasRuntime()
    {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "dotnet", "shared", "Microsoft.WindowsDesktop.App");
        return Directory.Exists(root) && Directory.GetDirectories(root, "8.*").Length > 0;
    }

    private static async Task InstallRuntime(Label status, ProgressBar progress)
    {
        var installer = Path.Combine(Path.GetTempPath(), "skyland-net8-" + Guid.NewGuid().ToString("N") + ".exe");
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var client = new WebClient())
            {
                client.DownloadProgressChanged += delegate(object sender, DownloadProgressChangedEventArgs e)
                { progress.Value = e.ProgressPercentage; status.Text = "Baixando .NET 8… " + e.ProgressPercentage + "%"; };
                await client.DownloadFileTaskAsync(new Uri("https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/8.0.34/windowsdesktop-runtime-8.0.34-win-x64.exe"), installer);
            }
            status.Text = "Instalando .NET 8… Aguarde.";
            progress.Style = ProgressBarStyle.Marquee;
            using (var process = Process.Start(new ProcessStartInfo(installer, "/install /quiet /norestart")
                { UseShellExecute = true, Verb = "runas" }))
            {
                if (process == null) throw new IOException("Não foi possível iniciar o instalador.");
                await Task.Run(() => process.WaitForExit());
                if (process.ExitCode != 0 && process.ExitCode != 3010 && process.ExitCode != 1641)
                    throw new IOException("O instalador retornou o código " + process.ExitCode + ".");
            }
            if (!HasRuntime()) throw new IOException("O .NET 8 ainda não foi localizado. Reinicie o Windows e tente novamente.");
        }
        finally { try { File.Delete(installer); } catch { } }
    }

    private static void Launch(string[] args)
    {
        byte[] payload;
        using (var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("SkyLand.App"))
        using (var buffer = new MemoryStream())
        { resource.CopyTo(buffer); payload = buffer.ToArray(); }
        string hash;
        using (var sha = SHA256.Create()) { hash = BitConverter.ToString(sha.ComputeHash(payload)).Replace("-", ""); }
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SKY LAND", "App", hash);
        Directory.CreateDirectory(folder);
        var app = Path.Combine(folder, "SKY LAND.exe");
        if (!File.Exists(app)) File.WriteAllBytes(app, payload);
        else
        {
            using (var sha = SHA256.Create())
            using (var file = File.OpenRead(app))
                if (BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "") != hash)
                    throw new IOException("O aplicativo extraído foi alterado. Remova essa cópia e abra novamente: " + folder);
        }
        var flags = "";
        foreach (var arg in args)
            if (arg == "--uicmd" || arg == "--selftest") flags += arg + " ";
        Process.Start(new ProcessStartInfo(app, flags) { UseShellExecute = true, WorkingDirectory = folder });
    }

    private static void ShowError(Exception ex)
    { MessageBox.Show("Não foi possível abrir o SKY LAND.\n\n" + ex.Message, "SKY LAND", MessageBoxButtons.OK, MessageBoxIcon.Error); }
}
