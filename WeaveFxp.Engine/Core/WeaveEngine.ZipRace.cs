using System.Text.RegularExpressions;
using WeaveFxp.Engine.Ftp;

namespace WeaveFxp.Engine.Core;

public sealed partial class WeaveEngine
{
    internal static int DizTotal(string text)
    {
        // Require a bracketed disk counter, not a date, version or release title.
        var matches = Regex.Matches(text,
            @"[\[(<]\s*(?:di[cs]k?\s*[:#-]?\s*)?([0-9ox]{1,4})\s*/\s*([0-9o]{1,4})\s*[\])>]",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
        int total = 0;
        foreach (Match match in matches)
        {
            var part = match.Groups[1].Value.ToLowerInvariant().Replace('o', '0');
            var count = int.Parse(match.Groups[2].Value.ToLowerInvariant().Replace('o', '0'));
            if (count < 1 || (!part.Contains('x') && (int.Parse(part) < 1 || int.Parse(part) > count))) continue;
            if (total != 0 && total != count) return 0;
            total = count;
        }
        return total;
    }

    private static bool RootZip(string rel) =>
        rel.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) && !rel.Contains('/');

    // One inventory per job, including whole-race retries. Never forget a ZIP
    // just because verification removed it between two successful listings.
    private sealed class ZipRace : IAsyncDisposable
    {
        private readonly HashSet<string> _names = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, long> _parsed = new(StringComparer.OrdinalIgnoreCase);
        private Task _read = Task.CompletedTask;
        private DateTime _nextRead;
        private int _expected;
        public int Expected => Volatile.Read(ref _expected);

        public void See(string rel)
        {
            if (RootZip(rel)) _names.Add(rel);
        }

        public int Missing(IEnumerable<(string Rel, long Size)> files)
        {
            var required = Math.Max(Expected, _names.Count);
            return required == 0 ? 0 : Math.Max(0, required - files.Count(f => _names.Contains(f.Rel)));
        }

        public bool Ready(IEnumerable<(string Rel, long Size)> files)
        {
            if (!_read.IsCompleted || DateTime.UtcNow < _nextRead) return false;
            if (_names.Count == 0) return Expected == 0;
            if (Expected > 0 && _names.Count != Expected) return false;
            // Both callers supply case-insensitively distinct paths.
            return files.Count(f => f.Size > 1 && _names.Contains(f.Rel)) == _names.Count;
        }

        // Called under the race lock. Use a spare connection only, never the
        // listing connection or a transfer worker. A skipped DIZ is metadata.
        public void Queue(SitePool pool, string site, RaceFile? diz, CancellationToken ct)
        {
            if (diz is not { } file || file.Size is <= 0 or > 65536 || !_read.IsCompleted ||
                DateTime.UtcNow < _nextRead || (_parsed.TryGetValue(site, out var size) && size == file.Size)) return;
            _read = ReadAsync(pool, site, file, ct);
        }

        private async Task ReadAsync(SitePool pool, string site, RaceFile diz, CancellationToken ct)
        {
            await Task.Yield();
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(3));
            FtpClient? conn = null;
            try
            {
                conn = await pool.TryBorrowAsync(timeout.Token).ConfigureAwait(false);
                if (conn is null) { _nextRead = DateTime.UtcNow.AddMilliseconds(300); return; }
                var raw = await conn.RetrieveTextAsync(diz.Abs, 65536, timeout.Token).ConfigureAwait(false);
                pool.Return(conn);
                conn = null;
                var total = DizTotal(raw);
                if (total > Expected) Volatile.Write(ref _expected, total);
                _parsed[site] = diz.Size;
            }
            catch (Exception)
            {
                if (conn is not null) pool.Drop(conn);
                _nextRead = DateTime.UtcNow.AddSeconds(2);
            }
        }

        public ValueTask DisposeAsync() => new(_read);
    }
}
