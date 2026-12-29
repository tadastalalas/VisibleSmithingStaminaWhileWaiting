namespace VisibleSmithingStaminaWhileWaiting.Core;

// Gameplay numbers that are not player settings.
internal static class Balance
{
    // Stamina percent of a hero with full stamina.
    internal const int FullStaminaPercent = 100;

    // Extra time the middle screen notification stays visible.
    internal const int MiddleScreenNotificationExtraTimeMs = 2000;

    // Copy of vanilla CraftingCampaignBehavior.GetStaminaHourlyRecoveryRate (checked in 1.5.7). Must always be the same as the game.
    internal const int VanillaStaminaRecoveryBase = 5;
    internal const float VanillaStaminaRecoveryPerSmithingSkill = 0.025f;
}
