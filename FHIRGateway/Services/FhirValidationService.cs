using System.Net.Http.Headers;
using System.Text;
using Hl7.Fhir.Model;
using Hl7.Fhir.Serialization;

namespace FhirGateway.Services;

public sealed class FhirValidationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly FhirJsonSerializer _serializer = new();
    private readonly FhirJsonParser _parser = new();

    public FhirValidationService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ValidationResult> ValidateAsync(Resource resource, CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient("FhirRaw");

        // POST {base}/{ResourceType}/$validate
        var url = $"{resource.TypeName}/$validate";

        var json = _serializer.SerializeToString(resource);
        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        req.Content = new StringContent(json, Encoding.UTF8, "application/fhir+json");
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/fhir+json"));

        using var resp = await client.SendAsync(req, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);

        if (!resp.IsSuccessStatusCode)
        {
            var oo = TryParseOperationOutcome(body);
            return ValidationResult.Fail(resp.StatusCode, oo, body);
        }

        var outcome = TryParseOperationOutcome(body);
        if (outcome is not null)
        {
            var hasError = outcome.Issue?.Any(i =>
                i.Severity == OperationOutcome.IssueSeverity.Error ||
                i.Severity == OperationOutcome.IssueSeverity.Fatal) == true;

            return hasError
                ? ValidationResult.Fail(resp.StatusCode, outcome, body)
                : ValidationResult.Ok(outcome);
        }

        return ValidationResult.Ok(null);
    }

    private OperationOutcome? TryParseOperationOutcome(string json)
    {
        try
        {
            var resource = _parser.Parse<Resource>(json);
            return resource as OperationOutcome;
        }
        catch
        {
            return null;
        }
    }
}

public sealed record ValidationResult(
    bool IsValid,
    System.Net.HttpStatusCode StatusCode,
    OperationOutcome? Outcome,
    string? RawBody)
{
    public static ValidationResult Ok(OperationOutcome? oo) =>
        new(true, System.Net.HttpStatusCode.OK, oo, null);

    public static ValidationResult Fail(System.Net.HttpStatusCode code, OperationOutcome? oo, string? raw) =>
        new(false, code, oo, raw);
}