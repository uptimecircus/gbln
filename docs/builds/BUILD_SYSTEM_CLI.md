# GBLN CLI Build System Documentation

**Version:** 1.0  
**Last Updated:** 2025-12-07  
**Status:** Production - VERIFIED & TESTED

---

## ⚠️ MANDATORY BUILD POLICY ⚠️

**CRITICAL: There is ONLY ONE VALID way to build CLI binaries for all platforms.**

### The Only Valid Build Method

**ALL cross-platform CLI builds MUST use the `cross` tool.**

This is **NOT optional**. This is **NOT a recommendation**. This is the **ONLY method that works**.

### Why `cross` Is Mandatory

1. **Proven**: Successfully used for C FFI builds across all 8 platforms
2. **Rust Ecosystem Standard**: Official Rust cross-compilation tool
3. **Docker-Based**: Uses Docker internally with correct toolchains
4. **Target Support**: Handles FreeBSD, Windows cross-compilation
5. **Build-std Support**: Works with `-Z build-std` for exotic targets (FreeBSD ARM64)

### What Is NOT Allowed

❌ **Pure Docker** (lacks Rust target support, requires manual toolchain setup)  
❌ **Native cargo build** for non-host platforms (doesn't work)  
❌ **Manual cross-compilation** (too complex, error-prone)  
❌ **Parallel builds** (causes Cargo lock file conflicts)

### Critical Lesson Learned

**We use the EXACT same methodology as C FFI builds.** This is proven, tested, and reliable.

**Reference:** See `docs/builds/BUILD_SYSTEM.md` for C FFI build methodology and `core/ffi/BUILD_RESULTS.md` for verification.

---

## Overview

This document describes the GBLN CLI build system for all 6 supported platforms.

**Supported Platforms:** 6  
**Build Method:** `cross` tool (mandatory)  
**Build Script:** `gbln-cli/scripts/build-all.sh`  
**Distribution:** GitHub Releases with platform-specific binaries

---

## Build Architecture

```
Host: macOS/Linux with Docker + rustup + cross
   ↓
┌──────────────────────────────────────────────────────┐
│  cross Tool (Rust Cross-Compilation Manager)         │
│  - Manages Docker containers internally              │
│  - Provides correct Rust toolchains per target       │
│  - Handles build-std for exotic targets              │
└──────────────────────────────────────────────────────┘
   ↓
┌──────────────────────────────────────────────────────┐
│  Platform-Specific Docker Containers (via cross)     │
│  - FreeBSD x86_64, ARM64                             │
│  - Linux x86_64, ARM64                               │
│  - Windows x86_64                                    │
│  - macOS ARM64 (native)                              │
└──────────────────────────────────────────────────────┘
   ↓
┌──────────────────────────────────────────────────────┐
│  Release Binaries (gbln-cli/release-builds/)         │
│  - Platform-specific archives (.tar.gz / .zip)       │
│  - Uploaded to GitHub Releases                       │
│  - Downloaded by install.sh / install.ps1            │
└──────────────────────────────────────────────────────┘
```

**Key Principle:** Use `cross`, build sequentially (lock files!), distribute via GitHub Releases.

---

## Prerequisites

### Required Tools

1. **Docker Desktop**:
   ```bash
   # macOS
   brew install --cask docker
   
   # Verify
   docker --version
   docker ps
   ```

2. **rustup** (Rust toolchain manager):
   ```bash
   curl --proto '=https' --tlsv1.2 -sSf https://sh.rustup.rs | sh -s -- -y
   
   # Add to PATH
   source "$HOME/.cargo/env"
   
   # Verify
   rustup --version
   ```

3. **cross** (cross-compilation tool):
   ```bash
   cargo install cross --git https://github.com/cross-rs/cross
   
   # Verify
   cross --version
   ```

4. **Nightly toolchain** (for FreeBSD ARM64):
   ```bash
   rustup install nightly
   ```

---

## Platform Matrix

**All 6 platforms are built for every CLI release.**

| Platform | Target Triple | Method | Binary | Archive | Status |
|----------|--------------|--------|---------|---------|--------|
| Linux x86_64 | `x86_64-unknown-linux-gnu` | cross | gbln | .tar.gz | ✅ Mandatory |
| Linux ARM64 | `aarch64-unknown-linux-gnu` | cross | gbln | .tar.gz | ✅ Mandatory |
| FreeBSD x86_64 | `x86_64-unknown-freebsd` | cross | gbln | .tar.gz | ✅ Mandatory |
| FreeBSD ARM64 | `aarch64-unknown-freebsd` | cross +nightly | gbln | .tar.gz | ✅ Mandatory |
| Windows x86_64 | `x86_64-pc-windows-gnu` | cross | gbln.exe | .zip | ✅ Mandatory |
| macOS ARM64 | `aarch64-apple-darwin` | native | gbln | .tar.gz | ✅ Mandatory |

**All builds verified:** 2025-12-07  
**CLI Version:** v0.9.0

---

## Building CLI Binaries

### ⚠️ CRITICAL: USE build-all.sh SCRIPT ONLY ⚠️

**THIS IS THE ONLY VALID WAY TO BUILD CLI BINARIES.**

```bash
cd gbln-cli
./scripts/build-all.sh
```

**DO NOT:**
- ❌ Run builds manually in parallel
- ❌ Use background jobs (`&`)
- ❌ Run multiple `cross build` commands simultaneously
- ❌ Modify this script without testing all 6 platforms

**WHY:**
- Cargo lock files cause parallel builds to hang indefinitely
- Builds will block waiting for locks with 0% CPU usage
- This has been proven multiple times - sequential is the ONLY way

### What build-all.sh Does

The script builds all 6 platforms **sequentially** in this exact order:

```bash
# 1. Linux x86_64
cross build --release --target x86_64-unknown-linux-gnu

# 2. Linux ARM64
cross build --release --target aarch64-unknown-linux-gnu

# 3. FreeBSD x86_64
cross build --release --target x86_64-unknown-freebsd

# 4. FreeBSD ARM64 (requires nightly + build-std)
cross +nightly build --release --target aarch64-unknown-freebsd -Z build-std

# 5. Windows x86_64
cross build --release --target x86_64-pc-windows-gnu

# 6. macOS ARM64 (native)
cargo build --release --target aarch64-apple-darwin
```

Then creates platform-specific archives:
- **Unix platforms**: `.tar.gz` with binary
- **Windows**: `.zip` with `.exe`

**Script content** (`gbln-cli/scripts/build-all.sh`):
```bash
#!/usr/bin/env bash
#
# GBLN CLI - Complete Platform Build Script
#
# Builds CLI binaries for all supported platforms using cross.
# Based on core/ffi/build-all.sh methodology.

set -euo pipefail
cd "$(dirname "$0")/.."
export PATH="$HOME/.cargo/bin:$PATH"

VERSION="0.9.0"
OUTPUT_DIR="release-builds"

rm -rf "$OUTPUT_DIR"
mkdir -p "$OUTPUT_DIR"

echo "=================================================="
echo "GBLN CLI v${VERSION} - Building All Platforms"
echo "=================================================="
echo ""
echo "⚠️  IMPORTANT: Builds run SEQUENTIALLY to avoid lock conflicts"
echo "⏱️  Estimated time: 10-15 minutes total"

BUILT=0
TOTAL=6

build_platform() {
    local target=$1
    local name=$2
    local output_name=$3
    local extra_args=$4

    BUILT=$((BUILT + 1))
    echo "[$BUILT/$TOTAL] Building: $name ($target)"
    echo "-------------------------------------------"
    
    if [ -n "$extra_args" ]; then
        cross $extra_args build --release --target "$target"
    else
        cross build --release --target "$target"
    fi

    # Copy and create archive
    local binary_path="target/$target/release/gbln"
    if [[ "$target" == *"windows"* ]]; then
        binary_path="${binary_path}.exe"
        cp "$binary_path" "$OUTPUT_DIR/${output_name}.exe"
        (cd "$OUTPUT_DIR" && zip "${output_name}.zip" "${output_name}.exe")
        rm "$OUTPUT_DIR/${output_name}.exe"
    else
        cp "$binary_path" "$OUTPUT_DIR/$output_name"
        tar -czf "$OUTPUT_DIR/${output_name}.tar.gz" -C "$OUTPUT_DIR" "$output_name"
        rm "$OUTPUT_DIR/$output_name"
    fi

    echo "✅ $name complete"
    echo ""
}

# Build all platforms
build_platform "x86_64-unknown-linux-gnu" "Linux x64" "gbln-cli-${VERSION}-linux-x64" ""
build_platform "aarch64-unknown-linux-gnu" "Linux ARM64" "gbln-cli-${VERSION}-linux-arm64" ""
build_platform "x86_64-unknown-freebsd" "FreeBSD x64" "gbln-cli-${VERSION}-freebsd-x64" ""
build_platform "aarch64-unknown-freebsd" "FreeBSD ARM64" "gbln-cli-${VERSION}-freebsd-arm64" "+nightly -Z build-std"
build_platform "x86_64-pc-windows-gnu" "Windows x64" "gbln-cli-${VERSION}-windows-x64" ""

# macOS ARM64 (native)
echo "[6/6] Building: macOS ARM64 (native)"
echo "-------------------------------------------"
cargo build --release --target aarch64-apple-darwin
cp target/aarch64-apple-darwin/release/gbln "$OUTPUT_DIR/gbln-cli-${VERSION}-macos-arm64"
tar -czf "$OUTPUT_DIR/gbln-cli-${VERSION}-macos-arm64.tar.gz" -C "$OUTPUT_DIR" "gbln-cli-${VERSION}-macos-arm64"
rm "$OUTPUT_DIR/gbln-cli-${VERSION}-macos-arm64"
echo "✅ macOS ARM64 complete"
echo ""

echo "=================================================="
echo "✅ ALL BUILDS COMPLETE"
echo "=================================================="
echo ""
echo "Release archives created in: $OUTPUT_DIR/"
ls -lh "$OUTPUT_DIR"
```

---

## Output Structure

After building, the `release-builds/` directory contains:

```
release-builds/
├── gbln-cli-0.9.0-freebsd-arm64.tar.gz
├── gbln-cli-0.9.0-freebsd-x64.tar.gz
├── gbln-cli-0.9.0-linux-arm64.tar.gz
├── gbln-cli-0.9.0-linux-x64.tar.gz
├── gbln-cli-0.9.0-macos-arm64.tar.gz
└── gbln-cli-0.9.0-windows-x64.zip
```

**File sizes** (approximate):
- Linux x64: ~1.0 MB (compressed)
- Linux ARM64: ~970 KB (compressed)
- FreeBSD x64: ~950 KB (compressed)
- FreeBSD ARM64: ~1.1 MB (compressed)
- Windows x64: ~1.2 MB (compressed)
- macOS ARM64: ~900 KB (compressed)

---

## Creating GitHub Release

After building, create a new release on GitHub:

### 1. Create Release

```bash
# Using GitHub CLI
gh release create v0.9.0 \
  --title "GBLN CLI v0.9.0" \
  --notes "Complete CLI implementation with 10 commands" \
  release-builds/*
```

### 2. Manual Upload (via GitHub Web UI)

1. Navigate to: `https://github.com/gbln-org/gbln-cli/releases`
2. Click "Draft a new release"
3. Tag: `v0.9.0`
4. Title: `GBLN CLI v0.9.0`
5. Description: See release notes template below
6. Upload all 6 files from `release-builds/`
7. Publish

### Release Notes Template

```markdown
# GBLN CLI v0.9.0

Complete command-line tools for GBLN data format.

## Features

- ✅ Parse & validate GBLN files
- ✅ Convert between JSON/YAML/GBLN
- ✅ Format & prettify GBLN
- ✅ I/O format optimisation (`.io.gbln.xz`)
- ✅ Watch mode for development
- ✅ Batch processing
- ✅ Shell completions (bash/zsh/fish/powershell/elvish)

## Installation

### Quick Install

**Unix (Linux, macOS, FreeBSD):**
```bash
curl -fsSL https://raw.githubusercontent.com/gbln-org/start/main/install.sh | bash
```

**Windows (PowerShell):**
```powershell
irm https://raw.githubusercontent.com/gbln-org/start/main/install.ps1 | iex
```

### Manual Download

Download the appropriate binary for your platform below, extract, and add to PATH.

## Platforms

- Linux x86_64, ARM64
- FreeBSD x86_64, ARM64
- Windows x86_64
- macOS ARM64

## Checksums

See `checksums.txt` for SHA256 verification.
```

---

## Installation Scripts

### Unix Installer (install.sh)

Location: `https://raw.githubusercontent.com/gbln-org/start/main/install.sh`

**How it works:**
1. Detects platform and architecture
2. Downloads latest release from GitHub
3. Extracts binary to `~/.local/bin/`
4. Makes executable
5. Adds to PATH if needed

### Windows Installer (install.ps1)

Location: `https://raw.githubusercontent.com/gbln-org/start/main/install.ps1`

**How it works:**
1. Detects architecture (x64)
2. Downloads latest release from GitHub
3. Extracts to `%LOCALAPPDATA%\Programs\gbln\`
4. Adds to PATH (user environment)

### Testing Installers

```bash
# Unix
curl -fsSL https://raw.githubusercontent.com/gbln-org/start/main/install.sh | bash

# Windows (PowerShell as Administrator)
irm https://raw.githubusercontent.com/gbln-org/start/main/install.ps1 | iex
```

---

## Build Times

**Approximate times (macOS M1, first build):**

| Platform | Time | Notes |
|----------|------|-------|
| Linux x86_64 | 7-8m | QEMU emulation, first build |
| Linux ARM64 | 4-5m | QEMU emulation |
| FreeBSD x86_64 | 3-4m | Usually faster if cached |
| FreeBSD ARM64 | 8-10m | Nightly + build-std, compiles std lib |
| Windows x86_64 | 3-4m | Cross-compilation |
| macOS ARM64 | <1m | Native build |

**Total (sequential, first build): ~30-35 minutes**  
**Subsequent builds:** ~10-15 minutes (cached dependencies)

---

## Troubleshooting

### Build Hangs (File Lock)

**Symptom:** Build shows "Blocking waiting for file lock on build directory", or build runs indefinitely with 0% CPU usage

**Cause:** Multiple `cross build` commands running in parallel trying to access the same Cargo build artifacts

**Solution:**
```bash
# 1. Kill all cross processes
pkill -9 -f cross

# 2. Stop ALL Docker containers
docker stop $(docker ps -q)

# 3. Remove stale lock files (if any)
rm -f gbln-cli/target/.cargo-lock

# 4. Rebuild sequentially (THE ONLY WAY)
cd gbln-cli
./scripts/build-all.sh
```

**Prevention:** ALWAYS use `build-all.sh`. NEVER run parallel builds.

### FreeBSD ARM64 Toolchain Error

**Symptom:** `toolchain '1.88.0' does not support target 'aarch64-unknown-freebsd'`

**Cause:** FreeBSD ARM64 is a Tier 3 target in Rust - no pre-built standard library available

**Solution:** Use nightly toolchain with `-Z build-std` to compile the standard library from source:
```bash
cross +nightly build --release --target aarch64-unknown-freebsd -Z build-std
```

**Build Time:** 8-10 minutes (first build), as it compiles the entire Rust standard library

**Note:** This is already included in `build-all.sh` for platform 4 (FreeBSD ARM64)

### Docker Permission Denied

```bash
# macOS: Ensure Docker Desktop is running
open -a Docker && sleep 15

# Linux: Add user to docker group
sudo usermod -aG docker $USER
# Then log out and back in
```

### Missing `cross` Command

```bash
# Install via cargo
cargo install cross --git https://github.com/cross-rs/cross

# Add to PATH
export PATH="$HOME/.cargo/bin:$PATH"
```

### QEMU Warnings (Safe to Ignore)

During Linux builds, you may see:
```
<jemalloc>: MADV_DONTNEED does not work (memset will be used instead)
<jemalloc>: (This is the expected behaviour if you are running under QEMU)
```

**This is normal and safe to ignore.** Cross uses QEMU for emulation, and this is expected behaviour.

---

## CI/CD Integration

**GitHub Actions** (planned):

```yaml
name: Build CLI

on:
  push:
    tags:
      - 'v*'

jobs:
  build-cli:
    runs-on: ubuntu-latest
    
    steps:
      - uses: actions/checkout@v3
      
      - name: Install Rust
        uses: actions-rs/toolchain@v1
        with:
          toolchain: stable
          
      - name: Install cross
        run: cargo install cross --git https://github.com/cross-rs/cross
        
      - name: Build all platforms
        run: |
          cd gbln-cli
          ./scripts/build-all.sh
          
      - name: Create Release
        uses: softprops/action-gh-release@v1
        with:
          files: gbln-cli/release-builds/*
```

---

## Differences from C FFI Builds

**Similarities:**
- ✅ Same `cross` tool methodology
- ✅ Same sequential build requirement
- ✅ Same platform support (minus Android)
- ✅ Same build-std requirement for FreeBSD ARM64

**Differences:**
- ❌ No Android support (CLI is for desktop/server)
- ✅ Archives created automatically (.tar.gz / .zip)
- ✅ Distributed via GitHub Releases (not embedded in packages)
- ✅ Single binary per platform (not libraries)

---

## Summary

**Build System Status:** ✅ Fully Functional & Verified

- **6 platforms** built successfully via `cross`
- **Sequential builds** (avoid lock conflicts)
- **Release archives** created automatically
- **Distributed via GitHub Releases** for easy installation
- **Installation scripts** for all platforms (Unix + Windows)
- **User experience:** One-line install, works everywhere

**Key Takeaway:** Use `cross`, build sequentially, same proven methodology as C FFI.

---

## Related Documentation

- **`BUILD_SYSTEM.md`** - C FFI build system (methodology source)
- **`../cli/README.md`** - CLI usage documentation
- **`../../gbln-cli/README.md`** - CLI repository README

---

**Version:** 1.0  
**Last Updated:** 2025-12-07  
**Verified:** All 6 platforms built successfully  
**Maintained by:** GBLN Project  
**Contact:** ask@vvoss.dev
