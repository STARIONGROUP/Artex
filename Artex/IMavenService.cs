using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using PackageRegistry.Models;

namespace PackageRegistry.Services;

public interface IMavenService
{
    Task StoreArtifactAsync(string groupId, string artifactId, string version, string filename, Stream content);
    Task<Stream?> DownloadArtifactAsync(string path);
    Task<string> GetMavenMetadataAsync(string groupId, string artifactId);
    IEnumerable<MavenArtifact> GetAllArtifacts();
    IEnumerable<MavenArtifact> Search(string? query);
}
