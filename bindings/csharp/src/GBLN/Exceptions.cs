// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

namespace GBLN;

/// <summary>
/// Base exception for all GBLN errors.
/// </summary>
public class GblnException : Exception
{
    /// <summary>
    /// Initialises a new instance of the <see cref="GblnException"/> class.
    /// </summary>
    public GblnException(string message) : base(message) { }

    /// <summary>
    /// Initialises a new instance of the <see cref="GblnException"/> class with an inner exception.
    /// </summary>
    public GblnException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when GBLN parsing fails.
/// </summary>
public sealed class ParseException : GblnException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ParseException"/> class.
    /// </summary>
    public ParseException(string message) : base(message) { }

    /// <summary>
    /// Initialises a new instance of the <see cref="ParseException"/> class with an inner exception.
    /// </summary>
    public ParseException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when GBLN validation fails (type mismatch, out of range, etc.).
/// </summary>
public sealed class ValidationException : GblnException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ValidationException"/> class.
    /// </summary>
    public ValidationException(string message) : base(message) { }

    /// <summary>
    /// Initialises a new instance of the <see cref="ValidationException"/> class with an inner exception.
    /// </summary>
    public ValidationException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when I/O operations fail (file not found, permission denied, etc.).
/// </summary>
public sealed class IoException : GblnException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="IoException"/> class.
    /// </summary>
    public IoException(string message) : base(message) { }

    /// <summary>
    /// Initialises a new instance of the <see cref="IoException"/> class with an inner exception.
    /// </summary>
    public IoException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when serialisation fails (unsupported type, conversion error, etc.).
/// </summary>
public sealed class SerialiseException : GblnException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="SerialiseException"/> class.
    /// </summary>
    public SerialiseException(string message) : base(message) { }

    /// <summary>
    /// Initialises a new instance of the <see cref="SerialiseException"/> class with an inner exception.
    /// </summary>
    public SerialiseException(string message, Exception inner) : base(message, inner) { }
}
