# 02-update-nuget-packages: Upgrade NuGet packages to .NET 10 compatible versions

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
