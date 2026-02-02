# 🏺 Code Archaeology Report: Hava Topu

> **Date**: 2026-02-02
> **Excavator**: @code-archaeologist
> **Status**: Brownfield (Functional but fragile)

## 🗺️ Expedition Summary
The codebase is a classic "Rapid Prototype" turned production system. It works, but relies on brittle patterns (manual aggregations, regex parsing) that will become maintenance nightmares as the project scales.

---

## 🏛️ Artifact Analysis

### 1. `AnalysisService.cs`: The "Wall of Variables"
*   **Location**: Backend Service
*   **Age**: Recent (Looks like generated or hurried imperative code)
*   **Smell**: **Massive Variable Declarations**
    *   *Observation*: Lines 158-159 declare ~20 double variables in a single line (`sumMp=0, sumPts=0...`).
    *   *Risk*: Extremely error-prone. One typo in `sumFgm += g.Fga` ruins data integrity.
    *   *Refactor*: Use a helper class `StatAccumulator` or `AutoMapper` with aggregation logic.
*   **Smell**: **Direct SQL Truncation**
    *   *Observation*: `TRUNCATE TABLE ...` calls.
    *   *Risk*: Wipes history. If the calculation crashes halfway, the DB is left empty.
    *   *Refactor*: Use a transaction or a "Swap Table" strategy.

### 2. `BbrScraperService.cs`: The "Chatty Miner"
*   **Location**: Backend Service
*   **Risk Factors**:
    *   **Primitive Observability**: Uses `Console.WriteLine` everywhere. In Docker/Production, these logs are hard to filter/search.
    *   **Fragile Parsing**: Mixes XPath (`//div`) with Regex (`Regex.Match`) to parse HTML. If B-R changes a class name, this breaks.
    *   **Rate Limiting**: Uses `Task.Delay(3000)` inside loops. Simple, but blocks the thread.

### 3. `api.js`: The "Hardcoded Map"
*   **Location**: Frontend
*   **Smell**: Hardcoded Fallback
    *   `http://localhost:5095/api`.
    *   *Risk*: If port changes, frontend breaks.
    *   *Refactor*: Strict `.env` usage. Fail fast if `VITE_API_URL` is missing.

---

## ⚠️ "Incorrectly Written" List (Bugs & Smells)

| Severity | File | Issue | Recommendation |
|:---:|:---|:---|:---|
| 🔴 **High** | `AnalysisService.cs` | Variable spaghetti (Lines 158-204) | Create `StatAggregator` class. |
| 🔴 **High** | `AnalysisService.cs` | `ConvertMpToDouble` manual parsing | Use `TimeSpan.ParseExact`. |
| 🟠 **Med** | `BbrScraperService.cs` | `Console.WriteLine` logging | Inject `ILogger<BbrScraperService>`. |
| 🟠 **Med** | `api.js` | Hardcoded localhost port | Remove fallback, force ENV var. |
| 🟡 **Low** | Global | Missing Unit Tests | See `TEST_AUDIT.md`. |

---

## 🛠️ Refactoring Plan (The "Strangler Fig")

1.  **Logging Modernization** (Low Effort, High Value):
    *   Replace `Console.WriteLine` with `_logger.LogInformation()`.

2.  **Logic Encapsulation**:
    *   Move the 50-line loop in `AnalysisService` into a specialized `PerformanceCalculator` class.
    *   *Why?* To make it testable (Unit Tests cannot easily test a 200-line method).

3.  **Resilient Scraping**:
    *   Move Regex logic to a `Parsers` folder.
    *   Add "Golden Master" HTML files to test parsing logic offline.

---
*Signed, Code Archaeologist*
