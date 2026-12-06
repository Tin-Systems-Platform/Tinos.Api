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
