using KittsDisplayKitSystem.Features.DisplayKit;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;

namespace KittsDisplayKitSystem.Features;

internal class DisplayKitEvents : CustomEventsHandler
{
    public override void OnPlayerJoined(PlayerJoinedEventArgs ev) =>
        DisplayKitManager.RegisterPlayer(ev.Player);

    public override void OnPlayerLeft(PlayerLeftEventArgs ev) =>
        DisplayKitManager.UnregisterPlayer(ev.Player);
}
