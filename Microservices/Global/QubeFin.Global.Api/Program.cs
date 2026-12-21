using QubeFin.Core.Endpoint;
using QubeFin.Core.OpenApi;
using QubeFin.Core.Settings;
using QubeFin.Global.Application;
using QubeFin.Global.Infrastructure;
using QubeFin.Global.Persistence;
using QubeFin.External.Application;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddQubeFinOpenApi("QubeFin Global API");

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddExternalServices(builder.Configuration);

builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

// Validation failures come back as 400 { errors: [...] } instead of the developer exception page (500).
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.MapOpenApi();
//}

// Runs GlobalExceptionHandler: validation errors -> 400 ProblemDetails with "errors".
app.UseExceptionHandler();

// app.UseHttpsRedirection();

app.UseQubeFinSwaggerUi("QubeFin Global API");
app.MapEndpoints();

app.MapScalarApiReference(options =>
{
    options.Servers = [];
    options.Title = "QubeFin Global API";
});

app.Run();
