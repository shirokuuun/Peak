# Development 1.0.7 interaction experiment

Checked November 5, 2026. Local development build only; no Store package was rebuilt or submitted.

The Release solution builds without warnings or errors. All 216 current automated tests pass. Presence tests cover hover reveal without Alt, legacy hover-fade settings, click dismissal across presence modes, approval/question dismissal, opacity and click-through, and recovery. Pointer-state tests cover staying near indefinitely, the 2.5-second boundary, starting the wait on exit rather than on click, resetting it on re-entry, and immediate recovery.

An isolated native preview used the real MainWindow and resources with temporary preferences and no provider connections. Observed Dynamic Island and Fixed Notch opening on hover without Alt, header clicks fading the surface, remaining faded while the pointer stayed over the covered area, and restoring after moving away. An underlying test window recorded clicks while Peak was faded. The preview was closed after checking; the existing Peak instance was retained.

The native preview's temporary files are under `.research/hover-1.0.7`; its interaction log is `.research/interaction.log`. Timing boundary and re-entry checks are deterministic automated tests. Mixed-DPI displays, screen changes while dismissed, and behavior during sleep/resume remain manual checks for the experiment.

## Settings update within 1.0.7

Presence now offers only Always and When active. Always remains the default. Older On hover preferences normalize to Always while preserving opacity and fade speed. The updated Release solution builds without warnings or errors, and all 216 current tests pass. The removed hover-only cases were replaced by a saved-preference migration regression check. Hover-to-open and click-to-fade remain available in both choices.

To try the updated development build, run `dist/Peak-1.0.7/Peak.exe` or `Launch Peak.cmd`. Settings changes remain part of version 1.0.7; a new development version requires the user's explicit instruction. The user subsequently requested a Store candidate containing this development version: it is prepared as Store 1.0.5.0. See [Store verification](Store-verification.md).
