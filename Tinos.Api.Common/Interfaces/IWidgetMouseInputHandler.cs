namespace Tinos.Api.Common.Interfaces;

/// <summary>Optional mouse input handling for interactive widgets.</summary>
public interface IWidgetMouseInputHandler
{
    /// <summary>Receives mouse coordinates in the widget's parent-canvas coordinate space.</summary>
    /// <param name="mouseX">The horizontal mouse coordinate.</param>
    /// <param name="mouseY">The vertical mouse coordinate.</param>
    /// <param name="leftButtonDown">Whether the left mouse button is down.</param>
    void HandleInput(int mouseX, int mouseY, bool leftButtonDown);
}
