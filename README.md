# Peak

A local Windows 10/11 notch with Daily tools and a Work view for AI subscription usage and Codex chat activity. Built with C#/.NET 10 and WPF. Peak is a paid app with no separate Peak account, activation code, or telemetry. A rounded island rests at 360 × 42 DIPs and opens into one continuous shape. Dark, Light, System, and Custom themes are available.

## Features

- **Work and Daily:** switch in the expanded header or the tray. Enabled Work monitoring continues in Daily and its badge opens the relevant Work view.
- **Daily tools:** control players that publish a Windows media session, pin apps for one-click launch, start a countdown, organize dated reminders, and keep a scratchpad. Choose and reorder sections in **Settings → Daily**, also available from the sliders icon in the notch.
- **Two appearances:** a floating Dynamic Island or a Fixed Notch with a flat top against the screen edge and rounded lower corners.
- **Subscription limits at a glance:** reported Codex and Claude 5-hour and weekly readings, remaining-usage bars, reset countdowns and freshness labels.
- **Codex task activity:** ongoing work from the desktop app and VS Code, observed requests for attention, completion and interruption states.
- **Smooth opening and hover behavior:** hover for details, click the header to fade, and return after 2.5 seconds away.
- Peak uses Myriad Pro from the Desktop fonts folder or the Windows font installation, with bundled Inter as a fallback. Dark, Light, System and Custom colors are available.
- **Local controls:** optional notifications, a reveal shortcut, provider consent and privacy settings. Peak is a paid download and has no telemetry.

![Fixed Notch with curved screen attachment — sample data](docs/images/Peak-1.0.6.png)

## Run

Development 1.0.7 adds Daily mode. New installations start in Daily, while existing preferences open Work on upgrade. Hover to open Peak, or click its header to fade it and work underneath. It returns after 2.5 seconds away from the covered area. Both Dynamic Island and Fixed Notch use this behavior.

Development and Microsoft Store versions advance independently. The new Store **1.0.6** candidate (package **1.0.6.0**) contains the remodeled development **1.0.7**, including Daily tools, Basketball and settings inside the notch. It follows the installed Store-signed 1.0.5.0 and is prepared for upload; it has not been submitted or certified. Development remains **1.0.7**. See [version history](docs/Versions.md), [Store verification](docs/Store-verification.md) and [Store submission](docs/Store-submission.md).

Exit any running Peak instance, then double-click **Launch Peak.cmd** or `dist/Peak-1.0.7/Peak.exe`. The published build includes its .NET runtime. Windows 10 version 2004 or later and Windows 11, x64, are supported by this build. See the [folder guide](docs/Folder-guide.md) for the source, builds, packages and temporary files in this workspace.

- Hover for details, with no key required. Click the header to fade Peak and let subsequent clicks reach the app underneath. Peak stays aside while the pointer is in or near the area it covered, including the expanded panel. It returns after 2.5 continuous seconds away; coming back sooner restarts the wait.
- **Settings → Appearance → Notch style** offers **Dynamic Island**, a floating pill that grows with task activity, or **Fixed Notch**, attached to the screen's top edge with a steady compact size until opened. Fixed Notch disables the gap control; switching back restores the saved floating gap. Both styles have no outer outline and open with a continuous shape transition and fading details.
- Confirmed task activity widens the island automatically while keeping hover and click available. It shows the selected chat, current activity, elapsed time when its start was observed, and a count of other confirmed active chats. Review requests take priority and appear amber. Confirmed running tasks have an animated activity line. Unconfirmed local-log updates stay in the Tasks view and do not widen the idle pill or show a second activity row. Completion/interruption appears briefly before the idle island returns. A pinned details panel stays open. Windows' animation preference is respected.
- Escape or × collapses the panel.
- **Ctrl+Alt+U** or tray → **Show details** recovers a hidden, faded, or click-through notch. Settings → Shortcuts also offers Ctrl+Alt+P and Ctrl+Shift+Space; shortcut conflicts are reported after saving.
- The settings icon or tray → **Settings** opens settings inside the notch, with a compact sidebar. Color selection, provider setup, policy pages and confirmations stay inline. Collapsing or switching sections retains unfinished edits. **Save changes** applies them; **Cancel** discards them. Provider connection actions apply immediately as described in their pages.
- **Presence** offers Always (the default) and When active (confirmed work or brief completion). Reported review requests can remain until cleared, appear for 10–300 seconds, or return for 8 seconds each minute after that initial period. Reports expire after five minutes without an update. Full-screen apps have separate Alerts only, Stay hidden, and Stay visible choices; a manual reveal pins readable details over any of these modes. Existing full-screen preferences migrate automatically.
- **Out of the way** sets the opacity after clicking to fade, with Instant, Quick, or Soft transitions. Clicks pass through while Peak stays aside, including during reported approvals and questions. Buttons inside the details panel keep their normal actions. The reveal shortcut or tray → Show details brings Peak back immediately. Windows' animation preference is respected.
- **Hide the notch from screen sharing** is optional and defaults off. It uses [Windows capture exclusion](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowdisplayaffinity) for supported capture tools; recording applications can handle capture differently. Peak reports when Windows rejects the setting.
- **Settings → Appearance → Choose color…** opens a full saturation/brightness palette, hue slider, keyboard-accessible sliders, quick colors, and a hex field. Any opaque RGB color is supported, including white and black. The notch previews changes immediately. **Use color → Save** keeps the choice across restarts; canceling either dialog restores its previous appearance. Dark, Light, and System remain one-click alternatives. Primary text, secondary text, icons, and status labels maintain at least 4.5:1 contrast across the notch and its derived card/button surfaces, using [WCAG's sRGB contrast calculation](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html). Status colors may become darker or lighter to stay readable.
- Tray → **Exit** shuts down the app and its child Codex process.
- **Preview Design.cmd** opens labeled sample readings without contacting providers. Exit the live app first; demo mode uses a separate local data directory. Demo mode never represents real quota usage.
- The expanded panel has **Limits** and **Tasks** views. The footer shows two recent tasks and small refresh/settings controls; click a task or Tasks/Review to see the full list. Task cards show chat names, project names, activity, and observation age. **Open chat** uses Codex's documented local-chat link; approvals are processed in Codex. Hover over reset countdowns for the exact local reset timestamp.

All percentages and bars in the UI show **remaining** usage. Alert thresholds use **consumed** usage. Each provider's compact percentage and ring show its current, confirmed **5-hour** limit. Weekly limits remain in the expanded details and still participate in alerts. If a provider supplies multiple 5-hour buckets, the most consumed fresh one is shown. Missing, expired, unverified, or stale 5-hour readings display a gray dash; a weekly reading does not substitute for them, and missing data is never treated as zero usage.

## Connect Codex

Enable **Codex usage** in Settings → Providers. Peak checks for the Windows Codex CLI and reuses its existing ChatGPT login. If the CLI is missing, choose **Install & connect** to open the official provider installer. If signed out, choose **Sign in & connect** and finish the provider's browser sign-in. Save changes to keep usage enabled; Peak refreshes automatically.

Peak reads the native Codex `app-server` interface without starting model turns. It honors the CLI's configured credential store and disables analytics and OpenTelemetry only in its child process. Peak never reads, copies, migrates or deletes `auth.json`, and never stores an API key or session token. After a missing login, the next refresh starts a new child process so a completed external login can be picked up.

Native `codex.exe` discovery checks PATH, the native installer location, the npm package location and the desktop app's bundled CLI location. Account quotas and reset timestamps come from `account/read` and `account/rateLimits/read`. Optional `account/usage/read` totals are activity, not a quota denominator. API-key billing is separate from ChatGPT subscription usage. New quota buckets are displayed independently; quota sizes are never hard-coded.

If the live interface fails, a bounded recent local-log fallback may show the last reported percentages. Its account identity is unverified, so those readings are excluded from the compact summary and alerts. No token-count-to-subscription-limit estimates are fabricated.

## Connect Codex task activity

Settings → **Connect task activity** adds Peak observer entries to the user-level `~/.codex/hooks.json`, preserving existing hooks. Connection changes apply immediately; Cancel discards other preferences only. In Codex, use **`/hooks`** to review and trust these definitions, then reconnect existing chats. Codex must support local hooks; disabled hooks, managed restrictions, remote machines, and cloud orchestration can prevent observations. The notch never grants hook trust or changes approval policies.

The bridge observes session, prompt, tool, permission-request, stop, and interruption events. It returns `{}` without an approval decision. Only chat/turn IDs, project leaf name, tool name, timestamps, and input fingerprints are saved. Prompts, commands, reasons, credentials, and outputs are discarded. Permission requests appear amber in task cards and the footer Review button. A request is evidence that approval was requested, not proof that a prompt is still pending: another hook may decide it. Matching tool completion, interruption, or later turn events clear it. Shell and patch matching fingerprints use the command, excluding approval-only descriptions, so an explanation added to the request cannot leave a completed command marked for review. Each request expires five minutes after its own observation; unrelated activity cannot keep it alive. Working states become unknown after five minutes without activity. Concurrent tool completions clear only matching requests. Optional review notifications default off.

Without trusted hook events, local lifecycle logs can show active Codex turns, including work from VS Code. Observed turn starts or fresh model activity with a turn ID show as working; generic log updates alone remain recent activity. VS Code's turn-tagged model usage records recover long-running work even when the original start is outside the bounded tail; their token totals are discarded. Legacy assistant messages and reasoning refresh work only when its turn can be identified. The reader retains lifecycle state in memory as the log grows, skips large tool-output bodies, and waits for split records to finish before processing them. Completion and interruption stop the working indicator, and late results do not reopen an ended turn. Working observations expire after five minutes without new evidence. Session files are selected by recent updates across date folders so resumed older chats remain visible.

Local logs also provide pending `request_user_input` questions. Questions appear as “Question for you” in the island and task cards; only the matching tool result, a later turn, or completion/interruption clears them. Local questions follow the same five-minute observation expiry. Hook approvals and questions retain priority over unrelated local work. The UI still says approval monitoring needs setup when no hooks are observed: missing approval data never means “no approvals.” Stored `thread/list` names are read without resuming chats; a separate app-server's runtime `notLoaded` state is deliberately ignored. Refresh reconciles events every five seconds, with file watchers for hook and local-session changes and a one-minute metadata refresh. Bounded log tails are cached as lifecycle metadata, work categories, and hashed question call IDs only; model content, question text, and answers are discarded. Chat titles remain in memory.

**Disconnect** removes only the notch's observer entries and preserves unrelated hooks. Reconnect existing chats to stop hooks already loaded there. Full approval details and running command arguments stay in Codex; this version shows the tool category rather than storing potentially secret command text.

## Connect Claude

Enable **Claude usage** in Settings → Providers. Peak installs its status-line bridge automatically. It reuses a current reported reading, or guides you through installing and opening the Windows Claude Code CLI. Sign in with Claude Pro or Max, send a prompt and wait for a response. Existing sessions must be restarted to load the bridge. Save changes to keep usage enabled. The bridge writes only quota percentages, reset timestamps, CLI version, a hashed activity fingerprint, and a local observation timestamp. It keeps the existing status-line command's output and restores that command on Disconnect, unless you have since changed it yourself. Connect/Disconnect applies immediately; Cancel only discards the other settings fields.

The published bridge is copied to `%LOCALAPPDATA%/UsageNotch/bridge` so the CLI command has a stable path. Setup changes only the user-level `statusLine` entry in Claude's settings, saving only its previous value. Unrelated settings are preserved, although JSON formatting/comments are normalized. If a project-specific status line overrides the user setting, it must be adjusted manually.

This uses Claude Code's documented `rate_limits.five_hour` and `rate_limits.seven_day` status-line fields. They require a **Claude Pro or Max subscription** and an initial API response from Claude Code. Use an up-to-date CLI. The Claude chat app or website, API-key accounts and a configured gateway's spend-limit field do not provide these personal subscription windows to Peak. Installing a bridge alone does not authenticate an account.

Claude readings update during CLI activity. Repeated identical redraws do not refresh the observation timestamp. After five minutes they are marked stale. Expired windows say “Awaiting provider update”; the app never assumes a reset means 0% usage. The personal-account binding is an explicit v1 assumption: status-line input does not identify the account. Disable/reconnect Claude after switching accounts; multiple accounts are not supported yet.

## Local storage and privacy

Files are under `%LOCALAPPDATA%/UsageNotch`:

Peak preserves this legacy data location, observer identifiers, and single-instance signals so existing settings, caches, and Claude/Codex connections continue to work after the rename. The executable, windows, tray label, notifications, launch script, new startup entry, Start-menu installation shortcut, and future test packages use Peak. See [the name check](docs/Peak-name-check.md).

- `settings.json`: non-secret preferences.
- `daily-state.json`: pinned apps, scratchpad, countdown, reminders, and Work update read state. Daily alerts run while Peak is open or in the tray and catch up when it resumes or restarts.
- `usage-cache.json`: latest normalized readings; account email labels are omitted from persisted cache.
- `alert-state.json`: hashed account/window keys and delivered thresholds for deduplication.
- `claude/*.json`: sanitized Claude observations, with hashed session filenames.
- `bridge/setup.json`: the installed command and a DPAPI-encrypted backup of the previous status-line entry, readable only by your Windows user.
- `codex-tasks/*.jsonl`: sanitized local Codex lifecycle observations; bounded recent tails are read for display.
- `task-bridge/`: the local observer executable installed by Connect task activity. No credentials are stored there.
- `startup-error.txt`: startup timestamp and fault category only; expires after seven days during maintenance.
- Legacy `license.dat`: ignored by this release; preserved until explicit complete local-data deletion.
- `integrations.json`: local provider configuration paths for reliable disconnection/uninstall.

Provider CLI processes can make authenticated requests to their provider. Peak has no remote usage backend, telemetry, cookies, payment integration or unofficial provider web endpoint integration. Notification preferences default off. First readings are seeded silently; subsequent threshold crossings are deduplicated per account/window/cycle. Reset notifications require a later provider timestamp and lower usage after the previous reset time, rather than timer expiry alone.

## Build, test, publish

Install .NET 10 SDK. Run from this directory:

```powershell
./scripts/verify.ps1
./scripts/publish.ps1 -OutputDirectory dist/Peak-1.0.7
```

`publish.ps1 -OutputDirectory dist/Peak-1.0.7` produces the versioned self-contained development build. The script's unversioned default remains `dist/Peak`; use an explicit output directory to keep the layout in the [folder guide](docs/Folder-guide.md). `-FrameworkDependent` produces a smaller build requiring the .NET 10 Desktop Runtime. `scripts/install-user.ps1` installs the published files for the current user and adds a Start-menu shortcut, without administrator access. Exit the app before replacing its binaries. Native AOT for the console bridge is an optional future size optimization, requiring the Windows C++ toolchain; it is not needed to run this build.

For a friend test, run `./scripts/package-test.ps1 -Tag 2026-10-01 -Published dist/Peak-1.0.7` after publishing. It creates a Windows x64 ZIP and SHA-256 sidecar under `artifacts/releases`, using published binaries and runtime metadata only, without debug symbols or personal settings. The ZIP includes [the friend setup guide](docs/Friend-test-guide.md), dependency notices, and file checksums. Keep the complete extracted folder together. Claude usage is supported; Claude task/approval monitoring is not implemented yet, so the guide explicitly distinguishes the available features.

The expanded limits and task views share one borderless outer shape. Expansion animates a clipped surface inside a stable transparent window, keeping the details laid out at their final size throughout the transition. Opening and closing can reverse from their current position. The header has a straight bottom edge while expanded; inner information cards retain their rounded corners.

Developer inspection: start the executable with `--inspect` to keep it visible over full-screen apps and expose a taskbar window for UI tooling. The normal app has no taskbar entry. `--demo` also enables that inspection behavior and uses isolated data. Do not enable launch-on-startup in inspection/demo mode.

`--demo --demo-cycle` repeats idle, working, review and finished sample states for checking the island animations without contacting providers. Task progress is an activity indicator; the current task sources do not report a completion percentage. Elapsed time includes waiting, and an unobserved start is shown as observation age instead.

## Purchase and privacy

Peak is a paid download for personal and workplace use. No separate Peak account or activation code is required. Normal startup uses the providers you enable; sample data requires selecting Preview sample demo in About & Support or starting with `--demo`. Provider subscriptions are separate. Source ownership is retained; paid-release distribution terms apply to complete unchanged official packages.

Publisher: **neorangel**. Support: **peakforwindows.support@gmail.com**. Website: https://peakforwindows.vercel.app. Public binaries: https://github.com/shirokuuun/Peak-releases/releases. The application source repository stays private.

Settings → **About & Support** shows the version, contact, downloads and policy links. **Privacy** manages provider consent, disconnection and owned observations. Clearing observations preserves preferences and restoration backups. Original provider logs are never deleted. Owned task events and Claude snapshots are pruned after seven days, capped at 10 MiB per folder; task files are capped at 512 KiB. Providers start disabled and migration preserves preferences while asking for consent.

Public contact details are in `src/UsageNotch.App/publishing.json`. Blank details are allowed for development and do not restrict monitoring, but block public packaging. Old paid-license data is ignored, remains until explicit complete local deletion, and triggers no merchant requests. There is no payment integration in the build.

See [public release instructions](docs/Public-release.md), [release checklist](docs/Release-checklist.md), and the user guide in [Download-README](docs/Download-README.md). Installer and portable packages include the runtime, bridge, complete notices and matching policy version 1.2. Updates to those editions are manual. The website release is explicitly unsigned and the download page explains Windows warnings.

## Microsoft Store package

The Store candidate uses the reserved identity in `store/identity.json`; source remains private. Build with `./scripts/publish.ps1 -PublicRelease -StoreBuild -OutputDirectory dist/Peak-Store`, then run `./scripts/package-store.ps1 -Published dist/Peak-Store`. The resulting unsigned MSIX is for Partner Center upload. Microsoft signs it after certification; it is not a trusted direct-download installer.

The Store build uses `%USERPROFILE%/.peak/store` so the packaged app and external CLI bridges share observations without disabling package virtualization. It starts with separate preferences and disabled providers. Its optional launch-at-sign-in setting uses Windows' declared startup task and respects Task Manager opt-outs. Disconnect providers before changing editions or uninstalling. See [Store submission guide](docs/Store-submission.md) and [Store user guide](docs/Store-README.md).

## Architecture

```mermaid
flowchart LR
  Codex[Codex app-server / bounded log fallback] --> Adapters
  Hooks[Codex trusted observation hooks] --> Tasks[Sanitized task events / recent lifecycle logs]
  Tasks --> TaskState[Task state / review-request freshness]
  TaskState --> UI
  TaskState --> Toast
  Claude[Claude status-line bridge] --> Files[Sanitized atomic snapshots]
  Files --> Watch[File watcher + periodic reconciliation]
  Watch --> Adapters[Provider adapters]
  Adapters --> Core[Usage normalization / freshness]
  Core --> State[Local cache + settings + alert checkpoints]
  State --> UI[WPF notch / cards / settings]
  Core --> Alerts[Threshold and confirmed-reset evaluator]
  Alerts --> Toast[Windows local notifications]
  UI --> Platform[Tray / hotkey / DPI / monitors / startup]
```

`UsageNotch.Core` contains provider-neutral records and alert/freshness rules. `UsageNotch.Providers` owns data parsing and CLI processes. `UsageNotch.Windows` owns platform operations and local persistence. `UsageNotch.App` contains the WPF views and polling state. `UsageNotch.ClaudeBridge` is the sanitized CLI bridge. Implement `IUsageProvider`, and optionally `IUsageChangeSource`, to add providers; add explicit settings and card naming for the new provider.

## Verification and limits

The release verification runs provider, privacy and release tests. These cover quota mapping and freshness, notification deduplication, Claude bridge setup/privacy, task observer sanitization, concurrent approvals, new-turn/late-event ordering, request expiration, local question detection and matching answers without hooks, sanitized question-cache round trips, local-session watcher updates, question/hook reconciliation, local-log limitations, catalog naming, hook install/remove preservation, the real Windows observer command with spaces and Unicode, island task priority and stability, unconfirmed activity staying compact, completion/expiry transitions, observed start timestamps, palette contrast, presence modes, reminder timing, full-screen priorities, pointer fading, recovery, legacy preference migration, preference serialization, and compact 5-hour selection without a weekly fallback. Native UI checks cover startup, expansion, hotkey recovery, settings, and the task preview. Real quota and hook observations must also be compared with Codex after secure login and hook trust; live Claude quotas require a CLI update.

Transparent WPF windows, hotkey conflicts, mixed-DPI monitors, monitor hot-plugging, sleep/lock, and Windows notification suppression need further testing on additional machines. The app positions in physical pixels and reacts to DPI/display changes; an unavailable chosen monitor falls back to primary. The default top gap is 12 WPF pixels, scaled to the monitor's DPI and measured from the work area's top edge, respecting a top-docked taskbar. **Gap from top** in Settings remains adjustable from 0 to 200. The gap stays fixed while the notch expands downward. The refresh loop is single-flight with a 30-second total timeout and bounded failure backoff. Polling pauses during sleep/lock and refreshes on resume/unlock. Clock display is UTC-based and rendered in local time; it does not decrement saved timestamps or invent quota resets.

The earlier website release is unsigned. Per-user installation and an optional signing pipeline are implemented. A Microsoft Store MSIX candidate is prepared; certification, clean-machine testing and public Store availability remain outstanding. A trusted publisher certificate for direct downloads, ARM64 builds, long-term charts, multiple accounts, and more providers remain follow-up work. Website editions have no automatic update download; approved Store editions use Microsoft Store updates. Windows toasts use the small Community Toolkit desktop compatibility package; Microsoft now recommends Windows App SDK notifications for new apps, which is a packaging/runtime tradeoff to revisit before wider distribution.

## Provider references (checked September 30, 2026)

- [Codex app-server](https://learn.chatgpt.com/docs/app-server)
- [Codex lifecycle hooks and trust](https://learn.chatgpt.com/docs/hooks)
- [Codex local chat links](https://learn.chatgpt.com/docs/reference/commands)
- [Codex authentication and credential stores](https://learn.chatgpt.com/docs/auth)
- [Codex configuration reference](https://learn.chatgpt.com/docs/config-file/config-reference)
- [Claude Code status-line fields](https://code.claude.com/docs/en/statusline)
- [Windows notifications overview](https://learn.microsoft.com/en-us/windows/apps/develop/notifications/)

These client interfaces and plan entitlements can change. Verify your CLI version and compare both percentages and reset times with its own usage display. No public personal-subscription usage API is assumed for Claude, and local token totals alone cannot establish a subscription percentage.
