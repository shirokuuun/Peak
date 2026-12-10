# Peak versions

**Current release preparation, December 9, 2026:** Store 1.0.6.0 contains the remodeled development 1.0.7, including settings inside the notch. The withdrawn December 6 and December 8 packages remain archived and must not be uploaded. Development stays at 1.0.7.


Name new versioned build folders `Peak-<version>` (for example, `Peak-1.0.3`). Record Microsoft Store availability here instead of adding issue names to build folders.

Development and Microsoft Store versions advance independently. The development version is in the app project; the Store upload version is in `store/AppxManifest.xml`. A Store build uses the Store version in its executable, assemblies, About view and MSIX package, while including all current development changes.

Choose Store versions from actual Store history. On December 8, 2026, Windows reported a Store-signed, non-development installation of 1.0.5.0. The withdrawn update used 1.0.6.0. Development remains at the user-approved 1.0.7.

## Microsoft Store 1.0.6

Rebuilt December 9, 2026, from development 1.0.7 with the embedded settings redesign. The December 6 visibility-regression candidate and December 8 pre-redesign candidate remain withdrawn under `.research/withdrawn-store-1.0.6-visibility` and `.research/withdrawn-store-1.0.6-settings`. This new package has not been uploaded or released by this task.

Rebuilt again at the user's request as a paid Store download. Target prices are PHP 60 / USD 0.94, configured separately in Partner Center. About, provider setup, first-run text and policy bundle 1.2 remove freeware claims and the free-redistribution permission for this paid release. The earlier December 9 package is preserved in `.research/withdrawn-store-1.0.6-freeware`. The Store version remains 1.0.6.0 and development remains 1.0.7.

Packaging was resumed and completed December 10, 2026. Product feature entries are limited to 200 characters: all 12 supplied entries are at most 73 characters, and a single combined summary is 145 characters.

- Package version 1.0.6.0 follows the installed Store-signed 1.0.5.0 and retains its identity and publisher.
- Includes Daily music, quick apps, timers, dates, notes, and pixel-art basketball, plus Work usage and Codex chats.
- Includes section sounds, drag-to-trash unpinning, date locks and a distinct reminder chime.
- Includes corrected full-screen and window-switching visibility, delayed hover and automatic collapse.
- Settings now lives inside the notch, with inline color selection, provider setup, policies and confirmations. Collapsing or switching sections retains edits until Save or Cancel.
- Upload artifact: `artifacts/store/Peak-1.0.6.0-Windows-x64-Store.msix`. Store build: `dist/store/Peak-1.0.6`.
- Verification: all 240 tests pass in both development and Store configurations. SDK checks and all 707 payload comparisons pass. Published embedded settings, bundled-font fallback, Timer and Basketball were checked. See [Store verification](Store-verification.md) for package hash and remaining certification checks.

## Microsoft Store 1.0.5

Prepared November 5, 2026, from development 1.0.7. A Store-signed, non-development 1.0.5.0 installation was verified on December 6, 2026.

- Next package after the installed Store-signed 1.0.4.0; package version `1.0.5.0`.
- Includes hover-to-open without Alt, click-to-fade, cursor sensing over the covered panel, and restoration after 2.5 continuous seconds away.
- Presence offers only Always and When active, with Always as the default. Saved On hover preferences migrate to Always.
- Review requests and questions respect click dismissal. The recovery shortcut and tray Show details restore Peak immediately.
- Development remains 1.0.7. Store executables, assemblies, bridge and package use 1.0.5 / 1.0.5.0.
- Upload package: `artifacts/store/Peak-1.0.5.0-Windows-x64-Store.msix`. Build folder: `dist/store/Peak-1.0.5`.
- Previous Store packages are retained. This package is distinct from the withdrawn local 1.0.5 candidate recorded below.
- Verification: all 216 tests pass in both configurations. Windows SDK checks pass, all 700 payload files match staging, and the published settings render with two presence choices and Store 1.0.5 branding. See [Store verification](Store-verification.md).

## Development 1.0.7

The per-display Peak sizing experiment was withdrawn. The size selector, saved display overrides and layout scaling were removed; the previous text formatting and notch dimensions are restored. Disans Bold and embedded settings remain.

Local font preview: use `Desktop/fonts/Disans Bold.ttf` when present for the shared UI font. The direct file reference selects Bold even for secondary labels. Existing Myriad/Inter fallbacks remain available when the local preview font is absent. Version stays at 1.0.7.

Settings now live inside the notch with a compact sidebar. Color selection, provider setup, policy reading and confirmations use inline pages. Collapsing or switching sections retains unfinished edits; Save commits and Cancel discards them.

Verified December 9, 2026: all 240 automated tests passed, plus native WPF checks for navigation, validation, Save/Cancel, inline color/policy/provider pages, shortcut-conflict feedback and collapse with draft retention. Local launch path remains `dist/Peak-1.0.7/Peak.exe`. A replacement Store 1.0.6.0 package containing this remodel was then prepared at the user's request; it has not been uploaded or released.

Basketball joins the Daily sections with an original pixel-art outdoor court. Press Space to start, then hold and release Space to shoot. A made basket drops through the net while the shooter celebrates.

Settings group everyday tools under Daily and provider connections and usage alerts under Work. Moving the pointer away collapses an open section, including after editing or using the reveal shortcut. Date editors accept today and future dates and use separate clock and repeat icons beside their values. Due dates lock editing and can be dismissed or deleted. With reminders enabled, a due date triggers its own chime, a Windows notification and a brief message on the compact notch. Section tabs play preloaded Jiggicons sounds, with a mute switch under Appearance. Dragging a pinned app toward the bin beside Apps stretches and curls its icon into the target. Moving away restores the tile. Releasing over the bin unpins it. Windows reduced-motion settings keep the preview still.

Full-screen detection uses the foreground appâ€™s drawable area on Peakâ€™s monitor. Games such as Dota 2 can retain a Windows title-bar style while drawing across the entire display. Returning focus to a full-screen game after manually revealing Peak reapplies the selected full-screen preference.

The notch, section picker, media player and editor controls use Jiggicons vector artwork. The active Daily or Work section uses a solid icon. Hover movement follows the Windows animation setting.

The December 6 visibility correction removes foreground-overlap hiding. Switching windows follows the selected presence setting. Clicking the header still fades the notch and passes clicks through. Captioned desktop windows are excluded from full-screen detection even when their bounds fill the monitor. All 235 tests pass. Native checks verified background visibility, header dismissal and restoration for Work and Daily in both notch appearances.

- During playback, the compact Daily notch shows artwork on the left and animated sound bars on the right. Details open after a 650 ms hover. The notch stays visible according to presence and full-screen settings when switching windows. Clicking the header makes it step aside.

The notch opens one section at a time. Fixed-width icons follow the configured Daily order, with Work at the end for Claude and Codex usage and chats. Selecting Music resumes a paused Windows media session and opens its artwork, track details, timeline, and transport controls.

Peak uses Myriad Pro Regular, Semibold, and Bold from the user's Desktop fonts folder or Windows font installation. Bundled Inter supplies the fallback.

Daily timers play a short completion chime when timer and date notifications are enabled. The date editor uses the Settings layout and optional hour and minute selectors in the Windows clock format. Quick apps shows each pinned appâ€™s icon and its own reorder, replace, and unpin controls.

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
- Settings â†’ Appearance â†’ Notch style offers Dynamic Island or Fixed Notch. Fixed Notch joins the screen's top edge and keeps a compact resting size until opened.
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
