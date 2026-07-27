// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace GBLN.Internal;

/// <summary>
/// Platform detection and native library loading.
/// Supports all 8 GBLN platforms.
/// </summary>
internal static class NativeLibraryLoader
{
    /// <summary>
    /// Detect platform and return library directory name.
    /// </summary>
    /// <returns>Platform-specific directory name (e.g., "linux-x64", "osx-arm64")</returns>
    /// <exception cref="PlatformNotSupportedException">Thrown if platform is not supported</exception>
    internal static string DetectPlatform()
    {
        var rid = RuntimeInformation.RuntimeIdentifier;

        // .NET provides RuntimeIdentifier like "osx-arm64", "linux-x64", etc.
        // Map to our library directory structure

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            var arch = RuntimeInformation.ProcessArchitecture;

            if (arch == Architecture.X64)
            {
                return "linux-x64";
            }
            else if (arch == Architecture.Arm64)
            {
                return "linux-arm64";
            }
            else
            {
                throw new PlatformNotSupportedException(
                    $"Linux {arch} is not supported. " +
                    $"Supported: Linux x64, ARM64"
                );
            }
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            var arch = RuntimeInformation.ProcessArchitecture;

            if (arch == Architecture.Arm64)
            {
                return "osx-arm64";
            }
            else if (arch == Architecture.X64)
            {
                return "osx-x64";
            }
            else
            {
                throw new PlatformNotSupportedException(
                    $"macOS {arch} is not supported. " +
                    $"Supported: macOS ARM64, x64"
                );
            }
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            var arch = RuntimeInformation.ProcessArchitecture;

            if (arch == Architecture.X64)
            {
                return "win-x64";
            }
            else
            {
                throw new PlatformNotSupportedException(
                    $"Windows {arch} is not supported. " +
                    $"Supported: Windows x64"
                );
            }
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.FreeBSD))
        {
            var arch = RuntimeInformation.ProcessArchitecture;

            if (arch == Architecture.X64)
            {
                return "freebsd-x64";
            }
            else if (arch == Architecture.Arm64)
            {
                return "freebsd-arm64";
            }
            else
            {
                throw new PlatformNotSupportedException(
                    $"FreeBSD {arch} is not supported. " +
                    $"Supported: FreeBSD x64, ARM64"
                );
            }
        }
        else
        {
            throw new PlatformNotSupportedException(
                $"Operating system {rid} is not supported. " +
                $"Supported: Linux, macOS, Windows, FreeBSD (x64/ARM64)"
            );
        }
    }

    /// <summary>
    /// Get library file name for current platform.
    /// </summary>
    internal static string GetLibraryFileName()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return "gbln.dll";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return "libgbln.dylib";
        }
        else
        {
            // Linux, FreeBSD, Android
            return "libgbln.so";
        }
    }

    /// <summary>
    /// Static constructor to verify library can be loaded.
    /// Throws early if library is missing or platform unsupported.
    /// </summary>
    static NativeLibraryLoader()
    {
        try
        {
            var platform = DetectPlatform();
            var libName = GetLibraryFileName();

            // Library should be in runtimes/{platform}/native/
            var assemblyDir = Path.GetDirectoryName(typeof(NativeLibraryLoader).Assembly.Location);
            var libraryPath = Path.Combine(assemblyDir!, "runtimes", platform, "native", libName);

            if (!File.Exists(libraryPath))
            {
                // Try environment variable
                var envPath = Environment.GetEnvironmentVariable("GBLN_LIBRARY_PATH");
                if (!string.IsNullOrEmpty(envPath) && File.Exists(envPath))
                {
                    libraryPath = envPath;
                }
                else
                {
                    throw new FileNotFoundException(
                        $"GBLN native library not found.\n" +
                        $"Expected: {libraryPath}\n" +
                        $"Platform: {platform}\n" +
                        $"Library: {libName}\n\n" +
                        $"Troubleshooting:\n" +
                        $"1. Ensure NuGet package restored correctly\n" +
                        $"2. Check runtimes/{platform}/native/ exists\n" +
                        $"3. Set GBLN_LIBRARY_PATH environment variable to custom library location\n\n" +
                        $"Supported platforms: Linux, macOS, Windows, FreeBSD (x64/ARM64)"
                    );
                }
            }

            // Verify library can be loaded (early error detection)
            NativeLibrary.Load(libraryPath);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Failed to initialise GBLN library: {ex.Message}\n" +
                $"See inner exception for details.",
                ex
            );
        }
    }
}
