using System;

namespace Tinos.Api.Common.Interfaces;

/// <summary>Optional keyboard input handling for interactive widgets.</summary>
public interface IWidgetKeyInputHandler
{
    /// <summary>Receives a keyboard event for the widget to process.</summary>
    /// <param name="keyInfo">The keyboard event.</param>
    void HandleInput(ConsoleKeyInfo keyInfo);
}
