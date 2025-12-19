# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [WebApp-Storage-DotNet\WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 33 | 16 need upgrade |
| Total Code Files | 10 |  |
| Total Code Files with Incidents | 5 |  |
| Total Lines of Code | 433 |  |
| Total Number of Issues | 98 |  |
| Estimated LOC to modify | 67+ | at least 15,5% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :--- |
| [WebApp-Storage-DotNet\WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | net48 | 🟡 Medium | 30 | 67 | 67+ | AspNetCore, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 17 | 51,5% |
| ⚠️ Incompatible | 5 | 15,2% |
| 🔄 Upgrade Recommended | 11 | 33,3% |
| ***Total NuGet Packages*** | ***33*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 62 | High - Require code changes |
| 🟡 Source Incompatible | 2 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 3 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 153 |  |
| ***Total APIs Analyzed*** | ***220*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Antlr | 3.4.1.9004 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | Needs to be replaced with Replace with new package Antlr4=4.6.6 |
| Azure.Core | 1.18.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ✅Compatible |
| Azure.Storage.Blobs | 12.9.1 | 12.26.0 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package contains security vulnerability |
| Azure.Storage.Common | 12.8.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ✅Compatible |
| bootstrap | 3.0.0 | 5.3.8 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package contains security vulnerability |
| jQuery | 1.10.2 | 3.7.1 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package contains security vulnerability |
| jQuery.Validation | 1.11.1 | 1.21.0 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package contains security vulnerability |
| Microsoft.AspNet.Mvc | 5.2.3 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| Microsoft.AspNet.Razor | 3.2.3 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| Microsoft.AspNet.WebPages | 3.2.3 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| Microsoft.Bcl.AsyncInterfaces | 1.0.0 | 10.0.1 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package upgrade is recommended |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 1.0.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| Microsoft.Data.Edm | 5.6.4 | 5.8.5 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Data.OData | 5.6.4 | 5.8.5 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ⚠️NuGet package is incompatible |
| Microsoft.Data.Services.Client | 5.6.4 | 5.8.5 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ⚠️NuGet package is incompatible |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.3 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ⚠️NuGet package is deprecated |
| Microsoft.Net.Compilers | 1.0.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| Microsoft.Web.Infrastructure | 1.0.0.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| Modernizr | 2.6.2 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ✅Compatible |
| Newtonsoft.Json | 6.0.8 | 13.0.4 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package upgrade is recommended |
| Respond | 1.2.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ✅Compatible |
| System.Buffers | 4.5.1 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| System.Diagnostics.DiagnosticSource | 4.6.0 | 10.0.1 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package upgrade is recommended |
| System.Memory | 4.5.4 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| System.Memory.Data | 1.0.2 | 10.0.1 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package upgrade is recommended |
| System.Numerics.Vectors | 4.5.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| System.Runtime.CompilerServices.Unsafe | 4.6.0 | 6.1.2 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package upgrade is recommended |
| System.Spatial | 5.6.4 | 5.8.5 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ⚠️NuGet package is incompatible |
| System.Text.Encodings.Web | 4.7.2 | 10.0.1 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package upgrade is recommended |
| System.Text.Json | 4.6.0 | 10.0.1 | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package upgrade is recommended |
| System.Threading.Tasks.Extensions | 4.5.2 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| System.ValueTuple | 4.5.0 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | NuGet package functionality is included with framework reference |
| WebGrease | 1.5.2 |  | [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetwebapp-storage-dotnetcsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| ASP.NET Framework (System.Web) | 62 | 92,5% | Legacy ASP.NET Framework APIs for web applications (System.Web.*) that don't exist in ASP.NET Core due to architectural differences. ASP.NET Core represents a complete redesign of the web framework. Migrate to ASP.NET Core equivalents or consider System.Web.Adapters package for compatibility. |
| Legacy Configuration System | 2 | 3,0% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Web.Mvc.ViewDataDictionary | 8 | 11,9% | Binary Incompatible |
| P:System.Web.Mvc.ControllerBase.ViewData | 8 | 11,9% | Binary Incompatible |
| P:System.Web.Mvc.ViewDataDictionary.Item(System.String) | 8 | 11,9% | Binary Incompatible |
| T:System.Web.Mvc.ViewResult | 5 | 7,5% | Binary Incompatible |
| M:System.Web.Mvc.Controller.View(System.String) | 4 | 6,0% | Binary Incompatible |
| M:System.Web.Mvc.HttpPostAttribute.#ctor | 3 | 4,5% | Binary Incompatible |
| T:System.Web.Mvc.HttpPostAttribute | 3 | 4,5% | Binary Incompatible |
| T:System.Web.Mvc.RedirectToRouteResult | 3 | 4,5% | Binary Incompatible |
| M:System.Web.Mvc.Controller.RedirectToAction(System.String) | 3 | 4,5% | Binary Incompatible |
| T:System.Web.Mvc.UrlParameter | 3 | 4,5% | Binary Incompatible |
| T:System.Uri | 2 | 3,0% | Behavioral Change |
| T:System.Web.Mvc.GlobalFilterCollection | 2 | 3,0% | Binary Incompatible |
| M:System.Uri.#ctor(System.String) | 1 | 1,5% | Behavioral Change |
| P:System.Web.Mvc.Controller.Request | 1 | 1,5% | Binary Incompatible |
| M:System.Web.Mvc.Controller.View(System.Object) | 1 | 1,5% | Binary Incompatible |
| T:System.Configuration.ConfigurationManager | 1 | 1,5% | Source Incompatible |
| P:System.Configuration.ConfigurationManager.AppSettings | 1 | 1,5% | Source Incompatible |
| M:System.Web.Mvc.Controller.#ctor | 1 | 1,5% | Binary Incompatible |
| T:System.Web.Mvc.Controller | 1 | 1,5% | Binary Incompatible |
| T:System.Web.Mvc.HandleErrorAttribute | 1 | 1,5% | Binary Incompatible |
| M:System.Web.Mvc.HandleErrorAttribute.#ctor | 1 | 1,5% | Binary Incompatible |
| M:System.Web.Mvc.GlobalFilterCollection.Add(System.Object) | 1 | 1,5% | Binary Incompatible |
| F:System.Web.Mvc.UrlParameter.Optional | 1 | 1,5% | Binary Incompatible |
| T:System.Web.Mvc.GlobalFilters | 1 | 1,5% | Binary Incompatible |
| P:System.Web.Mvc.GlobalFilters.Filters | 1 | 1,5% | Binary Incompatible |
| T:System.Web.Mvc.AreaRegistration | 1 | 1,5% | Binary Incompatible |
| M:System.Web.Mvc.AreaRegistration.RegisterAllAreas | 1 | 1,5% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;WebApp-Storage-DotNet.csproj</b><br/><small>net48</small>"]
    click P1 "#webapp-storage-dotnetwebapp-storage-dotnetcsproj"

```

## Project Details

<a id="webapp-storage-dotnetwebapp-storage-dotnetcsproj"></a>
### WebApp-Storage-DotNet\WebApp-Storage-DotNet.csproj

#### Project Info

- **Current Target Framework:** net48
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 37
- **Number of Files with Incidents**: 5
- **Lines of Code**: 433
- **Estimated LOC to modify**: 67+ (at least 15,5% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["WebApp-Storage-DotNet.csproj"]
        MAIN["<b>📦&nbsp;WebApp-Storage-DotNet.csproj</b><br/><small>net48</small>"]
        click MAIN "#webapp-storage-dotnetwebapp-storage-dotnetcsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 62 | High - Require code changes |
| 🟡 Source Incompatible | 2 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 3 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 153 |  |
| ***Total APIs Analyzed*** | ***220*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Configuration System | 2 | 3,0% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |
| ASP.NET Framework (System.Web) | 62 | 92,5% | Legacy ASP.NET Framework APIs for web applications (System.Web.*) that don't exist in ASP.NET Core due to architectural differences. ASP.NET Core represents a complete redesign of the web framework. Migrate to ASP.NET Core equivalents or consider System.Web.Adapters package for compatibility. |

