# BtnnBrew

**Btnn's custom Homebrew** — a faster, simpler, modern dashboard for RGH Xbox 360 consoles, designed as an alternative to Aurora.

> **Status: design prototype.** This repository currently contains the interactive look-and-feel prototype (`index.html`). It is not yet a console build — there is no `.xex` release yet. Scan times, temperatures, disk sizes and IP addresses shown in the prototype are placeholder examples, to be replaced by real measurements on console hardware.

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
2. ⬜ Native proof build: bootable `default.xex`, animated library, launch one real game, frame-time overlay
3. ⬜ Real library scan (XEX/GOD headers, TitleID/MediaID), cover cache, search/favorites/categories
4. ⬜ Content pages: DLC, title updates, trainers, file manager, FTP server tested against FileZilla
5. ⬜ Settings, themes/colors, sound packs, console info from real sensors
6. ⬜ Measured comparison vs Aurora on the same console and library (cold boot, scroll FPS, search, scan)
7. ⬜ DashLaunch default boot — only after on-console proof, Aurora stays as fallback until then

Not planned for v1: LiNK, Aurora plugin/script compatibility, ConnectX.

## Build route (planned)

Native C++ for the console, running alongside Aurora first. The web prototype in this repo is only for approving the look, layout, colors and sounds before the native build starts.

## Notes

- Cover art in the prototype is placeholder artwork drawn in CSS; the console build uses each game's real cover.
- Xbox and Xbox 360 are trademarks of Microsoft. BtnnBrew is an unofficial homebrew project, not affiliated with or endorsed by Microsoft.
