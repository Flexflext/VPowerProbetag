using VPowerProbetag.Infrastructure;

namespace VPowerProbetag.Tests.Services
{
    public class PhoneUploadTests
    {
        private readonly TestClock _clock = new();
        private readonly PhoneUploadLinks _links;
        private readonly List<byte[]> _received = [];

        public PhoneUploadTests() => _links = new PhoneUploadLinks(_clock);

        private string CreateLink() => _links.Create((image, _) => _received.Add(image));

        [Fact]
        public void Foto_kommt_nur_beim_passenden_Dialog_an()
        {
            var otherDialog = new List<byte[]>();
            _links.Create((image, _) => otherDialog.Add(image));
            var token = CreateLink();

            Assert.True(_links.TrySend(token, [1, 2], "image/jpeg"));

            Assert.Equal([1, 2], Assert.Single(_received));
            Assert.Empty(otherDialog);
        }

        [Fact]
        public void Link_gilt_nur_fuer_ein_Foto()
        {
            var token = CreateLink();
            _links.TrySend(token, [1], "image/jpeg");

            Assert.False(_links.IsValid(token));
            Assert.False(_links.TrySend(token, [2], "image/jpeg"));
            Assert.Single(_received);
        }

        [Fact]
        public void Abgelaufener_Link_nimmt_kein_Foto_an()
        {
            var token = CreateLink();
            _clock.Now += PhoneUploadLinks.Lifetime;

            Assert.False(_links.IsValid(token));
            Assert.False(_links.TrySend(token, [1], "image/jpeg"));
            Assert.Empty(_received);
        }

        [Fact]
        public void Geschlossener_Dialog_nimmt_kein_Foto_an()
        {
            var token = CreateLink();
            _links.Remove(token);

            Assert.False(_links.TrySend(token, [1], "image/jpeg"));
            Assert.Empty(_received);
        }

        [Theory]
        [InlineData("https://fahrzeuge.example/", "http://127.0.0.1:5000", "https://fahrzeuge.example/")]
        [InlineData("http://localhost:5020/", "http://0.0.0.0:5020", "http://192.168.0.10:5020/")]
        [InlineData("http://localhost:5020/", "http://[::]:5020", "http://192.168.0.10:5020/")]
        [InlineData("http://localhost:5020/", "http://localhost:5020", null)]
        public void Adresse_ist_vom_Handy_erreichbar(string browser, string server, string? expected)
        {
            Assert.Equal(expected, PhoneAddress.Find(new Uri(browser), [server], "192.168.0.10")?.ToString());
        }

        private class TestClock : TimeProvider
        {
            public DateTimeOffset Now { get; set; } = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

            public override DateTimeOffset GetUtcNow() => Now;
        }
    }
}
