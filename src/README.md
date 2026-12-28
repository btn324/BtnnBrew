# BtnnBrew source

## v0.1 console proof (`BtnnBrew/`)

Built with the [Xbox 360 Homebrew App Development Kit](https://github.com/Digiex/Xbox360ADK)
(.NET 10 + Avalonia/Skia on the console GPU). The native C++ route (xexkit)
needs Docker or a from-source libxenon toolchain; for this first proof the
ADK route was used because it builds a real `default.xex` for RGH consoles
without Microsoft XDK material. Whether the final dashboard stays on this
runtime or moves native is decided by the frame-time numbers on hardware.

### Build

Needs the .NET 10 SDK and Pillow (`pip install pillow`) for the splash
image, which is generated rather than committed, then:

```sh
python3 tools/make_splash.py
cd src/BtnnBrew
dotnet build -c Release
```

Output: `bin/Release/xbox/` — copy that whole folder to the console as
`BtnnBrew/` and launch `default.xex` from Aurora's file browser.
Aurora and DashLaunch are untouched; BtnnBrew runs alongside them.

### What's in v0.1

- Text-only boot screen: "BtnnBrew" + "Btnn's custom Homebrew" + progress bar
- Animated library, 9 placeholder games/covers, Coverflow/Grid/Wheel/Showcase
- Settings: layout, 6 color presets, sound packs (synthesized UI sounds),
  boot replay
- Plain Content/System lists; console-info values are placeholders in v0.1
- FPS / frame-time readout bottom-right (proof build)
- A = launch placeholder toast, B = back / exit to dashboard,
  Y = details, X = favorite, LB/RB = switch screen, START = Settings,
  D-pad + left stick navigate, BACK+START held = exit (kit default)

### Not in v0.1 yet

Real game scanning, real cover art, title launching, FTP server,
title updates/DLC, real temperature/RAM/disk/IP values. Those are the next
milestones — nothing in v0.1 fakes them; the screens say so.
