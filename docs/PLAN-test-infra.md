# Implementation Plan: Test Infrastructure Setup

> **Goal**: Establish the "safety net". Create automated testing environments for both Backend (.NET) and Frontend (React/Vite).

## User Review Required
> [!NOTE]
> This Setup impacts project configuration files (`.csproj`, `package.json`, `vite.config.js`). It does not change application logic.

## Proposed Changes

### 1. Backend Infrastructure (`hava-topu.Tests`)
- **[NEW] Project**: Create `hava-topu.Tests` (xUnit).
- **[MODIFY] Solution**: Add `hava-topu.Tests` to the solution.
- **[NEW] Dependencies**:
    - `Moq` (Mocking)
    - `FluentAssertions` (Readable Assertions)
    - `Microsoft.AspNetCore.Mvc.Testing` (Integration Tests)
- **[NEW] Files**:
    - `UnitTests/CanaryTest.cs` (Simple connectivity check).
    - `IntegrationTests/HealthCheck.cs`.

### 2. Frontend Infrastructure (`hava-topu.UI`)
- **[MODIFY] `package.json`**:
    - Add `vitest`, `jsdom`, `@testing-library/react`.
    - Add script: `"test": "vitest"`.
- **[MODIFY] `vite.config.js`**:
    - Configure `test` environment to `jsdom`.
- **[NEW] Files**:
    - `src/setupTests.js` (Global test setup).
    - `src/App.test.jsx` (Smoke test).

## Verification Plan

### Backend
- Run `dotnet test` from root.
- Expect: 1 Passed (Canary).

### Frontend
- Run `npm run test` in `hava-topu.UI`.
- Expect: 1 Passed (App Smoke).
