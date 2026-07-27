package dev.gbln;

import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.io.TempDir;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

/**
 * I/O Tests for GBLN Java Binding (BETA v0.9.0 Certification #900)
 *
 * This template covers 6 tests:
 * - File operations (2): Read/write GBLN files
 * - XZ compression (2): Read/write XZ-compressed GBLN files
 * - Error handling (2): File not found, invalid paths, corrupted files
 *
 * Java uses NIO (java.nio.file) for file operations.
 * XZ compression requires xz-java library or similar.
 *
 * Based on actual Java binding I/O patterns from bindings/java/src/test/java/dev/gbln/IoTest.java
 */
public class IoTest {

    @TempDir
    Path tempDir;

    private Path testFile;
    private Path testFileXz;

    @BeforeEach
    public void setUp() {
        testFile = tempDir.resolve("test.gbln");
        testFileXz = tempDir.resolve("test.gbln.xz");
    }

    @AfterEach
    public void tearDown() throws IOException {
        // Clean up test files
        if (Files.exists(testFile)) {
            Files.delete(testFile);
        }
        if (Files.exists(testFileXz)) {
            Files.delete(testFileXz);
        }
    }

    // ========================================
    // File Operations Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("Write and read GBLN file")
    public void testWriteReadFile() throws Exception {
        // Create test data
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345L);
        user.put("name", "Alice Johnson");
        user.put("age", 30L);
        user.put("active", true);

        Map<String, Object> root = new HashMap<>();
        root.put("user", user);

        // Write to file
        Gbln.writeFile(testFile.toString(), root);
        assertTrue(Files.exists(testFile));

        // Read from file
        Map<?, ?> readData = (Map<?, ?>) Gbln.readFile(testFile.toString());
        assertNotNull(readData);

        Map<?, ?> readUser = (Map<?, ?>) readData.get("user");
        assertEquals(12345L, readUser.get("id"));
        assertEquals("Alice Johnson", readUser.get("name"));
        assertEquals(30L, readUser.get("age"));
        assertEquals(true, readUser.get("active"));
    }

    @Test
    @DisplayName("Write and read GBLN file with config")
    public void testWriteReadFileWithConfig() throws Exception {
        // Create test data
        Map<String, Object> data = new HashMap<>();
        data.put("value", 42L);
        data.put("text", "Hello World");

        // Write with pretty formatting
        GblnConfig config = GblnConfig.builder()
                .compact(false)
                .indentSize(2)
                .includeTypeHints(true)
                .build();

        Gbln.writeFile(testFile.toString(), data, config);
        assertTrue(Files.exists(testFile));

        // Verify file content is formatted
        String content = Files.readString(testFile);
        assertTrue(content.contains("\n")); // Has newlines (pretty format)

        // Read back
        Map<?, ?> readData = (Map<?, ?>) Gbln.readFile(testFile.toString());
        assertEquals(42L, readData.get("value"));
        assertEquals("Hello World", readData.get("text"));
    }

    // ========================================
    // XZ Compression Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("Write and read XZ-compressed GBLN file")
    public void testWriteReadFileXz() throws Exception {
        // Create test data
        Map<String, Object> employees = new HashMap<>();

        for (int i = 1; i <= 10; i++) {
            Map<String, Object> employee = new HashMap<>();
            employee.put("id", (long) i);
            employee.put("name", "Employee " + i);
            employee.put("salary", 50000L + (i * 1000L));
            employees.put("emp" + i, employee);
        }

        Map<String, Object> root = new HashMap<>();
        root.put("employees", employees);

        // Write XZ-compressed file
        Gbln.writeFileXz(testFileXz.toString(), root);
        assertTrue(Files.exists(testFileXz));

        // Verify file is smaller than uncompressed would be
        long compressedSize = Files.size(testFileXz);
        assertTrue(compressedSize > 0);

        // Read XZ-compressed file
        Map<?, ?> readData = (Map<?, ?>) Gbln.readFileXz(testFileXz.toString());
        assertNotNull(readData);

        Map<?, ?> readEmployees = (Map<?, ?>) readData.get("employees");
        assertEquals(10, readEmployees.size());

        Map<?, ?> emp1 = (Map<?, ?>) readEmployees.get("emp1");
        assertEquals(1L, emp1.get("id"));
        assertEquals("Employee 1", emp1.get("name"));
    }

    @Test
    @DisplayName("XZ compression reduces file size")
    public void testXzCompressionRatio() throws Exception {
        // Create large test data
        Map<String, Object> largeData = new HashMap<>();

        for (int i = 0; i < 100; i++) {
            Map<String, Object> record = new HashMap<>();
            record.put("id", (long) i);
            record.put("name", "Name " + i);
            record.put("description", "This is a longer description text that repeats. ".repeat(10));
            largeData.put("record" + i, record);
        }

        Map<String, Object> root = new HashMap<>();
        root.put("data", largeData);

        // Write both uncompressed and compressed
        Path uncompressed = tempDir.resolve("large.gbln");
        Path compressed = tempDir.resolve("large.gbln.xz");

        Gbln.writeFile(uncompressed.toString(), root);
        Gbln.writeFileXz(compressed.toString(), root);

        long uncompressedSize = Files.size(uncompressed);
        long compressedSize = Files.size(compressed);

        // Compressed should be significantly smaller
        assertTrue(compressedSize < uncompressedSize);
        assertTrue(compressedSize < uncompressedSize / 2); // At least 50% compression

        // Clean up
        Files.delete(uncompressed);
        Files.delete(compressed);
    }

    // ========================================
    // Error Handling Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("Error: File not found")
    public void testErrorFileNotFound() {
        Path nonExistent = tempDir.resolve("does_not_exist.gbln");

        assertThrows(Exception.class, () -> {
            Gbln.readFile(nonExistent.toString());
        });

        assertThrows(Exception.class, () -> {
            Gbln.readFileXz(nonExistent.toString() + ".xz");
        });
    }

    @Test
    @DisplayName("Error: Invalid file content")
    public void testErrorInvalidFileContent() throws IOException {
        // Write invalid GBLN content
        Files.writeString(testFile, "invalid{syntax");

        assertThrows(Exception.class, () -> {
            Gbln.readFile(testFile.toString());
        });

        // Write corrupted XZ file
        Files.write(testFileXz, new byte[]{0x01, 0x02, 0x03, 0x04});

        assertThrows(Exception.class, () -> {
            Gbln.readFileXz(testFileXz.toString());
        });
    }
}
