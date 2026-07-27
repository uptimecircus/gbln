// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln.exception;

/**
 * Base exception for all GBLN errors.
 */
public class GblnException extends Exception {

    /**
     * Create exception with message.
     *
     * @param message Error message
     */
    public GblnException(String message) {
        super(message);
    }

    /**
     * Create exception with message and cause.
     *
     * @param message Error message
     * @param cause Underlying cause
     */
    public GblnException(String message, Throwable cause) {
        super(message, cause);
    }
}
