// BtnnBrew v0.1 — console proof build.
// Btnn's custom Homebrew: a faster, simpler, modern dashboard for RGH Xbox 360.
//
// This proof shows the approved v4 look on real hardware: text-only boot
// screen, animated game library (placeholder covers), layouts, colors and
// UI sounds in Settings, plain Content/System lists, and an FPS readout.
// Real game scanning, FTP, cover downloads and title launching are NOT in
// v0.1 yet — see README.md in the repository root.
using Adk360.Controls;
using Adk360.Platform;
using Avalonia;

namespace BtnnBrew;

public class App : Application
{
    public override void Initialize() => Styles.Add(new XboxTheme());
}

public static class Program
{
    public static int Main(string[] args)
    {
        // Keep the host splash (SplashScreenImage.png, text only) up until the
        // first frame is ready; the in-app boot screen takes over from there.
        SplashScreen.Hold(maxSeconds: 60);
        return XboxApp.Run<App>(() => new MainView());
    }
}
