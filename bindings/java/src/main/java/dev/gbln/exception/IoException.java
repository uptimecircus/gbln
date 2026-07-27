// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln.exception;

/**
 * Thrown when GBLN I/O operations fail.
 */
public final class IoException extends GblnException {

    /**
     * Create I/O exception with message.
     *
     * @param message Error message
     */
    public IoException(String message) {
        super(message);
    }

    /**
     * Create I/O exception with message and cause.
     *
     * @param message Error message
     * @param cause Underlying cause
     */
    public IoException(String message, Throwable cause) {
        super(message, cause);
    }
}
