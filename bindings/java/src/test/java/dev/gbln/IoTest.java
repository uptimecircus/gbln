package dev.gbln;

import dev.gbln.exception.IoException;
import dev.gbln.exception.ParseException;
import dev.gbln.exception.SerialiseException;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.io.TempDir;

import java.io.File;
import java.nio.file.Path;
import java.util.*;

import static org.junit.jupiter.api.Assertions.*;

/**
 * Test suite for GBLN I/O operations.
 */
@DisplayName("I/O Tests")
class IoTest {

    @Test
    @DisplayName("Read simple GBLN file")
    void testReadSimpleFile(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        // Create test file
        Path testFile = tempDir.resolve("test.gbln");

        Map<String, Object> original = new HashMap<>();
        original.put("id", 12345);
        original.put("name", "Alice");

        Io.writeFile(testFile, original);

        // Read it back
        Object result = Io.readFile(testFile);

        assertNotNull(result);
        assertTrue(result instanceof Map);

        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals(12345L, map.get("id"));
        assertEquals("Alice", map.get("name"));
    }

    @Test
    @DisplayName("Write and read with String path")
    void testWriteReadStringPath(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        String testFilePath = tempDir.resolve("test.gbln").toString();

        Map<String, Object> data = new HashMap<>();
        data.put("value", 42);

        Io.writeFile(testFilePath, data);
        Object result = Io.readFile(testFilePath);

        assertNotNull(result);
        assertTrue(result instanceof Map);
        assertEquals(42L, ((Map<?, ?>) result).get("value"));
    }

    @Test
    @DisplayName("Write and read with Path object")
    void testWriteReadPathObject(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("test.gbln");

        Map<String, Object> data = new HashMap<>();
        data.put("value", 42);

        Io.writeFile(testFile, data);
        Object result = Io.readFile(testFile);

        assertNotNull(result);
        assertTrue(result instanceof Map);
        assertEquals(42L, ((Map<?, ?>) result).get("value"));
    }

    @Test
    @DisplayName("Write and read with File object")
    void testWriteReadFileObject(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        File testFile = tempDir.resolve("test.gbln").toFile();

        Map<String, Object> data = new HashMap<>();
        data.put("value", 42);

        Io.writeFile(testFile, data);
        Object result = Io.readFile(testFile);

        assertNotNull(result);
        assertTrue(result instanceof Map);
        assertEquals(42L, ((Map<?, ?>) result).get("value"));
    }

    @Test
    @DisplayName("Write compact mode (MINI)")
    void testWriteCompactMode(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("compact.gbln");

        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");

        Map<String, Object> data = new HashMap<>();
        data.put("user", user);

        Io.writeFile(testFile, data, true);

        // Read back and verify
        Object result = Io.readFile(testFile);
        assertNotNull(result);

        Map<?, ?> map = (Map<?, ?>) result;
        Map<?, ?> userMap = (Map<?, ?>) map.get("user");
        assertEquals(12345L, userMap.get("id"));
        assertEquals("Alice", userMap.get("name"));
    }

    @Test
    @DisplayName("Write pretty-printed mode")
    void testWritePrettyMode(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("pretty.gbln");

        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");

        Map<String, Object> data = new HashMap<>();
        data.put("user", user);

        Io.writeFilePretty(testFile, data);

        // Read back and verify
        Object result = Io.readFile(testFile);
        assertNotNull(result);

        Map<?, ?> map = (Map<?, ?>) result;
        Map<?, ?> userMap = (Map<?, ?>) map.get("user");
        assertEquals(12345L, userMap.get("id"));
        assertEquals("Alice", userMap.get("name"));
    }

    @Test
    @DisplayName("Write nested object")
    void testWriteNestedObject(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("nested.gbln");

        Map<String, Object> location = new HashMap<>();
        location.put("city", "NYC");
        location.put("country", "USA");

        Map<String, Object> company = new HashMap<>();
        company.put("name", "Acme");
        company.put("location", location);

        Map<String, Object> data = new HashMap<>();
        data.put("company", company);

        Io.writeFile(testFile, data);

        // Read back and verify
        Object result = Io.readFile(testFile);
        assertNotNull(result);

        Map<?, ?> map = (Map<?, ?>) result;
        Map<?, ?> companyMap = (Map<?, ?>) map.get("company");
        assertEquals("Acme", companyMap.get("name"));

        Map<?, ?> locationMap = (Map<?, ?>) companyMap.get("location");
        assertEquals("NYC", locationMap.get("city"));
        assertEquals("USA", locationMap.get("country"));
    }

    @Test
    @DisplayName("Write array")
    void testWriteArray(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("array.gbln");

        List<String> tags = Arrays.asList("rust", "python", "golang");

        Map<String, Object> data = new HashMap<>();
        data.put("tags", tags);

        Io.writeFile(testFile, data);

        // Read back and verify
        Object result = Io.readFile(testFile);
        assertNotNull(result);

        Map<?, ?> map = (Map<?, ?>) result;
        List<?> tagsResult = (List<?>) map.get("tags");
        assertEquals(3, tagsResult.size());
        assertEquals("rust", tagsResult.get(0));
        assertEquals("python", tagsResult.get(1));
        assertEquals("golang", tagsResult.get(2));
    }

    @Test
    @DisplayName("Write overwrite existing file")
    void testWriteOverwrite(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("overwrite.gbln");

        // Write first version
        Map<String, Object> data1 = new HashMap<>();
        data1.put("version", 1);
        Io.writeFile(testFile, data1);

        // Write second version (should overwrite)
        Map<String, Object> data2 = new HashMap<>();
        data2.put("version", 2);
        Io.writeFile(testFile, data2);

        // Read back and verify it's the second version
        Object result = Io.readFile(testFile);
        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals(2L, map.get("version"));
    }

    @Test
    @DisplayName("Write Unicode content")
    void testWriteUnicode(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("unicode.gbln");

        Map<String, Object> data = new HashMap<>();
        data.put("city", "北京");
        data.put("emoji", "Hello🔥");
        data.put("german", "Grüße");

        Io.writeFile(testFile, data);

        // Read back and verify
        Object result = Io.readFile(testFile);
        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals("北京", map.get("city"));
        assertEquals("Hello🔥", map.get("emoji"));
        assertEquals("Grüße", map.get("german"));
    }

    @Test
    @DisplayName("Read from resources: valid/simple.gbln")
    void testReadFromResources() throws IoException, ParseException {
        // This test assumes the fixture files exist in src/test/resources/fixtures/
        String resourcePath = getClass().getClassLoader()
                .getResource("fixtures/valid/simple.gbln")
                .getPath();

        Object result = Io.readFile(resourcePath);

        assertNotNull(result);
        assertTrue(result instanceof Map);

        Map<?, ?> map = (Map<?, ?>) result;
        assertTrue(map.containsKey("user"));

        Map<?, ?> user = (Map<?, ?>) map.get("user");
        assertEquals(12345L, user.get("id"));
        assertEquals("Alice Johnson", user.get("name"));
        assertEquals(25L, user.get("age"));
        assertEquals(true, user.get("active"));
    }

    @Test
    @DisplayName("Read from resources: valid/nested.gbln")
    void testReadNestedFromResources() throws IoException, ParseException {
        String resourcePath = getClass().getClassLoader()
                .getResource("fixtures/valid/nested.gbln")
                .getPath();

        Object result = Io.readFile(resourcePath);

        assertNotNull(result);
        assertTrue(result instanceof Map);

        Map<?, ?> map = (Map<?, ?>) result;
        Map<?, ?> company = (Map<?, ?>) map.get("company");

        assertEquals("Acme Corp", company.get("name"));
        assertEquals(250L, company.get("employees"));

        Map<?, ?> location = (Map<?, ?>) company.get("location");
        assertEquals("San Francisco", location.get("city"));
        assertEquals("USA", location.get("country"));

        Map<?, ?> coordinates = (Map<?, ?>) location.get("coordinates");
        assertEquals(37.7749, (Double) coordinates.get("lat"), 0.0001);
        assertEquals(-122.4194, (Double) coordinates.get("lon"), 0.0001);

        List<?> departments = (List<?>) company.get("departments");
        assertEquals(3, departments.size());
    }

    // ==================== ERROR CASES ====================

    @Test
    @DisplayName("Read error: file not found")
    void testReadErrorFileNotFound() {
        assertThrows(IoException.class, () -> Io.readFile("/nonexistent/file.gbln"));
    }

    @Test
    @DisplayName("Read error: null path")
    void testReadErrorNullPath() {
        assertThrows(IoException.class, () -> Io.readFile((String) null));
    }

    @Test
    @DisplayName("Read error: empty path")
    void testReadErrorEmptyPath() {
        assertThrows(IoException.class, () -> Io.readFile(""));
    }

    @Test
    @DisplayName("Read error: invalid GBLN syntax")
    void testReadErrorInvalidSyntax() {
        String resourcePath = getClass().getClassLoader()
                .getResource("fixtures/invalid/bad-syntax.gbln")
                .getPath();

        assertThrows(ParseException.class, () -> Io.readFile(resourcePath));
    }

    @Test
    @DisplayName("Write error: null path")
    void testWriteErrorNullPath() {
        Map<String, Object> data = new HashMap<>();
        data.put("value", 42);

        assertThrows(IoException.class, () -> Io.writeFile((String) null, data));
    }

    @Test
    @DisplayName("Write error: empty path")
    void testWriteErrorEmptyPath() {
        Map<String, Object> data = new HashMap<>();
        data.put("value", 42);

        assertThrows(IoException.class, () -> Io.writeFile("", data));
    }

    @Test
    @DisplayName("Write error: null data")
    void testWriteErrorNullData(@TempDir Path tempDir) {
        Path testFile = tempDir.resolve("test.gbln");

        assertThrows(SerialiseException.class, () -> Io.writeFile(testFile, null));
    }

    @Test
    @DisplayName("Round-trip: write and read preserves data")
    void testRoundTrip(@TempDir Path tempDir) throws IoException, ParseException, SerialiseException {
        Path testFile = tempDir.resolve("roundtrip.gbln");

        // Create complex nested structure
        Map<String, Object> coordinates = new HashMap<>();
        coordinates.put("lat", 37.7749);
        coordinates.put("lon", -122.4194);

        Map<String, Object> location = new HashMap<>();
        location.put("city", "San Francisco");
        location.put("coordinates", coordinates);

        List<String> tags = Arrays.asList("rust", "python", "golang");

        Map<String, Object> original = new HashMap<>();
        original.put("id", 12345);
        original.put("name", "Alice");
        original.put("active", true);
        original.put("location", location);
        original.put("tags", tags);

        // Write
        Io.writeFile(testFile, original);

        // Read back
        Object result = Io.readFile(testFile);

        assertNotNull(result);
        assertTrue(result instanceof Map);

        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals(12345L, map.get("id"));
        assertEquals("Alice", map.get("name"));
        assertEquals(true, map.get("active"));

        Map<?, ?> locationResult = (Map<?, ?>) map.get("location");
        assertEquals("San Francisco", locationResult.get("city"));

        Map<?, ?> coordsResult = (Map<?, ?>) locationResult.get("coordinates");
        assertEquals(37.7749, (Double) coordsResult.get("lat"), 0.0001);

        List<?> tagsResult = (List<?>) map.get("tags");
        assertEquals(3, tagsResult.size());
        assertEquals("rust", tagsResult.get(0));
    }
}
