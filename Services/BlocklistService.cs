using System.Text.Json;
using TeamsBlockManager.Models;

namespace TeamsBlockManager.Services;

// Keeps the list for a minute, because every read from Teams has to
// reconnect and takes several seconds.
public class BlocklistService
{
    private static readonly TimeSpan Lifetime =
        TimeSpan.FromMinutes(1);

    private readonly PowerShellService _ps;
    private readonly string _script;
    private readonly SemaphoreSlim _loading = new(1, 1);

    private volatile Snapshot? _snapshot;
    private int _version;

    private record Snapshot(
        List<BlockedNumber> Numbers,
        long StartedAt,
        int Version);

    public BlocklistService(
        PowerShellService ps,
        IWebHostEnvironment environment)
    {
        _ps = ps;
        _script = Path.Combine(
            environment.ContentRootPath,
            "Scripts",
            "GetBlockedNumbers.ps1");
    }

    public async Task<List<BlockedNumber>> Get(
        bool refresh = false)
    {
        long requestedAt = Environment.TickCount64;

        if (Usable(refresh, requestedAt) is { } cached)
        {
            return cached;
        }

        // One read at a time; anyone waiting shares its result.
        await _loading.WaitAsync();

        try
        {
            if (Usable(refresh, requestedAt) is { } loaded)
            {
                return loaded;
            }

            long startedAt = Environment.TickCount64;
            int version = Volatile.Read(ref _version);

            var numbers =
                Parse(await _ps.RunScript(_script));

            _snapshot =
                new Snapshot(numbers, startedAt, version);

            return numbers;
        }
        finally
        {
            _loading.Release();
        }
    }

    // Call after any change. A read already running when the list
    // changed is out of date too, and its version shows that.
    public void Invalidate()
    {
        Interlocked.Increment(ref _version);
    }

    private List<BlockedNumber>? Usable(
        bool refresh,
        long requestedAt)
    {
        var snapshot = _snapshot;

        if (snapshot is null ||
            snapshot.Version != Volatile.Read(ref _version))
        {
            return null;
        }

        long oldest = refresh
            ? requestedAt
            : requestedAt - (long)Lifetime.TotalMilliseconds;

        return snapshot.StartedAt >= oldest
            ? snapshot.Numbers
            : null;
    }

    private static List<BlockedNumber> Parse(string output)
    {
        // The script writes the list as one line of JSON, last. Skip
        // anything the Teams module printed before it.
        string json =
            output.Split(
                '\n',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries)
            .LastOrDefault() ?? "[]";

        return JsonSerializer.Deserialize<
            List<BlockedNumber>>(json) ?? [];
    }
}
