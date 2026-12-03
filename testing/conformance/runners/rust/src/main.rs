// Copyright 2026 Vivian Voss. Licensed under the Apache License, Version 2.0.
// SPDX-License-Identifier: Apache-2.0

//! Runs every case in ../../cases against the Rust core: reads the input,
//! flattens the value into the expected lines (or the error line), then
//! writes it, reads it back and expects the same lines again.

use gbln::{parse, parse_bytes, to_string, ErrorKind, Value};
use std::path::{Path, PathBuf};

fn main() {
    let dir = std::env::args().nth(1).map(PathBuf::from).unwrap_or_else(|| {
        Path::new(env!("CARGO_MANIFEST_DIR")).join("../../cases")
    });
    let mut inputs: Vec<PathBuf> = std::fs::read_dir(&dir)
        .expect("cases directory")
        .map(|e| e.unwrap().path())
        .filter(|p| p.extension().is_some_and(|x| x == "gbln"))
        .collect();
    inputs.sort();

    let mut failures = 0;
    for input in &inputs {
        let expected = std::fs::read_to_string(input.with_extension("expect")).expect("expect file");
        let expected: Vec<&str> = expected.lines().collect();
        if let Err(problem) = run_case(&std::fs::read(input).unwrap(), &expected) {
            failures += 1;
            println!("FAIL {}: {}", input.file_name().unwrap().to_string_lossy(), problem);
        }
    }
    println!("{} cases, {} failures", inputs.len(), failures);
    std::process::exit(i32::from(failures > 0));
}

fn run_case(input: &[u8], expected: &[&str]) -> Result<(), String> {
    let value = match parse_bytes(input) {
        Ok(value) => value,
        Err(e) => {
            let actual = format!("error\t{}\t{}\t{}", category(&e.kind), e.line, e.column);
            return compare(&[actual], expected);
        }
    };
    let lines = flatten_document(&value);
    compare(&lines, expected)?;

    let written = to_string(&value).map_err(|e| format!("write refused: {}", e.message))?;
    let reread = parse(&written).map_err(|e| format!("written form does not read: {} in {}", e.message, written))?;
    compare(&flatten_document(&reread), expected).map_err(|p| format!("after round trip: {}", p))
}

/// The category names of the specification's error groups
fn category(kind: &ErrorKind) -> &'static str {
    match kind {
        ErrorKind::InvalidEncoding => "InvalidEncoding",
        ErrorKind::IntegerOutOfRange => "IntegerOutOfRange",
        ErrorKind::StringTooLong => "StringTooLong",
        ErrorKind::TypeMismatch => "TypeMismatch",
        ErrorKind::InvalidTypeHint => "InvalidTypeHint",
        ErrorKind::DuplicateKey => "DuplicateKey",
        ErrorKind::NestingTooDeep => "NestingTooDeep",
        ErrorKind::IoError => "Io",
        _ => "Syntax",
    }
}

fn flatten_document(value: &Value) -> Vec<String> {
    let mut lines = Vec::new();
    match value {
        Value::Object(fields) => fields.iter().for_each(|(k, v)| flatten(k, v, &mut lines)),
        other => flatten("$", other, &mut lines),
    }
    lines
}

fn flatten(path: &str, value: &Value, lines: &mut Vec<String>) {
    let mut line = |typ: &str, text: &str| lines.push(format!("{}\t{}\t{}", path, typ, escape(text)));
    match value {
        Value::I8(n) => line("i8", &n.to_string()),
        Value::I16(n) => line("i16", &n.to_string()),
        Value::I32(n) => line("i32", &n.to_string()),
        Value::I64(n) => line("i64", &n.to_string()),
        Value::U8(n) => line("u8", &n.to_string()),
        Value::U16(n) => line("u16", &n.to_string()),
        Value::U32(n) => line("u32", &n.to_string()),
        Value::U64(n) => line("u64", &n.to_string()),
        Value::F32(n) => line("f32", &float(f64::from(*n))),
        Value::F64(n) => line("f64", &float(*n)),
        Value::Str(s, max) => line(&format!("s{}", max), s),
        Value::Bool(b) => line("bool", if *b { "t" } else { "f" }),
        Value::Null => line("null", ""),
        Value::Untyped(text) => {
            let kind = match &*value.inferred() {
                Value::Null => "null",
                Value::Bool(_) => "bool",
                Value::I64(_) => "i64",
                Value::F64(_) => "f64",
                _ => "str",
            };
            line(&format!("untyped:{}", kind), text)
        }
        Value::Object(fields) => {
            line("object", &fields.len().to_string());
            fields.iter().for_each(|(k, v)| flatten(&format!("{}.{}", path, k), v, lines));
        }
        Value::Array(items) => {
            line("array", &items.len().to_string());
            items.iter().enumerate().for_each(|(i, v)| flatten(&format!("{}[{}]", path, i), v, lines));
        }
        Value::TypedArray(hint, items) => {
            line(&format!("typed-array:{}", hint.as_str()), &items.len().to_string());
            items.iter().enumerate().for_each(|(i, v)| flatten(&format!("{}[{}]", path, i), v, lines));
        }
    }
}

fn float(n: f64) -> String {
    if n.is_nan() {
        "nan".into()
    } else if n.is_infinite() {
        if n > 0.0 { "inf" } else { "-inf" }.into()
    } else {
        n.to_string()
    }
}

/// Expect-file text escapes: backslash, LF, CR and tab
fn escape(text: &str) -> String {
    text.replace('\\', "\\\\").replace('\n', "\\n").replace('\r', "\\r").replace('\t', "\\t")
}

/// Lines must match; floats compare by number, so any exact spelling passes
fn compare(actual: &[String], expected: &[&str]) -> Result<(), String> {
    if actual.len() != expected.len() {
        return Err(format!("expected {} lines, got {}: {:?}", expected.len(), actual.len(), actual));
    }
    for (a, e) in actual.iter().zip(expected) {
        if a == e || same_float(a, e) {
            continue;
        }
        return Err(format!("expected {:?}, got {:?}", e, a));
    }
    Ok(())
}

fn same_float(actual: &str, expected: &str) -> bool {
    let a: Vec<&str> = actual.splitn(3, '\t').collect();
    let e: Vec<&str> = expected.splitn(3, '\t').collect();
    if a.len() != 3 || e.len() != 3 || a[..2] != e[..2] || !matches!(a[1], "f32" | "f64") {
        return false;
    }
    match (a[2].parse::<f64>(), e[2].parse::<f64>()) {
        (Ok(x), Ok(y)) => x == y || (x.is_nan() && y.is_nan()),
        _ => false,
    }
}
