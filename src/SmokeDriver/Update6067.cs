using Brutal.ImGuiApi;
using Brutal.Numerics;
using KSA;

namespace KsaChineseSmoke;

public sealed partial class Driver
{
    const string Save6067 = "6067 Cross System Fixture";
    static bool showSignal;
    static readonly CommsRules testRules = new();
    static readonly SignalStatus[] failures =
        [SignalStatus.NoAntenna, SignalStatus.Occluded, SignalStatus.OutOfRange, SignalStatus.RelayUnpowered];

    // Display the native rule controls and tooltip provider in a fixture panel.
    // No live vehicle, network topology, game settings or game rules are edited.
    public static void SignalPanel()
    {
        if (!showSignal) return;
        ImGui.SetNextWindowPos(ImGui.GetMainViewport().Pos + new float2(400, 210));
        ImGui.SetNextWindowSize(new float2(770, 395));
        if (ImGui.Begin("6067###signal-fixture"u8, ImGuiWindowFlags.NoSavedSettings))
        {
            ImGui.Columns(2);
            CommsRulesUi.DrawNewGame(testRules, true);
            ImGui.Columns();
            ImGui.Separator();
            foreach (var status in failures) ImGui.Text(CommsStatusText.NoSignalTooltip(status).Localized);
            foreach (var authority in new[] { ControlAuthority.Full, ControlAuthority.AttitudeOnly, ControlAuthority.UploadedBurnsOnly })
                ImGui.Text(CommsStatusText.ControlName(authority));
        }
        ImGui.End();
    }

    void Frame6067(string mode, double elapsed)
    {
        if (elapsed < 2 + Stage * 3) return;
        var system = Universe.CurrentSystem!.Id;
        if (mode == "mismatch")
        {
            if (Stage > 0) return;
            if (LStrings.SettingsDisplayResolution.Localized != "Resolution"
                || !CommsStatusText.NoSignalTooltip(SignalStatus.NoAntenna).Localized.StartsWith("No signal:")
                || CommsStatusText.ControlName(ControlAuthority.Full) != "Full")
                throw new InvalidOperationException("English fallback failed.");
            Log("fallback-completed");
            Stage++;
            Program.Instance.RequestExit(0);
            return;
        }
        if (mode == "seed")
        {
            if (Stage != 0) return;
            if (system != "Sol") throw new InvalidOperationException("Expected Sol.");
            GameSaves.MakeUncompressedSave(Save6067);
            if (GameSaves.Find(Save6067) is null) throw new InvalidOperationException("Missing fixture save.");
            Log("6067-saved=" + system);
            Stage++;
            Program.Instance.RequestExit(0);
            return;
        }
        var marker = Path.Combine(KSA.Constants.DocumentsFolderPath, "6067-load-requested.txt");
        if (Stage == 0 && system == "Sol" && File.Exists(marker) && File.ReadAllText(marker) == Save6067)
        {
            // SaveSystemRestart launches a fresh process when the system does not fit.
            Log("6067-resumed-after-restart");
            Stage = 7;
        }
        switch (Stage)
        {
            case 0:
                if (system != "SolLite" || SaveSystemSwap.PlanLoad("Sol") != SaveLoadPlan.Swap
                    || SaveSystemSwap.PlanLoad("Fixture-Missing") != SaveLoadPlan.NotInstalled
                    || GameSaves.Find(Save6067) is null) throw new InvalidOperationException("Expected cross-system save.");
                bool babel = AppDomain.CurrentDomain.GetAssemblies().Any(x => x.GetName().Name == "KsaBabel");
                foreach (var locale in babel ? new[] { "en-US", "fr-FR", "es-ES", "ja-JP", "de-DE", "it-IT", "pt-BR", "ru-RU", "zh-CN" } : new[] { "en-US", "zh-CN" })
                {
                    Locale(locale);
                    var text = failures.Select(s => CommsStatusText.NoSignalTooltip(s).Localized).ToArray();
                    if (text.Distinct().Count() != 4 || !LStrings.AlertRestartedForVram.Format(Save6067).Contains(Save6067)
                        || (CommsStatusText.ControlName(ControlAuthority.Full) == "Full") != (locale == "en-US"))
                        throw new InvalidOperationException("Locale failed: " + locale);
                    Log("6067-locale=" + locale + " " + string.Join(" / ", text));
                }
                ContentSnapshot();
                testRules.LossLeaves = SignalLossControl.Full;
                showSignal = true;
                break;
            case 1: Shot("6067-signal"); break;
            case 2:
                showSignal = false;
                VehicleMissionPlannerWindow.Open();
                break;
            case 3: Shot("6067-planner"); break;
            case 4:
                VehicleMissionPlannerWindow.Close();
                GameSaves.Toggle();
                break;
            case 5: Shot("6067-saves"); break;
            case 6:
                GameSaves.Close();
                Log("6067-load-from=" + system);
                File.WriteAllText(marker, Save6067);
                GameSaves.LoadSaveGame(Save6067);
                break;
            case 7:
                if (system != "Sol" || Program.ControlledVehicle?.Id != "Rocket")
                {
                    if (elapsed > 85) throw new InvalidOperationException("Load timeout.");
                    return;
                }
                Shot("6067-reloaded");
                break;
            case 8:
                Log("6067-completed=" + system + "/" + Program.ControlledVehicle?.Id);
                Program.Instance.RequestExit(0);
                break;
        }
        Stage++;
    }
}
