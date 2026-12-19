using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;

namespace VisibleSmithingStaminaWhileWaiting.Compat;

// VSSW-FEATURE: Serve as Soldier: while enlisted, the lord's town, castle or village counts as the party's settlement for stamina regeneration (the mod tops up the vanilla rate Serve as Soldier gives there, never doubles it) | gate: always (Serve as Soldier 1.5.7.8+ loaded)
// Serve as Soldier hides the enlisted main party outside the lord's settlement (Hero.CurrentSettlement stays null) and, from 1.5.7.8 on,
// recovers vanilla's hourly rate there itself. Not referenced at build time: read through its public API (docs\PublicApi.md in its repo).
internal static class ServeAsSoldierCompat
{
    private const string ApiTypeName = "ServeAsSoldier.Compat.SaSPublicApi";
    private const string HostPartyPropertyName = "HostParty";
    private const string GetSnapshotMethodName = "GetSnapshot";
    private const string InsideHostPartyFieldName = "IsPlayerInsideHostParty";

    // First Serve as Soldier version that recovers smithing stamina in the lord's settlement. Older ones give none there: the travel rate stays.
    private static readonly Version MinVersion = new(1, 5, 7, 8);

    private static Func<MobileParty?>? _hostParty;
    private static MethodInfo? _getSnapshot;
    private static FieldInfo? _insideHostParty;
    private static bool _resolved;

    // The lord's settlement while the enlisted player waits hidden outside it with the lord's party (not out on a bait run or cavalry sortie); null otherwise.
    internal static Settlement? LordSettlement
    {
        get
        {
            if (!_resolved) Resolve();
            if (_hostParty?.Invoke()?.CurrentSettlement is not { } settlement || _getSnapshot == null || _insideHostParty == null) return null;
            return _getSnapshot.Invoke(null, null) is { } snapshot && _insideHostParty.GetValue(snapshot) is true ? settlement : null;
        }
    }

    private static void Resolve()
    {
        _resolved = true;
#pragma warning disable BHA0003 // Serve as Soldier is optional and not referenced at build time.
        Type? apiType = AccessTools.TypeByName(ApiTypeName);
#pragma warning restore BHA0003
        if (apiType == null)
        {
            VsswLog.Debug("Serve as Soldier not loaded: its compat is off.");
            return;
        }

        Version? version = apiType.Assembly.GetName().Version;
        if (version == null || version < MinVersion)
        {
            VsswLog.Debug($"Serve as Soldier {version} is older than {MinVersion}: its lord's settlement counts as travelling.");
            return;
        }

        MethodInfo? hostParty = AccessTools.PropertyGetter(apiType, HostPartyPropertyName);
        MethodInfo? getSnapshot = AccessTools.Method(apiType, GetSnapshotMethodName, Type.EmptyTypes);
        FieldInfo? insideHostParty = getSnapshot == null ? null : AccessTools.Field(getSnapshot.ReturnType, InsideHostPartyFieldName);
        if (hostParty is not { IsStatic: true } || hostParty.ReturnType != typeof(MobileParty) || getSnapshot is not { IsStatic: true } || insideHostParty?.FieldType != typeof(bool))
        {
            VsswLog.Warn($"Serve as Soldier {version}: {ApiTypeName}.{HostPartyPropertyName} / {GetSnapshotMethodName}().{InsideHostPartyFieldName} not found. Its lord's settlement counts as travelling.");
            return;
        }

        _hostParty = AccessTools.MethodDelegate<Func<MobileParty?>>(hostParty);
        _getSnapshot = getSnapshot;
        _insideHostParty = insideHostParty;
        VsswLog.Debug($"Serve as Soldier {version} found: the lord's settlement counts as the party's settlement.");
    }
}
