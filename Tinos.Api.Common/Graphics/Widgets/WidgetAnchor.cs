namespace Tinos.Api.Common.Graphics.Widgets;

/// <summary>Defines how a widget responds to a change in its parent's dimensions.</summary>
public enum WidgetAnchor
{
    /// <summary>Keeps the widget at a fixed distance from the top-left of its parent.</summary>
    TopLeft,
    /// <summary>Keeps the widget at a fixed distance from the top-right of its parent.</summary>
    TopRight,
    /// <summary>Keeps the widget at a fixed distance from the bottom-left of its parent.</summary>
    BottomLeft,
    /// <summary>Keeps the widget at a fixed distance from the bottom-right of its parent.</summary>
    BottomRight,
    /// <summary>Stretches the widget horizontally and vertically to fill the available parent area.</summary>
    Fill
}
