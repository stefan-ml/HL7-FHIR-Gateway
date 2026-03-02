using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Hl7.Fhir.Model;
using FhirGateway.Models;

namespace FhirGateway.Mappers;

public static class ObservationMapper
{
    private const string ObservationUpsertSystem = "urn:synthea:observation-key";

    public static Observation ToFhir(
        SyntheaObservationRow row,
        string patientRef,
        string? encounterRef)
    {
        var o = new Observation
        {
            Status = ObservationStatus.Final,
            Subject = new ResourceReference(patientRef),
            Encounter = encounterRef is null ? null : new ResourceReference(encounterRef)
        };

        if (DateTime.TryParse(row.Date, out var d))
        {
            o.Effective = new FhirDateTime(d);
        }

        // code (LOINC)
        o.Code = new CodeableConcept(
            "http://loinc.org",
            row.Code,
            row.Description,
            row.Description
        );

        if (TryParseDecimal(row.Value, out var decVal))
        {
            o.Value = new Quantity
            {
                Value = decVal,
                Unit = row.Units,
                System = "http://unitsofmeasure.org",
                Code = NormalizeUcum(row.Units)
            };
        }
        else if (!string.IsNullOrWhiteSpace(row.Value))
        {
            o.Value = new FhirString(row.Value);
        }

        var key = BuildStableKey(row);
        o.Identifier.Add(new Identifier(ObservationUpsertSystem, key));

        o.Meta ??= new Meta();
        o.Meta.Profile = new List<string>
        {
            "http://rs.demo/fhir/StructureDefinition/rs-observation"
        };

        return o;
    }

    public static (string system, string value) GetUpsertIdentifier(Observation obs)
    {
        var id = obs.Identifier.First(i => i.System == ObservationUpsertSystem);
        return (id.System!, id.Value!);
    }

    private static string BuildStableKey(SyntheaObservationRow row)
    {
        var raw = $"{row.Patient}|{row.Encounter}|{row.Date}|{row.Code}|{row.Value}|{row.Units}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static bool TryParseDecimal(string? s, out decimal value)
    {
        value = default;
        if (string.IsNullOrWhiteSpace(s)) return false;

        return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }

    private static string? NormalizeUcum(string? units)
    {
        if (string.IsNullOrWhiteSpace(units)) return null;

        return units.Trim();
    }
}