using System;
using System.IO;
using System.Net;
using System.Text;

namespace ScoreCenter
{
    /// <summary>Minimal HTTP client for the public OpenLigaDB API (no API key required).</summary>
    public static class OpenLigaDbClient
    {
        private const string BaseUrl = "https://api.openligadb.de/";
        private const int TimeoutMilliseconds = 15000;

        public static string Get(string relativePath)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(BaseUrl + relativePath);
            request.Method = "GET";
            request.Timeout = TimeoutMilliseconds;
            request.ReadWriteTimeout = TimeoutMilliseconds;
            request.UserAgent = "ScoreCenter/0.1 (MediaPortal plugin)";
            request.Accept = "application/json";
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            // No system proxy autodetection: WPAD lookups can block for minutes without a timeout.
            request.Proxy = null;
            request.KeepAlive = false;

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
