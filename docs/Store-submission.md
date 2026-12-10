# Peak Microsoft Store submission

**Current release preparation, December 9, 2026:** Store 1.0.6.0 contains the remodeled development 1.0.7, including settings embedded in the notch. Earlier local candidates remain withdrawn in `.research/withdrawn-store-1.0.6-settings` and `.research/withdrawn-store-1.0.6-visibility`; use the new package linked below. Development stays at 1.0.7.

The paid-distribution rebuild supersedes the earlier December 9 package that still described Peak as free. That package is preserved under `.research/withdrawn-store-1.0.6-freeware`. Use the replacement at the upload path below, with policy bundle 1.2 and paid-app copy. Target prices are configured in Partner Center; they are not set by the MSIX.


Reserved name: **Peak - AI Usage Limits & Activity**

Publisher: **neorangel**

Package identity: `neorangel.Peak-AIUsageLimitsActivity`

Package publisher: `CN=1A8E4068-1357-4BD8-8811-797CDAFAA54F`

## Update package 1.0.6.0

Prepared December 9, 2026 from development 1.0.7. The installed Store-signed package was checked again and reports 1.0.5.0. This candidate uses the existing identity and publisher with the next Store version, 1.0.6.0. Partner Center submission history was not inspected. Preparing this package does not submit or release it.

Upload: `artifacts/store/Peak-1.0.6.0-Windows-x64-Store.msix`. Store build: `dist/store/Peak-1.0.6`. Both withdrawn local candidates remain archived and must not be uploaded.

Includes Daily tools, Work usage and Codex chats, embedded settings with inline color/provider/policy pages and retained drafts, reminder and visibility fixes, section sounds, drag-to-trash quick apps and original pixel-art basketball. See [Store verification](Store-verification.md) for checks and remaining certification steps.

This x64 package includes the runtime, Claude/task bridge, policy bundle 1.2, licenses, Start-menu assets, notification registration and an optional Windows startup task. It starts with providers and startup disabled. It is intentionally unsigned for Partner Center ingestion. Microsoft signs Store-distributed MSIX packages after certification. Do not offer this unsigned upload as a public website download.

Microsoft's [MSIX submission requirements](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/app-package-requirements) accept individual MSIX packages. The fourth version component is zero. The exact reserved name, package identity, publisher and publisher display name are included in the manifest.

## Pricing and properties

- Paid app. The publisher's target prices are **PHP 60** in the Philippines and **USD 0.94** in the United States. Set the base price and any market overrides in Partner Center's Pricing and availability page, then review the displayed prices. This package rebuild does not change dashboard pricing. See [Microsoft's pricing guide](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/schedule-pricing-changes).
- Choose the category that best matches this desktop utility (Utilities & tools, if available).
- Privacy-policy URL: https://peakforwindows.vercel.app/privacy/
- Support URL: https://peakforwindows.vercel.app/support/
- Website: https://peakforwindows.vercel.app/
- Support email: peakforwindows.support@gmail.com
- Complete the age-rating questionnaire based on Peak's actual functionality. It is a local usage monitor, not an AI chat or content-generation client. Do not invent a rating.

## English (United States) listing

### Description

Peak brings music, quick apps, timers, dates, notes and AI work into a compact Windows notch.

Open one section at a time with the icon navigation. Control compatible Windows media players, view artwork and track progress, and switch between available players. Pin applications for one-click opening. Start a 5, 15 or 30 minute timer, or click the time to customize a template. Save dates with optional times, repeat choices and reminders, and keep quick notes close by.

During playback, the compact Daily notch shows artwork on the left and moving sound bars on the right. Rest your pointer on the notch for 650 ms to open details. Peak stays visible according to its presence and full-screen settings when you switch windows. Click its header to step aside. Choose a floating Dynamic Island or an attached Fixed Notch, customize your sections and appearance, and use the tray menu or reveal shortcut to bring it back.

The Work section shows reported Codex and Claude subscription usage windows, reset countdowns and Codex chat activity. Live AI usage readings require compatible Windows provider tools and accounts, Codex CLI with ChatGPT sign-in or Claude Code CLI with a Claude Pro or Max subscription. Claude reports subscription limits after its first response. Peak does not provide an AI subscription or credits.

Connection setup checks your installed Windows CLIs and reuses compatible existing logins. If a CLI is missing, Peak offers its official installer. Provider sign-in happens in the provider's terminal or browser. Codex hook observations require your separate review and trust in Codex. Missing or stale readings are labeled. Claude task monitoring is not included.

Daily features work without an AI provider account. Media information and control availability depend on the selected app's Windows media-session support. Timer completion plays a chime when timer and date notifications are enabled.

Peak is a paid download for personal and workplace use. No separate Peak account or activation code is required. It has no telemetry. Preferences, notes, reminders and usage observations stay on your computer. Provider accounts and subscriptions are purchased separately and follow their own terms and privacy practices.

Try labeled sample AI readings from Settings → About & Support without connecting a provider. Before uninstalling, disconnect providers in Privacy settings and restart existing provider sessions. The Store edition retains copied bridges and protected restoration information until safely removed.

Peak is an independent utility and is not affiliated with or endorsed by OpenAI, Anthropic or Microsoft.

### Short description

Music, apps, timers, dates, notes and AI usage in a compact Windows notch.

### Feature bullets

Enter each feature as a separate field. Every line below is under 200 characters.

- Music artwork, track progress and controls for compatible Windows players
- Pinned apps with one-click launch, reordering and drag-to-trash unpinning
- Three editable timer templates with optional sounds and notifications
- Date reminders with optional times, repeat choices and alerts
- Local scratchpad for quick notes
- Pixel-art basketball with hold-and-release shooting
- Customizable Daily sections with optional navigation sounds
- Codex and Claude usage, reset countdowns and Codex chat activity
- Floating Dynamic Island or attached Fixed Notch with customizable colors
- Hover to open; click the header to fade Peak and work underneath
- Settings inside the notch, with drafts retained until Save or Cancel
- Paid download with local data, no telemetry and no separate Peak account

### Search terms

Windows notch; music controls; timer; reminders; quick apps; Codex; Claude

### What's new

Peak now brings everyday tools and Work activity into one Windows notch.
- Music controls and compact artwork with animated sound bars.
- Quick apps with one-click launch and drag-to-trash unpinning.
- Editable 5, 15 and 30 minute timers with a completion chime.
- Dates with structured time input, recurring reminders, a distinct chime and visible alerts.
- Notes and customizable icon sections, with optional section sounds.
- Pixel-art basketball. Press Space to start, then hold and release to shoot.
- Work for Claude and Codex usage, reset times and Codex chat activity.
- Improved hover collapse, window-switching visibility and full-screen behavior.
- Remodeled settings inside the notch, with inline color, provider and policy pages. Unfinished edits remain available after collapsing or switching sections; Save applies them and Cancel discards them.

### Listing graphics

The prepared listing assets are in `artifacts/store/listing-assets`. The existing screenshots show the previous Work interface with sample data. Capture the current Daily sections before adding screenshots for the new features. Existing sample captions include:

- Usage limits and reset countdowns — sample data.
- Codex task activity — sample data.
- Dark and light appearance options — sample data.
- Configure Peak's appearance and visibility.
- Store edition settings and local-data controls — sample preview.

For the supplied promo, use the [trailer upload guide](Store-trailer.md). Its 1920 × 1080 thumbnail, music captions and synchronized audio description are prepared under `artifacts/store/listing-assets/trailer`.

## Notes for certification

Peak is a self-contained WPF desktop utility; it requires no administrator privileges, driver or Windows service. The runFullTrust capability is needed to display its tray/desktop overlay, use native window and hotkey APIs, query the user's installed Codex CLI app-server, and connect to local Codex/Claude configuration and observation files after the user opts in. It does not read or save provider credential files, approve provider tools, or issue model prompts.

Codex CLI and Claude Code CLI are external dependencies for live readings and are disclosed in the description. Peak offers only the providers' fixed official installers after the user chooses Install & connect. These tools supply Peak's Work readings. Daily features can be reviewed without provider accounts. Users complete sign-in directly with the provider. Peak is a paid Store download with no separate Peak login or activation code. Payment is handled by Microsoft Store.

To review the interface without credentials: launch Peak, choose No on any request to keep existing provider choices, open Settings → About & Support → Preview sample demo. Sample readings are labeled DEMO. Provider setup, startup changes, live provider polling and live-data cleanup are disabled in the demo. Use Leave sample demo to return to the normal session. Normal installation never substitutes demo readings for live data.

Live integration testing requires a compatible provider account and local Windows CLI. No shared provider credentials are included or invented. If the reviewer needs a dedicated live account, the publisher must arrange an approved testing method rather than disclose a personal account.

The Store edition uses `%USERPROFILE%\.peak\store` for app/bridge state so external provider processes can share sanitized observations without disabling MSIX virtualization. It preserves unrelated provider settings and protects previous Claude status-line restoration data with Windows DPAPI. Startup is disabled by default and honors Windows Task Manager opt-outs. Notifications use the manifest-declared COM activator.

Before uninstalling, disconnect providers from Settings → Privacy → Disconnect providers…, restart existing CLI sessions, and exit Peak. Copied bridge files and restoration data remain usable outside the package until safely cleared, so uninstalling does not leave references to a deleted executable in provider configuration. The app and user guide disclose this behavior.

## Final checks before submitting

Run Windows App Certification Kit on a clean Windows development/test machine with administrator access, then verify a fresh install, update, uninstall and interactive provider sign-in. The local automated checks and isolated packaged fixture do not replace certification or testing on other Windows machines. See [the candidate verification record](Store-verification.md) for completed checks and remaining limitations. Complete all required dashboard sections and review the final listing before Submit for certification.

Reference: [Microsoft Store policies](https://learn.microsoft.com/en-us/windows/apps/publish/store-policies), including external-dependency disclosure and testability requirements.

## Rebuild

```powershell
./scripts/publish.ps1 -PublicRelease -StoreBuild -OutputDirectory dist/store/Peak-1.0.6
./scripts/package-store.ps1 -Published dist/store/Peak-1.0.6
```

The development version remains in `src/UsageNotch.App/UsageNotch.App.csproj`. Choose the next Store version in `store/AppxManifest.xml` from the actual Partner Center submission history, keeping its fourth component zero. Generating a local package does not count as a Store release. If the same version has not been uploaded, rebuild it with `package-store.ps1 -ReplaceUnsubmitted`; the previous candidate is archived automatically. Once a version has been uploaded, advance the version for a new package as required by Partner Center.

`publish.ps1 -StoreBuild` applies the selected version to the complete Store build, including the bridge. `package-store.ps1` rejects a mismatched publication. The output marker and package metadata record which development version supplied its changes.

Generate logo size variants with `./scripts/create-store-assets.ps1` after changing the existing app icon. Preserve published or uploaded artifacts. Website installer and portable packaging deliberately reject Store builds.
