// -------------------------------------------------------------------------------------------------
// <copyright file="IPackageStorage.cs" company="Starion Group S.A.">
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
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the contract for storing and retrieving package files.
    /// </summary>
    public interface IPackageStorage
    {
        /// <summary>
        /// Stores content stream at the given storage path.
        /// </summary>
        /// <param name="path">The relative storage path for the file.</param>
        /// <param name="content">The stream containing the file content to store.</param>
        Task StoreAsync(string path, Stream content);

        /// <summary>
        /// Opens a read stream for the file at path; returns null if not found.
        /// </summary>
        /// <param name="path">The relative storage path of the file to read.</param>
        /// <returns>A readable stream, or null if the file does not exist.</returns>
        Task<Stream?> ReadAsync(string path);

        /// <summary>
        /// Returns true if a file exists at the given path.
        /// </summary>
        /// <param name="path">The relative storage path to check.</param>
        /// <returns>True if the file exists; otherwise false.</returns>
        Task<bool> ExistsAsync(string path);

        /// <summary>
        /// Deletes the file at the given path if it exists.
        /// </summary>
        /// <param name="path">The relative storage path of the file to delete.</param>
        Task DeleteAsync(string path);

        /// <summary>
        /// Lists all file paths under the given prefix, relative to the storage root.
        /// </summary>
        /// <param name="prefix">The path prefix to enumerate beneath.</param>
        /// <returns>A sequence of storage-relative file paths.</returns>
        IEnumerable<string> List(string prefix);

        /// <summary>
        /// Returns the byte size of the file at the given path, or 0 if not found.
        /// </summary>
        /// <param name="path">The relative storage path of the file.</param>
        /// <returns>The file size in bytes, or 0 if the file does not exist.</returns>
        long GetSize(string path);
    }
}
