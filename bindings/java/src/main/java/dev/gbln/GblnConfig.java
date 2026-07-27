// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln;

/**
 * Configuration for GBLN I/O operations.
 *
 * Immutable configuration object built via Builder pattern.
 * Controls serialisation format and compression options.
 */
public final class GblnConfig {

    private final boolean miniMode;
    private final boolean compress;
    private final int compressionLevel;
    private final int indent;
    private final boolean stripComments;

    private GblnConfig(Builder builder) {
        this.miniMode = builder.miniMode;
        this.compress = builder.compress;
        this.compressionLevel = builder.compressionLevel;
        this.indent = builder.indent;
        this.stripComments = builder.stripComments;
    }

    /**
     * Get MINI mode setting.
     *
     * @return true if MINI mode enabled (compact, no whitespace)
     */
    public boolean isMiniMode() {
        return miniMode;
    }

    /**
     * Get compression setting.
     *
     * @return true if XZ compression enabled
     */
    public boolean isCompress() {
        return compress;
    }

    /**
     * Get compression level.
     *
     * @return Compression level (0-9, where 9 is highest)
     */
    public int getCompressionLevel() {
        return compressionLevel;
    }

    /**
     * Get indentation size.
     *
     * @return Number of spaces for indentation
     */
    public int getIndent() {
        return indent;
    }

    /**
     * Get strip comments setting.
     *
     * @return true if comments should be stripped
     */
    public boolean isStripComments() {
        return stripComments;
    }

    /**
     * Get default configuration.
     *
     * Defaults:
     * - MINI mode: enabled
     * - Compression: enabled
     * - Compression level: 6
     * - Indent: 2 spaces
     * - Strip comments: enabled
     *
     * @return Default GBLN configuration
     */
    public static GblnConfig getDefault() {
        return new Builder().build();
    }

    /**
     * Create new builder.
     *
     * @return New builder with default values
     */
    public static Builder builder() {
        return new Builder();
    }

    @Override
    public String toString() {
        return "GblnConfig{" +
                "miniMode=" + miniMode +
                ", compress=" + compress +
                ", compressionLevel=" + compressionLevel +
                ", indent=" + indent +
                ", stripComments=" + stripComments +
                '}';
    }

    /**
     * Builder for GblnConfig.
     *
     * Provides fluent API for configuration construction.
     */
    public static final class Builder {
        private boolean miniMode = true;
        private boolean compress = true;
        private int compressionLevel = 6;
        private int indent = 2;
        private boolean stripComments = true;

        /**
         * Set MINI mode.
         *
         * @param miniMode true for compact output, false for pretty-printed
         * @return this builder
         */
        public Builder miniMode(boolean miniMode) {
            this.miniMode = miniMode;
            return this;
        }

        /**
         * Set compression.
         *
         * @param compress true to enable XZ compression
         * @return this builder
         */
        public Builder compress(boolean compress) {
            this.compress = compress;
            return this;
        }

        /**
         * Set compression level.
         *
         * @param level Compression level (0-9)
         * @return this builder
         * @throws IllegalArgumentException if level not in range 0-9
         */
        public Builder compressionLevel(int level) {
            if (level < 0 || level > 9) {
                throw new IllegalArgumentException(
                        "Compression level must be 0-9, got: " + level
                );
            }
            this.compressionLevel = level;
            return this;
        }

        /**
         * Set indentation.
         *
         * @param indent Number of spaces (must be >= 0)
         * @return this builder
         * @throws IllegalArgumentException if indent is negative
         */
        public Builder indent(int indent) {
            if (indent < 0) {
                throw new IllegalArgumentException(
                        "Indent must be >= 0, got: " + indent
                );
            }
            this.indent = indent;
            return this;
        }

        /**
         * Set strip comments.
         *
         * @param stripComments true to strip comments from output
         * @return this builder
         */
        public Builder stripComments(boolean stripComments) {
            this.stripComments = stripComments;
            return this;
        }

        /**
         * Build immutable configuration.
         *
         * @return New GblnConfig instance
         */
        public GblnConfig build() {
            return new GblnConfig(this);
        }
    }
}
