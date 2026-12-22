using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Net;
using VPowerProbetag.AppSettingsOptions;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Models;
using VPowerProbetag.Tests.Infrastructure;

namespace VPowerProbetag.Tests.Services
{
    public class Fahrzeugschein24ScannerTests
    {
        private const string FullResponse = """
            {
              "document_check": { "is_fahrzeugschein": true, "document_type": "zb1" },
              "fields": {
                "registrationNumber": { "value": "DU VP 1", "confidence": 0.99 },
                "vin": { "value": "wvwzzz1jz3w386752", "confidence": 0.99 },
                "ez": { "value": "2020-03-15", "confidence": 0.99 },
                "hu": { "value": "02/2028", "confidence": 0.99 },
                "d1": { "value": "VW", "confidence": 0.99 },
                "d2_1": { "value": "1J", "confidence": 0.99 },
                "d2_2": null,
                "d2_3": { "value": "ABC", "confidence": 0.99 },
                "d3": { "value": "GOLF", "confidence": 0.99 },
                "hsn": { "value": "0603", "confidence": 0.99 },
                "tsn": { "value": "BGU", "confidence": 0.99 },
                "firstname": { "value": "MAX", "confidence": 0.99 },
                "name1": { "value": "MUSTERMANN", "confidence": 0.99 }
              },
              "vin_valid": true
            }
            """;

        private static Fahrzeugschein24Scanner CreateScanner(FakeHttpMessageHandler handler, string apiKey = "test-key") => new(
            new HttpClient(handler) { BaseAddress = new Uri("https://scan.example/") },
            Options.Create(new VehicleScanOptions
            {
                ApiKey = apiKey,
                OwnerFields = ["firstname", "name1"],
                ModelFields = ["d3"],
                TypeDesignationFields = ["d2_1", "d2_2", "d2_3"]
            }),
            NullLogger<Fahrzeugschein24Scanner>.Instance);

        private static Task<VehicleScanResult> ScanAsync(string response) =>
            CreateScanner(new FakeHttpMessageHandler(HttpStatusCode.OK, response)).ScanAsync([1, 2, 3], "image/png");

        [Fact]
        public async Task Alle_Felder_werden_uebernommen()
        {
            var result = await ScanAsync(FullResponse);

            Assert.Equal("DU VP 1", result.LicensePlate);
            Assert.Equal("WVWZZZ1JZ3W386752", result.Vin);
            Assert.Equal(new DateTime(2020, 3, 15), result.FirstRegistration);
            Assert.Equal(new DateTime(2028, 2, 29), result.InspectionValidUntil);
            Assert.Equal("VW", result.Manufacturer);
            Assert.Equal("GOLF", result.Model);
            Assert.Equal("1J ABC", result.TypeDesignation);
            Assert.Equal("0603", result.ManufacturerCode);
            Assert.Equal("BGU", result.TypeCode);
            Assert.Equal("MAX MUSTERMANN", result.Owner);
            Assert.Empty(result.Hints);
        }

        [Fact]
        public async Task Anfrage_enthaelt_Schluessel_und_Bild_im_erwarteten_Format()
        {
            var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, FullResponse);

            await CreateScanner(handler).ScanAsync([1, 2, 3], "image/png");

            Assert.Equal("https://scan.example/v1/extract", handler.RequestUri!.ToString());
            Assert.Equal("Bearer test-key", handler.Authorization);
            // Ohne Anführungszeichen um die Namen antwortet der Dienst mit 400.
            Assert.Contains("name=\"file\"; filename=\"scan.png\"", handler.RequestBody);
            Assert.Contains("name=\"services\"", handler.RequestBody);
            Assert.DoesNotContain("boundary=\"", handler.ContentType);
        }

        [Theory]
        [InlineData("14.03.2019")]
        [InlineData("2019-03-14")]
        public async Task Erstzulassung_wird_in_beiden_Schreibweisen_gelesen(string value)
        {
            var result = await ScanAsync("{ \"fields\": { \"ez\": { \"value\": \"" + value + "\" } } }");

            Assert.Equal(new DateTime(2019, 3, 14), result.FirstRegistration);
        }

        [Fact]
        public async Task Unsichere_und_fehlende_Felder_erzeugen_Hinweise()
        {
            var result = await ScanAsync("""
                {
                  "fields": {
                    "vin": { "value": "WVWZZZ1JZ3W386752", "confidence": 0.5 },
                    "hu": { "value": "unlesbar" }
                  },
                  "vin_valid": false
                }
                """);

            Assert.Contains(result.Hints, h => h.Contains("Prüfziffer"));
            Assert.Contains("Unsicher gelesen: FIN", result.Hints);
            Assert.Contains(result.Hints, h => h.StartsWith("Nicht erkannt:") && h.Contains("Kennzeichen") && h.Contains("HU gültig bis"));
        }

        [Theory]
        [InlineData("zb2", "Fahrzeugbrief")]
        [InlineData("zb1_back", "Rückseite")]
        [InlineData("unreadable", "nicht lesbar")]
        [InlineData("other", "kein Fahrzeugschein")]
        public async Task Falsches_Dokument_wird_verstaendlich_gemeldet(string type, string expected)
        {
            var response = "{ \"document_check\": { \"is_fahrzeugschein\": false, \"document_type\": \"" + type + "\" }, \"fields\": {} }";

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => ScanAsync(response));

            Assert.Contains(expected, ex.Message);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized, "API-Schlüssel")]
        [InlineData(HttpStatusCode.TooManyRequests, "Limit")]
        [InlineData(HttpStatusCode.BadGateway, "nicht verarbeiten")]
        public async Task Fehler_des_Dienstes_werden_verstaendlich_gemeldet(HttpStatusCode status, string expected)
        {
            var scanner = CreateScanner(new FakeHttpMessageHandler(status, "{}"));

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => scanner.ScanAsync([1], "image/png"));

            Assert.Contains(expected, ex.Message);
        }

        [Fact]
        public async Task Nicht_erreichbarer_Dienst_wird_gemeldet()
        {
            var scanner = CreateScanner(new FakeHttpMessageHandler(HttpStatusCode.OK, "", new HttpRequestException("offline")));

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => scanner.ScanAsync([1], "image/png"));

            Assert.Contains("nicht erreichbar", ex.Message);
        }

        [Fact]
        public async Task Ohne_Schluessel_wird_nichts_gesendet()
        {
            var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, FullResponse);

            await Assert.ThrowsAsync<InvalidOperationException>(() => CreateScanner(handler, apiKey: "").ScanAsync([1], "image/png"));

            Assert.Equal(0, handler.Calls);
        }

        [Fact]
        public void Nicht_erkannte_Felder_ueberschreiben_keine_Eingaben()
        {
            var model = new VehicleDataModel { Owner = "Von Hand", Vin = "ALT" };

            new VehicleScanResult { Vin = "NEU" }.ApplyTo(model);

            Assert.Equal("NEU", model.Vin);
            Assert.Equal("Von Hand", model.Owner);
        }
    }
}
