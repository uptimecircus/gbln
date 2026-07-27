package dev.gbln;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

/**
 * Object and Array Tests for GBLN Java Binding (BETA v0.9.0 Certification #900)
 *
 * This template covers 13 tests:
 * - Object parsing (4): nested objects, empty objects, complex structures
 * - Array parsing (4): typed arrays, mixed arrays, empty arrays, nested arrays
 * - Object creation (2): programmatic object construction
 * - Array creation (2): programmatic array construction
 * - Round-trip tests (1): object/array serialization and reparsing
 *
 * Based on actual Java binding test patterns from bindings/java/src/test/java/dev/gbln/ParserTest.java
 */
public class ObjectArrayTest {

    // ========================================
    // Object Parsing Tests (4 tests)
    // ========================================

    @Test
    @DisplayName("Parse nested object")
    public void testParseNestedObject() throws Exception {
        String gbln = """
            user{
                id<u32>(12345)
                profile{
                    name<s64>(Alice Johnson)
                    age<i8>(30)
                    location{
                        city<s32>(San Francisco)
                        country<s16>(USA)
                    }
                }
            }
            """;

        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        Map<?, ?> user = (Map<?, ?>) data.get("user");
        assertEquals(12345L, user.get("id"));

        Map<?, ?> profile = (Map<?, ?>) user.get("profile");
        assertEquals("Alice Johnson", profile.get("name"));
        assertEquals(30L, profile.get("age"));

        Map<?, ?> location = (Map<?, ?>) profile.get("location");
        assertEquals("San Francisco", location.get("city"));
        assertEquals("USA", location.get("country"));
    }

    @Test
    @DisplayName("Parse empty object")
    public void testParseEmptyObject() throws Exception {
        String gbln = "empty{}";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        Map<?, ?> empty = (Map<?, ?>) data.get("empty");
        assertNotNull(empty);
        assertTrue(empty.isEmpty());
    }

    @Test
    @DisplayName("Parse complex object structure")
    public void testParseComplexObject() throws Exception {
        String gbln = """
            company{
                name<s64>(Tech Corp)
                employees<u16>(150)
                active<b>(true)
                departments{
                    engineering<u8>(80)
                    sales<u8>(40)
                    hr<u8>(30)
                }
                ceo{
                    name<s32>(John Doe)
                    age<i8>(45)
                }
            }
            """;

        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        Map<?, ?> company = (Map<?, ?>) data.get("company");

        assertEquals("Tech Corp", company.get("name"));
        assertEquals(150L, company.get("employees"));
        assertEquals(true, company.get("active"));

        Map<?, ?> departments = (Map<?, ?>) company.get("departments");
        assertEquals(80L, departments.get("engineering"));
        assertEquals(40L, departments.get("sales"));
        assertEquals(30L, departments.get("hr"));

        Map<?, ?> ceo = (Map<?, ?>) company.get("ceo");
        assertEquals("John Doe", ceo.get("name"));
        assertEquals(45L, ceo.get("age"));
    }

    @Test
    @DisplayName("Parse object with all primitive types")
    public void testParseObjectAllTypes() throws Exception {
        String gbln = """
            data{
                int8<i8>(-42)
                uint32<u32>(4294967295)
                float<f32>(3.14)
                text<s32>(Hello World)
                flag<b>(true)
                nothing<n>(null)
            }
            """;

        Map<?, ?> result = (Map<?, ?>) Gbln.parse(gbln);
        Map<?, ?> data = (Map<?, ?>) result.get("data");

        assertEquals(-42L, data.get("int8"));
        assertEquals(4294967295L, data.get("uint32"));
        assertEquals(3.14, (Double) data.get("float"), 0.01);
        assertEquals("Hello World", data.get("text"));
        assertEquals(true, data.get("flag"));
        assertNull(data.get("nothing"));
    }

    // ========================================
    // Array Parsing Tests (4 tests)
    // ========================================

    @Test
    @DisplayName("Parse typed array")
    public void testParseTypedArray() throws Exception {
        String gbln = "numbers<u8>[1 2 3 4 5]";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        List<?> numbers = (List<?>) data.get("numbers");

        assertEquals(5, numbers.size());
        assertEquals(1L, numbers.get(0));
        assertEquals(2L, numbers.get(1));
        assertEquals(3L, numbers.get(2));
        assertEquals(4L, numbers.get(3));
        assertEquals(5L, numbers.get(4));
    }

    @Test
    @DisplayName("Parse mixed array")
    public void testParseMixedArray() throws Exception {
        String gbln = "mixed[<i32>(42) <s16>(hello) <b>(true) <n>(null)]";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        List<?> mixed = (List<?>) data.get("mixed");

        assertEquals(4, mixed.size());
        assertEquals(42L, mixed.get(0));
        assertEquals("hello", mixed.get(1));
        assertEquals(true, mixed.get(2));
        assertNull(mixed.get(3));
    }

    @Test
    @DisplayName("Parse empty array")
    public void testParseEmptyArray() throws Exception {
        String gbln = "empty<i32>[]";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        List<?> empty = (List<?>) data.get("empty");

        assertNotNull(empty);
        assertTrue(empty.isEmpty());
    }

    @Test
    @DisplayName("Parse nested array")
    public void testParseNestedArray() throws Exception {
        String gbln = """
            matrix{
                row1<i32>[1 2 3]
                row2<i32>[4 5 6]
                row3<i32>[7 8 9]
            }
            """;

        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        Map<?, ?> matrix = (Map<?, ?>) data.get("matrix");

        List<?> row1 = (List<?>) matrix.get("row1");
        assertEquals(3, row1.size());
        assertEquals(1L, row1.get(0));
        assertEquals(2L, row1.get(1));
        assertEquals(3L, row1.get(2));

        List<?> row2 = (List<?>) matrix.get("row2");
        assertEquals(3, row2.size());
        assertEquals(4L, row2.get(0));
        assertEquals(5L, row2.get(1));
        assertEquals(6L, row2.get(2));
    }

    // ========================================
    // Object Creation Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("Create object programmatically")
    public void testCreateObject() throws Exception {
        Map<String, Object> user = new HashMap<>();
        user.put("id", 12345L);
        user.put("name", "Alice Johnson");
        user.put("age", 30L);
        user.put("active", true);

        Map<String, Object> root = new HashMap<>();
        root.put("user", user);

        // Serialize to GBLN
        String gbln = Gbln.serialise(root);
        assertNotNull(gbln);
        assertFalse(gbln.isEmpty());

        // Parse back
        Map<?, ?> reparsed = (Map<?, ?>) Gbln.parse(gbln);
        Map<?, ?> reparsedUser = (Map<?, ?>) reparsed.get("user");

        assertEquals(12345L, reparsedUser.get("id"));
        assertEquals("Alice Johnson", reparsedUser.get("name"));
        assertEquals(30L, reparsedUser.get("age"));
        assertEquals(true, reparsedUser.get("active"));
    }

    @Test
    @DisplayName("Create nested object programmatically")
    public void testCreateNestedObject() throws Exception {
        Map<String, Object> location = new HashMap<>();
        location.put("city", "San Francisco");
        location.put("country", "USA");

        Map<String, Object> profile = new HashMap<>();
        profile.put("name", "Alice");
        profile.put("location", location);

        Map<String, Object> root = new HashMap<>();
        root.put("profile", profile);

        // Serialize to GBLN
        String gbln = Gbln.serialise(root);
        assertNotNull(gbln);

        // Parse back
        Map<?, ?> reparsed = (Map<?, ?>) Gbln.parse(gbln);
        Map<?, ?> reparsedProfile = (Map<?, ?>) reparsed.get("profile");
        Map<?, ?> reparsedLocation = (Map<?, ?>) reparsedProfile.get("location");

        assertEquals("San Francisco", reparsedLocation.get("city"));
        assertEquals("USA", reparsedLocation.get("country"));
    }

    // ========================================
    // Array Creation Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("Create array programmatically")
    public void testCreateArray() throws Exception {
        List<Long> numbers = List.of(1L, 2L, 3L, 4L, 5L);

        Map<String, Object> root = new HashMap<>();
        root.put("numbers", numbers);

        // Serialize to GBLN
        String gbln = Gbln.serialise(root);
        assertNotNull(gbln);

        // Parse back
        Map<?, ?> reparsed = (Map<?, ?>) Gbln.parse(gbln);
        List<?> reparsedNumbers = (List<?>) reparsed.get("numbers");

        assertEquals(5, reparsedNumbers.size());
        assertEquals(1L, reparsedNumbers.get(0));
        assertEquals(5L, reparsedNumbers.get(4));
    }

    @Test
    @DisplayName("Create mixed array programmatically")
    public void testCreateMixedArray() throws Exception {
        List<Object> mixed = List.of(42L, "hello", true, null);

        Map<String, Object> root = new HashMap<>();
        root.put("mixed", mixed);

        // Serialize to GBLN
        String gbln = Gbln.serialise(root);
        assertNotNull(gbln);

        // Parse back
        Map<?, ?> reparsed = (Map<?, ?>) Gbln.parse(gbln);
        List<?> reparsedMixed = (List<?>) reparsed.get("mixed");

        assertEquals(4, reparsedMixed.size());
        assertEquals(42L, reparsedMixed.get(0));
        assertEquals("hello", reparsedMixed.get(1));
        assertEquals(true, reparsedMixed.get(2));
        assertNull(reparsedMixed.get(3));
    }

    // ========================================
    // Round-Trip Test (1 test)
    // ========================================

    @Test
    @DisplayName("Round-trip: Complex object with arrays")
    public void testRoundTripComplexStructure() throws Exception {
        String inputGbln = """
            company{
                name<s64>(Tech Corp)
                employees<u16>(150)
                departments[
                    {
                        name<s32>(Engineering)
                        headcount<u8>(80)
                    }
                    {
                        name<s32>(Sales)
                        headcount<u8>(40)
                    }
                ]
            }
            """;

        // Parse
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(inputGbln);
        Map<?, ?> company = (Map<?, ?>) data.get("company");

        assertEquals("Tech Corp", company.get("name"));
        assertEquals(150L, company.get("employees"));

        List<?> departments = (List<?>) company.get("departments");
        assertEquals(2, departments.size());

        Map<?, ?> dept1 = (Map<?, ?>) departments.get(0);
        assertEquals("Engineering", dept1.get("name"));
        assertEquals(80L, dept1.get("headcount"));

        // Serialize
        String outputGbln = Gbln.serialise(data);
        assertNotNull(outputGbln);

        // Reparse
        Map<?, ?> reparsed = (Map<?, ?>) Gbln.parse(outputGbln);
        Map<?, ?> reparsedCompany = (Map<?, ?>) reparsed.get("company");

        assertEquals("Tech Corp", reparsedCompany.get("name"));
        assertEquals(150L, reparsedCompany.get("employees"));

        List<?> reparsedDepts = (List<?>) reparsedCompany.get("departments");
        assertEquals(2, reparsedDepts.size());
    }
}
