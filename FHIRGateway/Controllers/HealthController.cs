using FhirGateway.Services;
using Hl7.Fhir.Model;
using Hl7.Fhir.Rest;
using Microsoft.AspNetCore.Mvc;

namespace FhirGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly FhirClientFactory _factory;

    public HealthController(FhirClientFactory factory)
    {
        _factory = factory;
    }

    [HttpGet("fhir")]
    public async Task<IActionResult> CheckFhir(CancellationToken ct)
    {
        var client = _factory.Create();

        // "metadata" endpoint (CapabilityStatement)
        var cs = await client.CapabilityStatementAsync(ct: ct);

        return Ok(new
        {
            fhirVersion = cs.FhirVersion,
            software = cs.Software?.Name,
            server = cs.Implementation?.Url
        });
    }
}