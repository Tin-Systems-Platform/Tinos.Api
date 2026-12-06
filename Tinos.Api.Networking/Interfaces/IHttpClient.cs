using Tinos.Api.Networking.Core.Http;

namespace Tinos.Api.Networking.Interfaces
{
    /// <summary>
    /// Represents an HTTP client capable of sending HTTP requests
    /// and receiving HTTP responses.
    /// </summary>
    public interface IHttpClient
    {
        /// <summary>
        /// Sends an HTTP request and returns the corresponding response.
        /// </summary>
        /// <param name="request">The HTTP request to send.</param>
        /// <returns>The HTTP response received from the server.</returns>
        public HttpResponse SendRequest(HttpRequest request);
    }
}