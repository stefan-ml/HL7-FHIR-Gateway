using Hl7.Fhir.Model;
using Hl7.Fhir.Rest;
using Microsoft.AspNetCore.Mvc;
using FhirGateway.Mappers;
using FhirGateway.Services;

namespace FhirGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    private readonly SyntheaCsvReader _reader;
    private readonly FhirClientFactory _factory;
    private readonly PatientResolver _patientResolver;
    private readonly FhirUpsertService _upsert;
    private readonly EncounterResolver _encounterResolver;
    private readonly FhirValidationService _validator;

    public ImportController(SyntheaCsvReader reader, FhirClientFactory factory, PatientResolver patientResolver, FhirUpsertService upsert, EncounterResolver encounterResolver, FhirValidationService validator)
    {
        _reader = reader;
        _factory = factory;
        _patientResolver = patientResolver;
        _upsert = upsert;
        _encounterResolver = encounterResolver;
        _validator = validator;
    }

    [HttpPost("patients")]
    public async Task<IActionResult> ImportPatients([FromQuery] int take = 10, CancellationToken ct = default)
    {
        var client = _factory.Create();

        var rows = _reader.ReadPatients().Take(take).ToList();
        var results = new List<object>();

        const string PatientIdSystem = "urn:synthea:patient-id";

        foreach (var row in rows)
        {
            var patient = PatientMapper.ToFhir(row);

            var validation = await _validator.ValidateAsync(patient, ct);
            if (!validation.IsValid)
            {
                results.Add(new
                {
                    sourcePatientId = row.patient,
                    status = "validation_failed",
                    issues = validation.Outcome?.Issue?.Select(i => new { i.Severity, i.Code, i.Diagnostics })
                });
                continue;
            }

            var saved = await _upsert.UpsertByIdentifierAsync(
                client,
                patient,
                "urn:synthea:patient-id",
                row.patient,
                ct
            );

            results.Add(new
            {
                sourcePatientId = row.patient,
                status = "upserted",
                savedId = saved.Id
            });
        }

        return Ok(new
        {
            imported = results.Count,
            items = results
        });
    }

    [HttpPost("encounters")]
    public async Task<IActionResult> ImportEncounters([FromQuery] int take = 50, CancellationToken ct = default)
    {
        var client = _factory.Create();

        var rows = _reader.ReadEncounters().Take(take).ToList();
        var results = new List<object>();
        var skipped = 0;

        const string EncounterIdSystem = "urn:synthea:encounter-id";

        foreach (var row in rows)
        {
            var patientRef = await _patientResolver.ResolvePatientReferenceAsync(client, row.Patient, ct);
            if (patientRef is null)
            {
                skipped++;
                results.Add(new { sourceEncounterId = row.Id, status = "skipped_no_patient", patientSourceId = row.Patient });
                continue;
            }

            var encounter = EncounterMapper.ToFhir(row, patientRef);

            var validation = await _validator.ValidateAsync(encounter, ct);
            if (!validation.IsValid)
            {
                results.Add(new
                {
                    sourceEncounterId = row.Id,
                    status = "validation_failed",
                    patientSourceId = row.Patient,
                    issues = validation.Outcome?.Issue?.Select(i => new { i.Severity, i.Code, i.Diagnostics })
                });
                continue;
            }

            var saved = await _upsert.UpsertByIdentifierAsync(
                client,
                encounter,
                EncounterIdSystem,
                row.Id,
                ct
            );

            results.Add(new
            {
                sourceEncounterId = row.Id,
                status = "upserted",
                savedId = saved.Id,
                patientSourceId = row.Patient
            });
        }

        return Ok(new
        {
            imported = results.Count,
            skippedNoPatientMatch = skipped,
            items = results
        });
    }

    [HttpPost("observations")]
    public async Task<IActionResult> ImportObservations([FromQuery] int take = 200, CancellationToken ct = default)
    {
        var client = _factory.Create();

        var rows = _reader.ReadObservations().Take(take).ToList();
        var results = new List<object>();
        var skippedPatient = 0;
        var skippedEncounter = 0;

        const string ObservationKeySystem = "urn:synthea:observation-key";

        foreach (var row in rows)
        {
            var patientRef = await _patientResolver.ResolvePatientReferenceAsync(client, row.Patient, ct);
            if (patientRef is null)
            {
                skippedPatient++;
                continue;
            }

            string? encounterRef = null;
            if (!string.IsNullOrWhiteSpace(row.Encounter))
            {
                encounterRef = await _encounterResolver.ResolveEncounterReferenceAsync(client, row.Encounter, ct);
                if (encounterRef is null)
                {
                    skippedEncounter++;
                }
            }

            var obs = ObservationMapper.ToFhir(row, patientRef, encounterRef);

            var upsertId = obs.Identifier.First(i => i.System == ObservationKeySystem).Value;

            var saved = await _upsert.UpsertByIdentifierAsync(
                client,
                obs,
                ObservationKeySystem,
                upsertId!,
                ct
            );

            results.Add(new
            {
                code = row.Code,
                date = row.Date,
                patientSourceId = row.Patient,
                encounterSourceId = row.Encounter,
                savedId = saved.Id,
                value = row.Value,
                units = row.Units
            });
        }

        return Ok(new
        {
            imported = results.Count,
            skippedNoPatientMatch = skippedPatient,
            skippedNoEncounterMatch = skippedEncounter,
            items = results
        });
    }
}