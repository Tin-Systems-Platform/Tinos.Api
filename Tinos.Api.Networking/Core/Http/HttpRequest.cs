namespace Tinos.Api.Networking.Core.Http;

/// <summary>
/// Represents an HTTP request that can be sent to an HTTP server.
/// </summary>
public class HttpRequest
{
    /// <summary>
    /// Gets or sets the HTTP method (e.g., GET, POST, PUT, DELETE) of the request.
    /// </summary>
    public string Method { get; set; }

    /// <summary>
    /// Gets or sets the URL of the request, including the path and query parameters.
    /// When connecting to a server instance on same machine, the URL should be in the format of "http://localhost:port/path" or "http://127.0.0.1:port/path".
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Gets or sets the protocol version (e.g., HTTP/1.1, HTTP/2) of the request.
    /// Currently only HTTP/1.1 is supported as Cosmos.Network.Http doesn't support higher versions of HTTP yet. 
    /// This property is included for future compatibility and potential support for newer HTTP versions.
    /// </summary>
    public string Protocol { get; set; }

    /// <summary>
    /// Gets or sets the headers of the request as a dictionary of key-value pairs, where the key is the header name and the value is the header value.
    /// </summary>
    public Dictionary<string, string> Headers { get; set; }

    /// <summary>
    /// Gets or sets the body of the request, which contains the data sent with the request (e.g., form data, JSON payload).
    /// This property is optional and may be null or empty for requests that do not include a body (e.g., GET requests). The body is typically used for requests that send data to the server, such as POST or PUT requests.
    /// </summary>
    public string Body { get; set; }
}