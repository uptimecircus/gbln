// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln

import org.junit.jupiter.api.Test
import kotlin.test.assertNotNull
import kotlin.test.assertTrue

/**
 * GBLN BETA Certification - FFI Tests Template (Kotlin)
 * Based on Python binding v0.9.0
 *
 * Tests that C FFI library loads correctly and has required functions.
 * Adapted for Kotlin JNA/JNI interop patterns.
 */
class FfiTest {

    @Test
    fun `test library loaded`() {
        // Library should be loaded via System.loadLibrary() or JNA
        assertNotNull(lib)
    }

    @Test
    fun `test library has parse function`() {
        // Verify gbln_parse function exists
        // In Kotlin with JNA, check if function is callable
        val hasParseFunction = try {
            lib.gbln_parse
            true
        } catch (e: Exception) {
            false
        }
        assertTrue(hasParseFunction)
    }

    @Test
    fun `test library has to string function`() {
        // Verify gbln_to_string function exists
        val hasToStringFunction = try {
            lib.gbln_to_string
            true
        } catch (e: Exception) {
            false
        }
        assertTrue(hasToStringFunction)
    }

    @Test
    fun `test library has value free function`() {
        // Verify gbln_value_free function exists
        val hasValueFreeFunction = try {
            lib.gbln_value_free
            true
        } catch (e: Exception) {
            false
        }
        assertTrue(hasValueFreeFunction)
    }
}
