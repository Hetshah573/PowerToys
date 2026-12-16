// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace PowerOCR.Controls;

public sealed partial class ToolbarDragHandle : Grid
{
    private InputSystemCursor? _cursor;

    public ToolbarDragHandle()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _cursor ??= InputSystemCursor.Create(InputSystemCursorShape.SizeAll);
        ProtectedCursor = _cursor;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        ProtectedCursor = null;
        _cursor?.Dispose();
        _cursor = null;
    }
}
