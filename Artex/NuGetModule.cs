using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using PackageRegistry.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PackageRegistry.Modules;

public class NuGetModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("v3/index.json", ServiceIndex);
        app.MapGet("v3/query", Search);
        app.MapGet("v3/autocomplete", Autocomplete);
        app.MapGet("v3/registration/{id}/index.json", Registration);
        app.MapGet("v3/package/{id}/{version}/{filename}", Download);
        app.MapGet("v3/package/{id}/index.json", Versions);
        app.MapPut("v3/package", Upload).DisableAntiforgery();
        app.MapPost("v3/package", Upload).DisableAntiforgery();
    }

    private IResult ServiceIndex(HttpRequest request)
    {
        var baseUrl = $"{request.Scheme}://{request.Host}";
        return Results.Ok(new
        {
            version = "3.0.0",
            resources = new object[]
            {
                new { @id = $"{baseUrl}/v3/registration/", @type = "RegistrationsBaseUrl/3.6.0" },
                new { @id = $"{baseUrl}/v3/package/", @type = "PackageBaseAddress/3.0.0" },
                new { @id = $"{baseUrl}/v3/query", @type = "SearchQueryService" },
                new { @id = $"{baseUrl}/v3/query", @type = "SearchQueryService/3.5.0" },
                new { @id = $"{baseUrl}/v3/autocomplete", @type = "SearchAutocompleteService" },
            }
        });
    }

    private IResult Search(INuGetService nuget, string? q, int skip = 0, int take = 20)
    {
        var results = nuget.Search(q).Skip(skip).Take(take).ToList();
        return Results.Ok(new
        {
            totalHits = results.Count,
            data = results.Select(p => new
            {
                id = p.Id,
                version = p.Version,
                description = p.Description,
                authors = p.Authors?.Split(',').Select(a => a.Trim()),
                tags = p.Tags?.Split(' '),
                versions = nuget.GetVersions(p.Id).Select(v => new { version = v.Version })
            })
        });
    }

    private IResult Autocomplete(INuGetService nuget, string? q)
    {
        var ids = nuget.Search(q).Select(p => p.Id).Distinct().Take(20).ToList();
        return Results.Ok(new { totalHits = ids.Count, data = ids });
    }

    private IResult Registration(INuGetService nuget, HttpRequest request, string id)
    {
        var versions = nuget.GetVersions(id).ToList();
        if (!versions.Any()) return Results.NotFound();
        var baseUrl = $"{request.Scheme}://{request.Host}";
        return Results.Ok(new
        {
            count = 1,
            items = new[]
            {
                new
                {
                    count = versions.Count,
                    items = versions.Select(p => new
                    {
                        catalogEntry = new
                        {
                            id = p.Id,
                            version = p.Version,
                            description = p.Description,
                            authors = p.Authors,
                            tags = p.Tags,
                            published = p.Published,
                            packageContent = $"{baseUrl}/v3/package/{p.Id.ToLower()}/{p.Version.ToLower()}/{p.FileName}"
                        },
                        packageContent = $"{baseUrl}/v3/package/{p.Id.ToLower()}/{p.Version.ToLower()}/{p.FileName}"
                    })
                }
            }
        });
    }

    private async Task<IResult> Download(INuGetService nuget, string id, string version, string filename)
    {
        var stream = await nuget.DownloadPackageAsync(id, version);
        if (stream is null) return Results.NotFound();
        return Results.File(stream, "application/octet-stream", filename);
    }

    private IResult Versions(INuGetService nuget, string id)
    {
        var versions = nuget.GetVersions(id).Select(p => p.Version).ToList();
        if (!versions.Any()) return Results.NotFound();
        return Results.Ok(new { versions });
    }

    private async Task<IResult> Upload(INuGetService nuget, IConfiguration config, HttpContext ctx)
    {
        var apiKey = config["Auth:NuGetApiKey"];
        if (!string.IsNullOrEmpty(apiKey))
        {
            var provided = ctx.Request.Headers["X-NuGet-ApiKey"].FirstOrDefault();
            if (provided != apiKey) return Results.Unauthorized();
        }

        var file = ctx.Request.Form.Files.FirstOrDefault();
        if (file is null) return Results.BadRequest("No package file provided");

        using var stream = file.OpenReadStream();
        var package = await nuget.StorePackageAsync(stream, file.FileName);
        return Results.Json(new { package.Id, package.Version }, statusCode: 201);
    }
}
