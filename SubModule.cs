using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using VisibleSmithingStaminaWhileWaiting.Behaviors;
using VisibleSmithingStaminaWhileWaiting.Core;
using VisibleSmithingStaminaWhileWaiting.Models;
using VisibleSmithingStaminaWhileWaiting.UI;

namespace VisibleSmithingStaminaWhileWaiting;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();
        MapNotificationRegistration.Enable();
        StaminaBarsRegistration.Enable();
    }

    protected override void OnSubModuleUnloaded()
    {
        base.OnSubModuleUnloaded();
        MapNotificationRegistration.Disable();
        StaminaBarsRegistration.Disable();
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
        ModSettings.Reload();
        CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
        campaignGameStarter.AddBehavior(new VSSWhileWaiting());
        campaignGameStarter.AddModel(new VsswSmithingModel());
    }
}
