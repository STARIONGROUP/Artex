using System;

namespace PackageRegistry.Models;

/// <summary>
/// A unified search result representing either a NuGet package or a Maven artifact.
/// </summary>
/// <param name="Type">The package type: "nuget" or "maven".</param>
/// <param name="Id">The package or artifact identifier.</param>
/// <param name="Version">The package or artifact version.</param>
/// <param name="Description">Optional description.</param>
/// <param name="Published">The UTC timestamp when the package was stored.</param>
/// <param name="Size">The file size in bytes.</param>
public record PackageSearchResult(
    string Type,        // "nuget" or "maven"
    string Id,
    string Version,
    string? Description,
    DateTime Published,
    long Size
);
