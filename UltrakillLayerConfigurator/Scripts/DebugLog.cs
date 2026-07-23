using System.Reflection;
using HarmonyLib;

namespace UltrakillLayerConfigurator.Scripts;

public static class DebugLog {
    private static readonly bool IS_DEBUG = false;

    
    public static void LogDebug(string msg) {
        if (IS_DEBUG) {
            WriteLine(msg, ConsoleColor.Cyan);
        }
    }
    public static void Log(string msg) {
        WriteLine(msg, ConsoleColor.DarkCyan);
    }

    public static void WritePrefix() {
        Write($"[{LayerPlugin.ModName}]: ", ConsoleColor.DarkCyan);
    }
    private static void Write(string msg, ConsoleColor color) {
        Type consoleManagerType = AccessTools.TypeByName("BepInEx.ConsoleManager");
        MethodInfo setColor = AccessTools.Method(consoleManagerType, "SetConsoleColor");
        PropertyInfo consoleStreamProperty = AccessTools.Property(consoleManagerType, "ConsoleStream");
        TextWriter consoleStream = (TextWriter)consoleStreamProperty.GetValue(null);
        
        setColor.Invoke(null, new object[] { color });
        consoleStream?.Write(msg);
        setColor.Invoke(null, new object[] { ConsoleColor.Gray });
    }

    public static void WriteLine(string msg, ConsoleColor color) {
        WritePrefix();
        Write(msg + "\n", color);
    }

    public static void WarnDebug(string msg) {
        if (IS_DEBUG) {
            WriteLine("(WARNING) " + msg, ConsoleColor.DarkYellow);
        }
    }
    public static void Warn(string msg) {
        WriteLine("(WARNING) " + msg, ConsoleColor.Yellow);
    }
    public static void Error(string msg) {
        WriteLine("(ERROR) " + msg, ConsoleColor.Red);
    }
}
