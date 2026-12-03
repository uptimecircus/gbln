# GBLN Specification v1.0.3
## Formal Language Specification

**Version**: 1.0.3  
**Date**: 2026-12-03 (1.0: 2025-01-21; 1.0.1 and 1.0.2: 2026-12-03)  
**Status**: Final; 1.0.1 to 1.0.3 clarify 1.0 without changing what a valid document means, except where Appendix C says so  
**Authors**: Vivian Voss

---

## Table of Contents

1. [Overview](#overview)
2. [Lexical Structure](#lexical-structure)
3. [Grammar (EBNF)](#grammar-ebnf)
4. [Type System](#type-system)
5. [Data Structures](#data-structures)
6. [Validation Rules](#validation-rules)
7. [Escape Sequences](#escape-sequences)
8. [Error Handling](#error-handling)
9. [Implementation Requirements](#implementation-requirements)
10. [Conformance](#conformance)

---

## Overview

### Scope

This document defines the complete syntax, semantics, and behaviour of the GBLN (Goblin Bounded Lean Notation) serialisation format version 1.0.3.

**Design Goals:**
1. **LLM-optimised**: 84% fewer tokens than JSON for AI contexts via I/O format
2. **Deterministic**: O(1) lookahead parsing, no ambiguity
3. **Type-safe**: Parse-time validation prevents runtime errors
4. **Memory-efficient**: Bounded types reduce RAM usage, I/O format with XZ compression
5. **Progressive complexity**: Types optional - start fast, add safety incrementally

### Core Principles

GBLN is built on **three simple rules**:

**Rule 1: Structure**
```
record = identifier + value
value  = <type optional> + content
```

**Rule 2: Content Types**
```
(...)  → Single value (type OPTIONAL: without one it is untyped and inferred)
{...}  → Object       (type NOT USED)
[...]  → Array        (type OPTIONAL, depends on items)
```

**Rule 3: Deterministic Parsing**
```
Next character after identifier/<type> determines structure:
  '(' → Single value
  '{' → Object
  '[' → Array
```

These three rules enable **deterministic parsing** and **LLM token optimisation**.

### Normative References

- **RFC 8259**: The JavaScript Object Notation (JSON) Data Interchange Format
- **Unicode Standard 15.0**: Character encoding and handling
- **IEEE 754-2019**: Floating-point arithmetic

### Terminology

The key words "MUST", "MUST NOT", "REQUIRED", "SHALL", "SHALL NOT", "SHOULD", "SHOULD NOT", "RECOMMENDED", "MAY", and "OPTIONAL" in this document are to be interpreted as described in RFC 2119.

---

## Lexical Structure

### Character Encoding

GBLN documents **MUST** be encoded in UTF-8 without BOM (Byte Order Mark).

**Valid:**
```gbln
name<s32>(Alice)
```

**Invalid:**
```
# With BOM (0xEF 0xBB 0xBF at start)
```

### Whitespace

Whitespace characters are:
- Space (U+0020)
- Horizontal Tab (U+0009)
- Line Feed (U+000A)
- Carriage Return (U+000D)

Whitespace is **OPTIONAL** between tokens except where explicitly required. Wherever this specification says "whitespace" it means exactly these four characters, never other Unicode spaces such as U+00A0.

A line break is LF, CR, or CR followed by LF; each counts as one.

**Examples:**
```gbln
:| Minimal whitespace
user{id<u32>(123)name<s32>(Alice)}

:| With whitespace (recommended for readability)
user{
    id<u32>(123)
    name<s32>(Alice)
}
```

### Comments

Comments begin with `:|` (colon, pipe) and extend to the next line break (LF or CR) or the end of input; a last comment needs no line break. A space after the marker is conventional, not required.

**Syntax:**
```
:| comment_text
```

**Rules:**
- Comments **MAY** appear on their own line
- Comments **MAY** appear after any complete token
- A comment is recognised only **between tokens**. Inside value content `(...)` and inside an item of a typed array, `:|` is ordinary content and starts no comment
- A colon that is not followed by `|` is not a comment and, between tokens, is an error

**Examples:**
```gbln
:| Full-line comment

user{
    id<u32>(123)  :| Inline comment
    name<s32>(Alice)
}

:| Multi-line comments require multiple markers
:| Like this
:| Each line needs :|
```

**Content, not a comment:**
```gbln
url<s64>(http://x:|y)         :| the value is "http://x:|y"
note<s32>(a :| b)             :| the value is "a :| b"
```

### Identifiers

Identifiers are used for object keys.

**Syntax:**
```
identifier = ( letter | "_" ) { letter | digit | "_" }
```

**Rules:**
- **MUST** start with a letter (a-z, A-Z) or underscore (_)
- **MAY** contain letters, digits (0-9), or underscores
- **MUST NOT** be empty
- Case-sensitive: `UserID` ≠ `userid`

**Valid:**
```gbln
name<s32>(Alice)
user_id<u32>(123)
_internal<u16>(42)
camelCase<s16>(value)
snake_case<s16>(value)
```

**Invalid:**
```gbln
123name<s32>(Alice)      :| ERROR: Starts with digit
user-id<u32>(123)        :| ERROR: Hyphen not allowed
<s32>(Alice)             :| ERROR: Missing identifier
```

### Reserved Sequences

The following character sequences are reserved:

| Sequence | Purpose |
|----------|---------|
| `:|` | Comment marker |
| `<` ... `>` | Type hint delimiters |
| `(` ... `)` | Value delimiters |
| `{` ... `}` | Object delimiters |
| `[` ... `]` | Array delimiters |

---

## Grammar (EBNF)

### Complete Grammar

```ebnf
(* GBLN Grammar v1.0.3 - Extended Backus-Naur Form *)

(* Core Concept: Every record is EITHER single-value OR multi-value *)
(* This makes parsing deterministic and unambiguous *)

(* Document Structure: a sequence of named records, one key scope *)
document     = ws , { record , ws } ;
record       = key_value | named_object | named_array | named_typed_array ;
named_object = identifier , ws , object ;
named_array  = identifier , ws , array ;
named_typed_array = identifier , ws , typed_items ;

(* Fragment: one value without a name. Files hold documents; bindings
 * MAY read and write a fragment, so that every value round-trips. *)
fragment     = ws , ( typed_value | object | array | typed_items ) , ws ;

(* Two fundamental patterns:
 * 1. Single Value Record:  identifier<type>(value) or identifier(value)
 * 2. Multi Value Record:   identifier{...}, identifier[...] or identifier<type>[...]
 *)

(* Objects: a scope of named records *)
object       = "{" , ws , { record , ws } , "}" ;

(* Key-Value Pairs: the type hint is optional; without it the value is untyped *)
key_value    = identifier , ws , [ type_part , ws ] , "(" , value_content , ")" ;

(* Mixed and object arrays: items without a name *)
array        = "[" , ws , { item , ws } , "]" ;
item         = typed_value | object | array | typed_items | bare_word ;
typed_value  = type_part , ws , "(" , value_content , ")" ;

(* Bare word: an untyped item of a mixed array *)
bare_word    = word_start , { word_char } ;
word_start   = ( any_char - ( whitespace | "<" | ">" | "{" | "}" | "[" | "]" | "(" | ")" | "\\" ) ) | escape ;

(* Typed array: one hint, items separated by whitespace *)
typed_items  = type_part , ws , "[" , ws , { word , ws } , "]" ;
word         = word_char , { word_char } ;
word_char    = ( any_char - ( whitespace | "]" | "\\" ) ) | escape ;

(* Value Content: balanced parentheses are content *)
value_content = { content_char | "(" , value_content , ")" } ;
content_char  = ( any_char - ( "(" | ")" | "\\" ) ) | escape ;

(* Escapes: six are decoded, any other is kept as written *)
escape        = "\\" , any_char ;

(* Type Hints *)
(* Space and tab may stand around the name inside the angle brackets; a
 * line break or a comment may not (a line break there is a Syntax error).
 * Any text between "<" and ">" that is not a type_hint is an Invalid
 * type hint. *)
type_part    = "<" , { " " | "\t" } , type_hint , { " " | "\t" } , ">" ;
type_hint    = int_type | float_type | string_type | bool_type | null_type ;

int_type     = ( "i" | "u" ) , ( "8" | "16" | "32" | "64" ) ;
float_type   = "f" , ( "32" | "64" ) ;
string_type  = "s" , positive_integer ;     (* value at least 1; leading zeros allowed *)
bool_type    = "b" ;
null_type    = "n" ;

(* Identifiers *)
identifier   = ( letter | "_" ) , { letter | digit | "_" } ;

(* Basic Elements *)
letter       = "a" .. "z" | "A" .. "Z" ;
digit        = "0" .. "9" ;
positive_integer = digit , { digit } ;

(* Whitespace, with comments *)
ws           = { whitespace | comment } ;
whitespace   = " " | "\t" | "\n" | "\r" ;

(* Comments: only where ws may stand *)
comment      = ":|" , { any_char - ( "\n" | "\r" ) } ;

(* Notes:
 * 1. ws includes comments; a comment never starts inside value content
 *    or inside a word of a typed array
 * 2. Value content tracks parenthesis depth; an escaped parenthesis does
 *    not count
 * 3. Angle brackets, braces and brackets in value content are literal
 * 4. A type hint stands before "(" or "[" only, never before "{"
 * 5. A bare word is followed by whitespace or "]"; ":|" where a bare word
 *    would start begins a comment, inside a word it is content
 *)
```

### Parsing Rules

#### 1. Comments Between Tokens

Comments are recognised by the tokeniser **between tokens only**, exactly where whitespace may stand. Implementations **MUST NOT** strip comments line by line before parsing: that would cut into values holding `:|`.

#### 2. Deterministic Structure Recognition

**Every record follows one of two patterns:**

**Pattern 1: Single Value Record (Terminal)**
```
identifier<type>(value)
```

**Pattern 2: Multi Value Record (Container)**
```
identifier{key-value pairs}                   :| Object (no type hint)
identifier[array items]                       :| Mixed or object array
identifier<type>[items]                       :| Typed array
```

**Parsing Algorithm:**
```
1. Read identifier
2. Read <type> if present: optional before '(' and '[', never before '{'
   (whitespace and comments may stand between the key, <type> and the bracket)
3. Peek next non-whitespace character:
   
   IF '(' → Single Value Record
      - Read until matching ')'
      - Parse value according to type
      - Return single value
   
   ELSE IF '{' → Multi Value Record (Object)
      - Recursively parse key-value pairs
      - Each pair is itself a record (single or multi)
      - Until '}'
   
   ELSE IF '[' → Multi Value Record (Array)
      - Recursively parse array items
      - Until ']'
   
   ELSE → Parse Error
```

**This structure is deterministic and unambiguous.**

#### 3. Value Content Parsing

Value content between `(` and `)` **MUST** be parsed with depth tracking:

```
depth = 0
content = ""

while current_char exists:
    if current_char == '\\':
        process_escape_sequence()   # consumes both characters; depth unchanged
    elsif current_char == '(':
        depth += 1
        content += current_char
    elsif current_char == ')':
        if depth == 0:
            return content  # End of value
        else:
            depth -= 1
            content += current_char
        endif
    else:
        content += current_char
    endif
    advance_to_next_char()
endwhile
```

**Example:**
```gbln
formula<s64>(f(x) = (x + 1) * (x - 1))
           ^                         ^
           depth 0                   depth 0 (end)
            depth 1 ^       ^ depth 1
                     depth 2 ^ depth 2
```

#### 3. Angle Bracket Handling

After reading type hint `<type>`, angle brackets in value content are **NOT** special:

```gbln
html<s256>(<h1>Hello</h1>)
         ^                ^
         type hint        value content (< and > are literal)
```

#### 4. Whitespace Rules and I/O Format

**Whitespace is significant ONLY inside value delimiters `()`.**

**GBLN distinguishes between two file formats:**

1. **Human-Editable Format (`.gbln`)**: 
   - Whitespace for readability
   - Comments preserved
   - Version controlled (Git)
   - Example: `config.gbln`

2. **I/O Format (`.io.gbln.xz`)**: 
   - MINI GBLN (no structural whitespace)
   - Comments stripped
   - XZ compressed (optional)
   - NOT version controlled
   - Generated via `gbln write` command

**Whitespace Removal Algorithm (MINI GBLN):**
```
For each character:
    IF inside '(' ... ')':
        PRESERVE all whitespace (part of value)
    ELSE IF between two items of a typed array, or after a bare word
            that another item of a mixed array follows:
        WRITE exactly one space (it separates the items)
    ELSE:
        REMOVE all whitespace (structural only)
```

`numbers<i32>[1 2 3]` stays `numbers<i32>[1 2 3]` in MINI GBLN; `[123]` would be another value.

**Examples:**

```gbln
:| Human-Editable Format (.gbln)
user{
    id<u32>(12345)
    name<s64>(Alice Johnson)
}

:| I/O Format - MINI GBLN (.io.gbln before XZ compression)
user{id<u32>(12345)name<s64>(Alice Johnson)}
```

**Key Points:**
- `(Alice Johnson)` preserves the space (part of value)
- Whitespace between `}` and `name` is structural (removed in MINI GBLN)
- Both formats parse to identical `Value` representation
- Transformation is lossless and reversible (source ↔ I/O via `gbln write`/`gbln read`)

**I/O Format Generation:**
```
Source File (.gbln)
    ↓ gbln write
MINI GBLN (.io.gbln) - 17% smaller
    ↓ XZ compress
Compressed I/O (.io.gbln.xz) - 73% smaller than original
```

**See Also:**
- Section "File Extensions" (Appendix B) for file naming conventions
- `docs/04-llm-optimisation.md` for detailed I/O format benefits

---

## Type System

### Overview

GBLN provides **strongly-typed**, **bounded** data types. A type hint is **OPTIONAL**: start without types and add them field by field; typed and untyped values mix freely in one file. A typed value is validated against its hint at parse time.

### Untyped Values

A single value written without a hint, `key(content)`, and a bare word in a mixed array, `[42 hello]`, are **untyped**. An implementation **MUST** keep an untyped value's content as written and **MUST** infer its type by this fixed order, first match wins:

| Order | Content | Inferred type |
|-------|---------|---------------|
| 1 | empty, or exactly `null` | null |
| 2 | exactly `t`, `f`, `true` or `false` | boolean |
| 3 | a decimal integer (Integer Types) within the range of i64 | i64 |
| 4 | a float (Float Types), including `inf`, `+inf`, `-inf`, `nan` | f64 |
| 5 | anything else | string without a bound |

The match is exact and case-sensitive: `TRUE` and `Null` are strings. Untyped values are never refused at parse time; validation applies to typed values.

```gbln
name(Alice)          :| string
age(42)              :| i64
ratio(0.75)          :| f64
active(t)            :| boolean
note()               :| null
tags[rust 42 t]      :| three untyped items: string, i64, boolean
```

A writer **MUST** write an untyped value back untyped, with its content as written (escaped), and a typed value with its exact hint.

### Integer Types

#### Signed Integers

| Type | Minimum Value | Maximum Value | Memory | Typical Use |
|------|---------------|---------------|--------|-------------|
| `i8` | -128 | 127 | 1 byte | Age, small counters |
| `i16` | -32,768 | 32,767 | 2 bytes | Coordinates, port numbers |
| `i32` | -2,147,483,648 | 2,147,483,647 | 4 bytes | IDs, timestamps |
| `i64` | -9,223,372,036,854,775,808 | 9,223,372,036,854,775,807 | 8 bytes | Large numbers |

**Syntax:**
```gbln
age<i8>(25)
port<i16>(8080)
timestamp<i64>(1737475200)
```

**Validation:**
- Value **MUST** parse as a decimal integer: an optional `+` or `-`, then one or more ASCII digits `0`–`9` (no other Unicode digits, no whitespace)
- Value **MUST** fit within the type's range; a well-formed integer outside it is an **Integer out of range** error, anything else a **Type mismatch**
- Leading zeros are allowed: `age<i8>(025)` = 25; `-0` is 0
- Sign **MUST** be `-` for negative, none or `+` for positive
- Scientific notation **NOT** allowed

**Valid:**
```gbln
age<i8>(25)
age<i8>(-5)
age<i8>(+25)
age<i8>(025)   :| Leading zeros OK
```

**Invalid:**
```gbln
age<i8>(999)     :| ERROR: Out of range
age<i8>(25.5)    :| ERROR: Decimal point not allowed
age<i8>(1e2)     :| ERROR: Scientific notation not allowed
```

#### Unsigned Integers

| Type | Minimum Value | Maximum Value | Memory | Typical Use |
|------|---------------|---------------|--------|-------------|
| `u8` | 0 | 255 | 1 byte | Percentages, status codes |
| `u16` | 0 | 65,535 | 2 bytes | Port numbers, counts |
| `u32` | 0 | 4,294,967,295 | 4 bytes | User IDs, hashes |
| `u64` | 0 | 18,446,744,073,709,551,615 | 8 bytes | Large counters, file sizes |

**Syntax:**
```gbln
status<u8>(200)
user_id<u32>(12345)
file_size<u64>(1099511627776)
```

**Validation:**
- Value **MUST** parse as a decimal integer
- Value **MUST** be non-negative
- Value **MUST** fit within the type's range
- Sign **MUST NOT** be negative, not even for zero: `count<u8>(-0)` is out of range

**Valid:**
```gbln
count<u8>(200)
count<u8>(+200)  :| Explicit + allowed
count<u8>(0)
```

**Invalid:**
```gbln
count<u8>(-5)    :| ERROR: Negative value for unsigned type
count<u8>(300)   :| ERROR: Out of range (max 255)
```

### Float Types

| Type | Format | Precision | Memory | Typical Use |
|------|--------|-----------|--------|-------------|
| `f32` | IEEE 754 single | ~7 decimal digits | 4 bytes | Prices, percentages |
| `f64` | IEEE 754 double | ~15 decimal digits | 8 bytes | Scientific data, coordinates |

**Syntax:**
```gbln
price<f32>(19.99)
latitude<f64>(51.5074)
scientific<f64>(1.23e-10)
```

**Validation:**
- Value **MUST** be a decimal float: an optional `+` or `-`; ASCII digits with an optional `.` and at least one digit in all; an optional exponent `e` or `E` with an optional sign and at least one digit
- Or exactly one of `inf`, `+inf`, `-inf`, `nan`, in lower case. `Inf`, `NaN`, `infinity`, `-nan` and hexadecimal forms are a **Type mismatch**
- The value is rounded to the width of the type under IEEE 754: too large becomes infinity, too small becomes zero; size alone is never an error

**Valid:**
```gbln
price<f32>(19.99)
price<f32>(19)       :| Decimal point optional
price<f32>(.5)       :| Leading digit optional
price<f32>(1.23e10)  :| Scientific notation OK
inf<f32>(inf)        :| Infinity
nan<f32>(nan)        :| Not a Number
```

**Invalid:**
```gbln
price<f32>(abc)      :| ERROR: Not a number
```

### String Types

String types specify **maximum character count** (not byte count).

| Type | Max Characters | Typical Use |
|------|----------------|-------------|
| `s2` | 2 | Country codes (US, DE) |
| `s4` | 4 | Short codes |
| `s8` | 8 | Status codes, short tags |
| `s16` | 16 | Usernames, short tags |
| `s32` | 32 | Names, short descriptions |
| `s64` | 64 | Emails, URLs |
| `s128` | 128 | Longer URLs, text |
| `s256` | 256 | Descriptions, paragraphs |
| `s512` | 512 | Long content |
| `s1024` | 1024 | Very long content |

**Syntax:**
```gbln
country<s2>(DE)
username<s16>(alice_dev)
email<s64>(alice@example.com)
```

**Validation:**
- Character count **MUST** be the number of Unicode scalar values, without normalisation
- `s` takes any length of at least 1, leading zeros allowed (`s08` is `s8`); the table lists common lengths, not the only ones. `s0` is an **Invalid type hint**
- Character count **MUST NOT** exceed the specified maximum
- Empty strings are allowed: `name<s32>()`
- Leading/trailing whitespace is **PRESERVED**

**UTF-8 Character Counting:**

```gbln
:| ASCII: 1 byte per character
name<s5>(Hello)           :| 5 characters, 5 bytes ✅

:| Multi-byte characters count as 1 character
city<s2>(北京)            :| 2 characters, 6 bytes ✅

:| Emoji count as 1 character
greeting<s6>(Hello🔥)     :| 6 characters, 10 bytes ✅

:| Combining characters count separately
e_acute<s2>(é)            :| 1 char if written as U+00E9, 2 if e + U+0301
```

**Valid:**
```gbln
name<s32>(Alice Johnson)
empty<s32>()                    :| Empty string OK
spaces<s16>(   )                :| Whitespace preserved
```

**Invalid:**
```gbln
name<s8>(VeryLongNameHere)      :| ERROR: 16 chars > 8
```

### Boolean Type

| Type | Valid Values | Description |
|------|-------------|-------------|
| `b` | `t`, `f`, `true`, `false`, `1`, `0` | Boolean value |

**Syntax:**
```gbln
active<b>(t)
verified<b>(true)
debug<b>(0)
```

**Validation:**
- Value **MUST** be one of: `t`, `f`, `true`, `false`, `1`, `0`
- Comparison is **case-insensitive**
- Whitespace (the four characters of Lexical Structure, no others) is trimmed before comparison

**Valid:**
```gbln
active<b>(t)
active<b>(f)
active<b>(true)
active<b>(false)
active<b>(True)      :| Case-insensitive
active<b>(FALSE)
active<b>(1)
active<b>(0)
```

**Invalid:**
```gbln
active<b>(yes)       :| ERROR: Use t/f/true/false/0/1
active<b>(no)
active<b>(2)
active<b>()          :| ERROR: Empty not allowed
```

### Null Type

| Type | Valid Values | Description |
|------|-------------|-------------|
| `n` | empty, `n`, `null` | Null/absent value |

**Syntax:**
```gbln
optional<n>()
optional<n>(null)
optional<n>(n)
```

**Validation:**
- Value **MUST** be empty, `n`, or `null`
- Comparison is **case-insensitive**
- Whitespace (the four characters of Lexical Structure, no others) is trimmed

**Valid:**
```gbln
optional<n>()
optional<n>(null)
optional<n>(n)
optional<n>(NULL)    :| Case-insensitive
optional<n>(Null)
```

**Invalid:**
```gbln
optional<n>(nil)     :| ERROR: Use null/n or empty
```

---

## Data Structures

### Objects

Objects are collections of key-value pairs.

**Syntax:**
```gbln
object_name{
    key1<type1>(value1)
    key2<type2>(value2)
}
```

**Rules:**
- Keys **MUST** be unique within an object. The top level of a document is one scope; each object, including each object in an array, is a scope of its own
- Key order **MUST** be preserved (insertion order)
- Empty objects are allowed: `empty{}`
- Whitespace between key-value pairs is **OPTIONAL** but **RECOMMENDED**

**Valid:**
```gbln
user{
    id<u32>(123)
    name<s32>(Alice)
}

:| Minimal (no whitespace)
user{id<u32>(123)name<s32>(Alice)}

:| Empty
empty{}
```

**Invalid:**
```gbln
user{
    id<u32>(123)
    id<u32>(456)     :| ERROR: Duplicate key 'id'
}
```

**Nested Objects:**
```gbln
company{
    name<s64>(TechCorp)
    
    address{
        street<s64>(123 Main St)
        city<s32>(NYC)
    }
}
```

**Nesting Depth:**
- Objects, arrays and typed arrays each count as one level
- Implementations **SHOULD** support at least 64 levels of nesting
- Implementations **MAY** reject deeper nesting, and then **MUST** report **Nesting too deep** rather than fail otherwise

### Homogeneous Arrays

Arrays where all elements have the **same type**.

**Syntax:**
```gbln
array_name<type>[value1 value2 value3]
```

**Rules:**
- Type specified once at array level
- All elements **MUST** be parseable as the specified type
- Elements separated by whitespace (not commas)
- An element is a word: it ends at whitespace or `]`. Escapes apply inside it; parentheses and `:|` are content. An unknown escape keeps both characters, so `\ ` (backslash, space) does not end the word
- Empty arrays allowed: `numbers<i32>[]`

**Valid:**
```gbln
:| Integers
numbers<i32>[1 2 3 4 5]

:| Strings
tags<s16>[rust python golang javascript]

:| Floats
temperatures<f32>[18.5 19.2 22.4 23.1]

:| Empty
empty<i32>[]

:| Multi-line
numbers<i32>[
    1
    2
    3
]
```

**Note:** whitespace always separates items, so a string with a space cannot be one item of a typed array:
```gbln
tags<s16>[hello world]    :| valid: two items, "hello" and "world"
tags[<s16>(hello world)]  :| one item, "hello world"
```

### Mixed Arrays

Arrays where elements have **different types**.

**Syntax:**
```gbln
array_name[
    <type1>(value1)
    <type2>(value2)
    <type3>(value3)
]
```

**Rules:**
- A single value is written with its hint, `<type>(value)`, or as a bare word, an untyped item (Untyped Values); a bare word ends at whitespace or `]`, escapes apply inside it, and it cannot start with `<`, `>`, `{`, `}`, `[`, `]`, `(` or `)`
- Objects `{...}`, arrays `[...]` and typed arrays `<type>[...]` are elements too and take no further hint
- Empty arrays allowed: `mixed[]`

**Valid:**
```gbln
data[
    <i32>(42)
    <s64>(hello world)
    <b>(t)
    <f32>(3.14)
]

:| Mixed with objects
items[
    <s32>(text)
    {id<u32>(1) name<s32>(Alice)}
    <i32>(42)
]
```

### Object Arrays

Arrays where all elements are **objects**.

**Syntax:**
```gbln
array_name[
    {key1<type>(val1) key2<type>(val2)}
    {key1<type>(val1) key2<type>(val2)}
]
```

**Rules:**
- Objects don't need type prefix
- Objects **MAY** have different structures (not enforced)
- **RECOMMENDED**: Keep same structure for clarity

**Valid:**
```gbln
users[
    {id<u32>(1) name<s32>(Alice) age<i8>(25)}
    {id<u32>(2) name<s32>(Bob) age<i8>(30)}
]

:| Different structures (allowed but not recommended)
mixed_objects[
    {id<u32>(1) name<s32>(Alice)}
    {type<s16>(admin) level<u8>(5)}
]
```

---

## Validation Rules

### Parse-Time Validation

All validation **MUST** occur during parsing. Invalid data **MUST NOT** be accepted.

#### Rule 1: Integer Range Validation

**Requirement:**
- Integer values **MUST** fit within the specified type's range
- Parsers **MUST** reject out-of-range values

**Example:**
```gbln
age<i8>(25)      :| OK: 25 ∈ [-128, 127]
age<i8>(999)     :| ERROR: 999 ∉ [-128, 127]
count<u8>(200)   :| OK: 200 ∈ [0, 255]
count<u8>(300)   :| ERROR: 300 ∉ [0, 255]
```

**Error Format:**
```
Error: Integer out of range
  at field: age
  value: 999
  type: i8
  valid range: -128 to 127
  line: 5
  column: 15
  
  suggestion: Use i16 or i32 for larger values
```

#### Rule 2: String Length Validation

**Requirement:**
- String character count **MUST NOT** exceed the specified maximum
- Character count **MUST** be the number of Unicode scalar values, without normalisation
- Empty strings are valid

**Example:**
```gbln
name<s32>(Alice)                    :| OK: 5 chars ≤ 32
email<s64>(alice@example.com)       :| OK: 19 chars ≤ 64
code<s8>(VeryLongCode)              :| ERROR: 12 chars > 8
```

**Error Format:**
```
Error: String exceeds maximum length
  at field: code
  value: "VeryLongCode"
  actual: 12 characters
  maximum: 8 characters (s8)
  line: 3
  column: 10
  
  suggestion: Use s16 or s32 for longer strings
```

#### Rule 3: Type Match Validation

**Requirement:**
- Value **MUST** be parseable as the specified type
- Type conversion **MUST NOT** be automatic

**Example:**
```gbln
age<i8>(25)          :| OK: "25" parses as integer
price<f32>(19.99)    :| OK: "19.99" parses as float
active<b>(t)         :| OK: "t" is valid boolean

age<i8>(abc)         :| ERROR: "abc" not parseable as integer
price<f32>(invalid)  :| ERROR: "invalid" not parseable as float
count<u32>(3.14)     :| ERROR: "3.14" has decimal (not integer)
```

**Error Format:**
```
Error: Type validation failed
  at field: age
  expected: integer (i8)
  received: "abc"
  line: 4
  column: 20
  
  suggestion: Ensure value is a valid integer
```

#### Rule 4: Duplicate Key Validation

**Requirement:**
- Object keys **MUST** be unique within their scope
- Duplicate keys **MUST** cause parse error

**Example:**
```gbln
:| Invalid
user{
    id<u32>(1)
    name<s32>(Alice)
    id<u32>(2)        :| ERROR: Duplicate key 'id'
}
```

**Error Format:**
```
Error: Duplicate key in object
  key: "id"
  first occurrence: line 2, column 5
  duplicate: line 4, column 5
  
  suggestion: Remove duplicate key or rename one of them
```

#### Rule 5: Boolean Value Validation

**Requirement:**
- Boolean values **MUST** use recognised representations
- Case-insensitive matching

**Example:**
```gbln
active<b>(t)         :| OK
active<b>(true)      :| OK
active<b>(1)         :| OK

active<b>(yes)       :| ERROR: Use t/f/true/false/0/1
active<b>(2)         :| ERROR: Use 0 or 1
```

---

## Escape Sequences

### Supported Escapes

Escape sequences **MUST** be supported within value content.

| Sequence | Result | Unicode | Description |
|----------|--------|---------|-------------|
| `\\` | `\` | U+005C | Backslash |
| `\n` | (newline) | U+000A | Line Feed |
| `\r` | (carriage return) | U+000D | Carriage Return |
| `\t` | (tab) | U+0009 | Horizontal Tab |
| `\(` | `(` | U+0028 | Left Parenthesis |
| `\)` | `)` | U+0029 | Right Parenthesis |

**Examples:**
```gbln
path<s128>(C:\\Users\\Alice\\Documents)
multiline<s256>(Line 1\nLine 2\nLine 3)
formatted<s64>(Name:\tAlice\tAge:\t25)
parens<s32>(Formula: \(x + 1\) = 5)
```

### Characters NOT Requiring Escape

The following do **NOT** require escaping in value content:

- **Angle brackets** `<` `>` - parsed as literal characters
- **Braces** `{` `}` - parsed as literal characters
- **Brackets** `[` `]` - parsed as literal characters
- **Nested parentheses** - handled via depth tracking

**Examples:**
```gbln
html<s256>(<h1>Hello World</h1>)
xml<s512>(<user><name>Alice</name></user>)
generic<s64>(Vec<HashMap<String, Value>>)
formula<s64>(f(x) = (x + 1) * (x - 1))
```

### Invalid Escape Sequences

Escape sequences **NOT** in the table above **MUST** be kept as written, backslash and character both (1.0 said SHOULD):

```gbln
text<s32>(unknown: \x41)  :| Preserved as "unknown: \x41"
```

Implementations **MAY** warn about unknown escape sequences but **MUST NOT** reject them.

### Writing Escapes

A writer escapes `(`, `)`, LF, CR and tab, always. A backslash that forms an unknown escape with the next character is written **as it stands**, so the pair reads back as written, unless that character is LF, CR or tab: then the backslash is written as `\\` and the character as its escape (`\n`, `\r`, `\t`), which reads back to the same two characters. Every other backslash is written as `\\`. In a typed array item or a bare word, a space or `]` is written only as part of such a pair (`\ `, `\]`), as the reader produced it; a space or `]` without a backslash before it cannot be written there and is refused.

```gbln
a<s8>[x\ y z\]w]     :| items "x\ y" and "z\]w", written back exactly so
```

---

## Error Handling

### Error Message Format

Implementations **MUST** provide detailed error messages in the following format. The refused value itself **MAY** be shown and **NEED NOT** be: a value can be a secret or very large, so an implementation may give its length instead (`actual: 12 characters`). Wording of messages and suggestions is not normative; the category, the line and the column are.

```
Error: <error_category>
  at field: <field_path>
  <context-specific details>
  line: <line_number>
  column: <column_number>
  
  suggestion: <helpful_suggestion>
```

### Error Categories

The category is normative and has these names, used by the conformance cases in `testing/conformance/`: **Syntax** (unexpected character, token or end of input; a key that is no identifier), **InvalidEncoding**, **IntegerOutOfRange**, **StringTooLong**, **TypeMismatch**, **InvalidTypeHint** (any text between `<` and `>` that is not a type hint: unknown names, `s0`, negative or malformed lengths such as `<s-1>`, `<s+8>`, `<s 8>`, an empty `<>`; reported at the first character after `<`; a missing `>` is Syntax), **DuplicateKey**, **NestingTooDeep**. An implementation may divide Syntax further.

#### Syntax Errors

**Unexpected Token:**
```
Error: Unexpected token
  expected: ')'
  found: ']'
  line: 10
  column: 30
  
  suggestion: Check for matching parentheses
```

**Unexpected End of Input:**
```
Error: Unexpected end of input
  expected: closing '}'
  context: object started at line 5
  line: 15
  
  suggestion: Add closing brace for object
```

#### Type Errors

**Integer Out of Range:**
```
Error: Integer out of range
  at field: user.age
  value: 999
  type: i8
  valid range: -128 to 127
  line: 8
  column: 18
  
  suggestion: Use i16 (range: -32768 to 32767)
```

**String Too Long:**
```
Error: String exceeds maximum length
  at field: user.name
  value: "VeryLongNameThatExceedsLimit"
  actual: 28 characters
  maximum: 16 characters (s16)
  line: 6
  column: 12
  
  suggestion: Use s32 or s64 for longer strings
```

**Type Mismatch:**
```
Error: Type validation failed
  at field: settings.port
  expected: unsigned integer (u16)
  received: "abc" (not parseable as integer)
  line: 12
  column: 25
  
  suggestion: Ensure value is a valid unsigned integer (0-65535)
```

#### Structural Errors

**Duplicate Key:**
```
Error: Duplicate key in object
  key: "id"
  first occurrence: line 3, column 5
  duplicate: line 7, column 5
  
  suggestion: Remove duplicate key or rename one of them
```

**Nesting Too Deep:**
```
Error: Nesting too deep
  limit: 128 levels
  line: 129
  column: 3
```

#### Encoding Errors

**Invalid Encoding:** a byte order mark at the start (reported at line 1, column 1), or bytes that are not valid UTF-8 (reported where they stand).

### Line and Column Tracking

Implementations **MUST** track line and column numbers:

- **Lines**: Start at 1
- **Columns**: Start at 1, counted in Unicode scalar values
- **Line breaks**: LF (U+000A), CR (U+000D), or CRLF (U+000D U+000A), each one break
- **Place**: a value error stands at the first character of the value's content; an item error at the item; a duplicate key at the start of the duplicate's name; a syntax error at the token found
- **Field path**: keys joined by `.`, array positions in brackets counted from 0: `items[1].id`, `grid[1][0]`

---

## Implementation Requirements

### MUST Support

Conforming implementations **MUST** support:

- ✅ All integer types (i8-i64, u8-u64)
- ✅ All float types (f32, f64)
- ✅ All string types `s<n>` for any n ≥ 1 (the table lists common ones)
- ✅ Boolean type (b)
- ✅ Null type (n)
- ✅ Objects with nested structures
- ✅ Homogeneous arrays
- ✅ Mixed arrays
- ✅ Object arrays
- ✅ Comments (:|)
- ✅ All escape sequences
- ✅ Parse-time validation
- ✅ Detailed error messages with line/column numbers
- ✅ UTF-8 encoding
- ✅ UTF-8 aware string length counting

### SHOULD Support

Conforming implementations **SHOULD** support:

- ⚠️ Streaming parsing (for large files)
- ⚠️ Pretty printing (formatting output)
- ⚠️ Round-trip guarantee (parse → serialise → parse). A writer **MUST** preserve declared type hints: `<s16>` is written as `<s16>`, a typed array as a typed array, an untyped value untyped with its content as written; it **MUST** keep key order and escape text as Writing Escapes says; it **MUST** refuse, not distort, a value it cannot express (a string over its bound, a typed array item of another type, empty, or holding a space or `]` that no backslash pairs with (Writing Escapes), a bare word that would read back otherwise, a key that is no identifier, nesting beyond its limit)
- ⚠️ At least 64 levels of nesting

### MAY Support

Conforming implementations **MAY** support:

- ⭕ Schema validation (external schema files)
- ⭕ Custom type extensions
- ⭕ Binary serialisation format
- ⭕ Compression

---

## Conformance

### Conformance Levels

**Level 1: Basic Conformance**
- Supports all MUST requirements
- Rejects invalid input with error messages
- Preserves data integrity

**Level 2: Full Conformance**
- Level 1 + all SHOULD requirements
- Round-trip guarantee
- Pretty printing support

**Level 3: Extended Conformance**
- Level 2 + optional features
- Schema validation
- Additional tooling

### Test Suite

A normative test suite **SHALL** be provided containing:

1. **Valid Inputs**: MUST parse successfully
2. **Invalid Inputs**: MUST reject with specific errors
3. **Edge Cases**: UTF-8, nesting, escaping
4. **Round-Trip**: parse(serialise(x)) == x, comparing `nan` by its text, since IEEE 754 `nan` never equals itself

The language-independent cases live in `testing/conformance/`: each gives an input and either the expected value or the expected error category with its line and column. Every implementation runs them.

---

## Appendix A: Type Range Reference

### Integer Ranges

```
i8:  -128 to 127
i16: -32768 to 32767
i32: -2147483648 to 2147483647
i64: -9223372036854775808 to 9223372036854775807

u8:  0 to 255
u16: 0 to 65535
u32: 0 to 4294967295
u64: 0 to 18446744073709551615
```

### String Character Limits

```
s2:    2 characters
s4:    4 characters
s8:    8 characters
s16:   16 characters
s32:   32 characters
s64:   64 characters
s128:  128 characters
s256:  256 characters
s512:  512 characters
s1024: 1024 characters
```

---

## Appendix B: MIME Type and File Extensions

### MIME Type
**Proposed MIME Type:** `application/gbln`

### File Extensions

GBLN uses a dual-file system to separate human-editable sources from optimised I/O files:

#### `.gbln` - Human-Editable Source
- **Purpose**: Edited by developers, committed to version control
- **Format**: Pretty-printed with 2-space indentation (configurable)
- **Comments**: Preserved
- **Whitespace**: Present for readability
- **Version Control**: YES (commit to Git)
- **Example**: `config.gbln`, `data.gbln`

#### `.io.gbln` - MINI GBLN (Intermediate)
- **Purpose**: Optimised for processing without compression
- **Format**: MINI GBLN (no structural whitespace, comments stripped)
- **Compression**: None
- **Version Control**: NO (add to .gitignore)
- **Generated By**: `gbln write --no-compress`
- **Example**: `config.io.gbln`
- **Typical Use**: Debugging, when XZ compression is unwanted

#### `.io.gbln.xz` - Compressed I/O (Default)
- **Purpose**: Optimised for storage and transmission
- **Format**: MINI GBLN + XZ compression (level 6 default)
- **Size**: ~65-75% smaller than `.gbln`
- **Version Control**: NO (add to .gitignore)
- **Generated By**: `gbln write` (default behaviour)
- **Example**: `config.io.gbln.xz`
- **Typical Use**: Production deployments, API transmission, LLM contexts

### .gitignore Template

```gitignore
# GBLN I/O Files (generated, not committed)
*.io.gbln
*.io.gbln.xz
```

### File Naming Convention

**Pattern**: `<basename>.gbln` → `<basename>.io.gbln.xz`

**Examples:**
- `config.gbln` → `config.io.gbln.xz`
- `users.gbln` → `users.io.gbln.xz`
- `api-response.gbln` → `api-response.io.gbln.xz`

### Workflow

```
1. Developer edits: config.gbln (human-readable)
2. Generate I/O file: gbln write config.gbln
   → Creates: config.io.gbln.xz (MINI + XZ compressed)
3. Application reads: config.io.gbln.xz (optimised)
4. Update source: gbln read config.gbln
   → Reads config.io.gbln.xz, updates config.gbln
```

---

## Appendix C: Version History

### Version 1.0.3 (2026-12-03)
Four points from cogship.d's implementation of 1.0.2, cases 066 to 068:
- Inside `< >` only space and tab may stand around the name; a line break there is Syntax (the 1.0.2 grammar allowed every whitespace)
- A backslash before LF, CR or tab is written as `\\` followed by `\n`, `\r` or `\t`, so a writer escapes LF, CR and tab without exception
- Implementation Requirements refer to Writing Escapes instead of listing `\` as always escaped
- `testing/conformance/README.md` names the current version

### Version 1.0.2 (2026-12-03)
Four further points from cogship.d's implementation of 1.0.1, each with a conformance case:
- Whitespace and comments may stand between a key, its type hint and the opening bracket; whitespace may stand around the name inside `< >` (the 1.0.1 grammar allowed neither, the prose both)
- Writers write a backslash that forms an unknown escape as it stands, so `\ ` and `\]` in words are written back as read, not refused; unknown escapes MUST be kept (was SHOULD)
- Any text between `<` and `>` that is no type hint, including negative or malformed lengths, is an **Invalid type hint** at the first character after `<`
- The Parsing Algorithm no longer calls the type required for single values, in line with Untyped Values

### Version 1.0.1 (2026-12-03)
Clarifications from an independent implementation (cogship.d), each with a conformance case:
- Optional typing, which 1.0 promised in its design goals and Rule 1 but contradicted in Rule 2 and the Type System, is specified: untyped values, their fixed inference order, bare words in mixed arrays
- A fragment, one value without a name, is defined for bindings
- Comments: `:|` with or without a space; recognised between tokens only; end at LF, CR or end of input; `:|` inside a value or a typed array item is content
- A document is a sequence of named records in one key scope
- Value content: balanced parentheses, escaped parentheses do not count; unknown escapes kept as written
- Typed array items: words with escapes; `tags<s16>[hello world]` is two valid items; MINI GBLN keeps one space between items
- Mixed arrays take objects, arrays and typed arrays without a further hint; no type hint before `{`
- Integers in ASCII digits; floats in a strict form with exactly `inf`, `+inf`, `-inf`, `nan`, rounded to the type; strings counted in Unicode scalar values; `s<n>` for any n ≥ 1, `s0` refused
- Booleans and null trim only the four whitespace characters
- Error categories **Invalid encoding** and **Nesting too deep**; columns in Unicode scalar values; field paths with `[n]`; the refused value MAY be omitted from messages
- Writers preserve declared hints and key order; `nan` compared by text in round trips

### Version 1.0 (2025-01-21)
- Initial specification release
- Complete type system
- Formal grammar (EBNF)
- Validation rules
- Error handling specification

---

*GBLN Specification v1.0.3*  
*© 2025 Vivian Voss - Apache 2.0 License*

---

**End of Specification**
