# .NET Framework 4.8 to .NET 10.0 Migration Plan

## Table of Contents

- [Executive Summary](#executive-summary)
- [Migration Strategy](#migration-strategy)
- [Detailed Dependency Analysis](#detailed-dependency-analysis)
- [Project-by-Project Plans](#project-by-project-plans)
  - [WebApp-Storage-DotNet.csproj](#webapp-storage-dotnetcsproj)
- [Package Update Reference](#package-update-reference)
- [Breaking Changes Catalog](#breaking-changes-catalog)
- [Risk Management](#risk-management)
- [Testing & Validation Strategy](#testing--validation-strategy)
- [Complexity & Effort Assessment](#complexity--effort-assessment)
- [Source Control Strategy](#source-control-strategy)
- [Success Criteria](#success-criteria)

---

## Executive Summary

### Scenario Description
This plan documents the migration of the WebApp-Storage-DotNet solution from **.NET Framework 4.8** to **.NET 10.0 (Long Term Support)**. The project is an ASP.NET MVC web application that demonstrates Azure Blob Storage integration.

### Scope
**Single Project Migration:**
- **WebApp-Storage-DotNet.csproj** - ASP.NET MVC web application (SDK-style project)
- Current: .NET Framework 4.8 (net48)
- Target: .NET 10.0 (net10.0)
- 433 lines of code, 67+ lines estimated to require modifications (15.5%)

### Target State
- Framework: .NET 10.0 LTS
- All 16 package updates applied (including 4 security vulnerability fixes)
- Complete migration from System.Web.Mvc to ASP.NET Core MVC
- Modern configuration system (appsettings.json replacing Web.config)
- All compilation errors resolved
- Application builds and runs successfully

### Selected Strategy
**All-At-Once Strategy** - Single project upgraded in one atomic operation.

**Rationale:**
- Single-project solution (simplest possible structure)
- No inter-project dependencies to manage
- SDK-style project already (simpler migration path)
- All packages have clear upgrade paths or replacements
- Security vulnerabilities warrant immediate, comprehensive update
- Lower risk than multi-project scenarios

### Complexity Assessment

**Discovered Metrics:**
- **Projects:** 1 (standalone, no dependencies)
- **Dependency Depth:** 0 (no project dependencies)
- **Package Count:** 33 total, 16 requiring updates
- **Security Issues:** 4 packages with vulnerabilities
- **API Compatibility:** 62 binary incompatible, 2 source incompatible, 3 behavioral changes
- **Code Impact:** 67+ LOC across 5 files (15.5% of codebase)

**Classification: Medium Complexity**

The solution is structurally simple (single project), but has significant technical complexity:
- **Major framework transition:** ASP.NET Framework (System.Web) ? ASP.NET Core
- **Security-critical updates:** 4 vulnerable packages require immediate attention
- **API migration:** 92.5% of issues related to System.Web.Mvc incompatibility
- **Configuration migration:** Web.config ? appsettings.json patterns

### Critical Issues
1. **Security Vulnerabilities (Critical Priority):**
   - Azure.Storage.Blobs: 12.9.1 ? 12.26.0
   - bootstrap: 3.0.0 ? 5.3.8
   - jQuery: 1.10.2 ? 3.7.1
   - jQuery.Validation: 1.11.1 ? 1.21.0

2. **Framework Migration (High Complexity):**
   - System.Web.Mvc ? Microsoft.AspNetCore.Mvc
   - 62 binary incompatible APIs requiring code changes
   - Controller, view, and routing patterns need updates

3. **Configuration System (Medium Complexity):**
   - Web.config ? appsettings.json migration
   - System.Configuration.ConfigurationManager ? Microsoft.Extensions.Configuration

### Recommended Approach
**All-at-once atomic upgrade** with three integrated phases:
1. **Prerequisites** - SDK validation
2. **Atomic Upgrade** - Framework update, package updates, breaking change fixes (single coordinated operation)
3. **Validation** - Build verification and functional testing

### Iteration Strategy
**Fast Batch Approach** - Completing plan in 2-3 additional detail iterations:
- Phase 1-2: Foundation sections (Dependency Analysis, Migration Strategy, Risk/Complexity Overview)
- Phase 3: Complete project details, package reference, breaking changes catalog
- Final: Testing strategy, source control, success criteria

---

## Migration Strategy

### Approach Selection

**Selected: All-At-Once Strategy**

All project files, package references, and code changes are updated simultaneously in a single coordinated operation.

### Justification

**Why All-At-Once is optimal for this solution:**

1. **Single Project Simplicity**
   - Only one project to upgrade
   - No inter-project compatibility concerns
   - No need for multi-targeting or incremental phases

2. **Clear Upgrade Paths**
   - All packages have known target versions or replacements
   - ASP.NET Core migration is well-documented
   - No experimental or uncertain dependencies

3. **Security Priority**
   - 4 packages with vulnerabilities require immediate update
   - Partial upgrades would leave vulnerabilities exposed
   - Atomic approach ensures complete security remediation

4. **SDK-Style Project**
   - Already using modern SDK-style project format
   - Simpler migration path than legacy project format
   - Easier to update framework and packages

5. **Risk Management**
   - Single atomic change simplifies rollback
   - Single commit captures entire migration
   - Easier to test (all changes present together)

### All-At-Once Strategy Characteristics

**Key Principles:**
- **Simultaneity:** All projects (in this case, one) upgraded together
- **No intermediate states:** Move directly from net48 to net10.0
- **Atomic operation:** Project file + packages + code changes as single unit
- **Single validation:** One comprehensive build/test cycle

**Execution Approach:**
1. Update TargetFramework property to net10.0
2. Update all PackageReference elements (versions, removals, additions)
3. Restore dependencies
4. Build and identify all compilation errors
5. Fix all breaking changes in single pass
6. Rebuild to verify fixes
7. Validate functionality

### Dependency-Based Ordering

**Not applicable** - single project means no dependency ordering needed.

For this solution:
- No "bottom-up" migration required
- No dependency conflicts possible
- No phased rollout needed

### Parallel vs Sequential Execution

**Sequential execution only** - with one project, there is nothing to parallelize.

All operations occur in strict sequence:
1. Framework update
2. Package updates
3. Dependency restore
4. Build
5. Fix breaking changes
6. Rebuild
7. Test

### Phase Definitions

**Phase 0: Prerequisites (if needed)**
- Verify .NET 10.0 SDK installed
- Check for global.json constraints (if present)

**Phase 1: Atomic Upgrade**
All operations performed as single coordinated batch:
- Update project target framework
- Update all package references
- Fix compilation errors from framework/API changes
- Build and verify solution

**Expected outcome:** Solution builds with 0 errors

**Phase 2: Validation**
- Functional testing (manual smoke tests)
- Verify Azure Blob Storage integration
- Confirm UI renders correctly
- Document any behavioral changes

**Expected outcome:** Application runs and functions as expected

### Risk Mitigation for All-At-Once

**Advantages:**
- ? Fastest completion time
- ? No multi-targeting complexity
- ? Clean dependency resolution
- ? Simple coordination
- ? Single commit for entire migration

**Challenges:**
- ?? Higher initial risk (all changes at once)
- ?? Larger testing surface
- ?? May discover multiple issues simultaneously

**Mitigation strategies:**
- Comprehensive breaking changes catalog (see §Breaking Changes Catalog)
- Clear validation checklist
- Atomic commit enables clean rollback if needed
- Staged validation (build ? manual test ? commit)

---

## Detailed Dependency Analysis

### Dependency Graph Summary

This is a **single-project solution** with no inter-project dependencies. The project structure is as simple as possible:

```
WebApp-Storage-DotNet.csproj (standalone)
??? No project dependencies
```

**Characteristics:**
- **Leaf node:** No other projects depend on this project
- **Root node:** This is the only application entry point
- **Dependency depth:** 0 (no project dependency chain)
- **Circular dependencies:** None

### Project Groupings

Since this is a single-project solution, there is only one migration phase:

**Phase 1: Complete Migration**
- WebApp-Storage-DotNet.csproj (all changes applied atomically)

### Critical Path

The critical path is straightforward:
1. Update project file target framework (net48 ? net10.0)
2. Update/remove/replace all package references
3. Migrate ASP.NET Framework code to ASP.NET Core patterns
4. Build and resolve all compilation errors
5. Validate application functionality

**No parallel execution needed** - single project means single sequential execution path.

### Migration Order Rationale

With only one project, the migration order is predetermined. The All-At-Once strategy applies as follows:

1. **All project file changes** applied simultaneously
2. **All package updates** applied simultaneously
3. **All breaking changes** addressed in single operation
4. **Single build** validates entire migration

This approach is ideal because:
- No need to maintain compatibility with other projects during migration
- Can make breaking changes freely without impacting dependents
- Simpler rollback (single atomic change)
- Faster completion (no phased coordination overhead)

---

## Project-by-Project Plans

### WebApp-Storage-DotNet.csproj

**Current State:**
- Target Framework: net48 (.NET Framework 4.8)
- Project Type: ASP.NET MVC Web Application (SDK-style)
- Dependencies: 33 NuGet packages
- Project Dependencies: None
- Lines of Code: 433
- Files with Issues: 5

**Target State:**
- Target Framework: net10.0 (.NET 10.0)
- Updated Packages: 16 packages upgraded/replaced/removed
- Security Fixes: 4 vulnerable packages updated
- API Migrations: System.Web.Mvc ? Microsoft.AspNetCore.Mvc

**Migration Steps:**

#### 1. Prerequisites

**Verify .NET 10.0 SDK Installation:**
- Check that .NET 10.0 SDK is installed on development machine
- Run: `dotnet --list-sdks` to verify
- If missing, download from: https://dotnet.microsoft.com/download/dotnet/10.0

**Check global.json (if present):**
- Search for global.json in repository root and parent directories
- If found, verify SDK version allows .NET 10.0
- Update or remove if it constrains to older SDK versions

#### 2. Update Project File Target Framework

**File:** `WebApp-Storage-DotNet\WebApp-Storage-DotNet.csproj`

**Change:**
```xml
<!-- Before -->
<TargetFramework>net48</TargetFramework>

<!-- After -->
<TargetFramework>net10.0</TargetFramework>
```

**Additional Project File Changes:**
- Remove `<UseIISExpress>` if present (not applicable to ASP.NET Core)
- Update `<OutputType>` if needed (typically remains `Exe` for web apps)
- Ensure `<Sdk="Microsoft.NET.Sdk.Web">` attribute is present in `<Project>` element

#### 3. Package Reference Updates

See [Package Update Reference](#package-update-reference) for complete matrix.

**Critical Updates:**

**Add ASP.NET Core Framework Reference:**
```xml
<!-- Add this to enable ASP.NET Core -->
<ItemGroup>
  <FrameworkReference Include="Microsoft.AspNetCore.App" />
</ItemGroup>
```

**Security Vulnerability Fixes (Priority 1):**
- Azure.Storage.Blobs: 12.9.1 ? 12.26.0
- bootstrap: 3.0.0 ? 5.3.8
- jQuery: 1.10.2 ? 3.7.1
- jQuery.Validation: 1.11.1 ? 1.21.0

**Framework-Included Packages (Remove):**
These packages are now included in .NET 10.0 and should be removed:
- Microsoft.AspNet.Mvc (use framework reference instead)
- Microsoft.AspNet.Razor (included in framework)
- Microsoft.AspNet.WebPages (included in framework)
- Microsoft.CodeDom.Providers.DotNetCompilerPlatform (included)
- Microsoft.Net.Compilers (included)
- Microsoft.Web.Infrastructure (included)
- System.Buffers (included)
- System.Memory (included)
- System.Numerics.Vectors (included)
- System.Threading.Tasks.Extensions (included)
- System.ValueTuple (included)

**Package Upgrades:**
- Microsoft.Bcl.AsyncInterfaces: 1.0.0 ? 10.0.1
- Newtonsoft.Json: 6.0.8 ? 13.0.4
- System.Diagnostics.DiagnosticSource: 4.6.0 ? 10.0.1
- System.Memory.Data: 1.0.2 ? 10.0.1
- System.Runtime.CompilerServices.Unsafe: 4.6.0 ? 6.1.2
- System.Text.Encodings.Web: 4.7.2 ? 10.0.1
- System.Text.Json: 4.6.0 ? 10.0.1

**Package Replacements:**
- Antlr: 3.4.1.9004 ? Remove, replace with Antlr4: 4.6.6 (if still needed)
- Microsoft.Data.Edm: 5.6.4 ? 5.8.5
- Microsoft.Data.OData: 5.6.4 ? 5.8.5
- Microsoft.Data.Services.Client: 5.6.4 ? 5.8.5
- System.Spatial: 5.6.4 ? 5.8.5

**Deprecated Package:**
- Microsoft.jQuery.Unobtrusive.Validation: 3.2.3 ? Remove (use ASP.NET Core validation instead)

#### 4. Expected Breaking Changes

See [Breaking Changes Catalog](#breaking-changes-catalog) for comprehensive list.

**Primary Focus Areas:**

**A. ASP.NET Framework ? ASP.NET Core (92.5% of issues)**
- Controllers: `System.Web.Mvc.Controller` ? `Microsoft.AspNetCore.Mvc.Controller`
- Attributes: `[HttpPost]` namespace changes
- View results: `ViewResult`, `RedirectToRouteResult` patterns
- ViewData access patterns
- Request/Response objects
- Routing configuration

**B. Configuration System (3% of issues)**
- `System.Configuration.ConfigurationManager` ? `Microsoft.Extensions.Configuration.IConfiguration`
- Web.config ? appsettings.json
- AppSettings access patterns

**C. Behavioral Changes**
- `System.Uri` constructor behavior changes
- Validate URI handling in code

#### 5. Code Modifications Required

**Files with Known Issues (5 files):**
Based on assessment, modifications needed in:
- Controllers (likely HomeController, ContainersController)
- App_Start/FilterConfig.cs ? Startup.cs or Program.cs
- App_Start/RouteConfig.cs ? Program.cs routing
- Global.asax.cs ? Program.cs application startup
- Views (potential ViewData access pattern changes)

**Specific Code Changes:**

**Controller Updates:**
```csharp
// Before (.NET Framework)
using System.Web.Mvc;

public class HomeController : Controller
{
    public ActionResult Index()
    {
        ViewData["Message"] = "Welcome";
        return View();
    }
    
    [HttpPost]
    public ActionResult Upload()
    {
        return RedirectToAction("Index");
    }
}

// After (ASP.NET Core)
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Message"] = "Welcome";
        return View();
    }
    
    [HttpPost]
    public IActionResult Upload()
    {
        return RedirectToAction("Index");
    }
}
```

**Configuration Access:**
```csharp
// Before (.NET Framework)
using System.Configuration;
var setting = ConfigurationManager.AppSettings["StorageAccount"];

// After (ASP.NET Core)
using Microsoft.Extensions.Configuration;

public class HomeController : Controller
{
    private readonly IConfiguration _configuration;
    
    public HomeController(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    public IActionResult Index()
    {
        var setting = _configuration["StorageAccount"];
        // ...
    }
}
```

**Application Startup:**
```csharp
// Before (.NET Framework): Global.asax.cs
public class MvcApplication : System.Web.HttpApplication
{
    protected void Application_Start()
    {
        AreaRegistration.RegisterAllAreas();
        FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
        RouteConfig.RegisterRoutes(RouteTable.Routes);
    }
}

// After (ASP.NET Core): Program.cs
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

**Configuration File Migration:**
```xml
<!-- Before: Web.config -->
<configuration>
  <appSettings>
    <add key="StorageAccount" value="..." />
    <add key="StorageKey" value="..." />
  </appSettings>
</configuration>
```

```json
// After: appsettings.json
{
  "StorageAccount": "...",
  "StorageKey": "...",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

#### 6. Testing Strategy

**Build Validation:**
- [ ] Project builds without errors
- [ ] Project builds without warnings
- [ ] No package restore errors
- [ ] No dependency conflicts

**Functional Testing:**
- [ ] Application starts successfully
- [ ] Home page loads correctly
- [ ] Azure Blob Storage connection works
- [ ] Container listing functions correctly
- [ ] File upload works
- [ ] File download works
- [ ] File deletion works
- [ ] Error handling works appropriately

**UI Validation:**
- [ ] Bootstrap 5 styles render correctly
- [ ] Responsive design works (mobile, tablet, desktop)
- [ ] jQuery interactions function correctly
- [ ] Form validation works
- [ ] No console errors in browser

**Security Validation:**
- [ ] No vulnerable packages remain (`dotnet list package --vulnerable`)
- [ ] Authentication/authorization works (if applicable)
- [ ] Secure connection handling (HTTPS)
- [ ] Input validation functions correctly

#### 7. Validation Checklist

**Technical Validation:**
- [ ] TargetFramework updated to net10.0
- [ ] All 16 package updates applied
- [ ] All 11 framework-included packages removed
- [ ] ASP.NET Core framework reference added
- [ ] Solution builds with 0 errors
- [ ] Solution builds with 0 warnings
- [ ] `dotnet list package --vulnerable` shows no vulnerabilities
- [ ] `dotnet list package --deprecated` shows no deprecated packages

**Code Quality:**
- [ ] All controllers inherit from Microsoft.AspNetCore.Mvc.Controller
- [ ] All action methods return IActionResult (or derived types)
- [ ] Configuration uses IConfiguration dependency injection
- [ ] Program.cs properly configured with middleware pipeline
- [ ] No System.Web.* namespace references remain
- [ ] All using statements updated

**Functional Validation:**
- [ ] Application runs in development environment
- [ ] All Azure Blob Storage operations work
- [ ] All views render correctly
- [ ] Client-side JavaScript works
- [ ] Form submissions work
- [ ] Error pages display correctly

**Regression Testing:**
- [ ] All features work as before migration
- [ ] No performance degradation observed
- [ ] No new bugs introduced
- [ ] User experience unchanged (or improved)

---

## Package Update Reference

### Complete Package Update Matrix

| Package | Current | Target | Action | Update Reason | Priority |
|---------|---------|--------|--------|---------------|----------|
| **Security Fixes** |
| Azure.Storage.Blobs | 12.9.1 | 12.26.0 | Upgrade | ?? Security vulnerability | Critical |
| bootstrap | 3.0.0 | 5.3.8 | Upgrade | ?? Security vulnerability | Critical |
| jQuery | 1.10.2 | 3.7.1 | Upgrade | ?? Security vulnerability | Critical |
| jQuery.Validation | 1.11.1 | 1.21.0 | Upgrade | ?? Security vulnerability | Critical |
| **Framework-Included (Remove)** |
| Microsoft.AspNet.Mvc | 5.2.3 | - | Remove | ? Included in ASP.NET Core | High |
| Microsoft.AspNet.Razor | 3.2.3 | - | Remove | ? Included in framework | High |
| Microsoft.AspNet.WebPages | 3.2.3 | - | Remove | ? Included in framework | High |
| Microsoft.CodeDom.Providers.DotNetCompilerPlatform | 1.0.0 | - | Remove | ? Included in framework | High |
| Microsoft.Net.Compilers | 1.0.0 | - | Remove | ? Included in framework | High |
| Microsoft.Web.Infrastructure | 1.0.0.0 | - | Remove | ? Included in framework | High |
| System.Buffers | 4.5.1 | - | Remove | ? Included in .NET 10.0 | High |
| System.Memory | 4.5.4 | - | Remove | ? Included in .NET 10.0 | High |
| System.Numerics.Vectors | 4.5.0 | - | Remove | ? Included in .NET 10.0 | High |
| System.Threading.Tasks.Extensions | 4.5.2 | - | Remove | ? Included in .NET 10.0 | High |
| System.ValueTuple | 4.5.0 | - | Remove | ? Included in .NET 10.0 | High |
| **Recommended Upgrades** |
| Microsoft.Bcl.AsyncInterfaces | 1.0.0 | 10.0.1 | Upgrade | Framework compatibility | High |
| Newtonsoft.Json | 6.0.8 | 13.0.4 | Upgrade | Framework compatibility | High |
| System.Diagnostics.DiagnosticSource | 4.6.0 | 10.0.1 | Upgrade | Framework compatibility | High |
| System.Memory.Data | 1.0.2 | 10.0.1 | Upgrade | Framework compatibility | High |
| System.Runtime.CompilerServices.Unsafe | 4.6.0 | 6.1.2 | Upgrade | Framework compatibility | Medium |
| System.Text.Encodings.Web | 4.7.2 | 10.0.1 | Upgrade | Framework compatibility | High |
| System.Text.Json | 4.6.0 | 10.0.1 | Upgrade | Framework compatibility | High |
| **Incompatible (Replace)** |
| Microsoft.Data.Edm | 5.6.4 | 5.8.5 | Upgrade | ?? Incompatible with net10.0 | High |
| Microsoft.Data.OData | 5.6.4 | 5.8.5 | Upgrade | ?? Incompatible with net10.0 | High |
| Microsoft.Data.Services.Client | 5.6.4 | 5.8.5 | Upgrade | ?? Incompatible with net10.0 | High |
| System.Spatial | 5.6.4 | 5.8.5 | Upgrade | ?? Incompatible with net10.0 | High |
| Antlr | 3.4.1.9004 | 4.6.6 | Replace | Replace with Antlr4 package | Low |
| **Deprecated** |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.3 | - | Remove | ?? Deprecated; use ASP.NET Core validation | Medium |
| **Compatible (No Change)** |
| Azure.Core | 1.18.0 | - | Keep | ? Compatible with net10.0 | - |
| Azure.Storage.Common | 12.8.0 | - | Keep | ? Compatible with net10.0 | - |
| Modernizr | 2.6.2 | - | Keep | ? Compatible with net10.0 | - |
| Respond | 1.2.0 | - | Keep | ? Compatible with net10.0 | - |
| WebGrease | 1.5.2 | - | Keep | ? Compatible with net10.0 | - |

### Package Update Groups

**Group 1: Security-Critical Updates (4 packages)**
Must be updated to address known vulnerabilities:
```xml
<PackageReference Include="Azure.Storage.Blobs" Version="12.26.0" />
<PackageReference Include="bootstrap" Version="5.3.8" />
<PackageReference Include="jQuery" Version="3.7.1" />
<PackageReference Include="jQuery.Validation" Version="1.21.0" />
```

**Group 2: Framework-Included Removals (11 packages)**
Remove entirely - functionality included in .NET 10.0:
```xml
<!-- Remove these PackageReference elements completely -->
<PackageReference Include="Microsoft.AspNet.Mvc" ... />
<PackageReference Include="Microsoft.AspNet.Razor" ... />
<PackageReference Include="Microsoft.AspNet.WebPages" ... />
<PackageReference Include="Microsoft.CodeDom.Providers.DotNetCompilerPlatform" ... />
<PackageReference Include="Microsoft.Net.Compilers" ... />
<PackageReference Include="Microsoft.Web.Infrastructure" ... />
<PackageReference Include="System.Buffers" ... />
<PackageReference Include="System.Memory" ... />
<PackageReference Include="System.Numerics.Vectors" ... />
<PackageReference Include="System.Threading.Tasks.Extensions" ... />
<PackageReference Include="System.ValueTuple" ... />
```

**Add ASP.NET Core Framework Reference:**
```xml
<ItemGroup>
  <FrameworkReference Include="Microsoft.AspNetCore.App" />
</ItemGroup>
```

**Group 3: .NET 10.0 Alignment (7 packages)**
Update to versions aligned with .NET 10.0:
```xml
<PackageReference Include="Microsoft.Bcl.AsyncInterfaces" Version="10.0.1" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.4" />
<PackageReference Include="System.Diagnostics.DiagnosticSource" Version="10.0.1" />
<PackageReference Include="System.Memory.Data" Version="10.0.1" />
<PackageReference Include="System.Runtime.CompilerServices.Unsafe" Version="6.1.2" />
<PackageReference Include="System.Text.Encodings.Web" Version="10.0.1" />
<PackageReference Include="System.Text.Json" Version="10.0.1" />
```

**Group 4: Incompatible Package Updates (4 packages)**
Update to compatible versions:
```xml
<PackageReference Include="Microsoft.Data.Edm" Version="5.8.5" />
<PackageReference Include="Microsoft.Data.OData" Version="5.8.5" />
<PackageReference Include="Microsoft.Data.Services.Client" Version="5.8.5" />
<PackageReference Include="System.Spatial" Version="5.8.5" />
```

**Group 5: Optional Replacements (2 packages)**
```xml
<!-- Replace Antlr if still needed -->
<!-- <PackageReference Include="Antlr" Version="3.4.1.9004" /> -->
<PackageReference Include="Antlr4" Version="4.6.6" />

<!-- Remove deprecated unobtrusive validation -->
<!-- <PackageReference Include="Microsoft.jQuery.Unobtrusive.Validation" Version="3.2.3" /> -->
```

### Breaking Changes in Package Updates

**Azure.Storage.Blobs 12.9.1 ? 12.26.0:**
- API remains largely compatible
- Check for deprecated method usage
- Validate connection string handling
- Test all blob operations after update

**bootstrap 3.0.0 ? 5.3.8:**
- **Major breaking changes** in CSS classes and JavaScript
- `.btn-default` ? `.btn-secondary`
- Grid system updates (col-xs-* ? col-*)
- JavaScript plugins rewritten (no jQuery dependency)
- Review all custom CSS overrides
- Test responsive layouts thoroughly

**jQuery 1.10.2 ? 3.7.1:**
- Deprecated APIs removed (`.bind()`, `.delegate()`, `.live()`)
- Use `.on()` for event binding
- Stricter HTML parsing
- Check for `.size()` usage (use `.length` instead)
- Validate `.attr()` vs `.prop()` usage

**jQuery.Validation 1.11.1 ? 1.21.0:**
- API mostly compatible
- May need to update validation rules syntax
- Test all form validation scenarios

**Newtonsoft.Json 6.0.8 ? 13.0.4:**
- Generally backward compatible
- Check for deprecated serialization settings
- Validate custom converters still work
- Consider migrating to System.Text.Json if appropriate

---

## Breaking Changes Catalog

### Overview

This section catalogs all expected breaking changes when migrating from .NET Framework 4.8 to .NET 10.0, organized by impact and frequency.

### Category 1: ASP.NET Framework ? ASP.NET Core (92.5% of issues)

**Scope:** 62 binary incompatible APIs

This is the primary migration challenge. ASP.NET Core is a complete architectural redesign of the web framework.

#### Controllers

**Issue:** `System.Web.Mvc.Controller` ? `Microsoft.AspNetCore.Mvc.Controller`

**Impact:** All controller classes must update base class and namespace

**Before:**
```csharp
using System.Web.Mvc;

public class HomeController : Controller
{
    public ActionResult Index()
    {
        return View();
    }
}
```

**After:**
```csharp
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

**Changes Required:**
- Update namespace: `System.Web.Mvc` ? `Microsoft.AspNetCore.Mvc`
- Update return type: `ActionResult` ? `IActionResult`
- Remove `System.Web.Mvc.ControllerBase` references

**Affected APIs (8 occurrences):**
- `T:System.Web.Mvc.Controller`
- `M:System.Web.Mvc.Controller.#ctor`
- `P:System.Web.Mvc.ControllerBase.ViewData`
- `P:System.Web.Mvc.Controller.Request`

#### Action Results

**Issue:** Action result types moved to new namespace

**Impact:** All action result types need namespace updates

**Before:**
```csharp
using System.Web.Mvc;

public ViewResult Index() { return View(); }
public RedirectToRouteResult Redirect() { return RedirectToAction("Index"); }
```

**After:**
```csharp
using Microsoft.AspNetCore.Mvc;

public IActionResult Index() { return View(); }
public IActionResult Redirect() { return RedirectToAction("Index"); }
```

**Changes Required:**
- `ViewResult` ? `IActionResult` or `ViewResult` from Microsoft.AspNetCore.Mvc
- `RedirectToRouteResult` ? `IActionResult` or `RedirectToRouteResult` from Microsoft.AspNetCore.Mvc
- Prefer `IActionResult` interface for flexibility

**Affected APIs (8 occurrences):**
- `T:System.Web.Mvc.ViewResult` (5 occurrences)
- `T:System.Web.Mvc.RedirectToRouteResult` (3 occurrences)

#### View Methods

**Issue:** `Controller.View()` method signatures

**Impact:** Method calls remain similar, but namespace and return types change

**Before:**
```csharp
return View("Index");
return View(model);
```

**After:**
```csharp
// Same syntax, different namespace
return View("Index");
return View(model);
```

**Changes Required:**
- Update controller base class (automatically fixes View method)
- Verify view name strings match actual view files

**Affected APIs (5 occurrences):**
- `M:System.Web.Mvc.Controller.View(System.String)` (4 occurrences)
- `M:System.Web.Mvc.Controller.View(System.Object)` (1 occurrence)

#### ViewData

**Issue:** ViewData dictionary access patterns

**Impact:** API remains similar but namespace changes

**Before:**
```csharp
using System.Web.Mvc;
ViewData["Message"] = "Hello";
var message = ViewData["Message"];
```

**After:**
```csharp
using Microsoft.AspNetCore.Mvc;
ViewData["Message"] = "Hello";
var message = ViewData["Message"];
```

**Changes Required:**
- Update controller namespace (ViewData automatically available)
- No syntax changes needed for ViewData access

**Affected APIs (16 occurrences):**
- `T:System.Web.Mvc.ViewDataDictionary` (8 occurrences)
- `P:System.Web.Mvc.ViewDataDictionary.Item(System.String)` (8 occurrences)

#### HTTP Verb Attributes

**Issue:** `[HttpPost]` and other verb attributes moved namespace

**Impact:** All HTTP verb attributes need namespace update

**Before:**
```csharp
using System.Web.Mvc;

[HttpPost]
public ActionResult Upload() { ... }
```

**After:**
```csharp
using Microsoft.AspNetCore.Mvc;

[HttpPost]
public IActionResult Upload() { ... }
```

**Changes Required:**
- Update namespace (attribute usage syntax unchanged)
- `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]` all moved

**Affected APIs (6 occurrences):**
- `T:System.Web.Mvc.HttpPostAttribute` (3 occurrences)
- `M:System.Web.Mvc.HttpPostAttribute.#ctor` (3 occurrences)

#### Redirect Methods

**Issue:** `RedirectToAction()` method

**Impact:** Method syntax same, but return type changes

**Before:**
```csharp
return RedirectToAction("Index");
return RedirectToAction("Details", new { id = 5 });
```

**After:**
```csharp
// Same syntax
return RedirectToAction("Index");
return RedirectToAction("Details", new { id = 5 });
```

**Changes Required:**
- Update controller base class (automatically fixes method)

**Affected APIs (3 occurrences):**
- `M:System.Web.Mvc.Controller.RedirectToAction(System.String)`

#### URL Parameters

**Issue:** `UrlParameter.Optional` pattern

**Impact:** Route parameter handling changed

**Before:**
```csharp
using System.Web.Mvc;
routes.MapRoute(
    name: "Default",
    url: "{controller}/{action}/{id}",
    defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
);
```

**After:**
```csharp
// In Program.cs
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

**Changes Required:**
- Move routing from RouteConfig.cs to Program.cs
- Use inline default syntax: `{controller=Home}`
- Use nullable syntax for optional: `{id?}`
- Remove `UrlParameter.Optional` usage

**Affected APIs (4 occurrences):**
- `T:System.Web.Mvc.UrlParameter` (3 occurrences)
- `F:System.Web.Mvc.UrlParameter.Optional` (1 occurrence)

#### Global Filters

**Issue:** Global filter registration pattern changed

**Impact:** Filter configuration moves to Program.cs

**Before:**
```csharp
using System.Web.Mvc;

public class FilterConfig
{
    public static void RegisterGlobalFilters(GlobalFilterCollection filters)
    {
        filters.Add(new HandleErrorAttribute());
    }
}

// In Global.asax.cs
FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
```

**After:**
```csharp
// In Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Add global filters here if needed
});
```

**Changes Required:**
- Remove FilterConfig.cs
- Move filter registration to Program.cs
- Use middleware for error handling instead of HandleErrorAttribute

**Affected APIs (5 occurrences):**
- `T:System.Web.Mvc.HandleErrorAttribute` (1 occurrence)
- `M:System.Web.Mvc.HandleErrorAttribute.#ctor` (1 occurrence)
- `T:System.Web.Mvc.GlobalFilterCollection` (2 occurrences)
- `M:System.Web.Mvc.GlobalFilterCollection.Add(System.Object)` (1 occurrence)
- `T:System.Web.Mvc.GlobalFilters` (1 occurrence)
- `P:System.Web.Mvc.GlobalFilters.Filters` (1 occurrence)

#### Area Registration

**Issue:** Area registration pattern changed

**Impact:** Area registration moves to Program.cs or remains automatic

**Before:**
```csharp
using System.Web.Mvc;

public class MvcApplication : System.Web.HttpApplication
{
    protected void Application_Start()
    {
        AreaRegistration.RegisterAllAreas();
    }
}
```

**After:**
```csharp
// In Program.cs
// Areas automatically discovered with conventional routing
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
```

**Changes Required:**
- Remove Global.asax.cs
- Create Program.cs with area routing if needed
- Areas automatically discovered with [Area] attribute

**Affected APIs (2 occurrences):**
- `T:System.Web.Mvc.AreaRegistration` (1 occurrence)
- `M:System.Web.Mvc.AreaRegistration.RegisterAllAreas` (1 occurrence)

#### Application Startup

**Issue:** Complete application startup model changed

**Impact:** Replace Global.asax.cs with Program.cs

**Before:**
```csharp
// Global.asax.cs
public class MvcApplication : System.Web.HttpApplication
{
    protected void Application_Start()
    {
        AreaRegistration.RegisterAllAreas();
        FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
        RouteConfig.RegisterRoutes(RouteTable.Routes);
        BundleConfig.RegisterBundles(BundleTable.Bundles);
    }
}
```

**After:**
```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

**Changes Required:**
- Delete Global.asax and Global.asax.cs
- Create Program.cs with minimal hosting model
- Move all startup logic to Program.cs
- Configure middleware pipeline
- Setup dependency injection

---

### Category 2: Configuration System (3% of issues)

**Scope:** 2 source incompatible APIs

**Issue:** `System.Configuration.ConfigurationManager` not available in .NET Core without package

**Impact:** Configuration access patterns must change

#### AppSettings Access

**Before:**
```csharp
using System.Configuration;

public class HomeController : Controller
{
    public ActionResult Index()
    {
        var storageAccount = ConfigurationManager.AppSettings["StorageAccount"];
        var storageKey = ConfigurationManager.AppSettings["StorageKey"];
        // ...
    }
}
```

**After (Recommended):**
```csharp
using Microsoft.Extensions.Configuration;

public class HomeController : Controller
{
    private readonly IConfiguration _configuration;
    
    public HomeController(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    public IActionResult Index()
    {
        var storageAccount = _configuration["StorageAccount"];
        var storageKey = _configuration["StorageKey"];
        // ...
    }
}
```

**Changes Required:**
- Migrate Web.config appSettings to appsettings.json
- Use dependency injection for IConfiguration
- Update all ConfigurationManager.AppSettings calls
- Alternative: Add System.Configuration.ConfigurationManager NuGet package (compatibility shim)

**Affected APIs (2 occurrences):**
- `T:System.Configuration.ConfigurationManager` (1 occurrence)
- `P:System.Configuration.ConfigurationManager.AppSettings` (1 occurrence)

#### Configuration File Migration

**Before (Web.config):**
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <appSettings>
    <add key="StorageAccount" value="YourStorageAccount" />
    <add key="StorageKey" value="YourStorageKey" />
  </appSettings>
  <system.web>
    <compilation debug="true" targetFramework="4.8" />
    <httpRuntime targetFramework="4.8" />
  </system.web>
</configuration>
```

**After (appsettings.json):**
```json
{
  "StorageAccount": "YourStorageAccount",
  "StorageKey": "YourStorageKey",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Changes Required:**
- Create appsettings.json in project root
- Create appsettings.Development.json for dev-specific settings
- Migrate all appSettings keys
- Remove Web.config (or keep only for IIS deployment settings)
- Add configuration to Program.cs (automatic with WebApplication.CreateBuilder)

---

### Category 3: Behavioral Changes (Low Priority)

**Scope:** 3 APIs with behavioral changes

#### System.Uri Constructor

**Issue:** URI validation and parsing behavior changes

**Impact:** May throw exceptions for previously accepted invalid URIs

**Affected APIs (2 occurrences):**
- `T:System.Uri` (2 occurrences)
- `M:System.Uri.#ctor(System.String)` (1 occurrence)

**Mitigation:**
- Review all Uri constructor calls
- Add try-catch for UriFormatException if needed
- Validate URI strings before construction
- Use Uri.TryCreate() for uncertain inputs

**Example:**
```csharp
// Before - may accept invalid URIs
var uri = new Uri(userInput);

// After - validate first
if (Uri.TryCreate(userInput, UriKind.Absolute, out var uri))
{
    // Use uri
}
else
{
    // Handle invalid URI
}
```

---

### Breaking Change Summary by File

**Based on assessment, expect changes in these areas:**

1. **Controllers/** (estimated 40-50 LOC changes)
   - Update all controller base classes
   - Update all action method return types
   - Update HTTP verb attribute namespaces
   - Update ViewData usage namespaces

2. **App_Start/** (remove and migrate to Program.cs)
   - FilterConfig.cs ? Move to Program.cs
   - RouteConfig.cs ? Move to Program.cs routing
   - BundleConfig.cs ? Consider Web Optimizer or similar

3. **Global.asax.cs** (delete, replace with Program.cs)
   - Move all Application_Start logic to Program.cs
   - Setup middleware pipeline
   - Configure dependency injection

4. **Web.config** (migrate to appsettings.json)
   - Extract appSettings to appsettings.json
   - Remove Web.config or keep minimal for IIS

5. **Views/** (minimal changes expected)
   - May need to update HTML helper namespaces
   - Bootstrap class updates (3.x ? 5.x)
   - jQuery usage updates (1.x ? 3.x)

### Migration Sequence Recommendation

**Order of fixes to minimize errors:**

1. **Update project file** (TargetFramework, packages)
2. **Create Program.cs** (minimal startup)
3. **Create appsettings.json** (migrate config)
4. **Update controller namespaces** (System.Web.Mvc ? Microsoft.AspNetCore.Mvc)
5. **Update action return types** (ActionResult ? IActionResult)
6. **Update configuration access** (ConfigurationManager ? IConfiguration)
7. **Delete obsolete files** (Global.asax, App_Start/*)
8. **Build and fix remaining errors**
9. **Test UI** (Bootstrap/jQuery updates)
10. **Validate functionality**

---

## Risk Management

### High-Risk Changes

| Risk Area | Risk Level | Description | Mitigation Strategy |
|-----------|------------|-------------|---------------------|
| ASP.NET Core Migration | ?? High | 62 binary incompatible APIs in System.Web.Mvc require complete rewrite of controllers, views, and routing | Follow breaking changes catalog; use ASP.NET Core migration guides; test each controller after migration |
| Security Vulnerabilities | ?? High | 4 packages with known CVEs currently deployed | Prioritize package updates; validate no new vulnerabilities introduced; test security-sensitive features |
| Configuration System | ?? Medium | Web.config ? appsettings.json migration may miss settings | Audit all Web.config sections; verify all settings migrated; test configuration-dependent features |
| Bootstrap Upgrade | ?? Medium | Bootstrap 3.0.0 ? 5.3.8 has breaking CSS/JS changes | Review UI after upgrade; test responsive layouts; update custom CSS as needed |
| jQuery Upgrade | ?? Medium | jQuery 1.10.2 ? 3.7.1 may break legacy JavaScript | Test all client-side interactions; check for deprecated jQuery APIs; validate form validation |
| Incompatible Packages | ?? Medium | 5 packages (Microsoft.Data.*) marked incompatible with net10.0 | Replace with compatible versions (5.8.5); test data access functionality |

### Security Vulnerabilities

**Critical Priority - Address During Migration:**

| Package | Current Version | Target Version | CVE/Vulnerability | Remediation |
|---------|----------------|----------------|-------------------|-------------|
| Azure.Storage.Blobs | 12.9.1 | 12.26.0 | Security vulnerability (details in CVE database) | Update to 12.26.0 |
| bootstrap | 3.0.0 | 5.3.8 | Multiple XSS and security issues in v3.x | Update to 5.3.8; review breaking changes |
| jQuery | 1.10.2 | 3.7.1 | Multiple prototype pollution and XSS vulnerabilities | Update to 3.7.1; test all jQuery usage |
| jQuery.Validation | 1.11.1 | 1.21.0 | Outdated, potential security issues | Update to 1.21.0; verify validation still works |

**Post-Migration Validation:**
- Run security scanning tools
- Verify no new vulnerabilities introduced
- Test authentication/authorization flows
- Validate file upload restrictions

### Contingency Plans

**If Build Fails After Framework Update:**
- Review compilation errors systematically
- Apply breaking changes catalog fixes incrementally
- Use breaking change documentation from Microsoft
- Consider System.Web.Adapters package as temporary bridge if needed

**If Package Conflicts Arise:**
- Check package compatibility matrix for .NET 10.0
- Use `dotnet list package --vulnerable` to identify issues
- Use `dotnet list package --deprecated` to find alternatives
- Consult NuGet package documentation for migration paths

**If Runtime Errors Occur:**
- Compare behavior with .NET Framework 4.8 version
- Check for behavioral changes in System.Uri and other APIs
- Review dependency injection configuration
- Validate middleware pipeline order

**If Performance Degrades:**
- Profile application before and after migration
- Check for inefficient LINQ patterns
- Review async/await usage
- Consider .NET 10.0 performance improvements

**Rollback Plan:**
- Single atomic commit allows clean `git revert`
- Original branch (master) remains unchanged
- Can return to .NET Framework 4.8 immediately if critical issues found
- Document any data migration that cannot be rolled back

---

## Testing & Validation Strategy

### Multi-Level Testing Approach

Testing is organized in three progressive levels: per-project, phase-based, and full solution validation.

---

### Level 1: Per-Project Testing (WebApp-Storage-DotNet.csproj)

**When:** After completing all project updates and fixes

**Build Validation:**
- [ ] Run `dotnet restore` - succeeds without errors
- [ ] Run `dotnet build` - succeeds with 0 errors
- [ ] Run `dotnet build` - completes with 0 warnings
- [ ] Run `dotnet list package --vulnerable` - reports 0 vulnerabilities
- [ ] Run `dotnet list package --deprecated` - reports 0 deprecated packages
- [ ] Run `dotnet list package` - verify all package versions correct

**Code Quality Checks:**
- [ ] No `System.Web.Mvc` namespace references remain
- [ ] No `System.Web.HttpApplication` references remain
- [ ] All controllers inherit from `Microsoft.AspNetCore.Mvc.Controller`
- [ ] All action methods return `IActionResult` or derived types
- [ ] Configuration uses `IConfiguration` dependency injection
- [ ] Program.cs exists and properly configured
- [ ] Global.asax.cs deleted
- [ ] App_Start folder removed or migrated

**Package Validation:**
- [ ] Azure.Storage.Blobs version 12.26.0 installed
- [ ] bootstrap version 5.3.8 installed
- [ ] jQuery version 3.7.1 installed
- [ ] jQuery.Validation version 1.21.0 installed
- [ ] No Microsoft.AspNet.* packages remain
- [ ] ASP.NET Core framework reference present

---

### Level 2: Phase Testing

Since this is an all-at-once migration with a single project, phase testing aligns with the atomic upgrade completion.

**Phase 1: Atomic Upgrade Validation**

**After:** All project files updated, packages updated, compilation errors fixed

**Validation Criteria:**

**Technical Validation:**
- [ ] Solution builds successfully
- [ ] All breaking changes addressed
- [ ] No compiler errors
- [ ] No compiler warnings
- [ ] TargetFramework is net10.0

**Smoke Tests:**
- [ ] Application starts without exceptions
- [ ] Home page loads (HTTP 200)
- [ ] Static files serve correctly (CSS, JS, images)
- [ ] No errors in application logs
- [ ] No browser console errors on page load

**Checkpoint Decision:**
- ? **Pass:** Proceed to Phase 2 (Full Validation)
- ? **Fail:** Fix issues before continuing

**Phase 2: Full Validation**

**After:** Phase 1 passes and application runs

See Level 3 (Full Solution Testing) for comprehensive validation.

---

### Level 3: Full Solution Testing

**When:** After all phases complete and application runs

**Comprehensive Functional Testing:**

**Core Application Features:**
- [ ] **Home Page**
  - [ ] Home page loads correctly
  - [ ] Layout renders properly
  - [ ] Navigation works
  - [ ] Static content displays
  
- [ ] **Azure Blob Storage Integration**
  - [ ] Connection to Azure Storage Account succeeds
  - [ ] Container listing displays correctly
  - [ ] Can view container details
  
- [ ] **File Upload**
  - [ ] File upload form displays
  - [ ] Can select files for upload
  - [ ] Upload progress displays (if applicable)
  - [ ] File successfully uploaded to blob storage
  - [ ] Success message displayed
  - [ ] Uploaded file appears in container listing
  
- [ ] **File Download**
  - [ ] Can browse uploaded files
  - [ ] Download link/button works
  - [ ] File downloads successfully
  - [ ] Downloaded file contents match uploaded file
  
- [ ] **File Deletion**
  - [ ] Can select file for deletion
  - [ ] Deletion confirmation works (if applicable)
  - [ ] File successfully deleted from blob storage
  - [ ] File no longer appears in listing
  
- [ ] **Error Handling**
  - [ ] Invalid inputs display appropriate errors
  - [ ] Network errors handled gracefully
  - [ ] 404 pages display correctly
  - [ ] 500 errors display custom error page (production mode)

**UI/Frontend Validation:**

**Bootstrap 5 Updates:**
- [ ] **Responsive Design**
  - [ ] Desktop layout (1920x1080) displays correctly
  - [ ] Tablet layout (768x1024) displays correctly
  - [ ] Mobile layout (375x667) displays correctly
  - [ ] Navigation collapses on mobile
  
- [ ] **Component Rendering**
  - [ ] Buttons render with correct styles
  - [ ] Forms render correctly
  - [ ] Grid layout works
  - [ ] Modals work (if applicable)
  - [ ] Alerts/notifications display correctly
  
- [ ] **Visual Regression**
  - [ ] Compare UI with .NET Framework 4.8 version
  - [ ] No unexpected style changes
  - [ ] Colors, fonts, spacing consistent

**jQuery 3.7.1 Updates:**
- [ ] **Event Handling**
  - [ ] Click events work
  - [ ] Form submit events work
  - [ ] Ajax calls work (if applicable)
  
- [ ] **Form Validation**
  - [ ] Client-side validation triggers
  - [ ] Validation messages display
  - [ ] Invalid form submission blocked
  - [ ] Valid form submission proceeds
  
- [ ] **Browser Console**
  - [ ] No JavaScript errors
  - [ ] No jQuery deprecation warnings
  - [ ] No 404s for script files

**Configuration Testing:**
- [ ] **appsettings.json**
  - [ ] Application reads StorageAccount setting
  - [ ] Application reads StorageKey setting
  - [ ] Connection to Azure succeeds with settings
  
- [ ] **Environment-Specific Configuration**
  - [ ] appsettings.Development.json used in development
  - [ ] Can override settings with environment variables
  - [ ] Connection strings work in different environments

**Security Testing:**

**Vulnerability Verification:**
- [ ] Run `dotnet list package --vulnerable` ? 0 results
- [ ] Azure.Storage.Blobs 12.26.0 has no known CVEs
- [ ] bootstrap 5.3.8 has no known CVEs
- [ ] jQuery 3.7.1 has no known CVEs
- [ ] jQuery.Validation 1.21.0 has no known CVEs

**Security Features:**
- [ ] HTTPS redirection works
- [ ] HSTS headers present (production mode)
- [ ] Authentication works (if applicable)
- [ ] Authorization works (if applicable)
- [ ] Input validation prevents injection attacks
- [ ] File upload validates file types and sizes

**Performance Testing:**

**Baseline Performance:**
- [ ] Home page loads in reasonable time (< 2 seconds)
- [ ] File upload performance acceptable
- [ ] File download performance acceptable
- [ ] No memory leaks during extended usage
- [ ] Application remains responsive under load

**Comparison (if possible):**
- [ ] Compare page load times with .NET Framework 4.8 version
- [ ] Memory usage similar or improved
- [ ] No performance regressions

**Cross-Browser Testing:**
- [ ] **Chrome** (latest) - all features work
- [ ] **Firefox** (latest) - all features work
- [ ] **Edge** (latest) - all features work
- [ ] **Safari** (latest) - all features work (if Mac available)

**Regression Testing:**

**Behavioral Parity:**
- [ ] All features work as before migration
- [ ] No features removed or broken
- [ ] User workflows unchanged
- [ ] Data integrity maintained

**Known Behavioral Changes:**
- [ ] System.Uri validation differences documented
- [ ] Any configuration behavior changes documented
- [ ] Any UI changes from Bootstrap 5 documented

---

### Testing Execution Order

**Recommended sequence:**

1. **Build Validation** (5 minutes)
   - Fastest feedback, catches compilation issues

2. **Smoke Tests** (5 minutes)
   - Verify application starts and basic navigation

3. **Core Functional Tests** (30 minutes)
   - Validate all main features work

4. **UI/Frontend Tests** (20 minutes)
   - Verify Bootstrap and jQuery updates

5. **Security Tests** (10 minutes)
   - Verify vulnerabilities fixed

6. **Performance Tests** (15 minutes)
   - Ensure no regressions

7. **Cross-Browser Tests** (20 minutes)
   - Validate in multiple browsers

**Total estimated testing time: ~2 hours**

---

### Test Documentation

**Document Testing Results:**

Create test report documenting:
- [ ] All tests executed
- [ ] Pass/fail status for each test
- [ ] Any issues discovered
- [ ] Screenshots of key features working
- [ ] Performance metrics captured
- [ ] Browser compatibility results

**Test Report Template:**

```markdown
# .NET 10.0 Migration Test Report

**Date:** [Date]
**Tester:** [Name]
**Environment:** [Dev/Staging/Production]

## Build Validation
- ? Build: Success
- ? Warnings: 0
- ? Vulnerabilities: 0

## Functional Testing
- ? Home page loads
- ? File upload works
- ? File download works
- ? File deletion works

## UI Testing
- ? Bootstrap 5 renders correctly
- ? Responsive design works
- ? jQuery validation works

## Security Testing
- ? All vulnerabilities fixed
- ? No new vulnerabilities introduced

## Performance Testing
- ? Load times acceptable
- ? No performance regressions

## Issues Found
[List any issues]

## Conclusion
[Pass/Fail] - [Reasoning]
```

---

### Success Criteria for Testing

**Testing is complete when:**

1. ? All automated checks pass (build, packages)
2. ? All functional tests pass
3. ? All UI tests pass
4. ? All security tests pass
5. ? No high-priority bugs discovered
6. ? Performance acceptable
7. ? Test report documented

**Ready for production when:**
- All tests pass
- Test report reviewed and approved
- Any discovered issues triaged and addressed or accepted
- Rollback plan documented and tested

---

## Complexity & Effort Assessment

### Per-Project Complexity

| Project | Complexity | LOC Impact | Package Updates | API Issues | Primary Challenge |
|---------|------------|------------|-----------------|------------|-------------------|
| WebApp-Storage-DotNet.csproj | ?? Medium | 67+ / 433 (15.5%) | 16 packages | 67 issues | ASP.NET Framework ? Core migration |

### Detailed Complexity Breakdown

**WebApp-Storage-DotNet.csproj - Medium Complexity**

**Structural Factors:**
- ? Single project (no dependencies to coordinate)
- ? SDK-style project (simpler migration path)
- ? Small codebase (433 LOC)

**Technical Factors:**
- ?? Major framework migration (System.Web ? ASP.NET Core)
- ?? 62 binary incompatible APIs
- ?? 4 security vulnerabilities
- ?? Configuration system overhaul
- ?? Bootstrap/jQuery major version jumps

**Complexity Drivers:**
1. **ASP.NET Core Migration (High):** Controllers, views, routing all need updates
2. **Package Updates (Medium):** 16 packages, including breaking changes
3. **Security Fixes (High Priority):** Must be addressed correctly
4. **UI Library Updates (Medium):** Bootstrap 3?5, jQuery 1?3 may impact UI

**Effort Estimate (Relative):**
- **Framework/Package Updates:** Low (mostly mechanical)
- **Breaking Change Fixes:** Medium (requires understanding ASP.NET Core patterns)
- **Testing & Validation:** Medium (comprehensive functional testing needed)
- **Overall:** Medium complexity, single focused effort

### Phase Complexity Assessment

**Phase 0: Prerequisites**
- Complexity: Low
- Validation of SDK installation, global.json check

**Phase 1: Atomic Upgrade**
- Complexity: Medium-High
- Framework update + package updates + breaking change fixes
- Highest effort phase
- Most technical complexity

**Phase 2: Validation**
- Complexity: Medium
- Functional testing, UI verification
- Requires domain knowledge of application features

### Resource Requirements

**Skills Required:**
- **Essential:**
  - ASP.NET Core MVC expertise
  - Understanding of .NET Framework ? .NET Core migration patterns
  - C# and Razor syntax knowledge
  - Package management (NuGet)
  
- **Helpful:**
  - Azure Blob Storage SDK knowledge
  - Bootstrap 5 familiarity
  - Modern JavaScript/jQuery 3.x experience
  - Security best practices

**Team Capacity:**
- Single developer can complete (no coordination needed)
- Full-time focus recommended during atomic upgrade phase
- Testing may benefit from QA involvement

**Knowledge Requirements:**
- Review ASP.NET Core migration documentation
- Understand breaking changes in Bootstrap 5
- Familiarize with jQuery 3.x changes
- Review Azure.Storage.Blobs 12.x API changes

---

## Source Control Strategy

### Branching Strategy

**Branch Structure:**

```
master (production-ready .NET Framework 4.8)
  ??? upgrade-to-NET10-1 (migration branch) ? CURRENT BRANCH
```

**Branch Details:**
- **Source Branch:** `master`
- **Upgrade Branch:** `upgrade-to-NET10-1` (already created and checked out)
- **Pending Changes:** Already committed before branch creation

**Branch Purpose:**
- Isolate .NET 10.0 migration work from stable master branch
- Allow testing and validation before merging to master
- Enable easy rollback if critical issues discovered
- Provide clear commit history of migration process

---

### Commit Strategy

**All-At-Once Approach - Single Atomic Commit (Recommended)**

Given the single-project, all-at-once migration strategy, use a **single comprehensive commit** for the entire migration.

**Advantages:**
- ? Clean, atomic change
- ? Easy to revert entire migration if needed
- ? Clear "before/after" comparison
- ? Simplified code review
- ? No intermediate broken states in history

**Single Commit Structure:**

```
Commit: Migrate WebApp-Storage-DotNet from .NET Framework 4.8 to .NET 10.0

- Update TargetFramework from net48 to net10.0
- Update 16 NuGet packages (including 4 security fixes)
- Remove 11 framework-included packages
- Add ASP.NET Core framework reference
- Migrate System.Web.Mvc to Microsoft.AspNetCore.Mvc
- Migrate ConfigurationManager to IConfiguration
- Create Program.cs with minimal hosting model
- Remove Global.asax.cs and App_Start configuration
- Migrate Web.config to appsettings.json
- Update all controllers to ASP.NET Core patterns
- Fix 67 breaking changes across 5 files

Fixes:
- Security vulnerabilities in Azure.Storage.Blobs, bootstrap, jQuery, jQuery.Validation
- Binary incompatible APIs (62 System.Web.Mvc APIs)
- Source incompatible APIs (2 configuration APIs)
- Behavioral changes (3 System.Uri APIs)

Tested:
- Build succeeds with 0 errors and 0 warnings
- All functional tests pass
- All security vulnerabilities resolved
- UI renders correctly with Bootstrap 5 and jQuery 3.7

Closes #[issue-number] (if applicable)
```

**When to Commit:**
1. After all project file updates complete
2. After all package updates applied
3. After all code changes made
4. After build succeeds with 0 errors
5. After all tests pass
6. After validation complete

**Alternative: Multiple Checkpoint Commits (If Needed)**

If migration encounters unexpected complexity, use checkpoint commits:

**Commit 1: Project File and Package Updates**
```
feat: Update project to .NET 10.0 target framework and packages

- Update TargetFramework to net10.0
- Update/remove/replace 16 NuGet packages
- Add ASP.NET Core framework reference
- Fix 4 security vulnerabilities

[WIP] Build will fail - breaking changes not yet addressed
```

**Commit 2: Breaking Change Fixes**
```
feat: Migrate ASP.NET Framework code to ASP.NET Core

- Migrate controllers from System.Web.Mvc to Microsoft.AspNetCore.Mvc
- Create Program.cs, remove Global.asax.cs
- Migrate configuration to appsettings.json
- Fix 67 breaking changes across 5 files

Build succeeds, ready for testing
```

**Commit 3: Final Refinements (if needed)**
```
fix: Address test findings and polish migration

- [List specific fixes]
- Update documentation

All tests pass, migration complete
```

---

### Commit Message Format

**Use Conventional Commits format:**

```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types:**
- `feat`: New feature or major change (migration)
- `fix`: Bug fix
- `chore`: Maintenance (package updates)
- `refactor`: Code restructuring
- `test`: Test additions/updates

**Examples:**

```
feat(upgrade): Migrate to .NET 10.0 from .NET Framework 4.8

Complete migration of WebApp-Storage-DotNet project:
- Updated TargetFramework to net10.0
- Updated 16 packages, removed 11 framework-included packages
- Migrated ASP.NET Framework to ASP.NET Core patterns
- Fixed 67 breaking changes

Closes #123
```

---

### Review and Merge Process

**Pull Request Requirements:**

**Before Creating PR:**
- [ ] All commits pushed to upgrade-to-NET10-1 branch
- [ ] Build succeeds on local machine
- [ ] All tests pass
- [ ] Test report created and documented
- [ ] CHANGELOG updated (if applicable)
- [ ] README updated with new .NET version (if applicable)

**PR Description Template:**

```markdown
## Migration: .NET Framework 4.8 ? .NET 10.0

### Summary
This PR migrates the WebApp-Storage-DotNet project from .NET Framework 4.8 to .NET 10.0 LTS.

### Changes
- **Target Framework:** net48 ? net10.0
- **Packages Updated:** 16 (including 4 security fixes)
- **Packages Removed:** 11 (now included in framework)
- **Breaking Changes Fixed:** 67 across 5 files
- **Architecture:** ASP.NET Framework ? ASP.NET Core

### Security Improvements
- ? Azure.Storage.Blobs: 12.9.1 ? 12.26.0 (vulnerability fixed)
- ? bootstrap: 3.0.0 ? 5.3.8 (vulnerability fixed)
- ? jQuery: 1.10.2 ? 3.7.1 (vulnerability fixed)
- ? jQuery.Validation: 1.11.1 ? 1.21.0 (vulnerability fixed)

### Testing
- [x] Build succeeds with 0 errors, 0 warnings
- [x] All functional tests pass
- [x] UI validated in Chrome, Firefox, Edge
- [x] Security scan shows 0 vulnerabilities
- [x] Performance acceptable

### Documentation
- Test report: [Link to test results]
- Migration notes: See MIGRATION.md (if created)

### Checklist
- [x] Code follows ASP.NET Core best practices
- [x] All tests pass
- [x] No security vulnerabilities
- [x] Documentation updated
- [x] Ready for review

### Rollback Plan
Single atomic commit allows clean revert if issues discovered in production.

### Reviewer Notes
Focus areas:
- Configuration migration (Web.config ? appsettings.json)
- Controller patterns (System.Web.Mvc ? Microsoft.AspNetCore.Mvc)
- Security: Verify all vulnerabilities addressed
```

**PR Review Checklist:**

**Code Quality:**
- [ ] Follows ASP.NET Core conventions
- [ ] No System.Web.* references remain
- [ ] Dependency injection used correctly
- [ ] Configuration properly migrated
- [ ] Error handling appropriate

**Functionality:**
- [ ] All features work as expected
- [ ] No regressions introduced
- [ ] Performance acceptable

**Security:**
- [ ] All vulnerabilities fixed
- [ ] No new vulnerabilities introduced
- [ ] Secure coding practices followed

**Testing:**
- [ ] Test coverage adequate
- [ ] Tests pass
- [ ] Test report reviewed

**Documentation:**
- [ ] Code comments updated
- [ ] README updated
- [ ] Migration notes clear

**Merge Criteria:**

Merge to master when:
1. ? All PR checks pass
2. ? At least one approval from code reviewer
3. ? All tests pass in CI/CD (if configured)
4. ? Security scan passes
5. ? No unresolved conversations
6. ? Deployment plan ready

---

### Merge Strategy

**Recommended: Squash and Merge (if multiple commits)**

If using multiple checkpoint commits during migration, **squash and merge** to master:

**Advantages:**
- Clean master history (single commit for entire migration)
- Easier to revert if needed
- Clear "before/after" comparison
- No WIP commits in master history

**Example squashed commit:**
```
Migrate WebApp-Storage-DotNet from .NET Framework 4.8 to .NET 10.0 (#PR-number)

Complete migration including:
- Updated TargetFramework to net10.0
- Updated 16 packages (4 security fixes)
- Migrated ASP.NET Framework to ASP.NET Core
- Fixed 67 breaking changes

All tests pass, ready for production.
```

**Alternative: Merge Commit (if single atomic commit)**

If already using single atomic commit strategy, use **merge commit**:
- Preserves upgrade branch reference
- Shows when migration was merged
- Maintains clear separation in git history

---

### Post-Merge Actions

**After merging to master:**

1. **Tag the Release:**
```bash
git tag -a v2.0.0-net10.0 -m "Migrated to .NET 10.0"
git push origin v2.0.0-net10.0
```

2. **Update Documentation:**
- [ ] Update README.md with .NET 10.0 requirements
- [ ] Update deployment documentation
- [ ] Update developer setup instructions

3. **Communicate Changes:**
- [ ] Notify team of migration completion
- [ ] Share test results and any behavioral changes
- [ ] Update project tracking (close issues, update project board)

4. **Clean Up:**
- [ ] Delete upgrade-to-NET10-1 branch (optional, after successful deployment)
```bash
git branch -d upgrade-to-NET10-1
git push origin --delete upgrade-to-NET10-1
```

5. **Monitor Production:**
- [ ] Watch for errors in logs
- [ ] Monitor performance metrics
- [ ] Verify no unexpected behavior

---

### Rollback Procedure

**If critical issues discovered after merge:**

**Option 1: Revert the Merge Commit**
```bash
# Identify the merge commit SHA
git log --oneline

# Revert the merge
git revert -m 1 <merge-commit-sha>

# Push revert
git push origin master
```

**Option 2: Reset to Previous Commit (if not yet deployed)**
```bash
# Find the commit before migration
git log --oneline

# Reset to that commit
git reset --hard <commit-before-migration>

# Force push (CAUTION: only if others haven't pulled)
git push --force origin master
```

**Option 3: Hotfix on Master**
If issue is minor and fixable quickly:
```bash
# Create hotfix branch from master
git checkout master
git checkout -b hotfix/fix-migration-issue

# Make fixes
# Commit and push

# Create PR for hotfix
```

---

### Git Best Practices for Migration

**Do:**
- ? Create descriptive commit messages
- ? Commit working, buildable code
- ? Test before committing
- ? Use atomic commits (one logical change per commit)
- ? Tag releases

**Don't:**
- ? Commit broken code to master
- ? Mix unrelated changes in same commit
- ? Force push to shared branches
- ? Delete branches before confirming deployment success

---

## Success Criteria

The migration from .NET Framework 4.8 to .NET 10.0 is considered **complete and successful** when all criteria below are met.

---

### Technical Criteria

**Framework Migration:**
- [x] Project TargetFramework updated from net48 to net10.0
- [ ] .NET 10.0 SDK verified as installed
- [ ] Project builds successfully with .NET 10.0 SDK
- [ ] No .NET Framework dependencies remain

**Package Management:**
- [ ] All 16 package updates applied successfully:
  - [ ] Azure.Storage.Blobs upgraded to 12.26.0
  - [ ] bootstrap upgraded to 5.3.8
  - [ ] jQuery upgraded to 3.7.1
  - [ ] jQuery.Validation upgraded to 1.21.0
  - [ ] Microsoft.Bcl.AsyncInterfaces upgraded to 10.0.1
  - [ ] Newtonsoft.Json upgraded to 13.0.4
  - [ ] System.Diagnostics.DiagnosticSource upgraded to 10.0.1
  - [ ] System.Memory.Data upgraded to 10.0.1
  - [ ] System.Runtime.CompilerServices.Unsafe upgraded to 6.1.2
  - [ ] System.Text.Encodings.Web upgraded to 10.0.1
  - [ ] System.Text.Json upgraded to 10.0.1
  - [ ] Microsoft.Data.Edm upgraded to 5.8.5
  - [ ] Microsoft.Data.OData upgraded to 5.8.5
  - [ ] Microsoft.Data.Services.Client upgraded to 5.8.5
  - [ ] System.Spatial upgraded to 5.8.5
  - [ ] Antlr replaced with Antlr4 4.6.6 (if applicable)

- [ ] All 11 framework-included packages removed:
  - [ ] Microsoft.AspNet.Mvc removed
  - [ ] Microsoft.AspNet.Razor removed
  - [ ] Microsoft.AspNet.WebPages removed
  - [ ] Microsoft.CodeDom.Providers.DotNetCompilerPlatform removed
  - [ ] Microsoft.Net.Compilers removed
  - [ ] Microsoft.Web.Infrastructure removed
  - [ ] System.Buffers removed
  - [ ] System.Memory removed
  - [ ] System.Numerics.Vectors removed
  - [ ] System.Threading.Tasks.Extensions removed
  - [ ] System.ValueTuple removed

- [ ] Microsoft.jQuery.Unobtrusive.Validation removed (deprecated)
- [ ] ASP.NET Core framework reference added
- [ ] `dotnet list package --vulnerable` returns 0 vulnerabilities
- [ ] `dotnet list package --deprecated` returns 0 deprecated packages
- [ ] No package dependency conflicts

**Build Quality:**
- [ ] `dotnet restore` succeeds without errors
- [ ] `dotnet build` succeeds with **0 errors**
- [ ] `dotnet build` completes with **0 warnings**
- [ ] Solution builds in both Debug and Release configurations
- [ ] All projects compile successfully

**Breaking Changes Addressed:**
- [ ] All 62 binary incompatible APIs fixed:
  - [ ] All controllers migrated to Microsoft.AspNetCore.Mvc
  - [ ] All action methods return IActionResult
  - [ ] All ViewData usage updated
  - [ ] All HTTP verb attributes updated
  - [ ] All RedirectToAction calls updated
  - [ ] UrlParameter.Optional patterns replaced

- [ ] All 2 source incompatible APIs fixed:
  - [ ] ConfigurationManager usage replaced with IConfiguration
  - [ ] Web.config migrated to appsettings.json

- [ ] All 3 behavioral change APIs addressed:
  - [ ] System.Uri usage validated and tested

**Code Structure:**
- [ ] Program.cs created with minimal hosting model
- [ ] Global.asax.cs deleted
- [ ] App_Start folder removed or migrated
- [ ] appsettings.json created with all configuration
- [ ] appsettings.Development.json created (if needed)
- [ ] No System.Web.* namespace references remain
- [ ] All using statements updated to ASP.NET Core

---

### Quality Criteria

**Code Quality:**
- [ ] Code follows ASP.NET Core conventions and best practices
- [ ] Dependency injection used correctly for configuration and services
- [ ] Middleware pipeline properly configured
- [ ] Error handling implemented appropriately
- [ ] Logging configured and working
- [ ] Code is maintainable and follows project standards

**Test Coverage:**
- [ ] All existing tests updated for ASP.NET Core (if tests exist)
- [ ] All tests pass
- [ ] Test coverage maintained or improved
- [ ] New tests added for migration-specific functionality (optional)

**Documentation:**
- [ ] README.md updated with .NET 10.0 requirements
- [ ] Developer setup instructions updated
- [ ] Deployment documentation updated (if applicable)
- [ ] Migration notes documented (breaking changes, behavioral changes)
- [ ] Configuration changes documented

**Security:**
- [ ] **All 4 security vulnerabilities resolved:**
  - [ ] Azure.Storage.Blobs CVE fixed
  - [ ] bootstrap vulnerabilities fixed
  - [ ] jQuery vulnerabilities fixed
  - [ ] jQuery.Validation vulnerabilities fixed
- [ ] No new security vulnerabilities introduced
- [ ] Security best practices followed
- [ ] Sensitive data not exposed in configuration
- [ ] HTTPS enforced
- [ ] Input validation maintained or improved

---

### Process Criteria

**All-At-Once Strategy Followed:**
- [ ] All project file updates completed simultaneously
- [ ] All package updates applied in single operation
- [ ] All breaking changes addressed together
- [ ] Single comprehensive build validates entire migration
- [ ] No intermediate partial states

**Source Control:**
- [ ] All changes committed to upgrade-to-NET10-1 branch
- [ ] Commit messages clear and descriptive
- [ ] Single atomic commit created (or logical checkpoint commits)
- [ ] Pull request created with comprehensive description
- [ ] Code review completed and approved
- [ ] All PR checks pass

**Testing:**
- [ ] Build validation completed and passed
- [ ] Smoke tests completed and passed
- [ ] Functional tests completed and passed
- [ ] UI/Frontend tests completed and passed
- [ ] Security tests completed and passed
- [ ] Performance tests completed (no regressions)
- [ ] Cross-browser tests completed
- [ ] Test report documented

---

### Functional Criteria

**Application Functionality:**
- [ ] Application starts successfully without exceptions
- [ ] Home page loads correctly
- [ ] Azure Blob Storage connection works
- [ ] Container listing functions correctly
- [ ] File upload works correctly
- [ ] File download works correctly
- [ ] File deletion works correctly
- [ ] All navigation works
- [ ] All forms submit correctly
- [ ] Error handling works appropriately
- [ ] Error pages display correctly

**UI/UX:**
- [ ] Bootstrap 5 styles render correctly
- [ ] Responsive design works (desktop, tablet, mobile)
- [ ] All buttons and controls render correctly
- [ ] jQuery interactions work correctly
- [ ] Form validation works (client-side and server-side)
- [ ] No visual regressions compared to .NET Framework 4.8 version
- [ ] No browser console errors
- [ ] Static files (CSS, JS, images) load correctly

**Configuration:**
- [ ] Application reads all settings from appsettings.json
- [ ] Environment-specific configuration works (Development, Production)
- [ ] Connection strings work correctly
- [ ] Azure Storage configuration works

**Performance:**
- [ ] Application performance meets expectations
- [ ] Page load times acceptable (no significant degradation)
- [ ] File operations (upload/download) perform well
- [ ] No memory leaks detected
- [ ] Application remains responsive under normal load

---

### Deployment Readiness Criteria

**Pre-Deployment:**
- [ ] All success criteria above met
- [ ] Test report reviewed and approved
- [ ] Deployment plan documented
- [ ] Rollback plan documented and tested
- [ ] Team trained on any new patterns or changes
- [ ] Monitoring and logging configured
- [ ] Performance baselines established

**Production Validation:**
- [ ] Application deploys successfully to production environment
- [ ] Production smoke tests pass
- [ ] No errors in production logs
- [ ] Performance metrics within acceptable range
- [ ] User acceptance testing passed (if applicable)

---

### Sign-Off Checklist

**Development Team:**
- [ ] Technical criteria met
- [ ] Code quality standards met
- [ ] Documentation complete

**QA Team:**
- [ ] All tests passed
- [ ] Test report approved
- [ ] No blocking issues

**Security Team (if applicable):**
- [ ] All vulnerabilities addressed
- [ ] Security scan passed
- [ ] No new security concerns

**Product Owner (if applicable):**
- [ ] Functional criteria met
- [ ] User acceptance criteria met
- [ ] Ready for production

---

### Definition of Done

**The .NET 10.0 migration is DONE when:**

1. ? **All technical criteria met** - Project builds successfully on .NET 10.0 with all packages updated
2. ? **All quality criteria met** - Code quality maintained, security vulnerabilities fixed, documentation updated
3. ? **All process criteria met** - All-at-once strategy followed, proper source control, testing completed
4. ? **All functional criteria met** - Application works correctly, no regressions, performance acceptable
5. ? **All stakeholders sign off** - Development, QA, Security, and Product teams approve
6. ? **Deployed to production** - Application running successfully in production environment
7. ? **Post-deployment validation complete** - Production smoke tests pass, monitoring confirms stability

---

### Success Metrics

**Quantitative Metrics:**
- Build errors: **0**
- Build warnings: **0**
- Security vulnerabilities: **0**
- Deprecated packages: **0**
- Test pass rate: **100%**
- Code coverage: **Maintained or improved**
- Performance: **No degradation >10%**

**Qualitative Metrics:**
- Code quality: **Meets or exceeds standards**
- User experience: **Unchanged or improved**
- Team confidence: **High**
- Documentation quality: **Complete and clear**

---

### Final Validation

Before declaring migration complete, verify:

```bash
# Technical validation
dotnet --version                          # Verify .NET 10.0 SDK
dotnet restore                            # Verify restore succeeds
dotnet build                              # Verify build succeeds (0 errors, 0 warnings)
dotnet list package --vulnerable          # Verify 0 vulnerabilities
dotnet list package --deprecated          # Verify 0 deprecated

# Run application
dotnet run                                # Verify app starts

# Test in browser
# - Open http://localhost:5000 (or configured port)
# - Test all functionality
# - Check browser console (0 errors)

# Security scan
dotnet list package --vulnerable          # Final vulnerability check

# Git status
git status                                # Verify clean state or ready to commit
git log --oneline -5                      # Verify commit history
```

**If all checks pass: Migration is SUCCESSFUL ?**
