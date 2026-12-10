# Peak — Microsoft Store edition

Choose **Settings → Appearance → Notch style** for a floating **Dynamic Island** or a **Fixed Notch** with a flat top against the screen edge and rounded lower corners. Both open smoothly with no outer outline. Peak uses Myriad Pro when available on your computer, with bundled Inter as its fallback.

Publisher: neorangel · Support: peakforwindows.support@gmail.com

Peak is a paid download for personal and workplace use. Purchase and updates are managed by Microsoft Store. No separate Peak account or activation code is required. Provider accounts and subscriptions are separate. Windows 10 version 2004 or later, or Windows 11, x64 is required. The .NET runtime is included.

## Hover and click

Rest your pointer on Peak for 650 ms to open details. Peak stays visible according to its presence and full-screen settings when you switch windows. Click its header to step aside. Click the header to fade Peak and let subsequent clicks reach the app underneath. Peak stays aside while the pointer remains in or near the area it covered, including the expanded panel. It returns after 2.5 continuous seconds away; returning sooner restarts the wait.

Presence offers Always (the default) and When active. Both support hover-to-open and click-to-fade. Earlier On hover preferences switch to Always. Settings → Out of the way controls the faded opacity and transition speed. Ctrl+Alt+U or tray → Show details brings Peak back immediately. Buttons inside Peak keep their normal actions; full-screen preferences still apply.

## Daily sections

Use the icons to open Music, Dates, Quick apps, Timer, Notes or Basketball. Use Customize sections to choose and arrange them. The Work icon at the end opens Claude and Codex usage and chats.

Music controls compatible Windows media sessions, including browser players when supported. The compact notch shows artwork and moving sound bars during playback. Pin apps for one-click opening. Timer templates start at 5, 15 and 30 minutes. Click a timer to edit its duration. Completion sounds and reminders follow Settings → Daily notification options. Dates support optional time selectors, repeat choices and reminders. Dates become locked for editing when due, while Dismiss and Delete remain available. Due dates have a distinct chime and a brief compact-notch message. Drag a pinned app toward the trash can to see it curl into the target, then release to unpin. Moving away cancels removal. Settings → Appearance controls section-tab sounds.

Basketball uses an original pixel-art court and shooter. Press Space to start, then hold Space to wind up and release to shoot. Rim and backboard rebounds affect the shot. A made basket drops through the net while the shooter celebrates, then the ball returns.

Notes, reminders and app choices are stored locally.

## Settings inside Peak

Open the settings icon in the notch or Settings from the tray menu. Settings now stays inside Peak, with a compact sidebar for Daily tools, Work connections, appearance and other preferences. Color selection, provider setup and policy reading open inline. Collapsing Peak or changing sections retains unfinished edits. Save changes applies them; Cancel discards them.

## Connect providers

Open Settings → Providers and enable the providers you use. Connection setup detects the Windows CLIs and reuses a compatible existing login. If needed, use Install & connect and complete the provider's own sign-in screen. Save changes to keep the preference.

Codex usage requires a compatible Codex Windows CLI and a ChatGPT login. API-key billing is separate. Codex task activity can observe local lifecycle logs; hook observations require Connect task activity, review and trust in Codex /hooks, and reconnecting existing chats. Peak never grants hook trust or approves tools.

Claude usage installs its bridge automatically. Sign in through the Windows Claude Code CLI with Claude Pro or Max, send a prompt and wait for a response. Restart existing Claude Code sessions to load the bridge. The Claude website or desktop app alone does not provide these quota readings.

## Local data and startup

The Store edition and its external CLI bridges use `%USERPROFILE%\.peak\store`. This per-user folder stays accessible to the CLIs without disabling Windows package virtualization. The website installer uses a different data directory. Store installation starts with new preferences; it does not import credentials or silently enable providers from an older installation.

Use one edition of Peak at a time. Exit the website/portable edition before opening the Store edition. Disconnect its provider integrations before switching editions so the same provider status line or hooks are not managed twice.

Launch at sign-in is optional and disabled initially. Windows Settings → Apps → Startup and Task Manager can disable it; Peak respects that choice. Store updates are managed by Microsoft Store. Reconnect/restart provider sessions after updating if they have already loaded the old bridge.

## Disconnect before uninstalling

Before removing the Store edition, use Settings → Privacy → Disconnect providers…, then restart existing provider sessions and exit Peak. Microsoft Store removal does not run Peak's website-installer cleanup. The copied bridge files and protected restoration information stay outside the package so provider commands do not break when it is removed.

Use Peak's privacy controls to clear retained observations and data while Peak is installed. Do not delete its restoration data before disconnecting. Peak preserves unrelated provider settings and never deletes original provider logs.

## Store submission package

An unsigned `.msix` produced for Partner Center is an upload artifact, not a public download. Microsoft signs it after certification. It cannot be installed by double-clicking as a trusted public package before that step.

Privacy: https://peakforwindows.vercel.app/privacy/
Support: https://peakforwindows.vercel.app/support/
Terms of use: see the current Terms page inside Peak under Support or Privacy. The bundled policy version is 1.2, dated December 9, 2026.
Third-party notices are included under Policies and licenses.
