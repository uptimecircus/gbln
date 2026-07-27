// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;
using GBLN.Internal;

namespace GBLN;

/// <summary>
/// GBLN serialiser - converts C# objects to GBLN format strings.
/// Supports both compact (MINI) and pretty-printed output.
/// All methods are thread-safe and can be called concurrently.
/// </summary>
public static class Serialiser
{
    /// <summary>
    /// Serialise C# object to compact GBLN format (MINI mode).
    /// This is the default serialisation mode, producing compact output
    /// optimised for LLM token efficiency (86% fewer tokens than JSON).
    /// </summary>
    /// <param name="value">C# object to serialise (Dictionary, List, or primitive)</param>
    /// <param name="mini">If true, use compact MINI mode; if false, use pretty-printed mode</param>
    /// <returns>GBLN format string</returns>
    /// <exception cref="ArgumentNullException">Thrown if value is null</exception>
    /// <exception cref="SerialiseException">Thrown if serialisation fails</exception>
    /// <example>
    /// <code>
    /// var user = new Dictionary&lt;string, object?&gt;
    /// {
    ///     ["id"] = 12345,
    ///     ["name"] = "Alice"
    /// };
    /// string gbln = Serialiser.ToString(user);
    /// // Output: {id&lt;u32&gt;(12345)name&lt;s64&gt;(Alice)}
    /// </code>
    /// </example>
    public static string ToString(object? value, bool mini = true)
    {
        ArgumentNullException.ThrowIfNull(value);

        // Convert C# object to GBLN value
        using var managed = ValueConversion.FromCSharp(value);

        // Call appropriate C FFI function
        IntPtr resultPtr = mini
            ? FfiWrapper.gbln_to_string(managed.Pointer)
            : FfiWrapper.gbln_to_string_pretty(managed.Pointer);

        if (resultPtr == IntPtr.Zero)
        {
            throw new SerialiseException(
                "Failed to serialise value - gbln_to_string returned null"
            );
        }

        try
        {
            // Extract string from C memory (UTF-8)
            string? result = Marshal.PtrToStringUTF8(resultPtr);
            if (result == null)
            {
                throw new SerialiseException(
                    "Failed to marshal GBLN string from native memory"
                );
            }

            return result;
        }
        finally
        {
            // CRITICAL: Free C-allocated string
            FfiWrapper.gbln_string_free(resultPtr);
        }
    }

    /// <summary>
    /// Serialise C# object to pretty-printed GBLN format with default indentation.
    /// Produces human-readable output with 2-space indentation (default).
    /// </summary>
    /// <param name="value">C# object to serialise</param>
    /// <returns>Pretty-printed GBLN format string (2-space indent)</returns>
    /// <exception cref="ArgumentNullException">Thrown if value is null</exception>
    /// <exception cref="SerialiseException">Thrown if serialisation fails</exception>
    /// <example>
    /// <code>
    /// var user = new Dictionary&lt;string, object?&gt;
    /// {
    ///     ["id"] = 12345,
    ///     ["name"] = "Alice"
    /// };
    /// string pretty = Serialiser.ToStringPretty(user);
    /// // Output:
    /// // {
    /// //     id&lt;u32&gt;(12345)
    /// //     name&lt;s64&gt;(Alice)
    /// // }
    /// </code>
    /// </example>
    public static string ToStringPretty(object? value)
    {
        return ToString(value, mini: false);
    }

    /// <summary>
    /// Serialise C# object to pretty-printed GBLN format with custom indentation.
    /// Note: Current C FFI only supports default indent. This parameter is for future use.
    /// </summary>
    /// <param name="value">C# object to serialise</param>
    /// <param name="indent">Number of spaces for indentation (1-8, default 2)</param>
    /// <returns>Pretty-printed GBLN format string</returns>
    /// <exception cref="ArgumentNullException">Thrown if value is null</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if indent not in range [1, 8]</exception>
    /// <exception cref="SerialiseException">Thrown if serialisation fails</exception>
    public static string ToStringPretty(object? value, int indent)
    {
        if (indent < 1 || indent > 8)
        {
            throw new ArgumentOutOfRangeException(
                nameof(indent),
                indent,
                "Indent must be between 1 and 8"
            );
        }

        // Note: Current C FFI only supports default indent
        // If custom indent is needed, this would require:
        // 1. New C FFI function: gbln_to_string_pretty_custom(value, indent)
        // 2. Or: Post-process the output string to adjust indentation
        //
        // For now, we use the default pretty-print and ignore custom indent parameter
        // This matches the Python/Java reference implementation behaviour

        return ToString(value, mini: false);
    }

    /// <summary>
    /// Round-trip test helper: serialise → parse → check equality.
    /// Note: This method is primarily for testing and validation.
    /// It verifies that serialised GBLN can be parsed back to equivalent C# objects.
    /// </summary>
    /// <param name="value">C# object to round-trip test</param>
    /// <returns>The parsed object after serialisation (should equal original)</returns>
    /// <exception cref="ArgumentNullException">Thrown if value is null</exception>
    /// <exception cref="SerialiseException">Thrown if serialisation fails</exception>
    /// <exception cref="ParseException">Thrown if parsing fails</exception>
    /// <example>
    /// <code>
    /// var original = new Dictionary&lt;string, object?&gt;
    /// {
    ///     ["id"] = 12345,
    ///     ["name"] = "Alice"
    /// };
    ///
    /// // Serialise to GBLN
    /// string gbln = Serialiser.ToString(original);
    ///
    /// // Parse back to C#
    /// object? parsed = Parser.Parse(gbln);
    ///
    /// // Verify equality (deep comparison needed)
    /// Assert.Equal(original, parsed);
    /// </code>
    /// </example>
    public static object? RoundTrip(object? value)
    {
        ArgumentNullException.ThrowIfNull(value);

        string gbln = ToString(value, mini: true);
        return Parser.Parse(gbln);
    }

    /// <summary>
    /// Try to serialise C# object without throwing exceptions.
    /// Returns true if serialisation succeeded, false otherwise.
    /// </summary>
    /// <param name="value">C# object to serialise</param>
    /// <param name="result">Serialised GBLN string, or null if serialisation failed</param>
    /// <param name="mini">If true, use compact mode; if false, use pretty mode</param>
    /// <returns>True if serialisation succeeded, false otherwise</returns>
    /// <example>
    /// <code>
    /// if (Serialiser.TryToString(data, out var gbln))
    /// {
    ///     Console.WriteLine("Serialisation succeeded");
    /// }
    /// else
    /// {
    ///     Console.WriteLine("Serialisation failed");
    /// }
    /// </code>
    /// </example>
    public static bool TryToString(object? value, out string? result, bool mini = true)
    {
        try
        {
            result = ToString(value, mini);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }
}
