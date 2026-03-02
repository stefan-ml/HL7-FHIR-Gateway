using Hl7.Fhir.Rest;
using Microsoft.Extensions.Options;

namespace FhirGateway.Services;

public sealed class FhirOptions
{
    public string BaseUrl { get; set; } = default!;
}

public sealed class FhirClientFactory
{
    private readonly FhirOptions _options;

    public FhirClientFactory(IOptions<FhirOptions> options)
    {
        _options = options.Value;
    }

    public FhirClient Create()
    {
        var settings = new FhirClientSettings
        {
            PreferredFormat = ResourceFormat.Json,
            VerifyFhirVersion = false
        };

        return new FhirClient(_options.BaseUrl, settings);
    }
}