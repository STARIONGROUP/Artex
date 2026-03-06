// -------------------------------------------------------------------------------------------------
// <copyright file="INuGetService.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using PackageRegistry.Models;

    /// <summary>
    /// Defines the contract for storing and retrieving NuGet packages.
    /// </summary>
    public interface INuGetService
    {
        /// <summary>
        /// Reads metadata from the .nupkg stream and stores it, returning the parsed package.
        /// </summary>
        /// <param name="nupkgStream">The stream containing the .nupkg file content.</param>
        /// <param name="fileName">The original .nupkg file name.</param>
        /// <returns>The parsed and stored <see cref="NuGetPackage"/>.</returns>
        Task<NuGetPackage> StorePackageAsync(Stream nupkgStream, string fileName);

        /// <summary>
        /// Downloads a .nupkg file by package ID and version.
        /// </summary>
        /// <param name="id">The package identifier.</param>
        /// <param name="version">The package version string.</param>
        /// <returns>A readable stream for the .nupkg file, or null if not found.</returns>
        Task<Stream?> DownloadPackageAsync(string id, string version);

        /// <summary>
        /// Returns all NuGet packages known in storage.
        /// </summary>
        /// <returns>A sequence of all stored NuGet packages.</returns>
        IEnumerable<NuGetPackage> GetAllPackages();

        /// <summary>
        /// Returns all versions of a package with the given ID.
        /// </summary>
        /// <param name="id">The package identifier to look up.</param>
        /// <returns>A sequence of all stored versions for the given package ID.</returns>
        IEnumerable<NuGetPackage> GetVersions(string id);

        /// <summary>
        /// Returns a specific package by ID and version, or null if not found.
        /// </summary>
        /// <param name="id">The package identifier.</param>
        /// <param name="version">The package version string.</param>
        /// <returns>The matching <see cref="NuGetPackage"/>, or null if not found.</returns>
        NuGetPackage? GetPackage(string id, string version);

        /// <summary>
        /// Searches packages by ID, description, or tags. Returns all packages if query is null or empty.
        /// </summary>
        /// <param name="query">The search string, or null to return all packages.</param>
        /// <returns>A sequence of matching NuGet packages.</returns>
        IEnumerable<NuGetPackage> Search(string? query);
    }
}
