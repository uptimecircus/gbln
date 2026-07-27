// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln

import org.junit.jupiter.api.Test
import org.junit.jupiter.api.io.TempDir
import java.nio.file.Path
import kotlin.test.assertEquals
import kotlin.test.assertFailsWith
import kotlin.test.assertNotNull
import kotlin.test.assertTrue

/**
 * GBLN BETA Certification - I/O Tests Template (Kotlin)
 * Based on Python binding v0.9.0
 *
 * Tests for .io.gbln.xz file format (FS-enabled bindings only).
 * FS-disabled bindings (JavaScript) should SKIP these tests.
 *
 * Tests:
 * - writeIo() with compression
 * - readIo() with decompression
 * - Round-trip integrity
 * - Compression levels
 */
class IoTest {

    @TempDir
    lateinit var tempDir: Path

    @Test
    fun `test write and read compressed`() {
        val testFile = tempDir.resolve("test.io.gbln.xz")
        val inputGbln = "user{id<u32>(12345)name<s64>(Alice)active<b>(true)}"
        val original = parseRaw(inputGbln)

        // Write with compression
        val config = GblnConfig(compress = true, compressionLevel = 6)
        writeIo(original, testFile, config)

        assertTrue(testFile.toFile().exists())

        // Read back
        val data = readIo(testFile)

        assertNotNull(data)
        @Suppress("UNCHECKED_CAST")
        val user = data as Map<String, Any?>
        assertEquals(12345L, user["id"])
        assertEquals("Alice", user["name"])
        assertEquals(true, user["active"])
    }

    @Test
    fun `test write and read uncompressed`() {
        val testFile = tempDir.resolve("test.io.gbln")
        val inputGbln = "user{id<u32>(999)name<s64>(Bob)}"
        val original = parseRaw(inputGbln)

        // Write without compression
        val config = GblnConfig(compress = false)
        writeIo(original, testFile, config)

        assertTrue(testFile.toFile().exists())

        // Read back
        val data = readIo(testFile)

        assertNotNull(data)
        @Suppress("UNCHECKED_CAST")
        val user = data as Map<String, Any?>
        assertEquals(999L, user["id"])
        assertEquals("Bob", user["name"])
    }

    @Test
    fun `test compression reduces size`() {
        val compressedFile = tempDir.resolve("compressed.io.gbln.xz")
        val uncompressedFile = tempDir.resolve("uncompressed.io.gbln")

        // Large data for noticeable compression
        val users = (0 until 100).map { i ->
            "{id<u32>($i)name<s32>(User$i)email<s64>(user$i@example.com)}"
        }.joinToString("")
        val inputGbln = "users[$users]"
        val data = parseRaw(inputGbln)

        // Write compressed
        val configCompressed = GblnConfig(compress = true, compressionLevel = 9)
        writeIo(data, compressedFile, configCompressed)

        // Write uncompressed
        val configUncompressed = GblnConfig(compress = false)
        writeIo(data, uncompressedFile, configUncompressed)

        val compressedSize = compressedFile.toFile().length()
        val uncompressedSize = uncompressedFile.toFile().length()

        assertTrue(compressedSize < uncompressedSize)
    }

    @Test
    fun `test round trip complex data`() {
        val testFile = tempDir.resolve("complex.io.gbln.xz")

        val inputGbln = """
            application{
                name<s64>(Test App)
                version<s16>(1.0.0)
                users[
                    {id<u32>(1)name<s32>(Alice)roles<s16>[admin user]}
                    {id<u32>(2)name<s32>(Bob)roles<s16>[user]}
                ]
                config{timeout<u8>(30)retries<u8>(3)debug<b>(false)}
            }
        """.trimIndent().replace("\n", "").replace(" ", "")

        val original = parseRaw(inputGbln)

        // Write
        writeIo(original, testFile)

        // Read
        val data = readIo(testFile)

        // Verify structure
        @Suppress("UNCHECKED_CAST")
        val application = data as Map<String, Any?>
        assertEquals("Test App", application["name"])
        assertEquals("1.0.0", application["version"])

        @Suppress("UNCHECKED_CAST")
        val users = application["users"] as List<Map<String, Any?>>
        assertEquals(2, users.size)
        assertEquals("Alice", users[0]["name"])

        @Suppress("UNCHECKED_CAST")
        val config = application["config"] as Map<String, Any?>
        assertEquals(30L, config["timeout"])
    }

    @Test
    fun `test file not found`() {
        val nonExistent = tempDir.resolve("does_not_exist.io.gbln.xz")

        assertFailsWith<IoError> {
            readIo(nonExistent)
        }
    }

    @Test
    fun `test invalid compression level`() {
        val testFile = tempDir.resolve("test.io.gbln.xz")
        val inputGbln = "test{data<s16>(test)}"
        val value = parseRaw(inputGbln)

        assertFailsWith<IllegalArgumentException> {
            val config = GblnConfig(compressionLevel = 99)
            writeIo(value, testFile, config)
        }
    }
}
