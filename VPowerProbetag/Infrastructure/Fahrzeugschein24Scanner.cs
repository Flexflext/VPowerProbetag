using Microsoft.Extensions.Options;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using VPowerProbetag.AppSettingsOptions;
using VPowerProbetag.Models;
using VPowerProbetag.Validation;

namespace VPowerProbetag.Infrastructure
{
    /// <summary>Anbindung an https://fahrzeugschein24.de/api-docs</summary>
    public class Fahrzeugschein24Scanner : IVehicleDocumentScanner
    {
        private const double MinConfidence = 0.8;

        private readonly HttpClient _http;
        private readonly VehicleScanOptions _options;
        private readonly ILogger<Fahrzeugschein24Scanner> _logger;

        public Fahrzeugschein24Scanner(
            HttpClient http,
            IOptions<VehicleScanOptions> options,
            ILogger<Fahrzeugschein24Scanner> logger)
        {
            _http = http;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<VehicleScanResult> ScanAsync(byte[] image, string contentType, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_options.ApiKey))
                throw new InvalidOperationException("Das Auslesen ist nicht eingerichtet: Es fehlt der API-Schlüssel (VehicleScan:ApiKey).");

            try
            {
                using var form = CreateForm(image, contentType);
                using var request = new HttpRequestMessage(HttpMethod.Post, "v1/extract") { Content = form };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

                using var response = await _http.SendAsync(request, ct);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogWarning("Fahrzeugschein24 antwortete mit Status {Status}: {Error}",
                        (int)response.StatusCode, body.Length > 500 ? body[..500] : body);
                    throw new InvalidOperationException(GetErrorMessage(response.StatusCode));
                }

                await using var stream = await response.Content.ReadAsStreamAsync(ct);
                using var json = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
                return Map(json.RootElement);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Fahrzeugschein24 ist nicht erreichbar");
                throw new InvalidOperationException("Der Auslesedienst ist nicht erreichbar. Bitte später erneut versuchen.", ex);
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                throw new InvalidOperationException("Der Auslesedienst hat nicht rechtzeitig geantwortet. Bitte erneut versuchen.", ex);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Antwort von Fahrzeugschein24 ist kein gültiges JSON");
                throw new InvalidOperationException("Die Antwort des Auslesedienstes konnte nicht verarbeitet werden.", ex);
            }
        }

        /// <summary>
        /// .NET sendet Feldnamen ohne und die Boundary mit Anführungszeichen. Strenge Server finden das Bild dann nicht (400),
        /// deshalb werden die Header hier wie bei curl und Browsern gesetzt.
        /// </summary>
        private static MultipartFormDataContent CreateForm(byte[] image, string contentType)
        {
            var boundary = $"----VehicleScan{Guid.NewGuid():N}";
            var form = new MultipartFormDataContent(boundary);
            form.Headers.ContentType = MediaTypeHeaderValue.Parse($"multipart/form-data; boundary={boundary}");

            var file = new ByteArrayContent(image);
            file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            // Neutraler Dateiname, der Originalname könnte personenbezogen sein.
            file.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "\"file\"",
                FileName = contentType switch
                {
                    "image/png" => "\"scan.png\"",
                    "image/webp" => "\"scan.webp\"",
                    _ => "\"scan.jpg\""
                }
            };
            form.Add(file);

            AddText("services", "extraction");
            AddText("document_check", "true");
            return form;

            void AddText(string name, string value)
            {
                var part = new StringContent(value);
                part.Headers.ContentType = null;
                part.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data") { Name = $"\"{name}\"" };
                form.Add(part);
            }
        }

        private VehicleScanResult Map(JsonElement root)
        {
            EnsureRegistrationDocument(root);

            if (!TryGet(root, "fields", out var fields) || fields.ValueKind != JsonValueKind.Object)
                throw new InvalidOperationException("Die Antwort des Auslesedienstes konnte nicht verarbeitet werden.");

            LogFieldNamesIfIncomplete(fields);

            List<string> missing = [];
            List<string> uncertain = [];

            string? Read(string label, int maxLength, params string[] keys)
            {
                List<string> parts = [];
                var isUncertain = false;

                foreach (var key in keys)
                {
                    if (GetValue(fields, key, out var confidence) is not { } value)
                        continue;

                    parts.Add(value);
                    isUncertain |= confidence < MinConfidence;
                }

                if (parts.Count == 0)
                {
                    missing.Add(label);
                    return null;
                }

                if (isUncertain)
                    uncertain.Add(label);

                var text = string.Join(' ', parts);
                return text.Length > maxLength ? text[..maxLength] : text;
            }

            var result = new VehicleScanResult
            {
                LicensePlate = Read("Kennzeichen", VehicleLimits.LicensePlate, "registrationNumber"),
                Vin = Read("FIN", 40, "vin")?.Replace(" ", "").ToUpperInvariant(),
                FirstRegistration = ParseDate(Read("Erstzulassung", 10, "ez")),
                InspectionValidUntil = ParseInspection(Read("HU gültig bis", 10, "hu")),
                Manufacturer = Read("Hersteller", VehicleLimits.Manufacturer, "d1"),
                Model = Read("Modell", VehicleLimits.Model, _options.ModelFields),
                TypeDesignation = Read("Typ / Variante / Version", VehicleLimits.TypeDesignation, _options.TypeDesignationFields),
                ManufacturerCode = Read("HSN", VehicleLimits.ManufacturerCode, "hsn"),
                TypeCode = Read("TSN", VehicleLimits.TypeCode, "tsn"),
                Owner = Read("Halter", VehicleLimits.Owner, _options.OwnerFields)
            };

            if (result.FirstRegistration is null && !missing.Contains("Erstzulassung"))
                missing.Add("Erstzulassung");
            if (result.InspectionValidUntil is null && !missing.Contains("HU gültig bis"))
                missing.Add("HU gültig bis");

            if (TryGet(root, "vin_valid", out var vinValid) && vinValid.ValueKind == JsonValueKind.False)
                result.Hints.Add("Die Prüfziffer passt nicht zur FIN. Bitte die FIN besonders genau prüfen.");
            if (uncertain.Count > 0)
                result.Hints.Add($"Unsicher gelesen: {string.Join(", ", uncertain)}");
            if (missing.Count > 0)
                result.Hints.Add($"Nicht erkannt: {string.Join(", ", missing)}");

            return result;
        }

        private static void EnsureRegistrationDocument(JsonElement root)
        {
            if (!TryGet(root, "document_check", out var check)
                || !TryGet(check, "is_fahrzeugschein", out var isDocument)
                || isDocument.ValueKind != JsonValueKind.False)
                return;

            var type = TryGet(check, "document_type", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;

            throw new InvalidOperationException(type switch
            {
                "zb1_back" => "Das ist die Rückseite des Fahrzeugscheins. Bitte die Vorderseite hochladen.",
                "zb2" => "Das ist ein Fahrzeugbrief (Teil II). Bitte den Fahrzeugschein (Teil I) hochladen.",
                "unreadable" => "Das Bild ist nicht lesbar. Bitte ein schärferes Foto hochladen.",
                _ => "Auf dem Bild wurde kein Fahrzeugschein erkannt."
            });
        }

        private void LogFieldNamesIfIncomplete(JsonElement fields)
        {
            if (_options.OwnerFields.Length > 0 && _options.ModelFields.Length > 0 && _options.TypeDesignationFields.Length > 0)
                return;

            // Nur Feldnamen, keine Werte (personenbezogene Daten).
            _logger.LogInformation(
                "VehicleScan: Halter-, Modell- oder Typfelder sind nicht konfiguriert. Verfügbare Feldnamen: {Fields}",
                string.Join(", ", fields.EnumerateObject().Select(p => p.Name)));
        }

        private static string? GetValue(JsonElement fields, string key, out double confidence)
        {
            confidence = 1;

            if (!TryGet(fields, key, out var field))
                return null;

            var value = field;
            if (field.ValueKind == JsonValueKind.Object)
            {
                if (!field.TryGetProperty("value", out value))
                    return null;
                if (field.TryGetProperty("confidence", out var c) && c.ValueKind == JsonValueKind.Number)
                    confidence = c.GetDouble();
            }

            var text = value.ValueKind switch
            {
                JsonValueKind.String => value.GetString()?.Trim(),
                JsonValueKind.Number => value.GetRawText(),
                _ => null
            };

            return string.IsNullOrEmpty(text) ? null : text;
        }

        private static bool TryGet(JsonElement element, string name, out JsonElement value)
        {
            value = default;
            return element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out value);
        }

        // Die Doku zeigt für "ez" beide Schreibweisen.
        private static DateTime? ParseDate(string? text)
        {
            return DateTime.TryParseExact(text, ["yyyy-MM-dd", "dd.MM.yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : null;
        }

        // "hu" ist MM/JJJJ, die HU gilt bis zum Monatsende.
        private static DateTime? ParseInspection(string? text)
        {
            return DateTime.TryParseExact(text, ["MM/yyyy", "M/yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var month)
                ? month.AddMonths(1).AddDays(-1)
                : null;
        }

        private static string GetErrorMessage(HttpStatusCode status)
        {
            return (int)status switch
            {
                401 => "Der API-Schlüssel für den Auslesedienst ist ungültig.",
                402 => "Der Tarif des Auslesedienstes enthält diese Funktion nicht.",
                413 => "Das Bild ist zu groß.",
                415 => "Dieses Bildformat wird nicht unterstützt.",
                429 => "Das Limit des Auslesedienstes ist erreicht. Bitte später erneut versuchen oder das Monatskontingent prüfen.",
                _ => "Der Auslesedienst konnte das Bild nicht verarbeiten. Bitte später erneut versuchen."
            };
        }
    }
}
