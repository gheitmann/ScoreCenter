using System;
using System.Globalization;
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
        private const int MaxRetryDelayMilliseconds = 10000;

        public static string Get(string relativePath, CancellationToken cancel = default(CancellationToken))
        {
            for (int attempt = 1; ; attempt++)
            {
                cancel.ThrowIfCancellationRequested();
                int delay = 0;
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
                    // 429 (rate limit), 503/504/408 and timeouts clear within seconds; retry with bounded backoff.
                    if (attempt >= MaxAttempts || !IsTransient(ex))
                    {
                        throw;
                    }
                    delay = RetryDelayMilliseconds[attempt - 1];
                    if (StatusCodeOf(ex) == 429)
                    {
                        int retryAfter = RetryAfterMilliseconds(ex);
                        if (retryAfter > delay)
                        {
                            delay = retryAfter;
                        }
                    }
                    if (ex.Response != null)
                    {
                        ex.Response.Close();
                    }
                }
                while (delay > 0)
                {
                    cancel.ThrowIfCancellationRequested();
                    int step = Math.Min(100, delay);
                    Thread.Sleep(step);
                    delay -= step;
                }
                cancel.ThrowIfCancellationRequested();
            }
        }

        private static bool IsTransient(WebException ex)
        {
            if (ex.Status == WebExceptionStatus.Timeout)
            {
                return true;
            }
            int status = StatusCodeOf(ex);
            return status == 429 || status == 503 || status == 504 || status == 408;
        }

        private static int StatusCodeOf(WebException ex)
        {
            HttpWebResponse response = ex.Response as HttpWebResponse;
            return response == null ? 0 : (int)response.StatusCode;
        }

        /// <summary>Respects Retry-After on 429 responses, capped so a live refresh cannot stall indefinitely.</summary>
        private static int RetryAfterMilliseconds(WebException ex)
        {
            HttpWebResponse response = ex.Response as HttpWebResponse;
            if (response == null)
            {
                return 0;
            }
            string value = response.Headers["Retry-After"];
            int seconds;
            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out seconds) && seconds > 0)
            {
                return Math.Min(seconds * 1000, MaxRetryDelayMilliseconds);
            }
            DateTime retryDate;
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out retryDate))
            {
                int milliseconds = (int)(retryDate - DateTime.UtcNow).TotalMilliseconds;
                return Math.Max(0, Math.Min(milliseconds, MaxRetryDelayMilliseconds));
            }
            return 0;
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
