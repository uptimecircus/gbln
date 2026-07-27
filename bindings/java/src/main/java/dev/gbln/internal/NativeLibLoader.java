// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln.internal;

import com.sun.jna.Library;
import com.sun.jna.Native;
import dev.gbln.GblnLibrary;
import dev.gbln.exception.GblnException;

import java.io.File;
import java.io.IOException;
import java.io.InputStream;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.nio.file.StandardCopyOption;

/**
 * Native library loader with platform detection.
 *
 * Loads libgbln from:
 * 1. GBLN_LIBRARY_PATH environment variable
 * 2. Bundled native/{platform}/ in JAR
 * 3. ../../core/ffi/libs/{platform}/ (development)
 *
 * Internal use only.
 */
public final class NativeLibLoader {

    private NativeLibLoader() {
        // Utility class
    }

    /**
     * Load GblnLibrary with platform detection.
     *
     * @return Loaded library instance
     * @throws GblnException if library cannot be loaded
     */
    public static GblnLibrary load() {
        try {
            // 1. Try environment variable first
            String envPath = System.getenv("GBLN_LIBRARY_PATH");
            if (envPath != null && !envPath.isEmpty()) {
                File envFile = new File(envPath);
                if (envFile.exists()) {
                    return Native.load(envFile.getAbsolutePath(), GblnLibrary.class);
                }
            }

            // 2. Detect platform
            PlatformInfo platform = detectPlatform();

            // 3. Try bundled library in JAR
            String resourcePath = "/native/" + platform.directory + "/" + platform.libraryName;
            InputStream resourceStream = NativeLibLoader.class.getResourceAsStream(resourcePath);

            if (resourceStream != null) {
                // Extract to temp file
                Path tempFile = extractToTempFile(resourceStream, platform.libraryName);
                return Native.load(tempFile.toString(), GblnLibrary.class);
            }

            // 4. Try development path (relative to bindings/java/)
            Path devPath = Paths.get("../../core/ffi/libs")
                    .resolve(platform.directory)
                    .resolve(platform.libraryName)
                    .toAbsolutePath()
                    .normalize();

            if (Files.exists(devPath)) {
                return Native.load(devPath.toString(), GblnLibrary.class);
            }

            // Failed to find library
            throw new GblnException(
                    "Failed to load GBLN library for platform: " + platform.directory + "\n" +
                    "Tried:\n" +
                    "  1. GBLN_LIBRARY_PATH environment variable\n" +
                    "  2. Bundled library: " + resourcePath + "\n" +
                    "  3. Development path: " + devPath + "\n" +
                    "\n" +
                    "Platform detected: " + platform.osName + " " + platform.osArch + "\n" +
                    "Expected library: " + platform.libraryName
            );

        } catch (Exception e) {
            throw new RuntimeException("Failed to load GBLN native library", e);
        }
    }

    /**
     * Detect current platform.
     *
     * @return Platform information
     * @throws GblnException if platform is unsupported
     */
    private static PlatformInfo detectPlatform() throws GblnException {
        String osName = System.getProperty("os.name").toLowerCase();
        String osArch = System.getProperty("os.arch").toLowerCase();

        // Normalise architecture names
        boolean isX64 = osArch.contains("amd64") || osArch.contains("x86_64");
        boolean isArm64 = osArch.contains("aarch64") || osArch.contains("arm64");

        if (osName.contains("linux")) {
            if (isX64) {
                return new PlatformInfo("linux-x64", "libgbln.so", osName, osArch);
            } else if (isArm64) {
                return new PlatformInfo("linux-arm64", "libgbln.so", osName, osArch);
            }
        } else if (osName.contains("mac") || osName.contains("darwin")) {
            if (isArm64) {
                return new PlatformInfo("macos-arm64", "libgbln.dylib", osName, osArch);
            } else if (isX64) {
                return new PlatformInfo("macos-x64", "libgbln.dylib", osName, osArch);
            }
        } else if (osName.contains("windows")) {
            if (isX64) {
                return new PlatformInfo("windows-x64", "gbln.dll", osName, osArch);
            }
        } else if (osName.contains("freebsd")) {
            if (isX64) {
                return new PlatformInfo("freebsd-x64", "libgbln.so", osName, osArch);
            } else if (isArm64) {
                return new PlatformInfo("freebsd-arm64", "libgbln.so", osName, osArch);
            }
        }

        throw new GblnException(
                "Unsupported platform: " + osName + " " + osArch + "\n" +
                "GBLN supports:\n" +
                "  - Linux (x64, ARM64)\n" +
                "  - macOS (x64, ARM64)\n" +
                "  - Windows (x64)\n" +
                "  - FreeBSD (x64, ARM64)\n" +
                "  - Android (ARM64, x64)\n" +
                "\n" +
                "For custom builds, set GBLN_LIBRARY_PATH environment variable."
        );
    }

    /**
     * Extract library from JAR to temporary file.
     *
     * @param stream Input stream from JAR
     * @param libraryName Library filename
     * @return Path to extracted file
     * @throws IOException if extraction fails
     */
    private static Path extractToTempFile(InputStream stream, String libraryName) throws IOException {
        // Create temp file
        String suffix = libraryName.substring(libraryName.lastIndexOf('.'));
        Path tempFile = Files.createTempFile("gbln-", suffix);
        tempFile.toFile().deleteOnExit();

        // Copy from JAR to temp file
        Files.copy(stream, tempFile, StandardCopyOption.REPLACE_EXISTING);
        stream.close();

        // Make executable (for .so and .dylib)
        tempFile.toFile().setExecutable(true, false);

        return tempFile;
    }

    /**
     * Platform information container.
     */
    private static class PlatformInfo {
        final String directory;
        final String libraryName;
        final String osName;
        final String osArch;

        PlatformInfo(String directory, String libraryName, String osName, String osArch) {
            this.directory = directory;
            this.libraryName = libraryName;
            this.osName = osName;
            this.osArch = osArch;
        }
    }
}
