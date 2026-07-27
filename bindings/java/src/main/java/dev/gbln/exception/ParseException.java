// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln.exception;

/**
 * Thrown when GBLN parsing fails.
 */
public final class ParseException extends GblnException {

    /**
     * Create parse exception with message.
     *
     * @param message Error message
     */
    public ParseException(String message) {
        super(message);
    }

    /**
     * Create parse exception with message and cause.
     *
     * @param message Error message
     * @param cause Underlying cause
     */
    public ParseException(String message, Throwable cause) {
        super(message, cause);
    }
}
