# Peak for Windows

Peak is a paid app for personal and workplace use. No separate Peak account or activation code is required. Provider accounts and subscriptions remain separate.

Publisher: neorangel

Support: peakforwindows.support@gmail.com

Website: https://peakforwindows.vercel.app

Official downloads: https://github.com/shirokuuun/Peak-releases/releases

## Install or run

Windows 10 version 2004 or later, or Windows 11, x64. The complete package includes .NET; a separate runtime installation is not required.

- Installer: run the official Setup.exe. Installs for your Windows user under LocalAppData/Programs/Peak and adds a Start menu shortcut. Administrator access is not needed.
- Portable: extract the entire ZIP to a folder you own, then run Peak/Peak.exe. Keep all files together, including bridge, Policies and licenses. Peak.exe alone is incomplete. Preferences still use LocalAppData/UsageNotch to preserve upgrades.

Version 1.0.1 is unsigned. Windows may show a publisher or reputation warning. Verify the download source and the published SHA-256 checksum, and follow your organization's software policy. A matching checksum establishes file consistency, not a trusted publisher signature. Do not disable Windows protections to install Peak.

## Hover and click

Hover over Peak to reveal it and open details. No Alt key is needed. Click the header to fade Peak and let subsequent clicks reach your work underneath. It stays aside while the pointer remains in or near the area it covered, including the expanded panel, and returns after 2.5 continuous seconds away. Returning sooner restarts the wait. Buttons inside Peak keep their normal actions.

Settings > Out of the way controls the faded opacity and transition speed. Ctrl+Alt+U or tray > Show details brings Peak back immediately. Full-screen and presence preferences still apply. The prior Store 1.0.5 candidate predates Daily mode.

## Work and Daily

New installations open Daily. Switch modes from the expanded header or tray menu. **Settings → Daily** lets you show, hide and reorder Music, Apps, Timer, Dates and Notes. Media controls work with players that expose Windows media sessions. Use the timer arrows to choose a 5-, 15-, or 30-minute template. Click the digits to change its duration, then press Enter or Save. Timers and reminders alert while Peak runs and catch up after sleep or restart.

## Connect your providers

Providers start disabled. Read Privacy in Settings, then turn on the usage switches for the providers you use. Peak checks installations and existing logins automatically. No terminal commands are needed for the normal connection flow.

- Codex: enable Codex usage. If missing, choose Install & connect for the official Windows Codex CLI installer. If signed out, choose Sign in & connect and finish ChatGPT sign-in in your browser. Peak respects the CLI's existing credential store. API-key billing does not supply personal subscription limits.
- Claude: enable Claude usage. Peak installs its status-line bridge automatically while preserving previous output and a protected restoration backup. Install & connect opens the official Windows Claude Code installer if missing. Open Claude Code, sign in with Pro or Max, then send a prompt and wait for its response. Restart existing sessions to load the bridge. The chat website/desktop app alone and API-key accounts do not supply these limits.
- Click Save changes to keep usage enabled. Peak refreshes automatically. Install, sign-in and bridge actions apply immediately; canceling preferences does not undo them.
- Codex tasks: enable task activity and choose Connect task activity. Review and trust Peak hooks in Codex /hooks and reconnect existing chats. Peak observes requests; approvals stay in your provider tool. Claude task or approval monitoring is not included.

If setup cannot find a CLI after installation, restart Peak and check codex --version or claude --version in a new PowerShell window. Missing readings are unknown, not zero. Claude's project-level statusLine settings can override the user-level bridge. Help: https://peakforwindows.vercel.app/download/#setup

Right-click Peak's tray icon for Settings or Exit. The default reveal shortcut is Ctrl+Alt+U. Choose another in Settings if it conflicts. For sample data, run Peak.exe --demo; normal startup always uses the providers you enable.

## Update, privacy and uninstall

Updates are manual. Exit Peak and existing provider CLI sessions first. Install the newer complete installer in the same location, or replace the entire portable folder. Never copy only Peak.exe over an older package. Keep your preferences and restoration backups.

Settings > Privacy can disconnect providers or clear observations. Original provider logs and unrelated settings are preserved. Owned task events and Claude snapshots are bounded to seven days and 10 MiB per observation folder. No Peak telemetry or automatic diagnostic uploads.

Uninstall the installed version through Windows Settings. The uninstaller safely disconnects integrations and offers complete local-data deletion. Preferences remain unless you choose deletion. For portable removal, first disconnect providers in Peak and turn off launch at sign-in, exit Peak, then remove its extracted folder. If you also want to remove local data, close provider sessions and run Peak.exe --delete-local-data before deleting the package. Cleanup stops on an unsafe restoration and preserves backups.

An old paid-license file is ignored and never used for access or contacted by this release. Only explicit complete local-data deletion removes it.

Read the complete Terms, Privacy and Third-party-notices documents in Policies. Full dependency license texts are in licenses. Do not redistribute this paid release without the publisher's permission; share the official Store listing instead. Peak's source code is not licensed as open source by these terms of use.
