using System;

namespace PackageRegistry.Models;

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
