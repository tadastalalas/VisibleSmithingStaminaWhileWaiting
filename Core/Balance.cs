namespace VisibleSmithingStaminaWhileWaiting.Core;

// Gameplay numbers that are not player settings.
internal static class Balance
{
    // Stamina percent of a hero with full stamina.
    internal const int FullStaminaPercent = 100;

    // Extra time the middle screen notification stays visible.
    internal const int MiddleScreenNotificationExtraTimeMs = 2000;

    // Copy of vanilla CraftingCampaignBehavior.GetStaminaHourlyRecoveryRate (same in 1.4.7, 1.4.8 and 1.5.7). Never change.
    internal const int VanillaStaminaRecoveryBase = 5;
    internal const float VanillaStaminaRecoveryPerSmithingSkill = 0.025f;
}
