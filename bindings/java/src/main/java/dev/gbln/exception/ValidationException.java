// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln.exception;

/**
 * Thrown when GBLN validation fails.
 */
public final class ValidationException extends GblnException {

    /**
     * Create validation exception with message.
     *
     * @param message Error message
     */
    public ValidationException(String message) {
        super(message);
    }

    /**
     * Create validation exception with message and cause.
     *
     * @param message Error message
     * @param cause Underlying cause
     */
    public ValidationException(String message, Throwable cause) {
        super(message, cause);
    }
}
