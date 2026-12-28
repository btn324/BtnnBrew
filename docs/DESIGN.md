# XENON — RGH dashboard design (working name, unapproved)

Status: interactive design prototype delivered 2026-12-28, Botond's verdict pending.
Prototype: `files/XENON-design-prototype.html` (standalone), fragment in `hidden_files/design-prototype-fragment.html`.
Covers in the prototype are CSS placeholders; the real build uses his actual cover art.

## Direction
- Dark premium glass over an animated per-game glow (background tint follows the focused game).
- Xbox-green accent (#6fdc4e / #c9f79e), white text, no stray lines, strict symmetry (his NOYB standard).
- Library keeps Aurora's familiar coverflow idea but cleaner: focused cover larger, green focus ring + glow,
  neighbours rotated in 3D and dimmed, reflection under the focused cover, hero title/meta/actions on the left.
- Top bar: logo, Library / Content / System / Settings tabs, CPU temp, free HDD space, clock, profile avatar.
- Bottom bar: A/B/Y/X button hints, LB/RB category, LT/RT fast scroll (Aurora muscle memory preserved).

## Screens in prototype
- Library: hero + coverflow, TU-active chip, year/players, Launch (A) / Details (Y) / Favorite (X), game count, missing-cover count.
- Content: storage bars (HDD/USB), cover cache status, scan paths (incremental), title updates matched by MediaID
  with wrong ones flagged, DLC grouped per game, file manager + FTP.
- System: CPU/GPU/EDRAM/board temperatures, fan, uptime, kernel 17559, DashLaunch, IP, profile, plugins.
- Settings: boot-to-library, auto cover downloads, background music, FTP server, Guide temp overlay toggles;
  accent color swatches, cover layout, background style, boot target.

## Animation spec (for native build)
- Coverflow move ~220-280ms ease-out on console (prototype uses 560ms for phone viewing), no cuts, focus ring fades in.
- Background glow cross-fades between games (~400ms), slow ambient drift, respects reduced-motion setting.
- Screen changes: fade + slight rise. Launch button: soft pulse. Toasts slide up (Guide-style notifications).

## Performance budget (the "way faster" part)
- Cold boot to interactive library from binary cache; no network, no full rescan on boot.
- Incremental scan only (changed folders), background thread, never blocks scrolling.
- Covers pre-scaled once into a cache; only visible covers ±3 decoded, neighbours prefetched off-thread.
- Virtualized coverflow: draw ~7 covers regardless of library size; 60fps target with frame-time overlay in dev builds.
- Measure against Aurora on his console: cold boot, scroll fps, search, cover load. Claim speed only from those numbers.

## Build route (agreed in chat, unconfirmed by prototype verdict)
- Native C++ via xexkit (no Microsoft XDK), own renderer/text/image decode; .NET/Avalonia ADK rejected for runtime overhead.
- Runs alongside Aurora first; DashLaunch default only after on-console proof. LiNK/plugins/ConnectX/Aurora scripts not in v1.

## Still needed from Botond
- Verdict on the look (name, colors, layout), screenshot of his Aurora, game count, HDD/USB layout, where Aurora feels slow.

## V2 — BtnnBrew (2026-12-28, Botond's direction)
- Renamed **BtnnBrew** by Botond. Boot screen: B logo mark, "BtnnBrew", subtitle "Btnn's custom Homebrew",
  progress steps (library cache → games/covers → change check → FTP start → ready), tap to skip, replayable in Settings.
- Fully customizable colors: 6 presets (Xbox/Ocean/Violet/Sunset/Crimson/Mono) + custom pickers for accent,
  highlight, glow, background; toggle for background glow following the focused game. Applies everywhere incl. logo/covers strip.
- Selectable library animation layouts: Coverflow (3D), Grid, Wheel (arc), Showcase (big cover + strip).
  Switchable from Library top-right and Settings; arrows adapt (grid up/down = row jump).
- Animation sounds: move/select/back/tab/toggle/launch/boot chime; packs Premium/Classic/Minimal/Off + volume.
  Prototype synthesizes them (WebAudio); native build embeds real samples, same triggers.
- Console info always on top: CPU/GPU temps, RAM used/total with bar, HDD1 + USB0 size/free with bars, console IP + FTP status, kernel.
- Fast scan design: library cache loads first, incremental background scan of changed folders only, covers pre-scaled;
  prototype shows 0.38s placeholder — real number measured on his console/library.
- FTP for FileZilla: host = console IP, port 21, passive 50000-50100, user/pass (changeable, never anonymous),
  starts at boot. Native build must be tested against his FileZilla from his PC (list/upload/download/resume).
- Prototype: files/BtnnBrew-design-prototype-v2.html. Verdict pending.

## V3 — simpler, games first (2026-12-28, Botond's feedback)
- Botond: v2 had too much text, too large, games hard to see; direction otherwise "not that bad".
- V3: covers much larger and centered, hero reduced to title + one meta line + small actions at bottom-left,
  descriptions removed, console info slimmed to one small line on top (no cards/bars), smaller logo/tabs/footer,
  row descriptions stripped on Content/System/Settings. All v2 features kept (boot, colors, layouts, sounds, FTP/scan cards).
- Published as the BtnnBrew GitHub repository (README + index.html prototype + this spec) at Botond's request.

## V4 — minimal premium (2026-12-28, Botond's feedback)
- Still too much text / crowded menu in v3. V4 removes: logo mark everywhere (text-only BtnnBrew, incl. boot screen),
  library layout selector (Settings only), meta chips, Details/Favorite buttons, game count, footer hints,
  cover top strip + subtitle, avatar, USB/kernel top stats. Covers larger again.
- Other screens: no cards, plain separated lists. Boot: "BtnnBrew" text + "Btnn's custom Homebrew" + thin progress bar.
