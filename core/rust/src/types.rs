// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

//! GBLN Type System
//!
//! Defines all type hints and their validation bounds.

use crate::error::ErrorKind;
use crate::value::Value;

/// Type hint for GBLN values
#[derive(Debug, Clone, PartialEq, Eq)]
pub enum TypeHint {
    // Signed integers
    I8,
    I16,
    I32,
    I64,

    // Unsigned integers
    U8,
    U16,
    U32,
    U64,

    // Floats
    F32,
    F64,

    // String with max character count
    Str(usize),

    // Boolean
    Bool,

    // Null
    Null,
}

impl TypeHint {
    /// Parse type hint from string (e.g., "u32", "s64", "b")
    pub fn from_str(s: &str) -> Result<Self, String> {
        match s {
            "i8" => Ok(TypeHint::I8),
            "i16" => Ok(TypeHint::I16),
            "i32" => Ok(TypeHint::I32),
            "i64" => Ok(TypeHint::I64),
            "u8" => Ok(TypeHint::U8),
            "u16" => Ok(TypeHint::U16),
            "u32" => Ok(TypeHint::U32),
            "u64" => Ok(TypeHint::U64),
            "f32" => Ok(TypeHint::F32),
            "f64" => Ok(TypeHint::F64),
            "b" => Ok(TypeHint::Bool),
            "n" => Ok(TypeHint::Null),
            _ if s.starts_with('s') => {
                let digits = &s[1..];
                let len = if !digits.is_empty() && digits.bytes().all(|b| b.is_ascii_digit()) {
                    digits.parse::<usize>().ok()
                } else {
                    None
                };
                match len {
                    Some(n) if n > 0 => Ok(TypeHint::Str(n)),
                    _ => Err(format!("Invalid string type: {}", s)),
                }
            }
            _ => Err(format!("Unknown type hint: {}", s)),
        }
    }

    /// Get type name as string
    pub fn as_str(&self) -> String {
        match self {
            TypeHint::I8 => "i8".to_string(),
            TypeHint::I16 => "i16".to_string(),
            TypeHint::I32 => "i32".to_string(),
            TypeHint::I64 => "i64".to_string(),
            TypeHint::U8 => "u8".to_string(),
            TypeHint::U16 => "u16".to_string(),
            TypeHint::U32 => "u32".to_string(),
            TypeHint::U64 => "u64".to_string(),
            TypeHint::F32 => "f32".to_string(),
            TypeHint::F64 => "f64".to_string(),
            TypeHint::Str(n) => format!("s{}", n),
            TypeHint::Bool => "b".to_string(),
            TypeHint::Null => "n".to_string(),
        }
    }

    /// Parse value content according to the type hint, with validation.
    /// The error carries the category of the specification.
    pub fn parse_value(&self, s: &str) -> Result<Value, (ErrorKind, String)> {
        match self {
            TypeHint::I8 => parse_integer(s, "i8").map(Value::I8),
            TypeHint::I16 => parse_integer(s, "i16").map(Value::I16),
            TypeHint::I32 => parse_integer(s, "i32").map(Value::I32),
            TypeHint::I64 => parse_integer(s, "i64").map(Value::I64),
            TypeHint::U8 => parse_integer(s, "u8").map(Value::U8),
            TypeHint::U16 => parse_integer(s, "u16").map(Value::U16),
            TypeHint::U32 => parse_integer(s, "u32").map(Value::U32),
            TypeHint::U64 => parse_integer(s, "u64").map(Value::U64),
            TypeHint::F32 => parse_float(s, "f32").map(Value::F32),
            TypeHint::F64 => parse_float(s, "f64").map(Value::F64),
            TypeHint::Str(max_len) => {
                let char_count = s.chars().count();
                if char_count > *max_len {
                    return Err((
                        ErrorKind::StringTooLong,
                        format!(
                            "String too long: {} characters (max {})",
                            char_count, max_len
                        ),
                    ));
                }
                Ok(Value::Str(s.to_string(), *max_len))
            }
            TypeHint::Bool => match trim_whitespace(s).to_ascii_lowercase().as_str() {
                "t" | "true" | "1" => Ok(Value::Bool(true)),
                "f" | "false" | "0" => Ok(Value::Bool(false)),
                _ => Err((
                    ErrorKind::TypeMismatch,
                    format!(
                        "Invalid boolean value: '{}' (expected t, f, true, false, 1 or 0)",
                        s
                    ),
                )),
            },
            TypeHint::Null => match trim_whitespace(s).to_ascii_lowercase().as_str() {
                "" | "n" | "null" => Ok(Value::Null),
                _ => Err((
                    ErrorKind::TypeMismatch,
                    format!("Invalid null value: '{}' (expected empty, n or null)", s),
                )),
            },
        }
    }
}

/// Trim the four whitespace characters of the specification, and no others
fn trim_whitespace(s: &str) -> &str {
    s.trim_matches(|c| matches!(c, ' ' | '\t' | '\n' | '\r'))
}

/// A decimal integer: an optional `+` or `-`, then one or more ASCII digits
/// (leading zeros allowed). A well-formed integer outside the type's range
/// is an integer range error; anything else is a type mismatch.
fn parse_integer<T: std::str::FromStr>(s: &str, name: &str) -> Result<T, (ErrorKind, String)> {
    let digits = s.strip_prefix(['+', '-']).unwrap_or(s);
    if digits.is_empty() || !digits.bytes().all(|b| b.is_ascii_digit()) {
        return Err((
            ErrorKind::TypeMismatch,
            format!("Cannot parse '{}' as {}", s, name),
        ));
    }
    let negative_zero = s.starts_with('-') && digits.bytes().all(|b| b == b'0');
    if negative_zero && name.starts_with('u') {
        return Err((
            ErrorKind::IntegerOutOfRange,
            format!("'{}' is negative, {} is unsigned", s, name),
        ));
    }
    s.parse::<T>().map_err(|_| {
        (
            ErrorKind::IntegerOutOfRange,
            format!("'{}' is out of range for {}", s, name),
        )
    })
}

/// A float: an optional sign, ASCII digits with an optional point and at
/// least one digit, an optional exponent; or exactly `inf`, `+inf`, `-inf`
/// or `nan`. The value is rounded to the width of the type under IEEE 754.
fn parse_float<T: std::str::FromStr>(s: &str, name: &str) -> Result<T, (ErrorKind, String)> {
    let mismatch = || {
        (
            ErrorKind::TypeMismatch,
            format!("Cannot parse '{}' as {}", s, name),
        )
    };
    if matches!(s, "inf" | "+inf" | "-inf" | "nan") {
        return s.parse::<T>().map_err(|_| mismatch());
    }
    if !is_decimal_float(s) {
        return Err(mismatch());
    }
    s.parse::<T>().map_err(|_| mismatch())
}

/// Recognise `[+-]? (digits [. digits?] | . digits) ([eE] [+-]? digits)?`
fn is_decimal_float(s: &str) -> bool {
    let s = s.strip_prefix(['+', '-']).unwrap_or(s);
    let (mantissa, exponent) = match s.find(['e', 'E']) {
        Some(i) => (&s[..i], Some(&s[i + 1..])),
        None => (s, None),
    };
    let (whole, fraction) = mantissa.split_once('.').unwrap_or((mantissa, ""));
    let all_digits = |t: &str| t.bytes().all(|b| b.is_ascii_digit());
    let mantissa_ok =
        all_digits(whole) && all_digits(fraction) && !(whole.is_empty() && fraction.is_empty());
    let exponent_ok = match exponent {
        None => true,
        Some(e) => {
            let e = e.strip_prefix(['+', '-']).unwrap_or(e);
            !e.is_empty() && all_digits(e)
        }
    };
    mantissa_ok && exponent_ok
}
