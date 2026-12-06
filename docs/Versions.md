# Peak versions

Name new versioned build folders `Peak-<version>` (for example, `Peak-1.0.3`). Record Microsoft Store availability here instead of adding issue names to build folders.

Development and Microsoft Store versions advance independently. The development version is in the app project; the Store upload version is in `store/AppxManifest.xml`. A Store build uses the Store version in its executable, assemblies, About view and MSIX package, while including all current development changes.

Choose Store versions from actual Store history rather than local candidate filenames. On November 5, 2026, Windows reported a Store-signed, non-development installation of 1.0.4.0, so the next package is 1.0.5.0. The earlier withdrawn local 1.0.5 build was never uploaded. Development stays at the user-approved version, currently 1.0.7, until the user explicitly requests a change.

## Microsoft Store 1.0.5

Prepared November 5, 2026, from development 1.0.7. Not uploaded or released on Microsoft Store.

- Next package after the installed Store-signed 1.0.4.0; package version `1.0.5.0`.
- Includes hover-to-open without Alt, click-to-fade, cursor sensing over the covered panel, and restoration after 2.5 continuous seconds away.
- Presence offers only Always and When active, with Always as the default. Saved On hover preferences migrate to Always.
- Review requests and questions respect click dismissal. The recovery shortcut and tray Show details restore Peak immediately.
- Development remains 1.0.7. Store executables, assemblies, bridge and package use 1.0.5 / 1.0.5.0.
- Upload package: `artifacts/store/Peak-1.0.5.0-Windows-x64-Store.msix`. Build folder: `dist/store/Peak-1.0.5`.
- Previous Store packages are retained. This package is distinct from the withdrawn local 1.0.5 candidate recorded below.
- Verification: all 216 tests pass in both configurations. Windows SDK checks pass, all 700 payload files match staging, and the published settings render with two presence choices and Store 1.0.5 branding. See [Store verification](Store-verification.md).

## Development 1.0.7

- During playback, the compact Daily notch shows artwork on the left and animated sound bars on the right. Details open after a 650 ms hover. The notch hides where the active window overlaps it and returns when the area clears.

The notch opens one section at a time. Fixed-width icons follow the configured Daily order, with Work at the end for Claude and Codex usage and chats. Selecting Music resumes a paused Windows media session and opens its artwork, track details, timeline, and transport controls.

Peak uses Myriad Pro Regular, Semibold, and Bold from the user's Desktop fonts folder or Windows font installation. Bundled Inter supplies the fallback.

Daily timers play a short completion chime when timer and date notifications are enabled. The date editor uses the Settings layout and optional hour and minute selectors in the Windows clock format. Quick apps shows each pinned app’s icon and its own reorder, replace, and unpin controls.

The December 1 local build gives the fixed notch a flush top edge and rounded lower corners in both modes. It uses the same bundled Inter typefaces as the Peak website, with larger notch text. The Daily timer cycles through three editable templates that start at 5, 15, and 30 minutes. Daily brings music, quick apps, dates, notes, and the timer onto a shared surface. The sliders icon opens the Daily page in Settings with section switches, drag or arrow reordering, a layout preview, and timer and reminder notifications.

Prepared November 5, 2026. Included in the new Store 1.0.5 upload candidate; not yet released as that Store update.

- The local development build now includes Work and Daily modes with customizable sections and a Work updates badge. The existing Store candidate predates this change.

- Hover reveals Peak and opens details without holding Alt, including with older click-through preferences.
- Clicking the header fades Peak and passes subsequent clicks to the app underneath. Details buttons retain their normal actions.
- Peak stays aside while the cursor remains in or near the covered area, including the dismissed expanded panel. It returns after 2.5 continuous seconds away; returning sooner restarts the wait.
- Reported review requests and questions respect the dismissal. The reveal shortcut and tray Show details cancel it immediately.
- Settings describe click-to-fade and retain the opacity and transition-speed controls. Older hover-fade preferences no longer prevent hover interaction.
- Presence settings offer only Always and When active. Always remains the default; both modes support hover-to-open and click-to-fade. Older On hover preferences migrate to Always, preserving opacity and fade speed.
- Local self-contained build: `dist/Peak-1.0.7/Peak.exe`. Previous development builds and Store packages are retained.
- Verification: all 216 current automated tests pass, including saved On hover migration and both remaining presence modes. Native checks observed hover, dismissal and restoration in both styles, plus clicks reaching the app underneath. See [experiment verification](Hover-experiment-verification.md).

## Microsoft Store 1.0.4

Store-signed package 1.0.4.0 observed installed on November 5, 2026. The entries below describe its earlier candidate preparation.

- Next upload after Store 1.0.3; package version `1.0.4.0`, including development 1.0.6.
- Includes all current features: curved screen attachment in compact, expanded and settings-preview views; transparent edge hit testing; Dynamic Island; smooth borderless transitions; Inter typography and provider images.
- Fixes running Codex tasks in VS Code appearing only as recent activity.
- Recovers work from turn-tagged model records, supports legacy assistant activity, and keeps lifecycle state as large outputs move the recent log window forward.
- Handles partial writes, completion, cancellation, pending questions and stale observations without retaining prompts, outputs or token totals.
- Upload package: `artifacts/store/Peak-1.0.4.0-Windows-x64-Store.msix`.
- Verification: all 210 automated tests passed in both development and Store configurations, including replay coverage for the affected VS Code format.
- Windows SDK package validation passed; all 700 payload files match their staging build. See [Store verification](Store-verification.md).
- At preparation time it was rebuilt at the same unsubmitted version. The earlier local 1.0.4 and mistaken 1.0.5 files were archived; this corrected 1.0.4 was then the next upload candidate.

## Earlier withdrawn local 1.0.5 candidate

Never uploaded or released on Microsoft Store. It was numbered from a previously generated local file rather than the actual Store version at that time. It remains archived. The new November 5 Store 1.0.5 candidate is a separate build based on development 1.0.7, now following an observed Store-signed 1.0.4 installation.

## Development 1.0.6

Not yet released on Microsoft Store.

- Fixed Notch now has outward-curving shoulders that merge into the screen's top edge, including its expanded view and Appearance preview. The content area keeps its original width.
- Transparent space around the curved edges lets clicks pass through. The opening animation still uses a stable host window.
- This appearance refinement is included in the rebuilt, unsubmitted Store 1.0.4 candidate.
- VS Code task detection supports its model usage records, assistant messages, reasoning and turn context alongside the desktop activity format.
- Local task reads advance from the last complete record and retain only lifecycle state in memory. Cold-start reads and large updates remain bounded to 256 KiB.
- Original observed start times and pending questions survive log-window rollover. Truncated/replaced logs reset the previous state; incomplete records are retried after the remaining bytes arrive.
- Completion and cancellation still clear work, unrelated chats cannot claim its turn, and expired activity does not keep the notch open.
- Replaying the affected VS Code session now reports Working before completion and Idle after completion.
- Verification: 210 automated tests passed, including 19 VS Code and incremental-reader regression cases. Native render checks cover the attached shoulders at compact, expanded and settings-preview sizes, plus opening, closing and rapid reopening.

## Microsoft Store 1.0.3

Prepared October 28, 2026. Store package 1.0.3.0 was observed installed on November 2, 2026.

- Next upload after Microsoft Store 1.0.2; package version `1.0.3.0`.
- Includes all development changes through 1.0.5: resolved approval alerts, hover fading, VS Code activity detection, Inter typography, supplied provider images, borderless transitions, and both notch styles.
- Upload package: `artifacts/store/Peak-1.0.3.0-Windows-x64-Store.msix`.
- Preparing an upload does not mark the development builds as separately released on Microsoft Store.
- Verification: all 191 tests passed in each build configuration; Windows SDK package validation passed and all 700 payload files match the staging build. See [Store verification](Store-verification.md).

## Development 1.0.5

Not yet released on Microsoft Store.

- The notch has no outer outline and opens as one continuous shape, with smoothly timed expansion and fading details.
- Opening and closing animate inside a stable window, keeping text layout steady and allowing transitions to reverse smoothly.
- Settings → Appearance → Notch style offers Dynamic Island or Fixed Notch. Fixed Notch joins the screen's top edge and keeps a compact resting size until opened.
- The floating island's saved top gap is restored when switching back from Fixed Notch. Windows' reduced-animation preference is respected.
- The supplied Codex and Claude images replace the Cx/Cl abbreviations inside the notch's usage rings.
- Bundled Inter typography uses bolder titles and usage figures, semibold task text, and medium-weight body text throughout Peak.
- Active local Codex turns, including work from VS Code, show as working without requiring fresh hook events.
- Fresh model lifecycle records recover ongoing work when the start of a long turn is outside the bounded log tail.
- Resumed chats are found by recent file updates even when their session folder is older.
- Late results do not reopen finished turns; unresolved hook approvals and questions retain priority.
- Verification: all 191 tests passed, plus rendered opening, closing, interruption, and style previews.

## Development 1.0.4

Not yet released on Microsoft Store.

- Approval and question alerts respect the configured hover opacity and let clicks pass through while faded.
- Moving the pointer away restores the alert; Alt hover and pinned details keep it readable and interactive.
- Verification: all 168 tests passed.

## Development 1.0.3

Not yet released on Microsoft Store.

- Completed commands clear their matching approval requests even when Codex adds an approval description.
- Each request expires after five minutes independently of other task activity.
- Verification: all 162 tests passed.
