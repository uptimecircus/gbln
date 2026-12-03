// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

using GBLN.Internal;

namespace GBLN;

/// <summary>
/// GBLN I/O operations - read and write GBLN files.
/// Provides filesystem operations for GBLN format, including reading GBLN files
/// into C# objects and writing C# objects to GBLN files.
/// FS-enabled binding: Full filesystem access through C FFI layer.
/// </summary>
public static class Io
{
    /// <summary>
    /// Read GBLN file and parse it into a C# object.
    /// This method reads the file content and parses it in a single operation,
    /// using the C FFI layer's efficient file reading.
    /// </summary>
    /// <param name="path">Path to GBLN file (relative or absolute)</param>
    /// <returns>Parsed C# object (Dictionary for objects, List for arrays, or primitive)</returns>
    /// <exception cref="ArgumentNullException">Thrown if path is null or empty</exception>
    /// <exception cref="IoException">Thrown if file cannot be read (not found, permission denied, etc.)</exception>
    /// <exception cref="ParseException">Thrown if file contains invalid GBLN syntax</exception>
    /// <example>
    /// <code>
    /// // Read config file
    /// var config = Io.ReadFile("config.gbln");
    /// var configMap = (Dictionary&lt;string, object?&gt;)config;
    /// int port = (int)(long)configMap["port"];
    /// </code>
    /// </example>
    public static object? ReadFile(string path)
    {
        ArgumentNullException.ThrowIfNull(path); if (path.Length == 0) throw new ArgumentException("Path must not be empty.", nameof(path));

        int result = FfiWrapper.gbln_read_io(path, out IntPtr outValue);

        if (result != FfiWrapper.GBLN_OK)
        {
            string? errorMsg = FfiWrapper.LastErrorMessage();

            if (result == FfiWrapper.GBLN_ERROR_IO)
            {
                throw new IoException(
                    errorMsg ?? $"Failed to read GBLN file: {path}"
                );
            }
            else
            {
                throw new ParseException(
                    errorMsg ?? $"Parse error in file: {path}"
                );
            }
        }

        if (outValue == IntPtr.Zero)
        {
            throw new IoException($"Read returned null pointer for file: {path}");
        }

        using var managed = new ManagedValue(outValue);
        return ValueConversion.ToCSharp(managed);
    }

    /// <summary>
    /// Read GBLN file asynchronously.
    /// </summary>
    /// <param name="path">Path to GBLN file</param>
    /// <returns>Task that resolves to parsed C# object</returns>
    /// <exception cref="ArgumentNullException">Thrown if path is null or empty</exception>
    /// <exception cref="IoException">Thrown if file cannot be read</exception>
    /// <exception cref="ParseException">Thrown if file contains invalid GBLN syntax</exception>
    public static Task<object?> ReadFileAsync(string path)
    {
        ArgumentNullException.ThrowIfNull(path); if (path.Length == 0) throw new ArgumentException("Path must not be empty.", nameof(path));

        return Task.Run(() => ReadFile(path));
    }

    /// <summary>
    /// Write C# object to a GBLN file in compact MINI mode.
    /// This is the default write mode, producing compact output optimised for
    /// LLM token efficiency (86% fewer tokens than JSON).
    /// </summary>
    /// <param name="path">Path to output file (relative or absolute)</param>
    /// <param name="value">C# object to serialise and write</param>
    /// <param name="mini">If true, compact mode; if false, pretty-printed mode</param>
    /// <exception cref="ArgumentNullException">Thrown if path is null/empty or value is null</exception>
    /// <exception cref="IoException">Thrown if file cannot be written (permission denied, disk full, etc.)</exception>
    /// <exception cref="SerialiseException">Thrown if C# object cannot be serialised</exception>
    /// <example>
    /// <code>
    /// var config = new Dictionary&lt;string, object?&gt;
    /// {
    ///     ["port"] = 8080,
    ///     ["debug"] = false
    /// };
    /// Io.WriteFile("config.gbln", config);
    /// // File content: {port&lt;u16&gt;(8080)debug&lt;b&gt;(f)}
    /// </code>
    /// </example>
    public static void WriteFile(string path, object? value, bool mini = true)
    {
        ArgumentNullException.ThrowIfNull(path); if (path.Length == 0) throw new ArgumentException("Path must not be empty.", nameof(path));
        ArgumentNullException.ThrowIfNull(value);

        // Convert C# object to GBLN value
        using var managed = ValueConversion.FromCSharp(value);

        // Plain text, MINI or pretty: no compression
        var config = FfiWrapper.gbln_config_new(mini, false, 6, 2, true);
        int result;
        try
        {
            result = FfiWrapper.gbln_write_io(managed.Pointer, path, config);
        }
        finally
        {
            FfiWrapper.gbln_config_free(config);
        }

        if (result != FfiWrapper.GBLN_OK)
        {
            string? errorMsg = FfiWrapper.LastErrorMessage();
            throw new IoException(
                errorMsg ?? $"Failed to write GBLN file: {path}"
            );
        }
    }

    /// <summary>
    /// Write C# object to a GBLN file in pretty-printed mode.
    /// Produces human-readable output with default indentation (2 spaces).
    /// </summary>
    /// <param name="path">Path to output file</param>
    /// <param name="value">C# object to serialise and write</param>
    /// <exception cref="ArgumentNullException">Thrown if path is null/empty or value is null</exception>
    /// <exception cref="IoException">Thrown if file cannot be written</exception>
    /// <exception cref="SerialiseException">Thrown if C# object cannot be serialised</exception>
    /// <example>
    /// <code>
    /// var config = new Dictionary&lt;string, object?&gt;
    /// {
    ///     ["port"] = 8080,
    ///     ["debug"] = false
    /// };
    /// Io.WriteFilePretty("config.gbln", config);
    /// // File content:
    /// // {
    /// //     port&lt;u16&gt;(8080)
    /// //     debug&lt;b&gt;(f)
    /// // }
    /// </code>
    /// </example>
    public static void WriteFilePretty(string path, object? value)
    {
        WriteFile(path, value, mini: false);
    }

    /// <summary>
    /// Write C# object to file asynchronously (compact mode).
    /// </summary>
    /// <param name="path">Path to output file</param>
    /// <param name="value">C# object to write</param>
    /// <param name="mini">If true, compact mode; if false, pretty-printed</param>
    /// <returns>Task representing the async operation</returns>
    /// <exception cref="ArgumentNullException">Thrown if path is null/empty or value is null</exception>
    /// <exception cref="IoException">Thrown if file cannot be written</exception>
    /// <exception cref="SerialiseException">Thrown if C# object cannot be serialised</exception>
    public static Task WriteFileAsync(string path, object? value, bool mini = true)
    {
        ArgumentNullException.ThrowIfNull(path); if (path.Length == 0) throw new ArgumentException("Path must not be empty.", nameof(path));
        ArgumentNullException.ThrowIfNull(value);

        return Task.Run(() => WriteFile(path, value, mini));
    }

    /// <summary>
    /// Write C# object to file asynchronously (pretty-printed mode).
    /// </summary>
    /// <param name="path">Path to output file</param>
    /// <param name="value">C# object to write</param>
    /// <returns>Task representing the async operation</returns>
    /// <exception cref="ArgumentNullException">Thrown if path is null/empty or value is null</exception>
    /// <exception cref="IoException">Thrown if file cannot be written</exception>
    /// <exception cref="SerialiseException">Thrown if C# object cannot be serialised</exception>
    public static Task WriteFilePrettyAsync(string path, object? value)
    {
        return WriteFileAsync(path, value, mini: false);
    }

    /// <summary>
    /// Try to read GBLN file without throwing exceptions.
    /// Returns true if reading succeeded, false otherwise.
    /// </summary>
    /// <param name="path">Path to GBLN file</param>
    /// <param name="result">Parsed object, or null if reading failed</param>
    /// <returns>True if reading succeeded, false otherwise</returns>
    /// <example>
    /// <code>
    /// if (Io.TryReadFile("config.gbln", out var config))
    /// {
    ///     Console.WriteLine("Read succeeded");
    /// }
    /// else
    /// {
    ///     Console.WriteLine("Read failed");
    /// }
    /// </code>
    /// </example>
    public static bool TryReadFile(string path, out object? result)
    {
        try
        {
            result = ReadFile(path);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    /// <summary>
    /// Try to write GBLN file without throwing exceptions.
    /// Returns true if writing succeeded, false otherwise.
    /// </summary>
    /// <param name="path">Path to output file</param>
    /// <param name="value">C# object to write</param>
    /// <param name="mini">If true, compact mode; if false, pretty mode</param>
    /// <returns>True if writing succeeded, false otherwise</returns>
    /// <example>
    /// <code>
    /// if (Io.TryWriteFile("config.gbln", data))
    /// {
    ///     Console.WriteLine("Write succeeded");
    /// }
    /// else
    /// {
    ///     Console.WriteLine("Write failed");
    /// }
    /// </code>
    /// </example>
    public static bool TryWriteFile(string path, object? value, bool mini = true)
    {
        try
        {
            WriteFile(path, value, mini);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
