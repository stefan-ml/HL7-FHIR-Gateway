using CsvHelper;
using FhirGateway.Models;
using Microsoft.Extensions.Options;
using System.Formats.Asn1;
using System.Globalization;

namespace FhirGateway.Services;

public sealed class SyntheaCsvReader
{
    private readonly DatasetOptions _options;

    public SyntheaCsvReader(IOptions<DatasetOptions> options)
    {
        _options = options.Value;
    }

    public IEnumerable<SyntheaPatientRow> ReadPatients()
    {
        var path = Path.Combine(_options.Folder, "patients.csv");
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        return csv.GetRecords<SyntheaPatientRow>().ToList();
    }

    public IEnumerable<SyntheaEncounterRow> ReadEncounters()
    {
        var path = Path.Combine(_options.Folder, "encounters.csv");
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        return csv.GetRecords<SyntheaEncounterRow>().ToList();
    }

    public IEnumerable<SyntheaObservationRow> ReadObservations()
    {
        var path = Path.Combine(_options.Folder, "observations.csv");
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        return csv.GetRecords<SyntheaObservationRow>().ToList();
    }
}