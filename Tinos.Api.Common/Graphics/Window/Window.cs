using System;
using Cosmos.Kernel.System;
using Cosmos.Kernel.System.Graphics;
using System.Drawing;
using Tinos.Api.Common.Graphics.Widgets;
using Tinos.Api.Common.Interfaces;

namespace Tinos.Api.Common.Graphics.Windows;

/// <summary>A movable, renderable window with a title bar and optional content.</summary>
public class Window : IWindow
{
    private int _x;
    private int _y;
    private int _width;
    private int _height;
    private Canvas? _offscreenCanvas;
    private readonly List<IWidget> _widgets = new();

    /// <summary>Gets or sets the horizontal position of the window.</summary>
    public int X
    {
        get => _x;
        set { if (_x != value) { _x = value; IsDirty = true; } }
    }
    /// <summary>Gets or sets the vertical position of the window.</summary>
    public int Y
    {
        get => _y;
        set { if (_y != value) { _y = value; IsDirty = true; } }
    }
    /// <summary>Gets or sets the width of the window in pixels.</summary>
    public int Width
    {
        get => _width;
        set
        {
            int next = value < 0 ? 0 : value;
            if (_width != next) { _width = next; ResizeOffscreenCanvas(); IsDirty = true; }
        }
    }
    /// <summary>Gets or sets the height of the window in pixels.</summary>
    public int Height
    {
        get => _height;
        set
        {
            int next = value < 0 ? 0 : value;
            if (_height != next) { _height = next; ResizeOffscreenCanvas(); IsDirty = true; }
        }
    }
    /// <summary>Gets or sets the title displayed in the window title bar.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Gets or sets whether this window is active.</summary>
    public bool IsActive { get; set; }
    /// <summary>Gets or sets the content rendered inside the window.</summary>
    public IWindowContent? Content { get => _content; set { _content = value; IsDirty = true; } }

    // Efficiency: Only redraw the off-screen canvas when something changes
    /// <summary>Gets or sets whether the cached window rendering needs to be redrawn.</summary>
    public bool IsDirty { get; set; } = true;

    private readonly ButtonWidget _closeButton;

    private IWindowContent? _content;

    /// <summary>Gets widgets managed directly by this window.</summary>
    public IReadOnlyList<IWidget> Widgets => _widgets;

    string IWindow.Title { get => Title; set { Title = value; IsDirty = true; } }
    int IWindow.x { get => X; set { X = value; IsDirty = true; } }
    int IWindow.y { get => Y; set { Y = value; IsDirty = true; } }

    /// <summary>Creates a window with the specified bounds, title, and optional content.</summary>
    /// <param name="x">The horizontal position of the window.</param>
    /// <param name="y">The vertical position of the window.</param>
    /// <param name="width">The window width in pixels.</param>
    /// <param name="height">The window height in pixels.</param>
    /// <param name="title">The title displayed in the title bar.</param>
    /// <param name="windowContent">Optional content rendered inside the window.</param>
    public Window(int x, int y, int width, int height, string title, IWindowContent? windowContent = null)
    {
        X = x; Y = y; Width = width; Height = height; Title = title;
        _content = windowContent;
        ResizeOffscreenCanvas();

        // Initialize Close Button (top right of title bar)
        _closeButton = new ButtonWidget
        {
            X = width - 30,
            Y = 4,
            Width = 26,
            Height = 26,
            Text = "X",
            OnClick = () => { /* Handled by WindowManager for removal */ }
        };
    }

    /// <summary>Adds a widget to the window's managed widget collection.</summary>
    public void AddWidget(IWidget widget)
    {
        ArgumentNullException.ThrowIfNull(widget);
        if (_widgets.Contains(widget)) return;
        _widgets.Add(widget);
        IsDirty = true;
    }

    /// <summary>Removes a widget from the window.</summary>
    public bool RemoveWidget(IWidget widget)
    {
        if (widget == null) return false;
        bool removed = _widgets.Remove(widget);
        if (removed) IsDirty = true;
        return removed;
    }

    /// <summary>Removes all widgets managed directly by the window.</summary>
    public void ClearWidgets()
    {
        if (_widgets.Count == 0) return;
        _widgets.Clear();
        IsDirty = true;
    }

    private void ResizeOffscreenCanvas()
    {
        if (Width <= 0 || Height <= 0)
        {
            _offscreenCanvas = null;
            return;
        }
        _offscreenCanvas = new Canvas(Width, Height);
        _closeButton?.X = Width - 30;
    }

    private void EnsureOffscreenCanvas()
    {
        if (_offscreenCanvas == null && Width > 0 && Height > 0)
            _offscreenCanvas = new Canvas(Width, Height);
    }
    /// <summary>Redraws the window and its content to its off-screen canvas.</summary>
    public void DrawContent()
    {
        EnsureOffscreenCanvas();
        if (_offscreenCanvas == null) return;

        // Clear background
        _offscreenCanvas.Clear(IsActive ? Color.LightGray : Color.Silver);

        // Title Bar
        Color titleBarColor = IsActive ? Color.DarkBlue : Color.Gray;
        _offscreenCanvas.DrawFilledRectangle(titleBarColor, 0, 0, Width, 30);
        _offscreenCanvas.DrawLine(Color.Black, 0, 30, Width, 30);

        // Window Border
        _offscreenCanvas.DrawRectangle(Color.Black, 0, 0, Width, Height);

        // Title Text
        GraphicalFont.DrawString(_offscreenCanvas, Title, Color.White, 5, 3);

        // Draw Close Button
        _closeButton.Draw(_offscreenCanvas);

        _content?.DrawContent(_offscreenCanvas);
        foreach (IWidget widget in _widgets)
        {
            widget.Draw(_offscreenCanvas);
        }

        IsDirty = false; // Mark as clean after drawing
    }

    /// <summary>Draws the window onto the specified canvas, refreshing its cached image if needed.</summary>
    /// <param name="targetCanvas">The canvas on which to render the window.</param>
    public void Render(Canvas targetCanvas)
    {
        if (IsDirty)
        {
            DrawContent();
        }
        if (_offscreenCanvas == null) return;
        // Blit the pre-rendered window to the main canvas
        targetCanvas.DrawCanvas(_offscreenCanvas, X, Y);
    }

    /// <summary>Determines whether a screen coordinate lies within the window bounds.</summary>
    /// <param name="x">The horizontal screen coordinate.</param>
    /// <param name="y">The vertical screen coordinate.</param>
    /// <returns><see langword="true"/> if the point is inside the window; otherwise, <see langword="false"/>.</returns>
    public bool ContainsPoint(int x, int y)
    {
        return x >= X && x <= X + Width && y >= Y && y <= Y + Height;
    }

    /// <summary>Determines whether a screen coordinate lies in the draggable title bar area.</summary>
    /// <param name="x">The horizontal screen coordinate.</param>
    /// <param name="y">The vertical screen coordinate.</param>
    /// <returns><see langword="true"/> if the point is in the title bar outside the close button area.</returns>
    public bool IsInTitleBar(int x, int y)
    {
        return ContainsPoint(x, y) && y <= Y + 25 && x <= X + Width - 25; // Exclude close button area
    }

    /// <summary>Determines whether the close button is hovered at the specified screen coordinate.</summary>
    /// <param name="x">The horizontal screen coordinate.</param>
    /// <param name="y">The vertical screen coordinate.</param>
    /// <returns><see langword="true"/> if the close button is hovered.</returns>
    public bool IsCloseButtonHovered(int x, int y)
    {
        return _closeButton.IsHovered(x - X, y - Y);
    }

    /// <summary>Routes mouse input to the window content when it supports input handling.</summary>
    /// <param name="mouseX">The horizontal screen coordinate of the mouse.</param>
    /// <param name="mouseY">The vertical screen coordinate of the mouse.</param>
    /// <param name="leftButtonDown">Whether the left mouse button is currently down.</param>
    public void HandleContentInput(int mouseX, int mouseY, bool leftButtonDown)
    {
        int localX = mouseX - X;
        int localY = mouseY - Y;

        foreach (IWidget widget in _widgets)
        {
            if (widget is IWidgetMouseInputHandler handler)
            {
                if (widget is IBoundedWidget bounded &&
                    !bounded.Bounds.Contains(localX, localY) &&
                    widget is not IWidgetContainer)
                    continue;
                handler.HandleInput(localX, localY, leftButtonDown);
                IsDirty = true;
            }
        }

        if (_content is IWindowInputHandler inputHandler)
        {
            inputHandler.HandleInput(localX, localY, leftButtonDown);
            IsDirty = true;
        }
    }

    /// <summary>Routes a keyboard event to the window content when it supports keyboard input.</summary>
    /// <param name="keyInfo">The keyboard event to route.</param>
    public void HandleContentKeyInput(ConsoleKeyInfo keyInfo)
    {
        foreach (IWidget widget in _widgets)
        {
            if (widget is IWidgetKeyInputHandler handler)
            {
                handler.HandleInput(keyInfo);
                IsDirty = true;
            }
        }

        if (_content is IWindowKeyInputHandler keyInputHandler)
        {
            keyInputHandler.HandleKeyInput(keyInfo);
            IsDirty = true;
        }
    }

    /// <summary>Updates the window title and marks the cached rendering as needing refresh.</summary>
    /// <param name="title">The new title to display.</param>
    public void WindowTitle(string title)
    {
        Title = title;
        IsDirty = true;
    }

    // Blank constructor for cases where you want to use
    // the Window class without immediately setting properties or at all.
    /// <summary>Creates an uninitialized window whose properties can be set later.</summary>
    public Window()
    {
        _content = null;
        _closeButton = new ButtonWidget
        {
            X = 0,
            Y = 4,
            Width = 26,
            Height = 26,
            Text = "X"
        };
    }
}
