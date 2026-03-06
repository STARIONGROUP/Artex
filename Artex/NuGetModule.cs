// -------------------------------------------------------------------------------------------------
// <copyright file="NuGetModule.cs" company="Starion Group S.A.">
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
    using System.Linq;
    using System.Threading.Tasks;
    using Carter;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using PackageRegistry.Services;

    /// <summary>
    /// Carter module that implements the NuGet V3 API protocol.
    /// </summary>
    public class NuGetModule : ICarterModule
    {
        /// <summary>
        /// Maps all V3 API routes under <c>/v3/</c>.
        /// </summary>
        /// <param name="app">The endpoint route builder.</param>
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("v3/index.json", ServiceIndex);
            app.MapGet("v3/query", Search);
            app.MapGet("v3/autocomplete", Autocomplete);
            app.MapGet("v3/registration/{id}/index.json", Registration);
            app.MapGet("v3/package/{id}/{version}/{filename}", Download);
            app.MapGet("v3/package/{id}/index.json", Versions);
            app.MapPut("v3/package", Upload).DisableAntiforgery();
            app.MapPost("v3/package", Upload).DisableAntiforgery();
        }

        /// <summary>
        /// Returns the NuGet V3 service index JSON describing available endpoints.
        /// </summary>
        private IResult ServiceIndex(HttpRequest request)
        {
            var baseUrl = $"{request.Scheme}://{request.Host}";
            return Results.Ok(new
            {
                version = "3.0.0",
                resources = new object[]
                {
                    new { @id = $"{baseUrl}/v3/registration/", @type = "RegistrationsBaseUrl/3.6.0" },
                    new { @id = $"{baseUrl}/v3/package/", @type = "PackageBaseAddress/3.0.0" },
                    new { @id = $"{baseUrl}/v3/query", @type = "SearchQueryService" },
                    new { @id = $"{baseUrl}/v3/query", @type = "SearchQueryService/3.5.0" },
                    new { @id = $"{baseUrl}/v3/autocomplete", @type = "SearchAutocompleteService" },
                }
            });
        }

        /// <summary>
        /// Handles <c>GET /v3/query</c> — searches packages with paging support.
        /// </summary>
        private IResult Search(INuGetService nuget, string? q, int skip = 0, int take = 20)
        {
            var results = nuget.Search(q).Skip(skip).Take(take).ToList();
            return Results.Ok(new
            {
                totalHits = results.Count,
                data = results.Select(p => new
                {
                    id = p.Id,
                    version = p.Version,
                    description = p.Description,
                    authors = p.Authors?.Split(',').Select(a => a.Trim()),
                    tags = p.Tags?.Split(' '),
                    versions = nuget.GetVersions(p.Id).Select(v => new { version = v.Version })
                })
            });
        }

        /// <summary>
        /// Handles <c>GET /v3/autocomplete</c> — returns up to 20 matching package IDs.
        /// </summary>
        private IResult Autocomplete(INuGetService nuget, string? q)
        {
            var ids = nuget.Search(q).Select(p => p.Id).Distinct().Take(20).ToList();
            return Results.Ok(new { totalHits = ids.Count, data = ids });
        }

        /// <summary>
        /// Handles <c>GET /v3/registration/{id}/index.json</c> — returns all versions for a package.
        /// </summary>
        private IResult Registration(INuGetService nuget, HttpRequest request, string id)
        {
            var versions = nuget.GetVersions(id).ToList();
            if (!versions.Any()) return Results.NotFound();
            var baseUrl = $"{request.Scheme}://{request.Host}";
            return Results.Ok(new
            {
                count = 1,
                items = new[]
                {
                    new
                    {
                        count = versions.Count,
                        items = versions.Select(p => new
                        {
                            catalogEntry = new
                            {
                                id = p.Id,
                                version = p.Version,
                                description = p.Description,
                                authors = p.Authors,
                                tags = p.Tags,
                                published = p.Published,
                                packageContent = $"{baseUrl}/v3/package/{p.Id.ToLower()}/{p.Version.ToLower()}/{p.FileName}"
                            },
                            packageContent = $"{baseUrl}/v3/package/{p.Id.ToLower()}/{p.Version.ToLower()}/{p.FileName}"
                        })
                    }
                }
            });
        }

        /// <summary>
        /// Handles <c>GET /v3/package/{id}/{version}/{filename}</c> — streams the .nupkg file.
        /// </summary>
        private async Task<IResult> Download(INuGetService nuget, string id, string version, string filename)
        {
            var stream = await nuget.DownloadPackageAsync(id, version);
            if (stream is null) return Results.NotFound();
            return Results.File(stream, "application/octet-stream", filename);
        }

        /// <summary>
        /// Handles <c>GET /v3/package/{id}/index.json</c> — returns the list of available versions.
        /// </summary>
        private IResult Versions(INuGetService nuget, string id)
        {
            var versions = nuget.GetVersions(id).Select(p => p.Version).ToList();
            if (!versions.Any()) return Results.NotFound();
            return Results.Ok(new { versions });
        }

        /// <summary>
        /// Handles PUT/POST to <c>/v3/package</c> — validates API key and stores the uploaded package.
        /// </summary>
        private async Task<IResult> Upload(INuGetService nuget, IConfiguration config, HttpContext ctx)
        {
            var apiKey = config["Auth:NuGetApiKey"];
            if (!string.IsNullOrEmpty(apiKey))
            {
                var provided = ctx.Request.Headers["X-NuGet-ApiKey"].FirstOrDefault();
                if (provided != apiKey) return Results.Unauthorized();
            }

            var file = ctx.Request.Form.Files.FirstOrDefault();
            if (file is null) return Results.BadRequest("No package file provided");

            using var stream = file.OpenReadStream();
            var package = await nuget.StorePackageAsync(stream, file.FileName);
            return Results.Json(new { package.Id, package.Version }, statusCode: 201);
        }
    }
}
