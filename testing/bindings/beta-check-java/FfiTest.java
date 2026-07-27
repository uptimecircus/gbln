package dev.gbln;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

/**
 * FFI (Foreign Function Interface) Tests for GBLN Java Binding (BETA v0.9.0 Certification #900)
 *
 * This template covers 4 tests:
 * - Library loading (1): Verify C library loads correctly
 * - FFI calls (2): Direct calls to C functions via JNA
 * - Error handling (1): FFI errors and exceptions
 *
 * Java uses JNA (Java Native Access) to call C library functions.
 * The GBLN Java binding loads libgbln.so (Linux), libgbln.dylib (macOS), or gbln.dll (Windows).
 *
 * Based on Java FFI patterns for JNA bindings.
 */
public class FfiTest {

    // ========================================
    // Library Loading Test (1 test)
    // ========================================

    @Test
    @DisplayName("Load C library via JNA")
    public void testLoadLibrary() {
        // The library should already be loaded when Gbln class is initialized
        // This test verifies it loaded successfully by calling a function

        assertDoesNotThrow(() -> {
            String gbln = "test<i32>(42)";
            var result = Gbln.parse(gbln);
            assertNotNull(result);
        });
    }

    // ========================================
    // FFI Calls Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("FFI call: Parse via C library")
    public void testFfiParse() throws Exception {
        // This test verifies that parsing goes through C FFI
        String gbln = """
            user{
                id<u32>(12345)
                name<s64>(Alice)
            }
            """;

        var data = Gbln.parse(gbln);
        assertNotNull(data);

        var user = (java.util.Map<?, ?>) ((java.util.Map<?, ?>) data).get("user");
        assertEquals(12345L, user.get("id"));
        assertEquals("Alice", user.get("name"));
    }

    @Test
    @DisplayName("FFI call: Serialise via C library")
    public void testFfiSerialise() throws Exception {
        // Create data structure
        var user = new java.util.HashMap<String, Object>();
        user.put("id", 12345L);
        user.put("name", "Alice");

        var root = new java.util.HashMap<String, Object>();
        root.put("user", user);

        // Serialise via C FFI
        String gbln = Gbln.serialise(root);
        assertNotNull(gbln);
        assertFalse(gbln.isEmpty());
        assertTrue(gbln.contains("user"));
        assertTrue(gbln.contains("12345"));
        assertTrue(gbln.contains("Alice"));
    }

    // ========================================
    // Error Handling Test (1 test)
    // ========================================

    @Test
    @DisplayName("FFI error handling")
    public void testFfiErrorHandling() {
        // Test that FFI errors are properly caught and converted to Java exceptions

        // Invalid GBLN should throw exception from C library
        assertThrows(Exception.class, () -> {
            Gbln.parse("invalid{syntax");
        });

        // Malformed type hint
        assertThrows(Exception.class, () -> {
            Gbln.parse("value<invalid>(42)");
        });

        // Out of range value
        assertThrows(Exception.class, () -> {
            Gbln.parse("value<i8>(999)"); // 999 exceeds i8 range
        });
    }
}
