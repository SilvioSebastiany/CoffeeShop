using Microsoft.SemanticKernel;
using CoffeeShop.Configuration;
using CoffeeShop.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


// Configure ApiSettings
builder.Services.Configure<ApiSettings>(
    builder.Configuration.GetSection(nameof(ApiSettings)));

var apiSettings = builder.Configuration
    .GetSection(nameof(ApiSettings))
    .Get<ApiSettings>() ?? throw new InvalidOperationException("ApiSettings configuration is required");


// Add Entity Framework
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=coffeeshop.db"));

builder.Services.AddOllamaChatCompletion(
    modelId: apiSettings.ModelId,
    endpoint: new Uri(apiSettings.BaseUrl));

builder.Services.AddTransient(sp => new Kernel(sp));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
