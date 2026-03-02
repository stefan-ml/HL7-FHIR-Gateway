namespace FhirGateway.Models;

public sealed class SyntheaPatientRow
{
    public string patient { get; set; } = default!;
    public string? birthdate { get; set; }
    public string? deathdate { get; set; }
    public string? ssn { get; set; }
    public string? drivers { get; set; }
    public string? passport { get; set; }
    public string? prefix { get; set; }
    public string? first { get; set; }
    public string? last { get; set; }
    public string? suffix { get; set; }
    public string? maiden { get; set; }
    public string? marital { get; set; }
    public string? race { get; set; }
    public string? ethnicity { get; set; }
    public string? gender { get; set; }
    public string? birthplace { get; set; }
    public string? address { get; set; }
}