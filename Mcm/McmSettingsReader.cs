using VisibleSmithingStaminaWhileWaiting.Core;
using VisibleSmithingStaminaWhileWaiting.Data;

namespace VisibleSmithingStaminaWhileWaiting.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool ShowMessageInTheLog() => MCMSettings.Instance?.ShowMessageInTheLog ?? ModConfiguration.ShowMessageInTheLogDefault;

    internal override bool ShowMessageOnTheScreen() => MCMSettings.Instance?.ShowMessageOnTheScreen ?? ModConfiguration.ShowMessageOnTheScreenDefault;

    internal override bool ShowMessageAsPopUp() => MCMSettings.Instance?.ShowMessageAsPopUp ?? ModConfiguration.ShowMessageAsPopUpDefault;

    internal override bool StopWaitingWhenStaminaIsFull() => MCMSettings.Instance?.StopWaitingWhenStaminaIsFull ?? ModConfiguration.StopWaitingWhenStaminaIsFullDefault;

    internal override bool UnlimitedSmithingStamina() => MCMSettings.Instance?.UnlimitedSmithingStamina ?? ModConfiguration.UnlimitedSmithingStaminaDefault;

    internal override bool VanillaStaminaRegenOnly() => MCMSettings.Instance?.VanillaStaminaRegenOnly ?? ModConfiguration.VanillaStaminaRegenOnlyDefault;

    internal override bool RegenStaminaWhileTravelling() => MCMSettings.Instance?.RegenStaminaWhileTravelling ?? ModConfiguration.RegenStaminaWhileTravellingDefault;

    internal override int HoursToFullStaminaRegen() => MCMSettings.Instance?.HoursToFullStaminaRegen ?? ModConfiguration.HoursToFullStaminaRegenDefault;

    internal override bool ShowNotificationsWhileTravelling() => MCMSettings.Instance?.ShowNotificationsWhileTravelling ?? ModConfiguration.ShowNotificationsWhileTravellingDefault;

    internal override bool ShowStaminaBarsWhileWaiting() => MCMSettings.Instance?.ShowStaminaBarsWhileWaiting ?? ModConfiguration.ShowStaminaBarsWhileWaitingDefault;

    internal override bool ShowCurrentPartysStaminaPercentWhileInTown() => MCMSettings.Instance?.ShowCurrentPartysStaminaPercentWhileInTown ?? ModConfiguration.ShowCurrentPartysStaminaPercentWhileInTownDefault;

    internal override bool ShowCurrentStaminaPercentWhileTravelling() => MCMSettings.Instance?.ShowCurrentStaminaPercentWhileTravelling ?? ModConfiguration.ShowCurrentStaminaPercentWhileTravellingDefault;

    internal override bool UseSmithingSkillForStaminaRegen() => MCMSettings.Instance?.UseSmithingSkillForStaminaRegen ?? ModConfiguration.UseSmithingSkillForStaminaRegenDefault;

    internal override int StaminaImmersiveRegenDivisor() => MCMSettings.Instance?.StaminaImmersiveRegenDivisor ?? ModConfiguration.StaminaImmersiveRegenDivisorDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
