using CsvHelper.Configuration.Attributes;

namespace FhirGateway.Models;

public sealed class SyntheaObservationRow
{
    [Name("DATE")] public string? Date { get; set; }
    [Name("PATIENT")] public string Patient { get; set; } = default!;
    [Name("ENCOUNTER")] public string Encounter { get; set; } = default!;

    [Name("CODE")] public string? Code { get; set; }
    [Name("DESCRIPTION")] public string? Description { get; set; }

    [Name("VALUE")] public string? Value { get; set; }
    [Name("UNITS")] public string? Units { get; set; }
}