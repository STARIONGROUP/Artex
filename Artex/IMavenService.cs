using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using PackageRegistry.Models;

namespace PackageRegistry.Services;

/// <summary>
/// Defines the contract for storing and retrieving Maven artifacts.
/// </summary>
public interface IMavenService
{
    /// <summary>
    /// Stores a Maven artifact stream.
    /// </summary>
    /// <param name="groupId">The Maven group ID (e.g., com.example).</param>
    /// <param name="artifactId">The Maven artifact ID (e.g., my-lib).</param>
    /// <param name="version">The artifact version (e.g., 1.0.0).</param>
    /// <param name="filename">The artifact file name including extension.</param>
    /// <param name="content">The stream containing the artifact content.</param>
    Task StoreArtifactAsync(string groupId, string artifactId, string version, string filename, Stream content);

    /// <summary>
    /// Downloads a Maven artifact by its relative storage path.
    /// </summary>
    /// <param name="path">The relative path to the artifact within the Maven storage area.</param>
    /// <returns>A readable stream for the artifact, or null if not found.</returns>
    Task<Stream?> DownloadArtifactAsync(string path);

    /// <summary>
    /// Generates and returns maven-metadata.xml content for the given coordinates.
    /// </summary>
    /// <param name="groupId">The Maven group ID.</param>
    /// <param name="artifactId">The Maven artifact ID.</param>
    /// <returns>The XML content of the generated maven-metadata.xml.</returns>
    Task<string> GetMavenMetadataAsync(string groupId, string artifactId);

    /// <summary>
    /// Returns all known Maven artifacts in storage.
    /// </summary>
    /// <returns>A sequence of all stored Maven artifacts.</returns>
    IEnumerable<MavenArtifact> GetAllArtifacts();

    /// <summary>
    /// Searches artifacts by groupId, artifactId, or version. Returns all artifacts if query is null or empty.
    /// </summary>
    /// <param name="query">The search string, or null to return all artifacts.</param>
    /// <returns>A sequence of matching Maven artifacts.</returns>
    IEnumerable<MavenArtifact> Search(string? query);
}
