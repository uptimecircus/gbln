// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln

import org.junit.jupiter.api.Test
import kotlin.test.assertEquals
import kotlin.test.assertFailsWith
import kotlin.test.assertFalse
import kotlin.test.assertTrue

/**
 * GBLN BETA Certification - Configuration Tests Template (Kotlin)
 * Based on Python binding v0.9.0
 *
 * Tests GblnConfig data class for controlling:
 * - Mini mode (compact vs pretty)
 * - Compression (enabled/disabled)
 * - Compression level (0-9)
 * - Indentation
 * - Comment stripping
 */
class ConfigTest {

    @Test
    fun `test config defaults`() {
        val config = GblnConfig()

        assertTrue(config.miniMode)
        assertTrue(config.compress)
        assertEquals(6, config.compressionLevel)
        assertEquals(2, config.indent)
        assertTrue(config.stripComments)
    }

    @Test
    fun `test config custom values`() {
        val config = GblnConfig(
            miniMode = false,
            compress = false,
            compressionLevel = 9,
            indent = 4,
            stripComments = false
        )

        assertFalse(config.miniMode)
        assertFalse(config.compress)
        assertEquals(9, config.compressionLevel)
        assertEquals(4, config.indent)
        assertFalse(config.stripComments)
    }

    @Test
    fun `test config compression level validation min valid`() {
        // Valid level 0
        val config = GblnConfig(compressionLevel = 0)
        assertEquals(0, config.compressionLevel)
    }

    @Test
    fun `test config compression level validation max valid`() {
        // Valid level 9
        val config = GblnConfig(compressionLevel = 9)
        assertEquals(9, config.compressionLevel)
    }

    @Test
    fun `test config compression level validation negative invalid`() {
        // Invalid level -1
        assertFailsWith<IllegalArgumentException> {
            GblnConfig(compressionLevel = -1)
        }
    }

    @Test
    fun `test config compression level validation too high invalid`() {
        // Invalid level 10
        assertFailsWith<IllegalArgumentException> {
            GblnConfig(compressionLevel = 10)
        }
    }

    @Test
    fun `test config indent validation zero valid`() {
        // Valid indent 0
        val config = GblnConfig(indent = 0)
        assertEquals(0, config.indent)
    }

    @Test
    fun `test config indent validation positive valid`() {
        // Valid indent 4
        val config = GblnConfig(indent = 4)
        assertEquals(4, config.indent)
    }

    @Test
    fun `test config indent validation negative invalid`() {
        // Invalid indent -1
        assertFailsWith<IllegalArgumentException> {
            GblnConfig(indent = -1)
        }
    }

    @Test
    fun `test config mini mode affects serialization`() {
        val inputGbln = "user{id<u32>(123)name<s64>(Alice)}"
        val value = parseRaw(inputGbln)

        // Mini mode (compact)
        val configMini = GblnConfig(miniMode = true, compress = false)
        val miniOutput = toString(value, configMini)
        assertFalse(miniOutput.contains("\n"))

        // Pretty mode
        val configPretty = GblnConfig(miniMode = false, compress = false)
        val prettyOutput = toString(value, configPretty)
        assertTrue(prettyOutput.contains("\n"))
    }

    @Test
    fun `test config indent size affects output`() {
        val inputGbln = "user{id<u32>(123)}"
        val value = parseRaw(inputGbln)

        // 2-space indent
        val config2 = GblnConfig(miniMode = false, indent = 2, compress = false)
        val output2 = toString(value, config2)

        // 4-space indent
        val config4 = GblnConfig(miniMode = false, indent = 4, compress = false)
        val output4 = toString(value, config4)

        // Different indentation produces different output
        assertTrue(output2 != output4)
    }

    @Test
    fun `test config immutability`() {
        // Kotlin data classes are immutable by default (val properties)
        val config = GblnConfig(compressionLevel = 6)

        // Cannot modify properties (compile-time check)
        // config.compressionLevel = 9  // This would not compile

        // Can only create new instance with copy()
        val modified = config.copy(compressionLevel = 9)
        assertEquals(6, config.compressionLevel)
        assertEquals(9, modified.compressionLevel)
    }
}
