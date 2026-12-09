using System;
using System.Globalization;

namespace DrawKit.Core.Geometry;

/// <summary>
/// Represents an immutable position in a two-dimensional Cartesian plane.
/// Coordinates are finite <see cref="double"/> values and do not imply a
/// graphical coordinate system or physical unit.
/// </summary>
public readonly struct DrawPoint2D : IEquatable<DrawPoint2D>
{
    /// <summary>
    /// Gets the horizontal coordinate.
    /// </summary>
    public double X { get; }

    /// <summary>
    /// Gets the vertical coordinate.
    /// </summary>
    public double Y { get; }

    /// <summary>
    /// Creates a point with finite Cartesian coordinates.
    /// </summary>
    /// <param name="x">
    /// The horizontal coordinate.
    /// </param>
    /// <param name="y">
    /// The vertical coordinate.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="x"/> or <paramref name="y"/> is NaN or infinite.
    /// </exception>
    public DrawPoint2D(double x, double y)
    {
        if (!double.IsFinite(x))
        {
            throw new ArgumentOutOfRangeException(nameof(x), 
                x, 
                "The X coordinate must be finite.");
        }

        if (!double.IsFinite(y))
        {
            throw new ArgumentOutOfRangeException(nameof(y), 
                y, 
                "The Y coordinate must be finite.");
        }

        X = x;
        Y = y;
    }

    /// <summary>
    /// Returns the Euclidean distance to another point.
    /// </summary>
    /// <remarks>
    /// Uses scaled arithmetic to avoid avoidable overflow when squaring the
    /// coordinate differences. Returns positive infinity when the result
    /// cannot be represented as a finite <see cref="double"/>.
    /// </remarks>
    /// <param name="other">
    /// The other point.
    /// </param>
    /// <returns>
    /// The non-negative Euclidean distance.
    /// </returns>
    public double DistanceTo(DrawPoint2D other)
    {
        double deltaX = Math.Abs(X - other.X);
        double deltaY = Math.Abs(Y - other.Y);

        double largest = Math.Max(deltaX, deltaY);

        if (largest == 0.0 || double.IsPositiveInfinity(largest))
        {
            return largest;
        }

        double scaledX = deltaX / largest;
        double scaledY = deltaY / largest;

        return largest * Math.Sqrt(scaledX * scaledX + scaledY * scaledY);
    }

    /// <summary>
    /// Returns the squared Euclidean distance to another point.
    /// </summary>
    /// <remarks>
    /// The square may overflow to positive infinity even when
    /// <see cref="DistanceTo(DrawPoint2D)"/> is finite.
    /// </remarks>
    /// <param name="other">
    /// The other point.
    /// </param>
    /// <returns>
    /// The sum of the squared coordinate differences.
    /// </returns>
    public double DistanceSquaredTo(DrawPoint2D other)
    {
        double deltaX = X - other.X;
        double deltaY = Y - other.Y;

        return deltaX * deltaX + deltaY * deltaY;
    }

    /// <summary>
    /// Returns a new point translated by the given components.
    /// </summary>
    /// <param name="deltaX">
    /// Horizontal displacement; must be finite.
    /// </param>
    /// <param name="deltaY">
    /// Vertical displacement; must be finite.
    /// </param>
    /// <returns>
    /// A translated point, leaving this instance unchanged.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A displacement is NaN or infinite.
    /// </exception>
    /// <exception cref="OverflowException">
    /// A resulting coordinate is not finite.
    /// </exception>
    public DrawPoint2D Translate(double deltaX, double deltaY)
    {
        if (!double.IsFinite(deltaX))
        {
            throw new ArgumentOutOfRangeException(
                nameof(deltaX), 
                deltaX, 
                "The horizontal displacement must be finite.");
        }

        if (!double.IsFinite(deltaY))
        {
            throw new ArgumentOutOfRangeException(
                nameof(deltaY), 
                deltaY, 
                "The vertical displacement must be finite.");
        }

        double newX = X + deltaX;
        double newY = Y + deltaY;

        if (!double.IsFinite(newX) || !double.IsFinite(newY))
        {
            throw new OverflowException("The translated coordinates must be finite.");
        }

        return new DrawPoint2D(newX, newY);
    }

    /// <summary>
    /// Returns a new point translated by the given vector.
    /// </summary>
    /// <param name="displacement">
    /// The translation in the point's coordinate frame.
    /// </param>
    /// <returns>
    /// A translated point, leaving the point and vector unchanged.
    /// </returns>
    /// <exception cref="OverflowException">
    /// A resulting coordinate cannot be represented as a finite double.
    /// </exception>
    public DrawPoint2D Translate(DrawVector2D displacement)
    {
        return Translate(displacement.X, displacement.Y);
    }

    /// <summary>
    /// Compares two points using an absolute tolerance per coordinate.
    /// </summary>
    /// <param name="other">
    /// The point to compare.
    /// </param>
    /// <param name="absoluteTolerance">
    /// A finite, non-negative absolute tolerance.
    /// </param>
    /// <returns>
    /// True if both component differences are within the tolerance.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="absoluteTolerance"/> is negative, NaN or infinite.
    /// </exception>
    public bool AlmostEquals(DrawPoint2D other, double absoluteTolerance)
    {
        if (!double.IsFinite(absoluteTolerance) || absoluteTolerance < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(absoluteTolerance), 
                absoluteTolerance,
                "The absolute tolerance must be finite and non-negative.");
        }

        return Math.Abs(X - other.X) <= absoluteTolerance
            && Math.Abs(Y - other.Y) <= absoluteTolerance;
    }

    /// <summary>
    /// Deconstructs the point into horizontal and vertical coordinates.
    /// </summary>
    /// <param name="x">
    /// Receives the horizontal coordinate.
    /// </param>
    /// <param name="y">
    /// Receives the vertical coordinate.
    /// </param>
    public void Deconstruct(out double x, out double y)
    {
        x = X;
        y = Y;
    }

    /// <summary>
    /// Tests exact component-wise equality against another point.
    /// </summary>
    /// <param name="other">
    /// The point to compare.
    /// </param>
    /// <returns>
    /// True when both coordinates are equal.
    /// </returns>
    public bool Equals(DrawPoint2D other) => X.Equals(other.X) && Y.Equals(other.Y);

    /// <summary>
    /// Tests whether an object is an equal point.
    /// </summary>
    /// <param name="obj">
    /// The object to compare.
    /// </param>
    /// <returns>
    /// True if the object is an equal <see cref="DrawPoint2D"/>.
    /// </returns>
    public override bool Equals(object? obj) => obj is DrawPoint2D other && Equals(other);

    /// <summary>
    /// Returns a hash code consistent with exact equality.
    /// </summary>
    /// <returns>
    /// A process-local hash code; not a persistent identifier.
    /// </returns>
    public override int GetHashCode() => HashCode.Combine(X, Y);

    /// <summary>
    /// Formats the point using invariant culture and G17 precision.
    /// </summary>
    /// <returns>
    /// A string in the form (X, Y).
    /// </returns>
    public override string ToString()
    {
        return $"({X.ToString("G17", CultureInfo.InvariantCulture)}, {Y.ToString("G17", CultureInfo.InvariantCulture)})";
    }

    /// <summary>
    /// Tests whether two points have exactly equal coordinates.
    /// </summary>
    /// <param name="left">
    /// The first point.
    /// </param>
    /// <param name="right">
    /// The second point.
    /// </param>
    /// <returns>
    /// True when both points are equal.
    /// </returns>
    public static bool operator ==(DrawPoint2D left, DrawPoint2D right) => left.Equals(right);

    /// <summary>
    /// Tests whether two points differ in at least one coordinate.
    /// </summary>
    /// <param name="left">
    /// The first point.
    /// </param>
    /// <param name="right">
    /// The second point.
    /// </param>
    /// <returns>
    /// True when the points are not equal.
    /// </returns>
    public static bool operator !=(DrawPoint2D left, DrawPoint2D right) => !left.Equals(right);
}
