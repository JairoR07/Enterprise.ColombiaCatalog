using Enterprise.ColombiaCatalog.Application.Interfaces;
using Enterprise.ColombiaCatalog.Data;
using Enterprise.ColombiaCatalog.Infrastructure.External;
using Enterprise.ColombiaCatalog.Services;
using Enterprise.ColombiaCatalog.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IRegionSyncService, RegionSyncService>();
builder.Services.AddHttpClient<IApiColombiaClient, ApiColombiaClient>(client =>
{
    client.BaseAddress = new Uri("https://api-colombia.com/");
});

builder.Services.AddScoped<IDepartmentSyncService, DepartmentSyncService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();