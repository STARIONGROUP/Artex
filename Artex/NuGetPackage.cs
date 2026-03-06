using System;

namespace PackageRegistry.Models;

/// <summary>
/// Represents a stored NuGet package with its metadata.
/// </summary>
/// <param name="Id">The package identifier.</param>
/// <param name="Version">The package version string.</param>
/// <param name="Description">Optional description from the package's .nuspec.</param>
/// <param name="Authors">Optional comma-separated author list from the package's .nuspec.</param>
/// <param name="Tags">Optional space-separated tag list from the package's .nuspec.</param>
/// <param name="Published">The UTC timestamp when the package was stored.</param>
/// <param name="Size">The .nupkg file size in bytes.</param>
/// <param name="FileName">The original .nupkg file name.</param>
public record NuGetPackage(
    string Id,
    string Version,
    string? Description,
    string? Authors,
    string? Tags,
    DateTime Published,
    long Size,
    string FileName
);
