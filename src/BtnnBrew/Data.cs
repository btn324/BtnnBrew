using Avalonia.Media;

namespace BtnnBrew;

// Placeholder library for the v0.1 proof: the same 9 games as the design
// prototype, with drawn placeholder covers (no copyrighted art). The real
// scan (XEX/GOD headers, TitleID/MediaID, cover cache) replaces this list.
sealed record Game(string Title, string Sub, string Year, string Genre,
                   string Players, string Tu, Color Glow, Color Deep, Color Bright);

static class Data
{
    static Color C(string hex) => Color.Parse(hex);

    public static readonly Game[] Games =
    {
        new("FUSE", "Overstrike 9", "2013", "Action", "1-4 players", "TU 2", C("#7a4a16"), C("#120a04"), C("#ffb347")),
        new("Halo: Reach", "Noble Team", "2010", "Shooter", "1-16 players", "TU 1", C("#2c5f8a"), C("#060d16"), C("#7fd4ff")),
        new("Gears of War 3", "Brothers to the end", "2011", "Shooter", "1-10 players", "TU 6", C("#8a2c2c"), C("#160606"), C("#ff7a5c")),
        new("Red Dead Redemption", "Outlaws to the end", "2010", "Open world", "1 player", "TU 8", C("#a8641e"), C("#1a0e04"), C("#ffd27f")),
        new("Grand Theft Auto V", "Los Santos", "2013", "Open world", "1 player", "TU 27", C("#2f7a3d"), C("#07130a"), C("#9be15d")),
        new("Black Ops II", "The future is black", "2012", "Shooter", "1-18 players", "TU 18", C("#b3541e"), C("#160b04"), C("#ffab5c")),
        new("Forza Horizon", "Colorado", "2012", "Racing", "1-8 players", "TU 4", C("#7a2c8a"), C("#10061a"), C("#e07fff")),
        new("Skyrim", "Dragonborn", "2011", "RPG", "1 player", "TU 11", C("#3d6b7a"), C("#060f14"), C("#a8e6ff")),
        new("Portal 2", "Aperture", "2011", "Puzzle", "1-2 players", "TU 2", C("#1e6ba8"), C("#040f1a"), C("#5cc8ff")),
    };

    // Color presets from the prototype: accent, highlight, glow, background.
    public sealed record Preset(string Name, Color Accent, Color Highlight, Color Glow, Color Background);

    public static readonly Preset[] Presets =
    {
        new("Xbox",    C("#6fdc4e"), C("#c9f79e"), C("#2f7a3d"), C("#070a08")),
        new("Ocean",   C("#38b6ff"), C("#a8e6ff"), C("#14507a"), C("#05090f")),
        new("Violet",  C("#a86bff"), C("#e0c2ff"), C("#4a2a7a"), C("#0a0614")),
        new("Sunset",  C("#ff9a3d"), C("#ffd27f"), C("#7a4416"), C("#100806")),
        new("Crimson", C("#ff4d5e"), C("#ffb3ba"), C("#7a1622"), C("#0f0507")),
        new("Mono",    C("#e8ece8"), C("#ffffff"), C("#3a403a"), C("#080908")),
    };

    public static readonly string[] Layouts = { "Coverflow", "Grid", "Wheel", "Showcase" };
    public static readonly string[] SoundPacks = { "Premium", "Classic", "Minimal", "Off" };
    public static readonly string[] Screens = { "Library", "Content", "System", "Settings" };
}
