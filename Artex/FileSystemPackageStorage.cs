// -------------------------------------------------------------------------------------------------
// <copyright file="FileSystemPackageStorage.cs" company="Starion Group S.A.">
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

namespace PackageRegistry.Storage
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Implements IPackageStorage using the local file system.
    /// </summary>
    public class FileSystemPackageStorage : IPackageStorage
    {
        private readonly string _root;

        /// <summary>
        /// Initializes a new instance of <see cref="FileSystemPackageStorage"/>.
        /// Reads the root path from <c>Storage:Path</c> config, defaulting to a <c>packages</c> subdirectory.
        /// </summary>
        /// <param name="config">The application configuration.</param>
        public FileSystemPackageStorage(IConfiguration config)
        {
            _root = config["Storage:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "packages");
            Directory.CreateDirectory(_root);
        }

        /// <summary>
        /// Resolves a storage-relative path to an absolute file system path.
        /// </summary>
        private string Full(string path) => Path.Combine(_root, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

        /// <summary>
        /// Writes a stream to disk, creating intermediate directories as needed.
        /// </summary>
        /// <param name="path">The relative storage path for the file.</param>
        /// <param name="content">The stream to write.</param>
        public async Task StoreAsync(string path, Stream content)
        {
            var full = Full(path);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            using var fs = File.Create(full);
            await content.CopyToAsync(fs);
        }

        /// <summary>
        /// Opens a FileStream for reading, or returns null if the file does not exist.
        /// </summary>
        /// <param name="path">The relative storage path of the file to read.</param>
        /// <returns>A readable FileStream, or null if the file does not exist.</returns>
        public Task<Stream?> ReadAsync(string path)
        {
            var full = Full(path);
            if (!File.Exists(full)) return Task.FromResult<Stream?>(null);
            return Task.FromResult<Stream?>(File.OpenRead(full));
        }

        /// <summary>
        /// Checks whether a file exists on disk.
        /// </summary>
        /// <param name="path">The relative storage path to check.</param>
        /// <returns>True if the file exists; otherwise false.</returns>
        public Task<bool> ExistsAsync(string path) => Task.FromResult(File.Exists(Full(path)));

        /// <summary>
        /// Deletes a file from disk if it exists; no-ops if absent.
        /// </summary>
        /// <param name="path">The relative storage path of the file to delete.</param>
        public Task DeleteAsync(string path)
        {
            var full = Full(path);
            if (File.Exists(full)) File.Delete(full);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Recursively enumerates all files under a directory, returning storage-relative paths.
        /// </summary>
        /// <param name="prefix">The path prefix to enumerate beneath.</param>
        /// <returns>A sequence of storage-relative file paths.</returns>
        public IEnumerable<string> List(string prefix)
        {
            var full = Full(prefix);
            if (!Directory.Exists(full)) return [];
            return Directory.EnumerateFiles(full, "*", SearchOption.AllDirectories)
                .Select(f => f.Replace(_root, "").Replace(Path.DirectorySeparatorChar, '/').TrimStart('/'));
        }

        /// <summary>
        /// Returns FileInfo.Length for the file, or 0 if absent.
        /// </summary>
        /// <param name="path">The relative storage path of the file.</param>
        /// <returns>The file size in bytes, or 0 if the file does not exist.</returns>
        public long GetSize(string path)
        {
            var full = Full(path);
            return File.Exists(full) ? new FileInfo(full).Length : 0;
        }
    }
}
