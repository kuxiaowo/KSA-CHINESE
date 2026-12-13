using System.Text.Json;
using HarmonyLib;
using KSA;
using KsaChinese;

internal static partial class Program
{
    static void Update6067Checks()
    {
        var original = Runtime.SelectedLocale;
        using var log = JsonDocument.Parse(File.ReadAllText(Path.Combine(Game, "Content/Versions/v2026.12.X.6067.json")));
        var lines = log.RootElement.GetProperty("commits").EnumerateArray()
            .SelectMany(c => c.GetProperty("lines").EnumerateArray()).Select(l => l.GetString()!).ToArray();
        Check(lines.Length == 281 && lines.Distinct().Count() == 268, "6067 更新日志行数及去重");
        Check(!LanguagePlugin.SupportsGameVersion("2026.11.25.5949") && !LanguagePlugin.SupportsGameVersion("2026.12.7.6068"),
            "6067 拒绝 5949 及相邻未知版本");
        var bad = Path.Combine(Fixture, "unexpected.json");
        File.WriteAllText(bad, JsonSerializer.Serialize(new { files = new Dictionary<string,string> { ["KSA.dll"] = new string('0', 64) } }));
        bool rejected = false;
        try { Compatibility.Validate(Game, bad); } catch (InvalidDataException) { rejected = true; }
        Check(rejected, "6067 文件存在但哈希不同，拒绝加载");
        foreach (var locale in Runtime.Packs.Keys)
        {
            Runtime.ApplyLanguage(locale);
            bool en = locale == "en-US";
            if (!en) Check(lines.All(Runtime.CurrentPack.History.ContainsKey) && Runtime.CurrentPack.Native.Count == 556
                && !Runtime.CurrentPack.Native.ContainsKey("SettingsTabsId")
                && !Runtime.CurrentPack.Native.ContainsKey("EditorHistoryMission"), "6067 日志与原生键 " + locale);
            Check(LStrings.VehicleMissionStartLaunch.Format("Name-42").Contains("Name-42")
                && LStrings.TransferPlannerUseInMission.Format(123, 42).Contains("123"), "6067 任务变量 " + locale);
            Check((CommsStatusText.ControlName(ControlAuthority.Full) == "Full") == en
                && (CommsStatusText.ControlName(ControlAuthority.AttitudeOnly) == "Attitude only") == en
                && (CommsStatusText.ControlName(ControlAuthority.UploadedBurnsOnly) == "Uploaded burns only") == en,
                "6067 控制权限 " + locale);
            foreach (var status in new[] { SignalStatus.OutOfRange, SignalStatus.NoAntenna, SignalStatus.RelayUnpowered, SignalStatus.Occluded })
            {
                var signal = new CommsSignal(status, null, null, null, 0);
                var reason = new Core.SpanBuilder(new char[128]);
                CommsStatusText.AppendLossReason(in signal, ref reason);
                var tooltip = CommsStatusText.NoSignalTooltip(status).Localized;
                Check(reason.Written.Length > 0 && tooltip.StartsWith("No signal:") == en
                    && (locale != "zh-CN" || tooltip.StartsWith("无信号")), "6067 失联提示 " + status + " " + locale);
            }
            ExpandedUi.Enter(AccessTools.Method(typeof(CommsRulesUi), "DrawNewGame"));
            try
            {
                var label = ExpandedUi.Menu("Full");
                Check(Hash(label, 77) == Hash("###Full", 77) && label.StartsWith(CommsStatusText.ControlName(ControlAuthority.Full) + "###"),
                    "6067 失联规则作用域与 ID " + locale);
            }
            finally { ExpandedUi.Leave(); }
        }
        Runtime.ApplyLanguage(original);
    }
}
