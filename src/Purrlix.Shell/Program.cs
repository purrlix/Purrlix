using Purrlix.Shell;

namespace Purrlix.Shell;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--render-sounds")
        {
            Directory.CreateDirectory(args[1]); foreach (var n in Purrlix.Core.Sound.Synth.Names) Purrlix.Core.Sound.Synth.WriteWav(Path.Combine(args[1], n + ".wav"), Purrlix.Core.Sound.Synth.Render(n));
            return 0;
        }
        try { return args.Contains("--preview") || args.Contains("--core") ? Preview.Run(args) : App.Run(args); }
        catch (Exception e) { Log.Error("fatal", e); return 1; }
    }
}
