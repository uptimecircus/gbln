package dev.gbln;

import dev.gbln.exception.SerialiseException;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.DisplayName;

import java.util.*;

import static org.junit.jupiter.api.Assertions.*;

/**
 * Test suite for GBLN Serialiser.
 */
@DisplayName("Serialiser Tests")
class SerialiserTest {

    @Test
    @DisplayName("Serialise simple integer")
    void testSerialiseSimpleInteger() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("value", 42);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("value"));
        assertTrue(gbln.contains("42"));
    }

    @Test
    @DisplayName("Serialise simple string")
    void testSerialiseSimpleString() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("name", "Alice");

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("name"));
        assertTrue(gbln.contains("Alice"));
    }

    @Test
    @DisplayName("Serialise boolean true")
    void testSerialiseBooleanTrue() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("active", true);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("active"));
        assertTrue(gbln.contains("<b>"));
        assertTrue(gbln.contains("(t)") || gbln.contains("(true)"));
    }

    @Test
    @DisplayName("Serialise boolean false")
    void testSerialiseBooleanFalse() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("active", false);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("active"));
        assertTrue(gbln.contains("<b>"));
        assertTrue(gbln.contains("(f)") || gbln.contains("(false)"));
    }

    @Test
    @DisplayName("Serialise null value")
    void testSerialiseNull() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("optional", null);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("optional"));
        assertTrue(gbln.contains("<n>"));
    }

    @Test
    @DisplayName("Serialise float")
    void testSerialiseFloat() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("price", 19.99);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("price"));
        assertTrue(gbln.contains("19.99"));
    }

    @Test
    @DisplayName("Serialise object with multiple fields")
    void testSerialiseObject() throws SerialiseException {
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");
        user.put("age", 25);

        Map<String, Object> data = new HashMap<>();
        data.put("user", user);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("user"));
        assertTrue(gbln.contains("id"));
        assertTrue(gbln.contains("12345"));
        assertTrue(gbln.contains("name"));
        assertTrue(gbln.contains("Alice"));
        assertTrue(gbln.contains("age"));
        assertTrue(gbln.contains("25"));
    }

    @Test
    @DisplayName("Serialise nested object")
    void testSerialiseNestedObject() throws SerialiseException {
        Map<String, Object> location = new HashMap<>();
        location.put("city", "NYC");
        location.put("country", "USA");

        Map<String, Object> company = new HashMap<>();
        company.put("name", "Acme");
        company.put("location", location);

        Map<String, Object> data = new HashMap<>();
        data.put("company", company);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("company"));
        assertTrue(gbln.contains("Acme"));
        assertTrue(gbln.contains("location"));
        assertTrue(gbln.contains("NYC"));
        assertTrue(gbln.contains("USA"));
    }

    @Test
    @DisplayName("Serialise string array")
    void testSerialiseStringArray() throws SerialiseException {
        List<String> tags = Arrays.asList("rust", "python", "golang");

        Map<String, Object> data = new HashMap<>();
        data.put("tags", tags);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("tags"));
        assertTrue(gbln.contains("rust"));
        assertTrue(gbln.contains("python"));
        assertTrue(gbln.contains("golang"));
    }

    @Test
    @DisplayName("Serialise integer array")
    void testSerialiseIntegerArray() throws SerialiseException {
        List<Integer> numbers = Arrays.asList(1, 2, 3, 4, 5);

        Map<String, Object> data = new HashMap<>();
        data.put("numbers", numbers);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("numbers"));
        assertTrue(gbln.contains("1"));
        assertTrue(gbln.contains("5"));
    }

    @Test
    @DisplayName("Serialise array of objects")
    void testSerialiseArrayOfObjects() throws SerialiseException {
        Map<String, Object> user1 = new HashMap<>();
        user1.put("id", 1);
        user1.put("name", "Alice");

        Map<String, Object> user2 = new HashMap<>();
        user2.put("id", 2);
        user2.put("name", "Bob");

        List<Map<String, Object>> users = Arrays.asList(user1, user2);

        Map<String, Object> data = new HashMap<>();
        data.put("users", users);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("users"));
        assertTrue(gbln.contains("Alice"));
        assertTrue(gbln.contains("Bob"));
    }

    @Test
    @DisplayName("Serialise compact mode (MINI)")
    void testSerialiseCompactMode() throws SerialiseException {
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");

        Map<String, Object> data = new HashMap<>();
        data.put("user", user);

        String gbln = Serialiser.toString(data, true);

        assertNotNull(gbln);
        // Compact mode should not have excessive whitespace
        assertFalse(gbln.contains("\n"));
    }

    @Test
    @DisplayName("Serialise pretty-printed mode")
    void testSerialisePrettyMode() throws SerialiseException {
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");

        Map<String, Object> data = new HashMap<>();
        data.put("user", user);

        String gbln = Serialiser.toStringPretty(data);

        assertNotNull(gbln);
        // Pretty mode should have newlines for readability
        assertTrue(gbln.contains("\n"));
    }

    @Test
    @DisplayName("Serialise with custom indent")
    void testSerialiseCustomIndent() throws SerialiseException {
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");

        Map<String, Object> data = new HashMap<>();
        data.put("user", user);

        String gbln = Serialiser.toStringPretty(data, 4);

        assertNotNull(gbln);
        assertTrue(gbln.contains("\n"));
    }

    @Test
    @DisplayName("Serialise auto-type selection: u8")
    void testSerialiseAutoTypeU8() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("value", 255); // Max u8

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("<u8>") || gbln.contains("<u16>") || gbln.contains("<u32>"));
    }

    @Test
    @DisplayName("Serialise auto-type selection: i8")
    void testSerialiseAutoTypeI8() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("value", -128); // Min i8

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("<i8>") || gbln.contains("<i16>") || gbln.contains("<i32>"));
    }

    @Test
    @DisplayName("Serialise auto-type selection: string s64")
    void testSerialiseAutoTypeStringS64() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("name", "Alice"); // ≤64 chars → s64

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("<s64>") || gbln.contains("<s256>") || gbln.contains("<s1024>"));
    }

    @Test
    @DisplayName("Serialise empty object")
    void testSerialiseEmptyObject() throws SerialiseException {
        Map<String, Object> empty = new HashMap<>();

        Map<String, Object> data = new HashMap<>();
        data.put("empty", empty);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("empty"));
        assertTrue(gbln.contains("{}"));
    }

    @Test
    @DisplayName("Serialise empty array")
    void testSerialiseEmptyArray() throws SerialiseException {
        List<Object> empty = new ArrayList<>();

        Map<String, Object> data = new HashMap<>();
        data.put("empty", empty);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("empty"));
        assertTrue(gbln.contains("[]"));
    }

    @Test
    @DisplayName("Serialise all integer types")
    void testSerialiseAllIntegerTypes() throws SerialiseException {
        Map<String, Object> numbers = new HashMap<>();
        numbers.put("i8", -128);
        numbers.put("i16", -32768);
        numbers.put("i32", -2147483648);
        numbers.put("u8", 255);
        numbers.put("u16", 65535);
        numbers.put("u32", 4294967295L);

        Map<String, Object> data = new HashMap<>();
        data.put("numbers", numbers);

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("numbers"));
    }

    @Test
    @DisplayName("Serialise Unicode strings")
    void testSerialiseUnicodeStrings() throws SerialiseException {
        Map<String, Object> data = new HashMap<>();
        data.put("city", "北京"); // Chinese
        data.put("emoji", "Hello🔥"); // Emoji
        data.put("german", "Grüße"); // German umlauts

        String gbln = Serialiser.toString(data);

        assertNotNull(gbln);
        assertTrue(gbln.contains("北京"));
        assertTrue(gbln.contains("🔥"));
        assertTrue(gbln.contains("Grüße"));
    }

    // ==================== ERROR CASES ====================

    @Test
    @DisplayName("Serialise error: null input")
    void testSerialiseErrorNullInput() {
        assertThrows(SerialiseException.class, () -> Serialiser.toString(null));
    }

    @Test
    @DisplayName("Serialise error: invalid indent")
    void testSerialiseErrorInvalidIndent() {
        Map<String, Object> data = new HashMap<>();
        data.put("value", 42);

        assertThrows(IllegalArgumentException.class, () -> Serialiser.toStringPretty(data, 0));
        assertThrows(IllegalArgumentException.class, () -> Serialiser.toStringPretty(data, 9));
    }

    @Test
    @DisplayName("Serialise error: string too long")
    void testSerialiseErrorStringTooLong() {
        Map<String, Object> data = new HashMap<>();
        // Create string longer than s1024 limit
        String longString = new String(new char[1025]).replace('\0', 'x');
        data.put("long", longString);

        assertThrows(SerialiseException.class, () -> Serialiser.toString(data));
    }
}
