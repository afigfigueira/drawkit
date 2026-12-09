using System;
using System.Globalization;
using System.Reflection;
using DrawKit.Core.Geometry;
using Xunit;

namespace DrawKit.Core.Tests.Geometry;

/// <summary>
/// Tests the public DrawVector2D contract, covering V2D-001 through V2D-015.
/// Integration criteria V2D-016 and V2D-017 require separate evidence.
/// </summary>
public sealed class DrawVector2DTests
{
    // V2D-001: finite components, immutable public API.
    [Fact]
    public void Constructor_WithFiniteComponents_StoresValuesAndHasNoPublicSetters()
    {
        DrawVector2D vector = new(3.0, 4.0);
        
        Assert.Equal(3.0, vector.X);
        Assert.Equal(4.0, vector.Y);
        Assert.True(typeof(DrawVector2D).IsValueType);
        Assert.Null(typeof(DrawVector2D).GetProperty(nameof(DrawVector2D.X))!.GetSetMethod());
        Assert.Null(typeof(DrawVector2D).GetProperty(nameof(DrawVector2D.Y))!.GetSetMethod());
    }

    // V2D-002: zero and default are valid and equal.
    [Fact]
    public void DefaultAndZero_AreEquivalent()
    {
        DrawVector2D defaultVector = default;
        DrawVector2D zero = DrawVector2D.Zero;
        DrawVector2D constructed = new(0.0, 0.0);
        
        Assert.Equal(constructed, defaultVector);
        Assert.Equal(constructed, zero);
        Assert.Equal(0.0, defaultVector.X);
        Assert.Equal(0.0, defaultVector.Y);
    }

    // V2D-003: reject every non-finite component with the correct parameter.
    [Theory]
    [InlineData(double.NaN, 0.0, "x")]
    [InlineData(double.PositiveInfinity, 0.0, "x")]
    [InlineData(double.NegativeInfinity, 0.0, "x")]
    [InlineData(0.0, double.NaN, "y")]
    [InlineData(0.0, double.PositiveInfinity, "y")]
    [InlineData(0.0, double.NegativeInfinity, "y")]
    public void Constructor_WithNonFiniteComponent_ThrowsWithParameter(
        double x, double y, string parameter)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new DrawVector2D(x, y));
        
        Assert.Equal(parameter, exception.ParamName);
    }

    // V2D-004: Euclidean length of exact and zero cases.
    [Fact]
    public void Length_WithBasicVectors_ReturnsNonNegativeNorm()
    {
        DrawVector2D triangle = new(3.0, 4.0);
        DrawVector2D zero = DrawVector2D.Zero;
        DrawVector2D negativeAxis = new(-5.0, 0.0);
        
        Assert.Equal(5.0, triangle.Length());
        Assert.Equal(0.0, zero.Length());
        Assert.Equal(5.0, negativeAxis.Length());
    }

    // V2D-005: scaled arithmetic, unrepresentable norm and subnormal preservation.
    [Fact]
    public void Length_WithExtremeValues_HonorsRepresentability()
    {
        DrawVector2D large = new(1e200, 0.0);
        double largeLength = large.Length();
        
        Assert.True(double.IsFinite(largeLength));
        Assert.InRange(Math.Abs(largeLength / 1e200 - 1.0), 0.0, 1e-14);

        DrawVector2D unrepresentable = new(double.MaxValue, double.MaxValue);
        
        Assert.True(double.IsPositiveInfinity(unrepresentable.Length()));

        DrawVector2D subnormal = new(double.Epsilon, 0.0);
        
        Assert.Equal(double.Epsilon, subnormal.Length());
    }

    // V2D-006: squared norms can overflow.
    [Fact]
    public void LengthSquared_WithBasicAndExtremeValues_ReturnsExpectedResult()
    {
        DrawVector2D triangle = new(3.0, 4.0);
        DrawVector2D large = new(1e200, 0.0);
        
        Assert.Equal(25.0, triangle.LengthSquared());
        Assert.True(double.IsPositiveInfinity(large.LengthSquared()));
        Assert.Equal(0.0, DrawVector2D.Zero.LengthSquared());
    }

    // V2D-007: scalar products with ordinary and extreme operands.
    [Fact]
    public void Dot_WithOrthogonalOrdinaryAndExtremeVectors_ReturnsIeeeResults()
    {
        DrawVector2D axisX = new(1.0, 0.0);
        DrawVector2D axisY = new(0.0, 1.0);
        DrawVector2D first = new(3.0, 4.0);
        DrawVector2D second = new(1.0, 2.0);
        
        Assert.Equal(0.0, axisX.Dot(axisY));
        Assert.Equal(11.0, first.Dot(second));

        DrawVector2D positive = new(double.MaxValue, 0.0);
        
        Assert.True(double.IsPositiveInfinity(positive.Dot(positive)));
        
        DrawVector2D mixed = new(double.MaxValue, double.MaxValue);
        DrawVector2D opposed = new(double.MaxValue, -double.MaxValue);
        
        Assert.True(double.IsNaN(mixed.Dot(opposed)));
    }

    // V2D-008: determinant orientation, antisymmetry, parallel vectors.
    [Fact]
    public void Cross_WithOrthogonalAndParallelVectors_ReturnsSignedDeterminant()
    {
        DrawVector2D axisX = new(1.0, 0.0);
        DrawVector2D axisY = new(0.0, 1.0);
        DrawVector2D parallel = new(2.0, 0.0);
        
        Assert.Equal(1.0, axisX.Cross(axisY));
        Assert.Equal(-1.0, axisY.Cross(axisX));
        Assert.Equal(0.0, axisX.Cross(parallel));
    }

    // V2D-009: vector arithmetic without mutation.
    [Fact]
    public void AddAndSubtract_ReturnExpectedVectorsAndLeaveOperandsUnchanged()
    {
        DrawVector2D first = new(2.0, -1.0);
        DrawVector2D second = new(4.0, 5.0);
        
        Assert.Equal(new DrawVector2D(6.0, 4.0), first.Add(second));
        Assert.Equal(new DrawVector2D(-2.0, -6.0), first.Subtract(second));
        Assert.Equal(new DrawVector2D(2.0, -1.0), first);
        Assert.Equal(new DrawVector2D(4.0, 5.0), second);
    }

    // V2D-010: negate, scale (positive, negative, zero) and immutability.
    [Fact]
    public void NegateAndScale_ProduceExpectedVectorsWithoutMutation()
    {
        DrawVector2D original = new(2.0, -1.0);
        
        Assert.Equal(new DrawVector2D(-2.0, 1.0), original.Negate());
        Assert.Equal(new DrawVector2D(4.0, -2.0), original.Scale(2.0));
        Assert.Equal(new DrawVector2D(-2.0, 1.0), original.Scale(-1.0));
        Assert.Equal(DrawVector2D.Zero, original.Scale(0.0));
        Assert.Equal(new DrawVector2D(2.0, -1.0), original);
    }

    // V2D-011: finite operands producing a non-finite vector must throw.
    [Fact]
    public void VectorArithmetic_WhenComponentOverflows_ThrowsOverflowException()
    {
        DrawVector2D maximum = new(double.MaxValue, 0.0);
        DrawVector2D negativeMaximum = new(-double.MaxValue, 0.0);
        
        Assert.Throws<OverflowException>(() => maximum.Add(maximum));
        Assert.Throws<OverflowException>(() => maximum.Subtract(negativeMaximum));
        Assert.Throws<OverflowException>(() => maximum.Scale(2.0));
    }

    // V2D-011: the scaling argument is validated before arithmetic.
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Scale_WithNonFiniteFactor_ThrowsWithParameter(double factor)
    {
        DrawVector2D vector = new(2.0, -1.0);
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => vector.Scale(factor));
        
        Assert.Equal("factor", exception.ParamName);
    }

    // V2D-012: typed/object equality, operators and signed zero.
    [Fact]
    public void Equality_IsExactSymmetricAndConsistentWithOperators()
    {
        DrawVector2D first = new(1.0, 2.0);
        DrawVector2D equal = new(1.0, 2.0);
        DrawVector2D different = new(1.0, 3.0);
        DrawVector2D positiveZero = new(0.0, 0.0);
        DrawVector2D negativeZero = new(-0.0, -0.0);
        object boxed = equal;
        object unrelated = "not a vector";
        
        Assert.True(first.Equals(first));
        Assert.True(first.Equals(equal));
        Assert.True(equal.Equals(first));
        Assert.True(first.Equals(boxed));
        Assert.False(first.Equals((object?)null));
        Assert.False(first.Equals(unrelated));
        Assert.True(first == equal);
        Assert.False(first != equal);
        Assert.False(first == different);
        Assert.True(first != different);
        Assert.True(positiveZero.Equals(negativeZero));
    }

    // V2D-013: equal values must have equal hashes; collisions are permitted.
    [Fact]
    public void GetHashCode_ForEqualVectors_IsEqual()
    {
        DrawVector2D first = new(3.0, 4.0);
        DrawVector2D equal = new(3.0, 4.0);
        DrawVector2D positiveZero = new(0.0, 0.0);
        DrawVector2D negativeZero = new(-0.0, -0.0);
        
        Assert.Equal(first.GetHashCode(), equal.GetHashCode());
        Assert.Equal(positiveZero.GetHashCode(), negativeZero.GetHashCode());
    }

    // V2D-014: absolute tolerance is inclusive and per component.
    [Fact]
    public void AlmostEquals_WithValidTolerances_UsesInclusiveComponentBounds()
    {
        DrawVector2D first = new(1.0, 2.0);
        DrawVector2D slightlyDifferent = new(1.000001, 2.0);
        
        Assert.True(first.AlmostEquals(first, 0.0));
        Assert.True(first.AlmostEquals(slightlyDifferent, 1e-5));
        Assert.False(first.AlmostEquals(slightlyDifferent, 0.0));

        DrawVector2D boundary = new(1.5, 2.5);
        DrawVector2D outside = new(1.5001, 2.0);
        
        Assert.True(first.AlmostEquals(boundary, 0.5));
        Assert.False(first.AlmostEquals(outside, 0.5));
    }

    // V2D-014: invalid absolute tolerances are rejected.
    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void AlmostEquals_WithInvalidTolerance_ThrowsWithParameter(double tolerance)
    {
        DrawVector2D vector = new(1.0, 2.0);
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => vector.AlmostEquals(vector, tolerance));
        
        Assert.Equal("absoluteTolerance", exception.ParamName);
    }

    // V2D-015: both deconstruction forms and invariant G17 formatting.
    [Fact]
    public void DeconstructAndToString_ReturnDocumentedValues()
    {
        DrawVector2D vector = new(4.0, 6.0);
        vector.Deconstruct(out double x, out double y);
        
        Assert.Equal(4.0, x);
        Assert.Equal(6.0, y);

        (double tupleX, double tupleY) = vector;
        
        Assert.Equal(4.0, tupleX);
        Assert.Equal(6.0, tupleY);

        DrawVector2D decimals = new(1.5, -2.25);
        
        Assert.Equal("(1.5, -2.25)", decimals.ToString());
        Assert.Equal("1.5", decimals.X.ToString("G17", CultureInfo.InvariantCulture));
    }
}
