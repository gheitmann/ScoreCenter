using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace ScoreCenter
{
    /// <summary>
    /// Minimal HTTP client for the public ESPN site API (no API key required).
    /// Keeps a small in-memory cache so paging through weeks of the same month and
    /// re-reading the standings do not hit the network again.
    /// </summary>
    public static class EspnClient
    {
        private const string BaseUrl = "https://site.api.espn.com/apis/";
        private const int TimeoutMilliseconds = 15000;
        private const int CacheMinutes = 10;
        private const int MaxCachedPayloads = 14;
        private const int MaxAttempts = 3;
        private static readonly int[] RetryDelayMilliseconds = new int[] { 2000, 4000 };

        private sealed class CacheItem
        {
            public string Payload;
            public DateTime StoredUtc;
        }

        private static readonly Dictionary<string, CacheItem> Cache = new Dictionary<string, CacheItem>();
        private static readonly object Sync = new object();

        public static string GetStandings(string slug, string season, CancellationToken cancel = default(CancellationToken))
        {
            return GetCached("v2/sports/soccer/" + slug + "/standings?season=" + season, false, cancel);
        }

        /// <summary>Same request but always from the network; used by the live refresh.</summary>
        public static string GetStandingsLive(string slug, string season, CancellationToken cancel = default(CancellationToken))
        {
            return GetCached("v2/sports/soccer/" + slug + "/standings?season=" + season, true, cancel);
        }

        public static string GetMonthScoreboard(string slug, string yearMonth, CancellationToken cancel = default(CancellationToken))
        {
            return GetCached("site/v2/sports/soccer/" + slug + "/scoreboard?dates=" + yearMonth, false, cancel);
        }

        /// <summary>Same request but always from the network; used by the live refresh.</summary>
        public static string GetMonthScoreboardLive(string slug, string yearMonth, CancellationToken cancel = default(CancellationToken))
        {
            return GetCached("site/v2/sports/soccer/" + slug + "/scoreboard?dates=" + yearMonth, true, cancel);
        }

        public static void ClearCache()
        {
            lock (Sync)
            {
                Cache.Clear();
            }
        }

        private static string GetCached(string path, bool bypassCache, CancellationToken cancel)
        {
            cancel.ThrowIfCancellationRequested();
            DateTime now = DateTime.UtcNow;
            lock (Sync)
            {
                CacheItem existing;
                if (!bypassCache && Cache.TryGetValue(path, out existing) &&
                    (now - existing.StoredUtc).TotalMinutes < CacheMinutes)
                {
                    return existing.Payload;
                }
            }

            string payload = Fetch(path, cancel);

            lock (Sync)
            {
                if (cancel.IsCancellationRequested)
                {
                    return payload;
                }
                Cache[path] = new CacheItem { Payload = payload, StoredUtc = now };
                if (Cache.Count > MaxCachedPayloads)
                {
                    string oldestKey = null;
                    DateTime oldest = DateTime.MaxValue;
                    foreach (KeyValuePair<string, CacheItem> pair in Cache)
                    {
                        if (pair.Value.StoredUtc < oldest)
                        {
                            oldest = pair.Value.StoredUtc;
                            oldestKey = pair.Key;
                        }
                    }
                    if (oldestKey != null)
                    {
                        Cache.Remove(oldestKey);
                    }
                }
            }
            return payload;
        }

        private static string Fetch(string relativePath, CancellationToken cancel)
        {
            for (int attempt = 1; ; attempt++)
            {
                cancel.ThrowIfCancellationRequested();
                try
                {
                    return FetchOnce(relativePath, cancel);
                }
                catch (WebException ex)
                {
                    if (cancel.IsCancellationRequested)
                    {
                        throw new OperationCanceledException(cancel);
                    }
                    // 503/504/408 and timeouts usually clear within seconds; retry briefly.
                    if (attempt >= MaxAttempts || !IsTransient(ex))
                    {
                        throw;
                    }
                    if (ex.Response != null)
                    {
                        ex.Response.Close();
                    }
                }
                int delay = RetryDelayMilliseconds[attempt - 1];
                while (delay > 0)
                {
                    cancel.ThrowIfCancellationRequested();
                    int step = Math.Min(100, delay);
                    Thread.Sleep(step);
                    delay -= step;
                }
            }
        }

        private static bool IsTransient(WebException ex)
        {
            if (ex.Status == WebExceptionStatus.Timeout)
            {
                return true;
            }
            HttpWebResponse response = ex.Response as HttpWebResponse;
            if (response == null)
            {
                return false;
            }
            int status = (int)response.StatusCode;
            return status == 503 || status == 504 || status == 408;
        }

        private static string FetchOnce(string relativePath, CancellationToken cancel)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(BaseUrl + relativePath);
            request.Method = "GET";
            request.Timeout = TimeoutMilliseconds;
            request.ReadWriteTimeout = TimeoutMilliseconds;
            request.UserAgent = "ScoreCenter/0.3 (MediaPortal plugin)";
            request.Accept = "application/json";
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            // No system proxy autodetection: WPAD lookups can block for minutes without a timeout.
            request.Proxy = null;
            request.KeepAlive = false;

            using (cancel.Register(delegate { try { request.Abort(); } catch { } }))
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
