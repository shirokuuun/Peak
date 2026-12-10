# Peak Store previews

## White layouts with background apps

The December 9 revision uses a white canvas, dark typography, a softened portfolio or YouTube Music screenshot, and the original sharp Peak captures. It reuses the verified 1.0.7 capture set without starting or rebuilding Peak.

```powershell
dotnet run --project tools/Peak.StorePreviews/Peak.StorePreviews.csproj -- --context artifacts/store/Peak-White-Previews-2026-12-09/new-export artifacts/store/Peak-Previews-2026-12-08/ready/native artifacts/store/Peak-White-Previews-2026-12-09/source src/UsageNotch.App/Assets/Notch.png
```

`previews/` contains the requested layouts with headlines. `store/` contains matching images without marketing headings. Both sets are 1920 × 1080 PNG. The native app layer remains separate from the background treatment. Background sources, their ImageGen prompts, and output provenance are in `artifacts/store/Peak-White-Previews-2026-12-09/source/Generation-notes.md`.

## Original landscape layouts

Renders the real controls from the approved development **1.0.7** assembly using fictional in-memory fixtures. This tool does not rebuild Peak, change versions, open native windows, run application startup, connect providers, query media sessions, install hooks, or read user data. The existing published build must be present.

```powershell
dotnet run --project tools/Peak.StorePreviews/Peak.StorePreviews.csproj -- artifacts/store/Peak-Previews-2026-12-08/ready artifacts/store/Peak-Previews-2026-12-08/source/coastal-dawn.png
```

Choose an unused output directory on subsequent runs; existing exports are preserved. The assembly can be selected with `-p:PeakAssemblyRoot=<absolute-directory>` without changing the application's version. Native controls are captured at 3×; each composed image is 1920 × 1080.

- `store/`: eight clean PNGs for the Microsoft Store screenshot fields, with upload order in the filenames.
- `promotional/`: matching compositions with headlines inspired by the user's references.
- `native/`: transparent native-control captures for other layouts.
- `captions.json`: separate Store captions, including sample-data disclosure.
- `*-contact-sheet.png`: review sheets, not Store uploads.

The app comes from its existing WPF controls. The generated landscape is only a background and sample album cover. Marketing typography uses Windows Segoe UI Variable Display. No competitor artwork or interface is reused. In-memory fixture setup uses reflection to avoid changing the application for screenshot production.

[Microsoft's screenshot guidance](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/screenshots-and-images) calls for PNG files, at least 1366 × 768 for desktop, and at most 50 MB each. It recommends 5–8 screenshots and separate captions rather than marketing overlays; use `store/` for those fields. Promotional images are separate assets, not text-free Store hero art.

## Background provenance

Created on December 8, 2026 with the built-in image-generation tool. Saved in `artifacts/store/Peak-Previews-2026-12-08/source/coastal-dawn.png`.

Final generation prompt:

> Use case: ads-marketing. Asset type: original desktop wallpaper backdrop for clean Microsoft Store screenshots of Peak, a small black Windows notch. Generate a photorealistic minimal landscape wallpaper, wide 16:9 composition, ideally 3840 x 2160. Quiet coastal hills above a silver ocean of fog at dawn. The upper 60 percent is an almost featureless muted slate-blue sky transitioning gently to a warm pale stone horizon. Low dark soft mountain silhouettes in the lower quarter, nearest ridge near bottom-right, subtle distant mist, gentle natural atmospheric depth. Restrained editorial palette of slate blue, dusty gray, warm beige and dark charcoal. Fine subtle photographic grain, serene, premium, no saturated colors, no sun disk, no stars. Main center and top must remain calm for a black app overlay. This is only the wallpaper, full bleed. Absolutely no text, no logos, no icons, no interface, no borders, no devices, no people, no buildings, no watermarks.
