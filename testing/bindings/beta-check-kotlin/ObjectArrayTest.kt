// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln

import org.junit.jupiter.api.Test
import kotlin.test.assertEquals
import kotlin.test.assertNotNull
import kotlin.test.assertNull
import kotlin.test.assertTrue

/**
 * GBLN BETA Certification - Objects & Arrays Tests Template (Kotlin)
 * Based on Python binding v0.9.0
 *
 * Tests cover:
 * - Object parsing (GBLN → Kotlin Map)
 * - Array parsing (GBLN → Kotlin List)
 * - Nested structures
 * - Round-trip conversions
 * - Edge cases
 */
class ObjectArrayTest {

    // ========================================
    // Object Parsing Tests (3 tests)
    // ========================================

    @Test
    fun `test parse simple object`() {
        val gbln = "user{id<u32>(123)name<s64>(Alice)}"
        val result = parse(gbln)

        assertNotNull(result)
        assertTrue(result is Map<*, *>)

        @Suppress("UNCHECKED_CAST")
        val user = result as Map<String, Any?>
        assertEquals(123L, user["id"])
        assertEquals("Alice", user["name"])
    }

    @Test
    fun `test parse nested objects`() {
        val gbln = "response{status<u16>(200)data{user{id<u32>(456)name<s32>(Bob)}}}"
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val response = result as Map<String, Any?>
        assertEquals(200L, response["status"])

        @Suppress("UNCHECKED_CAST")
        val data = response["data"] as Map<String, Any?>
        @Suppress("UNCHECKED_CAST")
        val user = data["user"] as Map<String, Any?>
        assertEquals(456L, user["id"])
        assertEquals("Bob", user["name"])
    }

    @Test
    fun `test parse empty object`() {
        val gbln = "empty{}"
        val result = parse(gbln)

        assertNotNull(result)
        @Suppress("UNCHECKED_CAST")
        val empty = result as Map<String, Any?>
        assertTrue(empty.isEmpty())
    }

    // ========================================
    // Array Parsing Tests (3 tests)
    // ========================================

    @Test
    fun `test parse simple array`() {
        val gbln = "tags<s16>[rust python golang]"
        val result = parse(gbln)

        assertNotNull(result)
        assertTrue(result is Map<*, *>)

        @Suppress("UNCHECKED_CAST")
        val data = result as Map<String, Any?>
        assertTrue(data["tags"] is List<*>)

        @Suppress("UNCHECKED_CAST")
        val tags = data["tags"] as List<String>
        assertEquals(listOf("rust", "python", "golang"), tags)
    }

    @Test
    fun `test parse object array`() {
        val gbln = "users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]"
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val data = result as Map<String, Any?>
        assertTrue(data["users"] is List<*>)

        @Suppress("UNCHECKED_CAST")
        val users = data["users"] as List<Map<String, Any?>>
        assertEquals(2, users.size)
        assertEquals(1L, users[0]["id"])
        assertEquals("Alice", users[0]["name"])
        assertEquals(2L, users[1]["id"])
        assertEquals("Bob", users[1]["name"])
    }

    @Test
    fun `test parse empty array`() {
        val gbln = "empty<u32>[]"
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val data = result as Map<String, Any?>
        @Suppress("UNCHECKED_CAST")
        val empty = data["empty"] as List<*>
        assertTrue(empty.isEmpty())
    }

    // ========================================
    // Object Creation Tests (2 tests)
    // ========================================

    @Test
    fun `test create simple object`() {
        val inputGbln = "user{id<u32>(789)name<s64>(Charlie)active<b>(true)}"
        val value = parseRaw(inputGbln)
        val gbln = toString(value)

        // Parse it back
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val user = result as Map<String, Any?>
        assertEquals(789L, user["id"])
        assertEquals("Charlie", user["name"])
        assertEquals(true, user["active"])
    }

    @Test
    fun `test create nested objects`() {
        val inputGbln = """
            config{
                server{host<s64>(localhost)port<u16>(8080)ssl<b>(false)}
                database{host<s64>(db.example.com)port<u16>(5432)}
            }
        """.trimIndent().replace("\n", "").replace(" ", "")

        val value = parseRaw(inputGbln)
        val gbln = toString(value)
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val config = result as Map<String, Any?>
        @Suppress("UNCHECKED_CAST")
        val server = config["server"] as Map<String, Any?>
        assertEquals("localhost", server["host"])
        assertEquals(8080L, server["port"])
        assertEquals(false, server["ssl"])

        @Suppress("UNCHECKED_CAST")
        val database = config["database"] as Map<String, Any?>
        assertEquals("db.example.com", database["host"])
        assertEquals(5432L, database["port"])
    }

    // ========================================
    // Array Creation Tests (2 tests)
    // ========================================

    @Test
    fun `test create simple array`() {
        val inputGbln = "numbers<u8>[1 2 3 4 5]"
        val value = parseRaw(inputGbln)
        val gbln = toString(value)
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val data = result as Map<String, Any?>
        @Suppress("UNCHECKED_CAST")
        val numbers = data["numbers"] as List<Long>
        assertEquals(listOf(1L, 2L, 3L, 4L, 5L), numbers)
    }

    @Test
    fun `test create object array`() {
        val inputGbln = """
            employees[
                {id<u32>(1)name<s32>(Alice)department<s32>(Engineering)}
                {id<u32>(2)name<s32>(Bob)department<s32>(Sales)}
                {id<u32>(3)name<s32>(Charlie)department<s32>(Marketing)}
            ]
        """.trimIndent().replace("\n", "").replace(" ", "")

        val value = parseRaw(inputGbln)
        val gbln = toString(value)
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val data = result as Map<String, Any?>
        @Suppress("UNCHECKED_CAST")
        val employees = data["employees"] as List<Map<String, Any?>>

        assertEquals(3, employees.size)
        assertEquals("Alice", employees[0]["name"])
        assertEquals("Sales", employees[1]["department"])
        assertEquals(3L, employees[2]["id"])
    }

    // ========================================
    // Mixed Types Test (1 test)
    // ========================================

    @Test
    fun `test mixed types`() {
        val inputGbln = """
            mixed{
                int<u32>(42)
                float<f32>(3.14)
                string<s32>(hello)
                bool<b>(true)
                null<n>()
                array<u8>[1 2 3]
                object{nested<s16>(value)}
            }
        """.trimIndent().replace("\n", "").replace(" ", "")

        val value = parseRaw(inputGbln)
        val gbln = toString(value)
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val mixed = result as Map<String, Any?>

        assertEquals(42L, mixed["int"])
        val floatVal = (mixed["float"] as Number).toDouble()
        assertEquals(3.14, floatVal, 0.01)
        assertEquals("hello", mixed["string"])
        assertEquals(true, mixed["bool"])
        assertNull(mixed["null"])

        @Suppress("UNCHECKED_CAST")
        val array = mixed["array"] as List<Long>
        assertEquals(listOf(1L, 2L, 3L), array)

        assertTrue(mixed["object"] is Map<*, *>)
        @Suppress("UNCHECKED_CAST")
        val obj = mixed["object"] as Map<String, Any?>
        assertEquals("value", obj["nested"])
    }

    // ========================================
    // Pretty Printing Test (1 test)
    // ========================================

    @Test
    fun `test pretty printing`() {
        val inputGbln = "server{host<s64>(localhost)port<u16>(8080)endpoints<s32>[/api /health /metrics]}"
        val value = parseRaw(inputGbln)
        val pretty = toStringPretty(value)

        // Should contain newlines
        assertTrue(pretty.contains("\n"))

        // Should be parseable
        val result = parse(pretty)
        @Suppress("UNCHECKED_CAST")
        val server = result as Map<String, Any?>
        assertEquals(8080L, server["port"])
    }

    // ========================================
    // Round-trip Test (1 test)
    // ========================================

    @Test
    fun `test round trip complex`() {
        val inputGbln = """
            application{
                name<s64>(GBLN Test)
                version<s16>(1.0.0)
                features{parsing<b>(true)serialization<b>(true)validation<b>(true)}
                supported_types<s16>[int float string bool null array object]
                limits{max_string<u16>(1024)max_int<u64>(9223372036854775807)}
            }
        """.trimIndent().replace("\n", "").replace(" ", "")

        // Convert to GBLN
        val value = parseRaw(inputGbln)
        val gbln = toString(value)

        // Parse back
        val result = parse(gbln)

        // Verify structure
        @Suppress("UNCHECKED_CAST")
        val application = result as Map<String, Any?>
        assertEquals("GBLN Test", application["name"])
        assertEquals("1.0.0", application["version"])

        @Suppress("UNCHECKED_CAST")
        val features = application["features"] as Map<String, Any?>
        assertEquals(true, features["parsing"])

        @Suppress("UNCHECKED_CAST")
        val supportedTypes = application["supported_types"] as List<String>
        assertEquals(7, supportedTypes.size)

        @Suppress("UNCHECKED_CAST")
        val limits = application["limits"] as Map<String, Any?>
        assertEquals(1024L, limits["max_string"])
    }

    // ========================================
    // Unicode Test (1 test)
    // ========================================

    @Test
    fun `test unicode strings`() {
        val inputGbln = """
            greetings{
                english<s16>(Hello)
                german<s16>(Hallo)
                japanese<s32>(こんにちは)
                emoji<s32>(Hello 👋 World 🌍)
            }
        """.trimIndent().replace("\n", "").replace(" ", "")

        val value = parseRaw(inputGbln)
        val gbln = toString(value)
        val result = parse(gbln)

        @Suppress("UNCHECKED_CAST")
        val greetings = result as Map<String, Any?>
        assertEquals("Hello", greetings["english"])
        assertEquals("Hallo", greetings["german"])
        assertEquals("こんにちは", greetings["japanese"])
        assertEquals("Hello 👋 World 🌍", greetings["emoji"])
    }
}
