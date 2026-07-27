// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln;

import com.sun.jna.ptr.PointerByReference;
import dev.gbln.exception.IoException;
import dev.gbln.exception.ParseException;
import dev.gbln.internal.ManagedValue;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;

/**
 * GBLN parser functions.
 *
 * All methods are thread-safe and can be called concurrently.
 *
 * @see <a href="https://gbln.dev/docs">GBLN Documentation</a>
 */
public final class Parser {

    private Parser() {
        // Utility class
    }

    /**
     * Parse GBLN string to Java object.
     *
     * Returns Map, List, or primitive value depending on input.
     *
     * @param gblnString GBLN-formatted string
     * @return Java object (Map, List, or primitive)
     * @throws ParseException if parsing fails
     * @throws IllegalArgumentException if input is null
     *
     * @example
     * <pre>{@code
     * Object data = Parser.parse("user{id<u32>(123)name<s32>(Alice)}");
     * Map<String, Object> user = (Map<String, Object>) data;
     * System.out.println(user.get("name"));  // "Alice"
     * }</pre>
     */
    public static Object parse(String gblnString) throws ParseException {
        if (gblnString == null) {
            throw new IllegalArgumentException("Input string cannot be null");
        }

        PointerByReference outValue = new PointerByReference();
        int result = GblnLibrary.INSTANCE.gbln_parse(gblnString, outValue);

        if (result != GblnLibrary.GBLN_OK) {
            String errorMsg = GblnLibrary.INSTANCE.gbln_get_error_message();
            throw new ParseException(
                    errorMsg != null ? errorMsg : "Parse failed with code: " + result
            );
        }

        if (outValue.getValue() == null) {
            throw new ParseException("Parse returned null pointer");
        }

        try (ManagedValue managed = new ManagedValue(outValue.getValue())) {
            return ValueConversion.toJava(managed);
        } catch (Exception e) {
            throw new ParseException("Failed to convert parsed value to Java", e);
        }
    }

    /**
     * Parse GBLN file to Java object.
     *
     * @param path Path to .gbln file
     * @return Java object (Map, List, or primitive)
     * @throws ParseException if parsing fails
     * @throws IoException if file cannot be read
     * @throws IllegalArgumentException if path is null
     *
     * @example
     * <pre>{@code
     * Object config = Parser.parseFile("config.gbln");
     * }</pre>
     */
    public static Object parseFile(String path) throws ParseException, IoException {
        if (path == null) {
            throw new IllegalArgumentException("Path cannot be null");
        }
        return parseFile(Paths.get(path));
    }

    /**
     * Parse GBLN file to Java object.
     *
     * @param path Path to .gbln file
     * @return Java object (Map, List, or primitive)
     * @throws ParseException if parsing fails
     * @throws IoException if file cannot be read
     * @throws IllegalArgumentException if path is null
     *
     * @example
     * <pre>{@code
     * Path path = Paths.get("config.gbln");
     * Object config = Parser.parseFile(path);
     * }</pre>
     */
    public static Object parseFile(Path path) throws ParseException, IoException {
        if (path == null) {
            throw new IllegalArgumentException("Path cannot be null");
        }

        try {
            String content = Files.readString(path);
            return parse(content);
        } catch (IOException e) {
            throw new IoException("Failed to read file: " + path, e);
        } catch (ParseException e) {
            // Add file context to error
            throw new ParseException("Failed to parse file: " + path + " - " + e.getMessage(), e);
        }
    }
}
