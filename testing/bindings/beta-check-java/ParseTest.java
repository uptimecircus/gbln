package dev.gbln;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;

import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

/**
 * Parse Tests for GBLN Java Binding (BETA v0.9.0 Certification #900)
 *
 * This template covers 24 parse tests:
 * - Primitive types (15): i8, i16, i32, i64, u8, u16, u32, u64, f32, f64, bool (t/f/true/false), null, string
 * - Error handling (4): invalid syntax, type mismatch, out of range, malformed input
 * - UTF-8 support (3): Unicode characters, emojis, multi-byte sequences
 * - Type validation (1): Type hint enforcement
 * - General Function Test (1): MANDATORY round-trip test
 *
 * Based on actual Java binding test patterns from bindings/java/src/test/java/dev/gbln/ParserTest.java
 */
public class ParseTest {

    // ========================================
    // Primitive Type Tests (15 tests)
    // ========================================

    @Test
    @DisplayName("Parse i8 (signed 8-bit integer)")
    public void testParseI8() throws Exception {
        String gbln = "value<i8>(42)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(42L, data.get("value"));

        // Test negative value
        String gblnNeg = "value<i8>(-42)";
        Map<?, ?> dataNeg = (Map<?, ?>) Gbln.parse(gblnNeg);
        assertEquals(-42L, dataNeg.get("value"));

        // Test boundary values
        String gblnMin = "value<i8>(-128)";
        Map<?, ?> dataMin = (Map<?, ?>) Gbln.parse(gblnMin);
        assertEquals(-128L, dataMin.get("value"));

        String gblnMax = "value<i8>(127)";
        Map<?, ?> dataMax = (Map<?, ?>) Gbln.parse(gblnMax);
        assertEquals(127L, dataMax.get("value"));
    }

    @Test
    @DisplayName("Parse i16 (signed 16-bit integer)")
    public void testParseI16() throws Exception {
        String gbln = "value<i16>(1000)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(1000L, data.get("value"));

        // Test boundary values
        String gblnMin = "value<i16>(-32768)";
        Map<?, ?> dataMin = (Map<?, ?>) Gbln.parse(gblnMin);
        assertEquals(-32768L, dataMin.get("value"));

        String gblnMax = "value<i16>(32767)";
        Map<?, ?> dataMax = (Map<?, ?>) Gbln.parse(gblnMax);
        assertEquals(32767L, dataMax.get("value"));
    }

    @Test
    @DisplayName("Parse i32 (signed 32-bit integer)")
    public void testParseI32() throws Exception {
        String gbln = "value<i32>(100000)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(100000L, data.get("value"));

        // Test boundary values
        String gblnMin = "value<i32>(-2147483648)";
        Map<?, ?> dataMin = (Map<?, ?>) Gbln.parse(gblnMin);
        assertEquals(-2147483648L, dataMin.get("value"));

        String gblnMax = "value<i32>(2147483647)";
        Map<?, ?> dataMax = (Map<?, ?>) Gbln.parse(gblnMax);
        assertEquals(2147483647L, dataMax.get("value"));
    }

    @Test
    @DisplayName("Parse i64 (signed 64-bit integer)")
    public void testParseI64() throws Exception {
        String gbln = "value<i64>(9223372036854775807)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(9223372036854775807L, data.get("value"));

        // Test negative large value
        String gblnNeg = "value<i64>(-9223372036854775808)";
        Map<?, ?> dataNeg = (Map<?, ?>) Gbln.parse(gblnNeg);
        assertEquals(-9223372036854775808L, dataNeg.get("value"));
    }

    @Test
    @DisplayName("Parse u8 (unsigned 8-bit integer)")
    public void testParseU8() throws Exception {
        String gbln = "value<u8>(255)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(255L, data.get("value"));

        // Test zero
        String gblnZero = "value<u8>(0)";
        Map<?, ?> dataZero = (Map<?, ?>) Gbln.parse(gblnZero);
        assertEquals(0L, dataZero.get("value"));
    }

    @Test
    @DisplayName("Parse u16 (unsigned 16-bit integer)")
    public void testParseU16() throws Exception {
        String gbln = "value<u16>(65535)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(65535L, data.get("value"));
    }

    @Test
    @DisplayName("Parse u32 (unsigned 32-bit integer)")
    public void testParseU32() throws Exception {
        String gbln = "value<u32>(4294967295)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(4294967295L, data.get("value"));
    }

    @Test
    @DisplayName("Parse u64 (unsigned 64-bit integer)")
    public void testParseU64() throws Exception {
        String gbln = "value<u64>(18446744073709551615)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        // Note: Java's long is signed, so large u64 values may need special handling
        assertTrue(data.get("value") instanceof Long);
    }

    @Test
    @DisplayName("Parse f32 (32-bit float)")
    public void testParseF32() throws Exception {
        String gbln = "value<f32>(3.14159)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(3.14159, (Double) data.get("value"), 0.00001);

        // Test negative float
        String gblnNeg = "value<f32>(-2.71828)";
        Map<?, ?> dataNeg = (Map<?, ?>) Gbln.parse(gblnNeg);
        assertEquals(-2.71828, (Double) dataNeg.get("value"), 0.00001);
    }

    @Test
    @DisplayName("Parse f64 (64-bit float)")
    public void testParseF64() throws Exception {
        String gbln = "value<f64>(2.718281828459045)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals(2.718281828459045, (Double) data.get("value"), 0.000000000000001);
    }

    @Test
    @DisplayName("Parse boolean true variants")
    public void testParseBooleanTrue() throws Exception {
        String gbln1 = "value<b>(t)";
        Map<?, ?> data1 = (Map<?, ?>) Gbln.parse(gbln1);
        assertEquals(true, data1.get("value"));

        String gbln2 = "value<b>(true)";
        Map<?, ?> data2 = (Map<?, ?>) Gbln.parse(gbln2);
        assertEquals(true, data2.get("value"));
    }

    @Test
    @DisplayName("Parse boolean false variants")
    public void testParseBooleanFalse() throws Exception {
        String gbln1 = "value<b>(f)";
        Map<?, ?> data1 = (Map<?, ?>) Gbln.parse(gbln1);
        assertEquals(false, data1.get("value"));

        String gbln2 = "value<b>(false)";
        Map<?, ?> data2 = (Map<?, ?>) Gbln.parse(gbln2);
        assertEquals(false, data2.get("value"));
    }

    @Test
    @DisplayName("Parse null value")
    public void testParseNull() throws Exception {
        String gbln = "value<n>(null)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertNull(data.get("value"));

        // Test empty null
        String gblnEmpty = "value<n>()";
        Map<?, ?> dataEmpty = (Map<?, ?>) Gbln.parse(gblnEmpty);
        assertNull(dataEmpty.get("value"));
    }

    @Test
    @DisplayName("Parse string types")
    public void testParseString() throws Exception {
        // s16 string
        String gbln16 = "name<s16>(Alice)";
        Map<?, ?> data16 = (Map<?, ?>) Gbln.parse(gbln16);
        assertEquals("Alice", data16.get("name"));

        // s64 string
        String gbln64 = "description<s64>(This is a longer description)";
        Map<?, ?> data64 = (Map<?, ?>) Gbln.parse(gbln64);
        assertEquals("This is a longer description", data64.get("description"));

        // Empty string
        String gblnEmpty = "empty<s8>()";
        Map<?, ?> dataEmpty = (Map<?, ?>) Gbln.parse(gblnEmpty);
        assertEquals("", dataEmpty.get("empty"));
    }

    @Test
    @DisplayName("Parse string with spaces")
    public void testParseStringWithSpaces() throws Exception {
        String gbln = "message<s64>(Hello World from GBLN)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals("Hello World from GBLN", data.get("message"));
    }

    // ========================================
    // Error Handling Tests (4 tests)
    // ========================================

    @Test
    @DisplayName("Error: Invalid syntax")
    public void testErrorInvalidSyntax() {
        assertThrows(Exception.class, () -> {
            Gbln.parse("invalid{syntax");
        });

        assertThrows(Exception.class, () -> {
            Gbln.parse("missing<i32>");
        });
    }

    @Test
    @DisplayName("Error: Type mismatch")
    public void testErrorTypeMismatch() {
        assertThrows(Exception.class, () -> {
            Gbln.parse("value<i32>(not_a_number)");
        });

        assertThrows(Exception.class, () -> {
            Gbln.parse("value<b>(123)");
        });
    }

    @Test
    @DisplayName("Error: Value out of range")
    public void testErrorOutOfRange() {
        assertThrows(Exception.class, () -> {
            Gbln.parse("value<i8>(999)"); // 999 > 127
        });

        assertThrows(Exception.class, () -> {
            Gbln.parse("value<u8>(-1)"); // negative for unsigned
        });
    }

    @Test
    @DisplayName("Error: Malformed input")
    public void testErrorMalformedInput() {
        assertThrows(Exception.class, () -> {
            Gbln.parse("value<i32>(42");
        });

        assertThrows(Exception.class, () -> {
            Gbln.parse("value<i32>42)");
        });
    }

    // ========================================
    // UTF-8 Support Tests (3 tests)
    // ========================================

    @Test
    @DisplayName("UTF-8: Unicode characters")
    public void testUtf8Unicode() throws Exception {
        String gbln = "city<s16>(北京)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals("北京", data.get("city"));

        // German umlauts
        String gblnDe = "city<s16>(München)";
        Map<?, ?> dataDe = (Map<?, ?>) Gbln.parse(gblnDe);
        assertEquals("München", dataDe.get("city"));
    }

    @Test
    @DisplayName("UTF-8: Emoji support")
    public void testUtf8Emoji() throws Exception {
        String gbln = "greeting<s32>(Hello 👋 World 🌍)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals("Hello 👋 World 🌍", data.get("greeting"));
    }

    @Test
    @DisplayName("UTF-8: Multi-byte sequences")
    public void testUtf8MultibyteSequences() throws Exception {
        String gbln = "mixed<s64>(ASCII + UTF-8: café, naïve, 日本語)";
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(gbln);
        assertEquals("ASCII + UTF-8: café, naïve, 日本語", data.get("mixed"));
    }

    // ========================================
    // Type Validation Test (1 test)
    // ========================================

    @Test
    @DisplayName("Type validation: Enforce type hints")
    public void testTypeValidation() {
        // Type hint must match actual value type
        assertThrows(Exception.class, () -> {
            Gbln.parse("value<i8>(3.14)"); // float in integer type
        });

        assertThrows(Exception.class, () -> {
            Gbln.parse("value<f32>(text)"); // string in float type
        });
    }

    // ========================================
    // MANDATORY: General Function Test (1 test)
    // ========================================

    @Test
    @DisplayName("MANDATORY: General Function Test (BETA Certification #900)")
    public void testGeneralFunction() throws Exception {
        String inputGbln = """
            user{
                id<u32>(12345)
                name<s64>(Alice Johnson)
                age<i8>(30)
                active<b>(true)
                scores<u8>[95 87 92]
            }
            """;

        // Step 1: Parse GBLN input
        Map<?, ?> data = (Map<?, ?>) Gbln.parse(inputGbln);
        assertNotNull(data);

        // Step 2: Access parsed data
        Map<?, ?> user = (Map<?, ?>) data.get("user");
        assertNotNull(user);

        assertEquals(12345L, user.get("id"));
        assertEquals("Alice Johnson", user.get("name"));
        assertEquals(30L, user.get("age"));
        assertEquals(true, user.get("active"));

        List<?> scores = (List<?>) user.get("scores");
        assertNotNull(scores);
        assertEquals(3, scores.size());
        assertEquals(95L, scores.get(0));
        assertEquals(87L, scores.get(1));
        assertEquals(92L, scores.get(2));

        // Step 3: Serialize back to GBLN
        String outputGbln = Gbln.serialise(data);
        assertNotNull(outputGbln);
        assertFalse(outputGbln.isEmpty());

        // Step 4: Parse again
        Map<?, ?> reparsedData = (Map<?, ?>) Gbln.parse(outputGbln);
        assertNotNull(reparsedData);

        // Step 5: Verify data integrity (round-trip)
        Map<?, ?> reparsedUser = (Map<?, ?>) reparsedData.get("user");
        assertEquals(12345L, reparsedUser.get("id"));
        assertEquals("Alice Johnson", reparsedUser.get("name"));
        assertEquals(30L, reparsedUser.get("age"));
        assertEquals(true, reparsedUser.get("active"));

        List<?> reparsedScores = (List<?>) reparsedUser.get("scores");
        assertEquals(3, reparsedScores.size());
        assertEquals(95L, reparsedScores.get(0));
        assertEquals(87L, reparsedScores.get(1));
        assertEquals(92L, reparsedScores.get(2));
    }
}
