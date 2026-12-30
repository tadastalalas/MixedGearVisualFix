using HarmonyLib;
using MixedGearVisualFix.Behaviors;
using MixedGearVisualFix.Compat;
using MixedGearVisualFix.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
// ReSharper disable UnusedType.Global

namespace MixedGearVisualFix;

public class SubModule : MBSubModuleBase
{
    private Harmony? _harmony;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();

        // Every target belongs to another mod, so there is no PatchAll: Compat\ patches what is installed.
        _harmony = new Harmony(ModInfo.HarmonyId);
        ModCompat.TryApplyAll(_harmony);
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        ModSettings.Reload();
        if (gameStarterObject is not CampaignGameStarter campaignStarter) return;

        CompatibleReplacementProvider.Reset();
        campaignStarter.AddBehavior(new WandererEquipmentCleanupBehavior());
    }

    protected override void OnSubModuleUnloaded()
    {
        base.OnSubModuleUnloaded();
        _harmony?.UnpatchAll(ModInfo.HarmonyId);
    }
}
