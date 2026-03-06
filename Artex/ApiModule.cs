// -------------------------------------------------------------------------------------------------
// <copyright file="ApiModule.cs" company="Starion Group S.A.">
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

namespace PackageRegistry.Modules
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Carter;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using PackageRegistry.Models;
    using PackageRegistry.Services;

    /// <summary>
    /// Carter module that registers the general-purpose package registry API endpoints.
    /// </summary>
    public class ApiModule : ICarterModule
    {
        /// <summary>
        /// Maps GET/POST routes under <c>/api/</c> for search, stats, upload, and download.
        /// </summary>
        /// <param name="app">The endpoint route builder.</param>
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("api/packages", GetAll);
            app.MapGet("api/stats", Stats);
            app.MapPost("api/upload/nuget", UploadNuGet).DisableAntiforgery();
            app.MapPost("api/upload/maven", UploadMaven).DisableAntiforgery();
            app.MapGet("api/download/nuget/{id}/{version}", DownloadNuGet);
            app.MapGet("api/download/maven/{**path}", DownloadMaven);
        }

        /// <summary>
        /// Searches NuGet and Maven packages, optionally filtered by query string <c>q</c> and <c>type</c>.
        /// </summary>
        private IResult GetAll(INuGetService nuget, IMavenService maven, string? q, string? type)
        {
            IEnumerable<PackageSearchResult> results = [];
            if (type is null or "nuget")
                results = results.Concat(nuget.Search(q).Select(p =>
                    new PackageSearchResult("nuget", p.Id, p.Version, p.Description, p.Published, p.Size)));
            if (type is null or "maven")
                results = results.Concat(maven.Search(q).Select(a =>
                    new PackageSearchResult("maven", $"{a.GroupId}:{a.ArtifactId}", a.Version, null, a.Published, a.Size)));
            return Results.Ok(results.OrderByDescending(r => r.Published));
        }

        /// <summary>
        /// Returns aggregate counts of stored packages and artifacts.
        /// </summary>
        private IResult Stats(INuGetService nuget, IMavenService maven)
        {
            var nugets = nuget.GetAllPackages().ToList();
            var mavens = maven.GetAllArtifacts().ToList();
            return Results.Ok(new
            {
                nugetCount = nugets.Count,
                mavenCount = mavens.Count,
                nugetPackages = nugets.Select(p => p.Id).Distinct().Count(),
                mavenArtifacts = mavens.Select(a => $"{a.GroupId}:{a.ArtifactId}").Distinct().Count(),
            });
        }

        /// <summary>
        /// Accepts a multipart .nupkg upload and stores it via INuGetService.
        /// </summary>
        private async Task<IResult> UploadNuGet(INuGetService nuget, IFormFile? file)
        {
            if (file is null || !file.FileName.EndsWith(".nupkg"))
                return Results.BadRequest("Please provide a .nupkg file");
            using var stream = file.OpenReadStream();
            var package = await nuget.StorePackageAsync(stream, file.FileName);
            return Results.Ok(new { package.Id, package.Version, message = "Package uploaded successfully" });
        }

        /// <summary>
        /// Accepts a multipart artifact upload with groupId/artifactId/version form fields.
        /// </summary>
        private async Task<IResult> UploadMaven(
            IMavenService maven,
            IFormFile? file,
            [FromForm] string groupId,
            [FromForm] string artifactId,
            [FromForm] string version)
        {
            if (file is null) return Results.BadRequest("Please provide an artifact file");
            if (string.IsNullOrWhiteSpace(groupId) || string.IsNullOrWhiteSpace(artifactId) || string.IsNullOrWhiteSpace(version))
                return Results.BadRequest("groupId, artifactId and version are required");
            await maven.StoreArtifactAsync(groupId, artifactId, version, file.FileName, file.OpenReadStream());
            return Results.Ok(new { groupId, artifactId, version, message = "Artifact uploaded successfully" });
        }

        /// <summary>
        /// Streams a .nupkg file for the given ID and version.
        /// </summary>
        private async Task<IResult> DownloadNuGet(INuGetService nuget, string id, string version)
        {
            var stream = await nuget.DownloadPackageAsync(id, version);
            if (stream is null) return Results.NotFound();
            return Results.File(stream, "application/octet-stream", $"{id}.{version}.nupkg");
        }

        /// <summary>
        /// Streams a Maven artifact for the given path.
        /// </summary>
        private async Task<IResult> DownloadMaven(IMavenService maven, string path)
        {
            var stream = await maven.DownloadArtifactAsync(path);
            if (stream is null) return Results.NotFound();
            return Results.File(stream, "application/octet-stream", Path.GetFileName(path));
        }
    }
}
