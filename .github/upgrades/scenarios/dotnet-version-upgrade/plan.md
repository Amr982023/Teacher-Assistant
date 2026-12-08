# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade TeacherAssistant solution from .NET 9 to .NET 10  
**Scope**: 4 projects, ~20k LOC, with 12 dependency updates and minor API compatibility fixes

## Strategy

**All-at-Once**: All projects upgraded in a single atomic pass. This strategy is optimal for:
- Homogeneous solutions where all projects target the same framework
- Modern SDK-style projects (no legacy conversions needed)
- Simple upgrade with manageable API conflicts
- Single validation point after all changes

## Tasks

### 01-update-target-frameworks: Update project target frameworks to .NET 10

Upgrade the target framework in all four projects from net9.0 to net10.0. This is the foundational step that gates subsequent package and code updates.

**Projects affected**: Api, Application, Domain, Infrastructure

**Assessment context**: All projects are SDK-style and target .NET 9.0. The upgrade introduces 30+ LOC of changes across 10 affected files. No breaking changes in the framework itself—the main work is resolving API incompatibilities flagged by the assessment.

**Done when**: 
- All four .csproj files reference `net10.0` in their `<TargetFramework>`
- Solution builds without errors
- No broken project-to-project references

---

### 02-update-nuget-packages: Upgrade NuGet packages to .NET 10 compatible versions

Upgrade 12 recommended NuGet packages to versions compatible with .NET 10. Key packages include:
- Microsoft.EntityFrameworkCore suite (9.0.12 → 10.0.15)
- Microsoft.AspNetCore.Authentication.JwtBearer (9.0.12 → 10.0.15)
- Microsoft.Extensions.* packages to 10.0.15

**Assessment context**: 77 of 89 packages are compatible; 12 need versions bumped. No incompatible packages detected. Most upgrades are straightforward—patch-level increments in extension libraries, major-version bump only for EF Core and JWT Bearer.

**Affected projects**: Primarily Api and Infrastructure, with some updates to Application and Domain

**Known risks**: EF Core major version bump may introduce new behaviors in migrations or query compilation—verify after upgrade that existing migrations run cleanly.

**Done when**: 
- All 12 recommended packages updated to their .NET 10 compatible versions
- Solution builds without errors
- NuGet restore completes successfully with no warnings

---

### 03-resolve-api-incompatibilities: Fix source and binary API incompatibilities

Address 30 identified API incompatibilities (13 binary, 17 source) primarily in Api and Infrastructure projects. These are typically namespace changes, obsolete API removals, or parameter-type changes introduced by the .NET 10 framework and updated packages.

**Assessment context**: The assessment identified 10 code files with incidents. All issues are categorized as "source incompatible" or "binary incompatible" and localized to well-documented APIs.

**Affected projects**: Api (7 API issues), Infrastructure (23 API issues)

**Research tasks**:
- Check for obsolete attribute warnings and follow compiler suggestions for replacements
- Verify EntityFrameworkCore API changes if custom DbContext initialization or model configuration is used
- Audit any Reflection-based code that may reference changed types or namespaces

**Done when**: 
- All compilation errors resolved
- All "incompatible API" warnings cleared
- Solution builds to zero warnings
- All tests pass (if applicable)

---

### 04-validation-and-commit: Final validation and checkpoint commit

Verify the complete upgrade: confirm all projects build without warnings, run available tests, and commit the changes to your working branch.

**Assessment context**: This is the single validation point for the All-at-Once strategy. After this task, the upgrade is complete and ready for integration testing, deployment planning, or further modernization (e.g., C# language features, Aspire, EF6→EFCore migrations).

**Done when**: 
- Full solution builds cleanly (zero errors, zero warnings)
- All unit tests pass (if test projects exist)
- All projects confirmed to target net10.0
- Changes committed with message describing the upgrade
- Working branch is ready to push and merge

