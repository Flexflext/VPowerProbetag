using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace VPowerProbetag.Infrastructure
{
    /// <summary>
    /// Verbindet einen offenen Dialog am PC mit der Foto-Seite am Handy.
    /// Jeder Link gilt nur kurz und nur für ein Foto, deshalb ist am Handy kein Login nötig.
    /// </summary>
    public class PhoneUploadLinks(TimeProvider timeProvider)
    {
        public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

        private readonly ConcurrentDictionary<string, Link> _links = new();

        public string Create(Action<byte[], string> onPhoto)
        {
            foreach (var (oldToken, link) in _links)
            {
                if (IsExpired(link))
                    _links.TryRemove(oldToken, out _);
            }

            var token = RandomNumberGenerator.GetHexString(32, lowercase: true);
            _links[token] = new Link(onPhoto, timeProvider.GetUtcNow() + Lifetime);
            return token;
        }

        public bool IsValid(string token)
        {
            return _links.TryGetValue(token, out var link) && !IsExpired(link);
        }

        /// <returns>false, wenn der Link abgelaufen oder schon benutzt ist.</returns>
        public bool TrySend(string token, byte[] image, string contentType)
        {
            if (!_links.TryRemove(token, out var link) || IsExpired(link))
                return false;

            link.OnPhoto(image, contentType);
            return true;
        }

        public void Remove(string token)
        {
            _links.TryRemove(token, out _);
        }

        private bool IsExpired(Link link)
        {
            return link.ExpiresAt <= timeProvider.GetUtcNow();
        }

        private record Link(Action<byte[], string> OnPhoto, DateTimeOffset ExpiresAt);
    }
}
