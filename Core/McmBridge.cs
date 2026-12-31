using System;
using System.IO;
using System.Reflection;
using TaleWorlds.ModuleManager;
using VisibleSmithingStaminaWhileWaiting.Data;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;

namespace VisibleSmithingStaminaWhileWaiting.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in VisibleSmithingStaminaWhileWaiting.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "VisibleSmithingStaminaWhileWaiting.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    internal abstract bool ShowMessageInTheLog();

    internal abstract bool ShowMessageOnTheScreen();

    internal abstract bool ShowMessageAsPopUp();

    internal abstract bool StopWaitingWhenStaminaIsFull();

    internal abstract bool UnlimitedSmithingStamina();

    internal abstract bool VanillaStaminaRegenOnly();

    internal abstract bool RegenStaminaWhileTravelling();

    internal abstract int HoursToFullStaminaRegen();

    internal abstract bool ShowNotificationsWhileTravelling();

    internal abstract bool ShowStaminaBarsWhileWaiting();

    internal abstract bool ShowCurrentPartysStaminaPercentWhileInTown();

    internal abstract bool ShowCurrentStaminaPercentWhileTravelling();

    internal abstract bool UseSmithingSkillForStaminaRegen();

    internal abstract int StaminaImmersiveRegenDivisor();

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            VsswLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
