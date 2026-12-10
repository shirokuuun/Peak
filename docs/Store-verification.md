# Peak Store candidate verification

## Current 1.0.6 candidate - paid release from remodeled development 1.0.7

Paid rebuild completed December 10, 2026 (Asia/Manila), using the December 9 source changes. This package includes settings embedded in the notch and paid-app copy. Policy bundle 1.2 removes free access and free redistribution claims for this release while preserving rights granted by earlier releases. The earlier December 9 package is archived under `.research/withdrawn-store-1.0.6-freeware`; its SHA-256 is `21ba814e5de0f5c4b36d3cfe37adb4899f41537e10ddadb98da18dd1d0c4c74e`. The December 6 and December 8 candidates also remain withdrawn.

Upload: `artifacts/store/Peak-1.0.6.0-Windows-x64-Store.msix`, 119,809,025 bytes.

SHA-256: `6bfd0cbe7dcedfdf6053e79aa0fe6c3f45992e57f12517182d9169caabc06346`.

- Windows reports the installed edition as Store-signed 1.0.5.0 with development mode disabled. The reserved identity and publisher are retained, with package version 1.0.6.0. Partner Center submission history was not inspected.
- All 240 tests passed in both development and Store configurations. Release builds completed with no warnings or errors. The source development version and launch shortcuts remain 1.0.7.
- The self-contained Store build is `dist/store/Peak-1.0.6`. All eight app/bridge project binaries report product version 1.0.6, Core reports the Store flavor, and app/bridge Core bytes match. Metadata records development 1.0.7.
- MakeAppx semantic manifest validation and MakePri resource validation passed. All 707 payload files match their staged bytes, including nine license files and seven section sound cues. The final package identity, publisher and x64 architecture are correct. SHA-256 matches the metadata and sidecar.
- No private settings, daily state, credentials, logs, debug symbols or signing keys are included. The upload package is intentionally unsigned for Partner Center ingestion. Older 1.0.3.0, 1.0.4.0 and 1.0.5.0 packages retain their original checksums.
- Published Store assemblies passed isolated checks for paid Store 1.0.6 branding, embedded policy 1.2 without freeware claims, the embedded settings host, two presence choices, invalid input feedback, hiding with draft retention, and Save producing the edited preference. No providers, media discovery, native windows or user preferences were started.
- Published Daily, Presence, Appearance, Connections and Support settings pages, Timer and Basketball were rendered. The settings, Timer and Basketball images were visually inspected. Bundled Inter resolves without the developer's local preview fonts. Jiggicons, basketball art and timer/date chimes are embedded; local Disans/Myriad files are not redistributed.
- The build contains Daily music, apps, timers, dates, notes and Basketball; Work usage and Codex chats; embedded settings with inline color/provider/policy pages; section sounds; drag-to-trash apps; date locks and reminders; and the corrected hover and full-screen behavior.
- Source snapshot: commit `8dfcb635559e0f4dacca7ec9b42dc6e38b704600` plus the existing workspace changes and paid-distribution text/policy updates. Source-file hashes, retained-package hashes, UI check output and render fixtures are recorded under `.research/store-paid-1.0.6-20261209`. The running development app was not replaced.
- Product feature inputs are in `artifacts/store/Peak-1.0.6.0-product-features.txt`: 12 separate entries, each at most 73 characters. `Peak-1.0.6.0-feature-summary.txt` contains a single combined feature of 145 characters. Both formats fit a 200-character field.
- Target prices are PHP 60 / USD 0.94. Set and review them separately in Partner Center; this rebuild does not configure dashboard prices or publish the listing. Current purchase/redistribution terms are bundled inside Peak. The website policies were not published by this task.

Audit: `artifacts/store/Peak-1.0.6.0-validation.json`. Release notes: `artifacts/store/Peak-1.0.6.0-whats-new.txt`. Checksum: `artifacts/store/Peak-1.0.6.0-Windows-x64-Store.msix.sha256`.

Windows App Certification Kit, packaged installation/update/uninstall, live provider sign-in, notification delivery and Partner Center upload/certification were not performed for this package. It has not been published for public download. These remaining checks must not be described as completed.


## Withdrawn December 8 rebuild - development 1.0.7

Prepared December 8, 2026 (Asia/Manila). The installed edition was rechecked as Store-signed 1.0.5.0 with development mode disabled. The existing identity and publisher match the 1.0.6.0 candidate. Partner Center submission history was not inspected.

Withdrawn artifact: `.research/withdrawn-store-1.0.6-settings/Peak-1.0.6.0-Windows-x64-Store.msix` (119,804,514 bytes).
SHA-256 `45e7fb5528aa28bd94abb1fb4efa918d740ab589f936ce22e2e07f8c13242025`.

- All 240 tests passed in Store configuration.
- Self-contained publication and the Store resource/manifest validation completed successfully.
- All eight app/bridge project binaries report 1.0.6, with matching app and bridge Core bytes. The published Core reports Store flavor. The source development version remains 1.0.7.
- All 707 staged payload files match their MSIX bytes. ZIP CRC, checksum, identity, publisher and x64 architecture checks passed. Seven section sound cues, the distinct date chime and resource index are included.
- The upload is unsigned for Partner Center. Private settings, daily state, credentials, logs, signing keys and debug symbols are excluded.
- Published Store assemblies rendered Presence, Out of the way and About successfully. The About image was inspected and reads Peak 1.0.6 · Microsoft Store.
- Includes the current Daily/Work interface, corrected window visibility and full-screen behavior, hover collapse, date locks and reminders, drag-to-trash quick apps, section sounds, and Basketball with its corrected court and centered start prompt.
- Build `dist/store/Peak-1.0.6`; audit `artifacts/store/Peak-1.0.6.0-validation.json`; release notes `artifacts/store/Peak-1.0.6.0-whats-new.txt`.
- Windows App Certification Kit, packaged installation/update/uninstall, live provider sign-in, actual notification delivery, and Partner Center upload/certification remain pending. The earlier native development interaction checks are recorded in the chat. This preparation did not replace the installed Store app.

The withdrawn December 6 candidate remains archived. Its historical checks below describe different package bytes.

## Withdrawn 1.0.6 candidate â€” development 1.0.7

**Withdrawn December 6, 2026.** The candidate hid Peak when a foreground window overlapped it. Switching windows must preserve the configured presence. The local upload package and Store build were moved to `.research/withdrawn-store-1.0.6-visibility`. The checks below describe the withdrawn bytes. A corrected Store package requires a new rebuild and validation.

Checked December 6, 2026 (Asia/Manila), before withdrawal.

Windows reports the installed package as version 1.0.5.0, signature kind Store, with development mode disabled. This candidate uses the next Store version, 1.0.6.0, and the existing package identity and publisher. Partner Center submission history was not inspected.

Candidate is `artifacts/store/Peak-1.0.6.0-Windows-x64-Store.msix`, 119,497,251 bytes.

SHA-256 is `827fd386097267eeedc8240f387c044445609bb9fea58780fe00a56ae08b29ea`.

- All 235 tests passed in Store configuration with no skips. Store publication and native UI preview builds completed without warnings or errors.
- All eight app and bridge project binaries report 1.0.6. The published Core reports Store build flavor and assembly version 1.0.6.0. App and bridge Core bytes match. Store metadata records source development version 1.0.7.
- MakeAppx semantic validation and MakePri resource checks passed. All 700 payload files match staging, including 9 license files. Manifest identity, publisher, version and x64 architecture match the Store release.
- The package is unsigned for Partner Center ingestion. The metadata and checksum sidecar match the package bytes. Packaging audits reject personal settings, daily state, credentials, logs, debug symbols and signing keys.
- Native checks against the published Store binaries verified compact playback layout, paused playback, missing-artwork fallback, the 650 ms hover interval, and overlap detection inside and outside the actual foreground window.
- Published Store settings rendered Presence, Out of the way and About. About shows Peak 1.0.6 Â· Microsoft Store. Presence has Always and When active, with legacy Hover preferences selecting Always. The About render was visually inspected under `.research/store-preview-1.0.6`.
- Previous 1.0.3.0, 1.0.4.0 and 1.0.5.0 packages still match their original checksums.
- Store copy now describes Daily sections and Work. The existing listing screenshots show the previous Work interface. No new Daily listing screenshots were created.

Build folder is `dist/store/Peak-1.0.6`. Release notes are in `artifacts/store/Peak-1.0.6.0-whats-new.txt`. Detailed payload checks are in `artifacts/store/Peak-1.0.6.0-validation.json`.

Windows App Certification Kit, package installation/update/uninstall, live provider sign-in, actual notification delivery and Partner Center upload/certification remain pending. This preparation did not install or launch the packaged app in the user's normal profile.

## Previous 1.0.5 candidate â€” development 1.0.7

Checked November 5, 2026 (Asia/Manila). A Store-signed, non-development 1.0.5.0 installation was subsequently verified on December 6, 2026.

Windows reported the installed `neorangel.Peak-AIUsageLimitsActivity` package as version `1.0.4.0`, signature kind `Store`, with development mode disabled. The next package is therefore `1.0.5.0`. This supersedes the older notes that treated 1.0.4 as unsubmitted. The earlier withdrawn local 1.0.5 candidate remains archived and was never uploaded.

Candidate: `Peak-1.0.5.0-Windows-x64-Store.msix`, 119,317,243 bytes.

SHA-256: `3909246aa4256b6e0c1204f042f032312af559ca6d6039d620d0827d238c35af`

- Both development and Store configurations passed all 216 tests without skips. Release builds and the self-contained Store publication completed without warnings or errors.
- The source development version and development launch shortcuts remain 1.0.7. The Store manifest is 1.0.5.0; all eight app/bridge project binaries report product version 1.0.5. Core reports Store flavor and assembly version 1.0.5.0, with identical Core bytes in the app and bridge.
- Store build metadata records development 1.0.7, including hover without Alt, click-to-fade, the continuous 2.5-second exit delay, Always / When active choices, and migration from the removed On hover choice.
- MakeAppx semantically validated the manifest and created the package successfully. MakePri indexed all 11 resource candidates and validated the manifest logo keys. The finished MSIX has the reserved identity, publisher, x64 architecture and 1.0.5.0 version.
- All 700 payload files match their staged bytes, including nine license files. The package contains no personal settings, credentials, observation logs, debug symbols or signing keys. It is unsigned for Partner Center ingestion; metadata and the checksum sidecar match the final SHA-256.
- Offscreen renders using the published Store assemblies verified Presence, Out of the way and About. Presence has exactly Always / When active, saved Hover selects Always, and About reads `Peak 1.0.5 Â· Microsoft Store`. The renders were visually inspected under `.research/store-preview-1.0.5` without starting providers or changing user preferences.
- Existing 1.0.4.0 and 1.0.3.0 package checksums remain unchanged. Their original files are retained. The running development build and provider configuration were not changed.

Upload: `artifacts/store/Peak-1.0.5.0-Windows-x64-Store.msix`. Store build: `dist/store/Peak-1.0.5`. Detailed checks: `artifacts/store/Peak-1.0.5.0-validation.json`.

Windows App Certification Kit, fresh install/update/uninstall, live provider sign-in and notification delivery were not repeated for this candidate. The existing clean-machine certification checks below still apply before release.

## Previous 1.0.4 candidate

Checked November 2, 2026 (Asia/Manila).

Not yet released on Microsoft Store. Partner Center shows version 1.0.3, so the next upload is 1.0.4.0. This rebuilt candidate includes all current development 1.0.6 features, including curved screen attachment and the VS Code activity fix. Source commit: `dacf63a`.

Candidate: `Peak-1.0.4.0-Windows-x64-Store.msix`, 119,315,873 bytes.

SHA-256: `ac8b92a616618adc5caacd2796d8a3f4d103367a7669535287b7d8776e8239a7`

- Store configuration passed all 210 tests without skips. Native 1.0.4 previews passed the compact, expanded and settings shoulder checks and opening/closing/rapid-reopening checks.
- All eight Store project binaries report product version 1.0.4. Core reports Store flavor and assembly version 1.0.4.0, with identical app and bridge bytes. Development stays at 1.0.6.
- MakeAppx semantically validated the package and MakePri validated its scaled assets. The finished manifest has the expected identity, publisher, x64 architecture and 1.0.4.0 version.
- All 700 payload files match their staging bytes, with nine license files and no personal settings, credentials, observation logs, debug symbols or signing keys. Package metadata and checksum sidecar match the final SHA-256.
- The original Store 1.0.3 package retains its checksum. The earlier local 1.0.4 candidate was archived with verified identical bytes before replacement. The mistaken local 1.0.5 candidate was archived and removed from the upload directory.
- Default packaging still refuses to overwrite an existing candidate. The explicit `-ReplaceUnsubmitted` option archives a candidate before rebuilding the same version, after confirming it has not been uploaded. A local build no longer requires advancing the Store release number.
- Corrected version notes and packaging changes passed source scans before the GitHub push. The running development app and real provider configuration were not changed.

Upload artifact: `artifacts/store/Peak-1.0.4.0-Windows-x64-Store.msix`. Store build folder: `dist/store/Peak-1.0.4`.

This candidate has not been uploaded, certified or signed by Microsoft. Windows App Certification Kit and clean-machine install/update/uninstall and live-provider checks were not repeated.

## Earlier withdrawn local 1.0.5 candidate

Checked November 2, 2026 (Asia/Manila).

Withdrawn before upload: this number was chosen from a locally generated candidate rather than the actual Store version at that time, when Store was at 1.0.3. This historical local build included development 1.0.6. Source commit: `e608458fee5881f1d03e3d3f50936f7607be5060`. It is separate from the new November 5, 2026 1.0.5 candidate, which contains development 1.0.7 and follows an observed Store-signed 1.0.4 installation.

Candidate: `Peak-1.0.5.0-Windows-x64-Store.msix`, 119,315,850 bytes.

SHA-256: `fc655431c8ce573db82e0043635275f410a9fd6abdb9c2de0e293e94ae30975b`

- Store configuration passed all 210 automated tests without skips. The self-contained Store publication completed without warnings or errors.
- Native Store-flavor previews confirmed the concave shoulders at compact, expanded and settings-preview sizes. The body widths remain 360, 600 and 220 DIPs, with the outward curves contained in their hosts. Opening, closing, rapid reopening and the gap control checks passed.
- The README now includes a features overview and a sample-data image of the attached notch. Store listing feature bullets, What's new, version history and upload instructions include the latest appearance and task-detection changes.
- All eight app/bridge project binaries report product version 1.0.5. The published Core assembly reports Store flavor and assembly version 1.0.5.0; app and bridge Core bytes match. Development remains 1.0.6.
- MakeAppx semantically validated the manifest, and MakePri validated the scaled image resource index. The finished package's identity, publisher, x64 architecture and 1.0.5.0 version match the Store configuration.
- All 700 payload files match their staging bytes, including nine license files. No personal settings, credentials, observation logs, debug symbols or signing keys are included. The package is unsigned, and its checksum matches both its metadata and sidecar.
- The earlier 1.0.4.0 package retains its original checksum. Source scans reported no secret findings before the GitHub push. The running development app and real provider configuration were not changed.

Historical filename: `Peak-1.0.5.0-Windows-x64-Store.msix`. Archived locally and removed from the upload directory. Do not use this withdrawn candidate; use the current 1.0.4 package above.

This package has not been uploaded, certified or signed by Microsoft. Windows App Certification Kit, clean-machine installation/update/uninstall, and interactive provider sign-in/notification/startup checks were not repeated for this candidate.

## Previous 1.0.4 local candidate (superseded before upload)

Checked November 2, 2026 (Asia/Manila).

Not yet released on Microsoft Store. Includes development 1.0.6 and follows the installed Store 1.0.3.0 package. Source commit: `d6ba9de27cbe0d354f316e89199c45e415d00460`.

Candidate: `Peak-1.0.4.0-Windows-x64-Store.msix`, 119,315,437 bytes.

SHA-256: `410f318bca0777693c3b200096dfb39560b84ff567f59d94c6e05c9239f6c99f`

- Development and Store configurations each passed all 210 tests without skips, including 19 new VS Code and incremental-reader regression cases. The Release build and both self-contained publications completed without warnings or errors.
- The affected VS Code session was replayed read-only against the published Store binaries. Its bounded log tail now reports Working before completion and Idle after completion; Store 1.0.3 classified the same pre-completion records as RecentActivity. Only synthetic fixtures were committed.
- Regression checks cover cold-start recovery, preserving the observed start across large output, partial completion records, pending questions and matching answers, stale work, cross-chat/turn isolation, late records after completion/cancellation, and truncated or rewritten logs.
- The local cache contains lifecycle state and a file-boundary fingerprint, without retaining message bodies, reasoning, tool output, token totals or response identifiers. Both configurations retain the five-minute observation expiry.
- All eight Store app/bridge project binaries report product version 1.0.4. The Core assembly reports the Store flavor and version 1.0.4.0; app and bridge Core bytes match. The separate development executable reports 1.0.6.
- MakeAppx packaged and semantically validated the manifest. The finished package's identity, publisher, x64 architecture and 1.0.4.0 version match the Store configuration. MakePri validated the scaled image resource index.
- All 700 payload files match their staging bytes. Nine license files include Inter's license. No personal settings, credentials, observation logs, debug symbols or signing keys are included. The unsigned package checksum matches its metadata and sidecar. The previous 1.0.3.0 package remains unchanged.
- Staged source scans reported no secret findings. The installed Store app and real provider configuration were left unchanged.

Historical filename: `Peak-1.0.4.0-Windows-x64-Store.msix`. These older bytes were archived before the current 1.0.4 candidate was rebuilt. The current package and checksum are recorded above.

This package has not been uploaded, certified or signed by Microsoft. Windows App Certification Kit, clean-machine installation/update/uninstall, and interactive provider sign-in/notification/startup checks were not repeated for this candidate. The installed Store app receives the fix after 1.0.4 is published.

## 1.0.3

Checked October 28, 2026 (Asia/Manila).

Not yet released on Microsoft Store. Prepared for upload after Store 1.0.2, using all changes through development 1.0.5. Source commit: `72bf080737b3b83c39c324df363d8162275e0fae`.

Candidate: `Peak-1.0.3.0-Windows-x64-Store.msix`, 119,311,845 bytes.

SHA-256: `f52e3ea12fe9fb81a517a7ec8a6f3d420a844598ac5de4f8f36b05780c7e1507`

- Development and Store configurations each passed all 191 tests, without skips. The development Release build and self-contained Store publication completed without warnings or errors.
- Development stays at 1.0.5 in the app project. Store publication reads 1.0.3.0 from the manifest and applies version 1.0.3 to the executable, app assemblies and bridge. The build marker and versioned package metadata record development 1.0.5 as the source of its changes.
- All eight app/bridge project binaries report product version 1.0.3. The published Core assembly reports the Store flavor and assembly version 1.0.3.0; the app and bridge contain identical Core bytes.
- MakeAppx packaged and semantically validated the manifest. Identity, publisher, version and x64 architecture were checked again inside the finished package. MakePri generated and validated the image resource index, including all scaled assets and their manifest keys.
- All 700 payload files match their staging bytes. Nine license files include the Inter font license. The package contains no personal settings, credentials, observation logs, debug symbols or signing keys, and has no signing signature.
- The final SHA-256 matches both package metadata and its checksum sidecar. The original 1.0.2.0 package remains unchanged, with its previous recorded SHA-256.
- Packaging rejects the older 1.0.5 publication when it does not match the Store manifest. Existing package files are preserved rather than overwritten.
- The 1.0.5 opening, closing, rapid-reversal and notch-style previews were inspected before this Store rebuild. The staged source scan reported no secret findings before its GitHub push.

Upload artifact: `artifacts/store/Peak-1.0.3.0-Windows-x64-Store.msix`. Build folder: `dist/store/Peak-1.0.3`. The upload, Microsoft signing and certification have not occurred. This check did not repeat the earlier isolated package integration fixture, run Windows App Certification Kit, or perform fresh install/update/uninstall and live-provider sign-in testing. Those interactive and certification checks remain required before release.

## Previous 1.0.2 candidate

Checked October 7, 2026 on Windows 11 build 26200 with .NET SDK 10.0.401 and Windows SDK tools 10.0.19041.0.

Candidate: `Peak-1.0.2.0-Windows-x64-Store.msix`, 118,592,703 bytes.

SHA-256: `beb0ac3117fd6db62a8e73da05f53c6488148612d2ca1fa7154611bc2e29ebdc`

This is an unsigned Partner Center upload, not an approved Store release or a trusted website installer.

## Completed checks

- Desktop and Store builds each passed all 156 tests without skips. The final self-contained Store publication completed without warnings or errors.
- MakeAppx packaged and semantically validated the manifest. The reserved name, identity, publisher, version and x64 architecture match the supplied Partner Center details. `runFullTrust` is the only capability.
- MakePri produced one resource index containing all 11 image variants. All three logical logo keys match the manifest's `Assets` paths; scale and target-size variants are indexed in the main package.
- All 698 payload files match their staging bytes. The package contains eight license files and matching policy bundle 1.1. Private credentials, personal settings, debug symbols, signing keys and observation logs were excluded. App and external bridge Core assemblies have identical Store flavor bytes.
- A separate temporary development package used the published assemblies to save/read isolated preferences, copy/install the Claude bridge into a UUID fixture, and read a sanitized 25% usage snapshot written by the real bridge from an external shell. Removal restored the fixture provider settings.
- That temporary package enabled and disabled its own declared Windows startup task and registered the notification compatibility layer. No notification was sent; notification delivery and activation still need interactive verification.
- A harmless child terminal launched through the same provider-install launch settings had no package identity, and its new AppData fixture was visible outside the package. Actual vendor installation and provider sign-in were not performed by this check.
- The final WPF About and Privacy views were rendered and inspected. Store branding, setup links and sample preview controls were present. Live cleanup controls were disabled in sample mode.
- Website installer and portable packaging reject the Store build marker. Packaging scripts passed PowerShell syntax checks.

The development test package was unregistered and its UUID fixtures removed. Existing Peak instances and real provider configurations were not changed. Development mode was already enabled; no machine security settings were changed for this verification.

## Still required before certification

Windows App Certification Kit did not run: the installed tool requires an elevated session. On a clean development/test machine, run the kit and verify actual package installation, first-run behavior, provider installation/sign-in, live readings, notification delivery/activation, Windows startup opt-outs, update and uninstall. These checks do not establish compatibility on other machines or Windows 10.

For uninstall testing, disconnect providers first, restart existing CLI sessions and verify unrelated settings remain intact. Also verify that retained bridges/restoration data remain usable when the package is removed without prior disconnection.

Review the dashboard's required sections and final listing before submitting. Microsoft Store certification and signing have not occurred. The existing website download remains version 1.0.1.
