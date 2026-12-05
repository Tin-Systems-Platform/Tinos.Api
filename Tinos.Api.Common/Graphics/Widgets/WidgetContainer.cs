using Cosmos.Kernel.System;
using Cosmos.Kernel.System.Graphics;
using Tinos.Api.Common.Interfaces;

namespace Tinos.Api.Common.Graphics.Widgets;

/// <summary>A clipped container that lays out and routes input to child widgets.</summary>
public class WidgetContainer : WidgetBase, IWidgetContainer, IWidgetMouseInputHandler, IWidgetKeyInputHandler
{
    private readonly List<IWidget> _children = new();

    /// <summary>Gets a read-only collection of child widgets.</summary>
    public IReadOnlyList<IWidget> Children => _children;

    /// <summary>Gets or sets the spacing used between children in automatic layouts.</summary>
    public int Spacing { get; set; }

    /// <summary>Gets or sets the left/top padding used by automatic layouts.</summary>
    public int Padding { get; set; }

    /// <summary>Adds a child widget.</summary>
    public void Add(IWidget widget)
    {
        ArgumentNullException.ThrowIfNull(widget);
        if (_children.Contains(widget)) return;
        _children.Add(widget);
        if (widget is WidgetBase baseWidget) baseWidget.Parent = this;
        PerformLayout();
        MarkDirty();
    }

    /// <summary>Removes a child widget.</summary>
    public bool Remove(IWidget widget)
    {
        if (widget == null) return false;
        bool removed = _children.Remove(widget);
        if (removed)
        {
            if (widget is WidgetBase baseWidget && ReferenceEquals(baseWidget.Parent, this))
                baseWidget.Parent = null;
            MarkDirty();
        }
        return removed;
    }

    /// <summary>Removes all children.</summary>
    public void Clear()
    {
        foreach (IWidget widget in _children)
        {
            if (widget is WidgetBase baseWidget && ReferenceEquals(baseWidget.Parent, this))
                baseWidget.Parent = null;
        }
        _children.Clear();
        MarkDirty();
    }

    /// <summary>Applies the configured anchors and stretch behavior to all child widgets.</summary>
    public virtual void PerformLayout()
    {
        foreach (IWidget widget in _children)
        {
            if (widget is WidgetBase baseWidget)
                baseWidget.PerformLayout(Width, Height, Padding);
        }
        MarkDirty();
    }

    /// <summary>Draws visible children inside the container viewport.</summary>
    protected override void DrawCore(Canvas canvas)
    {
        PerformLayout();
        foreach (IWidget widget in _children)
        {
            if (widget is IBoundedWidget bounded)
            {
                WidgetBounds bounds = bounded.Bounds;
                if (bounds.X >= X + Width || bounds.Y >= Y + Height ||
                    bounds.X + bounds.Width <= X || bounds.Y + bounds.Height <= Y)
                    continue;
            }
            widget.Draw(canvas);
        }
    }

    /// <summary>Routes mouse input only to visible children inside the container.</summary>
    public virtual void HandleInput(int mouseX, int mouseY, bool leftButtonDown)
    {
        if (!IsEnabled) return;
        for (int i = _children.Count - 1; i >= 0; i--)
        {
            IWidget widget = _children[i];
            if (widget is IBoundedWidget bounded &&
                bounded.Bounds.Contains(mouseX, mouseY) &&
                widget is IWidgetMouseInputHandler handler)
            {
                handler.HandleInput(mouseX, mouseY, leftButtonDown);
                return;
            }
        }
    }

    /// <summary>Routes keyboard input to the focused or first keyboard-capable child.</summary>
    public void HandleInput(ConsoleKeyInfo keyInfo)
    {
        if (!IsEnabled) return;
        foreach (IWidget widget in _children)
        {
            if (widget is IWidgetKeyInputHandler handler)
            {
                handler.HandleInput(keyInfo);
                return;
            }
        }
    }
}
