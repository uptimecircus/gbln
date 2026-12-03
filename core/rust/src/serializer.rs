// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

//! GBLN Serializer
//!
//! Writes a Value back as GBLN. An object is written as a document, a
//! sequence of named records; any other value as a fragment. Declared hints,
//! string bounds, untyped text and key order are written as they are held.
//! A value that would not read back as itself is refused, never distorted.

use crate::error::{Error, ErrorKind};
use crate::fields::Fields;
use crate::parser::{is_identifier, MAX_NESTING};
use crate::types::TypeHint;
use crate::value::Value;

/// Write a Value as MINI GBLN: no layout whitespace
pub fn to_string(value: &Value) -> Result<String, Error> {
    Writer::new(false).document(value)
}

/// Write a Value with one record or item per line, indented by two spaces
pub fn to_string_pretty(value: &Value) -> Result<String, Error> {
    Writer::new(true).document(value)
}

struct Writer {
    out: String,
    pretty: bool,
    depth: usize,
}

impl Writer {
    fn new(pretty: bool) -> Self {
        Self {
            out: String::new(),
            pretty,
            depth: 0,
        }
    }

    fn document(mut self, value: &Value) -> Result<String, Error> {
        match value {
            Value::Object(fields) => self.records(fields)?,
            Value::Untyped(_) => {
                return Err(refusal(
                    ErrorKind::TypeMismatch,
                    "an untyped value alone is no document",
                ))
            }
            other => self.item(other)?,
        }
        Ok(self.out)
    }

    /// Named records, one key scope
    fn records(&mut self, fields: &Fields) -> Result<(), Error> {
        for (i, (key, value)) in fields.iter().enumerate() {
            if !is_identifier(key) {
                return Err(refusal(
                    ErrorKind::InvalidSyntax,
                    &format!("'{}' is no identifier", key),
                ));
            }
            if self.pretty && (i > 0 || self.depth > 0) {
                self.line_break();
            }
            self.out.push_str(key);
            match value {
                Value::Untyped(text) => {
                    self.out.push('(');
                    self.out.push_str(&escape_text(text));
                    self.out.push(')');
                }
                other => self.item(other)?,
            }
        }
        Ok(())
    }

    /// A value without a name: typed value, object, array, typed array, or a
    /// bare word for an untyped value
    fn item(&mut self, value: &Value) -> Result<(), Error> {
        match value {
            Value::Object(fields) => self.nested('{', '}', true, |w| w.records(fields)),
            Value::Array(items) => self.nested('[', ']', true, |w| w.mixed_items(items)),
            Value::TypedArray(hint, items) => {
                self.out.push_str(&format!("<{}>", hint.as_str()));
                self.nested('[', ']', false, |w| w.typed_items(hint, items))
            }
            Value::Untyped(text) => {
                self.out.push_str(&bare_word(text)?);
                Ok(())
            }
            scalar => {
                let (hint, text) = scalar_parts(scalar)?;
                self.out.push_str(&format!("<{}>({})", hint.as_str(), text));
                Ok(())
            }
        }
    }

    /// Items of a mixed array. Only whitespace or `]` ends a bare word, so a
    /// bare word followed by another item is followed by one space.
    fn mixed_items(&mut self, items: &[Value]) -> Result<(), Error> {
        for (i, item) in items.iter().enumerate() {
            if self.pretty {
                self.line_break();
            } else if i > 0 && matches!(items[i - 1], Value::Untyped(_)) {
                self.out.push(' ');
            }
            self.item(item)?;
        }
        Ok(())
    }

    /// Items of a typed array, separated by exactly one space
    fn typed_items(&mut self, hint: &TypeHint, items: &[Value]) -> Result<(), Error> {
        for (i, item) in items.iter().enumerate() {
            let (item_hint, text) = scalar_parts(item)?;
            if &item_hint != hint {
                return Err(refusal(
                    ErrorKind::TypeMismatch,
                    &format!(
                        "an item of {} in a typed array of {}",
                        item_hint.as_str(),
                        hint.as_str()
                    ),
                ));
            }
            if i > 0 {
                self.out.push(' ');
            }
            let text = match item {
                Value::Str(s, _) => item_word(s)?,
                Value::Null => "n".to_string(),
                _ => text,
            };
            self.out.push_str(&text);
        }
        Ok(())
    }

    /// Write an object or array between its delimiters, one level deeper;
    /// pretty output closes a non-empty multi-line body on its own line
    fn nested<F>(&mut self, open: char, close: char, multiline: bool, body: F) -> Result<(), Error>
    where
        F: FnOnce(&mut Self) -> Result<(), Error>,
    {
        if self.depth == MAX_NESTING {
            return Err(refusal(ErrorKind::NestingTooDeep, "more than 128 levels"));
        }
        self.out.push(open);
        self.depth += 1;
        let before = self.out.len();
        body(self)?;
        self.depth -= 1;
        if self.pretty && multiline && self.out.len() > before {
            self.line_break();
        }
        self.out.push(close);
        Ok(())
    }

    fn line_break(&mut self) {
        self.out.push('\n');
        self.out.push_str(&"  ".repeat(self.depth));
    }
}

/// The hint and the content text of a typed scalar
fn scalar_parts(value: &Value) -> Result<(TypeHint, String), Error> {
    Ok(match value {
        Value::I8(n) => (TypeHint::I8, n.to_string()),
        Value::I16(n) => (TypeHint::I16, n.to_string()),
        Value::I32(n) => (TypeHint::I32, n.to_string()),
        Value::I64(n) => (TypeHint::I64, n.to_string()),
        Value::U8(n) => (TypeHint::U8, n.to_string()),
        Value::U16(n) => (TypeHint::U16, n.to_string()),
        Value::U32(n) => (TypeHint::U32, n.to_string()),
        Value::U64(n) => (TypeHint::U64, n.to_string()),
        Value::F32(n) => (TypeHint::F32, float_text(f64::from(*n), format!("{:?}", n))),
        Value::F64(n) => (TypeHint::F64, float_text(*n, format!("{:?}", n))),
        Value::Str(s, max) => {
            let count = s.chars().count();
            if *max == 0 || count > *max {
                return Err(refusal(
                    ErrorKind::StringTooLong,
                    &format!("{} characters do not fit s{}", count, max),
                ));
            }
            (TypeHint::Str(*max), escape_text(s))
        }
        Value::Bool(b) => (TypeHint::Bool, if *b { "t" } else { "f" }.to_string()),
        Value::Null => (TypeHint::Null, String::new()),
        _ => return Err(refusal(ErrorKind::TypeMismatch, "not a typed single value")),
    })
}

/// Text as an item of a typed array: escaped, and refused where it is
/// empty, starts with `:|`, or holds a space or `]` that no backslash pairs
/// with, since it would then read back otherwise
fn item_word(text: &str) -> Result<String, Error> {
    let refused = || {
        refusal(
            ErrorKind::TypeMismatch,
            &format!("'{}' cannot stand as an item", text),
        )
    };
    if text.is_empty() || text.starts_with(":|") {
        return Err(refused());
    }
    escape_chars(text, |c| c == ' ' || c == ']').ok_or_else(refused)
}

/// Text as a bare word in a mixed array: an item word that also starts
/// with no structure character
fn bare_word(text: &str) -> Result<String, Error> {
    if text.starts_with(['<', '>', '{', '}', '[', ']', '(', ')']) {
        return Err(refusal(
            ErrorKind::TypeMismatch,
            &format!("'{}' cannot stand as a bare word", text),
        ));
    }
    item_word(text)
}

/// Escape text for value content
fn escape_text(s: &str) -> String {
    escape_chars(s, |_| false).unwrap_or_default()
}

/// Escape `(`, `)`, LF, CR and tab. A backslash that forms an unknown
/// escape with the next character is written as it stands, so the pair
/// reads back as written, unless that character is LF, CR or tab, which
/// are always escaped; every other backslash is written as `\\`.
/// Returns None if a character the caller refuses stands unpaired.
fn escape_chars(s: &str, refuse: impl Fn(char) -> bool) -> Option<String> {
    let mut out = String::with_capacity(s.len());
    let mut chars = s.chars().peekable();
    while let Some(ch) = chars.next() {
        match ch {
            '\\' => match chars.peek() {
                Some(&next)
                    if !matches!(
                        next,
                        '\\' | '(' | ')' | 'n' | 'r' | 't' | '\n' | '\r' | '\t'
                    ) =>
                {
                    out.push('\\');
                    out.push(next);
                    chars.next();
                }
                _ => out.push_str("\\\\"),
            },
            '(' => out.push_str("\\("),
            ')' => out.push_str("\\)"),
            '\n' => out.push_str("\\n"),
            '\r' => out.push_str("\\r"),
            '\t' => out.push_str("\\t"),
            c if refuse(c) => return None,
            c => out.push(c),
        }
    }
    Some(out)
}

/// `nan`, `inf`, `-inf`, or the shortest text that reads back the same
fn float_text(n: f64, shortest: String) -> String {
    if n.is_nan() {
        "nan".to_string()
    } else if n.is_infinite() {
        if n > 0.0 { "inf" } else { "-inf" }.to_string()
    } else {
        shortest
    }
}

/// A writer error: a value handed in has no line or column
fn refusal(kind: ErrorKind, message: &str) -> Error {
    Error::new(kind, 0, 0, format!("Cannot write: {}", message))
}
