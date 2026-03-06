// -------------------------------------------------------------------------------------------------
// <copyright file="Program.cs" company="Starion Group S.A.">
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

using Carter;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using PackageRegistry.Services;
using PackageRegistry.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();

// Storage - file system by default, swap out for S3/Blob in prod
builder.Services.AddSingleton<IPackageStorage, FileSystemPackageStorage>();
builder.Services.AddSingleton<INuGetService, NuGetService>();
builder.Services.AddSingleton<IMavenService, MavenService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors();
app.UseStaticFiles();
app.UseRouting();
app.MapCarter();

// Serve the SPA for all non-API routes
app.MapFallbackToFile("index.html");

app.Run();
