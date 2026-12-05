using System.Diagnostics;
using System.Globalization;
using System.Text;
using codeislife.Zest.Core.Installation;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Admin kurulum sonrası self-restart.
/// Sıra: HTTP yanıtı → gecikmeli shell ile yeniden başlatma planla → host stop (port serbest kalsın).
/// </summary>
public sealed class ZestProcessRestarter(
    IHostApplicationLifetime lifetime,
    ILogger<ZestProcessRestarter> logger) : IZestProcessRestarter
{
    private int _requested;

    public void RequestRestart(TimeSpan? delay = null)
    {
        if (Interlocked.Exchange(ref _requested, 1) != 0)
            return;

        var waitBeforeStop = delay ?? TimeSpan.FromSeconds(1.5);
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(waitBeforeStop).ConfigureAwait(false);
                ScheduleRelaunchAfterExit(TimeSpan.FromSeconds(2));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Zest process relaunch schedule failed — stopping host anyway.");
            }
            finally
            {
                logger.LogInformation("Zest installation: stopping host for restart.");
                lifetime.StopApplication();
            }
        });
    }

    /// <summary>
    /// Mevcut process çıktıktan sonra (port boşalsın) aynı komut satırıyla yeniden başlat.
    /// </summary>
    private void ScheduleRelaunchAfterExit(TimeSpan afterExitWait)
    {
        var fileName = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(fileName) || !File.Exists(fileName))
        {
            logger.LogWarning("Zest process relaunch skipped — ProcessPath yok.");
            return;
        }

        var args = Environment.GetCommandLineArgs();
        var argumentList = args.Length <= 1
            ? Array.Empty<string>()
            : args.Skip(1).ToArray();

        var seconds = Math.Max(1, (int)Math.Ceiling(afterExitWait.TotalSeconds));
        ProcessStartInfo psi;

        if (OperatingSystem.IsWindows())
        {
            var batArgs = string.Join(
                " ",
                argumentList.Select(a => "\"" + a.Replace("\"", "\\\"", StringComparison.Ordinal) + "\""));
            var cmd = $"timeout /t {seconds} /nobreak >nul & \"{fileName}\" {batArgs}";
            psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c " + cmd,
                UseShellExecute = false,
                WorkingDirectory = Directory.GetCurrentDirectory(),
                CreateNoWindow = true
            };
        }
        else
        {
            var sb = new StringBuilder();
            sb.Append("sleep ").Append(seconds.ToString(CultureInfo.InvariantCulture)).Append(" && exec ");
            sb.Append(BashQuote(fileName));
            foreach (var a in argumentList)
            {
                sb.Append(' ');
                sb.Append(BashQuote(a));
            }

            psi = new ProcessStartInfo
            {
                FileName = "/bin/bash",
                UseShellExecute = false,
                WorkingDirectory = Directory.GetCurrentDirectory()
            };
            psi.ArgumentList.Add("-c");
            psi.ArgumentList.Add(sb.ToString());
        }

        var started = Process.Start(psi);
        if (started is null)
        {
            logger.LogWarning("Zest process relaunch scheduler returned null Process.");
            return;
        }

        logger.LogInformation(
            "Zest process relaunch scheduled pid={Pid} file={File} delaySec={Sec}",
            started.Id,
            fileName,
            seconds);
    }

    private static string BashQuote(string value)
    {
        // safe single-quote wrap for bash
        return "'" + value.Replace("'", "'\\''", StringComparison.Ordinal) + "'";
    }
}
