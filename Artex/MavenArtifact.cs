// -------------------------------------------------------------------------------------------------
// <copyright file="MavenArtifact.cs" company="Starion Group S.A.">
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
    /// Represents a stored Maven artifact with its coordinates and metadata.
    /// </summary>
    /// <param name="GroupId">The Maven group ID (e.g., com.example).</param>
    /// <param name="ArtifactId">The Maven artifact ID (e.g., my-lib).</param>
    /// <param name="Version">The artifact version (e.g., 1.0.0).</param>
    /// <param name="Extension">The file extension (e.g., jar, pom, war, aar).</param>
    /// <param name="Classifier">Optional classifier (e.g., sources, javadoc).</param>
    /// <param name="Published">The UTC timestamp when the artifact was stored.</param>
    /// <param name="Size">The artifact file size in bytes.</param>
    /// <param name="StoragePath">The relative path to the artifact in storage.</param>
    public record MavenArtifact(
        string GroupId,
        string ArtifactId,
        string Version,
        string Extension, // jar, pom, war, etc.
        string? Classifier, // sources, javadoc, etc.
        DateTime Published,
        long Size,
        string StoragePath
    );
}
