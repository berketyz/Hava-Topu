# Test Engineering Audit Report

> **Date**: 2026-02-02
> **Auditor**: @test-engineer
> **Status**: 🔴 CRITICAL (0% Coverage)

## Executive Summary
The project `Hava Topu` currently lacks any automated testing infrastructure. Both Backend (.NET) and Frontend (React) rely entirely on manual verification. This poses high risks for regressions, especially in the `BbrScraperService` which depends on external HTML structures.

## 1. Discovery & Gaps

### Backend (`hava-topu.API`)
- **Status**: No Test Project.
- **Framework**: ASP.NET Core 8.0/10.0 (Implied).
- **Critical Risk**: `BbrScraperService.cs` contains complex regex and XPath logic without safeguards.
- **Missing**: xUnit/NUnit, Moq, Testcontainers.

### Frontend (`hava-topu.UI`)
- **Status**: No Test Scripts.
- **Framework**: Vite + React.
- **Critical Risk**: UI components (`Grid`, `Dashboard`) have no rendering tests.
- **Missing**: Vitest, React Testing Library, Playwright.

## 2. Action Plan (Prioritized)

### Phase 1: Infrastructure Setup (The Foundation)
1.  **Backend**: Create `hava-topu.Tests` (xUnit) project and link to Solution.
2.  **Frontend**: Install `vitest`, `jsdom`, `@testing-library/react`.
3.  **CI**: Add basic GitHub Actions workflow to run tests on PR.

### Phase 2: Critical Logic Lockdown (Backend)
1.  **Scraper Tests**:
    -   *Strategy*: Save a sample HTML file (e.g., `NBA_2026_standings.html`) as a resource.
    -   *Test*: Mock `HttpClient` to return this file. Verify `TeamStandings` are parsed correctly.
    -   *Benefit*: Protects against logic bugs without hitting the real site.

2.  **Service Tests**:
    -   `AnalysisService`: Test mathematical calculations (averages, predictions) in isolation.

### Phase 3: User Flow Protection (Frontend)
1.  **Smoke Tests**: Verify `App.tsx` renders without crashing.
2.  **Component Tests**: Verify Data Grid displays data when provided with mock JSON.

## 3. Recommended Tech Stack
| Scope | Tool | Reason |
|-------|------|--------|
| **Backend Unit** | **xUnit** + **FluentAssertions** | Standard, readable assertions. |
| **Backend Mock** | **Moq** | Mature, widely used for mocking dependencies. |
| **Frontend Unit** | **Vitest** | Native Vite support, faster than Jest. |
| **Frontend DOM** | **Testing Library** | Tests behavior, not implementation (Audit Rule #1). |
| **E2E (Later)** | **Playwright** | Reliable cross-browser testing. |

## 4. Immediate Checklist
- [ ] Initialize `hava-topu.Tests` project.
- [ ] Configure `vitest` in `hava-topu.UI`.
- [ ] Create `ScraperServiceTests.cs` with one "Happy Path" test.
- [ ] Create `App.test.tsx` smoke test.
