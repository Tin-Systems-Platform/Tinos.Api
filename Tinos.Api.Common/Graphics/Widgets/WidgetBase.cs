using Cosmos.Kernel.System.Graphics;
using Tinos.Api.Common.Interfaces;

namespace Tinos.Api.Common.Graphics.Widgets;

/// <summary>Provides shared bounds, visibility, layout, and dirty-state behavior for widgets.</summary>
public abstract class WidgetBase : IBoundedWidget
{
    private int _x;
    private int _y;
    private int _width;
    private int _height;
    private bool _isDirty = true;

    /// <summary>Gets or sets the horizontal position of the widget.</summary>
    public int X
    {
        get => _x;
        set { if (_x != value) { _x = value; MarkDirty(); } }
    }

    /// <summary>Gets or sets the vertical position of the widget.</summary>
    public int Y
    {
        get => _y;
        set { if (_y != value) { _y = value; MarkDirty(); } }
    }

    /// <summary>Gets or sets the widget width in pixels.</summary>
    public int Width
    {
        get => _width;
        set { int next = value < 0 ? 0 : value; if (_width != next) { _width = next; MarkDirty(); } }
    }

    /// <summary>Gets or sets the widget height in pixels.</summary>
    public int Height
    {
        get => _height;
        set { int next = value < 0 ? 0 : value; if (_height != next) { _height = next; MarkDirty(); } }
    }

    /// <summary>Gets the widget's position and size.</summary>
    public WidgetBounds Bounds => new(X, Y, Width, Height);

    /// <summary>Gets or sets whether the widget participates in rendering and input.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets whether the widget accepts input.</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Gets or sets how the widget responds to parent resizing.</summary>
    public WidgetAnchor Anchor { get; set; } = WidgetAnchor.TopLeft;

    /// <summary>Gets or sets whether the widget has changed since it was last rendered.</summary>
    public bool IsDirty
    {
        get => _isDirty;
        set => _isDirty = value;
    }

    /// <summary>Gets or sets the widget's parent container.</summary>
    public IWidgetContainer? Parent { get; internal set; }

    /// <summary>Marks the widget and its parent container as dirty.</summary>
    public void MarkDirty()
    {
        _isDirty = true;
        Parent?.MarkDirty();
    }

    /// <summary>Draws the widget if it is visible.</summary>
    /// <param name="canvas">The canvas on which to draw.</param>
    public void Draw(Canvas canvas)
    {
        if (!IsVisible || canvas == null) return;
        DrawCore(canvas);
        _isDirty = false;
    }

    /// <summary>Performs the widget-specific drawing implementation.</summary>
    /// <param name="canvas">The canvas on which to draw.</param>
    protected abstract void DrawCore(Canvas canvas);

    /// <summary>Applies anchor-based layout relative to a parent size.</summary>
    /// <param name="parentWidth">The new parent width.</param>
    /// <param name="parentHeight">The new parent height.</param>
    /// <param name="margin">The margin from the parent edge.</param>
    public virtual void PerformLayout(int parentWidth, int parentHeight, int margin = 0)
    {
        switch (Anchor)
        {
            case WidgetAnchor.TopRight:
                X = Math.Max(0, parentWidth - Width - margin);
                Y = margin;
                break;
            case WidgetAnchor.BottomLeft:
                X = margin;
                Y = Math.Max(0, parentHeight - Height - margin);
                break;
            case WidgetAnchor.BottomRight:
                X = Math.Max(0, parentWidth - Width - margin);
                Y = Math.Max(0, parentHeight - Height - margin);
                break;
            case WidgetAnchor.Fill:
                X = margin;
                Y = margin;
                Width = Math.Max(0, parentWidth - margin * 2);
                Height = Math.Max(0, parentHeight - margin * 2);
                break;
        }
    }
}
