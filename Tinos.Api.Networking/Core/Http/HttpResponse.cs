namespace Tinos.Api.Networking.Core.Http
{
    /// <summary>
    /// Represents an HTTP response that can be sent back to an HTTP client.
    /// </summary>
    public class HttpResponse
    {
        /// <summary>
        /// Gets or sets the HTTP status code of the response (e.g., 200 for OK, 404 for Not Found).
        /// </summary>
        public int StatusCode { get; set; } = 200;

        /// <summary>
        /// Gets or sets the headers of the response as a dictionary of key-value pairs, where the key is the header name and the value is the header value.
        /// </summary>
        public Dictionary<string, string> Headers { get; set; }

        /// <summary>
        /// Gets or sets the body of the response, which contains the data sent back to the client (e.g., HTML content, JSON payload).
        /// This property is optional and may be null or empty for responses that do not include a body (e.g., 204 No Content responses).
        /// </summary>
        public string Body { get; set; }
    }
}