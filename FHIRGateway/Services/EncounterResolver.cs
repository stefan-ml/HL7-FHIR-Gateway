using Hl7.Fhir.Model;
using Hl7.Fhir.Rest;

namespace FhirGateway.Services;

public sealed class EncounterResolver
{
    private const string SourceEncounterIdSystem = "urn:synthea:encounter-id";

    public async Task<string?> ResolveEncounterReferenceAsync(FhirClient client, string sourceEncounterId, CancellationToken ct)
    {
        var bundle = await client.SearchAsync<Encounter>(
            new[] { $"identifier={SourceEncounterIdSystem}|{sourceEncounterId}" },
            ct: ct
        );

        var match = bundle.Entry?.FirstOrDefault()?.Resource as Encounter;
        if (match?.Id is null) return null;

        return $"Encounter/{match.Id}";
    }
}