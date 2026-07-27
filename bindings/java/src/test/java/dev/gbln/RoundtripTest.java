package dev.gbln;

import dev.gbln.exception.ParseException;
import dev.gbln.exception.SerialiseException;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.DisplayName;

import java.util.*;

import static org.junit.jupiter.api.Assertions.*;

/**
 * Round-trip tests: Java → GBLN → Java verification.
 *
 * <p>These tests verify that data can be serialised to GBLN and parsed back
 * without loss of information.</p>
 */
@DisplayName("Round-trip Tests")
class RoundtripTest {

    @Test
    @DisplayName("Round-trip: simple integer")
    void testRoundTripSimpleInteger() throws SerialiseException, ParseException {
        Map<String, Object> original = new HashMap<>();
        original.put("value", 42);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        assertEquals(42L, result.get("value"));
    }

    @Test
    @DisplayName("Round-trip: simple string")
    void testRoundTripSimpleString() throws SerialiseException, ParseException {
        Map<String, Object> original = new HashMap<>();
        original.put("name", "Alice");

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        assertEquals("Alice", result.get("name"));
    }

    @Test
    @DisplayName("Round-trip: boolean values")
    void testRoundTripBoolean() throws SerialiseException, ParseException {
        Map<String, Object> original = new HashMap<>();
        original.put("active", true);
        original.put("deleted", false);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        assertEquals(true, result.get("active"));
        assertEquals(false, result.get("deleted"));
    }

    @Test
    @DisplayName("Round-trip: null value")
    void testRoundTripNull() throws SerialiseException, ParseException {
        Map<String, Object> original = new HashMap<>();
        original.put("optional", null);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        assertNull(result.get("optional"));
    }

    @Test
    @DisplayName("Round-trip: float values")
    void testRoundTripFloat() throws SerialiseException, ParseException {
        Map<String, Object> original = new HashMap<>();
        original.put("price", 19.99);
        original.put("temperature", -5.5);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        assertEquals(19.99, (Double) result.get("price"), 0.01);
        assertEquals(-5.5, (Double) result.get("temperature"), 0.01);
    }

    @Test
    @DisplayName("Round-trip: nested object")
    void testRoundTripNestedObject() throws SerialiseException, ParseException {
        Map<String, Object> address = new HashMap<>();
        address.put("city", "NYC");
        address.put("zip", 10001);

        Map<String, Object> user = new HashMap<>();
        user.put("name", "Alice");
        user.put("address", address);

        Map<String, Object> original = new HashMap<>();
        original.put("user", user);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Map<?, ?> userResult = (Map<?, ?>) result.get("user");
        assertEquals("Alice", userResult.get("name"));

        Map<?, ?> addressResult = (Map<?, ?>) userResult.get("address");
        assertEquals("NYC", addressResult.get("city"));
        assertEquals(10001L, addressResult.get("zip"));
    }

    @Test
    @DisplayName("Round-trip: string array")
    void testRoundTripStringArray() throws SerialiseException, ParseException {
        List<String> tags = Arrays.asList("rust", "python", "golang");

        Map<String, Object> original = new HashMap<>();
        original.put("tags", tags);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        List<?> tagsResult = (List<?>) result.get("tags");
        assertEquals(3, tagsResult.size());
        assertEquals("rust", tagsResult.get(0));
        assertEquals("python", tagsResult.get(1));
        assertEquals("golang", tagsResult.get(2));
    }

    @Test
    @DisplayName("Round-trip: integer array")
    void testRoundTripIntegerArray() throws SerialiseException, ParseException {
        List<Integer> numbers = Arrays.asList(1, 2, 3, 4, 5);

        Map<String, Object> original = new HashMap<>();
        original.put("numbers", numbers);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        List<?> numbersResult = (List<?>) result.get("numbers");
        assertEquals(5, numbersResult.size());
        assertEquals(1L, numbersResult.get(0));
        assertEquals(5L, numbersResult.get(4));
    }

    @Test
    @DisplayName("Round-trip: array of objects")
    void testRoundTripArrayOfObjects() throws SerialiseException, ParseException {
        Map<String, Object> user1 = new HashMap<>();
        user1.put("id", 1);
        user1.put("name", "Alice");

        Map<String, Object> user2 = new HashMap<>();
        user2.put("id", 2);
        user2.put("name", "Bob");

        List<Map<String, Object>> users = Arrays.asList(user1, user2);

        Map<String, Object> original = new HashMap<>();
        original.put("users", users);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        List<?> usersResult = (List<?>) result.get("users");
        assertEquals(2, usersResult.size());

        Map<?, ?> user1Result = (Map<?, ?>) usersResult.get(0);
        assertEquals(1L, user1Result.get("id"));
        assertEquals("Alice", user1Result.get("name"));

        Map<?, ?> user2Result = (Map<?, ?>) usersResult.get(1);
        assertEquals(2L, user2Result.get("id"));
        assertEquals("Bob", user2Result.get("name"));
    }

    @Test
    @DisplayName("Round-trip: complex nested structure")
    void testRoundTripComplexStructure() throws SerialiseException, ParseException {
        // Build complex structure
        Map<String, Object> coordinates = new HashMap<>();
        coordinates.put("lat", 37.7749);
        coordinates.put("lon", -122.4194);

        Map<String, Object> location = new HashMap<>();
        location.put("city", "San Francisco");
        location.put("country", "USA");
        location.put("coordinates", coordinates);

        List<String> departments = Arrays.asList("Engineering", "Sales", "Marketing");

        Map<String, Object> company = new HashMap<>();
        company.put("name", "Acme Corp");
        company.put("employees", 250);
        company.put("location", location);
        company.put("departments", departments);

        Map<String, Object> original = new HashMap<>();
        original.put("company", company);

        // Round-trip
        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        // Verify
        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Map<?, ?> companyResult = (Map<?, ?>) result.get("company");
        assertEquals("Acme Corp", companyResult.get("name"));
        assertEquals(250L, companyResult.get("employees"));

        Map<?, ?> locationResult = (Map<?, ?>) companyResult.get("location");
        assertEquals("San Francisco", locationResult.get("city"));
        assertEquals("USA", locationResult.get("country"));

        Map<?, ?> coordsResult = (Map<?, ?>) locationResult.get("coordinates");
        assertEquals(37.7749, (Double) coordsResult.get("lat"), 0.0001);
        assertEquals(-122.4194, (Double) coordsResult.get("lon"), 0.0001);

        List<?> depsResult = (List<?>) companyResult.get("departments");
        assertEquals(3, depsResult.size());
        assertEquals("Engineering", depsResult.get(0));
        assertEquals("Sales", depsResult.get(1));
        assertEquals("Marketing", depsResult.get(2));
    }

    @Test
    @DisplayName("Round-trip: Unicode strings")
    void testRoundTripUnicode() throws SerialiseException, ParseException {
        Map<String, Object> original = new HashMap<>();
        original.put("city", "北京");
        original.put("emoji", "Hello🔥");
        original.put("german", "Grüße");

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        assertEquals("北京", result.get("city"));
        assertEquals("Hello🔥", result.get("emoji"));
        assertEquals("Grüße", result.get("german"));
    }

    @Test
    @DisplayName("Round-trip: empty object")
    void testRoundTripEmptyObject() throws SerialiseException, ParseException {
        Map<String, Object> empty = new HashMap<>();

        Map<String, Object> original = new HashMap<>();
        original.put("empty", empty);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Object emptyResult = result.get("empty");
        assertTrue(emptyResult instanceof Map);
        assertTrue(((Map<?, ?>) emptyResult).isEmpty());
    }

    @Test
    @DisplayName("Round-trip: empty array")
    void testRoundTripEmptyArray() throws SerialiseException, ParseException {
        List<Object> empty = new ArrayList<>();

        Map<String, Object> original = new HashMap<>();
        original.put("empty", empty);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Object emptyResult = result.get("empty");
        assertTrue(emptyResult instanceof List);
        assertTrue(((List<?>) emptyResult).isEmpty());
    }

    @Test
    @DisplayName("Round-trip: all integer types")
    void testRoundTripAllIntegerTypes() throws SerialiseException, ParseException {
        Map<String, Object> numbers = new HashMap<>();
        numbers.put("i8", -128);
        numbers.put("i16", -32768);
        numbers.put("i32", -2147483648);
        numbers.put("u8", 255);
        numbers.put("u16", 65535);
        numbers.put("u32", 4294967295L);

        Map<String, Object> original = new HashMap<>();
        original.put("numbers", numbers);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Map<?, ?> numbersResult = (Map<?, ?>) result.get("numbers");
        assertEquals(-128L, numbersResult.get("i8"));
        assertEquals(-32768L, numbersResult.get("i16"));
        assertEquals(-2147483648L, numbersResult.get("i32"));
        assertEquals(255L, numbersResult.get("u8"));
        assertEquals(65535L, numbersResult.get("u16"));
        assertEquals(4294967295L, numbersResult.get("u32"));
    }

    @Test
    @DisplayName("Round-trip: mixed types object")
    void testRoundTripMixedTypes() throws SerialiseException, ParseException {
        List<Integer> scores = Arrays.asList(100, 95, 87);

        Map<String, Object> original = new HashMap<>();
        original.put("name", "Alice");
        original.put("age", 25);
        original.put("gpa", 3.8);
        original.put("active", true);
        original.put("graduated", false);
        original.put("mentor", null);
        original.put("scores", scores);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        assertEquals("Alice", result.get("name"));
        assertEquals(25L, result.get("age"));
        assertEquals(3.8, (Double) result.get("gpa"), 0.01);
        assertEquals(true, result.get("active"));
        assertEquals(false, result.get("graduated"));
        assertNull(result.get("mentor"));

        List<?> scoresResult = (List<?>) result.get("scores");
        assertEquals(3, scoresResult.size());
        assertEquals(100L, scoresResult.get(0));
    }

    @Test
    @DisplayName("Round-trip: deeply nested structure")
    void testRoundTripDeeplyNested() throws SerialiseException, ParseException {
        Map<String, Object> level3 = new HashMap<>();
        level3.put("value", "deep");

        Map<String, Object> level2 = new HashMap<>();
        level2.put("level3", level3);

        Map<String, Object> level1 = new HashMap<>();
        level1.put("level2", level2);

        Map<String, Object> original = new HashMap<>();
        original.put("level1", level1);

        String gbln = Serialiser.toString(original);
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Map<?, ?> l1 = (Map<?, ?>) result.get("level1");
        Map<?, ?> l2 = (Map<?, ?>) l1.get("level2");
        Map<?, ?> l3 = (Map<?, ?>) l2.get("level3");

        assertEquals("deep", l3.get("value"));
    }

    @Test
    @DisplayName("Round-trip using helper method")
    void testRoundTripHelper() throws SerialiseException, ParseException {
        Map<String, Object> original = new HashMap<>();
        original.put("id", 12345);
        original.put("name", "Alice");

        Object result = Serialiser.roundTrip(original);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        assertEquals(12345L, map.get("id"));
        assertEquals("Alice", map.get("name"));
    }

    @Test
    @DisplayName("Round-trip: compact mode preserves data")
    void testRoundTripCompactMode() throws SerialiseException, ParseException {
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");

        Map<String, Object> original = new HashMap<>();
        original.put("user", user);

        String gbln = Serialiser.toString(original, true); // Compact
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Map<?, ?> userResult = (Map<?, ?>) result.get("user");
        assertEquals(12345L, userResult.get("id"));
        assertEquals("Alice", userResult.get("name"));
    }

    @Test
    @DisplayName("Round-trip: pretty mode preserves data")
    void testRoundTripPrettyMode() throws SerialiseException, ParseException {
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345);
        user.put("name", "Alice");

        Map<String, Object> original = new HashMap<>();
        original.put("user", user);

        String gbln = Serialiser.toStringPretty(original); // Pretty
        Object parsed = Parser.parse(gbln);

        assertTrue(parsed instanceof Map);
        Map<?, ?> result = (Map<?, ?>) parsed;

        Map<?, ?> userResult = (Map<?, ?>) result.get("user");
        assertEquals(12345L, userResult.get("id"));
        assertEquals("Alice", userResult.get("name"));
    }
}
