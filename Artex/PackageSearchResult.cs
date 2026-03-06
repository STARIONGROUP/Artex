// -------------------------------------------------------------------------------------------------
// <copyright file="PackageSearchResult.cs" company="Starion Group S.A.">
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
}
