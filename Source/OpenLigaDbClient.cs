using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace ScoreCenter
{
    /// <summary>Minimal HTTP client for the public OpenLigaDB API (no API key required).</summary>
    public static class OpenLigaDbClient
    {
        private const string BaseUrl = "https://api.openligadb.de/";
        private const int TimeoutMilliseconds = 15000;
        private const int MaxAttempts = 3;
        private static readonly int[] RetryDelayMilliseconds = new int[] { 2000, 4000 };

        public static string Get(string relativePath, CancellationToken cancel = default(CancellationToken))
        {
            for (int attempt = 1; ; attempt++)
            {
                cancel.ThrowIfCancellationRequested();
                try
                {
                    return GetOnce(relativePath, cancel);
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

        private static string GetOnce(string relativePath, CancellationToken cancel)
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
