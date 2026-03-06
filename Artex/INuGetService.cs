using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using PackageRegistry.Models;

namespace PackageRegistry.Services;

public interface INuGetService
{
    Task<NuGetPackage> StorePackageAsync(Stream nupkgStream, string fileName);
    Task<Stream?> DownloadPackageAsync(string id, string version);
    IEnumerable<NuGetPackage> GetAllPackages();
    IEnumerable<NuGetPackage> GetVersions(string id);
    NuGetPackage? GetPackage(string id, string version);
    IEnumerable<NuGetPackage> Search(string? query);
}
