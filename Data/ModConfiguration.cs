using System;

namespace VisibleSmithingStaminaWhileWaiting.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
public class ModConfiguration
{
    public const bool ShowMessageInTheLogDefault = true;
    public const bool ShowMessageOnTheScreenDefault = true;
    public const bool ShowMessageAsPopUpDefault = true;
    public const bool StopWaitingWhenStaminaIsFullDefault = false;
    public const bool UnlimitedSmithingStaminaDefault = false;
    public const bool VanillaStaminaRegenOnlyDefault = false;
    public const bool RegenStaminaWhileTravellingDefault = true;
    public const int HoursToFullStaminaRegenDefault = 72;
    public const int HoursToFullStaminaRegenMin = 6;
    public const int HoursToFullStaminaRegenMax = 168;
    public const bool ShowNotificationsWhileTravellingDefault = true;
    public const bool ShowStaminaBarsWhileWaitingDefault = true;
    public const bool ShowCurrentPartysStaminaPercentWhileInTownDefault = false;
    public const bool ShowCurrentStaminaPercentWhileTravellingDefault = false;
    public const bool UseSmithingSkillForStaminaRegenDefault = true;
    public const int StaminaImmersiveRegenDivisorDefault = 20;
    public const int StaminaImmersiveRegenDivisorMin = 2;
    public const int StaminaImmersiveRegenDivisorMax = 80;
    public const bool LoggingEnabledDefault = false;

    public NotificationSettingsSection NotificationSettings { get; set; } = new();

    public AdditionalOptionsSection AdditionalOptions { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        AdditionalOptions.HoursToFullStaminaRegen = Math.Min(Math.Max(AdditionalOptions.HoursToFullStaminaRegen, HoursToFullStaminaRegenMin), HoursToFullStaminaRegenMax);
        AdditionalOptions.StaminaImmersiveRegenDivisor = Math.Min(Math.Max(AdditionalOptions.StaminaImmersiveRegenDivisor, StaminaImmersiveRegenDivisorMin), StaminaImmersiveRegenDivisorMax);
    }

    public class NotificationSettingsSection
    {
        public bool ShowMessageInTheLog { get; set; } = ShowMessageInTheLogDefault;
        public bool ShowMessageOnTheScreen { get; set; } = ShowMessageOnTheScreenDefault;
        public bool ShowMessageAsPopUp { get; set; } = ShowMessageAsPopUpDefault;
    }

    public class AdditionalOptionsSection
    {
        public bool StopWaitingWhenStaminaIsFull { get; set; } = StopWaitingWhenStaminaIsFullDefault;
        public bool UnlimitedSmithingStamina { get; set; } = UnlimitedSmithingStaminaDefault;
        public bool VanillaStaminaRegenOnly { get; set; } = VanillaStaminaRegenOnlyDefault;
        public bool RegenStaminaWhileTravelling { get; set; } = RegenStaminaWhileTravellingDefault;
        public int HoursToFullStaminaRegen { get; set; } = HoursToFullStaminaRegenDefault;
        public bool ShowNotificationsWhileTravelling { get; set; } = ShowNotificationsWhileTravellingDefault;
        public bool ShowStaminaBarsWhileWaiting { get; set; } = ShowStaminaBarsWhileWaitingDefault;
        public bool ShowCurrentPartysStaminaPercentWhileInTown { get; set; } = ShowCurrentPartysStaminaPercentWhileInTownDefault;
        public bool ShowCurrentStaminaPercentWhileTravelling { get; set; } = ShowCurrentStaminaPercentWhileTravellingDefault;
        public bool UseSmithingSkillForStaminaRegen { get; set; } = UseSmithingSkillForStaminaRegenDefault;
        public int StaminaImmersiveRegenDivisor { get; set; } = StaminaImmersiveRegenDivisorDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
