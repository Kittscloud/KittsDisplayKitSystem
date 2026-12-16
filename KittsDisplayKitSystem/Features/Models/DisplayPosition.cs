using UnityEngine.UIElements;

namespace KittsDisplayKitSystem.Features.Models;

/// <summary>
/// Defines the positioning of a DisplayCanvas using its four edges.
/// Provides factory methods for creating common screen positions.
/// </summary>
/// <param name="top">Distance from the top.</param>
/// <param name="left">Distance from the left.</param>
/// <param name="right">Distance from the right.</param>
/// <param name="bottom">Distance from the bottom.</param>
public class DisplayPosition(
    StyleLength? top = null,
    StyleLength? left = null,
    StyleLength? right = null,
    StyleLength? bottom = null)
{
    /// <summary>
    /// Gets or sets the distance from the top.
    /// </summary>
    public StyleLength? Top { get; set; } = top;

    /// <summary>
    /// Gets or sets the distance from the left.
    /// </summary>
    public StyleLength? Left { get; set; } = left;

    /// <summary>
    /// Gets or sets the distance from the right.
    /// </summary>
    public StyleLength? Right { get; set; } = right;

    /// <summary>
    /// Gets or sets the distance from the bottom.
    /// </summary>
    public StyleLength? Bottom { get; set; } = bottom;

    /// <summary>
    /// Gets or sets the positioning mode of the element.
    /// Defaults to <see cref="Position.Absolute"/>.
    /// </summary>
    public Position Position { get; set; } = Position.Absolute;

    /// <summary>
    /// Creates a new custom display position.
    /// </summary>
    /// <param name="top">Distance from the top.</param>
    /// <param name="left">Distance from the left.</param>
    /// <param name="right">Distance from the right.</param>
    /// <param name="bottom">Distance from the bottom.</param>
    /// <returns>A new <see cref="DisplayPosition"/>.</returns>
    public static DisplayPosition New(
        StyleLength? top = null,
        StyleLength? left = null,
        StyleLength? right = null,
        StyleLength? bottom = null) =>
        new(top, left, right, bottom);

    /// <summary>
    /// Creates a position centered horizontally on the screen.
    /// </summary>
    /// <param name="top">Distance from the top.</param>
    /// <returns>A new centered <see cref="DisplayPosition"/>.</returns>
    public static DisplayPosition Center(StyleLength? top = null) =>
        new(
            top,
            new StyleLength(new Length(50f, LengthUnit.Percent)),
            new StyleLength(new Length(50f, LengthUnit.Percent))
        );

    /// <summary>
    /// Creates a position aligned to the left edge of the screen.
    /// </summary>
    /// <param name="top">Distance from the top.</param>
    /// <returns>A new left-aligned <see cref="DisplayPosition"/>.</returns>
    public static DisplayPosition LeftSide(StyleLength? top = null) =>
        new(
            top,
            new StyleLength(new Length(0f, LengthUnit.Percent))
        );

    /// <summary>
    /// Creates a position aligned to the right edge of the screen.
    /// </summary>
    /// <param name="top">Distance from the top.</param>
    /// <returns>A new right-aligned <see cref="DisplayPosition"/>.</returns>
    public static DisplayPosition RightSide(StyleLength? top = null) =>
        new(
            top,
            right: new StyleLength(new Length(0f, LengthUnit.Percent))
        );

    /// <summary>
    /// Creates a position aligned to the top edge of the screen.
    /// </summary>
    /// <param name="left">Distance from the left.</param>
    /// <param name="right">Distance from the right.</param>
    /// <returns>A new top-aligned <see cref="DisplayPosition"/>.</returns>
    public static DisplayPosition TopSide(StyleLength? left = null, StyleLength? right = null) =>
        new(
            new StyleLength(new Length(0f, LengthUnit.Percent)),
            left,
            right
        );

    /// <summary>
    /// Creates a position aligned to the bottom edge of the screen.
    /// </summary>
    /// <param name="left">Distance from the left.</param>
    /// <param name="right">Distance from the right.</param>
    /// <returns>A new bottom-aligned <see cref="DisplayPosition"/>.</returns>
    public static DisplayPosition BottomSide(StyleLength? left = null, StyleLength? right = null) =>
        new(
            left: left,
            right: right,
            bottom: new StyleLength(new Length(0f, LengthUnit.Percent))
        );
}