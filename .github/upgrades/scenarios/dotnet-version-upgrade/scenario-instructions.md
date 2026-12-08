# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: .NET 10 (LTS)

## Strategy
**Selected**: All-at-Once  
**Rationale**: All projects already target modern .NET (net9.0), all are SDK-style, and incompatibilities are minimal and localized. Single atomic upgrade with one validation checkpoint is the simplest and safest approach.

### Execution Constraints
- Single atomic upgrade: all projects updated together
- One validation checkpoint after all framework and package changes
- Commit strategy: After each major phase (frameworks, packages, API fixes, final validation)
- All projects must build cleanly before proceeding to next phase

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)
