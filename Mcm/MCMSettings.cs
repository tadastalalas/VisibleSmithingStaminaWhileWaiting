using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using VisibleSmithingStaminaWhileWaiting.Core;
using VisibleSmithingStaminaWhileWaiting.Data;

namespace VisibleSmithingStaminaWhileWaiting.Mcm;

// Compiled into VisibleSmithingStaminaWhileWaiting.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "VisibleSmithingStaminaWhileWaiting";
    private const string SaveFormat = "json2";
    private const string WholeNumberFormat = "0";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyBool(Texts.Ids.ShowMessageInTheLog, Order = 0, RequireRestart = false, HintText = Texts.Ids.ShowMessageInTheLogHint)]
    [SettingPropertyGroup(Texts.Ids.GroupNotifications, GroupOrder = 0)]
    public bool ShowMessageInTheLog { get; set; } = ModConfiguration.ShowMessageInTheLogDefault;

    [SettingPropertyBool(Texts.Ids.ShowMessageOnTheScreen, Order = 1, RequireRestart = false, HintText = Texts.Ids.ShowMessageOnTheScreenHint)]
    [SettingPropertyGroup(Texts.Ids.GroupNotifications, GroupOrder = 0)]
    public bool ShowMessageOnTheScreen { get; set; } = ModConfiguration.ShowMessageOnTheScreenDefault;

    [SettingPropertyBool(Texts.Ids.ShowMessageAsPopUp, Order = 2, RequireRestart = false, HintText = Texts.Ids.ShowMessageAsPopUpHint)]
    [SettingPropertyGroup(Texts.Ids.GroupNotifications, GroupOrder = 0)]
    public bool ShowMessageAsPopUp { get; set; } = ModConfiguration.ShowMessageAsPopUpDefault;

    [SettingPropertyBool(Texts.Ids.StopWaitingWhenStaminaIsFull, Order = 0, RequireRestart = false, HintText = Texts.Ids.StopWaitingWhenStaminaIsFullHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool StopWaitingWhenStaminaIsFull { get; set; } = ModConfiguration.StopWaitingWhenStaminaIsFullDefault;

    [SettingPropertyBool(Texts.Ids.UnlimitedSmithingStamina, Order = 1, RequireRestart = false, HintText = Texts.Ids.UnlimitedSmithingStaminaHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool UnlimitedSmithingStamina { get; set; } = ModConfiguration.UnlimitedSmithingStaminaDefault;

    [SettingPropertyBool(Texts.Ids.VanillaStaminaRegenOnly, Order = 2, RequireRestart = false, HintText = Texts.Ids.VanillaStaminaRegenOnlyHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool VanillaStaminaRegenOnly { get; set; } = ModConfiguration.VanillaStaminaRegenOnlyDefault;

    [SettingPropertyBool(Texts.Ids.RegenStaminaWhileTravelling, Order = 3, RequireRestart = false, HintText = Texts.Ids.RegenStaminaWhileTravellingHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool RegenStaminaWhileTravelling { get; set; } = ModConfiguration.RegenStaminaWhileTravellingDefault;

    [SettingPropertyInteger(Texts.Ids.HoursToFullStaminaRegen, ModConfiguration.HoursToFullStaminaRegenMin, ModConfiguration.HoursToFullStaminaRegenMax, WholeNumberFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.HoursToFullStaminaRegenHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public int HoursToFullStaminaRegen { get; set; } = ModConfiguration.HoursToFullStaminaRegenDefault;

    [SettingPropertyBool(Texts.Ids.ShowNotificationsWhileTravelling, Order = 5, RequireRestart = false, HintText = Texts.Ids.ShowNotificationsWhileTravellingHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool ShowNotificationsWhileTravelling { get; set; } = ModConfiguration.ShowNotificationsWhileTravellingDefault;

    [SettingPropertyBool(Texts.Ids.ShowStaminaBarsWhileWaiting, Order = 6, RequireRestart = false, HintText = Texts.Ids.ShowStaminaBarsWhileWaitingHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool ShowStaminaBarsWhileWaiting { get; set; } = ModConfiguration.ShowStaminaBarsWhileWaitingDefault;

    [SettingPropertyBool(Texts.Ids.ShowCurrentPartysStaminaPercentWhileInTown, Order = 7, RequireRestart = false, HintText = Texts.Ids.ShowCurrentPartysStaminaPercentWhileInTownHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool ShowCurrentPartysStaminaPercentWhileInTown { get; set; } = ModConfiguration.ShowCurrentPartysStaminaPercentWhileInTownDefault;

    [SettingPropertyBool(Texts.Ids.ShowCurrentStaminaPercentWhileTravelling, Order = 8, RequireRestart = false, HintText = Texts.Ids.ShowCurrentStaminaPercentWhileTravellingHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool ShowCurrentStaminaPercentWhileTravelling { get; set; } = ModConfiguration.ShowCurrentStaminaPercentWhileTravellingDefault;

    [SettingPropertyBool(Texts.Ids.UseSmithingSkillForStaminaRegen, Order = 9, RequireRestart = false, HintText = Texts.Ids.UseSmithingSkillForStaminaRegenHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public bool UseSmithingSkillForStaminaRegen { get; set; } = ModConfiguration.UseSmithingSkillForStaminaRegenDefault;

    [SettingPropertyInteger(Texts.Ids.StaminaImmersiveRegenDivisor, ModConfiguration.StaminaImmersiveRegenDivisorMin, ModConfiguration.StaminaImmersiveRegenDivisorMax, WholeNumberFormat, Order = 10, RequireRestart = false, HintText = Texts.Ids.StaminaImmersiveRegenDivisorHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAdditional, GroupOrder = 1)]
    public int StaminaImmersiveRegenDivisor { get; set; } = ModConfiguration.StaminaImmersiveRegenDivisorDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 2)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}
