using System;
using DrawKit.Core.Geometry;
using Xunit;

namespace DrawKit.Core.Tests.Geometry;

/// <summary>
/// Tests the public integration contract between DrawPoint2D and DrawVector2D.
/// Covers functional scenarios PVI-001 through PVI-007; PVI-008 requires
/// separate local compilation, execution, and dependency inspection evidence.
/// </summary>
public sealed class DrawPoint2DVectorIntegrationTests
{
    // PVI-001 — translation using a vector yields the expected point.
    [Fact]
    public void Translate_WithVector_ReturnsExpectedPoint()
    {
        DrawPoint2D point = new(3.0, 4.0);
        DrawVector2D displacement = new(2.0, -1.0);
        DrawPoint2D result = point.Translate(displacement);

        Assert.Equal(5.0, result.X);
        Assert.Equal(3.0, result.Y);
        Assert.Equal(new DrawPoint2D(5.0, 3.0), result);
    }

    // PVI-002 — zero vector preserves the value of the point.
    [Fact]
    public void Translate_WithZeroVector_ReturnsEqualPoint()
    {
        DrawPoint2D point = new(-2.0, 6.0);
        DrawPoint2D result = point.Translate(DrawVector2D.Zero);

        Assert.Equal(point, result);
        Assert.True(result.Equals(point));
        Assert.Equal(-2.0, result.X);
        Assert.Equal(6.0, result.Y);
    }

    // PVI-003 — both overloads have the same observable results.
    [Theory]
    [InlineData(3.0, 4.0, 2.0, -1.0)]
    [InlineData(-4.5, 2.25, -1.25, 0.5)]
    [InlineData(0.0, 0.0, 1.0, -2.0)]
    public void Translate_VectorAndComponentOverloads_AreEquivalent(
        double x, double y, double displacementX, double displacementY)
    {
        DrawPoint2D point = new(x, y);
        DrawVector2D displacement = new(displacementX, displacementY);
        DrawPoint2D vectorResult = point.Translate(displacement);
        DrawPoint2D componentResult = point.Translate(displacementX, displacementY);

        Assert.Equal(componentResult, vectorResult);
        Assert.Equal(componentResult.X, vectorResult.X);
        Assert.Equal(componentResult.Y, vectorResult.Y);
    }

    // PVI-003 — both overloads reject the same overflowing result.
    [Fact]
    public void Translate_VectorAndComponentOverloads_ThrowOnSameOverflow()
    {
        DrawPoint2D point = new(double.MaxValue, 0.0);
        DrawVector2D displacement = new(double.MaxValue, 0.0);

        Assert.Throws<OverflowException>(() => point.Translate(displacement));
        Assert.Throws<OverflowException>(() => point.Translate(displacement.X, displacement.Y));
    }

    // PVI-004 — neither operand is mutated by translation.
    [Fact]
    public void Translate_DoesNotMutatePointOrVector()
    {
        DrawPoint2D point = new(3.0, 4.0);
        DrawVector2D displacement = new(2.0, -1.0);
        DrawPoint2D originalPoint = point;
        DrawVector2D originalVector = displacement;
        DrawPoint2D result = point.Translate(displacement);

        Assert.Equal(new DrawPoint2D(5.0, 3.0), result);
        Assert.Equal(originalPoint, point);
        Assert.Equal(originalVector, displacement);
        Assert.Equal(3.0, point.X);
        Assert.Equal(4.0, point.Y);
        Assert.Equal(2.0, displacement.X);
        Assert.Equal(-1.0, displacement.Y);
    }

    // PVI-005 — binary-exact fractional and negative coordinates.
    [Fact]
    public void Translate_WithNegativeAndFractionalComponents_ReturnsExactResult()
    {
        DrawPoint2D point = new(-4.5, 2.25);
        DrawVector2D displacement = new(-1.25, 0.5);
        DrawPoint2D result = point.Translate(displacement);

        Assert.Equal(new DrawPoint2D(-5.75, 2.75), result);
        Assert.Equal(-5.75, result.X);
        Assert.Equal(2.75, result.Y);
    }

    // PVI-006 — finite operands whose sum overflows on X or Y.
    [Theory]
    [InlineData(double.MaxValue, 0.0, double.MaxValue, 0.0)]
    [InlineData(0.0, -double.MaxValue, 0.0, -double.MaxValue)]
    public void Translate_WhenResultIsNonFinite_ThrowsOverflow(
        double x, double y, double displacementX, double displacementY)
    {
        DrawPoint2D point = new(x, y);
        DrawVector2D displacement = new(displacementX, displacementY);

        Assert.Throws<OverflowException>(() => point.Translate(displacement));
    }

    // PVI-007 — default point and vector are valid origins.
    [Fact]
    public void Translate_WithDefaultValues_UsesZeroCoordinates()
    {
        DrawPoint2D defaultPoint = default;
        DrawVector2D defaultVector = default;
        DrawPoint2D nonzeroPoint = new(3.0, 4.0);
        DrawVector2D displacement = new(1.0, -2.0);
        DrawPoint2D defaultResult = defaultPoint.Translate(defaultVector);
        DrawPoint2D unchangedResult = nonzeroPoint.Translate(defaultVector);
        DrawPoint2D displacedOrigin = defaultPoint.Translate(displacement);

        Assert.Equal(new DrawPoint2D(0.0, 0.0), defaultResult);
        Assert.Equal(nonzeroPoint, unchangedResult);
        Assert.Equal(new DrawPoint2D(1.0, -2.0), displacedOrigin);
    }
}
