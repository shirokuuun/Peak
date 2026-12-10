# Peak social video

An original 24-second social launch film for Peak, using the approved development 1.0.7 interface. No Peak application code, build, launch path, or product version is changed.

## Preview and render

Run these commands from this folder:

```powershell
npm ci
npm run audio
npm run dev
npm run lint
npx remotion render Peak-Social-Wide ../../artifacts/social/2026-12-10/Peak-Social-Wide.mp4 --codec=h264 --crf=18 --pixel-format=yuv420p --audio-codec=aac
npx remotion render Peak-Social-Vertical ../../artifacts/social/2026-12-10/Peak-Social-Vertical.mp4 --codec=h264 --crf=18 --pixel-format=yuv420p --audio-codec=aac
```

The two compositions are 1920 x 1080 and 1080 x 1920, both 30 fps. They have independently composed layouts, rather than a crop of the landscape export. The current Studio is at http://localhost:3136.

## Editing

`src/Composition.tsx` contains the story timing and per-scene copy. Scene instances have authored timeline nodes with inline timing. `src/Scenes.tsx` holds the layout and original animation. `src/Elements.tsx` holds type animation, native captures, branding, and the decorative equalizer.

Select a feature scene in Studio to change its headline, supporting text, native image, background, or duration. `Feature-detail` is a connected standalone timeline for inspecting the shared feature scene. Headline and native-image entrance animations are separately selectable. Responsive placement and the procedurally generated equalizer are code-controlled; they are not independently draggable visual keyframes. Native interface captures are flattened images, so their internal controls cannot be edited in Studio.

## Story

| Seconds | Scene |
| --- | --- |
| 0-3 | Your day. One small notch. Tool symbols gather into Peak. |
| 3-6 | Meet Peak. Compact notch shown against a desktop silhouette. |
| 6-9 | Music controls. |
| 9-10.5 | Focus timer. |
| 10.5-12 | Local scratchpad. |
| 12-15.5 | Codex and Claude remaining usage. |
| 15.5-19 | Codex task activity and attention requests. |
| 19-21 | Small by design. |
| 21-24 | Brand and Discover Peak invitation. |

## Asset provenance

- Native controls: copied unchanged from `../../artifacts/store/Peak-Previews-2026-12-08/ready/native/`. The capture tool documentation identifies these as actual controls from the approved 1.0.7 build with fictional in-memory fixtures. No real account data appears.
- Logo: `../../src/UsageNotch.App/Assets/Notch.png`.
- Inter font: bundled Peak font files, with license in `public/fonts/LICENSE.txt`.
- Sample album artwork is part of the existing capture. Its generation provenance is documented in `../Peak.StorePreviews/README.md`.
- Soundtrack and transition accents: original deterministic oscillator/noise synthesis in `scripts/make-audio.mjs`. No external tracks or samples.
- Reference posts: https://x.com/adrianabelarde/status/2124762015684337872 and https://x.com/adrianabelarde/status/2096468750782615955. Their text and static thumbnails were inspected, but both players reported unavailable media. The film is an independent interpretation of concise product-first marketing, not a reconstruction of unseen animation. No source video, audio, or artwork is reused.

The video is a product introduction with sample data, not a real-time screen recording. It makes no pricing or release-availability claim. The publication destination belongs in the accompanying post, after the creator selects a live landing page or store link.
