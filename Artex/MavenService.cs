using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using PackageRegistry.Models;
using PackageRegistry.Storage;

namespace PackageRegistry.Services;

public class MavenService : IMavenService
{
    private readonly IPackageStorage _storage;
    private const string Prefix = "maven";

    public MavenService(IPackageStorage storage) => _storage = storage;

    // Maven path: com.example:my-lib → com/example/my-lib
    private static string GroupPath(string groupId) => groupId.Replace('.', '/');

    public async Task StoreArtifactAsync(string groupId, string artifactId, string version, string filename, Stream content)
    {
        var path = $"{Prefix}/{GroupPath(groupId)}/{artifactId}/{version}/{filename}";
        await _storage.StoreAsync(path, content);
    }

    public async Task<Stream?> DownloadArtifactAsync(string path)
    {
        var fullPath = $"{Prefix}/{path}";
        return await _storage.ReadAsync(fullPath);
    }

    // Generate maven-metadata.xml dynamically from stored files
    public Task<string> GetMavenMetadataAsync(string groupId, string artifactId)
    {
        var prefix = $"{Prefix}/{GroupPath(groupId)}/{artifactId}";
        var files = _storage.List(prefix).ToList();

        var versions = files
            .Select(f =>
            {
                var parts = f.Replace(prefix + "/", "").Split('/');
                return parts.Length > 0 ? parts[0] : null;
            })
            .Where(v => v != null && !v.Contains('.') == false) // filter out files at root level
            .Distinct()
            .OrderBy(v => v)
            .ToList();

        var latest = versions.LastOrDefault() ?? "";
        var release = versions.LastOrDefault(v => !v!.Contains("SNAPSHOT")) ?? latest;

        var xml = new XDocument(
            new XElement("metadata",
                new XElement("groupId", groupId),
                new XElement("artifactId", artifactId),
                new XElement("versioning",
                    new XElement("latest", latest),
                    new XElement("release", release),
                    new XElement("versions",
                        versions.Select(v => new XElement("version", v))
                    ),
                    new XElement("lastUpdated", DateTime.UtcNow.ToString("yyyyMMddHHmmss"))
                )
            )
        );

        return Task.FromResult(xml.ToString());
    }

    public IEnumerable<MavenArtifact> GetAllArtifacts()
    {
        return _storage.List(Prefix)
            .Where(f => f.EndsWith(".jar") || f.EndsWith(".pom") || f.EndsWith(".war") || f.EndsWith(".aar"))
            .Select(ParseArtifactFromPath)
            .Where(a => a is not null)
            .Cast<MavenArtifact>();
    }

    public IEnumerable<MavenArtifact> Search(string? query) =>
        string.IsNullOrWhiteSpace(query)
            ? GetAllArtifacts()
            : GetAllArtifacts().Where(a =>
                a.GroupId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                a.ArtifactId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                a.Version.Contains(query, StringComparison.OrdinalIgnoreCase));

    private MavenArtifact? ParseArtifactFromPath(string path)
    {
        try
        {
            // path: maven/com/example/my-lib/1.0.0/my-lib-1.0.0.jar
            var relative = path.Substring(Prefix.Length + 1); // com/example/my-lib/1.0.0/my-lib-1.0.0.jar
            var parts = relative.Split('/');
            if (parts.Length < 3) return null;

            var filename = parts[^1];
            var version = parts[^2];
            var artifactId = parts[^3];
            var groupId = string.Join('.', parts[..^3]);
            var ext = Path.GetExtension(filename).TrimStart('.');

            return new MavenArtifact(
                GroupId: groupId,
                ArtifactId: artifactId,
                Version: version,
                Extension: ext,
                Classifier: null,
                Published: DateTime.UtcNow,
                Size: _storage.GetSize(path),
                StoragePath: path
            );
        }
        catch { return null; }
    }
}
