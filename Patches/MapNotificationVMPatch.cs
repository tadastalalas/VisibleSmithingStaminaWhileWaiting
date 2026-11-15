using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;
using VisibleSmithingStaminaWhileWaiting.UI;

namespace VisibleSmithingStaminaWhileWaiting.Patches;

// VSSW-FEATURE: Round popup notification on the map | gate: always | Postfix: adds the mod's popup to vanilla's private notification type list
[HarmonyPatch(typeof(MapNotificationVM), "PopulateTypeDictionary")]
internal static class MapNotificationVMPatch
{
    private const string ItemConstructorsFieldName = "_itemConstructors";
    private static readonly FieldInfo? ItemConstructors = AccessTools.Field(typeof(MapNotificationVM), ItemConstructorsFieldName);

    private static void Postfix(MapNotificationVM __instance)
    {
        if (__instance == null) return;
        if (ItemConstructors?.GetValue(__instance) is not Dictionary<Type, Type> dic)
        {
            VsswLog.Warn("MapNotificationVM." + ItemConstructorsFieldName + " was not found. The round popup notification cannot be shown.");
            return;
        }
        dic[typeof(CustomSmithingStaminaMapNotification)] = typeof(CustomSmithingStaminaMapNotificationVM);
    }
}
