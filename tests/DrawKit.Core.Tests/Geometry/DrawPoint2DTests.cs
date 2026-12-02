using System;
using System.Globalization;
using DrawKit.Core.Geometry;
using Xunit;

namespace DrawKit.Core.Tests.Geometry;

/// <summary>
/// Prevents concurrent test collections from observing temporary culture changes
/// performed by the invariant-formatting test (P2D-015).
/// </summary>
[CollectionDefinition("DrawPoint2D culture-sensitive tests", DisableParallelization = true)]
public sealed class DrawPoint2DCultureCollection
{
}

/// <summary>
/// Verifies the public contract of <see cref="DrawPoint2D"/>.
/// Scenario identifiers correspond to Geometry/Docs/DrawPoint2DTests.md.
/// P2D-016 and P2D-017 require separate build/integration evidence.
/// </summary>
[Collection("DrawPoint2D culture-sensitive tests")]
public sealed class DrawPoint2DTests
{
    // P2D-001
    [Fact]
    public void Constructor_WithFiniteCoordinates_StoresValues()
    {
        DrawPoint2D point = new(3.0, 4.0);

        Assert.Equal(3.0, point.X);
        Assert.Equal(4.0, point.Y);
    }

    // P2D-002
    [Fact]
    public void DefaultValue_IsValidOrigin()
    {
        DrawPoint2D defaultPoint = default;
        DrawPoint2D origin = new(0.0, 0.0);

        Assert.Equal(0.0, defaultPoint.X);
        Assert.Equal(0.0, defaultPoint.Y);
        Assert.Equal(origin, defaultPoint);
    }

    // P2D-003
    [Theory]
    [InlineData(double.NaN, 0.0, "x")]
    [InlineData(double.PositiveInfinity, 0.0, "x")]
    [InlineData(double.NegativeInfinity, 0.0, "x")]
    [InlineData(0.0, double.NaN, "y")]
    [InlineData(0.0, double.PositiveInfinity, "y")]
    [InlineData(0.0, double.NegativeInfinity, "y")]
    public void Constructor_WithNonFiniteCoordinate_ThrowsWithCorrectParameter(
        double x, double y, string expectedParameter)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new DrawPoint2D(x, y));

        Assert.Equal(expectedParameter, exception.ParamName);
    }

    // P2D-004
    [Fact]
    public void DistanceTo_ForThreeFourFiveTriangle_ReturnsFive()
    {
        DrawPoint2D origin = new(0.0, 0.0);
        DrawPoint2D point = new(3.0, 4.0);

        Assert.Equal(5.0, origin.DistanceTo(point));
    }

    // P2D-005
    [Fact]
    public void DistanceTo_SamePoint_ReturnsZero()
    {
        DrawPoint2D point = new(3.0, 4.0);

        Assert.Equal(0.0, point.DistanceTo(point));
    }

    // P2D-006
    [Fact]
    public void DistanceTo_WithExtremeCoordinates_HandlesRepresentableAndOverflowResults()
    {
        DrawPoint2D origin = new(0.0, 0.0);
        DrawPoint2D large = new(1e200, 0.0);
        double finiteDistance = origin.DistanceTo(large);

        Assert.True(double.IsFinite(finiteDistance));
        Assert.InRange(Math.Abs(finiteDistance / 1e200 - 1.0), 0.0, 1e-14);

        DrawPoint2D positive = new(double.MaxValue, 0.0);
        DrawPoint2D negative = new(-double.MaxValue, 0.0);

        Assert.True(double.IsPositiveInfinity(positive.DistanceTo(negative)));
    }

    // P2D-007
    [Fact]
    public void DistanceSquaredTo_ForBasicAndExtremeValues_ReturnsExpectedResults()
    {
        DrawPoint2D origin = new(0.0, 0.0);
        DrawPoint2D point = new(3.0, 4.0);
        DrawPoint2D large = new(1e200, 0.0);

        Assert.Equal(25.0, origin.DistanceSquaredTo(point));
        Assert.True(double.IsPositiveInfinity(origin.DistanceSquaredTo(large)));
        Assert.True(double.IsFinite(origin.DistanceTo(large)));
    }

    // P2D-008
    [Fact]
    public void Translate_WithValidDisplacement_ReturnsExpectedPointWithoutMutation()
    {
        DrawPoint2D original = new(2.0, 3.0);
        DrawPoint2D translated = original.Translate(5.0, -1.0);

        Assert.Equal(new DrawPoint2D(7.0, 2.0), translated);
        Assert.Equal(new DrawPoint2D(2.0, 3.0), original);
    }

    // P2D-009: invalid displacements
    [Theory]
    [InlineData(double.NaN, 0.0, "deltaX")]
    [InlineData(double.PositiveInfinity, 0.0, "deltaX")]
    [InlineData(double.NegativeInfinity, 0.0, "deltaX")]
    [InlineData(0.0, double.NaN, "deltaY")]
    [InlineData(0.0, double.PositiveInfinity, "deltaY")]
    [InlineData(0.0, double.NegativeInfinity, "deltaY")]
    public void Translate_WithNonFiniteDisplacement_ThrowsWithCorrectParameter(
        double deltaX, double deltaY, string expectedParameter)
    {
        DrawPoint2D point = new(1.0, 2.0);
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => point.Translate(deltaX, deltaY));

        Assert.Equal(expectedParameter, exception.ParamName);
    }

    // P2D-009: overflow after finite displacements
    [Fact]
    public void Translate_WhenResultOverflows_ThrowsOverflowException()
    {
        DrawPoint2D point = new(double.MaxValue, 0.0);

        Assert.Throws<OverflowException>(() => point.Translate(double.MaxValue, 0.0));
    }

    // P2D-010
    [Fact]
    public void EqualityMembers_WithEqualAndDifferentPoints_Agree()
    {
        DrawPoint2D first = new(1.0, 2.0);
        DrawPoint2D same = new(1.0, 2.0);
        DrawPoint2D different = new(1.0, 3.0);
        object boxed = same;

        Assert.True(first.Equals(first));
        Assert.True(first.Equals(same));
        Assert.True(same.Equals(first));
        Assert.True(first.Equals(boxed));
        Assert.True(first == same);
        Assert.False(first != same);

        Assert.False(first.Equals(different));
        Assert.False(first.Equals((object?)null));
        Assert.False(first.Equals((object)"not a point"));
        Assert.False(first == different);
        Assert.True(first != different);
    }

    // P2D-011
    [Fact]
    public void GetHashCode_ForEqualPointsAndSignedZeros_IsEqual()
    {
        DrawPoint2D first = new(4.0, 6.0);
        DrawPoint2D same = new(4.0, 6.0);
        DrawPoint2D positiveNegativeZero = new(0.0, -0.0);
        DrawPoint2D negativePositiveZero = new(-0.0, 0.0);

        Assert.Equal(first, same);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.Equal(positiveNegativeZero, negativePositiveZero);
        Assert.Equal(positiveNegativeZero.GetHashCode(), negativePositiveZero.GetHashCode());
    }

    // P2D-012
    [Fact]
    public void AlmostEquals_WithZeroAndPositiveTolerance_UsesComponentDifferences()
    {
        DrawPoint2D point = new(1.0, 2.0);
        DrawPoint2D near = new(1.000001, 2.0);
        DrawPoint2D diagonal = new(1.000001, 2.000001);

        Assert.True(point.AlmostEquals(point, 0.0));
        Assert.True(point.AlmostEquals(near, 1e-5));
        Assert.False(point.AlmostEquals(near, 0.0));
        Assert.True(point.AlmostEquals(diagonal, 1e-5));
    }

    // P2D-013
    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void AlmostEquals_WithInvalidTolerance_ThrowsWithCorrectParameter(double tolerance)
    {
        DrawPoint2D point = new(1.0, 2.0);
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => point.AlmostEquals(point, tolerance));

        Assert.Equal("absoluteTolerance", exception.ParamName);
    }

    // P2D-014
    [Fact]
    public void Deconstruct_ReturnsCoordinates()
    {
        DrawPoint2D point = new(4.0, 6.0);
        point.Deconstruct(out double x, out double y);

        Assert.Equal(4.0, x);
        Assert.Equal(6.0, y);

        (double horizontal, double vertical) = point;

        Assert.Equal(4.0, horizontal);
        Assert.Equal(6.0, vertical);
    }

    // P2D-015: temporary culture changes are restored and collection isolation is enabled.
    [Theory]
    [InlineData("fr-FR")]
    [InlineData("en-US")]
    public void ToString_WithDifferentCultures_UsesInvariantFormatting(string cultureName)
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            DrawPoint2D point = new(1.5, -2.25);

            Assert.Equal("(1.5, -2.25)", point.ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
