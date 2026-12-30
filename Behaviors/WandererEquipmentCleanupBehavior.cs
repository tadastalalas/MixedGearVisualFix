using MixedGearVisualFix.Compat;
using MixedGearVisualFix.Core;
using MixedGearVisualFix.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace MixedGearVisualFix.Behaviors;

// MGVF-FEATURE: wanderers get matching gloves and boots when a campaign is loaded and when they are created | gate: always
public class WandererEquipmentCleanupBehavior : CampaignBehaviorBase
{
    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
        CampaignEvents.HeroCreated.AddNonSerializedListener(this, OnHeroCreated);
    }

    // Nothing is saved.
    public override void SyncData(IDataStore dataStore) { }

    private static void OnSessionLaunched(CampaignGameStarter starter)
    {
        if (ModSettings.LoggingEnabled) MgvfLog.Debug($"Campaign started. Supported mods: {ModCompat.Describe()}. Items of armor mods: {ItemFamilyClassifier.GetSummary()}");

        MBReadOnlyList<Hero> heroes = Hero.AllAliveHeroes;
        for (int i = 0; i < heroes.Count; i++) SweepWanderer(heroes[i]);
    }

    private static void OnHeroCreated(Hero hero, bool isBornNaturally) => SweepWanderer(hero);

    private static void SweepWanderer(Hero? hero)
    {
        if (hero is { IsWanderer: true }) CompatibleGearSweeper.SweepCharacter(hero.CharacterObject);
    }
}
