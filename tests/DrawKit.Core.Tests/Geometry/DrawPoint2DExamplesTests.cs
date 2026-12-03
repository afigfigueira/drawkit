using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DrawKit.Core.Geometry;
using Xunit;

namespace DrawKit.Core.Tests.Geometry;

/// <summary>
/// Executes the operations of the seven documented DrawPoint2D examples
/// (EX-P2D-6.1 through EX-P2D-6.7; criterion P2D-017).
/// A local StringWriter checks console-equivalent output without changing
/// Console.Out or any process-wide culture setting.
/// </summary>
public sealed class DrawPoint2DExamplesTests
{
    // EX-P2D-6.1 — section 6.1: construction and coordinate queries.
    [Fact]
    public void Example_6_1_ConstructionAndQueries()
    {
        DrawPoint2D point = new(10.0, 20.0);
        DrawPoint2D origin = new(0.0, 0.0);

        using StringWriter output = new(CultureInfo.InvariantCulture);
        
        output.WriteLine(point.X);
        output.WriteLine(point.Y);
        output.WriteLine(origin == default(DrawPoint2D));

        Assert.Equal("10\n20\nTrue\n", NormalizeNewLines(output.ToString()));
    }

    // EX-P2D-6.2 — section 6.2: Euclidean distance and squared distance.
    [Fact]
    public void Example_6_2_DistanceBetweenPoints()
    {
        DrawPoint2D start = new(0.0, 0.0);
        DrawPoint2D end = new(3.0, 4.0);
        
        double distance = start.DistanceTo(end);
        double squaredDistance = start.DistanceSquaredTo(end);

        using StringWriter output = new(CultureInfo.InvariantCulture);
        
        output.WriteLine(distance);
        output.WriteLine(squaredDistance);

        Assert.Equal("5\n25\n", NormalizeNewLines(output.ToString()));
    }

    // EX-P2D-6.3 — section 6.3: translation does not mutate the original.
    [Fact]
    public void Example_6_3_TranslationWithoutMutation()
    {
        DrawPoint2D original = new(2.0, 3.0);
        DrawPoint2D translated = original.Translate(5.0, -1.0);

        using StringWriter output = new(CultureInfo.InvariantCulture);
        
        output.WriteLine(original);
        output.WriteLine(translated);

        Assert.Equal("(2, 3)\n(7, 2)\n", NormalizeNewLines(output.ToString()));
        Assert.Equal(2.0, original.X);
        Assert.Equal(3.0, original.Y);
        Assert.Equal(new DrawPoint2D(7.0, 2.0), translated);
    }

    // EX-P2D-6.4 — section 6.4: exact and approximate equality.
    [Fact]
    public void Example_6_4_ExactAndApproximateEquality()
    {
        DrawPoint2D expected = new(1.0, 2.0);
        DrawPoint2D actual = new(1.000001, 2.0);
        
        bool exact = expected == actual;
        bool approximate = expected.AlmostEquals(actual, 0.00001);

        using StringWriter output = new(CultureInfo.InvariantCulture);
        
        output.WriteLine(exact);
        output.WriteLine(approximate);

        Assert.Equal("False\nTrue\n", NormalizeNewLines(output.ToString()));
    }

    // EX-P2D-6.5 — section 6.5: deconstruction and HashSet lookup.
    [Fact]
    public void Example_6_5_DeconstructionAndCollections()
    {
        DrawPoint2D point = new(4.0, 6.0);
        
        (double x, double y) = point;

        HashSet<DrawPoint2D> visited = new();
        
        visited.Add(point);
        
        bool alreadyVisited = visited.Contains(new(x, y));

        using StringWriter output = new(CultureInfo.InvariantCulture);
        
        output.WriteLine(alreadyVisited);

        Assert.Equal("True\n", NormalizeNewLines(output.ToString()));
        Assert.Equal(4.0, x);
        Assert.Equal(6.0, y);
    }

    // EX-P2D-6.6 — section 6.6: invalid coordinate and translation overflow.
    [Fact]
    public void Example_6_6_ErrorHandling()
    {
        using StringWriter output = new(CultureInfo.InvariantCulture);

        try
        {
            DrawPoint2D invalid = new(double.NaN, 0.0);
            
            _ = invalid;
        }
        catch (ArgumentOutOfRangeException exception)
        {
            output.WriteLine(exception.ParamName);
        }

        DrawPoint2D point = new(double.MaxValue, 0.0);
        
        try
        {
            DrawPoint2D invalidTranslation = point.Translate(double.MaxValue, 0.0);
            
            _ = invalidTranslation;
        }
        catch (OverflowException)
        {
            output.WriteLine("O deslocamento excede o intervalo de double.");
        }

        Assert.Equal("x\nO deslocamento excede o intervalo de double.\n",
            NormalizeNewLines(output.ToString()));

        ArgumentOutOfRangeException coordinateException =
            Assert.Throws<ArgumentOutOfRangeException>(() => new DrawPoint2D(double.NaN, 0.0));
        Assert.Equal("x", coordinateException.ParamName);
        Assert.Throws<OverflowException>(() => point.Translate(double.MaxValue, 0.0));
    }

    // EX-P2D-6.7 — section 6.7: executable data setup only; no renderer exists.
    [Fact]
    public void Example_6_7_ConceptualDrawingInputs()
    {
        // A future drawing API might accept these values; rendering is not tested.
        DrawPoint2D center = new(0.5, 0.5);
        
        double radius = 0.25;

        Assert.Equal(0.5, center.X);
        Assert.Equal(0.5, center.Y);
        Assert.Equal(0.25, radius);
    }

    /// <summary>Normalizes platform-specific line endings for exact comparisons.</summary>
    private static string NormalizeNewLines(string text) =>
        text.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\r", "\n", StringComparison.Ordinal);
}
