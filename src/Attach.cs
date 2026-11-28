using System.Diagnostics;

namespace AION2Cheat.Loader;

internal static class Attach
{
    private const string Process = "aion";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
