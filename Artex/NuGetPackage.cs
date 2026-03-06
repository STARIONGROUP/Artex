// -------------------------------------------------------------------------------------------------
// <copyright file="NuGetPackage.cs" company="Starion Group S.A.">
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

namespace PackageRegistry.Models
{
    using System;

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
}
