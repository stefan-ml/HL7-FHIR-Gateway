using Hl7.Fhir.Model;
using Hl7.Fhir.Rest;

namespace FhirGateway.Services;

public sealed class FhirUpsertService
{
    public async Task<T> UpsertByIdentifierAsync<T>(
    FhirClient client,
    T resource,
    string identifierSystem,
    string identifierValue,
    CancellationToken ct) where T : Resource, new()
    {
        var bundle = await client.SearchAsync<T>(
            new[] { $"identifier={identifierSystem}|{identifierValue}" },
            ct: ct
        );

        var existing = bundle.Entry?.FirstOrDefault()?.Resource as T;

        if (existing?.Id is not null)
        {
            resource.Id = existing.Id;
            return await client.UpdateAsync(resource, ct: ct);
        }

        return await client.CreateAsync(resource, ct: ct);
    }
}