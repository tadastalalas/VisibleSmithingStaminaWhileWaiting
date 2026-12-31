using SandBox.View.Map;
using TaleWorlds.ScreenSystem;

namespace VisibleSmithingStaminaWhileWaiting.UI;

// Adds the stamina bars to every new map screen (one per campaign or loaded save).
internal static class StaminaBarsRegistration
{
    internal static void Enable()
    {
        ScreenManager.OnPushScreen += OnPushScreen;
    }

    internal static void Disable()
    {
        ScreenManager.OnPushScreen -= OnPushScreen;
    }

    private static void OnPushScreen(ScreenBase pushedScreen)
    {
        if (pushedScreen is MapScreen mapScreen && mapScreen.GetMapView<StaminaBarsMapView>() == null)
            mapScreen.AddMapView<StaminaBarsMapView>();
    }
}
