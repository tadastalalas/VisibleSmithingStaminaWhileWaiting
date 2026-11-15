using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using VisibleSmithingStaminaWhileWaiting.Behaviors;
using VisibleSmithingStaminaWhileWaiting.Core;

namespace VisibleSmithingStaminaWhileWaiting;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        new Harmony(ModInfo.HarmonyId).PatchAll(typeof(SubModule).Assembly);
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
        ModSettings.Reload();
        CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
        campaignGameStarter.AddBehavior(new VSSWhileWaiting());
    }
}
