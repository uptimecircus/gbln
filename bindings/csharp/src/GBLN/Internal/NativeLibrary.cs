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

        if (OperatingSystem.IsAndroid())
        {
            var arch = RuntimeInformation.ProcessArchitecture;
            if (arch == Architecture.Arm64)
            {
                return "android-arm64";
            }
            else if (arch == Architecture.X64)
            {
                return "android-x64";
            }
            else
            {
                throw new PlatformNotSupportedException(
                    $"Android {arch} is not supported. " +
                    $"Supported: Android ARM64, x64"
                );
            }
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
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
            else
            {
                throw new PlatformNotSupportedException(
                    $"macOS {arch} is not supported. " +
                    $"Supported: macOS ARM64"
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
                $"Supported: Linux, FreeBSD, Android (x64/ARM64), macOS ARM64, Windows x64"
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
    /// Register the resolver when the assembly loads, so every
    /// [DllImport("gbln")] binds to the library found here rather than to a
    /// file named "gbln" beside the .NET runtime.
    /// </summary>
    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void RegisterResolver()
    {
        NativeLibrary.SetDllImportResolver(typeof(NativeLibraryLoader).Assembly, Resolve);
    }

    private static readonly Lazy<IntPtr> Handle = new(LoadLibrary);

    private static IntPtr Resolve(string name, System.Reflection.Assembly assembly, DllImportSearchPath? searchPath)
    {
        return name == "gbln" ? Handle.Value : IntPtr.Zero;
    }

    /// <summary>
    /// Load the library named by GBLN_LIBRARY_PATH, else the one in
    /// runtimes/{platform}/native/ beside the assembly (a portable build of
    /// a project or package reference). Otherwise return zero and let .NET
    /// probe as for any native asset of a package (deps.json, app folder).
    /// </summary>
    private static IntPtr LoadLibrary()
    {
        var envPath = Environment.GetEnvironmentVariable("GBLN_LIBRARY_PATH");
        if (!string.IsNullOrEmpty(envPath))
        {
            if (!File.Exists(envPath))
            {
                throw new FileNotFoundException($"GBLN_LIBRARY_PATH names no file: {envPath}");
            }
            return NativeLibrary.Load(envPath);
        }

        var assemblyDir = Path.GetDirectoryName(typeof(NativeLibraryLoader).Assembly.Location);
        if (!string.IsNullOrEmpty(assemblyDir))
        {
            var libraryPath = Path.Combine(assemblyDir, "runtimes", DetectPlatform(), "native", GetLibraryFileName());
            if (File.Exists(libraryPath))
            {
                return NativeLibrary.Load(libraryPath);
            }
        }
        return IntPtr.Zero;
    }
}
