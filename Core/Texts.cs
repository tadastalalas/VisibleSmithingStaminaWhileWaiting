using TaleWorlds.Localization;

namespace VisibleSmithingStaminaWhileWaiting.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    #region Notifications
    public static readonly TextObject NotificationTitle = new(Ids.NotificationTitle);

    // New instance every time: the round popup stores it in the save.
    internal static TextObject StaminaReplenished() => new(Ids.StaminaReplenished);

    internal static TextObject PartyStaminaPercent(int percent) => new TextObject(Ids.PartyStaminaPercent).SetTextVariable("percent", percent);
    #endregion

    internal static class Ids
    {
        // Kept exception: released ids without the VSSW_ prefix. Never rename them.
        #region Settings
        public const string ModName = "{=EuYdW1aH89JPd}Visible Smithing Stamina While Waiting";
        public const string GroupNotifications = "{=OcXCbctwrryDV}Select how you want your smithing stamina notifications to be shown:";
        public const string ShowMessageInTheLog = "{=PDnUz0EnsVJyH}Event log notification";
        public const string ShowMessageInTheLogHint = "{=3UWpkfOEaAIzL}Show smithing stamina notification in the log in the bottom-left corner of the screen.";
        public const string ShowMessageOnTheScreen = "{=4gwYs6wqtoMx9}Middle screen notification";
        public const string ShowMessageOnTheScreenHint = "{=F4b8RhAxgtqAy}Show smithing stamina notification in the top-middle part of the screen.";
        public const string ShowMessageAsPopUp = "{=W9KhHjSq0EHDc}Round popup notification";
        public const string ShowMessageAsPopUpHint = "{=wY5QrbROdk7M5}Show smithing stamina notification as a round pop up on the right side of the screen.";
        public const string GroupAdditional = "{=2wemouR6uduxG}Additional options:";
        public const string StopWaitingWhenStaminaIsFull = "{=GK78CZFIe9Dti}Stop waiting when stamina is full";
        public const string StopWaitingWhenStaminaIsFullHint = "{=yOQyJJBraA767}Hero will stop waiting when main hero stamina reaches 100%.";
        public const string UnlimitedSmithingStamina = "{=VSSW_u8Lf2Ta}Unlimited smithing stamina";
        public const string UnlimitedSmithingStaminaHint = "{=VSSW_Gy5vC1m}Refining, smelting and smithing cost no stamina, and the heroes in your party always have full stamina. There is nothing to wait for, so no stamina notifications or bars appear, and the regeneration settings are ignored. [Default: disabled]";
        public const string VanillaStaminaRegenOnly = "{=VSSW_h4Xn8Qw}Vanilla stamina regeneration only";
        public const string VanillaStaminaRegenOnlyHint = "{=VSSW_Jt6rB2y}This mod adds no smithing stamina: it recovers only in settlements, at the game's own speed. [Regenerate stamina while travelling], [Hours to replenish stamina fully] and [Immersive Stamina Regen] are ignored. Notifications still work. [Default: disabled]";
        public const string RegenStaminaWhileTravelling = "{=sO6sGMmSdvZQW}Regenerate stamina while travelling";
        public const string RegenStaminaWhileTravellingHint = "{=Z1K0iP4UAKq6c}All hero party members will regenerate smithing stamina while travelling.";
        public const string HoursToFullStaminaRegen = "{=ey3zAJ91Tj1Fk}Hours to replenish stamina fully";
        public const string HoursToFullStaminaRegenHint = "{=hkyjCW0dowCis}In how many hours any hero in party will replenish stamina from 0% to 100% while travelling. In settlements this is added to the vanilla regeneration. Ignored when [Immersive Stamina Regen] or [Vanilla stamina regeneration only] is on. [Default: 72 hours]";
        public const string ShowNotificationsWhileTravelling = "{=6qMBxn8agWxK2}Show notifications while travelling";
        public const string ShowNotificationsWhileTravellingHint = "{=zCzem6NK44Yde}Show smithing stamina recovery notifications while hero is outside of town.";
        public const string ShowStaminaBarsWhileWaiting = "{=VSSW_p3Zc7Vd}Show stamina bars while waiting";
        public const string ShowStaminaBarsWhileWaitingHint = "{=VSSW_Wk9sE5n}After smithing, while you wait in a town or castle, portraits with stamina bars slide in at the bottom of the screen. They show the heroes in your party with the least stamina and disappear when it is full. [Default: enabled]";
        public const string ShowCurrentPartysStaminaPercentWhileInTown = "{=6oTamV4M8XdZO}[Town] Show current stamina percent";
        public const string ShowCurrentPartysStaminaPercentWhileInTownHint = "{=WtDruY7sQcxsx}Show current smithing stamina percent every hour while waiting in town.";
        public const string ShowCurrentStaminaPercentWhileTravelling = "{=ErodgkpkVhxKk}[Travelling] Show current stamina percent";
        public const string ShowCurrentStaminaPercentWhileTravellingHint = "{=jLu2I19JjbY84}Show current smithing stamina percent every hour while travelling in the world.";
        public const string UseSmithingSkillForStaminaRegen = "{=s2viSnCYOMSCW}Immersive Stamina Regen";
        public const string UseSmithingSkillForStaminaRegenHint = "{=01qKs9tTnkpZk}Regenerate smithing stamina based on hero's smithing skill.{newline}Simple formula: (Smithing skill / 20) = Regeneration amount per hour. Overrides [Hours to replenish stamina fully]. In settlements the vanilla regeneration is topped up to this amount.";
        public const string StaminaImmersiveRegenDivisor = "{=eyXXNJ2r9YjOv}Immersive regeneration divisor";
        public const string StaminaImmersiveRegenDivisorHint = "{=QnNdfiTqAmiD4}A helper number to calculate how much stamina will be replenished every hour if immersive mode is selected. Higher number = longer replenishment. [Default: 20]";
        public const string GroupTechnical = "{=VSSW_q7Tn2Lx}Technical settings";
        public const string LoggingEnabled = "{=VSSW_R4mWk9d}Logging for debugging";
        public const string LoggingEnabledHint = "{=VSSW_bZ3hY8s}Logging for debugging (English only). [Default: disabled]";
        #endregion

        #region Notifications
        public const string NotificationTitle = "{=kq2Rz8Fb1LmwP}Smithing stamina is 100%";
        public const string StaminaReplenished = "{=Zqsbdz6MIc9Ex}Party's smithing stamina is replenished";
        public const string PartyStaminaPercent = "{=zdTrD1TxVpbQY}Party's stamina is {percent}%";
        #endregion
    }
}
