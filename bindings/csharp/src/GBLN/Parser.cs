// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

using GBLN.Internal;

namespace GBLN;

/// <summary>
/// GBLN parser - converts GBLN strings to C# objects.
/// All methods are thread-safe and can be called concurrently.
/// </summary>
public static class Parser
{
    /// <summary>
    /// Parse GBLN string to C# object.
    /// Returns Dictionary&lt;string, object?&gt; for objects,
    /// List&lt;object?&gt; for arrays, or primitive value.
    /// </summary>
    /// <param name="gblnString">GBLN-formatted string</param>
    /// <returns>C# object (Dictionary, List, or primitive)</returns>
    /// <exception cref="ArgumentNullException">Thrown if input is null</exception>
    /// <exception cref="ParseException">Thrown when parsing fails</exception>
    /// <example>
    /// <code>
    /// var data = (Dictionary&lt;string, object?&gt;)Parser.Parse("user{id&lt;u32&gt;(123)name&lt;s32&gt;(Alice)}")!;
    /// var user = (Dictionary&lt;string, object?&gt;)data["user"]!;
    /// Console.WriteLine(user["name"]); // "Alice"
    /// </code>
    /// </example>
    public static object? Parse(string gblnString)
    {
        ArgumentNullException.ThrowIfNull(gblnString);

        int result = FfiWrapper.gbln_parse(gblnString, out IntPtr outValue);

        if (result != FfiWrapper.GBLN_OK)
        {
            string? errorMsg = FfiWrapper.LastErrorMessage();
            throw new ParseException(
                errorMsg ?? $"Parse failed with error code: {result}"
            );
        }

        if (outValue == IntPtr.Zero)
        {
            throw new ParseException("Parse returned null pointer");
        }

        using var managed = new ManagedValue(outValue);
        return ValueConversion.ToCSharp(managed);
    }

    /// <summary>
    /// Parse GBLN file to C# object.
    /// Reads file content and parses it.
    /// </summary>
    /// <param name="path">Path to .gbln file</param>
    /// <returns>C# object (Dictionary, List, or primitive)</returns>
    /// <exception cref="ArgumentNullException">Thrown if path is null</exception>
    /// <exception cref="IoException">Thrown if the file does not exist or cannot be read</exception>
    /// <exception cref="ParseException">Thrown when parsing fails</exception>
    /// <exception cref="IoException">Thrown when file cannot be read</exception>
    /// <example>
    /// <code>
    /// var config = Parser.ParseFile("config.gbln");
    /// var settings = (Dictionary&lt;string, object?&gt;)config;
    /// </code>
    /// </example>
    public static object? ParseFile(string path)
    {
        ArgumentNullException.ThrowIfNull(path); if (path.Length == 0) throw new ArgumentException("Path must not be empty.", nameof(path));

        if (!File.Exists(path))
        {
            throw new IoException($"GBLN file not found: {path}");
        }

        try
        {
            string content = File.ReadAllText(path);
            return Parse(content);
        }
        catch (ParseException)
        {
            throw; // Re-throw parse exceptions as-is
        }
        catch (Exception ex)
        {
            throw new IoException(
                $"Failed to read GBLN file: {path}",
                ex
            );
        }
    }

    /// <summary>
    /// Parse GBLN string asynchronously.
    /// Useful for non-blocking operations in UI applications.
    /// </summary>
    /// <param name="gblnString">GBLN-formatted string</param>
    /// <returns>Task that resolves to C# object</returns>
    /// <exception cref="ArgumentNullException">Thrown if input is null</exception>
    /// <exception cref="ParseException">Thrown when parsing fails</exception>
    /// <example>
    /// <code>
    /// var data = await Parser.ParseAsync(gblnString);
    /// </code>
    /// </example>
    public static Task<object?> ParseAsync(string gblnString)
    {
        ArgumentNullException.ThrowIfNull(gblnString);

        return Task.Run(() => Parse(gblnString));
    }

    /// <summary>
    /// Parse GBLN file asynchronously.
    /// Useful for non-blocking I/O in UI applications.
    /// </summary>
    /// <param name="path">Path to .gbln file</param>
    /// <returns>Task that resolves to C# object</returns>
    /// <exception cref="ArgumentNullException">Thrown if path is null</exception>
    /// <exception cref="IoException">Thrown if the file does not exist or cannot be read</exception>
    /// <exception cref="ParseException">Thrown when parsing fails</exception>
    /// <exception cref="IoException">Thrown when file cannot be read</exception>
    /// <example>
    /// <code>
    /// var config = await Parser.ParseFileAsync("config.gbln");
    /// </code>
    /// </example>
    public static async Task<object?> ParseFileAsync(string path)
    {
        ArgumentNullException.ThrowIfNull(path); if (path.Length == 0) throw new ArgumentException("Path must not be empty.", nameof(path));

        if (!File.Exists(path))
        {
            throw new IoException($"GBLN file not found: {path}");
        }

        try
        {
            string content = await File.ReadAllTextAsync(path);
            return await ParseAsync(content);
        }
        catch (ParseException)
        {
            throw; // Re-throw parse exceptions as-is
        }
        catch (Exception ex)
        {
            throw new IoException(
                $"Failed to read GBLN file: {path}",
                ex
            );
        }
    }

    /// <summary>
    /// Try to parse GBLN string without throwing exceptions.
    /// Returns true if parsing succeeded, false otherwise.
    /// </summary>
    /// <param name="gblnString">GBLN-formatted string</param>
    /// <param name="result">Parsed object, or null if parsing failed</param>
    /// <returns>True if parsing succeeded, false otherwise</returns>
    /// <example>
    /// <code>
    /// if (Parser.TryParse(input, out var data))
    /// {
    ///     Console.WriteLine("Parse succeeded");
    /// }
    /// else
    /// {
    ///     Console.WriteLine("Parse failed");
    /// }
    /// </code>
    /// </example>
    public static bool TryParse(string gblnString, out object? result)
    {
        try
        {
            result = Parse(gblnString);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }
}
