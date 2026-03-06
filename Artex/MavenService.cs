// -------------------------------------------------------------------------------------------------
// <copyright file="MavenService.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using PackageRegistry.Models;
    using PackageRegistry.Storage;

    /// <summary>
    /// Provides Maven artifact storage and retrieval using IPackageStorage.
    /// </summary>
    public class MavenService : IMavenService
    {
        private readonly IPackageStorage _storage;
        private const string Prefix = "maven";

        /// <summary>
        /// Initializes a new instance of <see cref="MavenService"/>.
        /// </summary>
        /// <param name="storage">The underlying package storage provider.</param>
        public MavenService(IPackageStorage storage) => _storage = storage;

        /// <summary>
        /// Converts a Maven group ID to a directory path segment (e.g., com.example → com/example).
        /// </summary>
        private static string GroupPath(string groupId) => groupId.Replace('.', '/');

        /// <summary>
        /// Builds the storage path from Maven coordinates and stores the artifact stream.
        /// </summary>
        /// <param name="groupId">The Maven group ID.</param>
        /// <param name="artifactId">The Maven artifact ID.</param>
        /// <param name="version">The artifact version.</param>
        /// <param name="filename">The artifact file name including extension.</param>
        /// <param name="content">The stream containing the artifact content.</param>
        public async Task StoreArtifactAsync(string groupId, string artifactId, string version, string filename, Stream content)
        {
            var path = $"{Prefix}/{GroupPath(groupId)}/{artifactId}/{version}/{filename}";
            await _storage.StoreAsync(path, content);
        }

        /// <summary>
        /// Prefixes the path with "maven/" and delegates to storage.
        /// </summary>
        /// <param name="path">The relative path to the artifact within the Maven storage area.</param>
        /// <returns>A readable stream for the artifact, or null if not found.</returns>
        public async Task<Stream?> DownloadArtifactAsync(string path)
        {
            var fullPath = $"{Prefix}/{path}";
            return await _storage.ReadAsync(fullPath);
        }

        /// <summary>
        /// Enumerates stored files to derive available versions and returns generated XML.
        /// </summary>
        /// <param name="groupId">The Maven group ID.</param>
        /// <param name="artifactId">The Maven artifact ID.</param>
        /// <returns>The XML content of the generated maven-metadata.xml.</returns>
        public Task<string> GetMavenMetadataAsync(string groupId, string artifactId)
        {
            var prefix = $"{Prefix}/{GroupPath(groupId)}/{artifactId}";
            var files = _storage.List(prefix).ToList();

            var versions = files
                .Select(f =>
                {
                    var parts = f.Replace(prefix + "/", "").Split('/');
                    return parts.Length > 0 ? parts[0] : null;
                })
                .Where(v => v != null && !v.Contains('.') == false) // filter out files at root level
                .Distinct()
                .OrderBy(v => v)
                .ToList();

            var latest = versions.LastOrDefault() ?? "";
            var release = versions.LastOrDefault(v => !v!.Contains("SNAPSHOT")) ?? latest;

            var xml = new XDocument(
                new XElement("metadata",
                    new XElement("groupId", groupId),
                    new XElement("artifactId", artifactId),
                    new XElement("versioning",
                        new XElement("latest", latest),
                        new XElement("release", release),
                        new XElement("versions",
                            versions.Select(v => new XElement("version", v))
                        ),
                        new XElement("lastUpdated", DateTime.UtcNow.ToString("yyyyMMddHHmmss"))
                    )
                )
            );

            return Task.FromResult(xml.ToString());
        }

        /// <summary>
        /// Lists all jar/pom/war/aar files under the "maven" prefix and parses their metadata.
        /// </summary>
        /// <returns>A sequence of all stored Maven artifacts.</returns>
        public IEnumerable<MavenArtifact> GetAllArtifacts()
        {
            return _storage.List(Prefix)
                .Where(f => f.EndsWith(".jar") || f.EndsWith(".pom") || f.EndsWith(".war") || f.EndsWith(".aar"))
                .Select(ParseArtifactFromPath)
                .Where(a => a is not null)
                .Cast<MavenArtifact>();
        }

        /// <summary>
        /// Filters GetAllArtifacts() by query string, or returns all if query is empty.
        /// </summary>
        /// <param name="query">The search string, or null to return all artifacts.</param>
        /// <returns>A sequence of matching Maven artifacts.</returns>
        public IEnumerable<MavenArtifact> Search(string? query) =>
            string.IsNullOrWhiteSpace(query)
                ? GetAllArtifacts()
                : GetAllArtifacts().Where(a =>
                    a.GroupId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    a.ArtifactId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    a.Version.Contains(query, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Parses a <see cref="MavenArtifact"/> from its storage-relative path.
        /// </summary>
        private MavenArtifact? ParseArtifactFromPath(string path)
        {
            try
            {
                // path: maven/com/example/my-lib/1.0.0/my-lib-1.0.0.jar
                var relative = path.Substring(Prefix.Length + 1); // com/example/my-lib/1.0.0/my-lib-1.0.0.jar
                var parts = relative.Split('/');
                if (parts.Length < 3) return null;

                var filename = parts[^1];
                var version = parts[^2];
                var artifactId = parts[^3];
                var groupId = string.Join('.', parts[..^3]);
                var ext = Path.GetExtension(filename).TrimStart('.');

                return new MavenArtifact(
                    GroupId: groupId,
                    ArtifactId: artifactId,
                    Version: version,
                    Extension: ext,
                    Classifier: null,
                    Published: DateTime.UtcNow,
                    Size: _storage.GetSize(path),
                    StoragePath: path
                );
            }
            catch { return null; }
        }
    }
}
