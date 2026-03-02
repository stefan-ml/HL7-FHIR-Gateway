using Hl7.Fhir.Model;
using Hl7.Fhir.Rest;

namespace FhirGateway.Services;

public sealed class PatientResolver
{
    private const string SourcePatientIdSystem = "urn:synthea:patient-id";

    public async Task<string?> ResolvePatientReferenceAsync(FhirClient client, string sourcePatientId, CancellationToken ct)
    {
        var bundle = await client.SearchAsync<Patient>(
            new[] { $"identifier={SourcePatientIdSystem}|{sourcePatientId}" },
            ct: ct
        );

        var match = bundle.Entry?.FirstOrDefault()?.Resource as Patient;
        if (match?.Id is null) return null;

        return $"Patient/{match.Id}";
    }
}