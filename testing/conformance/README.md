# GBLN conformance cases, specification 1.0.3

Language-independent cases that every GBLN implementation runs: the Rust core, the C FFI, every binding, and independent readers such as cogship.d's.

## Format

Each case is a pair in `cases/`:

- `NNN-name.gbln` holds the exact input bytes (byte order marks, CR line breaks and invalid UTF-8 included where a case needs them).
- `NNN-name.expect` holds what reading it must give: either one error line, or one line per node of the document in document order. An empty file is an empty document.

Fields are separated by a tab.

```
error	<category>	<line>	<column>
<path>	<type>	<text>
```

**Categories:** `Syntax` (unexpected character, token or end of input; invalid key), `InvalidEncoding`, `IntegerOutOfRange`, `StringTooLong`, `TypeMismatch`, `InvalidTypeHint`, `DuplicateKey`, `NestingTooDeep`. Lines and columns start at 1; columns count Unicode scalar values.

**Paths:** record keys joined by `.`, array positions as `[n]` from 0: `u[1].id`, `m[2][0]`.

**Types and text:**

| Type | Node | Text |
|------|------|------|
| `i8` … `u64` | typed integer | decimal value |
| `f32`, `f64` | typed float | the number; compare numerically, `nan`, `inf`, `-inf` by name |
| `s<n>` | typed string with its declared bound | the string |
| `bool` | typed boolean | `t` or `f` |
| `null` | typed null | empty |
| `untyped:<kind>` | untyped value; kind is the inferred `null`, `bool`, `i64`, `f64` or `str` | the content as written |
| `object` | object | number of fields |
| `array` | mixed or object array | number of items |
| `typed-array:<hint>` | typed array | number of items |

Text escapes backslash, LF, CR and tab as `\\`, `\n`, `\r`, `\t`; nothing else is escaped.

## What a runner checks

1. Read the input. An error must match the error line; a value, flattened as above, must match the lines.
2. If the implementation writes GBLN: write the value, read the result again, and expect the same lines. A writer may spell floats as it likes, so floats compare by number.

## Rust core

```sh
cd runners/rust && cargo run
```
