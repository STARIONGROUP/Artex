using System;

namespace PackageRegistry.Models;

public record PackageSearchResult(
    string Type,        // "nuget" or "maven"
    string Id,
    string Version,
    string? Description,
    DateTime Published,
    long Size
);
