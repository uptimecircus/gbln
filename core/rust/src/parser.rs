// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

//! GBLN Parser
//!
//! Recursive descent over the lexer's tokens. A document is a sequence of
//! named records, one key scope; each object is a scope of its own.

use crate::error::{Error, ErrorKind};
use crate::lexer::{Lexer, Token};
use crate::types::TypeHint;
use crate::value::Value;
use std::collections::HashMap;

/// Objects, arrays and typed arrays nested deeper than this are refused
pub const MAX_NESTING: usize = 128;

/// Parser for GBLN format using recursive descent
pub struct Parser<'a> {
    lexer: Lexer<'a>,
    current_token: Token,
    depth: usize,
}

impl<'a> Parser<'a> {
    /// Create a new parser from input string
    pub fn new(input: &'a str) -> Result<Self, Error> {
        if input.starts_with('\u{feff}') {
            return Err(Error::new(
                ErrorKind::InvalidEncoding,
                1,
                1,
                "Byte order mark: GBLN is UTF-8 without a BOM".to_string(),
            ));
        }
        let mut lexer = Lexer::new(input);
        let current_token = lexer.next_token()?;
        Ok(Parser {
            lexer,
            current_token,
            depth: 0,
        })
    }

    /// Parse the entire document: named records, or one value without a name
    pub fn parse(&mut self) -> Result<Value, Error> {
        let value = match self.current_token {
            Token::Key(_) | Token::Eof => Value::Object(self.parse_records()?),
            _ => self.parse_item()?,
        };

        if !matches!(self.current_token, Token::Eof) {
            return Err(self.error_at_token(
                ErrorKind::UnexpectedToken,
                format!("Unexpected token after value: {:?}", self.current_token),
            ));
        }
        Ok(value)
    }

    /// Parse named records until `}` or the end of input, as one key scope
    fn parse_records(&mut self) -> Result<HashMap<String, Value>, Error> {
        let mut fields = HashMap::new();

        while !matches!(self.current_token, Token::RBrace | Token::Eof) {
            let (line, column) = (self.lexer.token_line(), self.lexer.token_column());
            let (key, value) = self.parse_record()?;

            if fields.contains_key(&key) {
                return Err(Error::new(
                    ErrorKind::DuplicateKey,
                    line,
                    column,
                    format!("Duplicate key: {}", key),
                ));
            }
            fields.insert(key, value);
        }
        Ok(fields)
    }

    /// Parse one named record: key(value), key<type>(value), key{...},
    /// key[...] or key<type>[...]
    fn parse_record(&mut self) -> Result<(String, Value), Error> {
        let key = match &self.current_token {
            Token::Key(k) if is_identifier(k) => k.clone(),
            Token::Key(k) => {
                return Err(
                    self.error_at_token(ErrorKind::InvalidSyntax, format!("Invalid key: '{}'", k))
                )
            }
            other => {
                return Err(self.error_at_token(
                    ErrorKind::UnexpectedToken,
                    format!("Expected a key, found {:?}", other),
                ))
            }
        };
        self.advance()?;

        let value = match &self.current_token {
            Token::LParen => self.parse_untyped_value()?,
            Token::LBrace => self.parse_object()?,
            Token::LBracket => self.parse_array()?,
            Token::LAngle => self.parse_typed()?,
            other => {
                return Err(self.error_at_token(
                    ErrorKind::UnexpectedToken,
                    format!(
                        "Expected '(', '<', '{{' or '[' after key, found {:?}",
                        other
                    ),
                ))
            }
        };
        Ok((key, value))
    }

    /// Parse one item without a name: <type>(value), <type>[...], {...},
    /// [...] or a bare word
    fn parse_item(&mut self) -> Result<Value, Error> {
        match &self.current_token {
            Token::LAngle => self.parse_typed(),
            Token::LBrace => self.parse_object(),
            Token::LBracket => self.parse_array(),
            Token::Key(word) => {
                let word = word.clone();
                self.advance()?;
                Ok(infer_value(&word))
            }
            other => Err(self.error_at_token(
                ErrorKind::UnexpectedToken,
                format!("Expected a value, found {:?}", other),
            )),
        }
    }

    /// Parse a type hint and what it types: (value) or [items]
    fn parse_typed(&mut self) -> Result<Value, Error> {
        let type_hint = self.parse_type_hint()?;
        match self.current_token {
            Token::LParen => self.parse_typed_value(&type_hint),
            Token::LBracket => self.parse_typed_array(&type_hint),
            _ => Err(self.error_at_token(
                ErrorKind::UnexpectedToken,
                "Expected '(' or '[' after type hint".to_string(),
            )),
        }
    }

    /// Parse type hint: <type>
    fn parse_type_hint(&mut self) -> Result<TypeHint, Error> {
        self.expect(Token::LAngle)?;
        let (line, column) = (self.lexer.token_line(), self.lexer.token_column());

        let type_str = match &self.current_token {
            Token::Key(t) | Token::Type(t) => t.clone(),
            _ => {
                return Err(self
                    .error_at_token(ErrorKind::InvalidTypeHint, "Expected type hint".to_string()))
            }
        };
        self.advance()?;
        self.expect(Token::RAngle)?;

        TypeHint::from_str(&type_str)
            .map_err(|e| Error::new(ErrorKind::InvalidTypeHint, line, column, e))
    }

    /// Parse (value) against a type hint. Errors stand at the first
    /// character of the content.
    fn parse_typed_value(&mut self, type_hint: &TypeHint) -> Result<Value, Error> {
        let (line, column) = (self.lexer.current_line(), self.lexer.current_column());
        let content = self.read_value_content()?;
        type_hint
            .parse_value(&content)
            .map_err(|(kind, message)| Error::new(kind, line, column, message))
    }

    /// Parse (value) without a hint, inferring its type
    fn parse_untyped_value(&mut self) -> Result<Value, Error> {
        let content = self.read_value_content()?;
        Ok(infer_value(&content))
    }

    /// Read raw content after the current `(` token up to its `)`
    fn read_value_content(&mut self) -> Result<String, Error> {
        let content = self.lexer.read_parenthesized_content()?;
        self.current_token = self.lexer.next_token()?;
        Ok(content)
    }

    /// Parse object: {...}
    fn parse_object(&mut self) -> Result<Value, Error> {
        self.enter_nesting()?;
        self.expect(Token::LBrace)?;
        let fields = self.parse_records()?;
        self.expect(Token::RBrace)?;
        self.depth -= 1;
        Ok(Value::Object(fields))
    }

    /// Parse mixed or object array: [...]
    fn parse_array(&mut self) -> Result<Value, Error> {
        self.enter_nesting()?;
        self.expect(Token::LBracket)?;

        let mut items = Vec::new();
        while !matches!(self.current_token, Token::RBracket | Token::Eof) {
            items.push(self.parse_item()?);
        }

        self.expect(Token::RBracket)?;
        self.depth -= 1;
        Ok(Value::Array(items))
    }

    /// Parse typed array: [item item ...], the lexer standing after `[`.
    /// Item errors stand at the item.
    fn parse_typed_array(&mut self, type_hint: &TypeHint) -> Result<Value, Error> {
        self.enter_nesting()?;

        let mut items = Vec::new();
        while let Some(item) = self.lexer.read_typed_array_item()? {
            let (line, column) = (self.lexer.token_line(), self.lexer.token_column());
            let value = type_hint
                .parse_value(&item)
                .map_err(|(kind, message)| Error::new(kind, line, column, message))?;
            items.push(value);
        }

        self.current_token = self.lexer.next_token()?;
        self.depth -= 1;
        Ok(Value::Array(items))
    }

    /// Count one more level of nesting, refusing more than MAX_NESTING
    fn enter_nesting(&mut self) -> Result<(), Error> {
        self.depth += 1;
        if self.depth > MAX_NESTING {
            return Err(self.error_at_token(
                ErrorKind::NestingTooDeep,
                format!("Nesting too deep: more than {} levels", MAX_NESTING),
            ));
        }
        Ok(())
    }

    /// Advance to next token
    fn advance(&mut self) -> Result<(), Error> {
        self.current_token = self.lexer.next_token()?;
        Ok(())
    }

    /// Expect a specific token and advance
    fn expect(&mut self, expected: Token) -> Result<(), Error> {
        if std::mem::discriminant(&self.current_token) != std::mem::discriminant(&expected) {
            let kind = if matches!(self.current_token, Token::Eof) {
                ErrorKind::UnexpectedEof
            } else {
                ErrorKind::UnexpectedToken
            };
            return Err(self.error_at_token(
                kind,
                format!("Expected {:?}, found {:?}", expected, self.current_token),
            ));
        }
        self.advance()
    }

    /// An error placed at the start of the current token
    fn error_at_token(&self, kind: ErrorKind, message: String) -> Error {
        Error::new(
            kind,
            self.lexer.token_line(),
            self.lexer.token_column(),
            message,
        )
    }
}

/// An identifier: a letter or `_`, then letters, digits or `_`
fn is_identifier(s: &str) -> bool {
    let mut chars = s.chars();
    matches!(chars.next(), Some(c) if c.is_ascii_alphabetic() || c == '_')
        && chars.all(|c| c.is_ascii_alphanumeric() || c == '_')
}

/// Infer the type of content written without a hint: empty or `null` is
/// null, `t`/`true`/`f`/`false` a boolean, an integer i64, a float f64,
/// anything else a string without a bound.
fn infer_value(content: &str) -> Value {
    match content {
        "" | "null" => Value::Null,
        "t" | "true" => Value::Bool(true),
        "f" | "false" => Value::Bool(false),
        _ => content
            .parse::<i64>()
            .map(Value::I64)
            .or_else(|_| content.parse::<f64>().map(Value::F64))
            .unwrap_or_else(|_| Value::Str(content.to_string())),
    }
}

/// Public parse function
pub fn parse(input: &str) -> Result<Value, Error> {
    let mut parser = Parser::new(input)?;
    parser.parse()
}
