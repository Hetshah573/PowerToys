// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.VisualStudio.TestTools.UnitTesting;
using PowerOCR.Core.Geometry;

namespace PowerOCR.Core.UnitTests;

[TestClass]
public sealed class ToolbarPlacementTests
{
    [TestMethod]
    [DataRow(0, 0, DisplayName = "Default position")]
    [DataRow(200, 200, DisplayName = "Inside the display")]
    [DataRow(-700, -700, DisplayName = "At the start edge")]
    [DataRow(-900, -700, DisplayName = "Past the start edge")]
    [DataRow(700, 700, DisplayName = "At the end edge")]
    [DataRow(900, 700, DisplayName = "Past the end edge")]
    public void ClampOffset_KeepsToolbarInsideDisplay(double offset, double expected)
    {
        double result = ToolbarPlacement.ClampOffset(
            offset,
            defaultPosition: 700,
            toolbarLength: 500,
            displayLength: 1900);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow(-100)]
    [DataRow(0)]
    [DataRow(100)]
    public void ClampOffset_ToolbarLargerThanDisplay_AlignsToStartEdge(double offset)
    {
        double result = ToolbarPlacement.ClampOffset(
            offset,
            defaultPosition: -50,
            toolbarLength: 500,
            displayLength: 400);

        Assert.AreEqual(50, result);
    }
}
