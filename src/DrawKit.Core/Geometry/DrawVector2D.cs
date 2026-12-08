using System;
using System.Globalization;

namespace DrawKit.Core.Geometry;

/// <summary>
/// Represents an immutable free vector in a two-dimensional Cartesian plane.
/// Components must be finite and do not imply a physical unit, screen axis, or renderer.
/// </summary>
public readonly struct DrawVector2D : IEquatable<DrawVector2D>
{
    /// <summary>
    /// Gets the horizontal component.
    /// </summary>
    public double X { get; }

    /// <summary>
    /// Gets the vertical component.
    /// </summary>
    public double Y { get; }

    /// <summary>
    /// Gets the zero vector.
    /// </summary>
    public static DrawVector2D Zero => default;

    /// <summary>
    /// Creates a vector from two finite components.
    /// </summary>
    /// <param name="x">
    /// The horizontal component.
    /// </param>
    /// <param name="y">
    /// The vertical component.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="x"/> or <paramref name="y"/> is NaN or infinite.
    /// </exception>
    public DrawVector2D(double x, double y)
    {
        if (!double.IsFinite(x))
        {
            throw new ArgumentOutOfRangeException(nameof(x), x, "The X component must be finite.");
        }

        if (!double.IsFinite(y))
        {
            throw new ArgumentOutOfRangeException(nameof(y), y, "The Y component must be finite.");
        }

        X = x;
        Y = y;
    }

    /// <summary>
    /// Returns the non-negative Euclidean length of the vector.
    /// </summary>
    /// <remarks>
    /// Uses scaled arithmetic to avoid avoidable overflow when squaring components.
    /// Returns positive infinity if the length is not representable as a finite double.
    /// </remarks>
    /// <returns>
    /// The Euclidean length, possibly positive infinity.
    /// </returns>
    public double Length()
    {
        double absoluteX = Math.Abs(X);
        double absoluteY = Math.Abs(Y);
        double largest = Math.Max(absoluteX, absoluteY);
        
        if (largest == 0.0)
        {
            return 0.0;
        }

        double scaledX = absoluteX / largest;
        double scaledY = absoluteY / largest;
        
        return largest * Math.Sqrt(scaledX * scaledX + scaledY * scaledY);
    }

    /// <summary>
    /// Returns the squared Euclidean length.
    /// </summary>
    /// <remarks>
    /// The result can overflow to positive infinity or underflow to zero.
    /// </remarks>
    /// <returns>
    /// The sum of squared components.
    /// </returns>
    public double LengthSquared() => X * X + Y * Y;

    /// <summary>
    /// Returns the scalar product with another vector.
    /// </summary>
    /// <remarks>
    /// Extreme intermediate values can cause infinity or NaN.
    /// </remarks>
    /// <param name="other">
    /// The other vector.
    /// </param>
    /// <returns>
    /// The scalar product, potentially non-finite for extreme inputs.
    /// </returns>
    public double Dot(DrawVector2D other) => X * other.X + Y * other.Y;

    /// <summary>
    /// Returns the two-dimensional scalar cross product (determinant).
    /// </summary>
    /// <remarks>
    /// Positive values indicate a counterclockwise orientation in a conventional
    /// Cartesian frame. Extreme intermediate values can cause infinity or NaN.
    /// </remarks>
    /// <param name="other">
    /// The other vector.
    /// </param>
    /// <returns>
    /// The determinant, potentially non-finite for extreme inputs.
    /// </returns>
    public double Cross(DrawVector2D other) => X * other.Y - Y * other.X;

    /// <summary>
    /// Adds another vector without modifying either operand.
    /// </summary>
    /// <param name="other">
    /// The vector to add.
    /// </param>
    /// <returns>
    /// The resulting vector.
    /// </returns>
    /// <exception cref="OverflowException">
    /// A resulting component is non-finite.
    /// </exception>
    public DrawVector2D Add(DrawVector2D other)
    {
        double newX = X + other.X;
        double newY = Y + other.Y;
        
        EnsureFiniteResult(newX, newY);
        
        return new DrawVector2D(newX, newY);
    }

    /// <summary>
    /// Subtracts another vector without modifying either operand.
    /// </summary>
    /// <param name="other">
    /// The vector to subtract.
    /// </param>
    /// <returns>
    /// The resulting vector.
    /// </returns>
    /// <exception cref="OverflowException">
    /// A resulting component is non-finite.
    /// </exception>
    public DrawVector2D Subtract(DrawVector2D other)
    {
        double newX = X - other.X;
        double newY = Y - other.Y;
        
        EnsureFiniteResult(newX, newY);
        
        return new DrawVector2D(newX, newY);
    }

    /// <summary>
    /// Returns the opposite vector without modifying this instance.
    /// </summary>
    /// <returns>
    /// The vector with both component signs reversed.
    /// </returns>
    public DrawVector2D Negate() => new(-X, -Y);

    /// <summary>
    /// Multiplies both components by a finite scalar.
    /// </summary>
    /// <param name="factor">
    /// A finite multiplier.
    /// </param>
    /// <returns>
    /// The scaled vector.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="factor"/> is NaN or infinite.
    /// </exception>
    /// <exception cref="OverflowException">
    /// A resulting component is non-finite.
    /// </exception>
    public DrawVector2D Scale(double factor)
    {
        if (!double.IsFinite(factor))
        {
            throw new ArgumentOutOfRangeException(nameof(factor), factor, "The scaling factor must be finite.");
        }

        double newX = X * factor;
        double newY = Y * factor;
        
        EnsureFiniteResult(newX, newY);
        
        return new DrawVector2D(newX, newY);
    }

    /// <summary>
    /// Compares components using a finite non-negative absolute tolerance.
    /// </summary>
    /// <param name="other">
    /// The vector to compare.
    /// </param>
    /// <param name="absoluteTolerance">
    /// The finite non-negative tolerance.
    /// </param>
    /// <returns>
    /// True if both component differences are within the tolerance.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="absoluteTolerance"/> is negative, NaN, or infinite.
    /// </exception>
    public bool AlmostEquals(DrawVector2D other, double absoluteTolerance)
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
    /// Deconstructs the vector into its horizontal and vertical components.
    /// </summary>
    /// <param name="x">
    /// Receives the horizontal component.
    /// </param>
    /// <param name="y">
    /// Receives the vertical component.
    /// </param>
    public void Deconstruct(out double x, out double y)
    {
        x = X;
        y = Y;
    }

    /// <summary>
    /// Tests exact equality of both components.
    /// </summary>
    /// <param name="other">
    /// The vector to compare.
    /// </param>
    /// <returns>
    /// True if the components are exactly equal.
    /// </returns>
    public bool Equals(DrawVector2D other) => X.Equals(other.X) && Y.Equals(other.Y);

    /// <summary>
    /// Tests equality against an arbitrary object.
    /// </summary>
    /// <param name="obj">
    /// The object to compare.
    /// </param>
    /// <returns>
    /// True if the object is an equal vector.
    /// </returns>
    public override bool Equals(object? obj) => obj is DrawVector2D other && Equals(other);

    /// <summary>
    /// Returns a hash code consistent with exact equality.
    /// </summary>
    /// <returns>
    /// A process-local hash code, not a persistent identifier.
    /// </returns>
    public override int GetHashCode() => HashCode.Combine(X, Y);

    /// <summary>
    /// Formats both components with invariant culture and G17 precision.
    /// </summary>
    /// <returns>
    /// A string in the form (X, Y).
    /// </returns>
    public override string ToString()
    {
        return $"({X.ToString("G17", CultureInfo.InvariantCulture)}, {Y.ToString("G17", CultureInfo.InvariantCulture)})";
    }

    /// <summary>
    /// Tests exact equality between two vectors.
    /// </summary>
    /// <param name="left">
    /// The first vector.
    /// </param>
    /// <param name="right">
    /// The second vector.
    /// </param>
    /// <returns>
    /// True if both vectors are equal.
    /// </returns>
    public static bool operator ==(DrawVector2D left, DrawVector2D right) => left.Equals(right);

    /// <summary>
    /// Tests whether two vectors are different.
    /// </summary>
    /// <param name="left">
    /// The first vector.
    /// </param>
    /// <param name="right">
    /// The second vector.
    /// </param>
    /// <returns>
    /// True if the vectors differ.
    /// </returns>
    public static bool operator !=(DrawVector2D left, DrawVector2D right) => !left.Equals(right);

    private static void EnsureFiniteResult(double x, double y)
    {
        if (!double.IsFinite(x) || !double.IsFinite(y))
        {
            throw new OverflowException("The resulting vector components must be finite.");
        }
    }
}
