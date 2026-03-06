using System;

namespace PackageRegistry.Models;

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
