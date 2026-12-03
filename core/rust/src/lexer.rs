// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

//! GBLN Lexer
//!
//! Tokenizes GBLN input into a stream of tokens.

use crate::error::{Error, ErrorKind};

/// A token in the GBLN input stream
#[derive(Debug, Clone, PartialEq)]
pub enum Token {
    /// Object key (e.g., "user", "name", "age")
    Key(String),

    /// Type hint (e.g., "u32", "s64", "b")
    Type(String),

    /// A bare word in a mixed array: an untyped item, escapes decoded
    Word(String),

    /// Left parenthesis (
    LParen,

    /// Right parenthesis )
    RParen,

    /// Left brace {
    LBrace,

    /// Right brace }
    RBrace,

    /// Left bracket [
    LBracket,

    /// Right bracket ]
    RBracket,

    /// Less than < (starts type hint)
    LAngle,

    /// Greater than > (ends type hint)
    RAngle,

    /// End of file
    Eof,
}

/// Lexer for tokenizing GBLN input
pub struct Lexer<'a> {
    chars: std::iter::Peekable<std::str::CharIndices<'a>>,
    position: usize,
    line: usize,
    column: usize,
    after_cr: bool,
    token_line: usize,
    token_column: usize,
    in_mixed_array: bool,
}

impl<'a> Lexer<'a> {
    /// Create a new lexer for the given input
    pub fn new(input: &'a str) -> Self {
        Self {
            chars: input.char_indices().peekable(),
            position: 0,
            line: 1,
            column: 1,
            after_cr: false,
            token_line: 1,
            token_column: 1,
            in_mixed_array: false,
        }
    }

    /// Tell the lexer whether the next tokens stand directly inside a mixed
    /// array, where anything that starts no structure is a bare word
    pub(crate) fn set_in_mixed_array(&mut self, inside: bool) {
        self.in_mixed_array = inside;
    }

    /// Get the next token from the input
    pub fn next_token(&mut self) -> Result<Token, Error> {
        self.skip_whitespace_and_comments();
        self.mark_token_start();

        if self.in_mixed_array && self.peek_char().is_some_and(starts_word) {
            return self.read_word().map(Token::Word);
        }

        match self.peek_char() {
            None => Ok(Token::Eof),
            Some('(') => {
                self.advance();
                Ok(Token::LParen)
            }
            Some(')') => {
                self.advance();
                Ok(Token::RParen)
            }
            Some('{') => {
                self.advance();
                Ok(Token::LBrace)
            }
            Some('}') => {
                self.advance();
                Ok(Token::RBrace)
            }
            Some('[') => {
                self.advance();
                Ok(Token::LBracket)
            }
            Some(']') => {
                self.advance();
                Ok(Token::RBracket)
            }
            Some('<') => {
                self.advance();
                Ok(Token::LAngle)
            }
            Some('>') => {
                self.advance();
                Ok(Token::RAngle)
            }
            Some('-') => {
                // Hyphens can appear in identifiers (rust-fan) or as negative numbers (-42)
                // Since we now allow hyphens in read_identifier(), just treat it like any identifier start
                self.read_identifier()
            }
            Some(ch) if is_identifier_start(ch) || ch.is_ascii_digit() => self.read_identifier(),
            Some(ch) => Err(Error::new(
                ErrorKind::UnexpectedCharacter,
                self.line,
                self.column,
                format!("Unexpected character: '{}'", ch),
            )),
        }
    }

    /// Peek at the current character without consuming it
    fn peek_char(&mut self) -> Option<char> {
        self.chars.peek().map(|(_, ch)| *ch)
    }

    /// Consume one character, keeping line and column
    pub(crate) fn next_char(&mut self) -> Option<char> {
        self.advance()
    }

    /// Peek at the character after the current one
    fn peek_second_char(&self) -> Option<char> {
        self.chars.clone().nth(1).map(|(_, ch)| ch)
    }

    /// Advance to the next character. Line feed, carriage return and a
    /// carriage return followed by a line feed each count as one line break;
    /// columns count Unicode scalar values.
    fn advance(&mut self) -> Option<char> {
        if let Some((pos, ch)) = self.chars.next() {
            self.position = pos + ch.len_utf8();

            match ch {
                '\n' if self.after_cr => self.column = 1,
                '\n' | '\r' => {
                    self.line += 1;
                    self.column = 1;
                }
                _ => self.column += 1,
            }
            self.after_cr = ch == '\r';

            Some(ch)
        } else {
            None
        }
    }

    /// Skip whitespace and comments between tokens. A comment runs from
    /// `:|` to the next line feed, carriage return or the end of input.
    pub(crate) fn skip_whitespace_and_comments(&mut self) {
        loop {
            match self.peek_char() {
                Some(ch) if is_whitespace(ch) => {
                    self.advance();
                }
                Some(':') if self.peek_second_char() == Some('|') => {
                    while let Some(ch) = self.peek_char() {
                        if ch == '\n' || ch == '\r' {
                            break;
                        }
                        self.advance();
                    }
                }
                _ => break,
            }
        }
    }

    /// Read a key, identifier, or value
    fn read_identifier(&mut self) -> Result<Token, Error> {
        let mut ident = String::new();

        // First character already validated by caller
        if let Some(ch) = self.advance() {
            ident.push(ch);
        }

        // Read remaining characters (alphanumeric + underscore + hyphen + optional decimal point for floats)
        let mut has_dot = false;
        while let Some(ch) = self.peek_char() {
            if ch.is_ascii_alphanumeric() || ch == '_' || ch == '-' {
                ident.push(ch);
                self.advance();
            } else if ch == '.' && !has_dot && ident.chars().all(|c| c.is_ascii_digit() || c == '-')
            {
                // Allow one decimal point in numeric tokens for float support
                has_dot = true;
                ident.push(ch);
                self.advance();
            } else {
                break;
            }
        }

        Ok(Token::Key(ident))
    }

    fn mark_token_start(&mut self) {
        self.token_line = self.line;
        self.token_column = self.column;
    }

    /// Line where the last token or typed array item began
    pub fn token_line(&self) -> usize {
        self.token_line
    }

    /// Column where the last token or typed array item began
    pub fn token_column(&self) -> usize {
        self.token_column
    }

    /// Get current line number (for error reporting)
    pub fn current_line(&self) -> usize {
        self.line
    }

    /// Get current column number (for error reporting)
    pub fn current_column(&self) -> usize {
        self.column
    }

    /// Read value content up to the matching closing parenthesis and
    /// consume it. Balanced parentheses are content; escapes are decoded
    /// and an escaped parenthesis leaves the depth alone; `:|` is content.
    pub fn read_parenthesized_content(&mut self) -> Result<String, Error> {
        let mut content = String::new();
        let mut depth = 0;

        loop {
            match self.peek_char() {
                None => return Err(self.unclosed_value_error()),
                Some('\\') => self.read_escape(&mut content)?,
                Some('(') => {
                    depth += 1;
                    content.push('(');
                    self.advance();
                }
                Some(')') if depth == 0 => {
                    self.advance();
                    return Ok(content);
                }
                Some(')') => {
                    depth -= 1;
                    content.push(')');
                    self.advance();
                }
                Some(ch) => {
                    content.push(ch);
                    self.advance();
                }
            }
        }
    }

    /// Read the name of a type hint, the lexer standing after `<`, and
    /// consume the closing `>`. Whitespace around the name is allowed. The
    /// name ends at `>`, at a structure character or at a line break;
    /// anything but `>` there is a syntax error. Returns the name, trimmed,
    /// with the line and column of the first character after `<`.
    pub(crate) fn read_type_name(&mut self) -> Result<(String, usize, usize), Error> {
        let (line, column) = (self.line, self.column);
        let mut name = String::new();
        loop {
            match self.peek_char() {
                Some('>') => {
                    self.advance();
                    let trimmed = name.trim_matches(is_whitespace).to_string();
                    return Ok((trimmed, line, column));
                }
                None | Some('(' | ')' | '[' | ']' | '{' | '}' | '<' | '\n' | '\r') => {
                    return Err(Error::new(
                        if self.peek_char().is_none() {
                            ErrorKind::UnexpectedEof
                        } else {
                            ErrorKind::UnexpectedCharacter
                        },
                        self.line,
                        self.column,
                        "Expected '>' to close the type hint".to_string(),
                    ))
                }
                Some(ch) => {
                    name.push(ch);
                    self.advance();
                }
            }
        }
    }

    /// Read one item of a typed array: a word that ends at whitespace or
    /// `]`. Escapes are decoded; parentheses and `:|` are content.
    /// Returns `None` once the closing `]` is reached (and consumed).
    pub(crate) fn read_typed_array_item(&mut self) -> Result<Option<String>, Error> {
        self.skip_whitespace_and_comments();
        self.mark_token_start();
        match self.peek_char() {
            None => return Err(self.unclosed_array_error()),
            Some(']') => {
                self.advance();
                return Ok(None);
            }
            _ => {}
        }

        self.read_word().map(Some)
    }

    /// Read a word up to whitespace or `]`, decoding escapes
    fn read_word(&mut self) -> Result<String, Error> {
        let mut word = String::new();
        loop {
            match self.peek_char() {
                None => return Err(self.unclosed_array_error()),
                Some(ch) if is_whitespace(ch) || ch == ']' => return Ok(word),
                Some('\\') => self.read_escape(&mut word)?,
                Some(ch) => {
                    word.push(ch);
                    self.advance();
                }
            }
        }
    }

    /// Decode one escape sequence into `out`. The six escapes of the
    /// specification are decoded; any other is kept as written.
    fn read_escape(&mut self, out: &mut String) -> Result<(), Error> {
        self.advance();
        match self.advance() {
            None => return Err(self.unclosed_value_error()),
            Some('n') => out.push('\n'),
            Some('r') => out.push('\r'),
            Some('t') => out.push('\t'),
            Some(ch @ ('\\' | '(' | ')')) => out.push(ch),
            Some(other) => {
                out.push('\\');
                out.push(other);
            }
        }
        Ok(())
    }

    fn unclosed_value_error(&self) -> Error {
        Error::new(
            ErrorKind::UnexpectedEof,
            self.line,
            self.column,
            "Unexpected end of input while reading parenthesized content".to_string(),
        )
    }

    fn unclosed_array_error(&self) -> Error {
        Error::new(
            ErrorKind::UnexpectedEof,
            self.line,
            self.column,
            "Unexpected end of input inside an array".to_string(),
        )
    }
}

/// A bare word starts with any character that starts no structure
fn starts_word(ch: char) -> bool {
    !is_whitespace(ch) && !matches!(ch, '<' | '>' | '{' | '}' | '[' | ']' | '(' | ')')
}

/// The four whitespace characters of the specification
pub(crate) fn is_whitespace(ch: char) -> bool {
    matches!(ch, ' ' | '\t' | '\n' | '\r')
}

/// Check if character can start an identifier
fn is_identifier_start(ch: char) -> bool {
    ch.is_ascii_alphabetic() || ch == '_'
}
