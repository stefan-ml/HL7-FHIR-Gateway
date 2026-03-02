using Hl7.Fhir.Model;
using FhirGateway.Models;

namespace FhirGateway.Mappers;

public static class PatientMapper
{
    private const string SourcePatientIdSystem = "urn:synthea:patient-id";
    private const string InsuranceIdSystem = "urn:rs:rfzo:insurance-id";

    public static Patient ToFhir(SyntheaPatientRow row)
    {
        var p = new Patient();

        p.Identifier.Add(new Identifier(SourcePatientIdSystem, row.patient));
        if (!string.IsNullOrWhiteSpace(row.ssn))
        {
            p.Identifier.Add(new Identifier(InsuranceIdSystem, row.ssn));
        }

        var name = new HumanName
        {
            Family = row.last,
            Given = string.IsNullOrWhiteSpace(row.first) ? Array.Empty<string>() : new[] { row.first! },
            Prefix = string.IsNullOrWhiteSpace(row.prefix) ? Array.Empty<string>() : new[] { row.prefix! },
            Suffix = string.IsNullOrWhiteSpace(row.suffix) ? Array.Empty<string>() : new[] { row.suffix! }
        };
        p.Name.Add(name);

        // gender: Synthea uses "M"/"F"
        p.Gender = row.gender?.Trim().ToUpperInvariant() switch
        {
            "M" => AdministrativeGender.Male,
            "F" => AdministrativeGender.Female,
            _ => AdministrativeGender.Unknown
        };

        // birthDate & deceased
        if (DateTime.TryParse(row.birthdate, out var bd))
            p.BirthDate = bd.ToString("yyyy-MM-dd");

        if (DateTime.TryParse(row.deathdate, out var dd))
            p.Deceased = new FhirDateTime(dd);

        if (!string.IsNullOrWhiteSpace(row.address))
        {
            p.Address.Add(new Address { Text = row.address });
        }

        if (!string.IsNullOrWhiteSpace(row.birthplace))
        {
            p.Extension.Add(new Extension(
                "http://example.org/fhir/StructureDefinition/patient-birthplace-text",
                new FhirString(row.birthplace)
            ));
        }

        p.Meta ??= new Meta();
        p.Meta.Profile = new List<string>
        {
            "http://rs.demo/fhir/StructureDefinition/rs-patient"
        };

        return p;
    }
}