# Tinos.Api.Networking
The official Tinos networking library in Tinos.Api. 

It provides a simple and efficient way to handle HTTP requests and responses, making it easier to interact with web APIs.


## Limits
This library has limits. Those limits are mostly bound to Cosmos.Network.Http which is used under the hood. The limits are as follows:
* HTTP/1.1 only, IPv4 only, no proxy authentication, no content coding (a Cosmos kernel has no gzip to undo).
* No revocation check (OCSP or CRLs), no session resumption, no fetching of an intermediate certificate a server leaves out, no name constraints (a certificate with critical ones is refused, as mbedTLS refuses it).
* The server asks no client certificate and offers no ALPN. Certificates are read with RSA, EC (named curves), Ed25519 or Ed448 keys only.
* Cosmos's network stack takes no lock: a listener serving on one thread while requests run on another may run into each other. Keep the sockets to one thread at a time.

## HTTP client

The client uses the synchronous `Cosmos.Network.Http` API and accepts the destination URL on each request:

```csharp
using System;
using System.Text;
using CosmosHttpResponseMessage = Cosmos.Network.Http.HttpResponseMessage;
using CosmosStringContent = Cosmos.Network.Http.StringContent;
using TinosHttpClient = Tinos.Api.Networking.Http.Client.HttpClient;

using TinosHttpClient client = new() { Timeout = TimeSpan.FromSeconds(30) };

string text = client.GetString("http://example.com/");
byte[] data = client.GetByteArray("https://example.com/");

using CosmosHttpResponseMessage response = client.Post(
    "http://10.0.2.2:8000/api",
    new CosmosStringContent("{\"name\":\"cosmos\"}", Encoding.UTF8, "application/json"));
Console.WriteLine((int)response.StatusCode + " " + response.Content.ReadAsString());
```

HTTPS connections verify the server certificate against Cosmos.Network.Http's embedded Mozilla roots by default. The inherited `HttpsAuthentCert` property lets a client trust a specific CA, and `SslProtocols` can select TLS versions:

```csharp
using System.Security.Authentication;
using CosmosX509Certificate = Cosmos.Network.Http.X509Certificate;
using TinosHttpClient = Tinos.Api.Networking.Http.Client.HttpClient;

using TinosHttpClient client = new()
{
    HttpsAuthentCert = new CosmosX509Certificate(caPem),
    SslProtocols = SslProtocols.None
};
```

`SslProtocols.None` enables TLS 1.3 and 1.2. The package's `CertificateManager.AddCaCertificateBundle(...)` can replace the default roots for clients without a per-client CA certificate. Avoid `SslVerification.NoVerification` unless certificate verification is intentionally being disabled.

## HTTP server

The server remains HTTP by default. To serve HTTPS, provide a certificate with its private key (PEM or DER) and select the HTTPS scheme:

```csharp
using System.Security.Authentication;
using CosmosX509Certificate2 = Cosmos.Network.Http.X509Certificate2;
using Tinos.Api.Networking.Http.Server;

var server = new HttpServer(443, "https")
{
    HttpsCert = new CosmosX509Certificate2(certificatePem, privateKeyPem, null),
    SslProtocols = SslProtocols.None
};
server.RequestHandler = (request, response) =>
{
    response.Body = "Hello over HTTPS";
};
server.Start();
```

The `HttpsCert` and TLS protocol options can also be set after creating `HttpServer(port)`. `Start()` rejects unsupported schemes and HTTPS configurations without a certificate.
