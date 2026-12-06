using Cosmos.Kernel.System.Network;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tinos.Api.Networking.Interfaces
{
    /// <summary>
    /// Represents a DNS resolver that can resolve hostnames to IP addresses.
    /// This interface defines a contract for implementing DNS resolution functionality in a networking context.
    /// Only implement this interface if you are creating a custom DNS resolver for your OS.
    /// </summary>
    public interface IDnsResolver
    {
        /// <summary>
        /// Resolves the specified hostname to its corresponding IP address.
        /// </summary>
        /// <param name="hostname">DNS hostname to resolve</param>
        /// <param name="useGoogleDns">Indicates whether to use Google DNS</param>
        /// <param name="useCloudflareDns">Indicates whether to use Cloudflare DNS</param>
        /// <returns>The IP address of the specified hostname</returns>
        /// <exception cref="NotImplementedException">Thrown when the DNS resolution is not implemented for the specified DNS provider.</exception>
        public static abstract Address Resolve(string hostname, bool useGoogleDns, bool useCloudflareDns);

        /// <summary>
        /// Initializes the DNS resolver. This method should be called before using the resolver to ensure that it is properly set up and ready for DNS resolution.
        /// </summary>
        /// <returns></returns>
        public static abstract void InitializeResolver(bool useGoogleDns = true, bool useCloudflareDns = false);
    }
}