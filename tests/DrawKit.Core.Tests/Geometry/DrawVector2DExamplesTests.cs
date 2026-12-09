using System;
using DrawKit.Core.Geometry;
using Xunit;

namespace DrawKit.Core.Tests.Geometry;

/// <summary>
/// Reproduces the six documented DrawVector2D examples (EX-V2D-6.1 through
/// EX-V2D-6.6) for criterion V2D-017. These tests do not compile Markdown
/// snippets as independent programs and have not yet been executed.
/// </summary>
public sealed class DrawVector2DExamplesTests
{
    // EX-V2D-6.1 — section 6.1: construction and components.
    [Fact]
    public void Example_6_1_ConstructionAndComponents()
    {
        DrawVector2D displacement = new(3.0, 4.0);
        double x = displacement.X;
        double y = displacement.Y;

        Assert.Equal(3.0, x);
        Assert.Equal(4.0, y);
    }

    // EX-V2D-6.2 — section 6.2: Euclidean length and squared length.
    [Fact]
    public void Example_6_2_LengthAndSquaredLength()
    {
        DrawVector2D vector = new(3.0, 4.0);
        double length = vector.Length();
        double squared = vector.LengthSquared();

        Assert.Equal(5.0, length);
        Assert.Equal(25.0, squared);
    }

    // EX-V2D-6.3 — section 6.3: vector arithmetic preserves both operands.
    [Fact]
    public void Example_6_3_ArithmeticWithoutMutation()
    {
        DrawVector2D first = new(2.0, -1.0);
        DrawVector2D second = new(4.0, 5.0);
        DrawVector2D sum = first.Add(second);
        DrawVector2D difference = first.Subtract(second);
        DrawVector2D scaled = first.Scale(2.0);
        DrawVector2D opposite = first.Negate();

        Assert.Equal(new DrawVector2D(6.0, 4.0), sum);
        Assert.Equal(new DrawVector2D(-2.0, -6.0), difference);
        Assert.Equal(new DrawVector2D(4.0, -2.0), scaled);
        Assert.Equal(new DrawVector2D(-2.0, 1.0), opposite);
        Assert.Equal(new DrawVector2D(2.0, -1.0), first);
        Assert.Equal(new DrawVector2D(4.0, 5.0), second);
    }

    // EX-V2D-6.4 — section 6.4: dot product and 2D cross product.
    [Fact]
    public void Example_6_4_DotAndCrossProducts()
    {
        DrawVector2D east = new(1.0, 0.0);
        DrawVector2D north = new(0.0, 1.0);
        double dot = east.Dot(north);
        double cross = east.Cross(north);

        Assert.Equal(0.0, dot);
        Assert.Equal(1.0, cross);
    }

    // EX-V2D-6.5 — section 6.5: equality, approximate equality and deconstruction.
    [Fact]
    public void Example_6_5_EqualityAndDeconstruction()
    {
        DrawVector2D vector = new(1.0, 2.0);
        DrawVector2D same = new(1.0, 2.0);
        bool equal = vector == same;
        bool close = vector.AlmostEquals(same, 0.0);
        (double x, double y) = vector;

        Assert.True(equal);
        Assert.True(close);
        Assert.Equal(1.0, x);
        Assert.Equal(2.0, y);
    }

    // EX-V2D-6.6 — section 6.6: invalid arguments and overflow.
    [Fact]
    public void Example_6_6_InvalidArgumentsAndOverflow()
    {
        DrawVector2D vector = new(1.0, 2.0);

        ArgumentOutOfRangeException componentException =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new DrawVector2D(double.NaN, 0.0));
        
        Assert.Equal("x", componentException.ParamName);

        ArgumentOutOfRangeException factorException =
            Assert.Throws<ArgumentOutOfRangeException>(
                () => vector.Scale(double.PositiveInfinity));
        
        Assert.Equal("factor", factorException.ParamName);

        DrawVector2D maximum = new(double.MaxValue, 1.0);
        
        Assert.Throws<OverflowException>(() => maximum.Scale(2.0));
    }
}
