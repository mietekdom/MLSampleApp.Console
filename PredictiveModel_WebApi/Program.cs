using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ML;
using Microsoft.OpenApi.Models;
using Microsoft.ML.Data;

// Configure app
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddPredictionEnginePool<PredictiveModel.ModelInput, PredictiveModel.ModelOutput>()
    .FromFile("PredictiveModel.mlnet");

// TYLKO SwaggerGen dla minimal API (usuń AddEndpointsApiExplorer)
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PredictiveModel API", Description = "ML.NET Prediction API", Version = "v1" });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PredictiveModel API V1");
});

// Endpoint (już masz)
app.MapPost("/predict", async (PredictionEnginePool<PredictiveModel.ModelInput, PredictiveModel.ModelOutput> predictionEnginePool, PredictiveModel.ModelInput input) =>
    await Task.FromResult(predictionEnginePool.Predict(input)));

// Opcjonalnie root
app.MapGet("/", () => "API gotowa: POST /predict lub /swagger");

app.Run();
