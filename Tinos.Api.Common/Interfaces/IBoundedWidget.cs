using Tinos.Api.Common.Graphics.Widgets;

namespace Tinos.Api.Common.Interfaces;

/// <summary>A widget that exposes its position and size as a single bounds value.</summary>
public interface IBoundedWidget : IWidget
{
    /// <summary>Gets the widget's position and size on its parent canvas.</summary>
    WidgetBounds Bounds { get; }
}
