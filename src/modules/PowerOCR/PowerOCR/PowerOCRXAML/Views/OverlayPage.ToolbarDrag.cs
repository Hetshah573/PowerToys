// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using PowerOCR.Core.Geometry;
using Windows.Foundation;

namespace PowerOCR.Views;

public sealed partial class OverlayPage
{
    // The native surface applies its hole asynchronously. A larger hole during a drag keeps
    // the toolbar from being clipped; the page shows the same dimmed image underneath.
    private const double ToolbarDragHolePadding = 100;

    private uint? _toolbarDragPointerId;
    private object? _toolbarDragToolTip;
    private Point _toolbarDragStart;
    private double _toolbarDragStartOffsetX;
    private double _toolbarDragStartOffsetY;

    private void ToolbarDragHandle_PointerPressed(object sender, PointerRoutedEventArgs e)
    {
        // Measure against the page: the handle itself moves during the drag.
        var point = e.GetCurrentPoint(RootGrid);
        if (_toolbarDragPointerId is not null || !point.Properties.IsLeftButtonPressed ||
            !ToolbarDragHandle.CapturePointer(e.Pointer))
        {
            return;
        }

        _toolbarDragPointerId = e.Pointer.PointerId;
        _toolbarDragStart = point.Position;
        _toolbarDragStartOffsetX = ToolbarTransform.X;
        _toolbarDragStartOffsetY = ToolbarTransform.Y;

        // Otherwise the tooltip opens at the old position and stays there during the drag.
        _toolbarDragToolTip = ToolTipService.GetToolTip(ToolbarDragHandle);
        ToolTipService.SetToolTip(ToolbarDragHandle, null);

        // Pressing the handle raises the WinUI window. When that window was already active,
        // no Activated event restores the native surface above it, which would block selection.
        UpdateNativeSelectionExclusions();
        _nativeSelectionWindow?.BringToFront();
        e.Handled = true;
    }

    private void ToolbarDragHandle_PointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (_toolbarDragPointerId != e.Pointer.PointerId)
        {
            return;
        }

        Point position = e.GetCurrentPoint(RootGrid).Position;
        SetToolbarOffset(
            _toolbarDragStartOffsetX + position.X - _toolbarDragStart.X,
            _toolbarDragStartOffsetY + position.Y - _toolbarDragStart.Y);

        // A render transform does not raise LayoutUpdated, so move the native hole explicitly.
        UpdateNativeSelectionExclusions();
        e.Handled = true;
    }

    private void ToolbarDragHandle_PointerReleased(object sender, PointerRoutedEventArgs e)
    {
        if (_toolbarDragPointerId == e.Pointer.PointerId)
        {
            EndToolbarDrag();
            ToolbarDragHandle.ReleasePointerCapture(e.Pointer);
            e.Handled = true;
        }
    }

    // Handles both PointerCaptureLost and PointerCanceled.
    private void ToolbarDragHandle_PointerInterrupted(object sender, PointerRoutedEventArgs e)
    {
        if (_toolbarDragPointerId == e.Pointer.PointerId)
        {
            EndToolbarDrag();
        }
    }

    private void EndToolbarDrag()
    {
        _toolbarDragPointerId = null;
        ToolTipService.SetToolTip(ToolbarDragHandle, _toolbarDragToolTip);
        _toolbarDragToolTip = null;
        UpdateNativeSelectionExclusions();
    }

    private void ToolbarPanel_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        KeepToolbarInsideDisplay();
    }

    private void KeepToolbarInsideDisplay()
    {
        // Layout changes raise LayoutUpdated afterwards, which moves the native hole.
        SetToolbarOffset(ToolbarTransform.X, ToolbarTransform.Y);
    }

    private void SetToolbarOffset(double x, double y)
    {
        // The toolbar is collapsed while a selection is in progress.
        if (ToolbarPanel.ActualWidth <= 0 || ToolbarPanel.ActualHeight <= 0)
        {
            return;
        }

        Point current = ToolbarPanel.TransformToVisual(RootGrid).TransformPoint(default);
        ToolbarTransform.X = ToolbarPlacement.ClampOffset(
            x,
            current.X - ToolbarTransform.X,
            ToolbarPanel.ActualWidth,
            RootGrid.ActualWidth);
        ToolbarTransform.Y = ToolbarPlacement.ClampOffset(
            y,
            current.Y - ToolbarTransform.Y,
            ToolbarPanel.ActualHeight,
            RootGrid.ActualHeight);
    }
}
