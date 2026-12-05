namespace Tinos.Api.Common.Graphics.Widgets;

/// <summary>Represents the position and size of a widget on its parent canvas.</summary>
public readonly struct WidgetBounds
{
    /// <summary>Gets the horizontal position of the bounds.</summary>
    public int X { get; }

    /// <summary>Gets the vertical position of the bounds.</summary>
    public int Y { get; }

    /// <summary>Gets the width of the bounds.</summary>
    public int Width { get; }

    /// <summary>Gets the height of the bounds.</summary>
    public int Height { get; }

    /// <summary>Creates bounds with the specified position and size.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public WidgetBounds(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>Determines whether a point lies within these bounds.</summary>
    /// <param name="x">The horizontal coordinate.</param>
    /// <param name="y">The vertical coordinate.</param>
    /// <returns><see langword="true"/> when the point is inside the bounds; otherwise, <see langword="false"/>.</returns>
    public bool Contains(int x, int y)
    {
        return Width > 0 && Height > 0 &&
            x >= X && (long)x < (long)X + Width &&
            y >= Y && (long)y < (long)Y + Height;
    }
}
