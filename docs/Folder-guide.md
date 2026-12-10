# Peak workspace folder guide

Project location: `D:\Languages\codex\notch`.

This folder contains the editable application, its build tools, finished local builds, Store upload packages, and development experiments. `UsageNotch` is Peak's older internal project name; the source projects still use it.

The new December 9, 2026 Store 1.0.6.0 candidate contains the remodeled development 1.0.7, including embedded settings. The earlier candidates remain withdrawn under `.research/withdrawn-store-1.0.6-visibility` and `.research/withdrawn-store-1.0.6-settings`. Upload the new package from `artifacts/store`, not those archived copies.

The paid-distribution rebuild also preserves the earlier December 9 package under `.research/withdrawn-store-1.0.6-freeware`. The replacement remains 1.0.6.0 and includes paid-app wording and policy bundle 1.2. Product feature inputs, each below 200 characters, are in `artifacts/store/Peak-1.0.6.0-product-features.txt`.

## Versions retained locally

| Channel | Current | Previous | Location |
| --- | --- | --- | --- |
| Development | 1.0.7 experiment | 1.0.6, 1.0.5 | `dist/Peak-1.0.7`, `dist/Peak-1.0.6`, `dist/Peak-1.0.5` |
| Microsoft Store | 1.0.6 candidate; 1.0.5 installed | 1.0.4, 1.0.3 | `dist/store/Peak-1.0.6`, `dist/store/Peak-1.0.5`, earlier builds retained |
| Store upload files | 1.0.6.0 | 1.0.5.0, 1.0.4.0, 1.0.3.0 | `artifacts/store/*.msix` |

Older development builds through 1.0.4, Store builds through 1.0.2, legacy local package copies and the withdrawn Store 1.0.5 candidate were removed. This removed approximately 8.08 GiB of files. Historical release notes, Git history, source backups, and marketing assets remain. The running development app and retained package checksums were unchanged. No releases were removed from GitHub or Microsoft Store.

Two old compiled inspection-tool caches remain under `.research/UiInspection/bin` and `.research/SetupPreview/bin`: automatic approval review blocked deletion of those caches. They are tool output, not the development builds to launch.

Local cleanup does not advance the Store version. Windows reported a Store-signed 1.0.5.0 installation on December 9, 2026. The new 1.0.6.0 upload candidate contains the remodeled development 1.0.7; this task has not uploaded or released it.

## Every top-level folder

| Folder | What it contains |
| --- | --- |
| `.git` | The local Git repository: commit history, branches, references and saved versions of source files. Build folders are excluded by `.gitignore`. |
| `.research` | Local experiments, debugging utilities, sample renders, verification reports, retained rollback copies and Store packaging stages. These files are excluded from GitHub. Details are below. |
| `artifacts` | Deliverables and verification results: Store `.msix` packages, checksums, package metadata, listing images, trailers and historical release records. |
| `dist` | Complete runnable builds, including their .NET runtime and supporting files. Development builds sit directly here; Store builds are in `dist/store`. |
| `docs` | User guides, build/release instructions, version history, Store submission notes and verification records. `docs/images` contains documentation images with sample data. |
| `installer` | `Peak.iss`, the Inno Setup definition for the website/desktop installer. This is separate from Store MSIX packaging. |
| `scripts` | PowerShell tools for building, testing, publishing, packaging, installation, license notices, Store graphics and release verification. |
| `src` | The editable C# and WPF application source. See the project breakdown below. |
| `store` | Store package source: `AppxManifest.xml`, reserved identity information, logos, and trailer captions/description files. This is not the folder to select an upload package from. |
| `tests` | Automated regression-test source and its generated build output. |
| `tools` | Maintained development utilities. `Peak.Showcase` creates Store listing images from real Peak controls using fictional sample data. |

## Inside `src`

| Project folder | Responsibility |
| --- | --- |
| `UsageNotch.App` | The notch window, settings, themes, fonts, provider images, animations, tray behavior and application startup. `Assets` holds bundled images/fonts; `Policies` holds the privacy, terms and dependency notices. |
| `UsageNotch.Core` | Shared models and rules: preferences, quotas, freshness, task states, alerts, notch layout and colors. |
| `UsageNotch.Providers` | Codex and Claude usage readers, Codex task-log monitoring and provider connection helpers. |
| `UsageNotch.Windows` | Windows-specific behavior: window placement, pointer interaction, shortcuts, startup, local storage, notifications, privacy cleanup and bridge installation. |
| `UsageNotch.ClaudeBridge` | The small console bridge used by Claude's status line and Codex observer hooks. It writes sanitized observations for Peak. The project name reflects its original Claude-only role. |

`tests/UsageNotch.Core.Tests` contains the test cases for these rules, provider formats, task detection, setup, retention and privacy behavior.

## The three Store-related locations

| Location | Purpose |
| --- | --- |
| `store/` | Editable manifest, identity and artwork used to build a package. |
| `dist/store/Peak-1.0.6/` | The new unpacked Store build with the latest remodel: executable, libraries, runtime and bridge. |
| `artifacts/store/Peak-1.0.6.0-Windows-x64-Store.msix` | The new file to upload to Partner Center. Older 1.0.5.0, 1.0.4.0 and 1.0.3.0 packages are retained. |

The `.sha256` file records a package's checksum. The matching versioned `.json` file records its version, source-development version, identity and packaging-stage location. `package.json` points to the latest prepared package. These upload packages are unsigned; Microsoft certification and signing are separate steps.

## Inside `artifacts`

| Subfolder | Contents after cleanup |
| --- | --- |
| `store` | Store 1.0.5.0, 1.0.4.0 and 1.0.3.0 upload packages, checksums, metadata and SDK validation logs. `listing-assets` contains listing graphics/trailer outputs; `Peak-Showcase-2026-10-08` contains exported promotional images. The showcase and trailer ZIPs are marketing assets, not older app builds. |
| `releases` | Historical desktop-release metadata, notes and checksums. Older local installer/portable/test binaries were removed. Online release downloads were not changed. |
| `freeware-recovery` | A pre-freeware source recovery snapshot: `src`, `tests`, `scripts`, `installer`, `docs` and a patch. Its obsolete generated installers and draft packages were removed; the source recovery material remains. |
| `ui-commercial` | Historical screenshots from the earlier commercial-interface work. These are images, not the current app. |
| `unpublished` | The former location of rejected/unfinished package candidates. Its obsolete package subfolders were cleaned out. |

The old `download-verification` and `package-smoke` folders were also removed. Build/test scripts may recreate temporary output folders when run again.

## Inside `.research`

This area mixes useful development utilities with generated data. In particular, the retained Store package metadata refers to its `store-staging-*` directory for byte-for-byte verification, so the two current Store stages are kept with their packages.

| Folder or group | Purpose |
| --- | --- |
| `Peak-1.0.5`, `Peak-1.0.6` | Staging builds of the retained development versions. These are extra working copies; launch the canonical builds in `dist`. |
| `previous` | Rollback files for retained development versions and the superseded local Store 1.0.4 candidate. Timestamp folders group individual backups. |
| `notch-edges-1.0.6` | Sample images showing the new screen-attachment curves and opening states. |
| `presentation-1.0.5`, `typography-1.0.5` | Earlier font, provider-icon, settings and notch-render verification images. |
| `TypographyPreview` | The isolated WPF render-check utility used for typography, notch shapes and transitions. |
| `UiInspection`, `SetupPreview` | Earlier UI-inspection and provider-setup preview utilities. Their two old compiled caches remain as noted above. |
| `peak-ui-test` | Earlier UI-test working files. |
| `provider-logo-verification`, `provider-logos` | Provider-image sources and visual-check outputs. |
| `provider-repro` | Files used to reproduce provider-connection behavior. |
| `approval-bridge-smoke-*`, `question-replay`, `TaskActivityProbe`, `TaskDiagnostics` | Local test fixtures and tools for hook events, questions and task-state/log diagnostics. |
| `StoreFlavorCheck` | A small utility that checks a published Core assembly's Store flag and version. |
| `StoreUiPreview`, `store-probe` | Store-interface rendering and isolated package/integration checks. |
| `store-preview-1.0.4-current` | Sample renders checked for the current Store 1.0.4 build. |
| `store-staging-394a3c1cccfc46c3bd080c3256aee941` | The payload stage for Store 1.0.3.0. |
| `store-staging-dffdad7b75b54d21ac1712f44c77a31f` | The payload stage for the current Store 1.0.4.0 package. |
| `store-staging-6d3d6e486f6e4d20999decf63ef4f341` | The retained earlier local candidate for Store 1.0.4. |
| `store-resource-input-*` | Copies of Store artwork used to build resource indexes. |
| `store-trailer`, `store-trailer-*` | Trailer export attempts and preparation files. |
| `public-release-repo` | A separate local checkout used for publishing binary-release information. |
| `schema` | Provider-interface/schema research files. |
| `tools` | Downloaded development utilities, including the source/package scanning tool. |

Loose files here include one-off editing/audit scripts, SDK resource-index configurations/dumps, packaging verification reports, image previews and a downloaded Inter font archive. `cleanup-retention-plan.json` and `cleanup-retention-result.json` record this cleanup. These are development working files, not app source or upload packages.

## Repeated folders inside builds and projects

- `bin` is compiler output; `obj` is intermediate build data. They can be regenerated from their project. Their dependency version numbers are not the development/Store release numbering policy.
- Inside a complete `dist` build, `bridge` contains the console bridge, `Policies` contains bundled notices, and `licenses` contains dependency license texts.
- Language folders such as `de`, `fr` or `ja`, and `runtimes` folders, are .NET/dependency resources. Keep a retained runnable build together instead of removing individual supporting folders.

## Root files

`README.md` describes Peak. `SECURITY.md` describes security reporting. `UsageNotch.slnx` groups the source projects. `Directory.Build.props` sets shared build behavior, including the Store build flag. `.gitignore` excludes builds, temporary files and private local data from source control.

`Launch Peak.cmd` and its legacy `Launch Notch.cmd` alias open development 1.0.7. `Preview Design.cmd` opens that build's sample mode; exit the live instance before starting either version. Publish with `-OutputDirectory dist/Peak-1.0.7`. The new Store 1.0.5 build and upload package also contain development 1.0.7; older retained Store builds contain their original development snapshot.

`scripts/install-user.ps1` now defaults to the development 1.0.7 experiment; `-Published` selects another build folder. Other desktop packaging scripts still accept `-Published` and otherwise use the legacy `dist/Peak` default, so pass the versioned build folder when using them.

## App data is outside this workspace

The desktop edition stores preferences and observations in `%LOCALAPPDATA%\UsageNotch`. The Store edition uses `%USERPROFILE%\.peak\store`. This cleanup did not delete those folders, provider login/configuration files or installed Store apps.
