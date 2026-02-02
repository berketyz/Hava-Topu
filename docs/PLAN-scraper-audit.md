# Plan: Scraper Audit & Verification

> **Status**: Proposed
> **Task**: Verify `BbrScraperService` functionality against current Basketball-Reference structure (2025-26 Season).

## 1. Context Analysis
 The `BbrScraperService.cs` scrapes data from **Basketball-Reference.com**.
- **Libraries**: HtmlAgilityPack.
- **Method**: Direct HTTP GET + XPath parsing.
- **Key Logic**: Removes HTML comments (`<!--`, `-->`) to expose hidden tables.

## 2. Target Endpoints
| Data Type | URL Pattern | Critical DOM IDs |
|-----------|-------------|-------------------|
| **Standings** | `/leagues/NBA_{year}_standings.html` | `confs_standings_E`, `confs_standings_W` |
| **Schedule** | `/leagues/NBA_{year}_games-{month}.html` | `schedule`, `box_score_text` links |
| **Box Scores** | `/boxscores/{date}{HomeTeam}.html` | `line_score`, `four_factors`, `box-{team}-game-basic` |
| **Player Bio** | `/players/{a}/{id}.html` | `meta` div, `data-birth` |

## 3. Potential Failure Points (Risks)
1.  **Anti-Bot Protection**: Cloudflare might block the simple C# `HttpClient` User-Agent.
2.  **DOM Changes**: IDs like `confs_standings_E` might have been renamed or moved.
3.  **Data Format**: Date formats in filenames or table columns might have shifted.
4.  **"Comment Hiding"**: If B-R stopped hiding tables in comments, the logic is fine, but if they moved to Shadow DOM or strict JS fetching, this scraper will fail.

## 4. Implementation Tasks (Execution)

### Phase 1: Connectivity Test <!-- id: 1 -->
- [ ] Create a small console test or run a unit test to fetch `https://www.basketball-reference.com/leagues/NBA_2026_standings.html`.
- [ ] Verify response code is 200 (not 403 Forbidden).

### Phase 2: DOM Structure Verification (Dry Run) <!-- id: 2 -->
- [ ] Download raw HTML of the Standings page.
- [ ] manual grep/search for `id="confs_standings_E"`.
- [ ] Verify if the table is inside `<!--` `-->` comments.

### Phase 3: Box Score Logic Audit <!-- id: 3 -->
- [ ] Verify a recent Oct/Nov 2025 game URL.
- [ ] Check if `box-{team}-game-basic` IDs still exist (e.g., `box-LAL-game-basic`).

### Phase 4: Code Update (If Needed) <!-- id: 4 -->
- [ ] Update `BbrScraperService.cs` Headers (ensure User-Agent is latest).
- [ ] Adjust XPath selectors if DOM verification failed.

## 5. Verification
- Run `FetchHtmlWithRetryAsync` locally.
- Inspect Database for new `TeamStanding` or `GameCurrent` entries.

---
**Agent**: `backend-specialist`
