# 01-update-target-frameworks: Update project target frameworks to .NET 10

Upgrade the target framework in all four projects from net9.0 to net10.0. This is the foundational step that gates subsequent package and code updates.

**Projects affected**: Api, Application, Domain, Infrastructure

**Assessment context**: All projects are SDK-style and target .NET 9.0. The upgrade introduces 30+ LOC of changes across 10 affected files. No breaking changes in the framework itself—the main work is resolving API incompatibilities flagged by the assessment.

**Done when**: 
- All four .csproj files reference `net10.0` in their `<TargetFramework>`
- Solution builds without errors
- No broken project-to-project references
