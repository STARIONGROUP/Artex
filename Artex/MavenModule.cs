using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using PackageRegistry.Services;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PackageRegistry.Modules;

/// <summary>
/// Carter module that implements the standard Maven repository HTTP protocol.
/// </summary>
public class MavenModule : ICarterModule
{
    /// <summary>
    /// Maps GET and PUT routes under <c>/maven/{**path}</c>.
    /// </summary>
    /// <param name="app">The endpoint route builder.</param>
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("maven/{**path}", Download);
        app.MapPut("maven/{**path}", Upload);
    }

    /// <summary>
    /// Serves maven-metadata.xml dynamically or streams the requested artifact file.
    /// </summary>
    private async Task<IResult> Download(IMavenService maven, string path)
    {
        if (path.EndsWith("maven-metadata.xml"))
        {
            var parts = path.Split('/');
            if (parts.Length >= 2)
            {
                // Last segment is maven-metadata.xml, second-to-last is artifactId
                // Everything before that is groupId path
                var artifactId = parts[^2];
                var groupId = string.Join('.', parts[..^2]);
                var xml = await maven.GetMavenMetadataAsync(groupId, artifactId);
                return Results.Content(xml, "application/xml");
            }
        }

        var stream = await maven.DownloadArtifactAsync(path);
        if (stream is null) return Results.NotFound();

        var contentType = Path.GetExtension(path) switch
        {
            ".pom" => "application/xml",
            ".jar" => "application/java-archive",
            ".war" => "application/java-archive",
            ".aar" => "application/zip",
            _ => "application/octet-stream"
        };
        return Results.File(stream, contentType, Path.GetFileName(path));
    }

    /// <summary>
    /// Authenticates via Bearer token and stores an artifact from the request body.
    /// </summary>
    private async Task<IResult> Upload(IMavenService maven, IConfiguration config, HttpContext ctx, string path)
    {
        var apiKey = config["Auth:MavenToken"];
        if (!string.IsNullOrEmpty(apiKey))
        {
            var auth = ctx.Request.Headers["Authorization"].FirstOrDefault();
            if (auth is null || !auth.StartsWith("Bearer ") || auth.Substring(7) != apiKey)
                return Results.Unauthorized();
        }

        // Parse the path to extract coordinates
        // path: com/example/my-lib/1.0.0/my-lib-1.0.0.jar
        var parts = path.Split('/');
        if (parts.Length < 3) return Results.BadRequest("Invalid Maven path");

        var filename = parts[^1];
        var version = parts[^2];
        var artifactId = parts[^3];
        var groupId = string.Join('.', parts[..^3]);

        await maven.StoreArtifactAsync(groupId, artifactId, version, filename, ctx.Request.Body);
        return Results.StatusCode(201);
    }
}
