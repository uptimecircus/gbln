// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

package dev.gbln.internal;

import com.sun.jna.Pointer;
import dev.gbln.GblnLibrary;

/**
 * Managed GBLN value with automatic memory cleanup.
 *
 * Implements AutoCloseable for try-with-resources pattern.
 * Ensures native memory is freed when no longer needed.
 *
 * Internal use only.
 */
public final class ManagedValue implements AutoCloseable {

    private Pointer pointer;
    private boolean closed;

    /**
     * Create managed value from native pointer.
     *
     * @param pointer Native pointer (must not be null)
     * @throws IllegalArgumentException if pointer is null
     */
    public ManagedValue(Pointer pointer) {
        if (pointer == null) {
            throw new IllegalArgumentException("Pointer cannot be null");
        }
        this.pointer = pointer;
        this.closed = false;
    }

    /**
     * Get native pointer.
     *
     * @return Native pointer
     * @throws IllegalStateException if value has been closed
     */
    public Pointer getPointer() {
        if (closed) {
            throw new IllegalStateException("Value has been closed");
        }
        return pointer;
    }

    /**
     * Check if value has been closed.
     *
     * @return true if closed
     */
    public boolean isClosed() {
        return closed;
    }

    /**
     * Close and free native memory.
     *
     * Safe to call multiple times.
     */
    @Override
    public void close() {
        if (!closed && pointer != null) {
            GblnLibrary.INSTANCE.gbln_value_free(pointer);
            pointer = null;
            closed = true;
        }
    }

    /**
     * Finaliser fallback for cleanup.
     *
     * Called by GC if close() wasn't called explicitly.
     * Always prefer explicit close() via try-with-resources.
     */
    @Override
    protected void finalize() throws Throwable {
        try {
            close();
        } finally {
            super.finalize();
        }
    }

    @Override
    public String toString() {
        return "ManagedValue{closed=" + closed + ", pointer=" + pointer + "}";
    }
}
