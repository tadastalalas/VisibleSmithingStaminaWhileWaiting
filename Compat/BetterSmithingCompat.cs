using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;

namespace VisibleSmithingStaminaWhileWaiting.Compat;

// VSSW-FEATURE: Better Smithing Continued: immersive regeneration tops up the rate that mod really gives (its "Recovery rate inside towns" in a settlement, "outside towns" elsewhere, none with unlimited stamina) instead of the vanilla one, so any of its crafting stamina settings works | gate: always (Better Smithing Continued loaded)
// BSC sets vanilla's CraftingCampaignBehavior.GetStaminaHourlyRecoveryRate to 0 (Postfix) and recovers the main party's heroes itself (Postfix on HourlyTick): at its inside-towns
// multiplier while the main party is in a settlement, at the outside-towns one otherwise. Serve as Soldier 1.5.7.8+ gives the inside-towns rate in the lord's settlement too.
// Not referenced at build time: read by reflection.
internal static class BetterSmithingCompat
{
    private const string SettingsTypeName = "BetterSmithingContinued.Settings.MCMBetterSmithingSettings";
    private const string PatchesTypeName = "BetterSmithingContinued.MainFrame.Patches.CraftingCampaignBehaviorPatches";
    // MCM GlobalSettings<T>.Instance (static, on the generic base class).
    private const string InstanceName = "Instance";
    private const string InfiniteName = "InfiniteCraftingStamina";
    private const string InsideName = "CraftingStaminaRecoveryRateInsideTowns";
    private const string OutsideName = "CraftingStaminaRecoveryRateOutsideTowns";
    // BSC's own rate: vanilla's formula × multiplier, rounded (private static int (Hero, float)).
    private const string RateMethodName = "GetStaminaHourlyRecoveryRate";

    private static bool _resolved;
    private static MethodInfo? _instance;
    private static PropertyInfo? _infinite;
    private static PropertyInfo? _inside;
    private static PropertyInfo? _outside;
    private static Func<Hero, float, int>? _rate;

    // Stamina BSC gives this hero this hour: its rate at the inside-towns multiplier in a settlement, at the outside-towns one elsewhere;
    // 0 with unlimited stamina or without its settings instance (it gives none then). null = BSC not loaded, or its members not found (warned once): vanilla's rates apply.
    internal static int? HourlyRate(Hero hero, bool inSettlement)
    {
        if (!_resolved) Resolve();
        if (_rate == null || _instance == null || _infinite == null || _inside == null || _outside == null) return null;
        object? settings = _instance.Invoke(null, null);
        if (settings == null || _infinite.GetValue(settings) is true) return 0;
        float multiplier = (float)(inSettlement ? _inside : _outside).GetValue(settings);
        return Math.Max(0, _rate(hero, multiplier));
    }

    private static void Resolve()
    {
        _resolved = true;
#pragma warning disable BHA0003 // Better Smithing Continued is optional and not referenced at build time.
        Type? settingsType = AccessTools.TypeByName(SettingsTypeName);
        Type? patchesType = settingsType == null ? null : AccessTools.TypeByName(PatchesTypeName);
#pragma warning restore BHA0003
        if (settingsType == null)
        {
            VsswLog.Debug("Better Smithing Continued not loaded: its compat is off.");
            return;
        }

        MethodInfo? instance = AccessTools.PropertyGetter(settingsType, InstanceName);
        PropertyInfo? infinite = AccessTools.Property(settingsType, InfiniteName);
        PropertyInfo? inside = AccessTools.Property(settingsType, InsideName);
        PropertyInfo? outside = AccessTools.Property(settingsType, OutsideName);
        MethodInfo? rate = patchesType == null ? null : AccessTools.Method(patchesType, RateMethodName, [typeof(Hero), typeof(float)]);
        if (instance is not { IsStatic: true } || !settingsType.IsAssignableFrom(instance.ReturnType)
            || infinite?.PropertyType != typeof(bool) || inside?.PropertyType != typeof(float) || outside?.PropertyType != typeof(float)
            || rate is not { IsStatic: true } || rate.ReturnType != typeof(int))
        {
            VsswLog.Warn($"Better Smithing Continued: {SettingsTypeName}.{InstanceName} / {InfiniteName} / {InsideName} / {OutsideName} or {PatchesTypeName}.{RateMethodName}(Hero, float) not found. "
                         + "Immersive regeneration tops up the vanilla rates.");
            return;
        }

        _instance = instance;
        _infinite = infinite;
        _inside = inside;
        _outside = outside;
        _rate = AccessTools.MethodDelegate<Func<Hero, float, int>>(rate);
        VsswLog.Debug("Better Smithing Continued found: immersive regeneration tops up its recovery rates.");
    }
}
