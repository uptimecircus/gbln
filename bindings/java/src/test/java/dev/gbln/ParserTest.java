package dev.gbln;

import dev.gbln.exception.ParseException;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.DisplayName;

import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

/**
 * Test suite for GBLN Parser.
 */
@DisplayName("Parser Tests")
class ParserTest {

    @Test
    @DisplayName("Parse simple integer")
    void testParseSimpleInteger() throws ParseException {
        String gbln = "value<i32>(42)";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals(42L, map.get("value"));
    }

    @Test
    @DisplayName("Parse simple string")
    void testParseSimpleString() throws ParseException {
        String gbln = "name<s64>(Alice)";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals("Alice", map.get("name"));
    }

    @Test
    @DisplayName("Parse boolean true")
    void testParseBooleanTrue() throws ParseException {
        String gbln = "active<b>(t)";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals(true, map.get("active"));
    }

    @Test
    @DisplayName("Parse boolean false")
    void testParseBooleanFalse() throws ParseException {
        String gbln = "active<b>(f)";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals(false, map.get("active"));
    }

    @Test
    @DisplayName("Parse null value")
    void testParseNull() throws ParseException {
        String gbln = "optional<n>()";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;
        assertNull(map.get("optional"));
    }

    @Test
    @DisplayName("Parse float")
    void testParseFloat() throws ParseException {
        String gbln = "price<f32>(19.99)";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;
        assertEquals(19.99, (Double) map.get("price"), 0.01);
    }

    @Test
    @DisplayName("Parse object with multiple fields")
    void testParseObject() throws ParseException {
        String gbln = "user{id<u32>(12345)name<s64>(Alice)age<i8>(25)}";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        assertTrue(map.containsKey("user"));
        Object userObj = map.get("user");
        assertTrue(userObj instanceof Map);

        Map<?, ?> user = (Map<?, ?>) userObj;
        assertEquals(12345L, user.get("id"));
        assertEquals("Alice", user.get("name"));
        assertEquals(25L, user.get("age"));
    }

    @Test
    @DisplayName("Parse nested object")
    void testParseNestedObject() throws ParseException {
        String gbln = "company{name<s64>(Acme)location{city<s32>(NYC)country<s16>(USA)}}";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Map<?, ?> company = (Map<?, ?>) map.get("company");
        assertEquals("Acme", company.get("name"));

        Map<?, ?> location = (Map<?, ?>) company.get("location");
        assertEquals("NYC", location.get("city"));
        assertEquals("USA", location.get("country"));
    }

    @Test
    @DisplayName("Parse string array")
    void testParseStringArray() throws ParseException {
        String gbln = "tags<s16>[rust python golang]";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Object tagsObj = map.get("tags");
        assertTrue(tagsObj instanceof List);

        List<?> tags = (List<?>) tagsObj;
        assertEquals(3, tags.size());
        assertEquals("rust", tags.get(0));
        assertEquals("python", tags.get(1));
        assertEquals("golang", tags.get(2));
    }

    @Test
    @DisplayName("Parse integer array")
    void testParseIntegerArray() throws ParseException {
        String gbln = "numbers<i32>[1 2 3 4 5]";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Object numbersObj = map.get("numbers");
        assertTrue(numbersObj instanceof List);

        List<?> numbers = (List<?>) numbersObj;
        assertEquals(5, numbers.size());
        assertEquals(1L, numbers.get(0));
        assertEquals(5L, numbers.get(4));
    }

    @Test
    @DisplayName("Parse array of objects")
    void testParseArrayOfObjects() throws ParseException {
        String gbln = "users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Object usersObj = map.get("users");
        assertTrue(usersObj instanceof List);

        List<?> users = (List<?>) usersObj;
        assertEquals(2, users.size());

        Map<?, ?> user1 = (Map<?, ?>) users.get(0);
        assertEquals(1L, user1.get("id"));
        assertEquals("Alice", user1.get("name"));

        Map<?, ?> user2 = (Map<?, ?>) users.get(1);
        assertEquals(2L, user2.get("id"));
        assertEquals("Bob", user2.get("name"));
    }

    @Test
    @DisplayName("Parse with comments")
    void testParseWithComments() throws ParseException {
        String gbln = ":| User data\nuser{id<u32>(12345):| Unique ID\nname<s64>(Alice)}";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Map<?, ?> user = (Map<?, ?>) map.get("user");
        assertEquals(12345L, user.get("id"));
        assertEquals("Alice", user.get("name"));
    }

    @Test
    @DisplayName("Parse with whitespace variations")
    void testParseWithWhitespace() throws ParseException {
        String gbln = "user  {  id<u32>(12345)  name<s64>(Alice)  }";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Map<?, ?> user = (Map<?, ?>) map.get("user");
        assertEquals(12345L, user.get("id"));
        assertEquals("Alice", user.get("name"));
    }

    @Test
    @DisplayName("Parse all integer types")
    void testParseAllIntegerTypes() throws ParseException {
        String gbln = "numbers{" +
                      "i8<i8>(-128)" +
                      "i16<i16>(-32768)" +
                      "i32<i32>(-2147483648)" +
                      "i64<i64>(-9223372036854775808)" +
                      "u8<u8>(255)" +
                      "u16<u16>(65535)" +
                      "u32<u32>(4294967295)" +
                      "u64<u64>(18446744073709551615)" +
                      "}";

        Object result = Parser.parse(gbln);
        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;
        Map<?, ?> numbers = (Map<?, ?>) map.get("numbers");

        assertEquals(-128L, numbers.get("i8"));
        assertEquals(-32768L, numbers.get("i16"));
        assertEquals(-2147483648L, numbers.get("i32"));
        assertEquals(255L, numbers.get("u8"));
        assertEquals(65535L, numbers.get("u16"));
        assertEquals(4294967295L, numbers.get("u32"));
    }

    @Test
    @DisplayName("Parse empty object")
    void testParseEmptyObject() throws ParseException {
        String gbln = "empty{}";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Object emptyObj = map.get("empty");
        assertTrue(emptyObj instanceof Map);
        assertTrue(((Map<?, ?>) emptyObj).isEmpty());
    }

    @Test
    @DisplayName("Parse empty array")
    void testParseEmptyArray() throws ParseException {
        String gbln = "empty<i32>[]";
        Object result = Parser.parse(gbln);

        assertTrue(result instanceof Map);
        Map<?, ?> map = (Map<?, ?>) result;

        Object emptyObj = map.get("empty");
        assertTrue(emptyObj instanceof List);
        assertTrue(((List<?>) emptyObj).isEmpty());
    }

    // ==================== ERROR CASES ====================

    @Test
    @DisplayName("Parse error: unexpected EOF")
    void testParseErrorUnexpectedEof() {
        String gbln = "user{id<u32>(12345)";
        assertThrows(ParseException.class, () -> Parser.parse(gbln));
    }

    @Test
    @DisplayName("Parse error: invalid type hint")
    void testParseErrorInvalidTypeHint() {
        String gbln = "value<xyz>(42)";
        assertThrows(ParseException.class, () -> Parser.parse(gbln));
    }

    @Test
    @DisplayName("Parse error: type mismatch")
    void testParseErrorTypeMismatch() {
        String gbln = "age<i8>(abc)";
        assertThrows(ParseException.class, () -> Parser.parse(gbln));
    }

    @Test
    @DisplayName("Parse error: integer out of range")
    void testParseErrorOutOfRange() {
        String gbln = "age<i8>(999)";
        assertThrows(ParseException.class, () -> Parser.parse(gbln));
    }

    @Test
    @DisplayName("Parse error: duplicate key")
    void testParseErrorDuplicateKey() {
        String gbln = "user{id<u32>(1)id<u32>(2)}";
        assertThrows(ParseException.class, () -> Parser.parse(gbln));
    }

    @Test
    @DisplayName("Parse error: empty identifier")
    void testParseErrorEmptyIdentifier() {
        String gbln = "<u32>(42)";
        assertThrows(ParseException.class, () -> Parser.parse(gbln));
    }

    @Test
    @DisplayName("Parse error: unterminated value")
    void testParseErrorUnterminatedValue() {
        String gbln = "name<s64>(Alice";
        assertThrows(ParseException.class, () -> Parser.parse(gbln));
    }

    @Test
    @DisplayName("Parse null input")
    void testParseNullInput() {
        assertThrows(ParseException.class, () -> Parser.parse(null));
    }

    @Test
    @DisplayName("Parse empty input")
    void testParseEmptyInput() {
        assertThrows(ParseException.class, () -> Parser.parse(""));
    }
}
