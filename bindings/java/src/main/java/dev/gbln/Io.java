package dev.gbln;

import com.sun.jna.Pointer;
import com.sun.jna.ptr.PointerByReference;
import dev.gbln.exception.IoException;
import dev.gbln.exception.ParseException;
import dev.gbln.exception.SerialiseException;
import dev.gbln.internal.GblnLibrary;
import dev.gbln.internal.ManagedValue;

import java.io.File;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;

/**
 * GBLN I/O operations - read and write GBLN files.
 *
 * <p>Provides filesystem operations for GBLN format, including reading GBLN files
 * into Java objects and writing Java objects to GBLN files.</p>
 *
 * <p><strong>FS-Enabled Binding:</strong> This class is part of the full-featured (FS-enabled)
 * Java binding, providing direct filesystem access through the C FFI layer.</p>
 *
 * <h3>Basic Usage:</h3>
 * <pre>{@code
 * // Read GBLN file
 * Object data = Io.readFile("config.gbln");
 *
 * // Write GBLN file (compact MINI mode)
 * Map<String, Object> config = new HashMap<>();
 * config.put("port", 8080);
 * config.put("debug", false);
 * Io.writeFile("config.gbln", config);
 *
 * // Write pretty-printed GBLN
 * Io.writeFilePretty("config.gbln", config);
 * }</pre>
 *
 * <h3>Path Handling:</h3>
 * <ul>
 *   <li>Supports both {@link String} paths and {@link Path} objects</li>
 *   <li>Relative paths resolved against current working directory</li>
 *   <li>Automatically creates parent directories if needed</li>
 *   <li>UTF-8 encoding used for all file operations</li>
 * </ul>
 *
 * <h3>Error Handling:</h3>
 * <ul>
 *   <li>{@link IoException} - File not found, permission denied, disk full</li>
 *   <li>{@link ParseException} - Invalid GBLN syntax in file</li>
 *   <li>{@link SerialiseException} - Cannot serialise Java object</li>
 * </ul>
 *
 * @see Parser#parseFile(String)
 * @see Serialiser#toString(Object)
 * @since 0.9.0
 */
public final class Io {

    private Io() {
        // Prevent instantiation - utility class
    }

    /**
     * Reads a GBLN file and parses it into a Java object.
     *
     * <p>This method reads the file content and parses it in a single operation,
     * using the C FFI layer's efficient file reading.</p>
     *
     * <h3>Example:</h3>
     * <pre>{@code
     * // Read config file
     * Object config = Io.readFile("config.gbln");
     *
     * // Access as Map
     * Map<String, Object> configMap = (Map<String, Object>) config;
     * int port = ((Long) configMap.get("port")).intValue();
     * }</pre>
     *
     * @param path Path to GBLN file (relative or absolute)
     * @return Parsed Java object (Map for objects, List for arrays, or primitive)
     * @throws IoException If file cannot be read (not found, permission denied, etc.)
     * @throws ParseException If file contains invalid GBLN syntax
     */
    public static Object readFile(String path) throws IoException, ParseException {
        if (path == null || path.isEmpty()) {
            throw new IoException("Path cannot be null or empty");
        }

        // Normalise path (resolve relative paths, expand ~, etc.)
        String normalisedPath = normalise(path);

        // Call C FFI: gbln_read_io(path, &outValue)
        PointerByReference outValue = new PointerByReference();
        int result = GblnLibrary.INSTANCE.gbln_read_io(normalisedPath, outValue);

        if (result != GblnLibrary.GBLN_OK) {
            String errorMsg = getErrorMessage(result, normalisedPath);

            if (result == GblnLibrary.GBLN_ERROR_IO) {
                throw new IoException(errorMsg);
            } else {
                throw new ParseException(errorMsg);
            }
        }

        // Convert GBLN value to Java object
        try (ManagedValue managed = new ManagedValue(outValue.getValue())) {
            return ValueConversion.toJava(managed);
        } catch (SerialiseException e) {
            throw new ParseException("Failed to convert GBLN value to Java object: " + e.getMessage(), e);
        }
    }

    /**
     * Reads a GBLN file using a {@link Path} object.
     *
     * <p>Convenience overload for code using {@link java.nio.file.Path}.</p>
     *
     * @param path Path to GBLN file
     * @return Parsed Java object
     * @throws IoException If file cannot be read
     * @throws ParseException If file contains invalid GBLN syntax
     */
    public static Object readFile(Path path) throws IoException, ParseException {
        if (path == null) {
            throw new IoException("Path cannot be null");
        }
        return readFile(path.toString());
    }

    /**
     * Reads a GBLN file using a {@link File} object.
     *
     * <p>Convenience overload for code using {@link java.io.File}.</p>
     *
     * @param file File to read
     * @return Parsed Java object
     * @throws IoException If file cannot be read
     * @throws ParseException If file contains invalid GBLN syntax
     */
    public static Object readFile(File file) throws IoException, ParseException {
        if (file == null) {
            throw new IoException("File cannot be null");
        }
        return readFile(file.getAbsolutePath());
    }

    /**
     * Writes a Java object to a GBLN file in compact MINI mode.
     *
     * <p>This is the default write mode, producing compact output optimised for
     * LLM token efficiency (86% fewer tokens than JSON).</p>
     *
     * <h3>Example:</h3>
     * <pre>{@code
     * Map<String, Object> config = new HashMap<>();
     * config.put("port", 8080);
     * config.put("debug", false);
     *
     * Io.writeFile("config.gbln", config);
     * // File content: config{port<u16>(8080)debug<b>(f)}
     * }</pre>
     *
     * <p><strong>File Handling:</strong></p>
     * <ul>
     *   <li>Overwrites existing file if present</li>
     *   <li>Creates parent directories if needed</li>
     *   <li>Atomic write (temp file + rename)</li>
     *   <li>UTF-8 encoding</li>
     * </ul>
     *
     * @param path Path to output file (relative or absolute)
     * @param javaValue Java object to serialise and write
     * @throws IoException If file cannot be written (permission denied, disk full, etc.)
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFile(String path, Object javaValue) throws IoException, SerialiseException {
        writeFile(path, javaValue, true);
    }

    /**
     * Writes a Java object to a GBLN file with mode selection.
     *
     * @param path Path to output file
     * @param javaValue Java object to serialise and write
     * @param mini If true, compact mode; if false, pretty-printed mode
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFile(String path, Object javaValue, boolean mini) throws IoException, SerialiseException {
        if (path == null || path.isEmpty()) {
            throw new IoException("Path cannot be null or empty");
        }

        if (javaValue == null) {
            throw new SerialiseException("Cannot write null value - use explicit null handling");
        }

        // Normalise path
        String normalisedPath = normalise(path);

        // Convert Java object to GBLN value
        try (ManagedValue managed = ValueConversion.fromJava(javaValue)) {
            Pointer valuePtr = managed.getPointer();

            // Call C FFI: gbln_write_io(path, value, mini)
            int miniFlag = mini ? 1 : 0;
            int result = GblnLibrary.INSTANCE.gbln_write_io(normalisedPath, valuePtr, miniFlag);

            if (result != GblnLibrary.GBLN_OK) {
                String errorMsg = getErrorMessage(result, normalisedPath);
                throw new IoException(errorMsg);
            }
        }
    }

    /**
     * Writes a Java object to a GBLN file in pretty-printed mode.
     *
     * <p>Produces human-readable output with default indentation (2 spaces).</p>
     *
     * <h3>Example:</h3>
     * <pre>{@code
     * Map<String, Object> config = new HashMap<>();
     * config.put("port", 8080);
     * config.put("debug", false);
     *
     * Io.writeFilePretty("config.gbln", config);
     * // File content:
     * // config{
     * //     port<u16>(8080)
     * //     debug<b>(f)
     * // }
     * }</pre>
     *
     * @param path Path to output file
     * @param javaValue Java object to serialise and write
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFilePretty(String path, Object javaValue) throws IoException, SerialiseException {
        writeFile(path, javaValue, false);
    }

    /**
     * Writes using {@link Path} object (compact mode).
     *
     * @param path Path to output file
     * @param javaValue Java object to write
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFile(Path path, Object javaValue) throws IoException, SerialiseException {
        if (path == null) {
            throw new IoException("Path cannot be null");
        }
        writeFile(path.toString(), javaValue, true);
    }

    /**
     * Writes using {@link Path} object with mode selection.
     *
     * @param path Path to output file
     * @param javaValue Java object to write
     * @param mini If true, compact mode; if false, pretty-printed
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFile(Path path, Object javaValue, boolean mini) throws IoException, SerialiseException {
        if (path == null) {
            throw new IoException("Path cannot be null");
        }
        writeFile(path.toString(), javaValue, mini);
    }

    /**
     * Writes using {@link Path} object (pretty-printed mode).
     *
     * @param path Path to output file
     * @param javaValue Java object to write
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFilePretty(Path path, Object javaValue) throws IoException, SerialiseException {
        if (path == null) {
            throw new IoException("Path cannot be null");
        }
        writeFile(path.toString(), javaValue, false);
    }

    /**
     * Writes using {@link File} object (compact mode).
     *
     * @param file Output file
     * @param javaValue Java object to write
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFile(File file, Object javaValue) throws IoException, SerialiseException {
        if (file == null) {
            throw new IoException("File cannot be null");
        }
        writeFile(file.getAbsolutePath(), javaValue, true);
    }

    /**
     * Writes using {@link File} object with mode selection.
     *
     * @param file Output file
     * @param javaValue Java object to write
     * @param mini If true, compact mode; if false, pretty-printed
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFile(File file, Object javaValue, boolean mini) throws IoException, SerialiseException {
        if (file == null) {
            throw new IoException("File cannot be null");
        }
        writeFile(file.getAbsolutePath(), javaValue, mini);
    }

    /**
     * Writes using {@link File} object (pretty-printed mode).
     *
     * @param file Output file
     * @param javaValue Java object to write
     * @throws IoException If file cannot be written
     * @throws SerialiseException If Java object cannot be serialised
     */
    public static void writeFilePretty(File file, Object javaValue) throws IoException, SerialiseException {
        if (file == null) {
            throw new IoException("File cannot be null");
        }
        writeFile(file.getAbsolutePath(), javaValue, false);
    }

    // ==================== HELPER METHODS ====================

    /**
     * Normalises a file path (resolve relative paths, expand ~, etc.).
     *
     * @param path Input path (may be relative or contain ~)
     * @return Normalised absolute path
     */
    private static String normalise(String path) {
        if (path.startsWith("~")) {
            // Expand ~ to user home directory
            String home = System.getProperty("user.home");
            path = home + path.substring(1);
        }

        // Convert to absolute path
        Path p = Paths.get(path).toAbsolutePath().normalize();
        return p.toString();
    }

    /**
     * Generates a helpful error message based on error code.
     *
     * @param errorCode C FFI error code
     * @param path File path (for context)
     * @return Human-readable error message
     */
    private static String getErrorMessage(int errorCode, String path) {
        switch (errorCode) {
            case GblnLibrary.GBLN_ERROR_IO:
                return String.format(
                    "I/O error accessing file: %s\n" +
                    "Possible causes:\n" +
                    "  - File not found (read)\n" +
                    "  - Permission denied\n" +
                    "  - Disk full (write)\n" +
                    "  - Invalid path",
                    path
                );

            case GblnLibrary.GBLN_ERROR_UNEXPECTED_CHAR:
                return String.format("Parse error: Unexpected character in file: %s", path);

            case GblnLibrary.GBLN_ERROR_UNEXPECTED_EOF:
                return String.format("Parse error: Unexpected end of file: %s", path);

            case GblnLibrary.GBLN_ERROR_UNTERMINATED_VALUE:
                return String.format("Parse error: Unterminated value in file: %s", path);

            case GblnLibrary.GBLN_ERROR_INVALID_TYPE_HINT:
                return String.format("Parse error: Invalid type hint in file: %s", path);

            case GblnLibrary.GBLN_ERROR_TYPE_MISMATCH:
                return String.format("Validation error: Type mismatch in file: %s", path);

            case GblnLibrary.GBLN_ERROR_OUT_OF_RANGE:
                return String.format("Validation error: Value out of range in file: %s", path);

            case GblnLibrary.GBLN_ERROR_DUPLICATE_KEY:
                return String.format("Parse error: Duplicate key in file: %s", path);

            case GblnLibrary.GBLN_ERROR_EMPTY_IDENTIFIER:
                return String.format("Parse error: Empty identifier in file: %s", path);

            case GblnLibrary.GBLN_ERROR_ARRAY_TYPE_MISMATCH:
                return String.format("Validation error: Array type mismatch in file: %s", path);

            case GblnLibrary.GBLN_ERROR_MEMORY:
                return String.format("Memory allocation error while processing file: %s", path);

            default:
                return String.format("Unknown error (code %d) processing file: %s", errorCode, path);
        }
    }
}
