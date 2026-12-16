using DisplayKit.Elements;
using System;
using System.Collections.Generic;
using LabAPIPlayer = LabApi.Features.Wrappers.Player;

namespace KittsDisplayKitSystem.Features.DisplayKit;

public class DisplayKitPlayer
{
    #region Canvas Management
    /// <summary>
    /// Stores all canvases belonging to this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    internal readonly Dictionary<int, DisplayCanvas> Canvases = [];

    /// <summary>
    /// Initializes a new <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="player"><see cref="LabAPIPlayer"/> associated with this <see cref="DisplayKitPlayer"/>.</param>
    internal DisplayKitPlayer(LabAPIPlayer player)
    {
        Player = player;

        Log.Debug("DisplayKitPlayer.DisplayKitPlayer", $"Player: {player.UserId}");
    }

    /// <summary>
    /// Initializes a new <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="hub"><see cref="ReferenceHub"/> associated with this <see cref="DisplayKitPlayer"/>.</param>
    internal DisplayKitPlayer(ReferenceHub hub)
    {
        Player = LabAPIPlayer.Get(hub);

        Log.Debug("DisplayKitPlayer.DisplayKitPlayer", $"Player: {Player.UserId}");
    }

    /// <summary>
    /// <see cref="LabAPIPlayer"/> associated with this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    public LabAPIPlayer Player { get; }

    /// <summary>
    /// Shows a canvas to this <see cref="DisplayKitPlayer"/>.
    /// Uses the canvas's existing ID unless an ID is provided.
    /// </summary>
    /// <param name="canvas"><see cref="DisplayCanvas"/> to show.</param>
    /// <param name="id">Optional string identifier to assign to the canvas.</param>
    public void ShowCanvas(DisplayCanvas canvas, string id = null)
    {
        int canvasId;

        if (id != null)
        {
            canvasId = SerializeId(id);
            canvas.Id = canvasId;
        }
        else
        {
            canvasId = canvas.Id ?? SerializeId(Guid.NewGuid().ToString());
            canvas.Id = canvasId;
        }

        if (Canvases.TryGetValue(canvasId, out DisplayCanvas existingCanvas) && existingCanvas != canvas)
            Log.Warn("DisplayKitPlayer.ShowCanvas", $"A canvas with Id {id ?? canvasId.ToString()} already exists.");

        Canvases[canvasId] = canvas;
        canvas.Spawn(Player.ReferenceHub);
        canvas.Show(Player.ReferenceHub);

        Log.Debug("DisplayKitPlayer.ShowCanvas", $"Player: {Player.UserId}, Canvas: {canvasId}");
    }

    /// <summary>
    /// Gets a canvas belonging to this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="id">String identifier of the <see cref="DisplayCanvas"/>.</param>
    /// <returns>The <see cref="DisplayCanvas"/>, or null if it does not exist.</returns>
    public DisplayCanvas GetCanvas(string id)
    {
        DisplayCanvas canvas = GetCanvas(SerializeId(id));

        Log.Debug("DisplayKitPlayer.GetCanvas", $"ID: {id}, Found: {canvas != null}");

        return canvas;
    }

    /// <summary>
    /// Gets a canvas belonging to this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="id">Integer identifier of the <see cref="DisplayCanvas"/>.</param>
    /// <returns>The <see cref="DisplayCanvas"/>, or null if it does not exist.</returns>
    public DisplayCanvas GetCanvas(int id)
    {
        DisplayCanvas canvas = Canvases.TryGetValue(id, out DisplayCanvas result) ? result : null;

        Log.Debug("DisplayKitPlayer.GetCanvas", $"ID: {id}, Found: {canvas != null}");

        return canvas;
    }

    /// <summary>
    /// Removes a canvas belonging to this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="id">String identifier of the <see cref="DisplayCanvas"/>.</param>
    public void RemoveCanvas(string id)
    {
        RemoveCanvas(SerializeId(id));

        Log.Debug("DisplayKitPlayer.RemoveCanvas", $"ID: {id}");
    }

    /// <summary>
    /// Removes a canvas belonging to this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="id">Integer identifier of the <see cref="DisplayCanvas"/>.</param>
    public void RemoveCanvas(int id)
    {
        if (!Canvases.TryGetValue(id, out DisplayCanvas canvas))
            return;

        canvas.Hide(Player.ReferenceHub);
        canvas.Destroy();

        Canvases.Remove(id);

        Log.Debug("DisplayKitPlayer.RemoveCanvas", $"ID: {id}");
    }

    /// <summary>
    /// Removes a canvas belonging to this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    /// <param name="canvas"><see cref="DisplayCanvas"/> to remove.</param>
    public void RemoveCanvas(DisplayCanvas canvas)
    {
        if (!Canvases.TryGetValue(canvas.Id ?? 0, out DisplayCanvas existingCanvas) || existingCanvas != canvas)
            return;

        canvas.Hide(Player.ReferenceHub);
        canvas.Destroy();

        Canvases.Remove(canvas.Id ?? 0);

        Log.Debug("DisplayKitPlayer.RemoveCanvas", $"Canvas: {canvas.Id}");
    }

    /// <summary>
    /// Removes all canvases belonging to this <see cref="DisplayKitPlayer"/>.
    /// </summary>
    internal void RemoveAllCanvases()
    {
        foreach (DisplayCanvas canvas in Canvases.Values)
            canvas.Hide(Player.ReferenceHub);

        Log.Debug("DisplayKitPlayer.RemoveAllCanvases", $"Player: {Player.UserId}, Removed: {Canvases.Count}");

        Canvases.Clear();
    }
    #endregion

    #region ID Serialization
    /// <summary>
    /// Converts a string identifier into a deterministic integer identifier.
    /// </summary>
    /// <param name="id">String identifier to serialize.</param>
    /// <returns>Integer representation of the identifier.</returns>
    private static int SerializeId(string id)
    {
        int result;

        unchecked
        {
            uint hash = 2166136261;

            foreach (char character in id)
            {
                hash ^= character;
                hash *= 16777619;
            }

            result = (int)hash;
        }

        Log.Debug("DisplayKitPlayer.SerializeId", $"Input: {id}, Result: {result}");

        return result;
    }
    #endregion
}
