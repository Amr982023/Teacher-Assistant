# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [Api\Api.csproj](#apiapicsproj)
  - [Application\Application.csproj](#applicationapplicationcsproj)
  - [Domain\Domain.csproj](#domaindomaincsproj)
  - [Infrastructure\Infrastructure.csproj](#infrastructureinfrastructurecsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 4 | All require upgrade |
| Total NuGet Packages | 89 | 12 need upgrade |
| Total Code Files | 229 |  |
| Total Code Files with Incidents | 10 |  |
| Total Lines of Code | 20700 |  |
| Total Number of Issues | 46 |  |
| Estimated LOC to modify | 30+ | at least 0.1% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [Api\Api.csproj](#apiapicsproj) | net9.0 | 🟢 Low | 2 | 7 | 0 | 7+ | AspNetCore, Sdk Style = True |
| [Application\Application.csproj](#applicationapplicationcsproj) | net9.0 | 🟢 Low | 1 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Domain\Domain.csproj](#domaindomaincsproj) | net9.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Infrastructure\Infrastructure.csproj](#infrastructureinfrastructurecsproj) | net9.0 | 🟢 Low | 9 | 23 | 0 | 23+ | ClassLibrary, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 77 | 86.5% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 12 | 13.5% |
| ***Total NuGet Packages*** | ***89*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 13 | High - Require code changes |
| 🟡 Source Incompatible | 17 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 27377 |  |
| ***Total APIs Analyzed*** | ***27407*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Azure.Core | 1.38.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Azure.Identity | 1.11.4 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Humanizer.Core | 2.14.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.AspNetCore.Authentication.JwtBearer | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj) | NuGet package upgrade is recommended |
| Microsoft.Bcl.AsyncInterfaces | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Build.Framework | 17.8.43 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Build.Locator | 1.7.8 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Analyzers | 3.3.4 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Common | 4.8.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.CSharp | 4.8.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.CSharp.Workspaces | 4.8.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Workspaces.Common | 4.8.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.CodeAnalysis.Workspaces.MSBuild | 4.8.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Data.SqlClient | 5.1.6 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Data.SqlClient.SNI.runtime | 5.1.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Abstractions | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Analyzers | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Design | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Relational | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Tools | 9.0.12 | 10.0.15 | [Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.ApiDescription.Server | 6.0.5 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| Microsoft.Extensions.Caching.Abstractions | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Caching.Memory | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Abstractions | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Configuration.Binder | 9.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Application.csproj](#applicationapplicationcsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.DependencyModel | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.Abstractions | 9.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Abstractions | 9.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Hosting.Abstractions | 9.0.0 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Logging | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Options | 9.0.12 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Options.ConfigurationExtensions | 9.0.0 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Primitives | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Identity.Client | 4.61.3 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Identity.Client.Extensions.Msal | 4.61.3 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.IdentityModel.Abstractions | 8.2.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.IdentityModel.JsonWebTokens | 8.2.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.IdentityModel.Logging | 8.2.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols | 6.35.0 |  | [Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols | 8.0.1 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols.OpenIdConnect | 6.35.0 |  | [Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols.OpenIdConnect | 8.0.1 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| Microsoft.IdentityModel.Tokens | 8.2.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.OpenApi | 1.6.22 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| Microsoft.SqlServer.Server | 1.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Microsoft.Win32.SystemEvents | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Mono.TextTemplating | 3.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| Swashbuckle.AspNetCore | 7.2.0 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.Swagger | 7.2.0 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerGen | 7.2.0 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerUI | 7.2.0 |  | [Api.csproj](#apiapicsproj) | ✅Compatible |
| System.ClientModel | 1.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.CodeDom | 9.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Collections.Immutable | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Composition | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Composition.AttributedModel | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Composition.Convention | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Composition.Hosting | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Composition.Runtime | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Composition.TypedParts | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Configuration.ConfigurationManager | 6.0.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 6.0.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Drawing.Common | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Formats.Asn1 | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.IdentityModel.Tokens.Jwt | 8.2.1 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.IO.Pipelines | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Management | 9.0.0 | 10.0.15 | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | NuGet package upgrade is recommended |
| System.Memory | 4.5.4 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Memory.Data | 1.0.2 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Numerics.Vectors | 4.5.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Reflection.Metadata | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Runtime.Caching | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Runtime.CompilerServices.Unsafe | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Security.AccessControl | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Security.Cryptography.Cng | 5.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Security.Cryptography.ProtectedData | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Security.Permissions | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Security.Principal.Windows | 5.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Text.Encoding.CodePages | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Text.Encodings.Web | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Text.Json | 9.0.12 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Threading.Channels | 7.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Threading.Tasks.Extensions | 4.5.4 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |
| System.Windows.Extensions | 6.0.0 |  | [Api.csproj](#apiapicsproj)<br/>[Infrastructure.csproj](#infrastructureinfrastructurecsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| IdentityModel & Claims-based Security | 9 | 30.0% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |
| System Management (WMI) | 5 | 16.7% | Windows Management Instrumentation (WMI) APIs for system administration and monitoring that are available via NuGet package System.Management. These APIs provide access to Windows system information but are Windows-only; consider cross-platform alternatives for new code. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| M:Microsoft.Extensions.DependencyInjection.OptionsConfigurationServiceCollectionExtensions.Configure''1(Microsoft.Extensions.DependencyInjection.IServiceCollection,Microsoft.Extensions.Configuration.IConfiguration) | 3 | 10.0% | Binary Incompatible |
| M:System.TimeSpan.FromHours(System.Double) | 2 | 6.7% | Source Incompatible |
| T:System.Security.Cryptography.Rfc2898DeriveBytes | 2 | 6.7% | Source Incompatible |
| M:System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(System.String,System.Byte[],System.Int32,System.Security.Cryptography.HashAlgorithmName,System.Int32) | 2 | 6.7% | Source Incompatible |
| T:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames | 2 | 6.7% | Binary Incompatible |
| M:Microsoft.Extensions.Configuration.ConfigurationBinder.Get''1(Microsoft.Extensions.Configuration.IConfiguration) | 1 | 3.3% | Binary Incompatible |
| M:System.TimeSpan.FromMinutes(System.Int64) | 1 | 3.3% | Source Incompatible |
| P:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions.TokenValidationParameters | 1 | 3.3% | Source Incompatible |
| T:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults | 1 | 3.3% | Source Incompatible |
| F:Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme | 1 | 3.3% | Source Incompatible |
| T:Microsoft.Extensions.DependencyInjection.JwtBearerExtensions | 1 | 3.3% | Source Incompatible |
| M:Microsoft.Extensions.DependencyInjection.JwtBearerExtensions.AddJwtBearer(Microsoft.AspNetCore.Authentication.AuthenticationBuilder,System.Action{Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions}) | 1 | 3.3% | Source Incompatible |
| T:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler | 1 | 3.3% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.#ctor | 1 | 3.3% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.WriteToken(Microsoft.IdentityModel.Tokens.SecurityToken) | 1 | 3.3% | Binary Incompatible |
| T:System.IdentityModel.Tokens.Jwt.JwtSecurityToken | 1 | 3.3% | Binary Incompatible |
| M:System.IdentityModel.Tokens.Jwt.JwtSecurityToken.#ctor(System.String,System.String,System.Collections.Generic.IEnumerable{System.Security.Claims.Claim},System.Nullable{System.DateTime},System.Nullable{System.DateTime},Microsoft.IdentityModel.Tokens.SigningCredentials) | 1 | 3.3% | Binary Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti | 1 | 3.3% | Binary Incompatible |
| F:System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub | 1 | 3.3% | Binary Incompatible |
| P:System.Management.ManagementBaseObject.Item(System.String) | 1 | 3.3% | Source Incompatible |
| T:System.Management.ManagementObjectCollection | 1 | 3.3% | Source Incompatible |
| M:System.Management.ManagementObjectSearcher.Get | 1 | 3.3% | Source Incompatible |
| T:System.Management.ManagementObjectSearcher | 1 | 3.3% | Source Incompatible |
| M:System.Management.ManagementObjectSearcher.#ctor(System.String) | 1 | 3.3% | Source Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Domain.csproj</b><br/><small>net9.0</small>"]
    P2["<b>📦&nbsp;Application.csproj</b><br/><small>net9.0</small>"]
    P3["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net9.0</small>"]
    P4["<b>📦&nbsp;Api.csproj</b><br/><small>net9.0</small>"]
    P2 --> P1
    P3 --> P1
    P3 --> P2
    P4 --> P1
    P4 --> P3
    P4 --> P2
    click P1 "#domaindomaincsproj"
    click P2 "#applicationapplicationcsproj"
    click P3 "#infrastructureinfrastructurecsproj"
    click P4 "#apiapicsproj"

```

## Project Details

<a id="apiapicsproj"></a>
### Api\Api.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 3
- **Dependants**: 0
- **Number of Files**: 28
- **Number of Files with Incidents**: 2
- **Lines of Code**: 1414
- **Estimated LOC to modify**: 7+ (at least 0.5% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Api.csproj"]
        MAIN["<b>📦&nbsp;Api.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#apiapicsproj"
    end
    subgraph downstream["Dependencies (3"]
        P1["<b>📦&nbsp;Domain.csproj</b><br/><small>net9.0</small>"]
        P3["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P2["<b>📦&nbsp;Application.csproj</b><br/><small>net9.0</small>"]
        click P1 "#domaindomaincsproj"
        click P3 "#infrastructureinfrastructurecsproj"
        click P2 "#applicationapplicationcsproj"
    end
    MAIN --> P1
    MAIN --> P3
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 1 | High - Require code changes |
| 🟡 Source Incompatible | 6 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 2870 |  |
| ***Total APIs Analyzed*** | ***2877*** |  |

<a id="applicationapplicationcsproj"></a>
### Application\Application.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 2
- **Number of Files**: 74
- **Number of Files with Incidents**: 1
- **Lines of Code**: 3728
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P3["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P4["<b>📦&nbsp;Api.csproj</b><br/><small>net9.0</small>"]
        click P3 "#infrastructureinfrastructurecsproj"
        click P4 "#apiapicsproj"
    end
    subgraph current["Application.csproj"]
        MAIN["<b>📦&nbsp;Application.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#applicationapplicationcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P1["<b>📦&nbsp;Domain.csproj</b><br/><small>net9.0</small>"]
        click P1 "#domaindomaincsproj"
    end
    P3 --> MAIN
    P4 --> MAIN
    MAIN --> P1

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 4404 |  |
| ***Total APIs Analyzed*** | ***4404*** |  |

<a id="domaindomaincsproj"></a>
### Domain\Domain.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 3
- **Number of Files**: 56
- **Number of Files with Incidents**: 1
- **Lines of Code**: 1881
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (3)"]
        P2["<b>📦&nbsp;Application.csproj</b><br/><small>net9.0</small>"]
        P3["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net9.0</small>"]
        P4["<b>📦&nbsp;Api.csproj</b><br/><small>net9.0</small>"]
        click P2 "#applicationapplicationcsproj"
        click P3 "#infrastructureinfrastructurecsproj"
        click P4 "#apiapicsproj"
    end
    subgraph current["Domain.csproj"]
        MAIN["<b>📦&nbsp;Domain.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#domaindomaincsproj"
    end
    P2 --> MAIN
    P3 --> MAIN
    P4 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1467 |  |
| ***Total APIs Analyzed*** | ***1467*** |  |

<a id="infrastructureinfrastructurecsproj"></a>
### Infrastructure\Infrastructure.csproj

#### Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 1
- **Number of Files**: 78
- **Number of Files with Incidents**: 6
- **Lines of Code**: 13677
- **Estimated LOC to modify**: 23+ (at least 0.2% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P4["<b>📦&nbsp;Api.csproj</b><br/><small>net9.0</small>"]
        click P4 "#apiapicsproj"
    end
    subgraph current["Infrastructure.csproj"]
        MAIN["<b>📦&nbsp;Infrastructure.csproj</b><br/><small>net9.0</small>"]
        click MAIN "#infrastructureinfrastructurecsproj"
    end
    subgraph downstream["Dependencies (2"]
        P1["<b>📦&nbsp;Domain.csproj</b><br/><small>net9.0</small>"]
        P2["<b>📦&nbsp;Application.csproj</b><br/><small>net9.0</small>"]
        click P1 "#domaindomaincsproj"
        click P2 "#applicationapplicationcsproj"
    end
    P4 --> MAIN
    MAIN --> P1
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 12 | High - Require code changes |
| 🟡 Source Incompatible | 11 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 18636 |  |
| ***Total APIs Analyzed*** | ***18659*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| IdentityModel & Claims-based Security | 9 | 39.1% | Windows Identity Foundation (WIF), SAML, and claims-based authentication APIs that have been replaced by modern identity libraries. WIF was the original identity framework for .NET Framework. Migrate to Microsoft.IdentityModel.* packages (modern identity stack). |
| System Management (WMI) | 5 | 21.7% | Windows Management Instrumentation (WMI) APIs for system administration and monitoring that are available via NuGet package System.Management. These APIs provide access to Windows system information but are Windows-only; consider cross-platform alternatives for new code. |

