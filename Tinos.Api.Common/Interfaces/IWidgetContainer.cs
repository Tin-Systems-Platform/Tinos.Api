using System.Collections.Generic;
using Cosmos.Kernel.System.Graphics;
using Tinos.Api.Common.Graphics.Widgets;

namespace Tinos.Api.Common.Interfaces;

/// <summary>Defines a widget that owns and lays out child widgets.</summary>
public interface IWidgetContainer : IBoundedWidget
{
    /// <summary>Gets the child widgets owned by the container.</summary>
    IReadOnlyList<IWidget> Children { get; }

    /// <summary>Adds a child widget to the container.</summary>
    /// <param name="widget">The child widget to add.</param>
    void Add(IWidget widget);

    /// <summary>Removes a child widget from the container.</summary>
    /// <param name="widget">The child widget to remove.</param>
    /// <returns><see langword="true"/> if the widget was removed; otherwise, <see langword="false"/>.</returns>
    bool Remove(IWidget widget);

    /// <summary>Removes all child widgets.</summary>
    void Clear();

    /// <summary>Recalculates child positions and sizes.</summary>
    void PerformLayout();

    /// <summary>Marks the container and its parent as needing redrawing.</summary>
    void MarkDirty();
}
