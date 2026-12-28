# BtnnBrew

**Btnn's custom Homebrew** — a faster, simpler, modern dashboard for RGH Xbox 360 consoles, designed as an alternative to Aurora.

> **Status: v0.1 console proof.** The approved v4 design now builds as a real
> `default.xex` (source in `src/BtnnBrew/`, see `src/README.md`): text-only
> boot screen, animated library with placeholder covers, layouts, colors,
> UI sounds and an FPS readout. It runs alongside Aurora — nothing about
> DashLaunch or boot config changes. Real game scanning, cover art, title
> launching and FTP are the next milestones; temperatures, disk sizes and
> IP shown in v0.1 are placeholders, not measurements. The interactive
> design prototype is still in `index.html`.

## Try the prototype

Open `index.html` in any browser, or enable GitHub Pages for this repository (Settings → Pages → deploy from `main`) and open the published page.

- Tap/click covers, or use ← / → (↑ / ↓ in Grid layout)
- Switch library layouts top-right: **Coverflow · Grid · Wheel · Showcase**
- **Settings** tab: color presets + custom accent/highlight/glow/background pickers, sound packs, boot screen replay
- Sound starts after the first tap/click (browser rule)

## Design goals

- **Games first** — big cover art, minimal text, clean modern layout
- **Fast** — library cache loads first, incremental background scanning of changed folders only, pre-scaled cover cache, only visible covers decoded
- **Fully customizable colors** — presets plus custom accent, highlight, glow and background; optional glow that follows the focused game
- **Selectable library layouts** — Coverflow, Grid, Wheel and Showcase, each with its own animation
- **Animation sounds** — move, select, back, tab, toggle, launch and boot chime, with selectable sound packs and volume
- **Boot screen** — BtnnBrew logo with *"Btnn's custom Homebrew"* and honest loading steps
- **Console info on top** — CPU/GPU temperatures, RAM usage, HDD/USB sizes and free space, console IP, kernel
- **FTP that just works with FileZilla** — starts at boot, passive mode, changeable credentials, never anonymous
- **Content management** — title updates matched by MediaID, DLC grouped per game, trainers, file manager, cover downloads that never block scrolling

## Roadmap

1. ✅ Interactive design prototype (this repo)
2. ✅ Console proof build: bootable `default.xex`, animated library, frame-time overlay (v0.1, `src/BtnnBrew/`)
3. ⬜ Launch one real game from the library
4. ⬜ Real library scan (XEX/GOD headers, TitleID/MediaID), cover cache, search/favorites/categories
5. ⬜ Content pages: DLC, title updates, trainers, file manager, FTP server tested against FileZilla
6. ⬜ Settings, themes/colors, sound packs, console info from real sensors
7. ⬜ Measured comparison vs Aurora on the same console and library (cold boot, scroll FPS, search, scan)
8. ⬜ DashLaunch default boot — only after on-console proof, Aurora stays as fallback until then

Not planned for v1: LiNK, Aurora plugin/script compatibility, ConnectX.

## Build route

v0.1 is built with the Xbox 360 Homebrew App Development Kit (.NET 10 +
Avalonia/Skia on the GPU) because it produces a real `default.xex` without
Microsoft XDK material and without Docker. A native C++ build (xexkit) is
still on the table; the frame-time readout in the proof is how that gets
decided — measured on hardware, not promised. See `src/README.md`.

## Notes

- Cover art in the prototype is placeholder artwork drawn in CSS; the console build uses each game's real cover.
- Xbox and Xbox 360 are trademarks of Microsoft. BtnnBrew is an unofficial homebrew project, not affiliated with or endorsed by Microsoft.
