using Cosmos.Kernel.System.Network;
using Tinos.Api.Networking.Interfaces;

namespace Tinos.Api.Networking.Core
{
    /// <summary>
    /// Represents a DNS resolver that can resolve hostnames to IP addresses.
    /// Official and built-in implementation of the IDnsResolver interface.
    /// Reccommended to use this class for DNS resolution in your OS.
    /// </summary>
    public class DnsResolver : IDnsResolver
    {

        /// <summary>
        /// The current DNS client.
        /// </summary>
        public static DnsClient Dns { get; private set; }

        /// <summary>
        /// The primary Google DNS address (8.8.8.8).
        /// </summary>
        public static Address PrimaryGoogleDnsAddress;

        /// <summary>
        /// The secondary Google DNS address (8.8.4.4).
        /// </summary>
        public static Address SecondaryGoogleDnsAddress;

        /// <summary>
        /// The primary Cloudflare DNS address (1.1.1.1).
        /// </summary>
        public static Address PrimaryCloudflareDnsAddress = new Address4(1, 1, 1, 1);

        /// <summary>
        /// The secondary Cloudflare DNS address (1.0.0.1).
        /// </summary>
        public static Address SecondaryCloudflareDnsAddress = new Address4(1, 0, 0, 1);


        /// <summary>
        /// Initializes the DNS resolver.
        /// </summary>
        public static void InitializeResolver(bool useGoogleDns = true, bool useCloudflareDns = false)
        {
            if (useGoogleDns)
            {
                ConfigureDnsClient(PrimaryGoogleDnsAddress, SecondaryGoogleDnsAddress);
            }
            else if (useCloudflareDns)
            {
                ConfigureDnsClient(PrimaryCloudflareDnsAddress, SecondaryCloudflareDnsAddress);
            }
            else
            {
                throw new NotImplementedException("No DNS resolver specified. Please specify either Google DNS or Cloudflare DNS for resolution.");
            }
        }
        static DnsResolver()
        {
            Dns = new DnsClient();
            SecondaryGoogleDnsAddress = new Address4(8, 8, 4, 4);
            PrimaryGoogleDnsAddress = new Address4(8, 8, 8, 8);

            InitializeResolver();
        }

        /// <summary>
        /// Resolves the specified hostname to its corresponding IP address.
        /// </summary>
        /// <param name="hostname">DNS hostname to resolve</param>
        /// <param name="useGoogleDns">Indicates whether to use Google DNS</param>
        /// <param name="useCloudflareDns">Indicates whether to use Cloudflare DNS</param>
        /// <returns>The IP address of the specified hostname</returns>
        /// <exception cref="NotImplementedException">Thrown when the DNS resolution is not implemented for the specified DNS provider.</exception>
        public static Address Resolve(string hostname, bool useGoogleDns, bool useCloudflareDns)
        {
            if (useGoogleDns)
            {
                // Use Google DNS for resolution
                return ResolveUsingGoogleDns(hostname);
            }
            else if (useCloudflareDns)
            {
                // Use Cloudflare DNS for resolution
                return ResolveUsingCloudflareDns(hostname);
            }
            else
            {
                throw new NotImplementedException("No DNS resolver specified. Please specify either Google DNS or Cloudflare DNS for resolution.");
            }
        }

        private static Address ResolveUsingGoogleDns(string hostname)
        {
            Dns.Connect(PrimaryGoogleDnsAddress);

            Dns.SendQuery(hostname);

            var result = Dns.Receive(10000);
            return result;
        }

        private static Address ResolveUsingCloudflareDns(string hostname)
        {
            Dns.Connect(PrimaryCloudflareDnsAddress);

            Dns.SendQuery(hostname);

            var result = Dns.Receive(10000);
            return result;
        }

        private static void ConfigureDnsClient(Address primaryDns, Address secondaryDns)
        {
            DnsConfig.Add(primaryDns);
            DnsConfig.Add(secondaryDns);
        }
    }
}