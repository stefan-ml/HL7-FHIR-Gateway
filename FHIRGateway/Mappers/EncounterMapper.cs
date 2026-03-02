using Hl7.Fhir.Model;
using FhirGateway.Models;

namespace FhirGateway.Mappers;

public static class EncounterMapper
{
    private const string SourceEncounterIdSystem = "urn:synthea:encounter-id";

    public static Encounter ToFhir(SyntheaEncounterRow row, string patientRef)
    {
        var e = new Encounter
        {
            Status = Encounter.EncounterStatus.Finished,
            Subject = new ResourceReference(patientRef),
            Class = new Coding(
                "http://terminology.hl7.org/CodeSystem/v3-ActCode",
                "AMB",
                "ambulatory"
                 )
        };

        e.Identifier.Add(new Identifier(SourceEncounterIdSystem, row.Id));

        if (DateTime.TryParse(row.Date, out var d))
        {
            e.Period = new Period
            {
                Start = d.ToString("yyyy-MM-dd")
            };
        }

        if (!string.IsNullOrWhiteSpace(row.Code) || !string.IsNullOrWhiteSpace(row.Description))
        {
            e.Type = new List<CodeableConcept>
            {
                new CodeableConcept(
                    system: GuessCodeSystem(row.Code),
                    code: row.Code,
                    display: row.Description,
                    text: row.Description
                )
            };
        }

        if (!string.IsNullOrWhiteSpace(row.ReasonCode) || !string.IsNullOrWhiteSpace(row.ReasonDescription))
        {
            e.ReasonCode = new List<CodeableConcept>
            {
                new CodeableConcept(
                    system: GuessCodeSystem(row.ReasonCode),
                    code: row.ReasonCode,
                    display: row.ReasonDescription,
                    text: row.ReasonDescription
                )
            };
        }

        e.Meta ??= new Meta();
        e.Meta.Profile = new List<string>
        {
            "http://rs.demo/fhir/StructureDefinition/rs-encounter"
        };

        return e;
    }

    private static string? GuessCodeSystem(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        return long.TryParse(code, out _) ? "http://snomed.info/sct" : "urn:synthea:code";
    }
}