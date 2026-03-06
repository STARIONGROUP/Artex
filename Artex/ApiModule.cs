using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using PackageRegistry.Models;
using PackageRegistry.Services;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PackageRegistry.Modules;

public class ApiModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("api/packages", GetAll);
        app.MapGet("api/stats", Stats);
        app.MapPost("api/upload/nuget", UploadNuGet).DisableAntiforgery();
        app.MapPost("api/upload/maven", UploadMaven).DisableAntiforgery();
        app.MapGet("api/download/nuget/{id}/{version}", DownloadNuGet);
        app.MapGet("api/download/maven/{**path}", DownloadMaven);
    }

    private IResult GetAll(INuGetService nuget, IMavenService maven, string? q, string? type)
    {
        IEnumerable<PackageSearchResult> results = [];
        if (type is null or "nuget")
            results = results.Concat(nuget.Search(q).Select(p =>
                new PackageSearchResult("nuget", p.Id, p.Version, p.Description, p.Published, p.Size)));
        if (type is null or "maven")
            results = results.Concat(maven.Search(q).Select(a =>
                new PackageSearchResult("maven", $"{a.GroupId}:{a.ArtifactId}", a.Version, null, a.Published, a.Size)));
        return Results.Ok(results.OrderByDescending(r => r.Published));
    }

    private IResult Stats(INuGetService nuget, IMavenService maven)
    {
        var nugets = nuget.GetAllPackages().ToList();
        var mavens = maven.GetAllArtifacts().ToList();
        return Results.Ok(new
        {
            nugetCount = nugets.Count,
            mavenCount = mavens.Count,
            nugetPackages = nugets.Select(p => p.Id).Distinct().Count(),
            mavenArtifacts = mavens.Select(a => $"{a.GroupId}:{a.ArtifactId}").Distinct().Count(),
        });
    }

    private async Task<IResult> UploadNuGet(INuGetService nuget, IFormFile? file)
    {
        if (file is null || !file.FileName.EndsWith(".nupkg"))
            return Results.BadRequest("Please provide a .nupkg file");
        using var stream = file.OpenReadStream();
        var package = await nuget.StorePackageAsync(stream, file.FileName);
        return Results.Ok(new { package.Id, package.Version, message = "Package uploaded successfully" });
    }

    private async Task<IResult> UploadMaven(
        IMavenService maven,
        IFormFile? file,
        [FromForm] string groupId,
        [FromForm] string artifactId,
        [FromForm] string version)
    {
        if (file is null) return Results.BadRequest("Please provide an artifact file");
        if (string.IsNullOrWhiteSpace(groupId) || string.IsNullOrWhiteSpace(artifactId) || string.IsNullOrWhiteSpace(version))
            return Results.BadRequest("groupId, artifactId and version are required");
        await maven.StoreArtifactAsync(groupId, artifactId, version, file.FileName, file.OpenReadStream());
        return Results.Ok(new { groupId, artifactId, version, message = "Artifact uploaded successfully" });
    }

    private async Task<IResult> DownloadNuGet(INuGetService nuget, string id, string version)
    {
        var stream = await nuget.DownloadPackageAsync(id, version);
        if (stream is null) return Results.NotFound();
        return Results.File(stream, "application/octet-stream", $"{id}.{version}.nupkg");
    }

    private async Task<IResult> DownloadMaven(IMavenService maven, string path)
    {
        var stream = await maven.DownloadArtifactAsync(path);
        if (stream is null) return Results.NotFound();
        return Results.File(stream, "application/octet-stream", Path.GetFileName(path));
    }
}
