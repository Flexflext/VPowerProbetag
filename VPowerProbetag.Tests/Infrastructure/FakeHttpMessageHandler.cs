using System.Net;
using System.Text;

namespace VPowerProbetag.Tests.Infrastructure
{
    public class FakeHttpMessageHandler(HttpStatusCode status, string body, Exception? exception = null) : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public Uri? RequestUri { get; private set; }
        public string? Authorization { get; private set; }
        public string? ContentType { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            RequestUri = request.RequestUri;
            Authorization = request.Headers.Authorization?.ToString();
            ContentType = request.Content!.Headers.ContentType?.ToString();
            RequestBody = await request.Content.ReadAsStringAsync(cancellationToken);

            if (exception is not null)
                throw exception;

            return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }
}
