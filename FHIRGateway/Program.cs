using FhirGateway.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.Configure<FhirOptions>(builder.Configuration.GetSection("Fhir"));
builder.Services.AddSingleton<FhirClientFactory>();
builder.Services.Configure<DatasetOptions>(builder.Configuration.GetSection("Dataset"));
builder.Services.AddSingleton<SyntheaCsvReader>();
builder.Services.AddSingleton<PatientResolver>();
builder.Services.AddSingleton<FhirUpsertService>();
builder.Services.AddSingleton<EncounterResolver>();
builder.Services.AddSingleton<FhirValidationService>();

builder.Services.AddHttpClient("FhirRaw", c =>
{
    c.BaseAddress = new Uri("http://localhost:8080/fhir/");
});


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
