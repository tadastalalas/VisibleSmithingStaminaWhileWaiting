# VisibleSmithingStaminaWhileWaiting — Features

| Feature | Gate | File |
|---|---|---|
| Notification when the whole party's smithing stamina is full (log, middle screen, round popup), only after stamina was really spent | setting:ShowMessageInTheLog / ShowMessageOnTheScreen / ShowMessageAsPopUp | `Behaviors\VSSWhileWaiting.cs` |
| Notifications also while travelling (not only in town) | setting:ShowNotificationsWhileTravelling | `Behaviors\VSSWhileWaiting.cs` |
| Stop waiting in town when stamina is full | setting:StopWaitingWhenStaminaIsFull | `Behaviors\VSSWhileWaiting.cs` |
| Party regenerates smithing stamina while travelling | setting:RegenStaminaWhileTravelling | `Behaviors\VSSWhileWaiting.cs`, `Behaviors\Utilities.cs` |
| Regeneration by hours to full stamina | setting:HoursToFullStaminaRegen | `Behaviors\VSSWhileWaiting.cs` |
| Immersive regeneration by smithing skill (tops up vanilla in settlements) | setting:UseSmithingSkillForStaminaRegen (+ StaminaImmersiveRegenDivisor) | `Behaviors\VSSWhileWaiting.cs`, `Core\Balance.cs` |
| Hourly party stamina percent (lowest hero) | setting:ShowCurrentPartysStaminaPercentWhileInTown / ShowCurrentStaminaPercentWhileTravelling | `Behaviors\VSSWhileWaiting.cs` |
| Round popup on the map (type registration, VM, saved data) | always | `Patches\MapNotificationVMPatch.cs`, `UI\CustomSmithingStaminaMapNotification.cs`, `UI\CustomSmithingStaminaMapNotificationVM.cs`, `Data\CustomSaveDefiner.cs`, `_Module\GUI\` |
| Settings: MCM when loaded, otherwise ModConfiguration.xml | always | `Core\ModSettings.cs`, `Data\MCMSettings.cs`, `Data\ModConfiguration.cs`, `_Module\ModConfiguration.xml` |
| Log file (problems always, debug lines only when enabled) | setting:LoggingEnabled | `Diagnostics\VsswLog.cs`, `Core\ModInfo.cs` |
| Localization (English + 12 languages) | — | `Core\Texts.cs`, `_Module\ModuleData\Languages\` |
