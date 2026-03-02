using CsvHelper.Configuration.Attributes;

namespace FhirGateway.Models;

public sealed class SyntheaEncounterRow
{
    [Name("ID")] public string Id { get; set; } = default!;
    [Name("DATE")] public string? Date { get; set; }
    [Name("PATIENT")] public string Patient { get; set; } = default!;

    [Name("CODE")] public string? Code { get; set; }
    [Name("DESCRIPTION")] public string? Description { get; set; }

    [Name("REASONCODE")] public string? ReasonCode { get; set; }
    [Name("REASONDESCRIPTION")] public string? ReasonDescription { get; set; }
}