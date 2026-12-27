// Applies the installed Who Carried mod's patches to the installed game, as its ModEntry does, and prints what its compatibility layer found.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;

static class Test
{
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    static int Main(string[] args)
    {
        string game = args[0];
        AssemblyLoadContext.Default.Resolving += (c, n) => {
            var p = Path.Combine(game, n.Name + ".dll");
            return File.Exists(p) ? c.LoadFromAssemblyPath(p) : null;
        };
        var mod = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(Path.GetDirectoryName(args[1])!, @"..\3802205096\WhoCarried.dll"));
        var harmonyType = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(game, "0Harmony.dll")).GetType("HarmonyLib.Harmony", true)!;
        var harmony = Activator.CreateInstance(harmonyType, "test")!;
        int bad = 0, good = 0;
        var classes = (Type[])mod.GetType("WhoCarried.ModEntry", true)!.GetField("PatchClasses", All)!.GetValue(null)!;
        foreach (var t in classes)
            try { var p = harmonyType.GetMethod("CreateClassProcessor", new[] { typeof(Type) })!.Invoke(harmony, new object[] { t })!; p.GetType().GetMethod("Patch")!.Invoke(p, null); good++; }
            catch (Exception ex) { bad++; Console.WriteLine($"FAIL patch {t.Name}: {ex.GetBaseException().Message}"); }
        Console.WriteLine($"patches {good}/{classes.Length}");
        // Compile every method, so a game member that no longer exists shows up.
        int methods = 0;
        foreach (var t in mod.GetTypes().Where(t => !t.ContainsGenericParameters))
            foreach (var m in t.GetMethods(All | BindingFlags.DeclaredOnly).Cast<MethodBase>().Concat(t.GetConstructors(All)).Where(m => !m.IsAbstract && !m.ContainsGenericParameters && m.GetMethodBody() != null))
                try { System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(m.MethodHandle); methods++; }
                catch (Exception ex) { bad++; Console.WriteLine($"FAIL {t.Name}.{m.Name}: {ex.GetBaseException().Message}"); }
        Console.WriteLine($"methods compiled {methods}");
        foreach (var name in new[] { "FindDamageMultiplier", "FindModifyDamage", "FindControllerMode", "FindHotkey", "FindExecuting" })
            try { Console.WriteLine($"{name}: {(mod.GetType("WhoCarried.Game.GameCompat", true)!.GetMethod(name, All)!.Invoke(null, null) == null ? "MISSING" : "ok")}"); }
            catch (Exception ex) { Console.WriteLine($"{name}: ERROR {ex.GetBaseException().Message}"); }
        return bad;
    }
}
