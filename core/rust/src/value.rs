// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

//! GBLN Value Representation
//!
//! The in-memory form of parsed GBLN data. It keeps what the document
//! declared: each typed value its hint, each string its bound, each typed
//! array its element hint, each untyped value its text as written, and each
//! object its key order. Writing it back gives the same declarations.

use crate::fields::Fields;
use crate::types::TypeHint;
use std::borrow::Cow;

/// A GBLN value
#[derive(Debug, Clone, PartialEq)]
pub enum Value {
    // Signed integers
    I8(i8),
    I16(i16),
    I32(i32),
    I64(i64),

    // Unsigned integers
    U8(u8),
    U16(u16),
    U32(u32),
    U64(u64),

    // Floats
    F32(f32),
    F64(f64),

    /// String and its declared maximum in characters (`s<n>`)
    Str(String, usize),

    // Boolean
    Bool(bool),

    // Null
    Null,

    /// Content written without a type hint, kept as written;
    /// `inferred()` gives its type
    Untyped(String),

    /// Object, keys in document order
    Object(Fields),

    /// Mixed or object array
    Array(Vec<Value>),

    /// Typed array: one hint, every item of that type
    TypedArray(TypeHint, Vec<Value>),
}

impl Value {
    /// The value an untyped value stands for, by the fixed order of the
    /// specification: empty or `null` is null; `t`, `f`, `true`, `false` a
    /// boolean; a decimal integer that fits i64 an i64; a float f64; any
    /// other text stays untyped, a string without a bound. Every other value
    /// is lent as it is.
    pub fn inferred(&self) -> Cow<'_, Value> {
        let Value::Untyped(text) = self else {
            return Cow::Borrowed(self);
        };
        match text.as_str() {
            "" | "null" => Cow::Owned(Value::Null),
            "t" | "true" => Cow::Owned(Value::Bool(true)),
            "f" | "false" => Cow::Owned(Value::Bool(false)),
            _ => TypeHint::I64
                .parse_value(text)
                .or_else(|_| TypeHint::F64.parse_value(text))
                .map_or(Cow::Borrowed(self), Cow::Owned),
        }
    }

    pub fn is_i8(&self) -> bool {
        matches!(self, Value::I8(_))
    }

    pub fn is_u32(&self) -> bool {
        matches!(self, Value::U32(_))
    }

    /// A string, typed or untyped text
    pub fn is_string(&self) -> bool {
        matches!(*self.inferred(), Value::Str(..) | Value::Untyped(_))
    }

    pub fn is_bool(&self) -> bool {
        matches!(*self.inferred(), Value::Bool(_))
    }

    pub fn is_object(&self) -> bool {
        matches!(self, Value::Object(_))
    }

    /// A mixed, object or typed array
    pub fn is_array(&self) -> bool {
        matches!(self, Value::Array(_) | Value::TypedArray(..))
    }

    pub fn as_u32(&self) -> Option<u32> {
        if let Value::U32(n) = self {
            Some(*n)
        } else {
            None
        }
    }

    pub fn as_i32(&self) -> Option<i32> {
        if let Value::I32(n) = self {
            Some(*n)
        } else {
            None
        }
    }

    /// The text of a string; an untyped value gives its text as written
    pub fn as_str(&self) -> Option<&str> {
        match self {
            Value::Str(s, _) | Value::Untyped(s) => Some(s),
            _ => None,
        }
    }

    pub fn as_bool(&self) -> Option<bool> {
        match *self.inferred() {
            Value::Bool(b) => Some(b),
            _ => None,
        }
    }

    pub fn as_object(&self) -> Option<&Fields> {
        if let Value::Object(fields) = self {
            Some(fields)
        } else {
            None
        }
    }

    /// The items of a mixed, object or typed array
    pub fn as_array(&self) -> Option<&Vec<Value>> {
        match self {
            Value::Array(items) | Value::TypedArray(_, items) => Some(items),
            _ => None,
        }
    }
}

// Index access for objects (syntactic sugar)
impl std::ops::Index<&str> for Value {
    type Output = Value;

    fn index(&self, key: &str) -> &Self::Output {
        match self {
            Value::Object(fields) => fields.get(key).unwrap_or(&Value::Null),
            _ => &Value::Null,
        }
    }
}
