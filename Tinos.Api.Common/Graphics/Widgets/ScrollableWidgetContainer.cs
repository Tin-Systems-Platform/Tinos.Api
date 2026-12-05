using Cosmos.Kernel.System;
using Cosmos.Kernel.System.Graphics;
using Tinos.Api.Common.Interfaces;

namespace Tinos.Api.Common.Graphics.Widgets;

/// <summary>A vertical scrolling container that clips child widgets to its viewport.</summary>
public class ScrollableWidgetContainer : WidgetContainer
{
    private int _scrollOffset;

    /// <summary>Gets or sets the vertical scroll position in pixels.</summary>
    public int ScrollOffset
    {
        get => _scrollOffset;
        set
        {
            int next = value < 0 ? 0 : value;
            if (_scrollOffset != next)
            {
                _scrollOffset = next;
                MarkDirty();
            }
        }
    }

    /// <summary>Gets the total height of the arranged child content.</summary>
    public int ContentHeight
    {
        get
        {
            int bottom = 0;
            foreach (IWidget child in Children)
            {
                if (child is IBoundedWidget bounded)
                    bottom = Math.Max(bottom, bounded.Bounds.Y - Y + bounded.Bounds.Height);
            }
            return bottom;
        }
    }

    /// <summary>Gets or sets the vertical distance between automatically arranged children.</summary>
    public int ChildSpacing { get; set; }

    /// <summary>Scrolls until the requested offset is within the available content range.</summary>
    public void ClampScrollOffset()
    {
        int maximum = Math.Max(0, ContentHeight - Height);
        if (ScrollOffset > maximum) ScrollOffset = maximum;
    }

    /// <summary>Arranges children vertically and clamps the current scroll position.</summary>
    public override void PerformLayout()
    {
        int nextY = Y + Padding;
        foreach (IWidget child in Children)
        {
            if (child is not IBoundedWidget bounded) continue;
            child.Y = nextY;
            child.X = X + Padding;
            nextY += bounded.Height + Math.Max(0, ChildSpacing);
        }
        ClampScrollOffset();
        MarkDirty();
    }

    /// <summary>Routes mouse input to the child at the pointer's scrolled position.</summary>
    public override void HandleInput(int mouseX, int mouseY, bool leftButtonDown)
    {
        if (!IsEnabled || mouseX < X || mouseX >= X + Width ||
            mouseY < Y || mouseY >= Y + Height)
            return;

        for (int i = Children.Count - 1; i >= 0; i--)
        {
            IWidget child = Children[i];
            if (child is not IBoundedWidget bounded ||
                child is not IWidgetMouseInputHandler handler)
                continue;

            int childY = bounded.Y - ScrollOffset;
            if (mouseX >= bounded.X && mouseX < bounded.X + bounded.Width &&
                mouseY >= childY && mouseY < childY + bounded.Height)
            {
                handler.HandleInput(mouseX, mouseY - (childY - bounded.Y), leftButtonDown);
                return;
            }
        }
    }

    /// <summary>Draws the container and child widgets with vertical clipping and scrolling.</summary>
    protected override void DrawCore(Canvas canvas)
    {
        PerformLayout();
        foreach (IWidget child in Children)
        {
            if (child is not IBoundedWidget bounded) continue;

            int originalY = bounded.Y;
            int drawnY = originalY - ScrollOffset;
            if (drawnY >= Y + Height || drawnY + bounded.Height <= Y) continue;

            bounded.Y = drawnY;
            try
            {
                child.Draw(canvas);
            }
            finally
            {
                bounded.Y = originalY;
            }
        }
    }
}
