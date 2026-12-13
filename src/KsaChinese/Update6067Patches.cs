using System.Reflection;
using System.Reflection.Emit;
using Brutal.ImGuiApi;
using HarmonyLib;
using KSA;

namespace KsaChinese;

internal static class WindowTitleTargets
{
    // The shorter overload forwards to this one. Localize the title once.
    internal static MethodInfo Core() => AccessTools.GetDeclaredMethods(typeof(ConsoleStyle))
        .Single(m => m.Name == "BeginWindowCore" && m.GetParameters().Any(p =>
            p.ParameterType == typeof(ConsoleCollapse).MakeByRefType()));
}

[HarmonyPatch]
public static class SignalTextPatch
{
    public static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (var name in new[] { "ControlName", "AppendLossReason", "AppendStatus", "AppendHop" })
            yield return AccessTools.Method(typeof(CommsStatusText), name);
        foreach (var name in new[] { "UpdateSignalControl", "HoldWithoutSignal", "SetEnum", "DrawCommsSection" })
            yield return AccessTools.Method(typeof(Vehicle), name);
        yield return AccessTools.Method(typeof(GaugeButtonComms), "OnHovered");
        yield return AccessTools.Method(typeof(Vehicle.ControlsLockout), "AlertIfNoFullControl");
        yield return AccessTools.Method(typeof(Vehicle.ControlsLockout), "AlertIfNoAttitudeControl");
    }

    public static string Caption(string text) =>
        Runtime.CurrentPack.Display.GetValueOrDefault("Comms|" + text, text);

    // Only the fixed fragments and the manual-control type argument are display
    // text. Leave station keys, vehicle names, celestial IDs and values alone.
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Translate(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
    {
        bool lockout = __originalMethod.DeclaringType == typeof(Vehicle.ControlsLockout);
        int matches = 0;
        bool controlName = false;
        foreach (var i in instructions)
        {
            yield return i;
            if (i.opcode == OpCodes.Ldstr && i.operand is string literal
                && (__originalMethod.Name != "SetEnum" || literal.StartsWith("Auto burn needs signal:", StringComparison.Ordinal))
                && Runtime.Packs["zh-CN"].Display.ContainsKey("Comms|" + literal)
                || controlName && i.opcode == OpCodes.Ldarg_1)
            {
                matches++;
                yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(SignalTextPatch), nameof(Caption)));
            }
            controlName = lockout && i.opcode == OpCodes.Ldstr && i.operand as string == "Manual ";
        }
        if (matches == 0 || lockout && matches != 3)
            throw new InvalidOperationException("Signal display contract changed: " + matches + " " + __originalMethod);
    }
}

[HarmonyPatch(typeof(CommsRulesUi), "DrawScaleCombo")]
public static class CommsScalePatch
{
    // The original label is reused to construct ##id. Only intercept Text.
    public static void Label(ImString label) => ImGui.Text(ExpandedUi.PlainCaption(label));

    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Translate(IEnumerable<CodeInstruction> instructions)
        => instructions.MethodReplacer(AccessTools.Method(typeof(ImGui), nameof(ImGui.Text), new[] { typeof(ImString) }),
            AccessTools.Method(typeof(CommsScalePatch), nameof(Label)));
}
