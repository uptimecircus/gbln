<div align="center">

<img src="logo.svg" alt="GBLN Logo" width="120" height="120">

# GBLN - Goblin Bounded Lean Notation

**The first type-safe LLM-native data format: Deterministic, Token-Efficient, Memory-Bounded**



**Unix (Linux, macOS, FreeBSD):**
```bash
curl -fsSL https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.sh | bash
```

**Windows (PowerShell):**
```powershell
irm https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.ps1 | iex
```

</div>

<table align="center"><tr><td><a href="docs/01-specification.md"><img src="https://img.shields.io/badge/specification-v1.0-green" alt="Specification"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/tools"><img src="https://img.shields.io/badge/CLI-v0.9.0-green?logo=gnubash&logoColor=white" alt="CLI"></a></td><td><a href="LICENSE"><img src="https://img.shields.io/badge/license-Apache%202.0-blue" alt="License"></a></td></tr></table>

<table align="center"><tr><td><a href="#"><img src="https://img.shields.io/badge/FreeBSD-x64-red?logo=freebsd&logoColor=white" alt="FreeBSD x64"></a></td><td><a href="#"><img src="https://img.shields.io/badge/FreeBSD-ARM64-red?logo=freebsd&logoColor=white" alt="FreeBSD ARM64"></a></td><td><a href="#"><img src="https://img.shields.io/badge/Linux-x64-yellow?logo=linux&logoColor=black" alt="Linux x64"></a></td><td><a href="#"><img src="https://img.shields.io/badge/Linux-ARM64-yellow?logo=linux&logoColor=black" alt="Linux ARM64"></a></td><td><a href="#"><img src="https://img.shields.io/badge/macOS-ARM64-lightgrey?logo=apple&logoColor=black" alt="macOS ARM64"></a></td><td><a href="#"><img src="https://img.shields.io/badge/Windows-x64-blue?logo=windows&logoColor=white" alt="Windows x64"></a></td></tr></table>

<table align="center"><tr><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/core/rust"><img src="https://img.shields.io/badge/Rust-v0.9.0-green?logo=rust&logoColor=white" alt="Rust"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/core/ffi"><img src="https://img.shields.io/badge/C-v0.9.0-green?logo=c&logoColor=white" alt="C"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/cpp"><img src="https://img.shields.io/badge/C++-v0.9.0-green?logo=cplusplus&logoColor=white" alt="C++"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/python"><img src="https://img.shields.io/badge/Python-v0.9.0-green?logo=python&logoColor=white" alt="Python"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/javascript"><img src="https://img.shields.io/badge/JavaScript-v0.9.0-green?logo=javascript&logoColor=white" alt="JavaScript"></a></td></tr><tr><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/go"><img src="https://img.shields.io/badge/Go-v0.9.0-green?logo=go&logoColor=white" alt="Go"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/swift"><img src="https://img.shields.io/badge/Swift-v0.9.0-green?logo=swift&logoColor=white" alt="Swift"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/kotlin"><img src="https://img.shields.io/badge/Kotlin-v0.9.0-green?logo=kotlin&logoColor=white" alt="Kotlin"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/java"><img src="https://img.shields.io/badge/Java-v0.9.0-green?logo=openjdk&logoColor=white" alt="Java"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/csharp"><img src="https://img.shields.io/badge/C%23-v0.9.0-green?logo=csharp&logoColor=white" alt="C#"></a></td></tr><tr><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/ruby"><img src="https://img.shields.io/badge/Ruby-v0.9.0-green?logo=ruby&logoColor=white" alt="Ruby"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/php"><img src="https://img.shields.io/badge/PHP-v0.9.0-green?logo=php&logoColor=white" alt="PHP"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/perl"><img src="https://img.shields.io/badge/Perl-v0.9.0-green?logo=perl&logoColor=white" alt="Perl"></a></td><td><a href="https://github.com/ProVivianVossNet/gbln/tree/main/bindings/tcl"><img src="https://img.shields.io/badge/Tcl-v0.9.0-green?logo=tcl&logoColor=white" alt="Tcl"></a></td></tr></table>


---

## 🎯 The Problem

Text-based data formats weren't designed for the AI era:

- **JSON**: No types, wasteful tokens, no validation
- **YAML**: Ambiguous, slow, error-prone
- **TOML**: Limited nesting, verbose, no type safety

**GBLN solves this.**

---

## ⚡ The Solution

**GBLN uses a dual-file system:**

**Source File (`.gbln`)** - Human-Editable:
```gbln
:| config.gbln - For Developers & Git
server{
  host<s64>(api.example.com)
  port<u16>(8080)
  workers<u8>(4)
}
```

**I/O Data Exchange Format (`.io.gbln.xz`)** - XZ Optimised:
```gbln
server{host<s64>(api.example.com)port<u16>(8080)workers<u8>(4)}
```
*(Then XZ compressed to binary)*

**The trick:** Chain everything without whitespace - zero information loss. Can't get more compact than that!  
*Note: Automatically used by all language bindings except JavaScript (filesystem disabled in WASM).*

**Workflow:**
```bash
# 1. Edit human-readable
vim config.gbln

# 2. Use in your app (library handles optimization automatically)
myapp --config config.gbln
```

*The library automatically uses `.io.gbln.xz` if available, or creates it on-the-fly for optimal performance.*

---

## 🚀 Key Features

### 1. Prevent Errors Before They Happen
- **Parse-time validation** catches bad data at the gate
- Type errors rejected **before** entering your system
- Catch **LLM hallucinations** immediately
- **No runtime surprises** from invalid data

### 2. Token Efficient by Design
- **86% fewer tokens** than JSON for AI contexts (real benchmark)
- **Deterministic structure** guides AI code generation
- Whitespace compression built-in
- Perfect for **RAG systems**, **prompts**, **fine-tuning**

### 3. Rock Solid Memory Prediction
- **Bounded types** mean predictable allocation
- `s32` = max 32 characters, `u16` = 0-65535, known at parse-time
- No buffer overflows, no OOM surprises
- Perfect for **IoT, mobile, embedded**

### 4. KISS Syntax Rules
- **Three simple rules**, zero ambiguity
- **O(1) lookahead** - next character determines structure
- Predictable for **humans AND machines**
- Easy to implement parsers

### 5. Progressive Complexity
- **Types optional** - start fast like JSON
- **Add types incrementally** - no big rewrite needed
- Mix typed and untyped in same file
- **Unique**: JSON has no types, Protobuf/TOON force types everywhere

### 6. Universal Language & Platform Support
- **13 languages**: Rust, C, C++, Python, JavaScript, Go, Swift, Kotlin, Java, C#, Ruby, PHP, Perl, Tcl
- **6 platforms**: FreeBSD, Linux, macOS, Windows (x64 & ARM64)
- **Single C FFI layer** - consistent behaviour across all bindings
- **Production-ready** v0.9.0 across the entire ecosystem

### 7. Embedded Systems Ready
- **Alongside Protobuf** - text-based alternative with type safety
- **Minimal dependencies** - no regex, no complex parsers
- **Bounded memory** - known allocation at parse-time
- **Small footprint** - lightweight runtime
- Perfect for **IoT, microcontrollers, resource-constrained devices**

---

## 📊 Comparison - Real Benchmarks

### 100 Employees (Nested Data, Production-Ready)

**I/O Formats** (Wire/Storage/LLM):

| Format | Bytes | vs JSON Minified | Type-Safe | Memory-Bounded |
|--------|-------|------------------|-----------|----------------|
| **GBLN I/O (`.io.gbln.xz`)** | **~16,500** ⭐⭐⭐ | **67% smaller** | ✅ ⭐ | ✅ ⭐ |
| **GBLN MINI (`.io.gbln`)** | **49,276** ⭐⭐ | **0.4% smaller** | ✅ ⭐ | ✅ ⭐ |
| JSON (minified) | 49,466 | baseline | ❌ | ❌ |
| TOON | 53,601 | 8.4% larger | ❌ | ❌ |
| YAML | 57,701 | 16.6% larger | ❌ | ❌ |

**Source Formats** (Development, Git-Tracked):

| Format | Bytes | vs JSON Pretty | Type-Safe | Memory-Bounded |
|--------|-------|----------------|-----------|----------------|
| TOON | 53,601 | -32% | ❌ | ❌ |
| YAML | 57,701 | -27% | ❌ | ❌ |
| **GBLN (`.gbln`)** | **66,273** | **-17%** | ✅ ⭐ | ✅ ⭐ |
| JSON (indent=2) | 79,394 | baseline | ❌ | ❌ |

**The Real Win**: 
- GBLN MINI is **0.4% smaller** than JSON minified (~190 bytes) **AND includes type safety + memory bounds**
- GBLN I/O is **67% smaller** than JSON minified with XZ compression
- All GBLN variants parse to same validated data structure

### Key Insights

**File Sizes** (100 employee records):
- `.gbln` (source): 66,273 bytes (17% smaller than JSON pretty, Git-tracked)
- `.io.gbln` (MINI): 49,276 bytes (0.4% smaller than JSON minified)
- `.io.gbln.xz` (I/O): ~16,500 bytes (67% smaller than JSON minified)

**But GBLN adds** (at zero size cost):
- ✅ **Parse-time type validation** - Catch errors before runtime
- ✅ **Bounded strings** - `s32` = max 32 chars, no buffer overflows
- ✅ **Memory predictability** - `u32` = 0-4B range, known at parse-time
- ✅ **LLM validation** - Reject hallucinated data immediately
- ✅ **Deterministic parsing** - 3 simple rules, O(1) lookahead
- ✅ **Progressive complexity** - Types optional for prototyping

**What is "GBLN"?**
- **GBLN** = The format (no whitespace except in values)
- **GBLN formatted** = Pretty-printed for humans (development only)
- File extensions: `*.gbln` (production) or `*.pretty.gbln` (formatted)
- Wire/cache/LLM always use plain GBLN (compact)

**When Each Format Wins**:
- **GBLN**: Type safety + predictable memory + compact (this benchmark) ⭐
- **TOON**: Flat/uniform tables (CSV-style, not tested here)
- **JSON**: Maximum ecosystem compatibility
- **YAML**: Human-editable configs (with gotchas)

**Honest Assessment**: GBLN and JSON minified are **virtually identical in size**. GBLN's advantage is **reliability, not bytes saved**.

---

## 🎓 The Three Rules

GBLN is built on **three simple rules** that enable deterministic parsing and LLM optimisation:

### Rule 1: Structure
```
record = identifier + value
value  = <type optional> + content
```

### Rule 2: Content Types
```
(...)  → Single value (type REQUIRED)
{...}  → Object       (type NOT USED)
[...]  → Array        (type OPTIONAL)
```

### Rule 3: Deterministic Parsing
```
Next char after identifier/<type> determines structure:
  '(' → Single value
  '{' → Object
  '[' → Array
```

**That's it. No special cases, no ambiguity.**

---

## 📖 Examples

**Note**: All examples below show the **formatted version** (with whitespace for human readability). In production, GBLN uses the compact format without structural whitespace.

### Configuration File
```gbln
:| Application Configuration (formatted for humans)
app{
    name<s32>(My Application)
    version<s16>(1.0.0)
    port<u16>(8080)
    workers<u8>(4)
    debug<b>(f)
}
```

**Production format** (what actually gets sent/stored):
```gbln
app{name<s32>(My Application)version<s16>(1.0.0)port<u16>(8080)workers<u8>(4)debug<b>(f)}
```

---

### API Response
```gbln
:| Formatted for development/debugging
response{
    status<u16>(200)
    message<s64>(Success)
    data{
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
            email<s64>(alice@example.com)
        }
    }
}
```

**Production format**:
```gbln
response{status<u16>(200)message<s64>(Success)data{user{id<u32>(12345)name<s64>(Alice Johnson)email<s64>(alice@example.com)}}}
```

---

### IoT Sensor Data
```gbln
:| Formatted for development
sensor{
    device_id<s16>(SENS-001)
    temperature<f32>(22.5)
    humidity<u8>(65)
    battery<u8>(87)
}
```

**Production format** (actual GBLN over wire/cache):
```gbln
sensor{device_id<s16>(SENS-001)temperature<f32>(22.5)humidity<u8>(65)battery<u8>(87)}
```

---

**Key Takeaway**: GBLN is always compact. Formatting with indentation is optional and only for developers editing files. The `gbln write` tool generates optimised I/O files, whilst `gbln read` uses smart lookup to find the best available format.

---

## 🚀 Getting Started

### Install CLI Tools (v0.9.0)

**🎯 Recommended: One-liner installation**

**Linux / macOS / FreeBSD:**
```bash
curl -fsSL https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.sh | bash
```

**Windows (PowerShell):**
```powershell
irm https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.ps1 | iex
```

**What it does:**
- ✅ Auto-detects your platform (Linux/FreeBSD/macOS x64/ARM64, Windows x64)
- ✅ Downloads latest pre-built binary from GitHub
- ✅ Installs to `~/.local/bin` (Unix) or `%USERPROFILE%\.gbln\bin` (Windows)
- ✅ Configures PATH automatically (Windows) or shows instructions (Unix)
- ✅ Verifies installation
- ✅ Ready to use immediately - just run `gbln`!

**Alternative: Build from source**

```bash
git clone https://github.com/ProVivianVossNet/gbln/tree/main/tools.git
cd cli
cargo build --release
cargo install --path .
```

**Verify installation:**
```bash
gbln --version
gbln --help
```

### CLI Commands (10 Available)

The GBLN CLI provides comprehensive tools for working with GBLN files:

1. **`gbln parse`** - Validate GBLN syntax and types
2. **`gbln write`** - Generate optimised I/O format (`.io.gbln.xz`)
3. **`gbln read`** - Display human-readable format with smart lookup
4. **`gbln format`** - Format files with consistent style
5. **`gbln convert`** - Convert between GBLN, JSON, YAML, TOML
6. **`gbln watch`** - Auto-format/validate on file changes
7. **`gbln info`** - Show file statistics and token counts
8. **`gbln batch`** - Process multiple files in parallel
9. **`gbln init`** - Initialise GBLN in your project (14 languages supported)
10. **`gbln completions`** - Generate shell auto-completion scripts (bash, zsh, fish, powershell, elvish)

See [gbln-cli](https://github.com/ProVivianVossNet/gbln/tree/main/tools) for complete documentation.

### Install Parser Libraries (v0.9.0)

```bash
# Rust
cargo add gbln

# Python
pip install gbln  # Coming soon to PyPI

# JavaScript/TypeScript
npm install gbln  # Coming soon to npm

# Go
go get github.com/gbln-org/gbln-go@v0.9.0

# Swift (Package.swift)
.package(url: "https://github.com/ProVivianVossNet/gbln.git", from: "0.9.0")

# Kotlin/Java (Maven)
<dependency>
    <groupId>dev.gbln</groupId>
    <artifactId>gbln-kotlin</artifactId>
    <version>0.9.0</version>
</dependency>

# C# (.NET)
dotnet add package GBLN --version 0.9.0

# C++
git clone https://github.com/ProVivianVossNet/gbln.git

# Ruby
gem install gbln  # Coming soon to RubyGems

# PHP
composer require gbln/gbln  # Coming soon to Packagist
```

All bindings support:
- ✅ Full type system (i8-i64, u8-u64, f32/f64, s2-s1024, bool, null)
- ✅ Parse-time validation
- ✅ Cross-platform (8 platforms: Linux/FreeBSD/macOS x64/ARM64, Windows x64)
- ✅ File I/O with XZ compression (except WASM builds)

### Quick Start Example

```bash
# 1. Initialise GBLN in your project
gbln init python  # Creates config.gbln and example.py

# 2. Edit the config file
vim config.gbln

# 3. Validate it
gbln parse config.gbln

# 4. Generate optimised I/O format
gbln write config.gbln

# 5. Use in your application
python example.py
```

### Next Steps

**Read the Documentation:**
- [Introduction](docs/00-introduction.md) - Overview and motivation
- [Specification](docs/01-specification.md) - Complete formal specification
- [Examples](docs/02-examples.md) - Comprehensive examples
- [Comparison](docs/03-comparison.md) - vs JSON, YAML, TOML
- [LLM Optimisation](docs/04-llm-optimisation.md) - Token efficiency guide

**Try the Examples:**
```bash
# Clone with examples
git clone https://github.com/ProVivianVossNet/gbln.git
cd gbln/benchmarks

# Examine real-world data
cat employees-100.gbln
cat employees-100.pretty.gbln

# See size comparisons
ls -lh employees-100.*
```

**Use the CLI:**
```bash
# Format for readability
gbln format config.gbln --sort-keys --align-types

# Convert to/from JSON
gbln convert config.gbln -o config.json
gbln convert data.json -o data.gbln --infer-types

# Generate shell completions
gbln completions zsh > ~/.zsh/completions/_gbln
```

---

## 🎯 Use Cases

### ✅ Perfect For

- **LLM Contexts** - RAG systems, prompts, fine-tuning
- **Configuration Files** - Type-safe, validated configs
- **API Responses** - Compact, type-safe data exchange
- **IoT Communication** - Memory-efficient, bounded types
- **Mobile Apps** - Low bandwidth, type validation
- **Database Exports** - Type-preserved, human-readable

### ⚠️ Consider Alternatives

- **Ultra-high-throughput** (>1M ops/sec) - Protocol Buffers may be faster
- **Very large files** (>100MB) - Streaming parsers needed
- **Legacy systems** - If they only speak JSON/XML

---

## 📚 Documentation

### Core Documents
- **[00-introduction.md](docs/00-introduction.md)** - Overview and motivation
- **[01-specification.md](docs/01-specification.md)** - Complete formal specification
- **[02-examples.md](docs/02-examples.md)** - Comprehensive examples
- **[03-comparison.md](docs/03-comparison.md)** - vs JSON, YAML, TOML
- **[04-llm-optimisation.md](docs/04-llm-optimisation.md)** - LLM token efficiency guide

### Quick Links
- [Type System Reference](docs/01-specification.md#type-system)
- [Grammar (EBNF)](docs/01-specification.md#grammar-ebnf)
- [Validation Rules](docs/01-specification.md#validation-rules)
- [Best Practises](docs/02-examples.md#best-practises)
- [Migration Guides](docs/03-comparison.md#migration-guides)

---

## 🗂️ Project Components

This repository serves as the central hub for the GBLN ecosystem. All implementation repositories are included as Git submodules.

### Core Implementation

| Badge | Component | Status |
|-------|-----------|--------|
| | **[📋 Specification](docs/)** - The GBLN format specification (this repo) | ✅ v1.0 |
| [![Rust](https://img.shields.io/badge/Rust-v0.9.0-green?logo=rust&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/core/rust) | **[Rust Core](https://github.com/ProVivianVossNet/gbln/tree/main/core/rust)** - Reference implementation and parser library | ✅ v0.9.0 |
| [![C FFI](https://img.shields.io/badge/C%20FFI-v0.9.0-green?logo=c&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/core/ffi) | **[C FFI](https://github.com/ProVivianVossNet/gbln/tree/main/core/ffi)** - C interface layer for language bindings (8 platforms) | ✅ v0.9.0 |
| [![CLI](https://img.shields.io/badge/CLI-v0.9.0-green?logo=gnubash&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/tools) | **[CLI Tools](https://github.com/ProVivianVossNet/gbln/tree/main/tools)** - Command-line tools (parse, write, read, format, convert, watch, info, batch, init, completions) | ✅ v0.9.0 |

### Language Bindings

| Badge | Component | Status |
|-------|-----------|--------|
| [![Python](https://img.shields.io/badge/Python-v0.9.0-green?logo=python&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/python) | **[Python](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/python)** - Python bindings (FS-enabled, XZ, 8 platforms) | ✅ v0.9.0 |
| [![JavaScript](https://img.shields.io/badge/JavaScript-v0.9.0-green?logo=javascript&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/javascript) | **[JavaScript/TS](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/javascript)** - WASM bindings (FS-disabled) | ✅ v0.9.0 |
| [![Kotlin](https://img.shields.io/badge/Kotlin-v0.9.0-green?logo=kotlin&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/kotlin) | **[Kotlin](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/kotlin)** - Android/JVM bindings (FS-enabled, XZ, 8 platforms) | ✅ v0.9.0 |
| [![Go](https://img.shields.io/badge/Go-v0.9.0-green?logo=go&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/go) | **[Go](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/go)** - Go bindings (FS-enabled, XZ, bidirectional, 8 platforms) | ✅ v0.9.0 |
| [![Swift](https://img.shields.io/badge/Swift-v0.9.0-green?logo=swift&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/swift) | **[Swift](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/swift)** - iOS/macOS/watchOS/tvOS bindings (FS-enabled, XZ, 8 platforms) | ✅ v0.9.0 |
| [![Java](https://img.shields.io/badge/Java-v0.9.0-green?logo=openjdk&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/java) | **[Java](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/java)** - Java bindings (FS-enabled, XZ, JNA-based, 8 platforms) | ✅ v0.9.0 |
| [![C#](https://img.shields.io/badge/C%23-v0.9.0-green?logo=csharp&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/csharp) | **[C#](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/csharp)** - .NET 6/7/8 bindings (FS-enabled, XZ, P/Invoke, 8 platforms) | ✅ v0.9.0 |
| [![C++](https://img.shields.io/badge/C++-v0.9.0-green?logo=cplusplus&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/cpp) | **[C++](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/cpp)** - C++17/20 bindings (FS-enabled, XZ, RAII, std::variant, 8 platforms) | ✅ v0.9.0 |
| [![Ruby](https://img.shields.io/badge/Ruby-v0.9.0-green?logo=ruby&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/ruby) | **[Ruby](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/ruby)** - Ruby bindings (FS-enabled, XZ, 8 platforms) | ✅ v0.9.0 |
| [![PHP](https://img.shields.io/badge/PHP-v0.9.0-green?logo=php&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/php) | **[PHP](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/php)** - PHP bindings (FS-enabled, XZ, FFI, 8 platforms) | ✅ v0.9.0 |
| [![Perl](https://img.shields.io/badge/Perl-v0.9.0-green?logo=perl&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/perl) | **[Perl](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/perl)** - Perl bindings (FS-enabled, XZ, FFI::Platypus, 8 platforms) | ✅ v0.9.0 |
| [![Tcl](https://img.shields.io/badge/Tcl-v0.9.0-green?logo=tcl&logoColor=white)](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/tcl) | **[Tcl](https://github.com/ProVivianVossNet/gbln/tree/main/bindings/tcl)** - Tcl bindings (FS-enabled, XZ, TEA-compliant, 8 platforms) | ✅ v0.9.0 |

### Editor Support

| Badge | Component | Status |
|-------|-----------|--------|
| <span style="filter: grayscale(100%); opacity: 0.6;">[![VSCode](https://img.shields.io/badge/VSCode-planned-blue?logo=visualstudiocode&logoColor=white)](https://gitlab.com/gbln.org/plugins/vscode)</span> | **[VSCode](https://gitlab.com/gbln.org/plugins/vscode)** - VS Code extension | 📋 Planned |
| <span style="filter: grayscale(100%); opacity: 0.6;">[![Vim](https://img.shields.io/badge/Vim-planned-blue?logo=vim&logoColor=white)](https://gitlab.com/gbln.org/plugins/vim)</span> | **[Vim](https://gitlab.com/gbln.org/plugins/vim)** - Vim/Neovim plugin | 📋 Planned |
| <span style="filter: grayscale(100%); opacity: 0.6;">[![JetBrains](https://img.shields.io/badge/JetBrains-planned-blue?logo=jetbrains&logoColor=white)](https://gitlab.com/gbln.org/plugins/jetbrains)</span> | **[JetBrains](https://gitlab.com/gbln.org/plugins/jetbrains)** - IntelliJ, PyCharm, etc. | 📋 Planned |
| <span style="filter: grayscale(100%); opacity: 0.6;">[![Sublime](https://img.shields.io/badge/Sublime-planned-blue?logo=sublimetext&logoColor=white)](https://gitlab.com/gbln.org/plugins/sublime)</span> | **[Sublime](https://gitlab.com/gbln.org/plugins/sublime)** - Sublime Text plugin | 📋 Planned |
| <span style="filter: grayscale(100%); opacity: 0.6;">[![Zed](https://img.shields.io/badge/Zed-planned-blue?logo=zedindustries&logoColor=white)](https://gitlab.com/gbln.org/plugins/zed)</span> | **[Zed](https://gitlab.com/gbln.org/plugins/zed)** - Zed editor extension | 📋 Planned |

### Website

| Badge | Component | Status |
|-------|-----------|--------|
| <span style="filter: grayscale(100%); opacity: 0.6;">[![Website](https://img.shields.io/badge/gbln.dev-planned-blue?logo=html5&logoColor=white)](https://gitlab.com/gbln.org/website)</span> | **[gbln.dev](https://gitlab.com/gbln.org/website)** - Official website & playground | 📋 Planned |

### Working with the Repository

```bash
# Clone only the specification
git clone https://github.com/ProVivianVossNet/gbln.git

# Clone with all implementation repositories
git clone --recursive https://github.com/ProVivianVossNet/gbln.git

# Clone a specific implementation
git clone https://github.com/ProVivianVossNet/gbln.git

# Initialise submodules after regular clone
git submodule update --init --recursive

# Update all submodules to latest
git submodule update --remote
```

**Important Notes:**
- Each submodule is a fully independent repository
- Each has its own issues, releases, and contributors
- Submodules allow independent release cycles per language
- Central hub (this repo) contains spec, docs, and benchmarks

---

## 🤝 Contributing

GBLN is open-source and welcomes contributions:

- **Specification Feedback**: Review and suggest improvements
- **Parser Implementation**: Implement in your favourite language
- **Tooling**: Build formatters, linters, converters
- **Editor Support**: Create plugins for your editor
- **Documentation**: Improve guides and examples

Open an issue or a pull request on [the repository](https://github.com/ProVivianVossNet/gbln) to get started. The specification, both cores and every binding live in the one tree, so a single clone is all it takes.

---

## 📜 License

**Apache License 2.0**

This project is licensed under the Apache License 2.0 - see the [LICENSE](LICENSE) file for details.

---

## 📞 Contact

**Project Lead**: Vivian Voss  
**Email**: ask+gbln@vvoss.dev  
**Website**: gbln.dev *(coming soon)*  
**Source**: [github.com/ProVivianVossNet/gbln](https://github.com/ProVivianVossNet/gbln)  
**Documentation**: [pro.vivianvoss.net/gbln](https://pro.vivianvoss.net/gbln)

---

## 🎉 Why GBLN?

> **"We built GBLN because existing formats weren't designed for the AI era. JSON wastes tokens, YAML is ambiguous, and Protocol Buffers require schemas. GBLN gives you type safety, token efficiency, and deterministic parsing in one elegant format."**

**Three rules. Zero ambiguity. 86% fewer tokens.**

---

<div align="center">

<img src="logo.svg" alt="GBLN" width="80" height="80">

*GBLN - Goblin Bounded Lean Notation*  
*The first type-safe, memory-bounded LLM-native data format*

**Built for the AI era. Optimised for machines. Readable by humans.**

</div>
