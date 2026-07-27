// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln.exception;

/**
 * Thrown when GBLN serialisation fails.
 */
public final class SerialiseException extends GblnException {

    /**
     * Create serialise exception with message.
     *
     * @param message Error message
     */
    public SerialiseException(String message) {
        super(message);
    }

    /**
     * Create serialise exception with message and cause.
     *
     * @param message Error message
     * @param cause Underlying cause
     */
    public SerialiseException(String message, Throwable cause) {
        super(message, cause);
    }
}
