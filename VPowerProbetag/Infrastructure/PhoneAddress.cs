using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace VPowerProbetag.Infrastructure
{
    public static class PhoneAddress
    {
        /// <returns>null, wenn die App nur auf diesem Rechner erreichbar ist.</returns>
        public static Uri? Find(Uri browserAddress, IEnumerable<string> serverAddresses, string? networkIp)
        {
            if (!browserAddress.IsLoopback)
                return browserAddress;

            // "localhost" wäre auf dem Handy das Handy selbst, deshalb die IP-Adresse des Rechners nehmen.
            // Nur http, weil das Entwicklungszertifikat auf dem Handy nicht gültig ist.
            var openAddress = serverAddresses.FirstOrDefault(a =>
                a.StartsWith("http://0.0.0.0:") || a.StartsWith("http://[::]:"));

            if (openAddress is null || networkIp is null)
                return null;

            var port = openAddress[(openAddress.LastIndexOf(':') + 1)..].TrimEnd('/');
            return new Uri($"http://{networkIp}:{port}/");
        }

        /// <summary>Nimmt den Netzwerkanschluss mit Router, damit virtuelle Netze (z. B. von Docker) nicht stören.</summary>
        public static string? GetNetworkIp()
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up)
                .Select(n => n.GetIPProperties())
                .Where(p => p.GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork))
                .SelectMany(p => p.UnicastAddresses)
                .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                ?.Address.ToString();
        }
    }
}
