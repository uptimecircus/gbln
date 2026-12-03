// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

//! The writer: declared hints, bounds, untyped text and key order are
//! written as held; what would not read back as itself is refused.

use gbln::{parse, to_string, to_string_pretty, ErrorKind, Fields, TypeHint, Value};

fn write(v: &Value) -> String {
    to_string(v).expect("should write")
}

/// Parse, write, and expect exactly the given MINI GBLN
fn mini(input: &str) -> String {
    write(&parse(input).expect("should parse"))
}

#[test]
fn t_serialize_single_value_i32() {
    assert_eq!(write(&Value::I32(42)), "<i32>(42)");
}

#[test]
fn t_serialize_single_value_string_keeps_its_bound() {
    assert_eq!(write(&Value::Str("Hello".to_string(), 64)), "<s64>(Hello)");
}

#[test]
fn t_serialize_single_value_bool() {
    assert_eq!(write(&Value::Bool(true)), "<b>(t)");
}

#[test]
fn t_serialize_single_value_null() {
    assert_eq!(write(&Value::Null), "<n>()");
}

#[test]
fn t_document_is_written_as_records_in_key_order() {
    assert_eq!(
        mini("zeta<i8>(1)\nalpha<s32>(Alice)"),
        "zeta<i8>(1)alpha<s32>(Alice)"
    );
}

#[test]
fn t_nested_objects_keep_their_order_and_hints() {
    let input = "user{profile{name<s32>(Alice)age<i8>(25)}active<b>(t)}";
    assert_eq!(mini(input), input);
}

#[test]
fn t_typed_array_keeps_its_hint_and_one_space_between_items() {
    assert_eq!(
        mini("tags<s16>[rust  python\n golang]"),
        "tags<s16>[rust python golang]"
    );
    assert_eq!(mini("n<i32>[1 2 3]"), "n<i32>[1 2 3]");
    assert_eq!(mini("f<b>[t f]  e<n>[n n]"), "f<b>[t f]e<n>[n n]");
}

#[test]
fn t_array_of_objects() {
    let input = "users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]";
    assert_eq!(mini(input), input);
}

#[test]
fn t_mixed_array_with_every_kind_of_item() {
    let input = "m[<i32>(1)<s8>(hello){a<i8>(1)}<i8>[1 2][<b>(t)]]";
    assert_eq!(mini(input), input);
}

#[test]
fn t_untyped_values_stay_untyped() {
    assert_eq!(
        mini("name(Alice) age(007) price(19.990)"),
        "name(Alice)age(007)price(19.990)"
    );
    assert_eq!(
        mini("mixed[42 hello 3.14 true]"),
        "mixed[42 hello 3.14 true]"
    );
    assert_eq!(mini("m[a <i8>(1) b]"), "m[a <i8>(1)b]");
}

#[test]
fn t_text_is_escaped() {
    assert_eq!(
        mini("t<s32>(a\\(b\\)c\\\\n\\ne)"),
        "t<s32>(a\\(b\\)c\\\\n\\ne)"
    );
    // A backslash that forms an unknown escape is written as it stands
    assert_eq!(mini("t<s32>(c\\\\d)"), "t<s32>(c\\d)");
    assert_eq!(mini("f<s32>(f(x))"), "f<s32>(f\\(x\\))");
    assert_eq!(mini("u<s16>(http://x:|y)"), "u<s16>(http://x:|y)");
}

#[test]
fn t_floats_take_the_shortest_text_and_the_special_spellings() {
    assert_eq!(
        mini("a<f64>(19.0) b<f64>(.5) c<f64>(1e300) d<f32>(nan) e<f64>(-inf)"),
        "a<f64>(19.0)b<f64>(0.5)c<f64>(1e300)d<f32>(nan)e<f64>(-inf)"
    );
}

#[test]
fn t_round_trip_gives_the_same_value_and_the_same_bytes() {
    let input = r#"
        company{
            name<s64>(Acme Corp)
            employees[
                {id<u32>(1) name<s32>(Alice) tags<s8>[dev rust]}
                {id<u32>(2) name(Bob) notes[draft <n>()]}
            ]
            ratio<f32>(0.75)
        }
    "#;
    let parsed = parse(input).unwrap();
    let written = write(&parsed);
    assert_eq!(parse(&written).unwrap(), parsed);
    assert_eq!(write(&parse(&written).unwrap()), written);
    let pretty = to_string_pretty(&parsed).unwrap();
    assert_eq!(parse(&pretty).unwrap(), parsed);
}

#[test]
fn t_pretty_writes_one_record_per_line_indented_by_two() {
    let pretty = to_string_pretty(&parse("user{name<s32>(Alice)tags<s8>[a b]}").unwrap()).unwrap();
    assert_eq!(pretty, "user{\n  name<s32>(Alice)\n  tags<s8>[a b]\n}");
}

#[test]
fn t_refuses_a_string_over_its_bound() {
    let e = to_string(&Value::Str("toolong".to_string(), 4)).unwrap_err();
    assert_eq!((e.kind, e.line, e.column), (ErrorKind::StringTooLong, 0, 0));
    assert_eq!(
        to_string(&Value::Str(String::new(), 0)).unwrap_err().kind,
        ErrorKind::StringTooLong
    );
}

#[test]
fn t_refuses_typed_array_items_that_would_read_back_otherwise() {
    let spaced = Value::TypedArray(TypeHint::Str(16), vec![Value::Str("a b".to_string(), 16)]);
    let foreign = Value::TypedArray(TypeHint::I8, vec![Value::I16(1)]);
    let empty = Value::TypedArray(TypeHint::Str(4), vec![Value::Str(String::new(), 4)]);
    for v in [spaced, foreign, empty] {
        assert_eq!(to_string(&v).unwrap_err().kind, ErrorKind::TypeMismatch);
    }
}

#[test]
fn t_refuses_keys_that_are_no_identifiers_and_deep_nesting() {
    let mut fields = Fields::new();
    fields.insert("user-id".to_string(), Value::I8(1));
    assert_eq!(
        to_string(&Value::Object(fields)).unwrap_err().kind,
        ErrorKind::InvalidSyntax
    );

    let mut deep = Value::Array(vec![]);
    for _ in 0..128 {
        deep = Value::Array(vec![deep]);
    }
    assert_eq!(
        to_string(&deep).unwrap_err().kind,
        ErrorKind::NestingTooDeep
    );
}

#[test]
fn t_typed_array_items_may_start_with_any_character_bare_words_may_not() {
    assert_eq!(mini("a<s32>[<x> (y) {z}]"), "a<s32>[<x> \\(y\\) {z}]");
    let bare = Value::Array(vec![Value::Untyped("<x>".to_string())]);
    assert_eq!(to_string(&bare).unwrap_err().kind, ErrorKind::TypeMismatch);
}
