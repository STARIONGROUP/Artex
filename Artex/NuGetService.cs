// -------------------------------------------------------------------------------------------------
// <copyright file="NuGetService.cs" company="Starion Group S.A.">
//
//   Copyright (C) 2026 Starion Group S.A.
//
//   Licensed under the Apache License, Version 2.0 (the "License");
//   you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//       http://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace PackageRegistry.Services
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using PackageRegistry.Models;
    using PackageRegistry.Storage;

    /// <summary>
    /// Provides NuGet package storage and retrieval using IPackageStorage.
    /// </summary>
    public class NuGetService : INuGetService
    {
        private readonly IPackageStorage _storage;
        private const string Prefix = "nuget";

        /// <summary>
        /// Initializes a new instance of <see cref="NuGetService"/>.
        /// </summary>
        /// <param name="storage">The underlying package storage provider.</param>
        public NuGetService(IPackageStorage storage) => _storage = storage;

        /// <summary>
        /// Buffers the stream, parses the embedded .nuspec, and stores the package.
        /// </summary>
        /// <param name="nupkgStream">The stream containing the .nupkg file content.</param>
        /// <param name="fileName">The original .nupkg file name.</param>
        /// <returns>The parsed and stored <see cref="NuGetPackage"/>.</returns>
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

        /// <summary>
        /// Locates the .nupkg file for the given ID and version and returns its stream.
        /// </summary>
        /// <param name="id">The package identifier.</param>
        /// <param name="version">The package version string.</param>
        /// <returns>A readable stream for the .nupkg file, or null if not found.</returns>
        public async Task<Stream?> DownloadPackageAsync(string id, string version)
        {
            var files = _storage.List($"{Prefix}/{id.ToLower()}/{version.ToLower()}");
            var nupkg = files.FirstOrDefault(f => f.EndsWith(".nupkg"));
            if (nupkg is null) return null;
            return await _storage.ReadAsync(nupkg);
        }

        /// <summary>
        /// Lists all .nupkg files under the "nuget" prefix and parses their metadata.
        /// </summary>
        /// <returns>A sequence of all stored NuGet packages.</returns>
        public IEnumerable<NuGetPackage> GetAllPackages()
        {
            return _storage.List(Prefix)
                .Where(f => f.EndsWith(".nupkg"))
                .Select(ReadPackageFromPath)
                .Where(p => p is not null)
                .Cast<NuGetPackage>();
        }

        /// <summary>
        /// Filters GetAllPackages() by package ID (case-insensitive).
        /// </summary>
        /// <param name="id">The package identifier to look up.</param>
        /// <returns>A sequence of all stored versions for the given package ID.</returns>
        public IEnumerable<NuGetPackage> GetVersions(string id) =>
            GetAllPackages().Where(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Returns the package matching both ID and version, or null.
        /// </summary>
        /// <param name="id">The package identifier.</param>
        /// <param name="version">The package version string.</param>
        /// <returns>The matching <see cref="NuGetPackage"/>, or null if not found.</returns>
        public NuGetPackage? GetPackage(string id, string version) =>
            GetAllPackages().FirstOrDefault(p =>
                p.Id.Equals(id, StringComparison.OrdinalIgnoreCase) &&
                p.Version.Equals(version, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Filters by ID, description, or tags; returns all packages if query is empty.
        /// </summary>
        /// <param name="query">The search string, or null to return all packages.</param>
        /// <returns>A sequence of matching NuGet packages.</returns>
        public IEnumerable<NuGetPackage> Search(string? query) =>
            string.IsNullOrWhiteSpace(query)
                ? GetAllPackages()
                : GetAllPackages().Where(p =>
                    p.Id.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    (p.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (p.Tags?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));

        /// <summary>
        /// Reads a stored .nupkg file from storage and parses its metadata.
        /// </summary>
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

        /// <summary>
        /// Parses the embedded .nuspec metadata from a .nupkg stream.
        /// </summary>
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
}
