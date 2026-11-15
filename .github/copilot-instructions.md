VisibleSmithingStaminaWhileWaiting: workspace instructions. They override the global file.

- <Prefix>: VSSW (Vssw in type names). <Root> namespace and ModuleId: VisibleSmithingStaminaWhileWaiting.
- Logger: `Diagnostics\VsswLog.cs` (Debug / Warn / Error).
- Harmony: PatchAll runs in SubModule.OnSubModuleLoad, Harmony id "visible_smithing_stamina_while_waiting" (`Core\ModInfo.cs` HarmonyId).
- `Core\ModInfo.cs` holds the ModuleId, Harmony id, file and folder names and the module root path. `Core\Balance.cs` holds the gameplay numbers.
- Saves: SyncData key "_vsswStaminaWasUsed" in `Behaviors\VSSWhileWaiting.cs`; `Data\CustomSaveDefiner.cs` base id 130572221, type 1 = CustomSmithingStaminaMapNotification.
- Kept exception: behavior class name `VSSWhileWaiting` (it is the save data id: CampaignBehaviorBase.StringId = GetType().Name). Never rename it.
- Kept exception: SyncData key "_vsswStaminaWasUsed" (not the vssw_<field> form). Never rename it.
- Kept exception: existing text ids are 13 random characters without the VSSW_ prefix. Never rename them. New ids use VSSW_ + 7 characters.
- Kept exception: class names CustomSmithingStaminaMapNotification(VM) and CustomSaveDefiner (no prefix); the notification identifier
  "custom_smithing_stamina_map_notification" must match the brush layer in `_Module\GUI\Brushes\CustomSmithingStaminaMapNotification.xml`.
- `_Module\GUI\Brushes\CustomSmithingStaminaMapNotification.xml` replaces the vanilla map notification brushes and carries compatibility
  layers/styles for other mods (Captivity Events, Artem's Assassination, LT_Education, World Events Announcer, Fourberie, Arena Overhaul Redux). Keep them.
