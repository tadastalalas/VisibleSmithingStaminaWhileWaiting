namespace VisibleSmithingStaminaWhileWaiting.Core;

// Gameplay numbers that are not player settings.
internal static class Balance
{
    // Stamina percent of a hero with full stamina.
    internal const int FullStaminaPercent = 100;

    // Stamina bars while waiting: only heroes below this percent, and at most this many, the most tired first.
    internal const int StaminaBarsBelowPercent = 90;
    internal const int StaminaBarsMaxHeroes = 6;

    // How much of a whole bar fills per real second when the waiting ended just as everyone got full.
    internal const float StaminaBarCatchUpPerSecond = 0.25f;

    // Real seconds a full portrait needs to slide down and close its gap. Same as VsswCloseGap in _Module\GUI\Prefabs\VsswStaminaBars.xml.
    internal const float StaminaBarLeaveSeconds = 1f;

    // Extra time the middle screen notification stays visible.
    internal const int MiddleScreenNotificationExtraTimeMs = 2000;

    // Copy of vanilla CraftingCampaignBehavior.GetStaminaHourlyRecoveryRate (checked in 1.5.7). Must always be the same as the game.
    internal const int VanillaStaminaRecoveryBase = 5;
    internal const float VanillaStaminaRecoveryPerSmithingSkill = 0.025f;
}
