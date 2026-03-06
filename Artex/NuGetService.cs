using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using PackageRegistry.Models;
using PackageRegistry.Storage;

namespace PackageRegistry.Services;

public class NuGetService : INuGetService
{
    private readonly IPackageStorage _storage;
    private const string Prefix = "nuget";

    public NuGetService(IPackageStorage storage) => _storage = storage;

    public async Task<NuGetPackage> StorePackageAsync(Stream nupkgStream, string fileName)
    {
        // Buffer stream so we can read it twice
        using var ms = new MemoryStream();
        await nupkgStream.CopyToAsync(ms);
        ms.Position = 0;

        var metadata = ReadNuspec(ms);
        ms.Position = 0;

        var path = $"{Prefix}/{metadata.Id.ToLower()}/{metadata.Version.ToLower()}/{fileName}";
        await _storage.StoreAsync(path, ms);

        return metadata with { FileName = fileName, Size = ms.Length };
    }

    public async Task<Stream?> DownloadPackageAsync(string id, string version)
    {
        var files = _storage.List($"{Prefix}/{id.ToLower()}/{version.ToLower()}");
        var nupkg = files.FirstOrDefault(f => f.EndsWith(".nupkg"));
        if (nupkg is null) return null;
        return await _storage.ReadAsync(nupkg);
    }

    public IEnumerable<NuGetPackage> GetAllPackages()
    {
        return _storage.List(Prefix)
            .Where(f => f.EndsWith(".nupkg"))
            .Select(ReadPackageFromPath)
            .Where(p => p is not null)
            .Cast<NuGetPackage>();
    }

    public IEnumerable<NuGetPackage> GetVersions(string id) =>
        GetAllPackages().Where(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public NuGetPackage? GetPackage(string id, string version) =>
        GetAllPackages().FirstOrDefault(p =>
            p.Id.Equals(id, StringComparison.OrdinalIgnoreCase) &&
            p.Version.Equals(version, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<NuGetPackage> Search(string? query) =>
        string.IsNullOrWhiteSpace(query)
            ? GetAllPackages()
            : GetAllPackages().Where(p =>
                p.Id.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (p.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Tags?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));

    private NuGetPackage? ReadPackageFromPath(string path)
    {
        try
        {
            var stream = _storage.ReadAsync(path).GetAwaiter().GetResult();
            if (stream is null) return null;
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            ms.Position = 0;
            var size = ms.Length;
            var pkg = ReadNuspec(ms);
            return pkg with { Size = size, FileName = Path.GetFileName(path) };
        }
        catch { return null; }
    }

    private static NuGetPackage ReadNuspec(Stream nupkgStream)
    {
        using var zip = new ZipArchive(nupkgStream, ZipArchiveMode.Read, leaveOpen: true);
        var nuspecEntry = zip.Entries.First(e => e.Name.EndsWith(".nuspec"));

        using var ns = nuspecEntry.Open();
        var doc = XDocument.Load(ns);
        XNamespace ns2 = doc.Root!.GetDefaultNamespace();
        var meta = doc.Root.Element(ns2 + "metadata")!;

        return new NuGetPackage(
            Id: meta.Element(ns2 + "id")?.Value ?? "unknown",
            Version: meta.Element(ns2 + "version")?.Value ?? "0.0.0",
            Description: meta.Element(ns2 + "description")?.Value,
            Authors: meta.Element(ns2 + "authors")?.Value,
            Tags: meta.Element(ns2 + "tags")?.Value,
            Published: DateTime.UtcNow,
            Size: 0,
            FileName: ""
        );
    }
}
