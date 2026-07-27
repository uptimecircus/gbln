// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

namespace GBLN;

/// <summary>
/// Configuration for GBLN I/O operations.
/// Immutable configuration using init-only properties (C# 9+).
/// </summary>
public sealed class GblnConfig
{
    /// <summary>
    /// Use MINI GBLN format (no whitespace, single line).
    /// </summary>
    public bool MiniMode { get; init; } = true;

    /// <summary>
    /// Enable XZ compression for I/O files (.io.gbln.xz).
    /// </summary>
    public bool Compress { get; init; } = true;

    /// <summary>
    /// XZ compression level (0-9, where 0=fastest, 9=best compression).
    /// </summary>
    public int CompressionLevel { get; init; } = 6;

    /// <summary>
    /// Indentation width for pretty format (spaces).
    /// </summary>
    public int Indent { get; init; } = 2;

    /// <summary>
    /// Remove comments (:| ...) in I/O files.
    /// </summary>
    public bool StripComments { get; init; } = true;

    /// <summary>
    /// Default GBLN configuration.
    /// </summary>
    public static GblnConfig Default { get; } = new();

    /// <summary>
    /// Validate configuration values.
    /// </summary>
    /// <exception cref="ValidationException">Thrown if configuration is invalid</exception>
    public void Validate()
    {
        if (CompressionLevel < 0 || CompressionLevel > 9)
        {
            throw new ValidationException(
                $"Compression level must be 0-9, got: {CompressionLevel}"
            );
        }

        if (Indent < 0)
        {
            throw new ValidationException(
                $"Indent must be >= 0, got: {Indent}"
            );
        }

        if (Indent > 8)
        {
            throw new ValidationException(
                $"Indent must be <= 8 (recommended 2-4), got: {Indent}"
            );
        }
    }

    /// <summary>
    /// Create new config with MINI mode enabled.
    /// </summary>
    public static GblnConfig Mini() => new() { MiniMode = true };

    /// <summary>
    /// Create new config with pretty-printing enabled.
    /// </summary>
    public static GblnConfig Pretty(int indent = 2) => new()
    {
        MiniMode = false,
        Indent = indent
    };

    /// <summary>
    /// Create new config with compression disabled (for debugging).
    /// </summary>
    public static GblnConfig Uncompressed() => new() { Compress = false };
}
