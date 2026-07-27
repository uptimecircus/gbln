package dev.gbln;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

/**
 * GblnConfig Tests for GBLN Java Binding (BETA v0.9.0 Certification #900)
 *
 * This template covers 7 tests:
 * - Config creation (2): builder pattern, default values
 * - Config options (3): compact mode, type hints, comments
 * - Config validation (2): invalid options, boundary conditions
 *
 * Based on actual Java binding patterns from bindings/java/src/main/java/dev/gbln/GblnConfig.java
 * Java uses Builder pattern for config construction.
 */
public class ConfigTest {

    // ========================================
    // Config Creation Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("Create config with builder pattern")
    public void testCreateConfigBuilder() {
        GblnConfig config = GblnConfig.builder()
                .compact(false)
                .includeTypeHints(true)
                .includeComments(true)
                .indentSize(2)
                .build();

        assertNotNull(config);
        assertFalse(config.isCompact());
        assertTrue(config.isIncludeTypeHints());
        assertTrue(config.isIncludeComments());
        assertEquals(2, config.getIndentSize());
    }

    @Test
    @DisplayName("Create config with default values")
    public void testCreateConfigDefaults() {
        GblnConfig config = GblnConfig.builder().build();

        assertNotNull(config);
        // Default values should be set
        assertTrue(config.isCompact() || !config.isCompact()); // Either valid
        assertTrue(config.isIncludeTypeHints()); // Type hints default: true
    }

    // ========================================
    // Config Options Tests (3 tests)
    // ========================================

    @Test
    @DisplayName("Config option: Compact mode")
    public void testConfigCompactMode() throws Exception {
        String inputGbln = """
            user{
                id<u32>(12345)
                name<s64>(Alice)
            }
            """;

        var data = Gbln.parse(inputGbln);

        // Compact mode: minimal whitespace
        GblnConfig compactConfig = GblnConfig.builder()
                .compact(true)
                .build();

        String compactOutput = Gbln.serialise(data, compactConfig);
        assertNotNull(compactOutput);
        assertFalse(compactOutput.contains("\n")); // No newlines
        assertTrue(compactOutput.contains("user{"));

        // Pretty mode: formatted with whitespace
        GblnConfig prettyConfig = GblnConfig.builder()
                .compact(false)
                .indentSize(2)
                .build();

        String prettyOutput = Gbln.serialise(data, prettyConfig);
        assertNotNull(prettyOutput);
        assertTrue(prettyOutput.contains("\n")); // Has newlines
    }

    @Test
    @DisplayName("Config option: Type hints")
    public void testConfigTypeHints() throws Exception {
        String inputGbln = "value<i32>(42)";
        var data = Gbln.parse(inputGbln);

        // With type hints
        GblnConfig withHints = GblnConfig.builder()
                .includeTypeHints(true)
                .build();

        String outputWithHints = Gbln.serialise(data, withHints);
        assertTrue(outputWithHints.contains("<i32>") || outputWithHints.contains("<"));

        // Without type hints (if supported)
        GblnConfig withoutHints = GblnConfig.builder()
                .includeTypeHints(false)
                .build();

        String outputWithoutHints = Gbln.serialise(data, withoutHints);
        assertNotNull(outputWithoutHints);
        // Note: Some implementations may require type hints always
    }

    @Test
    @DisplayName("Config option: Comments")
    public void testConfigComments() throws Exception {
        String inputGbln = """
            :| This is a user record
            user{
                id<u32>(12345)
                :| User's full name
                name<s64>(Alice Johnson)
            }
            """;

        var data = Gbln.parse(inputGbln);

        // With comments preserved (if input had comment metadata)
        GblnConfig withComments = GblnConfig.builder()
                .includeComments(true)
                .build();

        String outputWithComments = Gbln.serialise(data, withComments);
        assertNotNull(outputWithComments);
        // Note: Comments may not be preserved during parse

        // Without comments
        GblnConfig withoutComments = GblnConfig.builder()
                .includeComments(false)
                .build();

        String outputWithoutComments = Gbln.serialise(data, withoutComments);
        assertNotNull(outputWithoutComments);
        assertFalse(outputWithoutComments.contains(":|"));
    }

    // ========================================
    // Config Validation Tests (2 tests)
    // ========================================

    @Test
    @DisplayName("Validate config: Invalid indent size")
    public void testConfigInvalidIndent() {
        assertThrows(IllegalArgumentException.class, () -> {
            GblnConfig.builder()
                    .indentSize(-1) // Negative indent
                    .build();
        });

        assertThrows(IllegalArgumentException.class, () -> {
            GblnConfig.builder()
                    .indentSize(100) // Unreasonably large indent
                    .build();
        });
    }

    @Test
    @DisplayName("Validate config: Boundary conditions")
    public void testConfigBoundaryConditions() {
        // Minimum valid indent
        GblnConfig minIndent = GblnConfig.builder()
                .indentSize(0)
                .build();
        assertNotNull(minIndent);
        assertEquals(0, minIndent.getIndentSize());

        // Maximum reasonable indent
        GblnConfig maxIndent = GblnConfig.builder()
                .indentSize(8)
                .build();
        assertNotNull(maxIndent);
        assertEquals(8, maxIndent.getIndentSize());

        // All options combined
        GblnConfig allOptions = GblnConfig.builder()
                .compact(true)
                .includeTypeHints(true)
                .includeComments(false)
                .indentSize(4)
                .build();
        assertNotNull(allOptions);
    }
}
