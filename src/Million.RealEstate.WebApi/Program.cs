using Million.RealEstate.Application.Configuration;
using Million.RealEstate.Application.Interfaces;
using Million.RealEstate.Infrastructure.Persistence;
using Million.RealEstate.Infrastructure.Repositories;
using Million.RealEstate.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicy = "AllowAll";

// Configure settings
builder.Services.Configure<PaginationSettings>(
    builder.Configuration.GetSection("Pagination"));

// Add services to the container
builder.Services.AddControllers();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CorsPolicy, policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Configure MongoDB
builder.Services.AddSingleton<MongoDbContext>();

// Register repositories
builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
builder.Services.AddScoped<IOwnerRepository, OwnerRepository>();

// Configure AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Million Real Estate API",
        Version = "v1",
        Description = "API for managing real estate properties"
    });
});

var app = builder.Build();

// Initialize MongoDB indexes and seed database
using (var scope = app.Services.CreateScope())
{
    var mongoContext = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
    await mongoContext.InitializeIndexesAsync();
    await DbSeeder.SeedAsync(mongoContext);
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Million Real Estate API v1");
    });
}

app.UseHttpsRedirection();

app.UseCors(CorsPolicy);

app.UseAuthorization();

app.MapControllers();

app.Run();
