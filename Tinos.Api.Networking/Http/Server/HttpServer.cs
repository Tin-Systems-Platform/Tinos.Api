using System.Security.Authentication;
using Cosmos.Network.Http;
using Tinos.Api.Networking.Core.Http;
using Tinos.Api.Networking.Interfaces;

namespace Tinos.Api.Networking.Http.Server
{
    /// <summary>
    /// Represents an HTTP server that can handle incoming HTTP requests.
    /// Official and built-in implementation of the IHttpServer interface.
    /// Reccommended to use this class for HTTP server functionality in your OS.
    /// </summary>
    public class HttpServer : IHttpServer
    {
        private HttpListener _listener;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// Gets or sets the protocol scheme used by the server. Supported values are "http" and "https".
        /// </summary>
        public string Scheme { get; set; } = "http";

        /// <summary>
        /// Gets or sets the certificate and private key used by an HTTPS server.
        /// </summary>
        public X509Certificate2? HttpsCert { get; set; }

        /// <summary>
        /// Gets or sets the TLS protocols offered by an HTTPS server.
        /// </summary>
        public SslProtocols SslProtocols { get; set; } = System.Security.Authentication.SslProtocols.None;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public HttpServer(int port)
        {
            Port = port;
        }

        /// <summary>
        /// Creates a server that listens on the specified port and protocol scheme.
        /// </summary>
        /// <param name="port">The port on which the server listens.</param>
        /// <param name="scheme">The protocol scheme: "http" or "https".</param>
        public HttpServer(int port, string scheme) : this(port)
        {
            Scheme = scheme;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public void Start()
        {
            var scheme = Scheme?.ToLowerInvariant();
            if (scheme is not "http" and not "https")
            {
                throw new NotSupportedException("Only HTTP and HTTPS server schemes are supported.");
            }

            var listener = new HttpListener(scheme, Port)
            {
                SslProtocols = SslProtocols
            };

            if (scheme == "https")
            {
                listener.HttpsCert = HttpsCert
                    ?? throw new InvalidOperationException("An HTTPS server requires a certificate with its private key.");
            }

            _listener = listener;
            _listener.Start();

            while (_listener.IsListening)
            {
                HttpListenerContext context = _listener.GetContext();

                if (context == null)
                    break;

                HandleRequest(context);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public void Stop()
        {
            _listener.Stop();
            _listener.Close();
        }

        private void HandleRequest(HttpListenerContext context)
        {
            HttpRequest request = ConvertRequest(context.Request);
            HttpResponse response = new HttpResponse();

            if (RequestHandler == null)
            {
                response.StatusCode = 503;
                response.Body = "No request handler registered.";
            }
            else
            {
                RequestHandler.Invoke(request, response);
            }

            WriteResponse(context.Response, response);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public Action<HttpRequest, HttpResponse>? RequestHandler { get; set; }

        private HttpRequest ConvertRequest(HttpListenerRequest source)
        {
            var request = new HttpRequest
            {
                Method = source.HttpMethod,
                Url = source.RawUrl,
                Protocol = source.ProtocolVersion.ToString(),
                Headers = new Dictionary<string, string>(
                    StringComparer.OrdinalIgnoreCase)
            };

            foreach (string key in source.Headers.AllKeys)
            {
                if (key != null)
                    request.Headers[key] = source.Headers[key];
            }

            
            request.Body = source.InputStream != null ? new StreamReader(source.InputStream).ReadToEnd() : string.Empty;

            return request;
        }

        private void WriteResponse(HttpListenerResponse source, HttpResponse response)
        {
            source.StatusCode = response.StatusCode;

            foreach (var header in response.Headers)
            {
                source.Headers.Add(header.Key, header.Value);
            }

            if (!string.IsNullOrEmpty(response.Body))
            {
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(response.Body);
                source.ContentLength64 = buffer.Length;
                using (var output = source.OutputStream)
                {
                    output.Write(buffer, 0, buffer.Length);
                }
            }
        }
    }
}