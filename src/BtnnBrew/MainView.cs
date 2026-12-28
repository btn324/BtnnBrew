using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Adk360.Input;
using Adk360.Platform;

namespace BtnnBrew;

// The whole v0.1 proof UI in one view, laid out on the 1280x720 logical
// screen the kit gives us (scaled by the console where needed).
// Approved v4 look: text-only BtnnBrew, big covers, almost no text.
sealed class MainView : UserControl
{
    const double W = 1280, H = 720;
    const double CoverW = 252, CoverH = 340;

    int screen;                 // 0 Library, 1 Content, 2 System, 3 Settings
    int sel = 4;                // focused game (GTA V, as in the prototype)
    int layout;                 // index into Data.Layouts
    int preset;                 // index into Data.Presets
    int settingRow;
    readonly bool[] fav = new bool[Data.Games.Length];
    bool detailsOpen;

    readonly Canvas root = new() { Width = W, Height = H, ClipToBounds = true };
    readonly Border bg = new() { Width = W, Height = H };
    readonly Border glow = new() { Width = 900, Height = 620, CornerRadius = new CornerRadius(450) };
    readonly TextBlock[] tabs = new TextBlock[Data.Screens.Length];
    readonly TextBlock clock = Tb("", 17, Dim);
    readonly TextBlock fps = Tb("", 15, Dim);
    readonly Canvas coversLayer = new() { Width = W, Height = H };
    readonly Border[] covers = new Border[Data.Games.Length];
    readonly TextBlock[] stars = new TextBlock[Data.Games.Length];
    readonly StackPanel hero = new() { Spacing = 14 };
    readonly TextBlock heroTitle = Tb("", 40, White, bold: true);
    readonly Border launchPill = new() { CornerRadius = new CornerRadius(99), Padding = new Thickness(22, 10), HorizontalAlignment = HorizontalAlignment.Left };
    readonly StackPanel listPanel = new() { Width = 980, Spacing = 4 };
    readonly Border toast = new()
    {
        CornerRadius = new CornerRadius(99), Padding = new Thickness(26, 12),
        Background = new SolidColorBrush(Color.FromArgb(220, 10, 16, 11)),
        BorderThickness = new Thickness(1), IsVisible = false,
    };
    readonly TextBlock toastText = Tb("", 19, White, bold: true);
    readonly Border details = new()
    {
        Width = 520, CornerRadius = new CornerRadius(20), Padding = new Thickness(34, 28),
        Background = new SolidColorBrush(Color.FromArgb(235, 11, 16, 12)),
        BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
        BorderThickness = new Thickness(1), IsVisible = false,
    };
    readonly TextBlock detailsText = Tb("", 21, White);
    readonly Border boot = new() { Width = W, Height = H };
    readonly Border bootFill = new() { Height = 5, CornerRadius = new CornerRadius(3), HorizontalAlignment = HorizontalAlignment.Left };
    readonly TextBlock bootStep = Tb("", 17, Dim);
    readonly TextBlock logoBrew = Tb("Brew", 25, White, bold: true);

    // Cover animation state: x, y (center), scale, rotation, opacity.
    readonly double[,] cur = new double[Data.Games.Length, 5];
    readonly double[,] tgt = new double[Data.Games.Length, 5];

    double bootStart = -1, toastUntil, lastStickAt, lastFrameAt;
    long lastFpsFrames;
    double lastFpsAt;
    int lastClockMinute = -1;

    static readonly IBrush White = Brushes.White;
    static readonly IBrush Dim = new SolidColorBrush(Color.FromArgb(165, 240, 248, 240));
    static readonly IBrush Faint = new SolidColorBrush(Color.FromArgb(110, 240, 248, 240));

    static TextBlock Tb(string text, double size, IBrush brush, bool bold = false) => new()
    {
        Text = text, FontSize = size, Foreground = brush,
        FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
    };

    static void Place(Control c, double x, double y)
    {
        Canvas.SetLeft(c, x);
        Canvas.SetTop(c, y);
    }

    Data.Preset P => Data.Presets[preset];
    IBrush Accent => new SolidColorBrush(P.Accent);
    IBrush Highlight => new SolidColorBrush(P.Highlight);

    public MainView()
    {
        Content = root;
        root.Children.Add(bg);
        Place(glow, 620, -300);
        root.Children.Add(glow);

        // Top: BtnnBrew (text only), tabs, clock. One small info line under.
        var logo = new StackPanel { Orientation = Orientation.Horizontal };
        logo.Children.Add(Tb("Btnn", 25, White, bold: true));
        logo.Children.Add(logoBrew);
        Place(logo, 48, 34);
        root.Children.Add(logo);

        for (int i = 0; i < tabs.Length; i++)
        {
            tabs[i] = Tb(Data.Screens[i], 19, Dim, bold: true);
            Place(tabs[i], 330 + i * 150, 40);
            root.Children.Add(tabs[i]);
        }
        Place(clock, 1140, 40);
        root.Children.Add(clock);
        Place(fps, 1108, 668);
        root.Children.Add(fps);

        // Placeholder values in v0.1 (marked in System); real sensors come
        // with the scanning build. Do not present these as measured.
        var info = Tb("CPU 58°   GPU 54°   RAM 212/512 MB   HDD 412 GB free   192.168.1.42", 16, Faint);
        Place(info, 50, 78);
        root.Children.Add(info);

        root.Children.Add(coversLayer);
        BuildCovers();

        hero.Children.Add(heroTitle);
        launchPill.Child = Tb("Ⓐ  Launch", 19, new SolidColorBrush(Color.FromRgb(10, 20, 10)), bold: true);
        hero.Children.Add(launchPill);
        Place(hero, 52, 540);
        root.Children.Add(hero);

        Place(listPanel, 150, 170);
        root.Children.Add(listPanel);

        toast.Child = toastText;
        root.Children.Add(toast);
        details.Child = detailsText;
        Place(details, 380, 230);
        root.Children.Add(details);

        BuildBoot();
        root.Children.Add(boot);

        AddHandler(GamePad.ButtonDownEvent, OnButton, handledEventsToo: true);
        AddHandler(GamePad.ThumbStickMovedEvent, OnStick, handledEventsToo: true);
        XboxApp.Frame += OnFrame;

        ApplyColors();
        ComputeTargets(snap: true);
        ApplyCovers();
        // Preview/testing switch: BTNNBREW_SKIP_BOOT=1 goes straight to the library.
        if (Environment.GetEnvironmentVariable("BTNNBREW_SKIP_BOOT") == "1")
            boot.IsVisible = false;
        ShowScreen();
        Dispatcher.UIThread.Post(SplashScreen.Dismiss, DispatcherPriority.Background);
        Sounds.Play("boot");
    }

    void BuildCovers()
    {
        for (int i = 0; i < Data.Games.Length; i++)
        {
            Game g = Data.Games[i];
            var title = Tb(g.Title, 27, White, bold: true);
            title.TextWrapping = TextWrapping.Wrap;
            title.MaxWidth = CoverW - 36;
            Place(title, 18, CoverH - 86);
            stars[i] = Tb("", 26, Highlight, bold: true);
            Place(stars[i], CoverW - 44, 12);
            var inner = new Canvas { Width = CoverW, Height = CoverH };
            inner.Children.Add(title);
            inner.Children.Add(stars[i]);
            covers[i] = new Border
            {
                Width = CoverW, Height = CoverH,
                CornerRadius = new CornerRadius(16),
                BorderThickness = new Thickness(3),
                ClipToBounds = true,
                Child = inner,
                Background = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                    GradientStops =
                    {
                        new GradientStop(g.Bright, 0),
                        new GradientStop(g.Glow, .45),
                        new GradientStop(g.Deep, 1),
                    },
                },
                RenderTransformOrigin = new RelativePoint(.5, .5, RelativeUnit.Relative),
            };
            coversLayer.Children.Add(covers[i]);
        }
    }

    void BuildBoot()
    {
        var name = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        name.Children.Add(Tb("Btnn", 76, White, bold: true));
        name.Children.Add(Tb("Brew", 76, Accent, bold: true));
        var sub = Tb("B T N N ' S   C U S T O M   H O M E B R E W", 19, Dim);
        sub.HorizontalAlignment = HorizontalAlignment.Center;
        var track = new Border
        {
            Width = 340, Height = 5, CornerRadius = new CornerRadius(3),
            Background = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255)),
            HorizontalAlignment = HorizontalAlignment.Center,
            Child = bootFill,
        };
        bootStep.HorizontalAlignment = HorizontalAlignment.Center;
        var col = new StackPanel
        {
            Spacing = 22, Width = W,
            Children = { name, sub, new Border { Height = 26 }, track, bootStep },
        };
        Place(col, 0, 250);
        var canvas = new Canvas { Width = W, Height = H };
        canvas.Children.Add(col);
        boot.Child = canvas;
    }

    void ApplyColors()
    {
        bg.Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(P.Background, 0),
                new GradientStop(Color.FromArgb(255,
                    (byte)Math.Min(255, P.Background.R + 10),
                    (byte)Math.Min(255, P.Background.G + 14),
                    (byte)Math.Min(255, P.Background.B + 10)), 1),
            },
        };
        glow.Background = new RadialGradientBrush
        {
            GradientStops =
            {
                new GradientStop(Color.FromArgb(120, P.Glow.R, P.Glow.G, P.Glow.B), 0),
                new GradientStop(Color.FromArgb(0, P.Glow.R, P.Glow.G, P.Glow.B), 1),
            },
        };
        logoBrew.Foreground = Accent;
        launchPill.Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops = { new GradientStop(P.Highlight, 0), new GradientStop(P.Accent, 1) },
        };
        toast.BorderBrush = Accent;
        bootFill.Background = Accent;
        boot.Background = new SolidColorBrush(P.Background);
        for (int i = 0; i < tabs.Length; i++)
            tabs[i].Foreground = i == screen ? White : Dim;
        RefreshCoverBorders();
        if (screen != 0) BuildList();
    }

    void RefreshCoverBorders()
    {
        for (int i = 0; i < covers.Length; i++)
        {
            covers[i].BorderBrush = i == sel && screen == 0
                ? Highlight
                : new SolidColorBrush(Color.FromArgb(36, 255, 255, 255));
            stars[i].Text = fav[i] ? "★" : "";
            stars[i].Foreground = Highlight;
        }
        heroTitle.Text = Data.Games[sel].Title;
    }

    // ---- layout targets, mirroring the prototype's four layouts ----
    void ComputeTargets(bool snap = false)
    {
        int n = Data.Games.Length;
        for (int i = 0; i < n; i++)
        {
            int off = i - sel;
            if (off > n / 2) off -= n;
            if (off < -n / 2) off += n;
            int abs = Math.Abs(off);
            double x = 640, y = 372, scale = 1, rot = 0, opacity = 1;
            switch (Data.Layouts[layout])
            {
                case "Grid":
                    x = 640 + (i % 5 - 2) * 252;
                    y = 372 + (i / 5 - .5) * 292;
                    scale = i == sel ? .78 : .7;
                    break;
                case "Wheel":
                {
                    double a = off * 17 * Math.PI / 180;
                    x = 640 + Math.Sin(a) * 580;
                    y = 380 + (1 - Math.Cos(a)) * 360;
                    scale = off == 0 ? 1.04 : Math.Max(.58, .84 - abs * .09);
                    rot = off * 8;
                    opacity = abs > 3 ? 0 : off == 0 ? 1 : Math.Max(.3, .85 - abs * .16);
                    break;
                }
                case "Showcase":
                    if (off == 0) { x = 1010; y = 356; scale = 1.18; }
                    else
                    {
                        x = 640 + off * 140 - 50;
                        y = 618;
                        scale = .4;
                        opacity = abs > 3 ? 0 : .75;
                    }
                    break;
                default: // Coverflow
                    x = 640 + off * 252;
                    y = 372;
                    scale = off == 0 ? 1.05 : Math.Max(.6, .84 - abs * .1);
                    opacity = abs > 3 ? 0 : off == 0 ? 1 : Math.Max(.32, .85 - abs * .16);
                    break;
            }
            tgt[i, 0] = x; tgt[i, 1] = y; tgt[i, 2] = scale; tgt[i, 3] = rot; tgt[i, 4] = opacity;
            covers[i].ZIndex = 30 - abs;
            if (snap)
                for (int k = 0; k < 5; k++) cur[i, k] = tgt[i, k];
        }
        RefreshCoverBorders();
    }

    void ShowScreen()
    {
        bool lib = screen == 0;
        coversLayer.IsVisible = lib;
        hero.IsVisible = lib && Data.Layouts[layout] != "Grid";
        listPanel.IsVisible = !lib;
        details.IsVisible = lib && detailsOpen;
        for (int i = 0; i < tabs.Length; i++)
            tabs[i].Foreground = i == screen ? White : Dim;
        if (!lib) BuildList();
        RefreshCoverBorders();
    }

    (string Label, string Value)[] Rows() => screen switch
    {
        1 => new[]
        {
            ("Games", "9 placeholder covers"),
            ("Scanning", "next build"),
            ("Covers", "placeholder art in v0.1"),
            ("FTP for FileZilla", "next build"),
            ("Title updates / DLC", "next build"),
        },
        2 => new[]
        {
            ("CPU / GPU", "58° / 54° *"),
            ("RAM", "212 / 512 MB *"),
            ("HDD", "412 GB free *"),
            ("Console IP", "192.168.1.42 *"),
            ("Kernel", "17559"),
            ("BtnnBrew", "v0.1 proof"),
            ("* placeholder in v0.1", ""),
        },
        _ => new[]
        {
            ("Layout", Data.Layouts[layout]),
            ("Colors", P.Name),
            ("Sounds", Data.SoundPacks[Sounds.Pack]),
            ("Boot screen", "replay"),
            ("Version", "v0.1 proof"),
        },
    };

    void BuildList()
    {
        listPanel.Children.Clear();
        (string Label, string Value)[] rows = Rows();
        for (int i = 0; i < rows.Length; i++)
        {
            bool active = screen == 3 && i == settingRow;
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            var label = Tb(rows[i].Label, 23, active ? White : Dim, bold: active);
            var value = Tb(rows[i].Value, 23, active ? Highlight : Dim, bold: active);
            Grid.SetColumn(value, 1);
            grid.Children.Add(label);
            grid.Children.Add(value);
            listPanel.Children.Add(new Border
            {
                Padding = new Thickness(22, 15),
                CornerRadius = new CornerRadius(14),
                Background = active
                    ? new SolidColorBrush(Color.FromArgb(38, P.Accent.R, P.Accent.G, P.Accent.B))
                    : Brushes.Transparent,
                Child = grid,
            });
        }
    }

    void Toast(string text)
    {
        toastText.Text = text;
        toast.IsVisible = true;
        toastUntil = XboxApp.AnimationNow + 2400;
        // Measure after text is set; center it next frame too.
        Place(toast, (W - Math.Max(260, text.Length * 11.5)) / 2, 624);
    }

    void Select(int i)
    {
        int n = Data.Games.Length;
        sel = ((i % n) + n) % n;
        detailsOpen = false;
        details.IsVisible = false;
        ComputeTargets();
        Sounds.Play("move");
    }

    void ChangeSetting(int dir)
    {
        switch (settingRow)
        {
            case 0:
                layout = (layout + dir + Data.Layouts.Length) % Data.Layouts.Length;
                ComputeTargets();
                break;
            case 1:
                preset = (preset + dir + Data.Presets.Length) % Data.Presets.Length;
                ApplyColors();
                break;
            case 2:
                Sounds.Pack = (Sounds.Pack + dir + Data.SoundPacks.Length) % Data.SoundPacks.Length;
                break;
            case 3:
                if (dir != 0) { StartBoot(); return; }
                break;
        }
        Sounds.Play(settingRow == 2 ? "select" : "toggle");
        BuildList();
    }

    void StartBoot()
    {
        bootStart = XboxApp.AnimationNow;
        boot.Opacity = 1;
        boot.IsVisible = true;
        Sounds.Play("boot");
    }

    void OnButton(object? sender, GamePadButtonEventArgs e)
    {
        if (boot.IsVisible)
        {
            boot.IsVisible = false;
            bootStart = -1;
            e.Handled = true;
            return;
        }
        switch (e.Button)
        {
            case GamePadButton.LeftShoulder:
                screen = (screen + Data.Screens.Length - 1) % Data.Screens.Length;
                Sounds.Play("tab"); ShowScreen(); break;
            case GamePadButton.RightShoulder:
                screen = (screen + 1) % Data.Screens.Length;
                Sounds.Play("tab"); ShowScreen(); break;
            case GamePadButton.DPadLeft:
                if (screen == 0) Select(sel - 1);
                else if (screen == 3) ChangeSetting(-1);
                break;
            case GamePadButton.DPadRight:
                if (screen == 0) Select(sel + 1);
                else if (screen == 3) ChangeSetting(1);
                break;
            case GamePadButton.DPadUp:
                if (screen == 0 && Data.Layouts[layout] == "Grid") Select(sel - 5);
                else if (screen == 3)
                {
                    settingRow = (settingRow + 4) % 5;
                    Sounds.Play("move"); BuildList();
                }
                break;
            case GamePadButton.DPadDown:
                if (screen == 0 && Data.Layouts[layout] == "Grid") Select(sel + 5);
                else if (screen == 3)
                {
                    settingRow = (settingRow + 1) % 5;
                    Sounds.Play("move"); BuildList();
                }
                break;
            case GamePadButton.A:
                if (screen == 0)
                {
                    Sounds.Play("launch");
                    Toast($"{Data.Games[sel].Title} — launching comes in the next build");
                    try { Guide.ShowNotification($"BtnnBrew: {Data.Games[sel].Title}", 0); }
                    catch { /* notification is a bonus, never a blocker */ }
                }
                else if (screen == 3) ChangeSetting(1);
                break;
            case GamePadButton.Y:
                if (screen == 0)
                {
                    detailsOpen = !detailsOpen;
                    Game g = Data.Games[sel];
                    detailsText.Text =
                        $"{g.Title}\n{g.Sub}\n\n{g.Year} · {g.Genre} · {g.Players}\n{g.Tu} active (placeholder)\n\nDLC, title updates and trainer\narrive with the scanning build.";
                    details.IsVisible = detailsOpen;
                    Sounds.Play(detailsOpen ? "select" : "back");
                }
                break;
            case GamePadButton.X:
                if (screen == 0)
                {
                    fav[sel] = !fav[sel];
                    RefreshCoverBorders();
                    Sounds.Play("toggle");
                    Toast(fav[sel] ? $"{Data.Games[sel].Title} added to favorites"
                                  : $"{Data.Games[sel].Title} removed from favorites");
                }
                break;
            case GamePadButton.B:
                if (detailsOpen)
                {
                    detailsOpen = false;
                    details.IsVisible = false;
                    Sounds.Play("back");
                }
                else if (screen != 0)
                {
                    screen = 0;
                    Sounds.Play("back");
                    ShowScreen();
                }
                else
                {
                    Sounds.Play("back");
                    XboxApp.Exit(); // back to Aurora / dashboard
                }
                break;
            case GamePadButton.Start:
                screen = 3;
                Sounds.Play("tab");
                ShowScreen();
                break;
        }
        e.Handled = true;
    }

    void OnStick(object? sender, GamePadThumbStickMovedEventArgs e)
    {
        if (boot.IsVisible || screen != 0 || e.Side != GamePadSide.Left) return;
        double now = XboxApp.AnimationNow;
        if (now - lastStickAt < 240) return;
        if (e.XPosition > .62) { lastStickAt = now; Select(sel + 1); }
        else if (e.XPosition < -.62) { lastStickAt = now; Select(sel - 1); }
        else if (Data.Layouts[layout] == "Grid" && e.YPosition > .62) { lastStickAt = now; Select(sel - 5); }
        else if (Data.Layouts[layout] == "Grid" && e.YPosition < -.62) { lastStickAt = now; Select(sel + 5); }
    }

    void ApplyCovers()
    {
        for (int i = 0; i < covers.Length; i++)
        {
            Place(covers[i], cur[i, 0] - CoverW / 2, cur[i, 1] - CoverH / 2);
            covers[i].Opacity = cur[i, 4];
            covers[i].RenderTransform = new TransformGroup
            {
                Children =
                {
                    new ScaleTransform(cur[i, 2], cur[i, 2]),
                    new RotateTransform(cur[i, 3]),
                },
            };
        }
    }

    void OnFrame()
    {
        double now = XboxApp.AnimationNow;
        double dt = lastFrameAt == 0 ? 16.7 : Math.Clamp(now - lastFrameAt, 1, 100);
        lastFrameAt = now;

        // Boot screen: steps + thin progress bar, then fade out.
        if (bootStart < 0 && boot.IsVisible) bootStart = now;
        if (boot.IsVisible && bootStart >= 0)
        {
            double t = now - bootStart;
            string[] steps =
            {
                "Loading library…", "9 games · covers ready", "Checking for changes…",
                "Starting FTP…", "Ready",
            };
            int step = Math.Min(steps.Length - 1, (int)(t / 520));
            bootStep.Text = steps[step];
            bootFill.Width = 340 * Math.Min(1, t / 2600);
            if (t > 2900) boot.Opacity = Math.Max(0, 1 - (t - 2900) / 450);
            if (t > 3400) { boot.IsVisible = false; bootStart = -1; }
        }

        // Covers ease toward their targets (~250 ms settle, no cuts).
        double k = 1 - Math.Exp(-dt / 85);
        for (int i = 0; i < covers.Length; i++)
            for (int j = 0; j < 5; j++)
                cur[i, j] += (tgt[i, j] - cur[i, j]) * k;
        ApplyCovers();

        if (toast.IsVisible && now > toastUntil) toast.IsVisible = false;

        // FPS / frame-time readout (proof build).
        if (lastFpsAt == 0) { lastFpsAt = now; lastFpsFrames = XboxApp.Frames; }
        else if (now - lastFpsAt >= 500)
        {
            double f = (XboxApp.Frames - lastFpsFrames) * 1000.0 / (now - lastFpsAt);
            fps.Text = f > 0 ? $"{f:0} fps · {1000 / f:0.0} ms" : "";
            lastFpsAt = now;
            lastFpsFrames = XboxApp.Frames;
        }

        DateTime local = DateTime.Now;
        if (local.Minute != lastClockMinute)
        {
            lastClockMinute = local.Minute;
            clock.Text = local.ToString("HH:mm");
        }
    }
}
