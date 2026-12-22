using System.Diagnostics;

namespace TeamsBlockManager.Services;

public class PowerShellService
{
    private static readonly TimeSpan Timeout =
        TimeSpan.FromMinutes(2);

    private readonly ILogger<PowerShellService> _logger;

    public PowerShellService(
        ILogger<PowerShellService> logger)
    {
        _logger = logger;
    }

    public async Task<string> RunScript(
        string script,
        params (string Name, string? Value)[] parameters)
    {
        using var process = new Process();

        process.StartInfo.FileName = "pwsh.exe";
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;

        process.StartInfo.ArgumentList.Add("-NoProfile");
        process.StartInfo.ArgumentList.Add("-NonInteractive");
        process.StartInfo.ArgumentList.Add("-File");
        process.StartInfo.ArgumentList.Add(script);

        foreach (var (name, value) in parameters)
        {
            // "-Name:value" as one argument keeps a value that starts
            // with "-" from being read as another parameter.
            if (!string.IsNullOrEmpty(value))
            {
                process.StartInfo.ArgumentList.Add(
                    $"-{name}:{value}");
            }
        }

        process.Start();

        using var timeout =
            new CancellationTokenSource(Timeout);

        try
        {
            // Read both streams together: reading one to the end first
            // deadlocks if the script fills the other.
            var outputTask =
                process.StandardOutput.ReadToEndAsync(timeout.Token);

            var errorTask =
                process.StandardError.ReadToEndAsync(timeout.Token);

            await Task.WhenAll(outputTask, errorTask);
            await process.WaitForExitAsync(timeout.Token);

            string error = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    string.IsNullOrWhiteSpace(error)
                        ? $"PowerShell exited with code {process.ExitCode}."
                        : error);
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                _logger.LogWarning(
                    "{Script} wrote to stderr: {Error}",
                    Path.GetFileName(script),
                    error);
            }

            return await outputTask;
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);

            throw new TimeoutException(
                $"{Path.GetFileName(script)} did not finish " +
                $"within {Timeout.TotalSeconds:0} seconds.");
        }
    }
}
