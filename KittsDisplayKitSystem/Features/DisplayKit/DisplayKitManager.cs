using DisplayKit.Elements;
using KittsDisplayKitSystem.Features.Models;
using LabApi.Features.Wrappers;
using MEC;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace KittsDisplayKitSystem.Features.DisplayKit;

public static class DisplayKitManager
{
    #region Registering
    /// <summary>
    /// Stores all registered <see cref="DisplayKitPlayer"/>s.
    /// </summary>
    internal static readonly Dictionary<Player, DisplayKitPlayer> _displayKitPlayers = [];

    public static IReadOnlyDictionary<Player, DisplayKitPlayer> DisplayKitPlayers => _displayKitPlayers;

    /// <summary>
    /// Gets an existing <see cref="DisplayKitPlayer"/> or creates one.
    /// </summary>
    /// <param name="player"><see cref="Player"/> to retrieve.</param>
    /// <returns>Corresponding <see cref="DisplayKitPlayer"/>.</returns>
    public static DisplayKitPlayer GetDisplayKit(this Player player)
    {
        if (_displayKitPlayers.TryGetValue(player, out DisplayKitPlayer displayKitPlayer))
        {
            Log.Debug("DisplayKitManager.GetDisplayKit", $"Player: {player.UserId}, Existing: true");

            return displayKitPlayer;
        }

        displayKitPlayer = new DisplayKitPlayer(player);
        _displayKitPlayers.Add(player, displayKitPlayer);

        Log.Debug("DisplayKitManager.GetDisplayKit", $"Player: {player.UserId}, Existing: false");

        return displayKitPlayer;
    }

    /// <summary>
    /// Gets an existing <see cref="DisplayKitPlayer"/> or creates one.
    /// </summary>
    /// <param name="hub"><see cref="ReferenceHub"/> to retrieve.</param>
    /// <returns>Corresponding <see cref="DisplayKitPlayer"/>.</returns>
    public static DisplayKitPlayer GetDisplayKit(this ReferenceHub hub)
    {
        DisplayKitPlayer displayKitPlayer = Player.Get(hub).GetDisplayKit();

        Log.Debug("DisplayKitManager.GetDisplayKit", $"Player: {displayKitPlayer.Player.UserId}");

        return displayKitPlayer;
    }

    /// <summary>
    /// Registers a <see cref="Player"/> to a new <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="player"><see cref="Player"/> to register.</param>
    internal static void RegisterPlayer(this Player player)
    {
        if (_displayKitPlayers.ContainsKey(player))
            return;

        _displayKitPlayers.Add(player, new DisplayKitPlayer(player));

        Log.Debug("DisplayKitManager.RegisterPlayer", $"Player: {player.UserId}");
    }

    /// <summary>
    /// Unregisters a <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="player"><see cref="Player"/> to unregister.</param>
    internal static void UnregisterPlayer(this Player player)
    {
        if (!_displayKitPlayers.TryGetValue(player, out DisplayKitPlayer displayKitPlayer))
            return;

        displayKitPlayer.RemoveAllCanvases();
        _displayKitPlayers.Remove(player);

        Log.Debug("DisplayKitManager.UnregisterPlayer", $"Player: {player.UserId}");
    }

    #endregion

    #region Helper Functions
    /// <summary>
    /// Creates a text <see cref="DisplayCanvas"/>.
    /// </summary>
    /// <param name="message">Message to show.</param>
    /// <param name="fontSize">Font size of text.</param>
    /// <param name="position">Position of the text.</param>
    /// <param name="textAlign">Alignment of the text.</param>
    /// <returns><see cref="DisplayCanvas"/> containing the configured text.</returns>
    public static DisplayCanvas CreateTextCanvas(string message, int fontSize, DisplayPosition position, TextAnchor textAlign = TextAnchor.MiddleCenter)
    {
        DisplayCanvas canvas = DisplayCanvas.Create();

        canvas.Position.Top = position.Top ?? StyleKeyword.Auto;
        canvas.Position.Left = position.Left ?? StyleKeyword.Auto;
        canvas.Position.Right = position.Right ?? StyleKeyword.Auto;
        canvas.Position.Bottom = position.Bottom ?? StyleKeyword.Auto;
        canvas.Position.Position = position.Position;

        canvas.Align.AlignContent = Align.FlexStart;
        canvas.Align.AlignItems = Align.FlexStart;

        DisplayText text = canvas.AddText(message);
        text.Text.FontSize = fontSize;
        text.Text.Align = textAlign;

        return canvas;
    }

    /// <summary>
    /// Shows text to a <see cref="Player"/>.
    /// </summary>
    /// <param name="player"><see cref="Player"/> to show text to.</param>
    /// <param name="message">Message to show.</param>
    /// <param name="fontSize">Font size of text.</param>
    /// <param name="position">Position of the text.</param>
    /// <param name="time">Remove after x seconds, won't remove if 0.</param>
    /// <param name="id">Optional canvas ID.</param>
    /// <param name="textAlign">Alignment of the text.</param>
    public static void ShowText(this Player player, string message, int fontSize, DisplayPosition position, float time = 0f, string id = null, TextAnchor textAlign = TextAnchor.MiddleCenter)
    {
        DisplayCanvas canvas = CreateTextCanvas(message, fontSize, position, textAlign);

        DisplayKitPlayer displayKit = player.GetDisplayKit();

        if (id != null)
            displayKit.RemoveCanvas(id);

        displayKit.ShowCanvas(canvas, id ?? canvas.Id.ToString());

        if (time != 0)
            canvas.RemoveAfter(time);

        Log.Debug("DisplayKitManager.ShowText", $"Player: {player.UserId}, Canvas: {canvas.Id}, Time: {time}");
    }

    /// <summary>
    /// Shows text to <see cref="Player"/>s.
    /// </summary>
    /// <param name="players"><see cref="Player"/>s to show text to.</param>
    /// <param name="message">Message to show.</param>
    /// <param name="fontSize">Font size of text.</param>
    /// <param name="position">Position of the text.</param>
    /// <param name="time">Remove after x seconds, won't remove if 0.</param>
    /// <param name="id">Optional canvas ID.</param>
    public static void ShowText(this List<Player> players, string message, int fontSize, DisplayPosition position, float time = 0f, string id = null)
    {
        foreach (Player player in players)
            player.ShowText(message, fontSize, position, time, id);

        Log.Debug("DisplayKitManager.ShowText", $"Players: {players.Count}, Canvas message: {message}");
    }

    /// <summary>
    /// Shows a canvas to a <see cref="Player"/>.
    /// </summary>
    /// <param name="player"><see cref="Player"/> to show <see cref="DisplayCanvas"/> to.</param>
    /// <param name="canvas"><see cref="DisplayCanvas"/> to show to <see cref="Player"/>.</param>
    /// <param name="time">Remove after x seconds, won't remove if 0.</param>
    /// <param name="id">Optional canvas identifier.</param>
    public static void ShowCanvas(this Player player, DisplayCanvas canvas, float time = 0f, string id = null)
    {
        DisplayKitPlayer displayKit = player.GetDisplayKit();

        displayKit.ShowCanvas(canvas, id);

        if (time != 0)
            canvas.RemoveAfter(time);

        Log.Debug("DisplayKitManager.ShowCanvas", $"Player: {player.UserId}, Canvas: {canvas.Id}, Time: {time}");
    }

    /// <summary>
    /// Shows a canvas to <see cref="Player"/>s.
    /// </summary>
    /// <param name="players">Players to show the canvas to.</param>
    /// <param name="canvas"><see cref="DisplayCanvas"/> to show.</param>
    /// <param name="time">Remove after x seconds, won't remove if 0.</param>
    /// <param name="id">Optional canvas identifier.</param>
    public static void ShowCanvas(this List<Player> players, DisplayCanvas canvas, float time = 0f, string id = null)
    {
        foreach (Player player in players)
            player.ShowCanvas(canvas, time, id);

        Log.Debug("DisplayKitManager.ShowCanvas", $"Players: {players.Count}, Canvas: {canvas.Id}");
    }

    /// <summary>
    /// Removes this <see cref="DisplayCanvas"/> after a specified duration.
    /// </summary>
    /// <param name="canvas"><see cref="DisplayCanvas"/> to remove.</param>
    /// <param name="seconds">Time in seconds before removal.</param>
    public static void RemoveAfter(this DisplayCanvas canvas, float seconds) =>
        Timing.CallDelayed(seconds, () =>
        {
            foreach (DisplayKitPlayer displayKitPlayer in DisplayKitPlayers.Values)
                if (displayKitPlayer.Canvases.TryGetValue(canvas.Id ?? 0, out DisplayCanvas existingCanvas) && existingCanvas == canvas)
                    displayKitPlayer.RemoveCanvas(canvas);

            Log.Debug("DisplayKitManager.RemoveAfter", $"Canvas: {canvas.Id}, Delay: {seconds}");
        });
    #endregion
}
