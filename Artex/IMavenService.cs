// -------------------------------------------------------------------------------------------------
// <copyright file="IMavenService.cs" company="Starion Group S.A.">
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
    /// Defines the contract for storing and retrieving Maven artifacts.
    /// </summary>
    public interface IMavenService
    {
        /// <summary>
        /// Stores a Maven artifact stream.
        /// </summary>
        /// <param name="groupId">The Maven group ID (e.g., com.example).</param>
        /// <param name="artifactId">The Maven artifact ID (e.g., my-lib).</param>
        /// <param name="version">The artifact version (e.g., 1.0.0).</param>
        /// <param name="filename">The artifact file name including extension.</param>
        /// <param name="content">The stream containing the artifact content.</param>
        Task StoreArtifactAsync(string groupId, string artifactId, string version, string filename, Stream content);

        /// <summary>
        /// Downloads a Maven artifact by its relative storage path.
        /// </summary>
        /// <param name="path">The relative path to the artifact within the Maven storage area.</param>
        /// <returns>A readable stream for the artifact, or null if not found.</returns>
        Task<Stream?> DownloadArtifactAsync(string path);

        /// <summary>
        /// Generates and returns maven-metadata.xml content for the given coordinates.
        /// </summary>
        /// <param name="groupId">The Maven group ID.</param>
        /// <param name="artifactId">The Maven artifact ID.</param>
        /// <returns>The XML content of the generated maven-metadata.xml.</returns>
        Task<string> GetMavenMetadataAsync(string groupId, string artifactId);

        /// <summary>
        /// Returns all known Maven artifacts in storage.
        /// </summary>
        /// <returns>A sequence of all stored Maven artifacts.</returns>
        IEnumerable<MavenArtifact> GetAllArtifacts();

        /// <summary>
        /// Searches artifacts by groupId, artifactId, or version. Returns all artifacts if query is null or empty.
        /// </summary>
        /// <param name="query">The search string, or null to return all artifacts.</param>
        /// <returns>A sequence of matching Maven artifacts.</returns>
        IEnumerable<MavenArtifact> Search(string? query);
    }
}
