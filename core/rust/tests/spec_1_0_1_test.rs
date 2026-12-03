// Copyright (c) 2026 Vivian Voss
// SPDX-License-Identifier: Apache-2.0

//! Specification 1.0.1: one test per clarified point (GBLN ticket #207).

use gbln::{parse, to_string, ErrorKind, TypeHint, Value};

fn field(input: &str, key: &str) -> Value {
    match parse(input).expect("should parse") {
        Value::Object(map) => map.get(key).cloned().expect("field present"),
        other => panic!("expected object, got {:?}", other),
    }
}

fn refused(input: &str) -> (ErrorKind, usize, usize) {
    let e = parse(input).expect_err("should be refused");
    (e.kind, e.line, e.column)
}

// Point 1: the comment marker is `:|`, the space is conventional
#[test]
fn t_comment_marker_with_or_without_space() {
    assert_eq!(field("a<i8>(1):|x\n", "a"), Value::I8(1));
    assert_eq!(field("a<i8>(1) :| x\n", "a"), Value::I8(1));
}

// Point 2: `:|` inside a value or a typed array item is content
#[test]
fn t_comment_marker_inside_a_value_is_content() {
    assert_eq!(field("a<s16>(x:|y)", "a"), Value::Str("x:|y".into(), 16));
    assert_eq!(
        field("a<s8>[x:|y]", "a"),
        Value::TypedArray(TypeHint::Str(8), vec![Value::Str("x:|y".into(), 8)])
    );
}

// A colon that starts no comment is not swallowed
#[test]
fn t_a_lone_colon_between_records_is_refused() {
    assert_eq!(
        refused("a<i8>(1) : b<i8>(2)").0,
        ErrorKind::UnexpectedCharacter
    );
}

// Point 3: a comment ends at LF, CR or the end of input
#[test]
fn t_comment_ends_at_carriage_return_or_end_of_input() {
    assert_eq!(field("a<i8>(1) :| c\rb<i8>(2)", "b"), Value::I8(2));
    assert_eq!(field("a<i8>(1) :| last", "a"), Value::I8(1));
}

// Point 4: a document is a sequence of named records, one key scope
#[test]
fn t_document_holds_several_records() {
    assert_eq!(field("a<i8>(1)\nb<i8>(2)", "b"), Value::I8(2));
    assert_eq!(parse("").unwrap(), Value::Object(Default::default()));
}

#[test]
fn t_duplicate_key_stands_at_the_duplicate_name() {
    assert_eq!(
        refused("a<i8>(1)\n  a<i8>(2)"),
        (ErrorKind::DuplicateKey, 2, 3)
    );
}

#[test]
fn t_same_key_in_two_array_objects_is_allowed() {
    assert!(parse("u[{id<i8>(1)} {id<i8>(2)}]").is_ok());
}

// Identifiers: a letter or `_`, then letters, digits or `_`
#[test]
fn t_keys_must_be_identifiers() {
    assert_eq!(refused("user-id<u32>(1)").0, ErrorKind::InvalidSyntax);
    assert_eq!(refused("123name<s8>(x)").0, ErrorKind::InvalidSyntax);
}

// Point 5: depth tracking; escaped parentheses leave the depth alone
#[test]
fn t_value_content_tracks_parenthesis_depth() {
    assert_eq!(
        field("f<s32>(f(x) = (x))", "f"),
        Value::Str("f(x) = (x)".into(), 32)
    );
    assert_eq!(field("p<s8>(\\(x)", "p"), Value::Str("(x".into(), 8));
}

// Point 6: the six escapes are decoded; unknown escapes are kept
#[test]
fn t_escapes_are_decoded_and_unknown_ones_kept() {
    assert_eq!(
        field("t<s16>(a\\nb\\rc\\td\\\\)", "t"),
        Value::Str("a\nb\rc\td\\".into(), 16)
    );
    assert_eq!(
        field("t<s16>(a\\x41)", "t"),
        Value::Str("a\\x41".into(), 16)
    );
    assert_eq!(refused("t<s16>(a\\").0, ErrorKind::UnexpectedEof);
}

// Point 7: typed array items: escapes apply, parentheses are content; an
// unknown escape keeps both characters, so an escaped space ends no item
#[test]
fn t_typed_array_items_take_escapes_and_parentheses() {
    let items = field("a<s8>[a\\tb f(x) a\\ b]", "a");
    let expected = ["a\tb", "f(x)", "a\\ b"].map(|s| Value::Str(s.into(), 8));
    assert_eq!(
        items,
        Value::TypedArray(TypeHint::Str(8), expected.to_vec())
    );
}

// Point 8: `tags<s16>[hello world]` is two valid items
#[test]
fn t_typed_array_splits_on_whitespace() {
    let expected = vec![
        Value::Str("hello".into(), 16),
        Value::Str("world".into(), 16),
    ];
    assert_eq!(
        field("tags<s16>[hello world]", "tags"),
        Value::TypedArray(TypeHint::Str(16), expected)
    );
}

// Point 13: nan is written as `nan` and reads back as nan
#[test]
fn t_nan_and_infinities_are_written_as_the_specification_reads_them() {
    for (input, text) in [
        ("x<f64>(nan)", "nan"),
        ("x<f64>(inf)", "inf"),
        ("x<f32>(-inf)", "-inf"),
    ] {
        let written = to_string(&parse(input).unwrap()).unwrap();
        assert!(written.contains(&format!(">({})", text)), "{}", written);
        assert!(parse(&written).is_ok());
    }
}

// Point 14: mixed arrays hold typed values, objects, arrays and typed arrays
#[test]
fn t_mixed_arrays_hold_objects_arrays_and_typed_arrays() {
    let m = field("m[<i8>(1) {a<i8>(1)} <i8>[1 2] [<b>(t)]]", "m");
    match m {
        Value::Array(items) => assert_eq!(items.len(), 4),
        other => panic!("expected array, got {:?}", other),
    }
}

// Point 15: no type hint before `{`
#[test]
fn t_no_type_hint_before_a_brace() {
    assert_eq!(refused("o<s32>{a<i8>(1)}").0, ErrorKind::UnexpectedToken);
}

// Point 16: 128 levels are read, 129 are refused as nesting too deep
#[test]
fn t_nesting_holds_128_levels_and_refuses_129() {
    let nest = |n: usize| format!("a{}{}", "{b".repeat(n - 1) + "{", "}".repeat(n));
    assert!(parse(&nest(128)).is_ok());
    assert_eq!(refused(&nest(129)).0, ErrorKind::NestingTooDeep);
}

// Point 17: a byte order mark is an encoding error at line 1, column 1
#[test]
fn t_byte_order_mark_is_invalid_encoding() {
    assert_eq!(
        refused("\u{feff}a<i8>(1)"),
        (ErrorKind::InvalidEncoding, 1, 1)
    );
}

// Point 22: LF, CR and CRLF each break a line; value errors stand at the content
#[test]
fn t_lines_follow_every_line_break_and_value_errors_stand_at_the_content() {
    assert_eq!(
        refused("a<i8>(1)\r\nb<i8>(1)\rc<i8>(999)"),
        (ErrorKind::IntegerOutOfRange, 3, 7)
    );
    assert_eq!(refused("é<i8>(1)").0, ErrorKind::UnexpectedCharacter);
    assert_eq!(
        refused("s<s8>(é) t<u8>[1 x]"),
        (ErrorKind::TypeMismatch, 1, 18)
    );
}

// Point 24: booleans and null trim the four whitespace characters, any case
#[test]
fn t_booleans_and_null_trim_and_ignore_case() {
    assert_eq!(field("b<b>( TRUE\t)", "b"), Value::Bool(true));
    assert_eq!(field("b<b>(0)", "b"), Value::Bool(false));
    assert_eq!(field("n<n>( N )", "n"), Value::Null);
    assert_eq!(refused("b<b>(\u{a0}t)").0, ErrorKind::TypeMismatch);
}

// Point 25: integers take a sign and leading zeros; -0 is not unsigned
#[test]
fn t_integers_take_a_sign_and_leading_zeros() {
    assert_eq!(field("a<i8>(+007)", "a"), Value::I8(7));
    assert_eq!(field("a<i8>(-0)", "a"), Value::I8(0));
    assert_eq!(refused("a<u8>(-0)").0, ErrorKind::IntegerOutOfRange);
    assert_eq!(refused("a<i8>(999)").0, ErrorKind::IntegerOutOfRange);
    assert_eq!(refused("a<i8>(1.5)").0, ErrorKind::TypeMismatch);
    assert_eq!(refused("a<i8>(\u{661})").0, ErrorKind::TypeMismatch);
}

// Point 26: floats in the strict set only
#[test]
fn t_floats_accept_only_the_forms_of_the_specification() {
    for ok in [
        "19.99", "19", ".5", "5.", "1.23e-10", "-1E5", "inf", "+inf", "-inf", "nan",
    ] {
        assert!(parse(&format!("f<f64>({})", ok)).is_ok(), "{}", ok);
    }
    for bad in [
        "Inf", "NaN", "infinity", "-nan", "0x1p3", ".", "1e", "abc", " 1",
    ] {
        assert_eq!(
            refused(&format!("f<f64>({})", bad)).0,
            ErrorKind::TypeMismatch,
            "{}",
            bad
        );
    }
}

// Point 27: floats round to the width of the type
#[test]
fn t_floats_round_to_the_type() {
    assert_eq!(field("f<f32>(1e300)", "f"), Value::F32(f32::INFINITY));
}

// Point 28: characters are Unicode scalar values, not normalised
#[test]
fn t_strings_count_scalar_values_without_normalisation() {
    assert_eq!(field("c<s2>(北京)", "c"), Value::Str("北京".into(), 2));
    assert_eq!(refused("e<s1>(e\u{301})").0, ErrorKind::StringTooLong);
}

// Point 29: any positive string length, leading zeros allowed, s0 refused
#[test]
fn t_string_hints_take_any_positive_length() {
    assert_eq!(field("a<s08>(x)", "a"), Value::Str("x".into(), 8));
    assert_eq!(field("a<s3>(abc)", "a"), Value::Str("abc".into(), 3));
    assert_eq!(refused("a<s0>()").0, ErrorKind::InvalidTypeHint);
    assert_eq!(refused("a<s+8>(x)").0, ErrorKind::InvalidTypeHint);
}

// Writer: escapes make every string read back as itself
#[test]
fn t_writer_escapes_what_the_reader_decodes() {
    let v = parse("t<s64>(a\\(b\\)c\\\\d\\ne)").unwrap();
    assert_eq!(parse(&to_string(&v).unwrap()).unwrap(), v);
}

// Optional typing: untyped content is kept as written and inferred in the
// fixed order null, boolean, i64, f64, text
#[test]
fn t_untyped_values_are_kept_and_inferred_in_the_fixed_order() {
    let cases = [
        ("", Value::Null),
        ("null", Value::Null),
        ("t", Value::Bool(true)),
        ("false", Value::Bool(false)),
        ("+007", Value::I64(7)),
        ("99999999999999999999", Value::F64(1e20)),
        ("19.5", Value::F64(19.5)),
        ("nan", Value::F64(f64::NAN)),
        ("TRUE", Value::Untyped("TRUE".into())),
        ("Alice Smith", Value::Untyped("Alice Smith".into())),
    ];
    for (content, expected) in cases {
        let value = field(&format!("x({})", content), "x");
        assert_eq!(value, Value::Untyped(content.into()));
        let inferred = value.inferred().into_owned();
        match (&inferred, &expected) {
            (Value::F64(a), Value::F64(b)) if a.is_nan() => assert!(b.is_nan()),
            _ => assert_eq!(inferred, expected, "{}", content),
        }
    }
}

// Point 14 with optional typing: bare words in a mixed array are untyped
#[test]
fn t_bare_words_in_a_mixed_array_are_untyped_items() {
    let m = field("m[42 hello\\tworld a:|b <i8>(1) x]", "m");
    let expected = vec![
        Value::Untyped("42".into()),
        Value::Untyped("hello\tworld".into()),
        Value::Untyped("a:|b".into()),
        Value::I8(1),
        Value::Untyped("x".into()),
    ];
    assert_eq!(m, Value::Array(expected));
}

// Point 17: bytes that are not UTF-8 are refused where they stand
#[test]
fn t_bytes_that_are_not_utf8_are_refused_where_they_stand() {
    let e = gbln::parse_bytes(b"a<i8>(1)\nb<s8>(x\xffy)").unwrap_err();
    assert_eq!(
        (e.kind, e.line, e.column),
        (ErrorKind::InvalidEncoding, 2, 8)
    );
}

// 1.0.2 (a): whitespace and comments between key, hint and bracket;
// whitespace around the name inside the angle brackets
#[test]
fn t_whitespace_between_key_hint_and_bracket() {
    assert_eq!(field("a <i8> (1)", "a"), Value::I8(1));
    assert_eq!(field("a< i8 >(1)", "a"), Value::I8(1));
    assert_eq!(field("a :| c\n<i8>\n(1)", "a"), Value::I8(1));
    assert_eq!(field("t <s8> [x y]", "t").as_array().map(Vec::len), Some(2));
}

// 1.0.2 (b): a space or ']' paired with a backslash in a word reads back
#[test]
fn t_escaped_space_and_bracket_in_words_round_trip() {
    for input in ["a<s8>[x\\ y z\\]w]", "m[x\\ y z\\]w]"] {
        let v = parse(input).unwrap();
        let written = to_string(&v).unwrap();
        assert_eq!(written, input);
        assert_eq!(parse(&written).unwrap(), v);
    }
    let unpaired = Value::Array(vec![Value::Untyped("x y".into())]);
    assert_eq!(
        to_string(&unpaired).unwrap_err().kind,
        ErrorKind::TypeMismatch
    );
}

// 1.0.2 (c): anything between < and > that is no hint is an invalid type
// hint at the first character after <; a missing > is a syntax error
#[test]
fn t_malformed_hints_are_invalid_type_hints() {
    for input in [
        "a<s-1>(x)",
        "a<s+8>(x)",
        "a<s 8>(x)",
        "a<>(1)",
        "a<x9>(1)",
        "a<s0>()",
    ] {
        assert_eq!(
            refused(input),
            (ErrorKind::InvalidTypeHint, 1, 3),
            "{}",
            input
        );
    }
    assert_eq!(refused("a<i8(1)").0, ErrorKind::UnexpectedCharacter);
}

// 1.0.3 (1): only space and tab may stand around the name inside < >;
// a line break there is a syntax error
#[test]
fn t_line_break_inside_angle_brackets_is_a_syntax_error() {
    assert_eq!(field("a< \ti8\t >(1)", "a"), Value::I8(1));
    assert_eq!(refused("a<\ni8>(1)").0, ErrorKind::UnexpectedCharacter);
    assert_eq!(refused("a<i8\r>(1)").0, ErrorKind::UnexpectedCharacter);
}

// 1.0.3 (3): a backslash before LF, CR or tab is written as \\ followed by
// the escape of that character, never raw
#[test]
fn t_backslash_before_line_feed_or_tab_is_written_escaped() {
    let v = parse("t<s16>(a\\\nb\\\tc)").unwrap();
    assert_eq!(v["t"], Value::Str("a\\\nb\\\tc".into(), 16));
    let written = to_string(&v).unwrap();
    assert_eq!(written, "t<s16>(a\\\\\\nb\\\\\\tc)");
    assert_eq!(parse(&written).unwrap(), v);
}
