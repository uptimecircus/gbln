// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

namespace GBLN.Internal;

/// <summary>
/// Managed GBLN value with automatic memory cleanup.
/// Implements IDisposable for using statement pattern.
/// Ensures libgbln memory is properly freed.
/// </summary>
internal sealed class ManagedValue : IDisposable
{
    private IntPtr _pointer;
    private bool _disposed;

    /// <summary>
    /// Initialises a new managed GBLN value.
    /// </summary>
    /// <param name="pointer">Native pointer to GBLN value</param>
    /// <exception cref="ArgumentException">Thrown if pointer is zero</exception>
    public ManagedValue(IntPtr pointer)
    {
        if (pointer == IntPtr.Zero)
        {
            throw new ArgumentException("Pointer cannot be zero", nameof(pointer));
        }

        _pointer = pointer;
        _disposed = false;
    }

    /// <summary>
    /// Get native pointer.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if already disposed</exception>
    public IntPtr Pointer
    {
        get
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ManagedValue));
            }
            return _pointer;
        }
    }

    /// <summary>
    /// Dispose and free native memory.
    /// Safe to call multiple times.
    /// </summary>
    /// <summary>
    /// Hand the native value to a new owner (an object or array that took it
    /// in gbln_object_insert or gbln_array_push); it is no longer freed here.
    /// </summary>
    public IntPtr Release()
    {
        var pointer = Pointer;
        _pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
        return pointer;
    }

    public void Dispose()
    {
        if (!_disposed && _pointer != IntPtr.Zero)
        {
            FfiWrapper.gbln_value_free(_pointer);
            _pointer = IntPtr.Zero;
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Finaliser as fallback if Dispose() not called.
    /// </summary>
    ~ManagedValue()
    {
        if (!_disposed && _pointer != IntPtr.Zero)
        {
            // Note: In finaliser, only free native memory
            // Do NOT call other managed objects
            FfiWrapper.gbln_value_free(_pointer);
            _pointer = IntPtr.Zero;
        }
    }
}
