using CustomAdoNetDataService.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.Configure<CacheSettings>(builder.Configuration.GetSection("Cache"));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
var app = builder.Build();
app.MapControllers();
app.Run();