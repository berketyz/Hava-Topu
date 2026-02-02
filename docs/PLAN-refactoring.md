# Refactoring Plan: Code Archaeology Improvements

> **Goal**: Modernize legacy patterns identified in `ARCHAEOLOGY_REPORT.md` to improve maintainability and reliability.

## User Review Required
> [!NOTE]
> This plan addresses the "Incorrectly Written" list. It does **not** yet include the full Test Suite setup from `TEST_AUDIT.md`, as that is a separate infrastructure task.

## Proposed Changes

### 1. Robust Analysis Service
**Files**: `hava-topu.API/Services/AnalysisService.cs`
- **[NEW]** `StatAggregator` class: Encapsulate the ~20 variables used for summing stats.
    - *Benefit*: Eliminates the "variable spaghetti".
- **[MODIFY]** `CalculatePlayerPerformancesAsync`:
    - Use `StatAggregator`.
    - Wrap `TRUNCATE` and `INSERT` operations in a `IDbContextTransaction`.
    - *Benefit*: Prevents data loss if calculation fails.

### 2. Modern Logging
**Files**: `hava-topu.API/Services/BbrScraperService.cs`
- **[MODIFY]** Inject `ILogger<BbrScraperService>`.
- **[MODIFY]** Replace all `Console.WriteLine` with `_logger.LogInformation` / `LogError`.
    - *Benefit*: Structured logs, better observability in Docker/PROD.

### 3. Frontend Configuration
**Files**: `hava-topu.UI/src/api.js`
- **[MODIFY]** Remove hardcoded localhost fallback.
- **[MODIFY]** strict check for `VITE_API_URL` to prevent silent failures.

## Verification Plan

### Automated
- Compile Backend: `dotnet build`
- Compile Frontend: `npm run build`

### Manual
- Run `dotnet run` and verify logs appear in console (structured).
- Trigger "Hesapla" (Calculate) button in UI and verify `AnalysisService` completes without error.
