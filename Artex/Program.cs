using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using PackageRegistry.Services;
using PackageRegistry.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();

// Storage - file system by default, swap out for S3/Blob in prod
builder.Services.AddSingleton<IPackageStorage, FileSystemPackageStorage>();
builder.Services.AddSingleton<INuGetService, NuGetService>();
builder.Services.AddSingleton<IMavenService, MavenService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors();
app.UseStaticFiles();
app.UseRouting();
app.MapCarter();

// Serve the SPA for all non-API routes
app.MapFallbackToFile("index.html");

app.Run();
