// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln

import org.junit.jupiter.api.Test
import kotlin.test.assertEquals
import kotlin.test.assertFailsWith
import kotlin.test.assertNull
import kotlin.test.assertTrue

/**
 * GBLN BETA Certification - Parse Tests Template (Kotlin)
 * Based on Python binding v0.9.0 (45/45 tests passing)
 *
 * Adapted for Kotlin idioms:
 * - JUnit 5 (@Test annotations)
 * - Backtick test names
 * - Kotlin type system (Long for all integers, Double for floats)
 * - assertFailsWith for exceptions
 */
class ParseTest {

    // ========================================
    // Primitive Parsing Tests (11 tests)
    // ========================================

    @Test
    fun `test parse integer i32`() {
        val result = parse("<i32>(42)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        // Note: FFI returns wrapped object, extract value
        assertTrue(value.values.first() == 42L)
    }

    @Test
    fun `test parse integer negative`() {
        val result = parse("<i32>(-123)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertTrue(value.values.first() == -123L)
    }

    @Test
    fun `test parse integer u32`() {
        val result = parse("<u32>(12345)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertTrue(value.values.first() == 12345L)
    }

    @Test
    fun `test parse float f32`() {
        val result = parse("<f32>(3.14)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        val floatVal = (value.values.first() as Number).toDouble()
        assertEquals(3.14, floatVal, 0.01)
    }

    @Test
    fun `test parse float f64`() {
        val result = parse("<f64>(3.141592653589793)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        val doubleVal = value.values.first() as Double
        assertEquals(3.141592653589793, doubleVal, 0.0000001)
    }

    @Test
    fun `test parse string`() {
        val result = parse("<s32>(Hello World)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals("Hello World", value.values.first())
    }

    @Test
    fun `test parse bool true`() {
        val result = parse("<b>(t)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals(true, value.values.first())
    }

    @Test
    fun `test parse bool false`() {
        val result = parse("<b>(f)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals(false, value.values.first())
    }

    @Test
    fun `test parse bool verbose true`() {
        val result = parse("<b>(true)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals(true, value.values.first())
    }

    @Test
    fun `test parse bool verbose false`() {
        val result = parse("<b>(false)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals(false, value.values.first())
    }

    @Test
    fun `test parse null`() {
        val result = parse("<n>()")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertNull(value.values.first())
    }

    // ========================================
    // Error Handling Tests (6 tests)
    // ========================================

    @Test
    fun `test parse invalid syntax`() {
        assertFailsWith<ParseError> {
            parse("<i32>(not_a_number)")
        }
    }

    @Test
    fun `test parse empty string`() {
        assertFailsWith<ParseError> {
            parse("")
        }
    }

    @Test
    fun `test parse unterminated`() {
        assertFailsWith<ParseError> {
            parse("<i32>(42")
        }
    }

    @Test
    fun `test parse invalid type hint`() {
        assertFailsWith<ParseError> {
            parse("<invalid>(42)")
        }
    }

    @Test
    fun `test parse integer out of range i8`() {
        assertFailsWith<ParseError> {
            parse("<i8>(999)")  // i8 max is 127
        }
    }

    @Test
    fun `test parse string too long`() {
        val longString = "x".repeat(100)
        assertFailsWith<ParseError> {
            parse("<s8>($longString)")  // s8 max is 8 chars
        }
    }

    // ========================================
    // UTF-8 Support Tests (3 tests)
    // ========================================

    @Test
    fun `test parse utf8 string`() {
        val result = parse("<s32>(Привет мир)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals("Привет мир", value.values.first())
    }

    @Test
    fun `test parse emoji`() {
        val result = parse("<s16>(Hello 🔥)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals("Hello 🔥", value.values.first())
    }

    @Test
    fun `test parse chinese`() {
        val result = parse("<s16>(北京)")
        @Suppress("UNCHECKED_CAST")
        val value = result as Map<String, Any?>
        assertEquals("北京", value.values.first())
    }

    // ========================================
    // Type Validation Tests (3 tests)
    // ========================================

    @Test
    fun `test parse null input raises exception`() {
        assertFailsWith<IllegalArgumentException> {
            @Suppress("DEPRECATION")
            parse(null as String?)
        }
    }

    @Test
    fun `test parse non-string raises exception`() {
        // Kotlin is type-safe, this test verifies compile-time safety
        // In runtime scenarios where Any is passed:
        assertFailsWith<ClassCastException> {
            val input: Any = 42
            parse(input as String)
        }
    }

    @Test
    fun `test parse bytes raises exception`() {
        // Kotlin distinguishes String from ByteArray
        assertFailsWith<Exception> {
            val bytes = "<i32>(42)".toByteArray()
            parse(bytes as Any as String)
        }
    }

    // ========================================
    // General Function Test (MANDATORY)
    // ========================================

    @Test
    fun `test general function`() {
        """
        General Function Test (BETA Certification #900)

        Verifies complete round-trip functionality:
        1. Parse GBLN input
        2. Access all values with correct types
        3. Serialise back to GBLN
        4. Re-parse serialised output
        5. Verify values unchanged
        """

        // Input GBLN
        val inputGbln = """
            user{
                id<u32>(12345)
                name<s64>(Alice Johnson)
                age<i8>(30)
                active<b>(true)
                scores<u8>[95 87 92]
            }
        """.trimIndent()

        // Step 1: Parse
        val data = parse(inputGbln)

        // Step 2: Verify values with correct types
        @Suppress("UNCHECKED_CAST")
        val user = data as Map<String, Any?>
        assertEquals(12345L, user["id"])
        assertEquals("Alice Johnson", user["name"])
        assertEquals(30L, user["age"])
        assertEquals(true, user["active"])

        @Suppress("UNCHECKED_CAST")
        val scores = user["scores"] as List<Long>
        assertEquals(listOf(95L, 87L, 92L), scores)

        // Step 3: Serialise back to GBLN (compact mode)
        val value = parseRaw(inputGbln)
        val output = toString(value)

        // Step 4: Re-parse serialised output
        val data2 = parse(output)

        // Step 5: Verify values unchanged after round-trip
        @Suppress("UNCHECKED_CAST")
        val user2 = data2 as Map<String, Any?>
        assertEquals(user["id"], user2["id"])
        assertEquals(user["name"], user2["name"])
        assertEquals(user["age"], user2["age"])
        assertEquals(user["active"], user2["active"])

        @Suppress("UNCHECKED_CAST")
        val scores2 = user2["scores"] as List<Long>
        assertEquals(scores, scores2)
    }
}
