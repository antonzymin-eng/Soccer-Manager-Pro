# UI Mockups — System XI (design reference)

**Created:** July 25, 2026
**Last Updated:** December 25, 2026 (three career screens added for owner review)
**Status:** DESIGN REFERENCE (non-normative)
**Related spec:** UI / Client Framework **#38** (`docs/specs/ui-client-framework/`, APPROVED July 22, 2026)

---

## 1. What this is

A self-contained set of static **HTML/CSS/JS visual mockups** for the manager-facing client:
a design-system page plus one page per management screen. They were authored outside the repo
and are landed here as the visual reference the Wave-7 screen specs and the eventual client
implementation design against.

**They are a reference, not a deliverable.** Specifically:

- **Not shipped client code.** #38 §1.3 pins the UGUI rendering binding as Unity-host-gated and
  out of the framework slice; nothing here is wired to a real view model, and none of it is on a
  build path.
- **Not determinism-relevant.** No file here is read by the sim, enters a snapshot, or feeds a
  digest. Same contract class as the `src/match-viewer/` HTML replay output and the Stage-0
  tactic-file text grammar: a presentation artifact, never a pinned wire format.
- **Not a spec.** Where a mockup and an APPROVED spec disagree, the spec wins. Screen behaviour
  is owned by the Wave-7 screen specs (#38 §7.1), each gated on its own data spec.

## 2. Inventory

### Foundations

| File | Contents |
|------|----------|
| `System XI - Design System.html` | The design-system page: philosophy, color, typography, spacing/radii, buttons, inputs, tabs/chips, data tables, cards/modals, stat tiles, attribute displays, formation pitch, match-day HUD |
| `Desktop Guardrails.html` | Desktop layout/resolution guardrails (density tiers, 1920×1080 reference stage) |
| `Command Palette.html` | Global command-palette / navigation pattern |

### Screens

| File | Screen | Nearest data spec |
|------|--------|-------------------|
| `Main Menu.html` | Main menu, with Options and Exit game | #38 UI / Client Framework |
| `New Career.html` | Club choice (draft, December 25, 2026) | #30 Season & Competition Loop |
| `Career Home.html` | Career home with table and results (draft, December 25, 2026) | #30 Season & Competition Loop |
| `Fixtures.html` | Fixtures, results and match detail (draft, December 25, 2026) | #30 Season & Competition Loop, #37 Match Analytics & Statistics |
| `Squad Screen.html` | Squad list / player detail | #27 Squad / Player Data Layer |
| `Tactics.html` | Tactics & formation | #21 Tactical Instructions, #26 Tactical Presets |
| `Training Screen.html` | Training | #29 Training System |
| `Scouting Screen.html` | Scouting | #32 Scouting & Player Knowledge |
| `Transfers.html` | Transfers & contracts | #31 Transfers, Contracts & Negotiation |
| `Club.html` | Club overview | #40 Club Finances & Economy |
| `Club Finances.html` | Finances | #40 Club Finances & Economy |
| `Club Staff.html` | Staff & backroom | #34 Staff & Backroom |
| `Club Board Room.html` | Board / expectations | #40 (board), #33 (dynamics) |
| `Club History.html` | Club history / records | #37 Match Analytics & Statistics |
| `World.html` | World / competitions | #43 Competition Structure, #30 Season & Competition Loop |

The spec column names the data spec a screen would bind to; it is a routing aid for whoever writes
the Wave-7 screen spec, **not** a claim that any binding exists today.

### Assets (`assets/`)

`tokens.css` (design tokens) · `components.css` · `dataviz.css` · `styleguide.css` · `example.css` ·
`squad.css` · `scouting.css` · `training.css` · `career.css` — stylesheets;
`app.js` (direction switcher + section nav) · `squad.js` · `squad-views.js` · `career.js` · `options.js` — page scripts;
`career-data.js` — generated league used by the three career screens;
`tweaks-panel.jsx`, `squad-tweaks.jsx`, `scouting-tweaks.jsx`, `training-tweaks.jsx` — in-page
tweak panels used while iterating on the mockups.

`screenshots/squad-check.png` — a reference capture of the squad screen.

## 3. Viewing them

Open any `.html` file directly in a browser, or serve the folder:

```
python3 -m http.server 8000 --directory docs/design/ui-mockups
```

Notes:

- The pages fetch **Google Fonts over the network**. The historical comparison pages still request Barlow / Barlow Condensed, while the shared `tokens.css` now requests **IBM Plex Sans Condensed** for the proposed AP-02 display role alongside IBM Plex Sans and JetBrains Mono. Offline the mockups still fall back to system fonts and remain reference-only; shipping font packaging is AP-03/G2 work.
- The design system carries **two visual directions** — `stadium` (broadcast graphics) and
  `touchline` (analyst tool) — switched by the `data-direction` attribute on `<html>` and
  persisted in `localStorage`. **`touchline` is the chosen direction** (decided July 25, 2026); see
  §4. `stadium` is retained in `tokens.css` as the rejected alternative and stays reachable through
  the switcher, so the comparison that informed the decision is not lost.
- Screen pages render onto a fixed **1920×1080 stage** scaled to the viewport, matching the
  desktop guardrails.
- All data shown is **hardcoded mock data** (players, fees, dates). It is illustrative only and
  is not sourced from any save. The three career screens are the one exception to "hardcoded": their
  clubs, players and fixtures were generated by `LeagueBootstrap`, and their scores by the quick-sim.
  Their dates, scorers, match statistics and suspension are invented.
- On Career Home and Fixtures, "Show what needs new work" outlines the parts the game has no data for yet.
- The career screens need their scripts, so open them in a browser; the desktop app's file preview blocks scripts.
- The fixed stage does not show how a screen behaves at 200% text size. The client build still has to meet that.

## 4. Chosen visual direction — `touchline`

**Decided July 25, 2026.** The client is built as an **analyst tool**, not broadcast graphics.

What this pins:
- `touchline` is the default everywhere. Every page already carried
  `<html data-direction="touchline">`, but `assets/app.js` overrode it on load with a hardcoded
  `"stadium"` default — so the pages actually *rendered* stadium unless you clicked the switcher.
  The mockups did not show the direction they claimed. Fixed: `app.js` now defaults to `touchline`.
- The `touchline` token block in `tokens.css` is the source the eventual client's theme derives from.
- `stadium` is **not deleted**. It stays in `tokens.css` behind the switcher as the rejected
  alternative — cheap to keep, and it documents what was compared.

What this does **not** pin: any of these values as final. The tokens are a starting point for the
rendering work, not an approved constant catalogue — nothing here is `[GT]`-tagged or loaded by the
sim (see §1).

### 4.1 AP-02 typography correction — proposed with G1

AP-03's rights/script audit found that the inherited Barlow Condensed display candidate does not provide the required Ukrainian/Cyrillic coverage. The AP-02 branch therefore adds a `touchline`-specific `--font-display` override to **IBM Plex Sans Condensed**, preserving the root/stadium Barlow Condensed value for the historical comparison while giving the chosen direction a viable Cyrillic path. This does not change the `touchline` direction and does not adopt a runtime font binary; AP-03 still owns exact version/license/glyph/offline-package proof before G2 can close.

Barlow Condensed remains part of the historical July 25 comparison record rather than being rewritten out of history.

## 5. Version History

| Version | Date | Change |
|---------|------|--------|
| 1.0 | July 25, 2026 | Initial landing: design system + 11 screen mockups + shared assets, imported as the #38 visual reference. |
| 1.1 | July 25, 2026 | Visual direction chosen: `touchline` (§5). `app.js` default corrected from `stadium` — the pages had been rendering a direction their own markup did not declare. |
| 1.2 | September 6, 2026 | AP-02 proposed typography correction: `touchline` retained; shared display token changes from Barlow Condensed to IBM Plex Sans Condensed because AP-03 identified the inherited face as unsuitable for required Ukrainian/Cyrillic coverage. Runtime font adoption remains G2-gated. |
| 1.3 | December 25, 2026 | Added draft New Career, Career Home and Fixtures mockups after the owner's PM-2 play test. Added Options and Exit game dialogs, also on the Main Menu, and listed that page here. |
