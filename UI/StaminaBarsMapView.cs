using System.Collections.Generic;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Engine.GauntletUI;
using VisibleSmithingStaminaWhileWaiting.Behaviors;
using VisibleSmithingStaminaWhileWaiting.Core;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;

namespace VisibleSmithingStaminaWhileWaiting.UI;

// VSSW-FEATURE: Stamina bars at the bottom of the screen while waiting in a town or castle after smithing: the most tired party heroes, each until full | gate: setting ShowStaminaBarsWhileWaiting
// Only shows stamina, never changes it. The layer takes no input, so clicks go through to the game's own menu.
public class StaminaBarsMapView : MapView
{
    private const string LayerName = "VsswStaminaBars";
    private const string MovieName = "VsswStaminaBars";

    // Above the menu (100), below the map bar with the time controls (202): the panel slides out from behind it.
    private const int LayerOrder = 150;

    private readonly List<Hero> _tiredHeroes = [];
    private readonly StaminaBarsVM _dataSource = new();
    private bool _isWaiting;
    private bool _isUnlimited;

    private static bool IsWaitingInTown =>
        ModSettings.ShowStaminaBarsWhileWaiting && Campaign.Current?.CurrentMenuContext?.GameMenu?.StringId == VSSWhileWaiting.TownWaitMenuId;

    protected override void CreateLayout()
    {
        base.CreateLayout();
        GauntletLayer layer = new(LayerName, LayerOrder);
        layer.LoadMovie(MovieName, _dataSource);
        Layer = layer;
        MapScreen.AddLayer(layer);
    }

    protected override void OnMapScreenUpdate(float dt)
    {
        base.OnMapScreenUpdate(dt);

        // Switched on just now or in the loaded game: fill up at once, the player may be about to enter the smithy.
        bool isUnlimited = ModSettings.UnlimitedSmithingStamina;
        if (isUnlimited && !_isUnlimited) Campaign.Current?.GetCampaignBehavior<VSSWhileWaiting>()?.KeepStaminaFull();
        _isUnlimited = isUnlimited;

        bool isWaiting = IsWaitingInTown;
        if (isWaiting && !_isWaiting) Open();
        _isWaiting = isWaiting;

        if (!_dataSource.IsShown) return;
        if (isWaiting) _dataSource.Follow(dt);
        else _dataSource.Leave(dt);
    }

    protected override void OnFinalize()
    {
        base.OnFinalize();
        _dataSource.OnFinalize();
    }

    // The heroes are chosen once per wait, so the portraits never change places.
    private void Open()
    {
        Campaign campaign = Campaign.Current;
        if (campaign.GetCampaignBehavior<VSSWhileWaiting>() is not { } behavior || campaign.GetCampaignBehavior<ICraftingCampaignBehavior>() is not { } crafting) return;
        behavior.FillTiredHeroes(_tiredHeroes);
        _dataSource.Open(_tiredHeroes, crafting);
        VsswLog.Debug("Waiting started, stamina bars shown: " + _tiredHeroes.Count + ".");
        _tiredHeroes.Clear();
    }
}
