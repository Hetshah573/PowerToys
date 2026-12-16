// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace PowerOCR.Core.Geometry;

public static class ToolbarPlacement
{
    /// <summary>
    /// Limits a toolbar's offset along one axis so it stays inside the display. A toolbar
    /// larger than the display is aligned to the start edge.
    /// </summary>
    /// <param name="offset">Requested offset from the default position.</param>
    /// <param name="defaultPosition">Position of the toolbar when the offset is zero.</param>
    /// <param name="toolbarLength">Toolbar width or height.</param>
    /// <param name="displayLength">Display width or height.</param>
    public static double ClampOffset(
        double offset,
        double defaultPosition,
        double toolbarLength,
        double displayLength)
    {
        double maxPosition = Math.Max(0, displayLength - toolbarLength);
        return Math.Clamp(defaultPosition + offset, 0, maxPosition) - defaultPosition;
    }
}
