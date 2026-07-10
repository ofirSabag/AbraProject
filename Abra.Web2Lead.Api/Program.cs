using Abra.Web2Lead.Api.Configuration;
using Abra.Web2Lead.Api.Services;
using Microsoft.Extensions.Options;
using Microsoft.PowerPlatform.Dataverse.Client;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ILeadService, DataverseLeadService>();
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services
    .AddOptions<DataverseOptions>()
    .Bind(builder.Configuration.GetSection(DataverseOptions.SectionName))
    .Validate(options =>
        Uri.TryCreate(options.EnvironmentUrl, UriKind.Absolute, out _),
        "Dataverse EnvironmentUrl must be a valid absolute URL.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.ClientId),
        "Dataverse ClientId is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.ClientSecret),
        "Dataverse ClientSecret is required.")
    .ValidateOnStart();

builder.Services.AddSingleton<ServiceClient>(serviceProvider =>
{
    var options = serviceProvider
        .GetRequiredService<IOptions<DataverseOptions>>()
        .Value;

    var client = new ServiceClient(
        new Uri(options.EnvironmentUrl),
        options.ClientId,
        options.ClientSecret,
        useUniqueInstance: true);

    if (!client.IsReady)
    {
        throw new InvalidOperationException(
            $"Dataverse connection failed: {client.LastError}",
            client.LastException);
    }

    return client;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();