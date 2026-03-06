using System;

namespace PackageRegistry.Models;

/// <summary>
/// Represents a stored Maven artifact with its coordinates and metadata.
/// </summary>
/// <param name="GroupId">The Maven group ID (e.g., com.example).</param>
/// <param name="ArtifactId">The Maven artifact ID (e.g., my-lib).</param>
/// <param name="Version">The artifact version (e.g., 1.0.0).</param>
/// <param name="Extension">The file extension (e.g., jar, pom, war, aar).</param>
/// <param name="Classifier">Optional classifier (e.g., sources, javadoc).</param>
/// <param name="Published">The UTC timestamp when the artifact was stored.</param>
/// <param name="Size">The artifact file size in bytes.</param>
/// <param name="StoragePath">The relative path to the artifact in storage.</param>
public record MavenArtifact(
    string GroupId,
    string ArtifactId,
    string Version,
    string Extension, // jar, pom, war, etc.
    string? Classifier, // sources, javadoc, etc.
    DateTime Published,
    long Size,
    string StoragePath
);
