# 03-resolve-api-incompatibilities: Fix source and binary API incompatibilities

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
