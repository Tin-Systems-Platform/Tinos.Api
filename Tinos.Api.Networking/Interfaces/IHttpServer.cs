using Cosmos.Network.Http;
using Tinos.Api.Networking.Core.Http;

namespace Tinos.Api.Networking.Interfaces
{
    /// <summary>
    /// Represents an HTTP server that can handle incoming HTTP requests.
    /// This interface defines a contract for implementing HTTP server functionality in a networking context.
    /// </summary>
    public interface IHttpServer
    {
        /// <summary>
        /// Gets or sets the port number on which the HTTP server listens for incoming requests.
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// Starts the HTTP server and begins listening for incoming requests.
        /// </summary>
        void Start();

        /// <summary>
        /// Stops the HTTP server and ceases listening for incoming requests.
        /// </summary>
        void Stop();

        /// <summary>
        /// Gets or sets the request handler action that processes incoming HTTP requests and generates responses.
        /// Controlled externally by the user of the HTTP server. This allows for custom request handling logic to be defined outside of the server implementation.
        /// Should be implemented in either the OS or the app.
        /// </summary>
        public Action<HttpRequest, HttpResponse>? RequestHandler { get; set; }
    }

}